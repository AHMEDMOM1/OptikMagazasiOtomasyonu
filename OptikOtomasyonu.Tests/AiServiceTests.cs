using System.Net;
using System.Net.Http;
using OptikOtomasyonu.Entities;
using OptikOtomasyonu.Services;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace OptikOtomasyonu.Tests;

public sealed class AiServiceTests : IDisposable
{
    private readonly Dictionary<string, string> _keys = new[] { "NVIDIA_API_KEY", "FREELLMAPI_API_KEY", "GEMINI_API_KEY" }
        .ToDictionary(k => k, Environment.GetEnvironmentVariable);

    public AiServiceTests()
    {
        foreach (string key in _keys.Keys) Environment.SetEnvironmentVariable(key, null);
    }

    [Fact]
    public async Task UnconfiguredAssistantUsesOfflineAdviceWithoutNetworkCalls()
    {
        var handler = new FakeHandler(_ => throw new InvalidOperationException("Network must not be used"));
        using var http = new HttpClient(handler);
        using var service = new GeminiOptikAsistanServisi(http);
        string answer = await service.ReceteyeGoreOneriAlAsync(new GozRecetesi { SagSph = -5 }, "Kare");
        Assert.Contains("Offline assistant advice", answer);
        Assert.Contains("1.67", answer);
        Assert.Contains("Round or oval", answer);
        Assert.Equal(answer, await service.ReceteyeGoreOneriAlAsync(new GozRecetesi { SagSph = -5 }, "Square"));
        Assert.Equal(
            await service.ReceteyeGoreOneriAlAsync(new GozRecetesi(), "Dikdörtgen"),
            await service.ReceteyeGoreOneriAlAsync(new GozRecetesi(), "Long"));
        Assert.Equal(
            await service.ReceteyeGoreOneriAlAsync(new GozRecetesi(), "Uzun"),
            await service.ReceteyeGoreOneriAlAsync(new GozRecetesi(), "Long"));
        Assert.Contains("Online store analysis is unavailable", await service.MagazaSorusuSorAsync("Stock?", "Products: 3"));
        Assert.Equal(0, handler.Calls);
    }

    [Fact]
    public async Task PrimaryResponseIsReturnedAndGeminiIsNotCalled()
    {
        Environment.SetEnvironmentVariable("NVIDIA_API_KEY", "test-only");
        var handler = new FakeHandler(request =>
        {
            Assert.Contains("professional English", request.Content.ReadAsStringAsync().GetAwaiter().GetResult());
            return Json("{\"choices\":[{\"message\":{\"content\":\"Advice\"}}]}");
        });
        using var http = new HttpClient(handler);
        using var service = new GeminiOptikAsistanServisi(http);
        Assert.Equal("Advice", await service.MagazaSorusuSorAsync("Stock?", "3"));
        Assert.Equal(1, handler.Calls);
    }

    [Theory]
    [InlineData("malformed")]
    [InlineData("{\"choices\":[{\"message\":{\"content\":\" \"}}]}")]
    public async Task InvalidPrimaryResponseFallsBackToGemini(string primary)
    {
        Environment.SetEnvironmentVariable("NVIDIA_API_KEY", "test-only");
        Environment.SetEnvironmentVariable("GEMINI_API_KEY", "test-only");
        var handler = new FakeHandler(request => Json(request.RequestUri.Host == "generativelanguage.googleapis.com"
            ? "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Gemini advice\"}]}}]}"
            : primary));
        using var http = new HttpClient(handler);
        using var service = new GeminiOptikAsistanServisi(http);
        Assert.Equal("Gemini advice", await service.MagazaSorusuSorAsync("Stock?", "3"));
        Assert.Equal(2, handler.Calls);
    }

    [Fact]
    public async Task ServiceFailureFallsBackToLocalPrescriptionAdvice()
    {
        Environment.SetEnvironmentVariable("GEMINI_API_KEY", "test-only");
        using var http = new HttpClient(new FakeHandler(_ => throw new HttpRequestException("Offline")));
        using var service = new GeminiOptikAsistanServisi(http);
        Assert.Contains("Offline assistant advice", await service.ReceteyeGoreOneriAlAsync(new GozRecetesi { SagSph = -7 }, "Oval"));
    }

    private static HttpResponseMessage Json(string body) => new(HttpStatusCode.OK) { Content = new StringContent(body) };

    public void Dispose()
    {
        foreach (var key in _keys) Environment.SetEnvironmentVariable(key.Key, key.Value);
    }

    private sealed class FakeHandler(Func<HttpRequestMessage, HttpResponseMessage> response) : HttpMessageHandler
    {
        public int Calls { get; private set; }
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult(response(request));
        }
    }
}
