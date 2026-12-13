using FeedbackApp.Models;

namespace FeedbackApp.Services;

/// <summary>Строка сводной таблицы.</summary>
public sealed record SummaryRow(string Title, int Count, double? Average,
    int Critical);

public static class ReviewStatistics
{
    /// <summary>Отзывы с такой оценкой и ниже считаются критическими.</summary>
    public const int CriticalRating = 2;

    public static double? Average(IReadOnlyCollection<Review> items)
    {
        if (items.Count == 0)
            return null;                       // защита от деления на ноль
        int sum = 0;
        foreach (Review review in items)
            sum += review.Rating;
        return (double)sum / items.Count;
    }

    /// <param name="rating">0 означает «все оценки».</param>
    public static List<Review> Filter(IEnumerable<Review> items, string category,
                                      int rating, bool onlyCritical = false) =>
        items.Where(x => category == Categories.AllItems || x.Category == category)
             .Where(x => rating == 0 || x.Rating == rating)
             .Where(x => !onlyCritical || x.Rating <= CriticalRating)
             .ToList();

    public static List<SummaryRow> Summary(IReadOnlyCollection<Review> items)
    {
        var rows = Categories.Items
            .Select(c => Row(c, items.Where(x => x.Category == c).ToList()))
            .ToList();
        rows.Add(Row("Итого", items));
        return rows;
    }

    private static SummaryRow Row(string title, IReadOnlyCollection<Review> items) =>
        new(title, items.Count, Average(items),
            items.Count(x => x.Rating <= CriticalRating));
}
