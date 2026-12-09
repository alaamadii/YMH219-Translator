namespace Translator.Core.Models;

public sealed record TranslationRequest(string SourceText, string SourceLanguageCode, string TargetLanguageCode)
{
    public override string ToString() => "TranslationRequest (text omitted)";
}
