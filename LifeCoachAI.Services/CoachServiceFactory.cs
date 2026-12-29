using LifeCoachAI.Core;

namespace LifeCoachAI.Services;

// Simple Factory: only the composition root chooses the concrete strategy.
public static class CoachServiceFactory
{
    public static IAICoachService Create(string? provider, ICoachContextBuilder contextBuilder)
    {
        return provider?.Trim().ToLowerInvariant() switch
        {
            null or "" or "groq" => new GroqCoachService(contextBuilder),
            "gemini" => new GeminiCoachService(contextBuilder),
            _ => throw new ArgumentException("Geçersiz yapay zekâ sağlayıcısı. groq veya gemini kullanın.")
        };
    }
}
