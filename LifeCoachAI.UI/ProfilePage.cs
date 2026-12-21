using DevExpress.XtraEditors;
using LifeCoachAI.Core;
using LifeCoachAI.Data;

namespace LifeCoachAI.UI;

public class ProfilePage : XtraUserControl
{
    private readonly User user;
    private readonly TextEdit name = new();
    private readonly TextEdit email = new();
    private readonly SpinEdit height = new();
    private readonly SpinEdit target = new();
    private readonly LabelControl bmi = new();

    public ProfilePage(User user)
    {
        this.user = user;

        AutoScroll = true;

        name.Text = user.FullName;
        email.Text = user.Email;
        email.Properties.ReadOnly = true;

        height.Properties.MaxValue = 250;
        height.Properties.MinValue = 0;
        height.Value = (decimal)user.HeightCm;

        target.Properties.MaxValue = 500;
        target.Properties.MinValue = 0;
        target.Value = (decimal)user.TargetWeight;

        AddField("Ad Soyad", name, 25);
        AddField("E-posta", email, 105);
        AddField("Boy (cm)", height, 185);
        AddField("Hedef Kilo (kg)", target, 265);

        var save = new SimpleButton
        {
            Text = "Bilgileri Kaydet",
            Location = new Point(30, 350),
            Size = new Size(350, 45)
        };

        save.Click += (_, _) =>
        {
            try { Save(); }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message);
            }
        };

        Controls.Add(save);

        bmi.Location = new Point(30, 430);
        bmi.Appearance.Font =
            new Font("Segoe UI", 16, FontStyle.Bold);

        Controls.Add(bmi);

        var info = new LabelControl
        {
            Text = "VKİ yetişkinler için genel bir değerlendirme ölçütüdür.",
            Location = new Point(30, 480)
        };

        Controls.Add(info);

        UpdateBMI();
    }

    private void AddField(string text, BaseEdit edit, int y)
    {
        var label = new LabelControl
        {
            Text = text,
            Location = new Point(30, y)
        };

        label.Appearance.Font = new Font("Segoe UI", 12);

        edit.SetBounds(30, y + 28, 350, 32);

        Controls.Add(label);
        Controls.Add(edit);
    }

    private void Save()
    {
        if (name.Text.Trim().Length < 2)
            throw new Exception("Ad soyad geçersiz.");

        if (height.Value < 100 || height.Value > 250)
            throw new Exception("Boy değerini kontrol edin.");

        if (target.Value < 20 || target.Value > 500)
            throw new Exception("Hedef kilo geçersiz.");

        using var db = new AppDbContext();

        var record = db.Users.Find(user.Id)
            ?? throw new Exception("Kullanıcı bulunamadı.");

        record.FullName = name.Text.Trim();
        record.HeightCm = (double)height.Value;
        record.TargetWeight = (double)target.Value;

        db.SaveChanges();

        user.FullName = record.FullName;
        user.HeightCm = record.HeightCm;
        user.TargetWeight = record.TargetWeight;

        UpdateBMI();

        XtraMessageBox.Show("Profil bilgileri güncellendi.");
    }

    private void UpdateBMI()
    {
        using var db = new AppDbContext();

        var weight = db.WeightRecords
            .Where(x => x.UserId == user.Id)
            .OrderByDescending(x => x.Date)
            .ThenByDescending(x => x.Id)
            .FirstOrDefault();

        if (weight == null || user.HeightCm <= 0)
        {
            bmi.Text = "VKİ için boy ve kilo kaydı gereklidir.";
            return;
        }

        double meter = user.HeightCm / 100;
        double value = weight.Kilograms / (meter * meter);

        string status = value switch
        {
            < 18.5 => "Düşük kilolu",
            < 25 => "Normal",
            < 30 => "Fazla kilolu",
            < 35 => "Obezite Sınıf I",
            < 40 => "Obezite Sınıf II",
            _ => "Obezite Sınıf III"
        };

        bmi.Text = $"VKİ: {value:F2} | {status}";
    }
}
