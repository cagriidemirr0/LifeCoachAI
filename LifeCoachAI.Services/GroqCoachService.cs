using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json;
using LifeCoachAI.Data;

namespace LifeCoachAI.Services;

public class GroqCoachService : IAICoachService
{
    private static readonly HttpClient client = new()
    {
        Timeout = TimeSpan.FromSeconds(40)
    };

    public async Task<string> AskAsync(int userId, string question)
    {
        var key = ApiKeyStore.Load() ?? Environment.GetEnvironmentVariable("GROQ_API_KEY");

        if (string.IsNullOrWhiteSpace(key))
            throw new Exception("Groq API anahtarı tanımlanmamış.");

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

        var systemPrompt = """
        Sen LifeCoach AI isimli profesyonel bir yapay zeka yaşam koçusun.

        Her zaman Türkçe cevap ver.
        Kullanıcının kayıtlarına göre kişiselleştirilmiş öneriler sun.
        Beslenme, su, uyku, kilo ve egzersiz konularında yardımcı ol.
        Cevaplarını anlaşılır başlıklarla düzenle.
        Tıbbi tanı koyma ve ilaç önerme.
        Aşırı diyet veya sağlıksız kilo kaybı önerme.
        Eksik kayıtları sıfır tüketim olarak yorumlama.
        Gerektiğinde sağlık uzmanına danışılmasını öner.
        """;

        var userPrompt = $"""
        Kullanıcının mevcut bilgileri:

        Boy: {profile?.HeightCm} cm
        Hedef kilo: {profile?.TargetWeight} kg
        Son kilo: {weight?.Kilograms} kg

        Son 7 günlük kayıt toplamları:

        Kalori: {nutrition.Sum(x => x.Calories)} kcal
        Protein: {nutrition.Sum(x => x.Protein)} g
        Su: {water.Sum(x => x.Milliliters)} ml
        Uyku: {sleep.Sum(x => x.Hours)} saat
        Egzersiz: {exercise.Sum(x => x.Minutes)} dakika

        Beslenme kayıt sayısı: {nutrition.Count}
        Su kayıt sayısı: {water.Count}
        Uyku kayıt sayısı: {sleep.Count}
        Egzersiz kayıt sayısı: {exercise.Count}

        Aktif hedefler:
        {string.Join(", ", goals.Select(x => x.Title))}

        Kullanıcının sorusu:
        {question}
        """;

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

