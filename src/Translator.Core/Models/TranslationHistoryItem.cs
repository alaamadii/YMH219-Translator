namespace Translator.Core.Models;

public sealed record TranslationHistoryItem
{
    public TranslationHistoryItem(
        Guid id,
        string sourceText,
        string translatedText,
        string sourceLanguageCode,
        string targetLanguageCode,
        DateTimeOffset createdAtUtc)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("A history item requires an identifier.", nameof(id));
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceText);
        ArgumentException.ThrowIfNullOrWhiteSpace(translatedText);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceLanguageCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetLanguageCode);
        if (createdAtUtc == default)
            throw new ArgumentException("A history item requires a creation timestamp.", nameof(createdAtUtc));

        Id = id;
        SourceText = sourceText;
        TranslatedText = translatedText;
        SourceLanguageCode = sourceLanguageCode;
        TargetLanguageCode = targetLanguageCode;
        CreatedAtUtc = createdAtUtc.ToUniversalTime();
    }

    public Guid Id { get; }
    public string SourceText { get; }
    public string TranslatedText { get; }
    public string SourceLanguageCode { get; }
    public string TargetLanguageCode { get; }
    public DateTimeOffset CreatedAtUtc { get; }

    public override string ToString() =>
        $"TranslationHistoryItem ({SourceLanguageCode}->{TargetLanguageCode}; text omitted)";
}
