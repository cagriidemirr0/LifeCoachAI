using DevExpress.XtraEditors;
using DevExpress.XtraCharts;
using LifeCoachAI.Core;

namespace LifeCoachAI.UI;

public class DashboardForm : XtraForm
{
    private readonly User user;
    private readonly IHealthQueryService queries;
    private readonly IGoalService goalsService;
    private readonly IProfileService profile;
    private readonly IAICoachService coach;
    private readonly HealthRepositories repositories;

    private static readonly Color Navy = Color.FromArgb(20, 37, 46);
    private static readonly Color Teal = Color.FromArgb(13, 117, 104);
    private static readonly Color Background = Color.FromArgb(244, 247, 247);
    private static readonly Color Muted = Color.FromArgb(92, 111, 119);
    private static readonly Color LineColor = Color.FromArgb(224, 232, 233);
    private readonly Panel content = new();
    private readonly Label pageTitle = new();
    private readonly Dictionary<string, Button> buttons = new();
    private readonly Button refresh = new();
    private int trendDays = 7;

    public DashboardForm(User user, IHealthQueryService queries,
        IGoalService goalsService, IProfileService profile, IAICoachService coach,
        HealthRepositories repositories)
    {
        this.user = user;
        this.queries = queries;
        this.goalsService = goalsService;
        this.profile = profile;
        this.coach = coach;
        this.repositories = repositories;

        Text = "LifeCoach AI | Kişisel Yaşam Asistanı";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1050, 720);
        BackColor = Background;
        Font = new Font("Segoe UI", 10);

        BuildLayout();
        ShowPage("Ana Panel");
    }

    private static Label MakeLabel(string text, float size, Color color,
        bool bold = false, ContentAlignment alignment = ContentAlignment.MiddleLeft)
    {
        return new Label
        {
            Text = text,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
            ForeColor = color,
            TextAlign = alignment,
            AutoEllipsis = true,
            Margin = new Padding(0)
        };
    }

    private static Button MakeButton(string text, Color background, Color foreground)
    {
        var button = new Button
        {
            Text = text,
            BackColor = background,
            ForeColor = foreground,
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Margin = new Padding(0)
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(background, 0.12f);
        button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(background, 0.08f);
        return button;
    }

    private void BuildLayout()
    {
        var shell = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
            Margin = new Padding(0), Padding = new Padding(0)
        };
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 246));
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var sidebar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
            BackColor = Navy, Margin = new Padding(0), Padding = new Padding(14, 10, 14, 14)
        };
        sidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
        sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));

        var brand = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2,
            Margin = new Padding(0), Padding = new Padding(0, 10, 0, 12)
        };
        brand.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 48));
        brand.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        brand.RowStyles.Add(new RowStyle(SizeType.Percent, 54));
        brand.RowStyles.Add(new RowStyle(SizeType.Percent, 46));
        var mark = MakeLabel("LC", 15, Color.White, true, ContentAlignment.MiddleCenter);
        mark.BackColor = Teal;
        mark.Margin = new Padding(0, 6, 8, 8);
        brand.Controls.Add(mark, 0, 0);
        brand.SetRowSpan(mark, 2);
        brand.Controls.Add(MakeLabel("LifeCoach AI", 16, Color.White, true), 1, 0);
        brand.Controls.Add(MakeLabel("Kişisel yaşam asistanı", 9, Color.FromArgb(173, 202, 201)), 1, 1);
        sidebar.Controls.Add(brand, 0, 0);

        var menu = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, AutoScroll = true,
            BackColor = Navy, Margin = new Padding(0), Padding = new Padding(0, 5, 0, 0)
        };

        void AddMenu(string title, string[] pages)
        {
            var label = new Label
            {
                Text = title,
                ForeColor = Color.FromArgb(168, 193, 193),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Height = 22, Width = 204, Padding = new Padding(9, 0, 0, 0),
                Margin = new Padding(0, 5, 0, 1)
            };
            menu.Controls.Add(label);
            foreach (string page in pages)
            {
                var button = MakeButton(page, Navy, Color.FromArgb(226, 237, 237));
                button.TextAlign = ContentAlignment.MiddleLeft;
                button.Padding = new Padding(12, 0, 0, 0);
                button.Size = new Size(198, 35);
                button.Margin = new Padding(0, 0, 0, 2);
                button.Click += (_, _) => ShowPage(page);
                buttons[page] = button;
                menu.Controls.Add(button);
            }
        }

        AddMenu("GENEL", new[] { "Ana Panel" });
        AddMenu("SAĞLIK TAKİBİ", new[] { "Beslenme Takibi", "Su Takibi", "Kilo ve VKİ",
            "Uyku Takibi", "Egzersiz Takibi", "Hedeflerim" });
        AddMenu("ASİSTAN", new[] { "Yapay Zekâ Koçu", "PDF Raporları", "Profil Ayarları" });
        menu.SizeChanged += (_, _) =>
        {
            int width = Math.Max(100, menu.ClientSize.Width - 18);
            foreach (Control item in menu.Controls)
                item.Width = width;
        };
        sidebar.Controls.Add(menu, 0, 1);

        var footer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
            Margin = new Padding(0), Padding = new Padding(0, 8, 0, 0)
        };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        footer.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        footer.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        var settings = MakeButton("API bağlantı ayarları", Color.FromArgb(38, 59, 66), Color.White);
        settings.Dock = DockStyle.Fill;
        settings.Margin = new Padding(0, 0, 0, 4);
        settings.Click += (_, _) =>
        {
            if (coach.ProviderName == "Gemini")
            {
                XtraMessageBox.Show("Gemini için GEMINI_API_KEY ortam değişkenini ayarlayın.");
                return;
            }
            using var dialog = new ApiSettingsForm();
            dialog.ShowDialog(this);
        };
        var logout = MakeButton("Oturumu kapat", Color.FromArgb(56, 53, 57), Color.FromArgb(255, 215, 215));
        logout.Dock = DockStyle.Fill;
        logout.Margin = new Padding(0, 4, 0, 0);
        logout.Click += (_, _) => Close();
        footer.Controls.Add(settings, 0, 0);
        footer.Controls.Add(logout, 0, 1);
        sidebar.Controls.Add(footer, 0, 2);

        var workspace = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
            Margin = new Padding(0), BackColor = Background
        };
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        workspace.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1,
            BackColor = Color.White, Margin = new Padding(0), Padding = new Padding(24, 10, 24, 10)
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92));
        header.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        pageTitle.Dock = DockStyle.Fill;
        pageTitle.Font = new Font("Segoe UI", 21, FontStyle.Bold);
        pageTitle.ForeColor = Navy;
        pageTitle.TextAlign = ContentAlignment.MiddleLeft;
        pageTitle.AutoEllipsis = true;
        pageTitle.Margin = new Padding(0);
        header.Controls.Add(pageTitle, 0, 0);
        header.Controls.Add(MakeLabel(DateTime.Today.ToString("dd MMMM yyyy",
            new System.Globalization.CultureInfo("tr-TR")), 10, Muted,
            false, ContentAlignment.MiddleCenter), 1, 0);
        refresh.Text = "Yenile";
        refresh.Dock = DockStyle.Fill;
        refresh.Margin = new Padding(0, 8, 0, 8);
        refresh.FlatStyle = FlatStyle.Flat;
        refresh.FlatAppearance.BorderColor = LineColor;
        refresh.BackColor = Color.White;
        refresh.ForeColor = Teal;
        refresh.UseVisualStyleBackColor = false;
        refresh.Cursor = Cursors.Hand;
        refresh.Click += (_, _) => ShowPage("Ana Panel");
        header.Controls.Add(refresh, 2, 0);

        content.Dock = DockStyle.Fill;
        content.BackColor = Background;
        content.Padding = new Padding(20, 16, 20, 16);
        content.Margin = new Padding(0);
        workspace.Controls.Add(header, 0, 0);
        workspace.Controls.Add(content, 0, 1);
        shell.Controls.Add(sidebar, 0, 0);
        shell.Controls.Add(workspace, 1, 0);
        Controls.Add(shell);
    }

    private void ShowPage(string page)
    {
        content.SuspendLayout();
        while (content.Controls.Count > 0)
            content.Controls[0].Dispose();

        pageTitle.Text = page;
        refresh.Visible = page == "Ana Panel";
        foreach (var item in buttons)
        {
            bool active = item.Key == page;
            item.Value.BackColor = active ? Teal : Navy;
            item.Value.ForeColor = active ? Color.White : Color.FromArgb(226, 237, 237);
            item.Value.FlatAppearance.MouseOverBackColor = active
                ? Color.FromArgb(17, 136, 123) : Color.FromArgb(39, 57, 65);
        }

        try
        {
            Control? module = page switch
            {
                "Beslenme Takibi" => new RecordPage<NutritionRecord>(user.Id, repositories.Nutrition),
                "Su Takibi" => new RecordPage<WaterRecord>(user.Id, repositories.Water),
                "Kilo ve VKİ" => new RecordPage<WeightRecord>(user.Id, repositories.Weight),
                "Uyku Takibi" => new RecordPage<SleepRecord>(user.Id, repositories.Sleep),
                "Egzersiz Takibi" => new RecordPage<ExerciseRecord>(user.Id, repositories.Exercise),
                "Hedeflerim" => new GoalsPage(user.Id, goalsService),
                "Yapay Zekâ Koçu" => new CoachPage(user.Id, coach),
                "PDF Raporları" => new ReportPage(user, queries),
                "Profil Ayarları" => new ProfilePage(user, profile),
                _ => null
            };

            if (module != null)
            {
                module.Dock = DockStyle.Fill;
                content.Controls.Add(module);
                if (module is not CoachPage)
                    AppTheme.Apply(module);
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
        DateTime today = DateTime.Today;
        DateTime tomorrow = today.AddDays(1);
        DateTime since = tomorrow.AddDays(-trendDays);
        var data = queries.GetPeriod(user.Id, since, tomorrow, includeAllWeights: true);
        var dailyNutrition = data.Nutrition.Where(x => x.Date.Date == today).ToList();
        var dailyWater = data.Water.Where(x => x.Date.Date == today).ToList();
        var dailySleep = data.Sleep.Where(x => x.Date.Date == today).ToList();
        var dailyExercise = data.Exercise.Where(x => x.Date.Date == today).ToList();
        var latestWeight = data.Weights.LastOrDefault(x => x.Date < tomorrow);
        int activeGoals = data.Goals.Count(x => !x.IsCompleted);
        int completedGoals = data.Goals.Count(x => x.IsCompleted);

        var scroll = new Panel
        {
            Dock = DockStyle.Fill, AutoScroll = true, BackColor = Background, Margin = new Padding(0)
        };
        var main = new TableLayoutPanel
        {
            Dock = DockStyle.Top, ColumnCount = 1, RowCount = 4, Height = 735,
            BackColor = Background, Margin = new Padding(0)
        };
        main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 200));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        scroll.Controls.Add(main);
        scroll.SizeChanged += (_, _) => main.Height = Math.Max(735, scroll.ClientSize.Height);
        content.Controls.Add(scroll);
        main.Height = Math.Max(735, scroll.ClientSize.Height);

        var hero = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2,
            BackColor = Color.FromArgb(26, 70, 68),
            Margin = new Padding(0, 0, 0, 12), Padding = new Padding(18, 9, 14, 9)
        };
        hero.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        hero.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        hero.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
        hero.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
        hero.Controls.Add(MakeLabel($"Hoş geldin, {user.FullName}!", 19, Color.White, true), 0, 0);
        hero.Controls.Add(MakeLabel("Bugünkü kayıtların ve yaşam hedeflerin", 10,
            Color.FromArgb(205, 232, 228)), 0, 1);
        var addRecord = MakeButton("+  Beslenme kaydı", Color.White, Teal);
        addRecord.Dock = DockStyle.Fill;
        addRecord.Margin = new Padding(0, 1, 0, 4);
        addRecord.Click += (_, _) => ShowPage("Beslenme Takibi");
        var askCoach = MakeButton("AI koçuna sor", Color.FromArgb(15, 132, 118), Color.White);
        askCoach.Dock = DockStyle.Fill;
        askCoach.Margin = new Padding(0, 2, 0, 0);
        askCoach.Click += (_, _) => ShowPage("Yapay Zekâ Koçu");
        hero.Controls.Add(addRecord, 1, 0);
        hero.Controls.Add(askCoach, 1, 1);
        main.Controls.Add(hero, 0, 0);

        var cards = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2,
            Margin = new Padding(0)
        };
        for (int i = 0; i < 3; i++)
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
        cards.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        cards.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        cards.Controls.Add(CreateCard("Bugünkü kalori",
            dailyNutrition.Count == 0 ? "Kayıt yok" : $"{dailyNutrition.Sum(x => x.Calories):N0} kcal",
            $"{dailyNutrition.Count} beslenme kaydı", Color.FromArgb(204, 111, 42),
            "Beslenme Takibi"), 0, 0);
        cards.Controls.Add(CreateCard("Bugünkü su",
            dailyWater.Count == 0 ? "Kayıt yok" : $"{dailyWater.Sum(x => x.Milliliters) / 1000:N1} L",
            $"{dailyWater.Count} su kaydı", Color.FromArgb(28, 126, 164), "Su Takibi"), 1, 0);
        cards.Controls.Add(CreateCard("Güncel kilo",
            latestWeight == null ? "Kayıt yok" : $"{latestWeight.Kilograms:N1} kg",
            latestWeight == null ? "Henüz ölçüm yok" : $"Son ölçüm: {latestWeight.Date:dd.MM.yyyy}",
            Teal, "Kilo ve VKİ"), 2, 0);
        cards.Controls.Add(CreateCard("Bugünkü uyku",
            dailySleep.Count == 0 ? "Kayıt yok" : $"{dailySleep.Sum(x => x.Hours):N1} saat",
            $"{dailySleep.Count} uyku kaydı", Color.FromArgb(107, 91, 167), "Uyku Takibi"), 0, 1);
        cards.Controls.Add(CreateCard("Bugünkü egzersiz",
            dailyExercise.Count == 0 ? "Kayıt yok" : $"{dailyExercise.Sum(x => x.Minutes)} dk",
            $"{dailyExercise.Count} aktivite kaydı", Color.FromArgb(56, 135, 88), "Egzersiz Takibi"), 1, 1);
        cards.Controls.Add(CreateCard("Aktif hedefler", activeGoals.ToString(),
            $"{completedGoals} tamamlanan hedef", Color.FromArgb(177, 81, 113), "Hedeflerim"), 2, 1);
        main.Controls.Add(cards, 0, 1);

        var trendHeader = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
            Margin = new Padding(3, 0, 3, 4)
        };
        trendHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        trendHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132));
        trendHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        trendHeader.Controls.Add(MakeLabel("Gelişim grafikleri", 15, Navy, true), 0, 0);
        var period = new System.Windows.Forms.ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10), Margin = new Padding(0, 8, 0, 0),
            AccessibleName = "Grafik tarih aralığı"
        };
        period.Items.AddRange(new object[] { "Son 7 gün", "Son 30 gün" });
        period.SelectedIndex = trendDays == 30 ? 1 : 0;
        // Dispatch after the selection event so its control is not disposed mid-event.
        period.SelectedIndexChanged += (_, _) =>
        {
            int selectedDays = period.SelectedIndex == 1 ? 30 : 7;
            if (selectedDays == trendDays) return;
            trendDays = selectedDays;
            BeginInvoke((Action)(() =>
            {
                if (!IsDisposed && pageTitle.Text == "Ana Panel")
                    ShowPage("Ana Panel");
            }));
        };
        trendHeader.Controls.Add(period, 1, 0);
        main.Controls.Add(trendHeader, 0, 2);

        var charts = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Margin = new Padding(0)
        };
        charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        charts.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        charts.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        charts.Controls.Add(CreateChart("Beslenme · kcal",
            data.Nutrition.GroupBy(x => x.Date.Date).OrderBy(g => g.Key)
                .Select(g => (g.Key.ToString("dd.MM"), g.Sum(x => x.Calories))),
            ViewType.Bar, Color.FromArgb(204, 111, 42)), 0, 0);
        charts.Controls.Add(CreateChart("Su tüketimi · litre",
            data.Water.GroupBy(x => x.Date.Date).OrderBy(g => g.Key)
                .Select(g => (g.Key.ToString("dd.MM"), g.Sum(x => x.Milliliters) / 1000)),
            ViewType.Bar, Color.FromArgb(28, 126, 164)), 1, 0);
        charts.Controls.Add(CreateChart("Kilo · kg",
            data.Weights.Where(x => x.Date >= since && x.Date < tomorrow)
                .GroupBy(x => x.Date.Date).OrderBy(g => g.Key)
                .Select(g => (g.Key.ToString("dd.MM"), g.Last().Kilograms)),
            ViewType.Line, Teal), 0, 1);
        charts.Controls.Add(CreateChart("Uyku · saat",
            data.Sleep.GroupBy(x => x.Date.Date).OrderBy(g => g.Key)
                .Select(g => (g.Key.ToString("dd.MM"), g.Sum(x => x.Hours))),
            ViewType.Bar, Color.FromArgb(107, 91, 167)), 1, 1);
        main.Controls.Add(charts, 0, 3);
    }

    private Control CreateCard(string title, string value, string detail, Color accent, string route)
    {
        var card = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3,
            BackColor = Color.White, Margin = new Padding(4), Padding = new Padding(0, 9, 10, 9),
            Cursor = Cursors.Hand
        };
        card.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 14));
        card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        card.RowStyles.Add(new RowStyle(SizeType.Percent, 28));
        card.RowStyles.Add(new RowStyle(SizeType.Percent, 43));
        card.RowStyles.Add(new RowStyle(SizeType.Percent, 29));
        var stripe = new Panel { Dock = DockStyle.Fill, BackColor = accent, Margin = new Padding(0, 3, 9, 3) };
        card.Controls.Add(stripe, 0, 0);
        card.SetRowSpan(stripe, 3);
        var titleLabel = MakeLabel(title, 10, Muted, true);
        var valueLabel = MakeLabel(value, 17, Navy, true);
        var detailLabel = MakeLabel(detail, 9, Muted);
        card.Controls.Add(titleLabel, 1, 0);
        card.Controls.Add(valueLabel, 1, 1);
        card.Controls.Add(detailLabel, 1, 2);
        foreach (Control c in card.Controls)
        {
            c.Cursor = Cursors.Hand;
            c.Click += (_, _) => ShowPage(route);
        }
        card.Click += (_, _) => ShowPage(route);
        return card;
    }

    private Control CreateChart(string title,
        IEnumerable<(string Date, double Value)> values, ViewType type, Color color)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
            BackColor = Color.White, Margin = new Padding(4), Padding = new Padding(12, 8, 12, 8)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.Controls.Add(MakeLabel(title, 11, Navy, true), 0, 0);
        var points = values.ToList();
        if (points.Count == 0)
        {
            panel.Controls.Add(MakeLabel("Bu dönemde kayıt yok.", 10, Muted, false,
                ContentAlignment.MiddleCenter), 0, 1);
            return panel;
        }

        var chart = new ChartControl { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0) };
        var series = new Series(title, type) { ArgumentScaleType = ScaleType.Qualitative };
        foreach (var item in points)
            series.Points.Add(new SeriesPoint(item.Date, item.Value));

        if (series.View is SideBySideBarSeriesView bar)
            bar.Color = color;
        if (series.View is LineSeriesView line)
        {
            line.Color = color;
            line.LineStyle.Thickness = 3;
            line.MarkerVisibility = DevExpress.Utils.DefaultBoolean.True;
        }
        chart.Series.Add(series);
        chart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
        if (chart.Diagram is XYDiagram diagram)
            diagram.AxisX.GridLines.Visible = false;
        panel.Controls.Add(chart, 0, 1);
        return panel;
    }
}

