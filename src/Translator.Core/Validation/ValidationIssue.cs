namespace Translator.Core.Validation;

public enum ValidationIssue
{
    TextRequired, TextTooLong, UnsupportedSourceLanguage,
    UnsupportedTargetLanguage, IdenticalLanguages, InvalidUnicode
}
