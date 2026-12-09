namespace Translator.Core.Models;

public sealed class TranslationResult
{
    private TranslationResult(string? text, string? provider, string? source, string? target, TranslationError? error)
    {
        TranslatedText = text;
        Provider = provider;
        SourceLanguageCode = source;
        TargetLanguageCode = target;
        Error = error;
    }

    public bool IsSuccess => Error is null;
    public string? TranslatedText { get; }
    public string? Provider { get; }
    public string? SourceLanguageCode { get; }
    public string? TargetLanguageCode { get; }
    public TranslationError? Error { get; }

    public static TranslationResult Success(string text, string provider, string source, string target)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        ArgumentException.ThrowIfNullOrWhiteSpace(provider);
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        ArgumentException.ThrowIfNullOrWhiteSpace(target);
        return new(text, provider, source, target, null);
    }

    public static TranslationResult Failure(TranslationError error)
    {
        if (!Enum.IsDefined(error)) throw new ArgumentOutOfRangeException(nameof(error));
        return new(null, null, null, null, error);
    }
}
