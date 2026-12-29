using LifeCoachAI.Core;
using LifeCoachAI.Data;

namespace LifeCoachAI.Services;

public sealed class ProfileService : IProfileService
{
    public void Update(User user, string name, double height, double target)
    {
        name = name.Trim();
        if (name.Length < 2)
            throw new ArgumentException("Ad soyad geçersiz.");
        if (!double.IsFinite(height) || height < 100 || height > 250)
            throw new ArgumentException("Boy değerini kontrol edin.");
        if (!double.IsFinite(target) || target < 20 || target > 500)
            throw new ArgumentException("Hedef kilo geçersiz.");

        using var db = new AppDbContext();
        var record = db.Users.Find(user.Id)
            ?? throw new InvalidOperationException("Kullanıcı bulunamadı.");

        record.FullName = name;
        record.HeightCm = height;
        record.TargetWeight = target;
        db.SaveChanges();

        user.FullName = record.FullName;
        user.HeightCm = record.HeightCm;
        user.TargetWeight = record.TargetWeight;
    }

    public WeightRecord? GetLatestWeight(int userId)
    {
        using var db = new AppDbContext();
        return db.WeightRecords.Where(x => x.UserId == userId)
            .OrderByDescending(x => x.Date).ThenByDescending(x => x.Id)
            .FirstOrDefault();
    }
}
