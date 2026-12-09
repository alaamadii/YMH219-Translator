using System.Text.Json.Serialization;

namespace Translator.Infrastructure.Translation.Dto;

internal sealed class MyMemoryResponseDataDto
{
    [JsonPropertyName("translatedText")]
    public string? TranslatedText { get; init; }
}
