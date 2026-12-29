using DevExpress.XtraEditors;
using LifeCoachAI.Core;

namespace LifeCoachAI.UI;

public class CoachPage : XtraUserControl
{
    private readonly IAICoachService coach;
    private readonly int userId;

    private readonly FlowLayoutPanel conversation = new();
    private readonly MemoEdit question = new();
    private readonly SimpleButton send = new();
    private readonly SimpleButton clear = new();
    private readonly Label status = new();

    private bool busy;
    private bool consent;

    private readonly Color navy = Color.FromArgb(20, 37, 46);
    private readonly Color teal = Color.FromArgb(13, 117, 104);
    private readonly Color background = Color.FromArgb(244, 247, 247);

    public CoachPage(int userId, IAICoachService coach)
    {
        this.coach = coach;
        this.userId = userId;

        Dock = DockStyle.Fill;
        BackColor = background;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(5),
            BackColor = background
        };

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 85));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 65));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 125));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 30));

        var header = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = navy
        };

        var title = new Label
        {
            Text = "LifeCoach AI Asistanı",
            Font = new Font("Segoe UI", 21, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(20, 10)
        };

        var subtitle = new Label
        {
            Text = $"{coach.ProviderName} AI | Kişiselleştirilmiş yaşam koçluğu",
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(94, 234, 212),
            AutoSize = true,
            Location = new Point(23, 50)
        };

        clear.Text = "Sohbeti Temizle";
        clear.Dock = DockStyle.Right;
        clear.Width = 155;

        clear.Click += (_, _) =>
        {
            if (busy) return;

            while (conversation.Controls.Count > 0)
                conversation.Controls[0].Dispose();

            Welcome();
        };

        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        header.Controls.Add(clear);

        layout.Controls.Add(header, 0, 0);

        var suggestions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            AutoScroll = true,
            WrapContents = false,
            Padding = new Padding(5)
        };

        string[] prompts =
        {
            "Haftalık durumumu analiz et",
            "Beslenme önerisi ver",
            "Uyku düzenimi değerlendir",
            "Egzersiz planı oluştur"
        };

        foreach (var prompt in prompts)
        {
            var button = new SimpleButton
            {
                Text = prompt,
                Size = new Size(195, 40),
                Margin = new Padding(5)
            };

            button.Click += async (_, _) =>
            {
                if (busy) return;
                question.Text = prompt;
                await SendAsync();
            };

            suggestions.Controls.Add(button);
        }

        layout.Controls.Add(suggestions, 0, 1);

        conversation.Dock = DockStyle.Fill;
        conversation.BackColor = Color.White;
        conversation.AutoScroll = true;
        conversation.FlowDirection = FlowDirection.TopDown;
        conversation.WrapContents = false;
        conversation.Padding = new Padding(12);

        conversation.SizeChanged += (_, _) =>
        {
            foreach (Control message in conversation.Controls)
                message.Width = Math.Max(
                    180, conversation.ClientSize.Width - 55);
        };

        layout.Controls.Add(conversation, 0, 2);

        var composer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(10)
        };

        question.Dock = DockStyle.Fill;
        question.Properties.Appearance.Font =
            new Font("Segoe UI", 12);

        question.Properties.NullValuePrompt =
            "Yaşam koçunuza bir soru sorun...";

        question.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await SendAsync();
            }
        };

        send.Text = "Gönder";
        send.Dock = DockStyle.Right;
        send.Width = 135;

        send.LookAndFeel.UseDefaultLookAndFeel = false;
        send.LookAndFeel.Style =
            DevExpress.LookAndFeel.LookAndFeelStyle.Flat;

        send.Appearance.BackColor = teal;
        send.Appearance.ForeColor = Color.White;
        send.Appearance.Font =
            new Font("Segoe UI", 13, FontStyle.Bold);

        send.Appearance.Options.UseBackColor = true;
        send.Appearance.Options.UseForeColor = true;
        send.Appearance.Options.UseFont = true;

        send.Click += async (_, _) => await SendAsync();

        composer.Controls.Add(question);
        composer.Controls.Add(send);

        layout.Controls.Add(composer, 0, 3);

        status.Dock = DockStyle.Fill;
        status.Text = "Yapay zekâ önerileri tıbbi tavsiye yerine geçmez.";
        status.ForeColor = Color.FromArgb(100, 116, 139);
        status.TextAlign = ContentAlignment.MiddleLeft;

        layout.Controls.Add(status, 0, 4);

        Controls.Add(layout);

        Welcome();
    }

    private void Welcome()
    {
        AddMessage(
            "LifeCoach AI",
            "Merhaba! Ben senin yapay zekâ destekli yaşam koçunum.\n\n" +
            "Beslenme, su tüketimi, kilo, uyku ve egzersiz kayıtlarını " +
            "analiz ederek sana kişiselleştirilmiş öneriler sunabilirim.\n\n" +
            "Bugün sana nasıl yardımcı olabilirim?",
            false);
    }

    private void AddMessage(
        string author, string message, bool isUser)
    {
        int width = Math.Max(250,
            conversation.ClientSize.Width - 55);

        var bubble = new Panel
        {
            Width = width,
            BackColor = isUser
                ? Color.FromArgb(219, 244, 238)
                : Color.FromArgb(244, 247, 247),
            Margin = new Padding(5, 5, 5, 12)
        };

        var name = new Label
        {
            Text = author,
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = isUser ? teal : navy,
            Location = new Point(15, 12),
            AutoSize = true
        };

        var body = new Label
        {
            Text = message,
            Font = new Font("Segoe UI", 11),
            ForeColor = navy,
            Location = new Point(15, 45),
            AutoSize = true,
            UseMnemonic = false,
            MaximumSize = new Size(width - 35, 0)
        };

        var time = new Label
        {
            Text = DateTime.Now.ToString("HH:mm"),
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.Gray,
            AutoSize = true
        };

        bubble.Controls.Add(name);
        bubble.Controls.Add(body);
        bubble.Controls.Add(time);

        void ResizeBubble()
        {
            body.MaximumSize = new Size(
                Math.Max(150, bubble.Width - 35), 0);

            var size = body.GetPreferredSize(
                new Size(body.MaximumSize.Width, 0));

            time.Location = new Point(15, 55 + size.Height);

            bubble.Height = 85 + size.Height;
        }

        bubble.SizeChanged += (_, _) => ResizeBubble();

        conversation.Controls.Add(bubble);

        ResizeBubble();

        conversation.PerformLayout();
        conversation.ScrollControlIntoView(bubble);
        conversation.Refresh();
    }

    private async Task SendAsync()
    {
        if (busy) return;

        var text = question.Text.Trim();

        if (string.IsNullOrWhiteSpace(text))
            return;

        if (!consent)
        {
            var result = XtraMessageBox.Show(
                "Sorunuz, hedefleriniz ve sağlık kayıtlarınızın özeti " +
                $"{coach.ProviderName} yapay zekâ servisine gönderilecektir.\n\n" +
                "Onaylıyor musunuz?",
                "Veri Paylaşımı Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            consent = true;
        }

        busy = true;
        send.Enabled = false;
        clear.Enabled = false;
        question.Enabled = false;

        AddMessage("Siz", text, true);
        question.Text = "";

        send.Text = "Bekleyin...";
        status.Text = "Yapay zekâ kayıtlarınızı analiz ediyor...";

        try
        {
            var answer = await coach.AskAsync(userId, text);

            if (!IsDisposed)
                AddMessage("LifeCoach AI", answer, false);
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                AddMessage("Sistem", ex.Message, false);
        }
        finally
        {
            busy = false;

            if (!IsDisposed)
            {
                send.Enabled = true;
                clear.Enabled = true;
                question.Enabled = true;

                send.Text = "Gönder";
                status.Text =
                    "Yapay zekâ önerileri tıbbi tavsiye yerine geçmez.";

                question.Focus();
            }
        }
    }
}

