using System.Text;
using Translator.Core.Interfaces;
using Translator.Core.Models;
using Translator.Core.Services;
using Translator.Core.Validation;

namespace Translator.App.Forms;

public partial class MainForm : Form
{
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);
    private const int MaxUtf8Bytes = 500;

    private readonly ITranslationService translationService;
    private readonly IHistoryRepository historyRepository;
    private readonly ITextToSpeechService textToSpeechService;
    private readonly TranslationValidator validator;
    private CancellationTokenSource? activeRequestCancellation;
    private TranslationRequest? lastSuccessfulRequest;
    private string? lastSuccessfulTranslation;
    private long requestVersion;
    private bool isUpdatingLanguages;
    private bool isClosing;
    private bool closeWhenRequestCompletes;

    public MainForm(
        ITranslationService translationService,
        LanguageCatalog languageCatalog,
        IHistoryRepository historyRepository,
        ITextToSpeechService textToSpeechService)
    {
        ArgumentNullException.ThrowIfNull(translationService);
        ArgumentNullException.ThrowIfNull(languageCatalog);
        ArgumentNullException.ThrowIfNull(historyRepository);
        ArgumentNullException.ThrowIfNull(textToSpeechService);

        this.translationService = translationService;
        this.historyRepository = historyRepository;
        this.textToSpeechService = textToSpeechService;
        validator = new TranslationValidator(languageCatalog, MaxUtf8Bytes);

        InitializeComponent();
        ConfigureLanguages(languageCatalog);
        sourceTextBox.TextChanged += HandleInputsChanged;
        sourceLanguageComboBox.SelectedIndexChanged += HandleInputsChanged;
        targetLanguageComboBox.SelectedIndexChanged += HandleInputsChanged;
        translateButton.Click += async (_, _) => await TranslateCurrentInputAsync();
        cancelButton.Click += (_, _) => CancelCurrentRequest();
        clearButton.Click += (_, _) => ClearFields();
        swapLanguagesButton.Click += (_, _) => SwapLanguages();
        saveHistoryButton.Click += async (_, _) => await SaveCurrentTranslationToHistoryAsync();
        openHistoryButton.Click += (_, _) => OpenHistory();
        speakButton.Click += (_, _) => StartSpeakingCurrentTranslation();
        stopSpeakingButton.Click += (_, _) => StopSpeaking();
        UpdateByteCount();
    }

    internal string StatusMessage => statusLabel.Text;
    internal string OutputText => translatedTextBox.Text;
    internal TextBox SourceTextInput => sourceTextBox;

    internal async Task TranslateCurrentInputAsync()
    {
        if (isClosing)
            return;

        var sourceLanguage = sourceLanguageComboBox.SelectedItem as Language;
        var targetLanguage = targetLanguageComboBox.SelectedItem as Language;
        if (sourceLanguage is null || targetLanguage is null)
        {
            statusLabel.Text = "Select both a source and target language.";
            translatedTextBox.Clear();
            return;
        }

        var request = new TranslationRequest(
            sourceTextBox.Text,
            sourceLanguage.Code,
            targetLanguage.Code);
        var validationIssues = validator.Validate(request);
        if (validationIssues.Count > 0)
        {
            translatedTextBox.Clear();
            statusLabel.Text = ValidationMessage(validationIssues[0]);
            return;
        }

        if (activeRequestCancellation is not null)
        {
            statusLabel.Text = "A translation is already in progress.";
            return;
        }

        var version = ++requestVersion;
        var requestCancellation = new CancellationTokenSource();
        activeRequestCancellation = requestCancellation;
        ResetSuccessfulTranslation();
        translatedTextBox.Clear();
        SetBusy(true);
        statusLabel.Text = "Translating with MyMemory...";

        try
        {
            var result = await translationService.TranslateAsync(request, requestCancellation.Token);
            if (!IsCurrentRequest(version, requestCancellation))
                return;

            if (requestCancellation.IsCancellationRequested || result.Error == TranslationError.Cancelled)
            {
                statusLabel.Text = ErrorMessage(TranslationError.Cancelled);
            }
            else if (result.IsSuccess && !string.IsNullOrWhiteSpace(result.TranslatedText))
            {
                translatedTextBox.Text = result.TranslatedText;
                lastSuccessfulRequest = request;
                lastSuccessfulTranslation = result.TranslatedText;
                saveHistoryButton.Enabled = true;
                speakButton.Enabled = true;
                UpdateTranslatedTextDirection();
                statusLabel.Text = "Translation complete — MyMemory.";
            }
            else
            {
                statusLabel.Text = ErrorMessage(result.Error ?? TranslationError.Unexpected);
            }
        }
        catch (OperationCanceledException) when (requestCancellation.IsCancellationRequested)
        {
            if (IsCurrentRequest(version, requestCancellation))
                statusLabel.Text = ErrorMessage(TranslationError.Cancelled);
        }
        finally
        {
            var isCurrentRequest = IsCurrentRequest(version, requestCancellation);
            if (ReferenceEquals(activeRequestCancellation, requestCancellation))
                activeRequestCancellation = null;

            if (isCurrentRequest)
                SetBusy(false);

            requestCancellation.Dispose();

            if (closeWhenRequestCompletes && !IsDisposed && IsHandleCreated)
                BeginInvoke(new Action(Close));
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (activeRequestCancellation is not null)
        {
            e.Cancel = true;
            if (!isClosing)
            {
                isClosing = true;
                closeWhenRequestCompletes = true;
                requestVersion++;
                sourceLanguageComboBox.Enabled = false;
                targetLanguageComboBox.Enabled = false;
                sourceTextBox.Enabled = false;
                swapLanguagesButton.Enabled = false;
                translateButton.Enabled = false;
                cancelButton.Enabled = false;
                clearButton.Enabled = false;
                saveHistoryButton.Enabled = false;
                openHistoryButton.Enabled = false;
                speakButton.Enabled = false;
                stopSpeakingButton.Enabled = false;
                statusLabel.Text = "Cancelling translation before closing...";
                activeRequestCancellation.Cancel();
            }

            base.OnFormClosing(e);
            e.Cancel = true;
            return;
        }

        isClosing = true;
        base.OnFormClosing(e);
    }

    private void ConfigureLanguages(LanguageCatalog languageCatalog)
    {
        sourceLanguageComboBox.DisplayMember = nameof(Language.DisplayName);
        targetLanguageComboBox.DisplayMember = nameof(Language.DisplayName);
        sourceLanguageComboBox.Items.AddRange(languageCatalog.Languages.Cast<object>().ToArray());
        targetLanguageComboBox.Items.AddRange(languageCatalog.Languages.Cast<object>().ToArray());

        sourceLanguageComboBox.SelectedItem = languageCatalog.Languages.SingleOrDefault(
            language => string.Equals(language.Code, "en", StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException("The configured language catalog must include English (en).");
        targetLanguageComboBox.SelectedItem = languageCatalog.Languages.SingleOrDefault(
            language => string.Equals(language.Code, "tr", StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException("The configured language catalog must include Turkish (tr).");
    }

    private void HandleInputsChanged(object? sender, EventArgs e)
    {
        if (isUpdatingLanguages || isClosing)
            return;

        requestVersion++;
        InvalidateActiveRequest();
        ResetSuccessfulTranslation();
        translatedTextBox.Clear();
        statusLabel.Text = "Ready.";
        UpdateByteCount();
        UpdateSourceTextDirection();
    }

    private void InvalidateActiveRequest()
    {
        if (activeRequestCancellation is null)
            return;

        activeRequestCancellation.Cancel();
        activeRequestCancellation = null;
        SetBusy(false);
    }

    private void CancelCurrentRequest()
    {
        var requestCancellation = activeRequestCancellation;
        if (requestCancellation is null)
            return;

        cancelButton.Enabled = false;
        statusLabel.Text = "Cancelling translation...";
        requestCancellation.Cancel();
    }

    private void ClearFields()
    {
        sourceTextBox.Clear();
        translatedTextBox.Clear();
        ResetSuccessfulTranslation();
        statusLabel.Text = "Ready.";
    }

    private void SwapLanguages()
    {
        var sourceLanguage = sourceLanguageComboBox.SelectedItem;
        var targetLanguage = targetLanguageComboBox.SelectedItem;

        isUpdatingLanguages = true;
        sourceLanguageComboBox.SelectedItem = targetLanguage;
        targetLanguageComboBox.SelectedItem = sourceLanguage;
        isUpdatingLanguages = false;

        HandleInputsChanged(this, EventArgs.Empty);
    }

    private void UpdateByteCount()
    {
        try
        {
            byteCountLabel.Text = $"UTF-8 bytes: {StrictUtf8.GetByteCount(sourceTextBox.Text)} / {MaxUtf8Bytes}";
        }
        catch (EncoderFallbackException)
        {
            byteCountLabel.Text = $"UTF-8 bytes: invalid / {MaxUtf8Bytes}";
        }
    }

    private void UpdateSourceTextDirection() =>
        sourceTextBox.RightToLeft = ContainsArabicText(sourceTextBox.Text) ? RightToLeft.Yes : RightToLeft.No;

    private void UpdateTranslatedTextDirection() =>
        translatedTextBox.RightToLeft = ContainsArabicText(translatedTextBox.Text) ? RightToLeft.Yes : RightToLeft.No;

    private void SetBusy(bool isBusy)
    {
        translateButton.Enabled = !isBusy;
        cancelButton.Enabled = isBusy;
    }

    internal async Task SaveCurrentTranslationToHistoryAsync()
    {
        var request = lastSuccessfulRequest;
        var translatedText = lastSuccessfulTranslation;
        if (request is null || string.IsNullOrWhiteSpace(translatedText) || isClosing)
            return;

        var version = requestVersion;
        saveHistoryButton.Enabled = false;
        statusLabel.Text = "Saving translation locally...";
        try
        {
            await historyRepository.SaveAsync(new TranslationHistoryItem(
                Guid.NewGuid(),
                request.SourceText,
                translatedText,
                request.SourceLanguageCode,
                request.TargetLanguageCode,
                DateTimeOffset.UtcNow));
            if (!isClosing && requestVersion == version)
                statusLabel.Text = "Translation saved locally.";
        }
        catch (InvalidDataException)
        {
            if (!isClosing && requestVersion == version)
            {
                statusLabel.Text =
                    "History could not be saved because its file is damaged or from an unsupported version. Clear history explicitly to remove it.";
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            if (!isClosing && requestVersion == version)
                statusLabel.Text = "Could not save translation history locally.";
        }
        finally
        {
            if (!isClosing && requestVersion == version)
                saveHistoryButton.Enabled = lastSuccessfulRequest is not null;
        }
    }

    internal void StartSpeakingCurrentTranslation()
    {
        var request = lastSuccessfulRequest;
        var translatedText = lastSuccessfulTranslation;
        if (request is null || string.IsNullOrWhiteSpace(translatedText) || isClosing)
            return;

        stopSpeakingButton.Enabled = false;
        var result = textToSpeechService.StartSpeaking(translatedText, request.TargetLanguageCode);
        switch (result)
        {
            case SpeechOperationResult.Started:
                stopSpeakingButton.Enabled = true;
                statusLabel.Text = "Reading the translation aloud with a local Windows voice.";
                break;
            case SpeechOperationResult.NoCompatibleVoice:
                statusLabel.Text =
                    $"No installed speech voice supports {targetLanguageComboBox.Text}.";
                break;
            default:
                statusLabel.Text = "Local speech is unavailable on this device.";
                break;
        }
    }

    internal void StopSpeaking()
    {
        var result = textToSpeechService.StopSpeaking();
        if (result == SpeechOperationResult.Stopped)
        {
            stopSpeakingButton.Enabled = false;
            statusLabel.Text = "Speech stopped.";
        }
        else
        {
            statusLabel.Text = "Could not stop local speech.";
        }
    }

    private void OpenHistory()
    {
        if (isClosing)
            return;

        using var historyForm = new HistoryForm(historyRepository);
        historyForm.ShowDialog(this);
    }

    private void ResetSuccessfulTranslation()
    {
        lastSuccessfulRequest = null;
        lastSuccessfulTranslation = null;
        saveHistoryButton.Enabled = false;
        speakButton.Enabled = false;
    }

    private bool IsCurrentRequest(long version, CancellationTokenSource requestCancellation) =>
        !isClosing &&
        requestVersion == version &&
        ReferenceEquals(activeRequestCancellation, requestCancellation);

    private static string ValidationMessage(ValidationIssue issue) => issue switch
    {
        ValidationIssue.TextRequired => "Enter text to translate.",
        ValidationIssue.TextTooLong => $"Text exceeds the {MaxUtf8Bytes}-byte UTF-8 limit.",
        ValidationIssue.UnsupportedSourceLanguage => "The selected source language is not supported.",
        ValidationIssue.UnsupportedTargetLanguage => "The selected target language is not supported.",
        ValidationIssue.IdenticalLanguages => "Choose different source and target languages.",
        ValidationIssue.InvalidUnicode => "The text contains invalid Unicode characters.",
        _ => "Check the text and language selections."
    };

    private static string ErrorMessage(TranslationError error) => error switch
    {
        TranslationError.Validation => "Check the text. MyMemory accepts one paragraph of up to 500 UTF-8 bytes.",
        TranslationError.Network => "Could not connect to MyMemory. Check your internet connection and try again.",
        TranslationError.Timeout => "MyMemory did not respond in time. Try again later.",
        TranslationError.Cancelled => "Translation cancelled.",
        TranslationError.RateLimited => "MyMemory's rate limit was reached. Wait before trying again.",
        TranslationError.ProviderRejected => "MyMemory could not translate this request. Try again later.",
        TranslationError.InvalidResponse => "MyMemory returned an invalid response. Try again later.",
        TranslationError.Unexpected => "An unexpected translation error occurred. Please try again.",
        _ => "Translation failed. Please try again."
    };

    private static bool ContainsArabicText(string text) => text.Any(character =>
        character is >= '\u0600' and <= '\u08FF' or
        >= '\uFB50' and <= '\uFDFF' or
        >= '\uFE70' and <= '\uFEFF');
}
