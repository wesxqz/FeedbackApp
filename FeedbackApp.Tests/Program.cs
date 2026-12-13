using System.Globalization;
using System.Text;
using FeedbackApp.Models;
using FeedbackApp.Services;

Console.OutputEncoding = Encoding.UTF8;
var today = new DateTime(2026, 12, 13);
int passed = 0, total = 0;

void Check(string title, bool ok)
{
    total++;
    if (ok) passed++;
    Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {total,2}. {title}");
}

ValidationResult V(string name = "Анна К.", string date = "01.12.2026",
                   string category = "Сервис", string rating = "5", string comment = "Всё хорошо") =>
    ReviewValidator.Validate(name, date, category, rating, comment, today);

Check("Корректный отзыв принимается", V().IsValid);
Check("Пустое имя отклоняется", V(name: "   ").Field == ReviewField.Name);
Check("Имя из 51 символа отклоняется", V(name: new string('а', 51)).Field == ReviewField.Name);
Check("Дата 31.02.2026 отклоняется", V(date: "31.02.2026").Field == ReviewField.Date);
Check("Дата 15/03/2026 отклоняется", V(date: "15/03/2026").Field == ReviewField.Date);
Check("Дата из будущего отклоняется", V(date: "14.12.2026").Field == ReviewField.Date);
Check("Пустая категория отклоняется", V(category: "").Field == ReviewField.Category);
Check("Оценка «пять» отклоняется", V(rating: "пять").Field == ReviewField.Rating);
Check("Оценки 0 и 6 отклоняются", V(rating: "0").Field == ReviewField.Rating && V(rating: "6").Field == ReviewField.Rating);
Check("Оценки -3 и 4,5 отклоняются", V(rating: "-3").Field == ReviewField.Rating && V(rating: "4,5").Field == ReviewField.Rating);
Check("Пустой текст отклоняется", V(comment: "").Field == ReviewField.Comment);
Check("Пароль: верный принят, «12345» отклонён", AdminAuth.Check("admin2026") && !AdminAuth.Check("12345"));

string dir = Path.Combine(Path.GetTempPath(), "feedback-tests-" + Guid.NewGuid());
Directory.CreateDirectory(dir);
var store = new ReviewStore(Path.Combine(dir, "reviews.json"));

Check("Без файла загружается пустой список", store.Load(out _).Count == 0);
var special = V(comment: "Кавычки \"тест\", запятая | черта\nвторая строка").Review!;
store.Save(new[] { special });
Check("Спецсимволы сохраняются без искажений", store.Load(out _)[0].Comment == special.Comment);

File.WriteAllText(store.FilePath, "[ { повреждено");
var afterBroken = store.Load(out string? warning);
Check("Повреждённый файл копируется в резерв", afterBroken.Count == 0 && warning != null
      && Directory.GetFiles(dir, "reviews.broken-*.json").Length == 1);

var demoPath = Path.Combine(AppContext.BaseDirectory, "../../../../FeedbackApp/SampleData/reviews.json");
var demo = new ReviewStore(demoPath).Load(out _);
Check("Средняя по 8 демо-отзывам равна 3,25", demo.Count == 8 && ReviewStatistics.Average(demo) == 3.25);
var summary = ReviewStatistics.Summary(demo);
Check("Средние по категориям: 4,00; 2,50; 3,00; 3,50",
      summary.Take(4).Select(x => x.Average!.Value.ToString("F2", CultureInfo.InvariantCulture))
             .SequenceEqual(new[] { "4.00", "2.50", "3.00", "3.50" }));
Check("Средняя пустого списка — null", ReviewStatistics.Average(new List<Review>()) == null);
Check("Критических отзывов 3", ReviewStatistics.Filter(demo, Categories.AllItems, 0, true).Count == 3);
Check("Фильтр «ИТ-поддержка» + оценка 2 даёт 1 запись", ReviewStatistics.Filter(demo, "ИТ-поддержка", 2).Count == 1);

Directory.Delete(dir, true);
Console.WriteLine($"\nПройдено: {passed} из {total}");
return passed == total ? 0 : 1;
