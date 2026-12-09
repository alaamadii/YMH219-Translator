using System.Collections.Concurrent;
using Translator.App.Forms;
using Translator.Core.Interfaces;
using Translator.Core.Models;
using Translator.Core.Services;
using System.IO;
using System.Windows.Forms;
using Xunit;

namespace Translator.App.Tests;

public class MainFormTests
{
    private static LanguageCatalog Catalog() => new(
    [
        new Language("en", "English"),
        new Language("tr", "Turkish")
    ]);

    [Fact]
    public async Task EmptyInputShowsValidationWithoutCallingService()
    {
        var service = new PendingTranslationService();
        using var form = CreateForm(service);

        await form.TranslateCurrentInputAsync();

        Assert.Empty(service.Requests);
        Assert.Equal("Enter text to translate.", form.StatusMessage);
    }

    [Fact]
    public void TypingDoesNotStartANetworkRequest()
    {
        var service = new PendingTranslationService();
        using var form = CreateForm(service);

        form.SourceTextInput.Text = "private text";

        Assert.Empty(service.Requests);
    }

    [Fact]
    public async Task NetworkFailurePreservesInputAndShowsActionableFeedback()
    {
        var service = new FixedTranslationService(
            TranslationResult.Failure(TranslationError.Network));
        using var form = CreateForm(service);
        form.SourceTextInput.Text = "hello";

        await form.TranslateCurrentInputAsync();

        Assert.Equal("hello", form.SourceTextInput.Text);
        Assert.Empty(form.OutputText);
        Assert.Equal(
            "Could not connect to MyMemory. Check your internet connection and try again.",
            form.StatusMessage);
    }

    [Theory]
    [InlineData(TranslationError.Timeout, "MyMemory did not respond in time. Try again later.")]
    [InlineData(TranslationError.RateLimited, "MyMemory's rate limit was reached. Wait before trying again.")]
    [InlineData(TranslationError.ProviderRejected, "MyMemory could not translate this request. Try again later.")]
    [InlineData(TranslationError.InvalidResponse, "MyMemory returned an invalid response. Try again later.")]
    [InlineData(TranslationError.Unexpected, "An unexpected translation error occurred. Please try again.")]
    public async Task TypedProviderErrorsShowActionableFeedback(
        TranslationError error,
        string expectedMessage)
    {
        var service = new FixedTranslationService(TranslationResult.Failure(error));
        using var form = CreateForm(service);
        form.SourceTextInput.Text = "hello";

        await form.TranslateCurrentInputAsync();

        Assert.Equal("hello", form.SourceTextInput.Text);
        Assert.Empty(form.OutputText);
        Assert.Equal(expectedMessage, form.StatusMessage);
    }

    [Fact]
    public async Task EditedRequestCannotBeOverwrittenByAnOlderResponse()
    {
        var service = new PendingTranslationService();
        using var form = CreateForm(service);

        form.SourceTextInput.Text = "older request";
        var olderRequest = form.TranslateCurrentInputAsync();
        var pendingRequests = service.Requests.ToArray();
        Assert.Equal("older request", pendingRequests[0].Request.SourceText);

        form.SourceTextInput.Text = "newer request";
        Assert.True(pendingRequests[0].CancellationToken.IsCancellationRequested);
        var newerRequest = form.TranslateCurrentInputAsync();

        pendingRequests[0].Completion.SetResult(
            TranslationResult.Success("older result", "MyMemory", "en", "tr"));
        await olderRequest;
        Assert.Equal(string.Empty, form.OutputText);
        Assert.Equal("Translating with MyMemory...", form.StatusMessage);

        service.Requests.ToArray()[1].Completion.SetResult(
            TranslationResult.Success("newer result", "MyMemory", "en", "tr"));
        await newerRequest;

        Assert.Equal("newer result", form.OutputText);
        Assert.Equal("Translation complete — MyMemory.", form.StatusMessage);
    }

    [Fact]
    public async Task ClosingCancelsActiveRequestAndIgnoresItsLateResult()
    {
        var service = new PendingTranslationService();
        using var form = new TestMainForm(
            service,
            Catalog(),
            new FakeHistoryRepository(),
            new FakeTextToSpeechService());
        form.SourceTextInput.Text = "pending request";
        var translation = form.TranslateCurrentInputAsync();
        var request = service.Requests.Single();

        var closingEvent = form.RaiseUserClosing();

        Assert.True(closingEvent.Cancel);
        Assert.True(request.CancellationToken.IsCancellationRequested);
        request.Completion.SetResult(
            TranslationResult.Success("late result", "MyMemory", "en", "tr"));
        await translation;

        Assert.Empty(form.OutputText);
        Assert.Equal("Cancelling translation before closing...", form.StatusMessage);
    }

    [Fact]
    public async Task SuccessfulTranslationIsPersistedOnlyAfterExplicitSave()
    {
        var history = new FakeHistoryRepository();
        var service = new FixedTranslationService(
            TranslationResult.Success("Merhaba", "MyMemory", "en", "tr"));
        using var form = CreateForm(service, history);
        form.SourceTextInput.Text = "hello";

        await form.TranslateCurrentInputAsync();

        Assert.Empty(history.Items);
        await form.SaveCurrentTranslationToHistoryAsync();

        var savedItem = Assert.Single(history.Items);
        Assert.Equal("hello", savedItem.SourceText);
        Assert.Equal("Merhaba", savedItem.TranslatedText);
        Assert.Equal("en", savedItem.SourceLanguageCode);
        Assert.Equal("tr", savedItem.TargetLanguageCode);
        Assert.Equal("Translation saved locally.", form.StatusMessage);
    }

    [Fact]
    public async Task InvalidHistoryFileShowsFeedbackAndIsNotReportedAsSaved()
    {
        var history = new FakeHistoryRepository
        {
            SaveFailure = new InvalidDataException("Malformed file")
        };
        var service = new FixedTranslationService(
            TranslationResult.Success("Merhaba", "MyMemory", "en", "tr"));
        using var form = CreateForm(service, history);
        form.SourceTextInput.Text = "hello";

        await form.TranslateCurrentInputAsync();
        await form.SaveCurrentTranslationToHistoryAsync();

        Assert.Empty(history.Items);
        Assert.Contains("damaged or from an unsupported version", form.StatusMessage);
    }

    [Fact]
    public async Task ReadAloudUsesOnlyTheSuccessfulTranslationAndTargetLanguage()
    {
        var speech = new FakeTextToSpeechService();
        var service = new FixedTranslationService(
            TranslationResult.Success("Merhaba", "MyMemory", "en", "tr"));
        using var form = CreateForm(service, speech: speech);
        form.SourceTextInput.Text = "hello";

        await form.TranslateCurrentInputAsync();
        form.StartSpeakingCurrentTranslation();

        Assert.Equal("Merhaba", speech.Text);
        Assert.Equal("tr", speech.LanguageCode);
        Assert.Equal(
            "Reading the translation aloud with a local Windows voice.",
            form.StatusMessage);
    }

    [Fact]
    public async Task MissingCompatibleVoiceIsShownAsRecoverableFeedback()
    {
        var speech = new FakeTextToSpeechService
        {
            StartResult = SpeechOperationResult.NoCompatibleVoice
        };
        var service = new FixedTranslationService(
            TranslationResult.Success("Merhaba", "MyMemory", "en", "tr"));
        using var form = CreateForm(service, speech: speech);
        form.SourceTextInput.Text = "hello";

        await form.TranslateCurrentInputAsync();
        form.StartSpeakingCurrentTranslation();

        Assert.Contains("No installed speech voice supports Turkish.", form.StatusMessage);
    }

    private static MainForm CreateForm(
        ITranslationService translationService,
        FakeHistoryRepository? history = null,
        FakeTextToSpeechService? speech = null) =>
        new(translationService, Catalog(), history ?? new FakeHistoryRepository(), speech ?? new FakeTextToSpeechService());

    private sealed class PendingTranslationService : ITranslationService
    {
        public ConcurrentQueue<PendingRequest> Requests { get; } = new();

        public Task<TranslationResult> TranslateAsync(
            TranslationRequest request,
            CancellationToken cancellationToken = default)
        {
            var pendingRequest = new PendingRequest(request, cancellationToken);
            Requests.Enqueue(pendingRequest);
            return pendingRequest.Completion.Task;
        }
    }

    private sealed class FixedTranslationService(TranslationResult result) : ITranslationService
    {
        public Task<TranslationResult> TranslateAsync(
            TranslationRequest request,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(result);
    }

    private sealed class TestMainForm(
        ITranslationService translationService,
        LanguageCatalog languageCatalog,
        IHistoryRepository historyRepository,
        ITextToSpeechService textToSpeechService)
        : MainForm(translationService, languageCatalog, historyRepository, textToSpeechService)
    {
        public FormClosingEventArgs RaiseUserClosing()
        {
            var args = new FormClosingEventArgs(CloseReason.UserClosing, false);
            OnFormClosing(args);
            return args;
        }
    }

    private sealed class FakeHistoryRepository : IHistoryRepository
    {
        public List<TranslationHistoryItem> Items { get; } = [];
        public Exception? SaveFailure { get; init; }

        public Task<IReadOnlyList<TranslationHistoryItem>> LoadAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<TranslationHistoryItem>>(Items.ToArray());

        public Task SaveAsync(
            TranslationHistoryItem item,
            CancellationToken cancellationToken = default)
        {
            if (SaveFailure is not null)
                return Task.FromException(SaveFailure);

            Items.Add(item);
            return Task.CompletedTask;
        }

        public Task ClearAsync(CancellationToken cancellationToken = default)
        {
            Items.Clear();
            return Task.CompletedTask;
        }
    }

    private sealed class FakeTextToSpeechService : ITextToSpeechService
    {
        public string? Text { get; private set; }
        public string? LanguageCode { get; private set; }
        public SpeechOperationResult StartResult { get; init; } = SpeechOperationResult.Started;

        public SpeechOperationResult StartSpeaking(string text, string languageCode)
        {
            Text = text;
            LanguageCode = languageCode;
            return StartResult;
        }

        public SpeechOperationResult StopSpeaking() => SpeechOperationResult.Stopped;
    }

    private sealed record PendingRequest(TranslationRequest Request, CancellationToken CancellationToken)
    {
        public TaskCompletionSource<TranslationResult> Completion { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
    }
}
