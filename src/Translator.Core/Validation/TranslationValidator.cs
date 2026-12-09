using System.Text;
using Translator.Core.Models;
using Translator.Core.Services;

namespace Translator.Core.Validation;

public sealed class TranslationValidator
{
    private static readonly UTF8Encoding Utf8 = new(false, true);
    private readonly LanguageCatalog catalog;
    private readonly int maxUtf8Bytes;

    public TranslationValidator(LanguageCatalog catalog, int maxUtf8Bytes)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxUtf8Bytes);
        this.catalog = catalog;
        this.maxUtf8Bytes = maxUtf8Bytes;
    }

    public IReadOnlyList<ValidationIssue> Validate(TranslationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var issues = new List<ValidationIssue>();
        if (string.IsNullOrWhiteSpace(request.SourceText))
            issues.Add(ValidationIssue.TextRequired);
        else
        {
            try
            {
                if (Utf8.GetByteCount(request.SourceText) > maxUtf8Bytes)
                    issues.Add(ValidationIssue.TextTooLong);
            }
            catch (EncoderFallbackException) { issues.Add(ValidationIssue.InvalidUnicode); }
        }

        var sourceSupported = catalog.Contains(request.SourceLanguageCode);
        var targetSupported = catalog.Contains(request.TargetLanguageCode);
        if (!sourceSupported) issues.Add(ValidationIssue.UnsupportedSourceLanguage);
        if (!targetSupported) issues.Add(ValidationIssue.UnsupportedTargetLanguage);
        if (sourceSupported && targetSupported &&
            string.Equals(request.SourceLanguageCode.Trim(), request.TargetLanguageCode.Trim(), StringComparison.OrdinalIgnoreCase))
            issues.Add(ValidationIssue.IdenticalLanguages);
        return issues.AsReadOnly();
    }
}
