using DevExpress.XtraEditors;
using LifeCoachAI.Services;

namespace LifeCoachAI.UI;

public class ApiSettingsForm : XtraForm
{
    public ApiSettingsForm()
    {
        Text = "LifeCoach AI | API Ayarlari";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(550, 330);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var title = new Label
        {
            Text = "Yapay Zeka Baglanti Ayarlari",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            AutoSize = true,
            Location = new Point(25, 25)
        };

        var info = new Label
        {
            Text = "Groq API anahtariniz Windows tarafindan sifrelenir.",
            AutoSize = true,
            Location = new Point(28, 85)
        };

        var key = new TextEdit();

        key.SetBounds(28, 125, 490, 40);
        key.Properties.UseSystemPasswordChar = true;
        key.Properties.AutoHeight = false;
        key.Text = ApiKeyStore.Load() ?? "";

        var save = new SimpleButton
        {
            Text = "Guvenli Kaydet",
            Location = new Point(28, 190),
            Size = new Size(240, 45)
        };

        save.Click += (_, _) =>
        {
            try
            {
                ApiKeyStore.Save(key.Text);

                XtraMessageBox.Show(
                    "API anahtari guvenli olarak kaydedildi.");

                Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message);
            }
        };

        var delete = new SimpleButton
        {
            Text = "Kayitli Anahtari Sil",
            Location = new Point(278, 190),
            Size = new Size(240, 45)
        };

        delete.Click += (_, _) =>
        {
            ApiKeyStore.Delete();
            key.Text = "";

            XtraMessageBox.Show("Kayitli anahtar silindi.");
        };

        Controls.Add(title);
        Controls.Add(info);
        Controls.Add(key);
        Controls.Add(save);
        Controls.Add(delete);

        AppTheme.Apply(this);
    }
}
