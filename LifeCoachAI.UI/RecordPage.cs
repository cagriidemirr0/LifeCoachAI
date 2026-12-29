using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using LifeCoachAI.Core;
using LifeCoachAI.Services;

namespace LifeCoachAI.UI;

public class RecordPage<T> : XtraUserControl
    where T : HealthRecord, new()
{
    private readonly int userId;
    private readonly IRepository<T> repository;

    private readonly GridControl grid = new();
    private readonly GridView view;
    private readonly DateEdit date = new();
    private readonly FlowLayoutPanel fields = new();
    private readonly Dictionary<string, BaseEdit> editors = new();

    private int selectedId;
    private readonly Label recordStatus = new();

    public RecordPage(int userId, IRepository<T> repository)
    {
        this.repository = repository;
        this.userId = userId;

        Dock = DockStyle.Fill;

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0),
            Padding = new Padding(10, 6, 10, 6),
            WrapContents = false,
            AutoScroll = true
        };

        BackColor = AppTheme.Background;
        fields.Dock = DockStyle.Fill;
        fields.BackColor = Color.White;
        fields.Margin = new Padding(0);
        fields.Padding = new Padding(10, 5, 10, 4);
        fields.WrapContents = false;
        fields.AutoScroll = true;

        date.DateTime = DateTime.Today;
        AddField("Tarih", date);

        if (typeof(T) == typeof(NutritionRecord))
        {
            AddField("Besin adi", new TextEdit());
            AddNumber("Kalori (kcal)", 15000);
            AddNumber("Protein (g)", 1000);
        }
        else if (typeof(T) == typeof(WaterRecord))
        {
            AddNumber("Su (ml)", 10000);
        }
        else if (typeof(T) == typeof(WeightRecord))
        {
            AddNumber("Kilo (kg)", 500);
        }
        else if (typeof(T) == typeof(SleepRecord))
        {
            AddNumber("Uyku (saat)", 24);
        }
        else if (typeof(T) == typeof(ExerciseRecord))
        {
            AddField("Aktivite", new TextEdit());
            AddNumber("Sure (dk)", 1440);
            AddNumber("Yakilan kalori", 10000);
        }

        AddButton(toolbar, "Yeni Kayıt", ResetFields);
        AddButton(toolbar, "Kaydet", SaveRecord);
        AddButton(toolbar, "Güncelle", UpdateRecord);
        AddButton(toolbar, "Sil", DeleteRecord);
        AddButton(toolbar, "Yenile", RefreshGrid);

        grid.Dock = DockStyle.Fill;

        view = new GridView(grid);
        grid.MainView = view;
        grid.ViewCollection.Add(view);

        view.OptionsBehavior.Editable = false;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ShowAutoFilterRow = true;

        view.RowClick += (_, _) => LoadSelected();

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4,
            BackColor = AppTheme.Background, Margin = new Padding(0)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        recordStatus.Dock = DockStyle.Fill;
        recordStatus.TextAlign = ContentAlignment.MiddleLeft;
        recordStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        recordStatus.ForeColor = AppTheme.Navy;
        recordStatus.Margin = new Padding(2, 0, 0, 0);
        grid.Margin = new Padding(0);
        layout.Controls.Add(fields, 0, 0);
        layout.Controls.Add(toolbar, 0, 1);
        layout.Controls.Add(recordStatus, 0, 2);
        layout.Controls.Add(grid, 0, 3);
        Controls.Add(layout);

        RefreshGrid();
    }

    private void AddField(string title, BaseEdit edit)
    {
        var panel = new Panel
        {
            Width = 175,
            Height = 70,
            BackColor = Color.White,
            Margin = new Padding(2, 0, 4, 0)
        };

        var label = new LabelControl
        {
            Text = title switch
            {
                "Besin adi" => "Besin adı",
                "Sure (dk)" => "Süre (dk)",
                "Yakilan kalori" => "Yakılan kalori",
                _ => title
            },
            Location = new Point(5, 6)
        };

        edit.SetBounds(5, 29, 160, 34);

        panel.Controls.Add(label);
        panel.Controls.Add(edit);
        fields.Controls.Add(panel);

        editors[title] = edit;
    }

    private void AddNumber(string title, decimal max)
    {
        var edit = new SpinEdit();
        edit.Properties.MinValue = 0;
        edit.Properties.MaxValue = max;
        AddField(title, edit);
    }

    private void AddButton(
        FlowLayoutPanel panel, string text, Action action)
    {
        var button = new SimpleButton
        {
            Text = text,
            Width = 115,
            Height = 36,
            Margin = new Padding(0, 0, 7, 0)
        };

        button.Click += (_, _) =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Uyari");
            }
        };

        panel.Controls.Add(button);
    }

    private double Number(string key) =>
        Convert.ToDouble(editors[key].EditValue ?? 0);

    private string Value(string key) =>
        editors[key].Text.Trim();

    private T ReadRecord()
    {
        var record = new T
        {
            Id = selectedId,
            UserId = userId,
            Date = date.DateTime.Date
        };

        switch (record)
        {
            case NutritionRecord n:
                n.FoodName = Value("Besin adi");
                n.Calories = Number("Kalori (kcal)");
                n.Protein = Number("Protein (g)");
                break;

            case WaterRecord w:
                w.Milliliters = Number("Su (ml)");
                break;

            case WeightRecord w:
                w.Kilograms = Number("Kilo (kg)");
                break;

            case SleepRecord s:
                s.Hours = Number("Uyku (saat)");
                break;

            case ExerciseRecord e:
                e.Activity = Value("Aktivite");
                e.Minutes = (int)Number("Sure (dk)");
                e.CaloriesBurned = Number("Yakilan kalori");
                break;
        }

        return record;
    }

    private void SaveRecord()
    {
        selectedId = 0;
        repository.Add(ReadRecord());
        RefreshGrid();
        ResetFields();
        XtraMessageBox.Show("Kayit eklendi.");
    }

    private void UpdateRecord()
    {
        if (selectedId == 0)
            throw new Exception("Once kayit secin.");

        repository.Update(ReadRecord());
        RefreshGrid();
        ResetFields();
    }

    private void DeleteRecord()
    {
        if (selectedId == 0)
            throw new Exception("Once kayit secin.");

        if (XtraMessageBox.Show(
            "Kayit silinsin mi?", "Onay",
            MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;

        repository.Delete(selectedId, userId);
        RefreshGrid();
        ResetFields();
    }

    private void RefreshGrid()
    {
        var records = repository.GetAll(userId);
        grid.DataSource = records;
        recordStatus.Text = $"Kayıtlar ({records.Count})";
        view.PopulateColumns();

        foreach (string field in new[] { "Id", "UserId", "User" })
        {
            var column = view.Columns.ColumnByFieldName(field);
            if (column != null)
                column.Visible = false;
        }

        var captions = new Dictionary<string, string>
        {
            ["Date"] = "Tarih",
            ["FoodName"] = "Besin",
            ["Calories"] = "Kalori",
            ["Protein"] = "Protein (g)",
            ["Milliliters"] = "Su (ml)",
            ["Kilograms"] = "Kilo (kg)",
            ["Hours"] = "Uyku (saat)",
            ["Activity"] = "Aktivite",
            ["Minutes"] = "Süre (dk)",
            ["CaloriesBurned"] = "Yakılan kalori"
        };

        foreach (var item in captions)
        {
            var column = view.Columns.ColumnByFieldName(item.Key);
            if (column != null)
                column.Caption = item.Value;
        }

        view.BestFitColumns();
    }

    private void ResetFields()
    {
        selectedId = 0;

        foreach (var edit in editors.Values)
        {
            if (edit is SpinEdit)
                edit.EditValue = 0;
            else if (edit is TextEdit && edit is not DateEdit)
                edit.Text = "";
        }

        date.DateTime = DateTime.Today;
    }

    private void LoadSelected()
    {
        if (view.GetFocusedRow() is not T record)
            return;

        selectedId = record.Id;
        date.DateTime = record.Date;

        switch (record)
        {
            case NutritionRecord n:
                editors["Besin adi"].EditValue = n.FoodName;
                editors["Kalori (kcal)"].EditValue = n.Calories;
                editors["Protein (g)"].EditValue = n.Protein;
                break;

            case WaterRecord w:
                editors["Su (ml)"].EditValue = w.Milliliters;
                break;

            case WeightRecord w:
                editors["Kilo (kg)"].EditValue = w.Kilograms;
                break;

            case SleepRecord s:
                editors["Uyku (saat)"].EditValue = s.Hours;
                break;

            case ExerciseRecord e:
                editors["Aktivite"].EditValue = e.Activity;
                editors["Sure (dk)"].EditValue = e.Minutes;
                editors["Yakilan kalori"].EditValue = e.CaloriesBurned;
                break;
        }
    }
}
