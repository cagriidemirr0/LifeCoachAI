using System.Drawing;
using System.Drawing.Printing;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using LifeCoachAI.Core;
using LifeCoachAI.Data;

namespace LifeCoachAI.UI;

public class ReportPage : XtraUserControl
{
    private readonly User user;
    private readonly ComboBoxEdit period = new();

    public ReportPage(User user)
    {
        this.user = user;

        var title = new LabelControl
        {
            Text = "Kisisel Saglik ve Yasam Raporlari",
            Location = new Point(30, 25)
        };

        title.Appearance.Font =
            new Font("Segoe UI", 20, FontStyle.Bold);

        Controls.Add(title);

        var description = new LabelControl
        {
            Text = "Saglik kayitlarinizi analiz edin ve PDF olarak kaydedin.",
            Location = new Point(30, 75)
        };

        Controls.Add(description);

        period.Properties.Items.AddRange(new object[]
        {
            "Son 7 Gun",
            "Son 30 Gun",
            "Son 90 Gun"
        });

        period.Properties.TextEditStyle =
            DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;

        period.SelectedIndex = 0;
        period.SetBounds(30, 130, 300, 40);

        Controls.Add(period);

        var preview = new SimpleButton
        {
            Text = "Raporu Onizle",
            Location = new Point(30, 200),
            Size = new Size(300, 50)
        };

        preview.Click += (_, _) =>
        {
            try
            {
                using var report = CreateReport();
                new ReportPrintTool(report).ShowPreviewDialog();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message);
            }
        };

        Controls.Add(preview);

        var export = new SimpleButton
        {
            Text = "PDF Olarak Kaydet",
            Location = new Point(30, 270),
            Size = new Size(300, 50)
        };

        export.Click += (_, _) =>
        {
            try
            {
                using var dialog = new SaveFileDialog
                {
                    Filter = "PDF Dosyasi|*.pdf",
                    FileName = $"LifeCoachAI_Rapor_{DateTime.Now:yyyyMMdd}.pdf"
                };

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                using var report = CreateReport();

                report.ExportToPdf(dialog.FileName);

                XtraMessageBox.Show("PDF raporu basariyla kaydedildi.");
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message);
            }
        };

        Controls.Add(export);
    }

    private XtraReport CreateReport()
    {
        int days = period.SelectedIndex switch
        {
            1 => 30,
            2 => 90,
            _ => 7
        };

        var start = DateTime.Today.AddDays(1 - days);
        var end = DateTime.Today.AddDays(1);

        using var db = new AppDbContext();

        var nutrition = db.NutritionRecords
            .Where(x => x.UserId == user.Id && x.Date >= start && x.Date < end)
            .ToList();

        var water = db.WaterRecords
            .Where(x => x.UserId == user.Id && x.Date >= start && x.Date < end)
            .ToList();

        var sleep = db.SleepRecords
            .Where(x => x.UserId == user.Id && x.Date >= start && x.Date < end)
            .ToList();

        var exercise = db.ExerciseRecords
            .Where(x => x.UserId == user.Id && x.Date >= start && x.Date < end)
            .ToList();

        var weights = db.WeightRecords
            .Where(x => x.UserId == user.Id && x.Date >= start && x.Date < end)
            .OrderBy(x => x.Date)
            .ThenBy(x => x.Id)
            .ToList();

        var goals = db.Goals
            .Where(x => x.UserId == user.Id)
            .ToList();

        var report = new XtraReport
        {
            PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4,
            Margins = new Margins(50, 50, 50, 50)
        };

        var header = new ReportHeaderBand
        {
            HeightF = 160
        };

        report.Bands.Add(header);

        AddLabel(header, "LIFECOACH AI", 0, 0, 700, 45, 28, true);

        AddLabel(header, "Kisisel Saglik ve Yasam Raporu",
            0, 50, 700, 35, 18, true);

        AddLabel(header, $"Kullanici: {user.FullName}",
            0, 95, 700, 25, 12);

        AddLabel(header,
            $"Rapor donemi: {start:dd.MM.yyyy} - {DateTime.Today:dd.MM.yyyy}",
            0, 125, 700, 25, 12);

        var detail = new DetailBand
        {
            HeightF = 690
        };

        report.Bands.Add(detail);

        float y = 0;

        AddSection(detail, "BESLENME", ref y);

        AddLine(detail,
            $"Toplam kaydedilen kalori: {nutrition.Sum(x => x.Calories):N0} kcal", ref y);

        AddLine(detail,
            $"Toplam protein: {nutrition.Sum(x => x.Protein):N1} g", ref y);

        AddLine(detail,
            $"Beslenme kaydi: {nutrition.Count}", ref y);

        AddSection(detail, "SU TUKETIMI", ref y);

        AddLine(detail,
            $"Toplam kaydedilen su: {water.Sum(x => x.Milliliters) / 1000:N2} litre", ref y);

        AddLine(detail,
            $"Su kaydi: {water.Count}", ref y);

        AddSection(detail, "KILO TAKIBI", ref y);

        AddLine(detail,
            weights.Count > 0
                ? $"Ilk kilo: {weights.First().Kilograms:N1} kg"
                : "Ilk kilo: Kayit yok", ref y);

        AddLine(detail,
            weights.Count > 0
                ? $"Son kilo: {weights.Last().Kilograms:N1} kg"
                : "Son kilo: Kayit yok", ref y);

        AddLine(detail,
            weights.Count > 1
                ? $"Kilo degisimi: {weights.Last().Kilograms - weights.First().Kilograms:+0.0;-0.0;0.0} kg"
                : "Kilo degisimi: Yetersiz kayit", ref y);

        AddSection(detail, "UYKU VE EGZERSIZ", ref y);

        AddLine(detail,
            $"Toplam kaydedilen uyku: {sleep.Sum(x => x.Hours):N1} saat", ref y);

        AddLine(detail,
            $"Toplam egzersiz: {exercise.Sum(x => x.Minutes)} dakika", ref y);

        AddLine(detail,
            $"Yakilan kalori: {exercise.Sum(x => x.CaloriesBurned):N0} kcal", ref y);

        AddSection(detail, "HEDEF DURUMU", ref y);

        AddLine(detail,
            $"Toplam hedef: {goals.Count}", ref y);

        AddLine(detail,
            $"Tamamlanan hedef: {goals.Count(x => x.IsCompleted)}", ref y);

        AddLine(detail,
            $"Devam eden hedef: {goals.Count(x => !x.IsCompleted)}", ref y);

        detail.HeightF = y + 10;

        var footer = new PageFooterBand
        {
            HeightF = 55
        };

        report.Bands.Add(footer);

        AddLabel(footer,
            "Bu rapor kaydedilen verilere dayanir ve tibbi tani niteliginde degildir.",
            0, 0, 700, 22, 9);

        AddLabel(footer,
            $"LifeCoach AI | Olusturulma: {DateTime.Now:dd.MM.yyyy HH:mm}",
            0, 25, 700, 22, 9);

        return report;
    }

    private void AddSection(Band band, string text, ref float y)
    {
        var label = new XRLabel
        {
            Text = text,
            BoundsF = new RectangleF(0, y, 700, 30),
            BackColor = Color.FromArgb(20, 55, 75),
            ForeColor = Color.White,
            Font = new DevExpress.Drawing.DXFont(
                "Segoe UI", 12, DevExpress.Drawing.DXFontStyle.Bold)
        };

        band.Controls.Add(label);

        y += 35;
    }

    private void AddLine(Band band, string text, ref float y)
    {
        AddLabel(band, text, 10, y, 690, 25, 11);
        y += 27;
    }

    private void AddLabel(
        Band band, string text,
        float x, float y, float w, float h,
        float size, bool bold = false)
    {
        var label = new XRLabel
        {
            Text = text,
            BoundsF = new RectangleF(x, y, w, h),
            Font = new DevExpress.Drawing.DXFont(
                "Segoe UI",
                size,
                bold
                    ? DevExpress.Drawing.DXFontStyle.Bold
                    : DevExpress.Drawing.DXFontStyle.Regular),
            ForeColor = Color.FromArgb(30, 41, 59)
        };

        band.Controls.Add(label);
    }
}
