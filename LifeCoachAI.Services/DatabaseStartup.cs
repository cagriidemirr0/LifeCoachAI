using LifeCoachAI.Data;

namespace LifeCoachAI.Services;

public static class DatabaseStartup
{
    public static void Initialize()
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();
    }
}
