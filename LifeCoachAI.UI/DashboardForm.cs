using DevExpress.XtraEditors;
using DevExpress.XtraCharts;
using LifeCoachAI.Core;
using LifeCoachAI.Data;

namespace LifeCoachAI.UI;

public class DashboardForm : XtraForm
{
    private readonly User user;

    private readonly Color navy = Color.FromArgb(15, 23, 42);
    private readonly Color teal = Color.FromArgb(13, 148, 136);
    private readonly Color background = Color.FromArgb(241, 245, 249);
    private readonly Color muted = Color.FromArgb(100, 116, 139);

    private readonly Panel content = new();
    private readonly Panel navigation = new();
    private readonly Label pageTitle = new();
    private readonly Dictionary<string, SimpleButton> buttons = new();

    public DashboardForm(User user)
    {
        this.user = user;

        Text = "LifeCoach AI | Kişisel Yaşam Asistanı";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1100, 750);
        BackColor = background;
        Font = new Font("Segoe UI", 10);

        BuildLayout();
        ShowPage("Ana Panel");
    }

    private void BuildLayout()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 255));

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        navigation.Dock = DockStyle.Fill;
        navigation.BackColor = navy;
        navigation.Margin = new Padding(0);

        var logo = new Label
        {
            Text = "LifeCoach AI",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 23, FontStyle.Bold),
            Location = new Point(20, 25),
            AutoSize = true
        };

        navigation.Controls.Add(logo);

        var subtitle = new Label
        {
            Text = "AKILLI YAŞAM ASİSTANI",
            ForeColor = Color.FromArgb(94, 234, 212),
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Location = new Point(22, 70),
            AutoSize = true
        };

        navigation.Controls.Add(subtitle);

        var menu = new FlowLayoutPanel
        {
            Location = new Point(10, 120),
            Size = new Size(235, 520),
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = navy
        };

        string[] pages =
        {
            "Ana Panel",
            "Beslenme Takibi",
            "Su Takibi",
            "Kilo ve VKİ",
            "Uyku Takibi",
            "Egzersiz Takibi",
            "Hedeflerim",
            "Yapay Zekâ Koçu",
            "PDF Raporları",
            "Profil Ayarları"
        };

        foreach (string page in pages)
        {
            var button = new SimpleButton
            {
                Text = page,
                Size = new Size(220, 43),
                Margin = new Padding(3, 3, 3, 4),
                LookAndFeel =
                {
                    UseDefaultLookAndFeel = false,
                    Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
                }
            };

            button.Appearance.BackColor = navy;
            button.Appearance.ForeColor = Color.White;
            button.Appearance.Font =
                new Font("Segoe UI", 11);

            button.Appearance.Options.UseBackColor = true;
            button.Appearance.Options.UseForeColor = true;
            button.Appearance.Options.UseFont = true;

            button.Click += (_, _) => ShowPage(page);

            buttons[page] = button;
            menu.Controls.Add(button);
        }

        navigation.Controls.Add(menu);

        var logout = new SimpleButton
        {
            Text = "Oturumu Kapat",
            Dock = DockStyle.Bottom,
            Height = 48
        };

        logout.Appearance.ForeColor = Color.White;
        logout.Appearance.BackColor = Color.FromArgb(185, 28, 28);
        logout.Appearance.Options.UseBackColor = true;
        logout.Appearance.Options.UseForeColor = true;

        logout.Click += (_, _) => Close();

        navigation.Controls.Add(logout);

        var apiSettings = new SimpleButton
        {
            Text = "API Ayarlari",
            Dock = DockStyle.Bottom,
            Height = 42
        };

        apiSettings.Click += (_, _) =>
        {
            using var dialog = new ApiSettingsForm();
            dialog.ShowDialog(this);
        };

        navigation.Controls.Add(apiSettings);

        var workspace = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
            BackColor = background,
            Margin = new Padding(0)
        };

        workspace.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 85));

        workspace.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        workspace.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        var header = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0)
        };

        pageTitle.Text = "Ana Panel";
        pageTitle.Font = new Font("Segoe UI", 23, FontStyle.Bold);
        pageTitle.ForeColor = navy;
        pageTitle.Location = new Point(25, 20);
        pageTitle.AutoSize = true;

        header.Controls.Add(pageTitle);

        var date = new Label
        {
            Text = DateTime.Now.ToString("dd MMMM yyyy"),
            Dock = DockStyle.Right,
            Width = 190,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = muted
        };

        header.Controls.Add(date);

        content.Dock = DockStyle.Fill;
        content.BackColor = background;
        content.Padding = new Padding(20);
        content.Margin = new Padding(0);

        workspace.Controls.Add(header, 0, 0);
        workspace.Controls.Add(content, 0, 1);

        layout.Controls.Add(navigation, 0, 0);
        layout.Controls.Add(workspace, 1, 0);

        Controls.Add(layout);
    }

    private void ShowPage(string page)
    {
        content.SuspendLayout();

        while (content.Controls.Count > 0)
            content.Controls[0].Dispose();

        pageTitle.Text = page;

        foreach (var item in buttons)
        {
            item.Value.Appearance.BackColor =
                item.Key == page ? teal : navy;
        }

        try
        {
            Control? module = page switch
            {
                "Beslenme Takibi" =>
                    new RecordPage<NutritionRecord>(user.Id),

                "Su Takibi" =>
                    new RecordPage<WaterRecord>(user.Id),

                "Kilo ve VKİ" =>
                    new RecordPage<WeightRecord>(user.Id),

                "Uyku Takibi" =>
                    new RecordPage<SleepRecord>(user.Id),

                "Egzersiz Takibi" =>
                    new RecordPage<ExerciseRecord>(user.Id),

                "Hedeflerim" =>
                    new GoalsPage(user.Id),

                "Yapay Zekâ Koçu" =>
                    new CoachPage(user.Id),

                "PDF Raporları" =>
                    new ReportPage(user),

                "Profil Ayarları" =>
                    new ProfilePage(user),

                _ => null
            };

            if (module != null)
            {
                module.Dock = DockStyle.Fill;
                content.Controls.Add(module);

                if (module is not CoachPage)
                {
                    AppTheme.Apply(module);
                }
            }
            else
            {
                BuildDashboard();
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message);
        }
        finally
        {
            content.ResumeLayout();
        }
    }

    private void BuildDashboard()
    {
        using var db = new AppDbContext();

        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var since = today.AddDays(-6);

        var nutrition = db.NutritionRecords
            .Where(x => x.UserId == user.Id &&
                        x.Date >= since &&
                        x.Date < tomorrow)
            .ToList();

        var water = db.WaterRecords
            .Where(x => x.UserId == user.Id &&
                        x.Date >= since &&
                        x.Date < tomorrow)
            .ToList();

        var sleep = db.SleepRecords
            .Where(x => x.UserId == user.Id &&
                        x.Date >= since &&
                        x.Date < tomorrow)
            .ToList();

        var exercise = db.ExerciseRecords
            .Where(x => x.UserId == user.Id &&
                        x.Date >= today &&
                        x.Date < tomorrow)
            .ToList();

        var weights = db.WeightRecords
            .Where(x => x.UserId == user.Id)
            .OrderBy(x => x.Date)
            .ThenBy(x => x.Id)
            .ToList();

        var weight = weights.LastOrDefault();

        int goals = db.Goals.Count(
            x => x.UserId == user.Id && !x.IsCompleted);

        var main = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = background
        };

        main.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        main.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 85));

        main.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 120));

        main.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        var welcome = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = background
        };

        var greeting = new Label
        {
            Text = $"Hoş geldin, {user.FullName}!",
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = navy,
            AutoSize = true,
            Location = new Point(5, 3)
        };

        var message = new Label
        {
            Text = "Sağlıklı bir yaşam için bugünkü ilerlemeni takip et.",
            Font = new Font("Segoe UI", 11),
            ForeColor = muted,
            AutoSize = true,
            Location = new Point(8, 45)
        };

        welcome.Controls.Add(greeting);
        welcome.Controls.Add(message);

        main.Controls.Add(welcome, 0, 0);

        var cards = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 6,
            RowCount = 1
        };

        for (int i = 0; i < 6; i++)
            cards.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100f / 6));

        cards.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        cards.Controls.Add(CreateCard(
            "Bugünkü Kalori",
            $"{nutrition.Where(x => x.Date.Date == today).Sum(x => x.Calories):N0} kcal",
            Color.FromArgb(249, 115, 22)), 0, 0);

        cards.Controls.Add(CreateCard(
            "Bugünkü Su",
            $"{water.Where(x => x.Date.Date == today).Sum(x => x.Milliliters) / 1000:N1} L",
            Color.FromArgb(14, 165, 233)), 1, 0);

        cards.Controls.Add(CreateCard(
            "Güncel Kilo",
            weight == null ? "Kayıt yok" : $"{weight.Kilograms:N1} kg",
            teal), 2, 0);

        cards.Controls.Add(CreateCard(
            "Bugünkü Uyku",
            $"{sleep.Where(x => x.Date.Date == today).Sum(x => x.Hours):N1} sa",
            Color.FromArgb(139, 92, 246)), 3, 0);

        cards.Controls.Add(CreateCard(
            "Egzersiz",
            $"{exercise.Sum(x => x.Minutes)} dk",
            Color.FromArgb(34, 197, 94)), 4, 0);

        cards.Controls.Add(CreateCard(
            "Aktif Hedef",
            goals.ToString(),
            Color.FromArgb(236, 72, 153)), 5, 0);

        main.Controls.Add(cards, 0, 1);

        var charts = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2
        };

        charts.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 50));

        charts.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 50));

        charts.RowStyles.Add(
            new RowStyle(SizeType.Percent, 50));

        charts.RowStyles.Add(
            new RowStyle(SizeType.Percent, 50));

        var dates = Enumerable.Range(0, 7)
            .Select(i => since.AddDays(i))
            .ToList();

        charts.Controls.Add(CreateChart(
            "Son 7 Gün | Kalori (kcal)",
            dates.Where(d => nutrition.Any(x => x.Date.Date == d))
                .Select(d => (
                    d.ToString("dd.MM"),
                    nutrition.Where(x => x.Date.Date == d)
                        .Sum(x => x.Calories))),
            ViewType.Bar,
            Color.FromArgb(249, 115, 22)), 0, 0);

        charts.Controls.Add(CreateChart(
            "Son 7 Gün | Su (litre)",
            dates.Where(d => water.Any(x => x.Date.Date == d))
                .Select(d => (
                    d.ToString("dd.MM"),
                    water.Where(x => x.Date.Date == d)
                        .Sum(x => x.Milliliters) / 1000)),
            ViewType.Bar,
            Color.FromArgb(14, 165, 233)), 1, 0);

        charts.Controls.Add(CreateChart(
            "Son 30 Gün | Kilo (kg)",
            weights.Where(x => x.Date >= today.AddDays(-29) &&
                               x.Date < tomorrow)
                .GroupBy(x => x.Date.Date)
                .Select(g => (
                    g.Key.ToString("dd.MM"),
                    g.Last().Kilograms)),
            ViewType.Line,
            teal), 0, 1);

        charts.Controls.Add(CreateChart(
            "Son 7 Gün | Uyku (saat)",
            dates.Where(d => sleep.Any(x => x.Date.Date == d))
                .Select(d => (
                    d.ToString("dd.MM"),
                    sleep.Where(x => x.Date.Date == d)
                        .Sum(x => x.Hours))),
            ViewType.Bar,
            Color.FromArgb(139, 92, 246)), 1, 1);

        main.Controls.Add(charts, 0, 2);

        content.Controls.Add(main);
    }

    private Control CreateCard(
        string title, string value, Color color)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(5)
        };

        var stripe = new Panel
        {
            Dock = DockStyle.Top,
            Height = 5,
            BackColor = color
        };

        var label = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 10),
            ForeColor = muted,
            Location = new Point(12, 20),
            AutoSize = true
        };

        var number = new Label
        {
            Text = value,
            Font = new Font("Segoe UI", 17, FontStyle.Bold),
            ForeColor = navy,
            Location = new Point(10, 50),
            AutoSize = true
        };

        card.Controls.Add(label);
        card.Controls.Add(number);
        card.Controls.Add(stripe);

        return card;
    }

    private Control CreateChart(
        string title,
        IEnumerable<(string Date, double Value)> values,
        ViewType type,
        Color color)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(5),
            Padding = new Padding(8)
        };

        var points = values.ToList();

        var chart = new ChartControl
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White
        };

        var chartTitle = new ChartTitle
        {
            Text = title
        };

        chart.Titles.Add(chartTitle);

        var series = new Series(title, type);

        series.ArgumentScaleType = ScaleType.Qualitative;

        foreach (var item in points)
        {
            series.Points.Add(
                new SeriesPoint(item.Date, item.Value));
        }

        if (series.View is SideBySideBarSeriesView bar)
            bar.Color = color;

        if (series.View is LineSeriesView line)
        {
            line.Color = color;
            line.LineStyle.Thickness = 3;
            line.MarkerVisibility =
                DevExpress.Utils.DefaultBoolean.True;
        }

        chart.Series.Add(series);
        chart.Legend.Visibility =
            DevExpress.Utils.DefaultBoolean.False;

        if (chart.Diagram is XYDiagram diagram)
        {
            

            diagram.AxisX.GridLines.Visible = false;
        }

        if (points.Count == 0)
        {
            chartTitle.Text += " - Henüz kayıt yok";
        }

        panel.Controls.Add(chart);

        return panel;
    }
}




