using DevExpress.XtraEditors;
using LifeCoachAI.Core;
using LifeCoachAI.Data;

namespace LifeCoachAI.UI;

public class DashboardForm : XtraForm
{
    private readonly User user;
    private readonly PanelControl content = new();

    public DashboardForm(User currentUser)
    {
        user = currentUser;

        Text = "LifeCoach AI | Yasam Yonetim Merkezi";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1050, 700);

        var sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 250,
            BackColor = Color.FromArgb(19, 35, 52)
        };

        Controls.Add(sidebar);

        var logo = new Label
        {
            Text = "LifeCoach AI",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 23, FontStyle.Bold),
            Location = new Point(18, 30),
            AutoSize = true
        };

        sidebar.Controls.Add(logo);

        string[] menus =
        {
            "Ana Panel",
            "Beslenme Takibi",
            "Su Takibi",
            "Kilo ve VKI",
            "Uyku Takibi",
            "Egzersiz Takibi",
            "Hedeflerim",
            "Yapay Zeka Kocu",
            "PDF Raporlari",
            "Profil Ayarlari"
        };

        int y = 110;

        foreach (string menu in menus)
        {
            var button = new SimpleButton
            {
                Text = menu,
                Location = new Point(15, y),
                Size = new Size(220, 43)
            };

            button.Appearance.Font = new Font("Segoe UI", 11);
            button.Click += (_, _) => ShowPage(menu);
            sidebar.Controls.Add(button);

            y += 49;
        }

        var logout = new SimpleButton
        {
            Text = "Cikis Yap",
            Location = new Point(15, y + 15),
            Size = new Size(220, 43)
        };

        logout.Click += (_, _) => Close();
        sidebar.Controls.Add(logout);

        content.Dock = DockStyle.Fill;
        Controls.Add(content);
        content.BringToFront();

        ShowPage("Ana Panel");
    }

    private void ShowPage(string page)
    {
        content.Controls.Clear();

        var title = new LabelControl
        {
            Text = page,
            Location = new Point(30, 25)
        };

        title.Appearance.Font =
            new Font("Segoe UI", 25, FontStyle.Bold);

        content.Controls.Add(title);

        if (page != "Ana Panel")
        {
            Control? module = page switch
            {
                "Beslenme Takibi" => new RecordPage<NutritionRecord>(user.Id),
                "Su Takibi" => new RecordPage<WaterRecord>(user.Id),
                "Kilo ve VKI" => new RecordPage<WeightRecord>(user.Id),
                "Uyku Takibi" => new RecordPage<SleepRecord>(user.Id),
                "Egzersiz Takibi" => new RecordPage<ExerciseRecord>(user.Id),
                "Hedeflerim" => new GoalsPage(user.Id),
                "Profil Ayarlari" => new ProfilePage(user),
                "Yapay Zeka Kocu" => new CoachPage(user.Id),
                _ => null
            };

            if (module != null)
            {
                module.Dock = DockStyle.None;
                module.SetBounds(25, 90,
                    content.ClientSize.Width - 50,
                    content.ClientSize.Height - 115);

                module.Anchor = AnchorStyles.Top |
                    AnchorStyles.Bottom |
                    AnchorStyles.Left |
                    AnchorStyles.Right;

                content.Controls.Add(module);
            }

            return;
        }

        var welcome = new LabelControl
        {
            Text = $"Hos geldiniz, {user.FullName}",
            Location = new Point(32, 85)
        };

        welcome.Appearance.Font = new Font("Segoe UI", 16);
        content.Controls.Add(welcome);

        using var db = new AppDbContext();

        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);

        var calories = db.NutritionRecords
            .Where(x => x.UserId == user.Id &&
                x.Date >= today && x.Date < tomorrow)
            .Sum(x => x.Calories);

        var water = db.WaterRecords
            .Where(x => x.UserId == user.Id &&
                x.Date >= today && x.Date < tomorrow)
            .Sum(x => x.Milliliters);

        var weight = db.WeightRecords
            .Where(x => x.UserId == user.Id)
            .OrderByDescending(x => x.Date)
            .ThenByDescending(x => x.Id)
            .FirstOrDefault();

        var sleep = db.SleepRecords
            .Where(x => x.UserId == user.Id &&
                x.Date >= today && x.Date < tomorrow)
            .Sum(x => x.Hours);

        var exercise = db.ExerciseRecords
            .Where(x => x.UserId == user.Id &&
                x.Date >= today && x.Date < tomorrow)
            .Sum(x => x.Minutes);

        var goals = db.Goals.Count(
            x => x.UserId == user.Id && !x.IsCompleted);

        AddCard("Gunluk Kalori", $"{calories:N0} kcal", 30, 150);
        AddCard("Su Tuketimi", $"{water:N0} ml", 300, 150);
        AddCard("Guncel Kilo", weight == null ? "-- kg" : $"{weight.Kilograms:N1} kg", 570, 150);

        AddCard("Uyku Suresi", $"{sleep:N1} saat", 30, 310);
        AddCard("Egzersiz", $"{exercise} dk", 300, 310);
        AddCard("Aktif Hedefler", $"{goals}", 570, 310);

        var info = new LabelControl
        {
            Text = "Saglikli bir yasam icin her gun kucuk bir adim.",
            Location = new Point(32, 510)
        };

        info.Appearance.Font = new Font("Segoe UI", 15);
        content.Controls.Add(info);
    }

    private void AddCard(string title, string value, int x, int y)
    {
        var card = new PanelControl
        {
            Location = new Point(x, y),
            Size = new Size(250, 135)
        };

        var caption = new LabelControl
        {
            Text = title,
            Location = new Point(18, 18)
        };

        caption.Appearance.Font = new Font("Segoe UI", 12);

        var number = new LabelControl
        {
            Text = value,
            Location = new Point(18, 58)
        };

        number.Appearance.Font =
            new Font("Segoe UI", 26, FontStyle.Bold);

        number.Appearance.ForeColor =
            Color.FromArgb(16, 125, 105);

        card.Controls.Add(caption);
        card.Controls.Add(number);
        content.Controls.Add(card);
    }
}



