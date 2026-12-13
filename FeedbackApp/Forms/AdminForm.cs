using System.Globalization;
using FeedbackApp.Models;
using FeedbackApp.Services;

namespace FeedbackApp.Forms;

/// <summary>Панель администратора: список, фильтры и статистика.</summary>
public sealed class AdminForm : Form
{
    private static readonly CultureInfo Ru = CultureInfo.GetCultureInfo("ru-RU");

    private readonly List<Review> all = new();
    private readonly ComboBox categoryFilter = new()
        { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox ratingFilter = new()
        { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DataGridView reviewGrid = CreateGrid();
    private readonly DataGridView summaryGrid = CreateGrid();
    private bool onlyCritical;

    public AdminForm(ReviewStore store)
    {
        Text = "Панель администратора";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(800, 600);
        MinimumSize = new Size(740, 560);
        Font = new Font("Segoe UI", 10);

        categoryFilter.Items.Add(Categories.AllItems);
        categoryFilter.Items.AddRange(Categories.Items);
        categoryFilter.SelectedIndex = 0;
        categoryFilter.Bounds = new Rectangle(15, 18, 200, 30);

        ratingFilter.Items.AddRange(new object[] { "Все оценки", "1", "2", "3", "4",
            "5" });
        ratingFilter.SelectedIndex = 0;
        ratingFilter.Bounds = new Rectangle(230, 18, 140, 30);

        var show = new Button
            { Text = "Показать", Bounds = new Rectangle(385, 16, 110, 32) };
        show.Click += (_, _) => { onlyCritical = false; RefreshData(); };
        var critical = new Button { Text = "Критические (1–2)",
            Bounds = new Rectangle(510, 16, 180, 32) };
        critical.Click += (_, _) => { onlyCritical = true; RefreshData(); };

        AddColumn(reviewGrid, "Имя", 95);
        AddColumn(reviewGrid, "Дата", 85);
        AddColumn(reviewGrid, "Категория", 110);
        AddColumn(reviewGrid, "Оценка", 65);
        AddColumn(reviewGrid, "Отзыв", 260);
        reviewGrid.Bounds = new Rectangle(15, 62, 770, 325);
        reviewGrid.Anchor =
            AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        reviewGrid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        reviewGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        AddColumn(summaryGrid, "Категория", 200);
        AddColumn(summaryGrid, "Отзывов", 100);
        AddColumn(summaryGrid, "Средняя оценка", 130);
        AddColumn(summaryGrid, "Критических", 100);
        summaryGrid.Bounds = new Rectangle(15, 399, 770, 188);
        summaryGrid.Anchor =
            AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        Controls.AddRange(new Control[] { categoryFilter, ratingFilter, show,
            critical, reviewGrid, summaryGrid });

        Load += (_, _) => LoadReviews(store);
    }

    private void LoadReviews(ReviewStore store)
    {
        try
        {
            all.AddRange(store.Load(out string? warning));
            if (warning != null)
                MessageBox.Show(warning, "Внимание", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Не удалось прочитать отзывы: " + ex.Message, "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        RefreshData();
    }

    private void RefreshData()
    {
        // Индекс 0 — «Все оценки», индексы 1–5 совпадают с самой оценкой
        List<Review> filtered = ReviewStatistics.Filter(
            all, categoryFilter.Text, ratingFilter.SelectedIndex, onlyCritical);

        reviewGrid.Rows.Clear();
        foreach (Review r in filtered)
        {
            string date = r.Date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
            reviewGrid.Rows.Add(r.Name, date, r.Category, r.Rating, r.Comment);
        }

        summaryGrid.Rows.Clear();
        foreach (SummaryRow row in ReviewStatistics.Summary(filtered))
        {
            string average = row.Average?.ToString("F2", Ru) ?? "нет данных";
            summaryGrid.Rows.Add(row.Title, row.Count, average, row.Critical);
        }
        summaryGrid.Rows[^1].DefaultCellStyle.Font = new Font(summaryGrid.Font,
            FontStyle.Bold);

        reviewGrid.ClearSelection();
        summaryGrid.ClearSelection();
    }

    private static DataGridView CreateGrid() => new()
    {
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToResizeRows = false,
        RowHeadersVisible = false,
        BackgroundColor = Color.White,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    private static void AddColumn(DataGridView grid, string header, int weight) =>
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = header,
            FillWeight = weight });
}
