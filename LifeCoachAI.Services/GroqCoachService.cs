using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json;
using LifeCoachAI.Core;

namespace LifeCoachAI.Services;

public class GroqCoachService : IAICoachService
{
    private readonly ICoachContextBuilder contextBuilder;
    public string ProviderName => "Groq";

    public GroqCoachService(ICoachContextBuilder contextBuilder)
    {
        this.contextBuilder = contextBuilder;
    }

    private static readonly HttpClient client = new()
    {
        Timeout = TimeSpan.FromSeconds(40)
    };

    public async Task<string> AskAsync(int userId, string question)
    {
        var key = ApiKeyStore.Load() ?? Environment.GetEnvironmentVariable("GROQ_API_KEY");

        if (string.IsNullOrWhiteSpace(key))
            throw new Exception("Groq API anahtarı tanımlanmamış.");

        var systemPrompt = CoachContextBuilder.SystemPrompt;
        var userPrompt = contextBuilder.Build(userId, question);

        var model = Environment.GetEnvironmentVariable("GROQ_MODEL")
            ?? "openai/gpt-oss-20b";

        var body = new
        {
            model = model,
            messages = new[]
            {
                new
                {
                    role = "system",
                    content = systemPrompt
                },
                new
                {
                    role = "user",
                    content = userPrompt
                }
            },
            temperature = 0.6,
            max_completion_tokens = 4096
        };

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://api.groq.com/openai/v1/chat/completions");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", key);

        request.Content = JsonContent.Create(body);

        using var response = await client.SendAsync(request);

        var json = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(
                $"Groq API hatası: {(int)response.StatusCode} - {response.ReasonPhrase}");
        }

        using var document = JsonDocument.Parse(json);

        var answer = document.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();

        return string.IsNullOrWhiteSpace(answer)
            ? "Yapay zekadan boş cevap alındı."
            : answer;
    }
}

