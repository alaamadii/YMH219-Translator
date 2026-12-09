using Translator.Core.Models;

namespace Translator.Core.Services;

/// <summary>Configured languages; provider support must be verified before production use.</summary>
public sealed class LanguageCatalog
{
    private readonly Dictionary<string, Language> languages = new(StringComparer.OrdinalIgnoreCase);
    public LanguageCatalog(IEnumerable<Language> supportedLanguages)
    {
        ArgumentNullException.ThrowIfNull(supportedLanguages);
        foreach (var language in supportedLanguages)
        {
            ArgumentNullException.ThrowIfNull(language);
            ArgumentException.ThrowIfNullOrWhiteSpace(language.Code);
            ArgumentException.ThrowIfNullOrWhiteSpace(language.DisplayName);
            var normalized = new Language(language.Code.Trim(), language.DisplayName.Trim());
            if (!languages.TryAdd(normalized.Code, normalized))
                throw new ArgumentException("Duplicate language code.", nameof(supportedLanguages));
        }
        if (languages.Count < 2) throw new ArgumentException("At least two languages are required.", nameof(supportedLanguages));
    }

    public IReadOnlyList<Language> Languages => Array.AsReadOnly(languages.Values.ToArray());
    public bool Contains(string? code) => !string.IsNullOrWhiteSpace(code) && languages.ContainsKey(code.Trim());
}
