using DevExpress.XtraEditors;
using LifeCoachAI.Core;
using LifeCoachAI.Services;

namespace LifeCoachAI.UI;

public class LoginForm : XtraForm
{
    private readonly AuthService auth = new();
    private readonly TextEdit name = new();
    private readonly TextEdit email = new();
    private readonly TextEdit password = new();
    private readonly SimpleButton submit = new();
    private readonly SimpleButton toggle = new();
    private readonly LabelControl heading = new();
    private bool registerMode;

    public User? CurrentUser { get; private set; }

    public LoginForm()
    {
        Text = "LifeCoach AI";
        ClientSize = new Size(480, 570);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(245, 248, 252);

        var brand = new LabelControl
        {
            Text = "LifeCoach AI",
            Location = new Point(55, 40)
        };

        brand.Appearance.Font = new Font("Segoe UI", 28, FontStyle.Bold);
        brand.Appearance.ForeColor = Color.FromArgb(16, 125, 105);
        Controls.Add(brand);

        heading.Text = "Kisisel yasam kocunuza hos geldiniz";
        heading.Location = new Point(58, 105);
        heading.Appearance.Font = new Font("Segoe UI", 12);
        Controls.Add(heading);

        AddField("Ad Soyad", name, 155);
        AddField("E-posta", email, 235);
        AddField("Sifre", password, 315);

        password.Properties.UseSystemPasswordChar = true;

        submit.SetBounds(55, 410, 370, 48);
        submit.Appearance.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        submit.Click += SubmitClick;
        Controls.Add(submit);

        toggle.SetBounds(55, 475, 370, 38);
        toggle.Click += (_, _) =>
        {
            registerMode = !registerMode;
            UpdateMode();
        };

        Controls.Add(toggle);
        AcceptButton = submit;
        UpdateMode();
    }

    private void AddField(string title, TextEdit edit, int y)
    {
        var label = new LabelControl
        {
            Text = title,
            Location = new Point(55, y)
        };

        label.Appearance.Font = new Font("Segoe UI", 11);
        Controls.Add(label);

        edit.SetBounds(55, y + 25, 370, 36);
        edit.Properties.Appearance.Font = new Font("Segoe UI", 12);
        edit.Properties.AutoHeight = false;
        Controls.Add(edit);
    }

    private void UpdateMode()
    {
        name.Enabled = registerMode;
        submit.Text = registerMode ? "Hesap Olustur" : "Giris Yap";
        toggle.Text = registerMode
            ? "Zaten hesabiniz var mi? Giris yapin"
            : "Hesabiniz yok mu? Kayit olun";
    }

    private void SubmitClick(object? sender, EventArgs e)
    {
        try
        {
            CurrentUser = registerMode
                ? auth.Register(name.Text, email.Text, password.Text)
                : auth.Login(email.Text, password.Text);

            if (CurrentUser == null)
            {
                XtraMessageBox.Show("E-posta veya sifre hatali.");
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message, "Uyari");
        }
    }
}
