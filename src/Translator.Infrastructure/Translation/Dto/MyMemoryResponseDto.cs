using System.Text.Json.Serialization;

namespace Translator.Infrastructure.Translation.Dto;

internal sealed class MyMemoryResponseDto
{
    [JsonPropertyName("responseData")]
    public MyMemoryResponseDataDto? ResponseData { get; init; }

    [JsonPropertyName("responseStatus")]
    public int? ResponseStatus { get; init; }
}
