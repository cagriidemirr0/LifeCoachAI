using LifeCoachAI.Data;
using DevExpress.XtraEditors;

namespace LifeCoachAI.UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("Office 2019 Colorful");

        try
        {
            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();
            }

            using var login = new LoginForm();

            if (login.ShowDialog() == DialogResult.OK
                && login.CurrentUser != null)
            {
                Application.Run(
                    new DashboardForm(login.CurrentUser));
            }
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Sistem Hatasi");
        }
    }
}

