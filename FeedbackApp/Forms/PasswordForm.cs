using FeedbackApp.Services;

namespace FeedbackApp.Forms;

/// <summary>Окно ввода пароля администратора.</summary>
public sealed class PasswordForm : Form
{
    public PasswordForm()
    {
        Text = "Вход администратора";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(360, 150);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var caption = new Label { Text = "Пароль администратора",
            Location = new Point(30, 12), AutoSize = true };
        var box = new TextBox { Bounds = new Rectangle(30, 38, 300, 28),
            UseSystemPasswordChar = true };
        var ok = new Button { Text = "Войти", Bounds = new Rectangle(75, 90, 100,
            34) };
        var cancel = new Button { Text = "Отмена", Bounds = new Rectangle(190, 90,
            100, 34), DialogResult = DialogResult.Cancel };

        ok.Click += (_, _) =>
        {
            if (AdminAuth.Check(box.Text))
            {
                DialogResult = DialogResult.OK;
                return;
            }
            MessageBox.Show("Неверный пароль.", "Отказ в доступе",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            box.Clear();
            box.Focus();
        };

        Controls.AddRange(new Control[] { caption, box, ok, cancel });
        AcceptButton = ok;
        CancelButton = cancel;
        ActiveControl = box;
    }
}
