namespace FeedbackApp.Models;

/// <summary>Один отзыв пользователя.</summary>
public sealed class Review
{
    public string Name { get; set; } = "";
    public DateTime Date { get; set; }
    public string Category { get; set; } = "";
    public int Rating { get; set; }
    public string Comment { get; set; } = "";
}
