using Translator.Core.Models;
using Translator.Core.Services;
using Translator.Core.Validation;
using Xunit;

namespace Translator.Core.Tests;

public class DomainTests
{
    private static LanguageCatalog Catalog() => new(new[] { new Language("en", "English"), new Language("tr", "Turkish"), new Language("ar", "Arabic") });
    private static TranslationValidator Validator(int limit = 10) => new(Catalog(), limit);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void RejectsBlankText(string? text) =>
        Assert.Contains(ValidationIssue.TextRequired, Validator().Validate(new(text!, "en", "tr")));

    [Theory]
    [InlineData("hello")]
    [InlineData("مرحبا")]
    [InlineData("Türkçe")]
    public void AcceptsValidUnicode(string text) =>
        Assert.Empty(Validator().Validate(new(text, "en", "tr")));

    [Fact]
    public void RejectsUnsupportedLanguages()
    {
        var issues = Validator().Validate(new("hello", "xx", "yy"));
        Assert.Contains(ValidationIssue.UnsupportedSourceLanguage, issues);
        Assert.Contains(ValidationIssue.UnsupportedTargetLanguage, issues);
    }

    [Fact]
    public void RejectsSameLanguageIgnoringCaseAndWhitespace() =>
        Assert.Contains(ValidationIssue.IdenticalLanguages, Validator().Validate(new("hello", " EN ", "en")));

    [Fact]
    public void AcceptsExactUtf8Boundary() =>
        Assert.Empty(Validator(4).Validate(new("éé", "en", "tr")));

    [Fact]
    public void RejectsUtf8OverLimit() =>
        Assert.Contains(ValidationIssue.TextTooLong, Validator(3).Validate(new("éé", "en", "tr")));

    [Fact]
    public void RejectsInvalidUnicode() =>
        Assert.Contains(ValidationIssue.InvalidUnicode, Validator().Validate(new(new string((char)0xD800, 1), "en", "tr")));

    [Fact]
    public void RejectsNonPositiveLimit() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Validator(0));

    [Fact]
    public void CatalogNormalizesLookup() => Assert.True(Catalog().Contains(" EN "));

    [Fact]
    public void CatalogRejectsDuplicateCodes() =>
        Assert.Throws<ArgumentException>(() => new LanguageCatalog(new[] { new Language("en", "English"), new Language("EN", "Duplicate") }));

    [Fact]
    public void CatalogRequiresTwoLanguages() =>
        Assert.Throws<ArgumentException>(() => new LanguageCatalog(new[] { new Language("en", "English") }));

    [Fact]
    public void SuccessHasTextAndNoError()
    {
        var result = TranslationResult.Success("Merhaba", "fixture", "en", "tr");
        Assert.True(result.IsSuccess);
        Assert.Equal("Merhaba", result.TranslatedText);
        Assert.Null(result.Error);
    }

    [Fact]
    public void FailureHasNoTranslatedText()
    {
        var result = TranslationResult.Failure(TranslationError.Network);
        Assert.False(result.IsSuccess);
        Assert.Null(result.TranslatedText);
        Assert.Equal(TranslationError.Network, result.Error);
    }

    [Fact]
    public void RejectsBlankSuccessfulResult() =>
        Assert.Throws<ArgumentException>(() => TranslationResult.Success(" ", "fixture", "en", "tr"));

    [Fact]
    public void RequestStringDoesNotExposeInput() =>
        Assert.DoesNotContain("private sample", new TranslationRequest("private sample", "en", "tr").ToString());
}
