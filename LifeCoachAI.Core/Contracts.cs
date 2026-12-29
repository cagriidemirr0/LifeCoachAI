namespace LifeCoachAI.Core;

public interface IRepository<T> where T : HealthRecord
{
    List<T> GetAll(int userId);
    void Add(T record);
    void Update(T record);
    void Delete(int id, int userId);
}

public interface IAICoachService
{
    string ProviderName { get; }
    Task<string> AskAsync(int userId, string question);
}

public interface IAuthService
{
    User Register(string name, string email, string password);
    User? Login(string email, string password);
}

public interface IGoalService
{
    List<Goal> GetAll(int userId);
    void Save(int userId, int? id, string title, DateTime targetDate, bool completed);
    void Delete(int userId, int id);
}

public interface IProfileService
{
    void Update(User user, string name, double height, double target);
    WeightRecord? GetLatestWeight(int userId);
}

public sealed record HealthSnapshot(
    List<NutritionRecord> Nutrition,
    List<WaterRecord> Water,
    List<SleepRecord> Sleep,
    List<ExerciseRecord> Exercise,
    List<WeightRecord> Weights,
    List<Goal> Goals);

public interface IHealthQueryService
{
    HealthSnapshot GetPeriod(int userId, DateTime start, DateTime end,
        bool includeAllWeights = false);
}

public interface ICoachContextBuilder
{
    string Build(int userId, string question);
}
