using DevExpress.XtraEditors;
using LifeCoachAI.Services;

namespace LifeCoachAI.UI;

public class CoachPage : XtraUserControl
{
    private readonly IAICoachService coach = new GroqCoachService();
    private readonly MemoEdit conversation = new();
    private readonly MemoEdit question = new();
    private readonly SimpleButton send = new();
    private readonly int userId;

    public CoachPage(int userId)
    {
        this.userId = userId;

        Dock = DockStyle.Fill;

        conversation.Dock = DockStyle.Fill;
        conversation.Properties.ReadOnly = true;
        conversation.Properties.Appearance.Font =
            new Font("Segoe UI", 12);

        conversation.Text =
            "LifeCoach AI: Merhaba! Ben sizin yapay zeka destekli yaşam koçunuzum.\r\n\r\n" +
            "Beslenme, uyku, egzersiz ve hedefleriniz hakkında bana soru sorabilirsiniz.\r\n\r\n" +
            "Önerilerim tıbbi teşhis veya tedavi yerine geçmez.\r\n\r\n";

        var bottom = new PanelControl
        {
            Dock = DockStyle.Bottom,
            Height = 150
        };

        question.Dock = DockStyle.Fill;
        question.Properties.Appearance.Font =
            new Font("Segoe UI", 12);

        send.Text = "Yapay Zekaya Sor";
        send.Dock = DockStyle.Right;
        send.Width = 170;
        send.Click += async (_, _) => await SendAsync();

        var suggestions = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            AutoScroll = true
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
                Width = 190,
                Height = 35
            };

            button.Click += (_, _) => question.Text = prompt;
            suggestions.Controls.Add(button);
        }

        bottom.Controls.Add(question);
        bottom.Controls.Add(send);

        Controls.Add(conversation);
        Controls.Add(bottom);
        Controls.Add(suggestions);
    }

    private async Task SendAsync()
    {
        string message = question.Text.Trim();

        if (message.Length == 0)
            return;

        if (XtraMessageBox.Show(
            "Sorunuz, hedefleriniz ve sağlık kayıtlarınız Groq servisine gönderilecek. Onaylıyor musunuz?",
            "Veri Paylaşımı",
            MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;

        send.Enabled = false;
        question.Enabled = false;

        conversation.Text +=
            $"\r\nSiz: {message}\r\n\r\n";

        question.Text = "";
        send.Text = "Analiz ediliyor...";

        try
        {
            var answer = await coach.AskAsync(userId, message);

            if (!IsDisposed)
                conversation.Text +=
                    $"LifeCoach AI:\r\n{answer}\r\n\r\n";
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                conversation.Text +=
                    $"Sistem: {ex.Message}\r\n\r\n";
        }
        finally
        {
            if (!IsDisposed)
            {
                send.Enabled = true;
                question.Enabled = true;
                send.Text = "Yapay Zekaya Sor";
                conversation.SelectionStart = conversation.Text.Length;
            }
        }
    }
}

