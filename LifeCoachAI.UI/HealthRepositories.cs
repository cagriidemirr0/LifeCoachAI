using LifeCoachAI.Core;

namespace LifeCoachAI.UI;

// Typed dependencies, constructed once at the composition root.
public sealed record HealthRepositories(
    IRepository<NutritionRecord> Nutrition,
    IRepository<WaterRecord> Water,
    IRepository<WeightRecord> Weight,
    IRepository<SleepRecord> Sleep,
    IRepository<ExerciseRecord> Exercise);
