using System.Collections.Concurrent;
using Translator.App.Forms;
using Translator.Core.Interfaces;
using Translator.Core.Models;
using Translator.Core.Services;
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
        using var form = new MainForm(service, Catalog());

        await form.TranslateCurrentInputAsync();

        Assert.Empty(service.Requests);
        Assert.Equal("Enter text to translate.", form.StatusMessage);
    }

    [Fact]
    public void TypingDoesNotStartANetworkRequest()
    {
        var service = new PendingTranslationService();
        using var form = new MainForm(service, Catalog());

        form.SourceTextInput.Text = "private text";

        Assert.Empty(service.Requests);
    }

    [Fact]
    public async Task NetworkFailurePreservesInputAndShowsActionableFeedback()
    {
        var service = new FixedTranslationService(
            TranslationResult.Failure(TranslationError.Network));
        using var form = new MainForm(service, Catalog());
        form.SourceTextInput.Text = "hello";

        await form.TranslateCurrentInputAsync();

        Assert.Equal("hello", form.SourceTextInput.Text);
        Assert.Empty(form.OutputText);
        Assert.Equal(
            "Could not connect to MyMemory. Check your internet connection and try again.",
            form.StatusMessage);
    }

    [Fact]
    public async Task EditedRequestCannotBeOverwrittenByAnOlderResponse()
    {
        var service = new PendingTranslationService();
        using var form = new MainForm(service, Catalog());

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
        using var form = new TestMainForm(service, Catalog());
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
        LanguageCatalog languageCatalog)
        : MainForm(translationService, languageCatalog)
    {
        public FormClosingEventArgs RaiseUserClosing()
        {
            var args = new FormClosingEventArgs(CloseReason.UserClosing, false);
            OnFormClosing(args);
            return args;
        }
    }

    private sealed record PendingRequest(TranslationRequest Request, CancellationToken CancellationToken)
    {
        public TaskCompletionSource<TranslationResult> Completion { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
    }
}
