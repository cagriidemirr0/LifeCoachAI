using LifeCoachAI.Core;
using LifeCoachAI.Data;

namespace LifeCoachAI.Services;

public interface IRepository<T> where T : HealthRecord
{
    List<T> GetAll(int userId);
    void Add(T record);
    void Update(T record);
    void Delete(int id, int userId);
}

public class HealthRepository<T> : IRepository<T>
    where T : HealthRecord
{
    public List<T> GetAll(int userId)
    {
        using var db = new AppDbContext();

        return db.Set<T>()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.Date)
            .ToList();
    }

    public void Add(T record)
    {
        Validate(record);

        using var db = new AppDbContext();
        db.Set<T>().Add(record);
        db.SaveChanges();
    }

    public void Update(T record)
    {
        Validate(record);

        using var db = new AppDbContext();

        var existing = db.Set<T>().FirstOrDefault(
            x => x.Id == record.Id &&
                 x.UserId == record.UserId);

        if (existing == null)
            throw new Exception("Kayit bulunamadi.");

        db.Entry(existing).CurrentValues.SetValues(record);
        db.SaveChanges();
    }

    public void Delete(int id, int userId)
    {
        using var db = new AppDbContext();

        var record = db.Set<T>().FirstOrDefault(
            x => x.Id == id && x.UserId == userId);

        if (record == null)
            throw new Exception("Kayit bulunamadi.");

        db.Set<T>().Remove(record);
        db.SaveChanges();
    }

    private static void Validate(T record)
    {
        if (record.Date.Date > DateTime.Today)
            throw new Exception("Gelecek tarih secilemez.");

        bool valid = record switch
        {
            NutritionRecord n =>
                !string.IsNullOrWhiteSpace(n.FoodName)
                && n.Calories >= 0 && n.Calories <= 15000
                && n.Protein >= 0 && n.Protein <= 1000,

            WaterRecord w =>
                w.Milliliters > 0 && w.Milliliters <= 10000,

            WeightRecord w =>
                w.Kilograms >= 20 && w.Kilograms <= 500,

            SleepRecord s =>
                s.Hours > 0 && s.Hours <= 24,

            ExerciseRecord e =>
                !string.IsNullOrWhiteSpace(e.Activity)
                && e.Minutes > 0 && e.Minutes <= 1440
                && e.CaloriesBurned >= 0
                && e.CaloriesBurned <= 10000,

            _ => false
        };

        if (!valid)
            throw new Exception("Girilen degerleri kontrol edin.");
    }
}
