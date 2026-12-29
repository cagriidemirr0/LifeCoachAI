using LifeCoachAI.Core;
using LifeCoachAI.Data;

namespace LifeCoachAI.Services;

public sealed class GoalService : IGoalService
{
    public List<Goal> GetAll(int userId)
    {
        using var db = new AppDbContext();
        return db.Goals.Where(x => x.UserId == userId)
            .OrderBy(x => x.TargetDate).ToList();
    }

    public void Save(int userId, int? id, string title, DateTime targetDate, bool completed)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Hedef adı boş olamaz.");

        using var db = new AppDbContext();
        Goal goal;
        if (id.HasValue)
            goal = db.Goals.FirstOrDefault(x => x.Id == id.Value && x.UserId == userId)
                ?? throw new InvalidOperationException("Hedef seçin.");
        else
        {
            goal = new Goal { UserId = userId };
            db.Goals.Add(goal);
        }

        goal.Title = title.Trim();
        goal.TargetDate = targetDate.Date;
        goal.IsCompleted = completed;
        db.SaveChanges();
    }

    public void Delete(int userId, int id)
    {
        using var db = new AppDbContext();
        var goal = db.Goals.FirstOrDefault(x => x.Id == id && x.UserId == userId)
            ?? throw new InvalidOperationException("Hedef seçin.");
        db.Goals.Remove(goal);
        db.SaveChanges();
    }
}
