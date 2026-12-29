using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace LifeCoachAI.UI;

public static class AppTheme
{
    public static readonly Color Navy =
        Color.FromArgb(20, 37, 46);

    public static readonly Color Teal =
        Color.FromArgb(13, 117, 104);

    public static readonly Color Background =
        Color.FromArgb(244, 247, 247);

    public static void Apply(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            if (control is SimpleButton button)
            {
                StyleButton(button);
            }
            else if (control is GridControl grid)
            {
                StyleGrid(grid);
            }
            else if (control is BaseEdit editor)
            {
                editor.Properties.Appearance.Font =
                    new Font("Segoe UI", 11);

                editor.Properties.Appearance.Options.UseFont = true;
            }
            else if (control is LabelControl label)
            {
                label.Appearance.ForeColor = Navy;
                label.Appearance.Options.UseForeColor = true;
            }

            if (control.HasChildren)
                Apply(control);
        }
    }

    private static void StyleButton(SimpleButton button)
    {
        string text = button.Text.ToLowerInvariant();

        Color color = Teal;

        if (text.Contains("sil"))
            color = Color.FromArgb(177, 54, 62);
        else if (text.Contains("güncelle") ||
                 text.Contains("guncelle"))
            color = Color.FromArgb(28, 107, 137);
        else if (text.Contains("yeni") ||
                 text.Contains("temizle") ||
                 text.Contains("yenile"))
            color = Color.FromArgb(75, 94, 101);

        button.LookAndFeel.UseDefaultLookAndFeel = false;

        button.LookAndFeel.Style =
            DevExpress.LookAndFeel.LookAndFeelStyle.Flat;

        button.Appearance.BackColor = color;
        button.Appearance.ForeColor = Color.White;

        button.Appearance.Font =
            new Font("Segoe UI", 10, FontStyle.Bold);

        button.Appearance.Options.UseBackColor = true;
        button.Appearance.Options.UseForeColor = true;
        button.Appearance.Options.UseFont = true;
    }

    private static void StyleGrid(GridControl grid)
    {
        if (grid.MainView is not GridView view)
            return;

        view.RowHeight = 40;
        view.ColumnPanelRowHeight = 42;

        view.OptionsView.EnableAppearanceEvenRow = true;
        view.OptionsView.ShowIndicator = false;

        view.Appearance.Row.Font =
            new Font("Segoe UI", 10);

        view.Appearance.Row.ForeColor = Navy;

        view.Appearance.EvenRow.BackColor =
            Color.FromArgb(246, 249, 249);

        view.Appearance.HeaderPanel.Font =
            new Font("Segoe UI", 11, FontStyle.Bold);

        view.Appearance.HeaderPanel.ForeColor = Navy;

        view.Appearance.Row.Options.UseFont = true;
        view.Appearance.Row.Options.UseForeColor = true;
        view.Appearance.EvenRow.Options.UseBackColor = true;
        view.Appearance.HeaderPanel.Options.UseFont = true;
        view.Appearance.HeaderPanel.Options.UseForeColor = true;
    }
}
