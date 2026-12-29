using DevExpress.XtraEditors;
using LifeCoachAI.Core;
using LifeCoachAI.Services;

namespace LifeCoachAI.UI;

public class LoginForm : XtraForm
{
    private readonly IAuthService auth;
    private readonly TextEdit fullName = new();
    private readonly TextEdit email = new();
    private readonly TextEdit password = new();

    private readonly Label heading = new();
    private readonly Label description = new();
    private readonly Label nameLabel = new();
    private readonly SimpleButton submit = new();
    private readonly SimpleButton toggle = new();

    private bool registerMode;

    public User? CurrentUser { get; private set; }

    private readonly Color navy = Color.FromArgb(20, 37, 46);
    private readonly Color teal = Color.FromArgb(13, 117, 104);

    public LoginForm(IAuthService auth)
    {
        this.auth = auth;
        Text = "LifeCoach AI | Hoş Geldiniz";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1000, 650);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 11);

        var left = new Panel
        {
            Dock = DockStyle.Left,
            Width = 430,
            BackColor = navy
        };

        AddText(left, "LifeCoach AI", 35, 80, 32,
            Color.White, true);

        AddText(left, "YAPAY ZEKÂ DESTEKLİ", 40, 150, 13,
            Color.FromArgb(94, 234, 212), true);

        AddText(left, "Kişisel Yaşam Asistanı", 40, 185, 19,
            Color.White, true);

        string[] features =
        {
            "Beslenme ve kalori takibi",
            "Su ve uyku kontrolü",
            "Kilo ve egzersiz analizi",
            "Yapay zekâ yaşam koçu",
            "Kişiselleştirilmiş raporlar"
        };

        for (int i = 0; i < features.Length; i++)
        {
            AddText(left, features[i], 40, 275 + i * 48,
                12, Color.FromArgb(203, 213, 225));
        }

        AddText(left, "LifeCoach AI  |  2026",
            40, 590, 10, Color.FromArgb(148, 163, 184));

        var right = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White
        };

        heading.SetBounds(65, 65, 440, 50);
        heading.Font = new Font("Segoe UI", 28, FontStyle.Bold);
        heading.ForeColor = navy;

        description.SetBounds(68, 125, 440, 35);
        description.ForeColor = Color.FromArgb(100, 116, 139);

        right.Controls.Add(heading);
        right.Controls.Add(description);

        nameLabel.Text = "Ad Soyad";
        nameLabel.SetBounds(68, 180, 400, 25);

        right.Controls.Add(nameLabel);

        ConfigureInput(fullName, 210);
        ConfigureInput(email, 300);
        ConfigureInput(password, 390);

        password.Properties.UseSystemPasswordChar = true;

        AddText(right, "E-posta adresi", 68, 270, 11, navy);
        AddText(right, "Şifre", 68, 360, 11, navy);

        right.Controls.Add(fullName);
        right.Controls.Add(email);
        right.Controls.Add(password);

        submit.SetBounds(68, 460, 430, 52);
        submit.LookAndFeel.UseDefaultLookAndFeel = false;
        submit.LookAndFeel.Style =
            DevExpress.LookAndFeel.LookAndFeelStyle.Flat;

        submit.Appearance.BackColor = teal;
        submit.Appearance.ForeColor = Color.White;
        submit.Appearance.Font =
            new Font("Segoe UI", 13, FontStyle.Bold);

        submit.Appearance.Options.UseBackColor = true;
        submit.Appearance.Options.UseForeColor = true;
        submit.Appearance.Options.UseFont = true;

        submit.Click += (_, _) => Submit();

        toggle.SetBounds(68, 530, 430, 42);

        toggle.Click += (_, _) =>
        {
            registerMode = !registerMode;
            UpdateMode();
        };

        right.Controls.Add(submit);
        right.Controls.Add(toggle);

        Controls.Add(right);
        Controls.Add(left);

        AcceptButton = submit;

        UpdateMode();
    }

    private void ConfigureInput(TextEdit input, int y)
    {
        input.SetBounds(68, y, 430, 42);
        input.Properties.Appearance.Font =
            new Font("Segoe UI", 13);

        input.Properties.Appearance.Options.UseFont = true;
        input.Properties.AutoHeight = false;
    }

    private void UpdateMode()
    {
        heading.Text = registerMode
            ? "Hesap Oluştur"
            : "Hoş Geldiniz";

        description.Text = registerMode
            ? "Sağlıklı yaşam yolculuğunuza bugün başlayın."
            : "Yaşam asistanınıza giriş yapın.";

        fullName.Visible = registerMode;
        nameLabel.Visible = registerMode;

        submit.Text = registerMode
            ? "Hesap Oluştur"
            : "Giriş Yap";

        toggle.Text = registerMode
            ? "Zaten hesabınız var mı? Giriş yapın."
            : "Hesabınız yok mu? Kayıt olun.";
    }

    private void Submit()
    {
        try
        {
            if (registerMode)
            {
                auth.Register(
                    fullName.Text.Trim(),
                    email.Text.Trim(),
                    password.Text);

                XtraMessageBox.Show(
                    "Hesabınız başarıyla oluşturuldu.");

                registerMode = false;
                UpdateMode();
                return;
            }

            CurrentUser = auth.Login(
                email.Text.Trim(),
                password.Text);

            if (CurrentUser == null)
            {
                XtraMessageBox.Show(
                    "E-posta veya şifre hatalı.");
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(ex.Message);
        }
    }

    private void AddText(
        Control parent, string text,
        int x, int y, float size,
        Color color, bool bold = false)
    {
        var label = new Label
        {
            Text = text,
            Location = new Point(x, y),
            AutoSize = true,
            ForeColor = color,
            Font = new Font(
                "Segoe UI",
                size,
                bold ? FontStyle.Bold : FontStyle.Regular)
        };

        parent.Controls.Add(label);
    }
}
