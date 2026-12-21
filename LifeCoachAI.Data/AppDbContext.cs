using Microsoft.EntityFrameworkCore;
using LifeCoachAI.Core;

namespace LifeCoachAI.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<NutritionRecord> NutritionRecords => Set<NutritionRecord>();
    public DbSet<WaterRecord> WaterRecords => Set<WaterRecord>();
    public DbSet<WeightRecord> WeightRecords => Set<WeightRecord>();
    public DbSet<SleepRecord> SleepRecords => Set<SleepRecord>();
    public DbSet<ExerciseRecord> ExerciseRecords => Set<ExerciseRecord>();
    public DbSet<Goal> Goals => Set<Goal>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "LifeCoachAI");

        Directory.CreateDirectory(folder);

        options.UseSqlite(
            $"Data Source={Path.Combine(folder, "lifecoach.db")}");
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<User>().HasIndex(x => x.Email).IsUnique();

        model.Entity<HealthRecord>().UseTptMappingStrategy();
        model.Entity<HealthRecord>().ToTable("HealthRecords");

        model.Entity<NutritionRecord>().ToTable("NutritionRecords");
        model.Entity<WaterRecord>().ToTable("WaterRecords");
        model.Entity<WeightRecord>().ToTable("WeightRecords");
        model.Entity<SleepRecord>().ToTable("SleepRecords");
        model.Entity<ExerciseRecord>().ToTable("ExerciseRecords");

        model.Entity<Goal>().ToTable("Goals");
    }
}
