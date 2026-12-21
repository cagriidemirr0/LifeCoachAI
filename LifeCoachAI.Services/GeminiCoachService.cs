using System.Net.Http.Json;
using System.Text.Json;
using LifeCoachAI.Data;

namespace LifeCoachAI.Services;

public interface IAICoachService
{
    Task<string> AskAsync(int userId, string question);
}

public class GeminiCoachService : IAICoachService
{
    private static readonly HttpClient client = new()
    {
        Timeout = TimeSpan.FromSeconds(90)
    };

    public async Task<string> AskAsync(int userId, string question)
    {
        var key = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

        if (string.IsNullOrWhiteSpace(key))
            throw new Exception("Gemini API anahtarı tanımlanmamış.");

        using var db = new AppDbContext();

        var since = DateTime.Today.AddDays(-6);

        var nutrition = db.NutritionRecords
            .Where(x => x.UserId == userId && x.Date >= since)
            .ToList();

        var water = db.WaterRecords
            .Where(x => x.UserId == userId && x.Date >= since)
            .ToList();

        var sleep = db.SleepRecords
            .Where(x => x.UserId == userId && x.Date >= since)
            .ToList();

        var exercise = db.ExerciseRecords
            .Where(x => x.UserId == userId && x.Date >= since)
            .ToList();

        var weight = db.WeightRecords
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.Date)
            .ThenByDescending(x => x.Id)
            .FirstOrDefault();

        var profile = db.Users.Find(userId);

        var goals = db.Goals
            .Where(x => x.UserId == userId && !x.IsCompleted)
            .ToList();

        var prompt = $"""
        Sen LifeCoach AI isimli bir yapay zeka destekli yaşam koçusun.
        Türkçe, anlaşılır, profesyonel ve destekleyici cevaplar ver.
        Tıbbi tanı koyma, ilaç önerme veya aşırı diyet önerme.
        Eksik kayıtları sıfır tüketim olarak yorumlama.
        Gerektiğinde sağlık uzmanına danışılmasını öner.

        Aşağıdaki veriler son yedi günün kayıt toplamlarıdır.

        Boy: {profile?.HeightCm} cm
        Hedef kilo: {profile?.TargetWeight} kg
        Son kilo kaydı: {weight?.Kilograms} kg
        Kaydedilen kalori: {nutrition.Sum(x => x.Calories)} kcal
        Kaydedilen protein: {nutrition.Sum(x => x.Protein)} g
        Kaydedilen su: {water.Sum(x => x.Milliliters)} ml
        Kaydedilen uyku: {sleep.Sum(x => x.Hours)} saat
        Kaydedilen egzersiz: {exercise.Sum(x => x.Minutes)} dakika

        Beslenme kaydı sayısı: {nutrition.Count}
        Su kaydı sayısı: {water.Count}
        Uyku kaydı sayısı: {sleep.Count}
        Egzersiz kaydı sayısı: {exercise.Count}

        Aktif hedefler: {string.Join(", ", goals.Select(x => x.Title))}

        Kullanıcı sorusu: {question}
        """;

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
