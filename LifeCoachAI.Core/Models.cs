namespace LifeCoachAI.Core;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public double HeightCm { get; set; }
    public double TargetWeight { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public abstract class HealthRecord
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public abstract string GetSummary();
}

public class NutritionRecord : HealthRecord
{
    public string FoodName { get; set; } = "";
    public double Calories { get; set; }
    public double Protein { get; set; }
    public override string GetSummary() => $"{FoodName}: {Calories} kcal";
}

public class WaterRecord : HealthRecord
{
    public double Milliliters { get; set; }
    public override string GetSummary() => $"{Milliliters} ml";
}

public class WeightRecord : HealthRecord
{
    public double Kilograms { get; set; }
    public override string GetSummary() => $"{Kilograms} kg";
}

public class SleepRecord : HealthRecord
{
    public double Hours { get; set; }
    public override string GetSummary() => $"{Hours} saat";
}

public class ExerciseRecord : HealthRecord
{
    public string Activity { get; set; } = "";
    public int Minutes { get; set; }
    public double CaloriesBurned { get; set; }
    public override string GetSummary() => $"{Activity}: {Minutes} dk";
}

public class Goal
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public string Title { get; set; } = "";
    public DateTime TargetDate { get; set; }
    public bool IsCompleted { get; set; }
}
