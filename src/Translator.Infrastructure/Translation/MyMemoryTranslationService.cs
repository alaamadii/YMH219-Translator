using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Translator.Core.Interfaces;
using Translator.Core.Models;
using Translator.Core.Services;
using Translator.Core.Validation;
using Translator.Infrastructure.Translation.Dto;

namespace Translator.Infrastructure.Translation;

public sealed class MyMemoryTranslationService : ITranslationService
{
    private const int MaxUtf8Bytes = 500;
    private static readonly Uri Endpoint = new("https://api.mymemory.translated.net/get");
    private static readonly Regex ParagraphSeparator = new(@"\n[ \t]*\n", RegexOptions.CultureInvariant);

    private readonly HttpClient httpClient;
    private readonly LanguageCatalog languageCatalog;
    private readonly TranslationValidator validator;

    public MyMemoryTranslationService(HttpClient httpClient, LanguageCatalog languageCatalog)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(languageCatalog);
        if (httpClient.Timeout == Timeout.InfiniteTimeSpan)
            throw new ArgumentException("The HTTP client must have a finite timeout.", nameof(httpClient));

        this.httpClient = httpClient;
        this.languageCatalog = languageCatalog;
        validator = new TranslationValidator(languageCatalog, MaxUtf8Bytes);
    }

    public async Task<TranslationResult> TranslateAsync(
        TranslationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (cancellationToken.IsCancellationRequested)
            return TranslationResult.Failure(TranslationError.Cancelled);

        if (validator.Validate(request).Count > 0 || ContainsMultipleParagraphs(request.SourceText))
            return TranslationResult.Failure(TranslationError.Validation);

        var sourceCode = CanonicalCode(request.SourceLanguageCode);
        var targetCode = CanonicalCode(request.TargetLanguageCode);
        var requestUri = BuildRequestUri(request.SourceText, sourceCode, targetCode);

        try
        {
            using var httpRequest = new HttpRequestMessage(HttpMethod.Get, requestUri);
            using var response = await httpClient.SendAsync(
                httpRequest,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken).ConfigureAwait(false);

            if (response.StatusCode == HttpStatusCode.TooManyRequests)
                return TranslationResult.Failure(TranslationError.RateLimited);

            if (!response.IsSuccessStatusCode)
                return TranslationResult.Failure(TranslationError.ProviderRejected);

            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            MyMemoryResponseDto? providerResponse;
            try
            {
                providerResponse = JsonSerializer.Deserialize<MyMemoryResponseDto>(responseJson);
            }
            catch (JsonException)
            {
                return TranslationResult.Failure(TranslationError.InvalidResponse);
            }

            if (providerResponse is null || providerResponse.ResponseStatus is null)
                return TranslationResult.Failure(TranslationError.InvalidResponse);

            if (providerResponse.ResponseStatus != 200)
                return TranslationResult.Failure(TranslationError.ProviderRejected);

            var translatedText = providerResponse.ResponseData?.TranslatedText;
            if (string.IsNullOrWhiteSpace(translatedText))
                return TranslationResult.Failure(TranslationError.InvalidResponse);

            return TranslationResult.Success(
                translatedText,
                "MyMemory",
                sourceCode,
                targetCode);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return TranslationResult.Failure(TranslationError.Cancelled);
        }
        catch (OperationCanceledException)
        {
            return TranslationResult.Failure(TranslationError.Timeout);
        }
        catch (HttpRequestException)
        {
            return TranslationResult.Failure(TranslationError.Network);
        }
        catch (IOException)
        {
            return TranslationResult.Failure(TranslationError.Network);
        }
    }

    private string CanonicalCode(string requestedCode) =>
        languageCatalog.Languages
            .First(language => string.Equals(
                language.Code,
                requestedCode.Trim(),
                StringComparison.OrdinalIgnoreCase))
            .Code;

    private static string BuildRequestUri(string text, string sourceCode, string targetCode) =>
        $"{Endpoint}?q={Uri.EscapeDataString(text)}&langpair={Uri.EscapeDataString($"{sourceCode}|{targetCode}")}";

    private static bool ContainsMultipleParagraphs(string text)
    {
        var normalizedText = text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');
        return ParagraphSeparator.IsMatch(normalizedText);
    }
}
