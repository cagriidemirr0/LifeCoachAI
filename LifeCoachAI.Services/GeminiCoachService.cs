using System.Net.Http.Json;
using System.Text.Json;
using LifeCoachAI.Core;

namespace LifeCoachAI.Services;

public class GeminiCoachService : IAICoachService
{
    private readonly ICoachContextBuilder contextBuilder;
    public string ProviderName => "Gemini";

    public GeminiCoachService(ICoachContextBuilder contextBuilder)
    {
        this.contextBuilder = contextBuilder;
    }

    private static readonly HttpClient client = new()
    {
        Timeout = TimeSpan.FromSeconds(90)
    };

    public async Task<string> AskAsync(int userId, string question)
    {
        var key = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

        if (string.IsNullOrWhiteSpace(key))
            throw new Exception("Gemini API anahtarı tanımlanmamış.");

        var prompt = CoachContextBuilder.SystemPrompt + Environment.NewLine + contextBuilder.Build(userId, question);

        var body = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[] { new { text = prompt } }
                }
            }
        };

        var model = Environment.GetEnvironmentVariable("GEMINI_MODEL")
            ?? "gemini-2.5-flash";

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent");

        request.Headers.Add("x-goog-api-key", key);
        request.Content = JsonContent.Create(body);

        using var response = await client.SendAsync(request);

        var json = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(
                $"Gemini API hatası: {(int)response.StatusCode}. API anahtarını, modeli ve kullanım kotasını kontrol edin.");
        }

        using var document = JsonDocument.Parse(json);

        if (!document.RootElement.TryGetProperty("candidates", out var candidates)
            || candidates.GetArrayLength() == 0)
        {
            throw new Exception("Yapay zekadan cevap alınamadı.");
        }

        var parts = candidates[0]
            .GetProperty("content")
            .GetProperty("parts");

        var answer = string.Join(
            Environment.NewLine,
            parts.EnumerateArray()
                .Where(x => x.TryGetProperty("text", out _))
                .Select(x => x.GetProperty("text").GetString()));

        return string.IsNullOrWhiteSpace(answer)
            ? "Yapay zeka boş cevap döndürdü."
            : answer;
    }
}
