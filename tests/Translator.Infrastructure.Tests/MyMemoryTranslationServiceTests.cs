using System.Net;
using System.Text;
using System.IO;
using Translator.Core.Models;
using Translator.Core.Services;
using Translator.Infrastructure.Translation;
using Xunit;

namespace Translator.Infrastructure.Tests;

public sealed class MyMemoryTranslationServiceTests
{
    private const string SuccessfulResponse =
        """{"responseData":{"translatedText":"Merhaba","match":1},"responseStatus":200}""";

    [Fact]
    public async Task TranslateAsync_EncodesQueryAndReturnsValidatedTranslation()
    {
        Uri? requestUri = null;
        var handler = new DelegateHandler((request, _) =>
        {
            requestUri = request.RequestUri;
            return Task.FromResult(JsonResponse(HttpStatusCode.OK, SuccessfulResponse));
        });
        using var client = CreateClient(handler);
        var service = CreateService(client);

        var result = await service.TranslateAsync(new("Hi & مرحبا?", " EN ", "TR"));

        Assert.True(result.IsSuccess);
        Assert.Equal("Merhaba", result.TranslatedText);
        Assert.Equal("MyMemory", result.Provider);
        Assert.Equal("en", result.SourceLanguageCode);
        Assert.Equal("tr", result.TargetLanguageCode);
        Assert.Equal(
            "?q=Hi%20%26%20%D9%85%D8%B1%D8%AD%D8%A8%D8%A7%3F&langpair=en%7Ctr",
            requestUri?.Query);
    }

    [Fact]
    public async Task TranslateAsync_DoesNotSendInvalidOrMultiParagraphRequests()
    {
        var sendCount = 0;
        var handler = new DelegateHandler((_, _) =>
        {
            sendCount++;
            return Task.FromResult(JsonResponse(HttpStatusCode.OK, SuccessfulResponse));
        });
        using var client = CreateClient(handler);
        var service = CreateService(client);

        var invalidLanguage = await service.TranslateAsync(new("Hello", "xx", "tr"));
        var overLimit = await service.TranslateAsync(new(new string('a', 501), "en", "tr"));
        var multipleParagraphs = await service.TranslateAsync(new("First paragraph.\n\nSecond paragraph.", "en", "tr"));

        Assert.Equal(TranslationError.Validation, invalidLanguage.Error);
        Assert.Equal(TranslationError.Validation, overLimit.Error);
        Assert.Equal(TranslationError.Validation, multipleParagraphs.Error);
        Assert.Equal(0, sendCount);
    }

    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests, TranslationError.RateLimited)]
    [InlineData(HttpStatusCode.ServiceUnavailable, TranslationError.ProviderRejected)]
    [InlineData(HttpStatusCode.BadRequest, TranslationError.ProviderRejected)]
    public async Task TranslateAsync_MapsHttpFailures(
        HttpStatusCode statusCode,
        TranslationError expectedError)
    {
        var handler = new DelegateHandler((_, _) =>
            Task.FromResult(JsonResponse(statusCode, "{}")));
        using var client = CreateClient(handler);
        var service = CreateService(client);

        var result = await service.TranslateAsync(new("Hello", "en", "tr"));

        Assert.Equal(expectedError, result.Error);
        Assert.Null(result.TranslatedText);
    }

    [Fact]
    public async Task TranslateAsync_MapsProviderRejection()
    {
        var handler = new DelegateHandler((_, _) =>
            Task.FromResult(JsonResponse(
                HttpStatusCode.OK,
                """{"responseStatus":403,"responseDetails":"Unsupported pair"}""")));
        using var client = CreateClient(handler);
        var service = CreateService(client);

        var result = await service.TranslateAsync(new("Hello", "en", "tr"));

        Assert.Equal(TranslationError.ProviderRejected, result.Error);
        Assert.Null(result.TranslatedText);
    }

    [Theory]
    [InlineData("""{"responseStatus":403,"responseDetails":"Unsupported pair"}""", TranslationError.ProviderRejected)]
    [InlineData("{", TranslationError.InvalidResponse)]
    [InlineData("""{"responseStatus":200}""", TranslationError.InvalidResponse)]
    [InlineData("""{"responseStatus":200,"responseData":{"translatedText":" "}}""", TranslationError.InvalidResponse)]
    [InlineData("""{"responseData":{"translatedText":"Merhaba"}}""", TranslationError.InvalidResponse)]
    public async Task TranslateAsync_ValidatesProviderPayload(
        string payload,
        TranslationError expectedError)
    {
        var handler = new DelegateHandler((_, _) =>
            Task.FromResult(JsonResponse(HttpStatusCode.OK, payload)));
        using var client = CreateClient(handler);
        var service = CreateService(client);

        var result = await service.TranslateAsync(new("Hello", "en", "tr"));

        Assert.Equal(expectedError, result.Error);
        Assert.Null(result.TranslatedText);
    }

    [Fact]
    public async Task TranslateAsync_MapsNetworkFailure()
    {
        var handler = new DelegateHandler((_, _) => throw new HttpRequestException());
        using var client = CreateClient(handler);
        var service = CreateService(client);

        var result = await service.TranslateAsync(new("Hello", "en", "tr"));

        Assert.Equal(TranslationError.Network, result.Error);
    }

    [Fact]
    public async Task TranslateAsync_MapsResponseBodyReadFailure()
    {
        var handler = new DelegateHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new FailingContent()
            }));
        using var client = CreateClient(handler);
        var service = CreateService(client);

        var result = await service.TranslateAsync(new("Hello", "en", "tr"));

        Assert.Equal(TranslationError.Network, result.Error);
        Assert.Null(result.TranslatedText);
    }

    [Fact]
    public async Task TranslateAsync_MapsCallerCancellation()
    {
        var sendStarted = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var handler = new DelegateHandler(async (_, cancellationToken) =>
        {
            sendStarted.TrySetResult(true);
            await Task.Delay(Timeout.Infinite, cancellationToken);
            return JsonResponse(HttpStatusCode.OK, SuccessfulResponse);
        });
        using var client = CreateClient(handler);
        var service = CreateService(client);
        using var cancellation = new CancellationTokenSource();

        var translation = service.TranslateAsync(new("Hello", "en", "tr"), cancellation.Token);
        await sendStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));
        cancellation.Cancel();
        var result = await translation;

        Assert.Equal(TranslationError.Cancelled, result.Error);
    }

    [Fact]
    public async Task TranslateAsync_MapsHttpClientTimeout()
    {
        var handler = new DelegateHandler(async (_, cancellationToken) =>
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
            return JsonResponse(HttpStatusCode.OK, SuccessfulResponse);
        });
        using var client = CreateClient(handler, TimeSpan.FromMilliseconds(100));
        var service = CreateService(client);

        var result = await service.TranslateAsync(new("Hello", "en", "tr"));

        Assert.Equal(TranslationError.Timeout, result.Error);
    }

    private static HttpClient CreateClient(HttpMessageHandler handler, TimeSpan? timeout = null) =>
        new(handler) { Timeout = timeout ?? TimeSpan.FromSeconds(5) };

    private static MyMemoryTranslationService CreateService(HttpClient client) =>
        new(client, new LanguageCatalog(new[]
        {
            new Language("en", "English"),
            new Language("tr", "Turkish")
        }));

    private static HttpResponseMessage JsonResponse(HttpStatusCode statusCode, string payload) =>
        new(statusCode)
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json")
        };

    private sealed class DelegateHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder;

        public DelegateHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder)
        {
            this.responder = responder;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) =>
            responder(request, cancellationToken);
    }

    private sealed class FailingContent : HttpContent
    {
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) =>
            Task.FromException(new IOException("Synthetic response-body read failure."));

        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }
    }
}
