using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using LifeCoachAI.Core;

namespace LifeCoachAI.UI;

public class GoalsPage : XtraUserControl
{
    private readonly int userId;
    private readonly IGoalService goals;
    private readonly GridControl grid = new();
    private readonly GridView view;
    private readonly TextEdit title = new();
    private readonly DateEdit target = new();
    private readonly CheckEdit completed = new();

    private int selectedId;

    public GoalsPage(int userId, IGoalService goals)
    {
        this.goals = goals;
        this.userId = userId;
        Dock = DockStyle.Fill;

        var bar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 100,
            Padding = new Padding(10),
            AutoScroll = true
        };

        title.Width = 250;
        title.Properties.NullValuePrompt = "Hedefinizi yazin";

        target.Width = 140;
        target.DateTime = DateTime.Today.AddDays(30);

        completed.Text = "Tamamlandi";
        completed.Width = 120;

        bar.Controls.Add(title);
        bar.Controls.Add(target);
        bar.Controls.Add(completed);

        AddButton(bar, "Ekle", () => Save(false));
        AddButton(bar, "Guncelle", () => Save(true));
        AddButton(bar, "Sil", Delete);
        AddButton(bar, "Yeni", Reset);

        grid.Dock = DockStyle.Fill;
        view = new GridView(grid);
        grid.MainView = view;
        grid.ViewCollection.Add(view);

        view.OptionsBehavior.Editable = false;
        view.OptionsView.ShowGroupPanel = false;

        view.RowClick += (_, _) =>
        {
            if (view.GetFocusedRow() is Goal goal)
            {
                selectedId = goal.Id;
                title.Text = goal.Title;
                target.DateTime = goal.TargetDate;
                completed.Checked = goal.IsCompleted;
            }
        };

        Controls.Add(grid);
        Controls.Add(bar);

        RefreshData();
    }

    private void AddButton(
        FlowLayoutPanel bar, string text, Action action)
    {
        var button = new SimpleButton
        {
            Text = text,
            Width = 100,
            Height = 30
        };

        button.Click += (_, _) =>
        {
            try { action(); }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message);
            }
        };

        bar.Controls.Add(button);
    }

    private void Save(bool update)
    {
        goals.Save(userId, update ? selectedId : null, title.Text,
            target.DateTime, completed.Checked);

        RefreshData();
        Reset();
    }

    private void Delete()
    {
        if (selectedId <= 0)
            throw new InvalidOperationException("Hedef seçin.");

        if (XtraMessageBox.Show(
            "Hedef silinsin mi?", "Onay",
            MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;

        goals.Delete(userId, selectedId);

        RefreshData();
        Reset();
    }

    private void Reset()
    {
        selectedId = 0;
        title.Text = "";
        target.DateTime = DateTime.Today.AddDays(30);
        completed.Checked = false;
    }

    private void RefreshData()
    {
        grid.DataSource = goals.GetAll(userId);

        view.PopulateColumns();

        foreach (string field in new[] { "Id", "UserId", "User" })
        {
            var column = view.Columns.ColumnByFieldName(field);
            if (column != null)
                column.Visible = false;
        }

        view.Columns["Title"].Caption = "Hedef";
        view.Columns["TargetDate"].Caption = "Hedef tarihi";
        view.Columns["IsCompleted"].Caption = "Tamamlandi";

        view.BestFitColumns();
    }
}
