using System.Text.Encodings.Web;
using System.Text.Json;
using FeedbackApp.Models;

namespace FeedbackApp.Services;

/// <summary>Чтение и запись отзывов в файле JSON.</summary>
public sealed class ReviewStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            // кириллица без \uXXXX
    };

    public string FilePath { get; }

    public ReviewStore(string? filePath = null) =>
        FilePath = filePath ?? Path.Combine(AppContext.BaseDirectory, "reviews.json");

    /// <summary>
    /// Загружает отзывы. Повреждённый файл сохраняется в резервную копию,
    /// а её описание возвращается в warning. Ошибки доступа к файлу
    /// передаются вызывающему коду, чтобы он не перезаписал данные.
    /// </summary>
    public List<Review> Load(out string? warning)
    {
        warning = null;
        if (!File.Exists(FilePath))
            return new List<Review>();

        string json = File.ReadAllText(FilePath);
        try
        {
            return JsonSerializer.Deserialize<List<Review>>(json)
                ?? new List<Review>();
        }
        catch (JsonException)
        {
            string backup = Path.Combine(
                Path.GetDirectoryName(Path.GetFullPath(FilePath))!,
                $"reviews.broken-{DateTime.Now:yyyyMMdd-HHmmss-fff}.json");
            File.Copy(FilePath, backup);
            warning = "Файл отзывов повреждён. Его копия сохранена как "
                      + Path.GetFileName(backup) + ".";
            return new List<Review>();
        }
    }

    /// <summary>Сначала пишет временный файл, потом заменяет им основной.</summary>
    public void Save(IEnumerable<Review> reviews)
    {
        string temp = FilePath + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(reviews, Options));
        File.Move(temp, FilePath, overwrite: true);
    }
}
