using FeedbackApp.Models;
using FeedbackApp.Services;

namespace FeedbackApp.Forms;

/// <summary>Форма нового отзыва.</summary>
public sealed class GuestForm : Form
{
    private readonly TextBox nameBox = new();
    private readonly TextBox dateBox = new();
    private readonly ComboBox categoryBox = new()
        { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox ratingBox = new()
        { DropDownStyle = ComboBoxStyle.DropDown };
    private readonly TextBox commentBox = new() { Multiline = true,
        ScrollBars = ScrollBars.Vertical };
    private readonly Label errorLabel = new() { ForeColor = Color.Firebrick };

    public Review? NewReview { get; private set; }

    public GuestForm()
    {
        Text = "Новый отзыв";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(500, 450);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        AddField("Имя или ник", nameBox, 20, 28);
        AddField("Дата (ДД.ММ.ГГГГ)", dateBox, 60, 28);
        AddField("Категория", categoryBox, 100, 28);
        AddField("Оценка 1–5", ratingBox, 140, 28);
        AddField("Текст отзыва", commentBox, 180, 140);

        dateBox.Text = DateTime.Today.ToString(ReviewValidator.DateFormat,
            System.Globalization.CultureInfo.InvariantCulture);
        categoryBox.Items.AddRange(Categories.Items);
        ratingBox.Items.AddRange(new object[] { "1", "2", "3", "4", "5" });
        errorLabel.Bounds = new Rectangle(24, 332, 450, 45);

        var save = new Button { Text = "Сохранить", Bounds = new Rectangle(160, 388,
            140, 38) };
        save.Click += (_, _) => TrySave();
        var cancel = new Button { Text = "Отмена", Bounds = new Rectangle(320, 388,
            140, 38) };
        cancel.DialogResult = DialogResult.Cancel;
        CancelButton = cancel;

        Controls.AddRange(new Control[] { errorLabel, save, cancel });
    }

    private void AddField(string caption, Control input, int top, int height)
    {
        Controls.Add(new Label { Text = caption, Location = new Point(24, top + 4),
            AutoSize = true });
        input.Bounds = new Rectangle(170, top, 300, height);
        input.TabIndex = top;
        input.TextChanged += (_, _) => errorLabel.Text = "";
            // старое сообщение больше не актуально
        Controls.Add(input);
    }

    private void TrySave()
    {
        ValidationResult result = ReviewValidator.Validate(
            nameBox.Text, dateBox.Text, categoryBox.Text,
            ratingBox.Text, commentBox.Text, DateTime.Today);

        if (!result.IsValid)
        {
            errorLabel.Text = "Ошибка: " + result.Error;
            FieldControl(result.Field).Focus();
            return;
        }

        NewReview = result.Review;
        DialogResult = DialogResult.OK;
    }

    private Control FieldControl(ReviewField field) => field switch
    {
        ReviewField.Name => nameBox,
        ReviewField.Date => dateBox,
        ReviewField.Category => categoryBox,
        ReviewField.Rating => ratingBox,
        _ => commentBox
    };
}
