using LifeCoachAI.Core;
using LifeCoachAI.Data;

namespace LifeCoachAI.Services;

public sealed class HealthQueryService : IHealthQueryService
{
    public HealthSnapshot GetPeriod(int userId, DateTime start, DateTime end,
        bool includeAllWeights = false)
    {
        using var db = new AppDbContext();
        var weights = db.WeightRecords.Where(x => x.UserId == userId);
        if (!includeAllWeights)
            weights = weights.Where(x => x.Date >= start && x.Date < end);

        return new HealthSnapshot(
            db.NutritionRecords.Where(x => x.UserId == userId && x.Date >= start && x.Date < end).ToList(),
            db.WaterRecords.Where(x => x.UserId == userId && x.Date >= start && x.Date < end).ToList(),
            db.SleepRecords.Where(x => x.UserId == userId && x.Date >= start && x.Date < end).ToList(),
            db.ExerciseRecords.Where(x => x.UserId == userId && x.Date >= start && x.Date < end).ToList(),
            weights.OrderBy(x => x.Date).ThenBy(x => x.Id).ToList(),
            db.Goals.Where(x => x.UserId == userId).ToList());
    }
}
