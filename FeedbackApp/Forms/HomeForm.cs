using FeedbackApp.Models;
using FeedbackApp.Services;

namespace FeedbackApp.Forms;

/// <summary>Главное окно: выбор роли.</summary>
public sealed class HomeForm : Form
{
    private readonly ReviewStore store = new();

    public HomeForm()
    {
        Text = "Отзывы пользователей";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(540, 300);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var title = new Label
        {
            Text = "Сбор и анализ отзывов",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(0, 30, 540, 45)
        };
        var guest = new Button { Text = "Оставить отзыв", Bounds = new Rectangle(65,
            120, 190, 55) };
        guest.Click += (_, _) => AddReview();
        var admin = new Button { Text = "Вход администратора",
            Bounds = new Rectangle(285, 120, 190, 55) };
        admin.Click += (_, _) => OpenAdminPanel();
        var hint = new Label
        {
            Text = "Гость видит только форму отправки отзыва.",
            ForeColor = Color.DimGray,
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(0, 210, 540, 30)
        };

        Controls.AddRange(new Control[] { title, guest, admin, hint });
    }

    private void AddReview()
    {
        using var form = new GuestForm();
        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            List<Review> reviews = store.Load(out string? warning);
            if (warning != null)
                MessageBox.Show(warning, "Внимание", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            reviews.Add(form.NewReview!);
            store.Save(reviews);
            MessageBox.Show("Отзыв сохранён.", "Готово", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Отзыв не сохранён: " + ex.Message, "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OpenAdminPanel()
    {
        using var password = new PasswordForm();
        if (password.ShowDialog(this) != DialogResult.OK)
            return;

        using var panel = new AdminForm(store);
        panel.ShowDialog(this);
    }
}
