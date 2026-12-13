using System.Globalization;
using FeedbackApp.Models;

namespace FeedbackApp.Services;

/// <summary>Поле формы, в котором найдена ошибка.</summary>
public enum ReviewField { None, Name, Date, Category, Rating, Comment }

/// <summary>Результат проверки: готовый отзыв или текст ошибки.</summary>
public sealed record ValidationResult(Review? Review, ReviewField Field, string Error)
{
    public bool IsValid => Review != null;
}

public static class ReviewValidator
{
    public const int MaxNameLength = 50;
    public const int MaxCommentLength = 500;
    public const string DateFormat = "dd.MM.yyyy";

    public static ValidationResult Validate(
        string name, string rawDate, string category,
        string rawRating, string comment, DateTime today)
    {
        name = name.Trim();
        comment = comment.Trim();

        if (name.Length == 0)
            return Fail(ReviewField.Name, "Введите имя или ник.");
        if (name.Length > MaxNameLength)
            return Fail(ReviewField.Name,
                $"Имя не должно быть длиннее {MaxNameLength} символов.");

        // TryParseExact не пропустит 31.02.2026: такой даты нет в календаре
        if (!DateTime.TryParseExact(rawDate.Trim(), DateFormat,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            return Fail(ReviewField.Date,
                "Введите существующую дату в формате ДД.ММ.ГГГГ.");
        if (date > today.Date)
            return Fail(ReviewField.Date,
                "Дата отзыва не может быть позже сегодняшней.");

        if (!Categories.Items.Contains(category))
            return Fail(ReviewField.Category, "Выберите категорию из списка.");

        // NumberStyles.None разрешает только цифры: «пять», «-3» и «4,5» отклоняются
        if (!int.TryParse(rawRating.Trim(), NumberStyles.None,
                CultureInfo.InvariantCulture, out int rating) || rating < 1 || rating > 5)
            return Fail(ReviewField.Rating,
                "Оценка должна быть целым числом от 1 до 5.");

        if (comment.Length == 0)
            return Fail(ReviewField.Comment, "Напишите текст отзыва.");
        if (comment.Length > MaxCommentLength)
            return Fail(ReviewField.Comment,
                $"Отзыв не должен быть длиннее {MaxCommentLength} символов.");

        var review = new Review
        {
            Name = name, Date = date, Category = category,
            Rating = rating, Comment = comment
        };
        return new ValidationResult(review, ReviewField.None, "");
    }

    private static ValidationResult Fail(ReviewField field, string error) =>
        new(null, field, error);
}
