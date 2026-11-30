using System.Text.Json;
using System.Globalization;
using System.Drawing;
using System.Windows.Forms;

namespace FeedbackApp;

public sealed class Review
{
    public string Name { get; set; } = "";
    public DateTime Date { get; set; }
    public string Category { get; set; } = "";
    public int Rating { get; set; }
    public string Comment { get; set; } = "";
}

static class ReviewStore
{
    public static readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "reviews.json");
    public static List<Review> Load()
    {
        try { return File.Exists(FilePath) ? JsonSerializer.Deserialize<List<Review>>(File.ReadAllText(FilePath)) ?? new() : new(); }
        catch (JsonException) { MessageBox.Show("Файл отзывов поврежден. Начат пустой список."); return new(); }
        catch (IOException ex) { MessageBox.Show("Не удалось прочитать файл: " + ex.Message); return new(); }
    }
    public static void Save(List<Review> reviews) => File.WriteAllText(FilePath, JsonSerializer.Serialize(reviews, new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));
    public static double? Average(IEnumerable<Review> items) { var a = items.ToList(); return a.Count == 0 ? null : a.Average(x => x.Rating); }
    public static List<Review> Filter(IEnumerable<Review> items, string category, int rating) => items.Where(x => (category == "Все" || x.Category == category) && (rating == 0 || x.Rating == rating)).ToList();
}

static class Program
{
    [STAThread]
    static void Main() { ApplicationConfiguration.Initialize(); Application.Run(new HomeForm()); }
}

public sealed class HomeForm : Form
{
    public HomeForm()
    {
        Text = "Отзывы пользователей"; StartPosition = FormStartPosition.CenterScreen; ClientSize = new Size(540, 300); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false;
        var title = new Label { Text = "Сбор и анализ отзывов", Font = new Font("Segoe UI", 18, FontStyle.Bold), AutoSize = true, Location = new Point(105, 35) };
        var guest = new Button { Text = "Оставить отзыв", Location = new Point(65, 120), Size = new Size(180, 55) };
        guest.Click += (_, _) => { using var f = new GuestForm(); if (f.ShowDialog(this) == DialogResult.OK) { var list = ReviewStore.Load(); list.Add(f.NewReview!); try { ReviewStore.Save(list); MessageBox.Show("Отзыв сохранен."); } catch (IOException ex) { MessageBox.Show("Ошибка сохранения: " + ex.Message); } } };
        var admin = new Button { Text = "Вход администратора", Location = new Point(280, 120), Size = new Size(195, 55) };
        admin.Click += (_, _) => { using var p = new PasswordForm(); if (p.ShowDialog(this) == DialogResult.OK) using (var a = new AdminForm()) a.ShowDialog(this); };
        Controls.AddRange(new Control[] { title, guest, admin, new Label { Text = "Гость видит только форму отправки отзыва.", AutoSize = true, Location = new Point(115, 215), ForeColor = Color.DimGray } });
    }
}

public sealed class GuestForm : Form
{
    readonly TextBox name = new(), comment = new(); readonly DateTimePicker date = new(); readonly ComboBox category = new(), rating = new();
    public Review? NewReview { get; private set; }
    public GuestForm()
    {
        Text = "Новый отзыв"; StartPosition = FormStartPosition.CenterParent; ClientSize = new Size(500, 450); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false;
        void Label(string t,int y) => Controls.Add(new Label { Text=t,Location=new Point(24,y+4),AutoSize=true });
        Label("Имя или ник",20); name.SetBounds(160,20,300,28);
        Label("Дата",60); date.SetBounds(160,60,300,28); date.Format=DateTimePickerFormat.Custom; date.CustomFormat="dd.MM.yyyy";
        Label("Категория",100); category.SetBounds(160,100,300,28); category.DropDownStyle=ComboBoxStyle.DropDownList; category.Items.AddRange(new object[]{"Сервис","Качество товара","Скорость работы","ИТ-поддержка"}); category.SelectedIndex=0;
        Label("Оценка 1–5",140); rating.SetBounds(160,140,300,28); rating.DropDownStyle=ComboBoxStyle.DropDownList; rating.Items.AddRange(new object[]{"1","2","3","4","5"}); rating.SelectedIndex=4;
        Label("Текст отзыва",180); comment.SetBounds(160,180,300,150); comment.Multiline=true; comment.ScrollBars=ScrollBars.Vertical;
        var save=new Button{Text="Сохранить",Location=new Point(160,365),Size=new Size(130,38)}; save.Click+=(_,_)=>{ if(string.IsNullOrWhiteSpace(name.Text)||string.IsNullOrWhiteSpace(comment.Text)){MessageBox.Show("Заполните имя и текст отзыва.");return;} NewReview=new Review{Name=name.Text.Trim(),Date=date.Value.Date,Category=category.Text,Rating=int.Parse(rating.Text,CultureInfo.InvariantCulture),Comment=comment.Text.Trim()}; DialogResult=DialogResult.OK;Close();};
        var cancel=new Button{Text="Отмена",Location=new Point(305,365),Size=new Size(130,38)};cancel.Click+=(_,_)=>Close(); Controls.AddRange(new Control[]{name,date,category,rating,comment,save,cancel});
    }
}

public sealed class PasswordForm : Form
{
    public PasswordForm(){Text="Вход администратора";StartPosition=FormStartPosition.CenterParent;ClientSize=new Size(360,150);FormBorderStyle=FormBorderStyle.FixedDialog;var box=new TextBox{Location=new Point(30,25),Width=295,UseSystemPasswordChar=true};var ok=new Button{Text="Войти",Location=new Point(75,75),Width=95};var cancel=new Button{Text="Отмена",Location=new Point(190,75),Width=95};ok.Click+=(_,_)=>{if(box.Text=="admin2026")DialogResult=DialogResult.OK;else MessageBox.Show("Неверный пароль.");};cancel.Click+=(_,_)=>Close();Controls.AddRange(new Control[]{new Label{Text="Пароль администратора",Location=new Point(30,5),AutoSize=true},box,ok,cancel});AcceptButton=ok;}
}

public sealed class AdminForm : Form
{
    readonly List<Review> all=ReviewStore.Load(); readonly DataGridView grid=new(); readonly ComboBox cat=new(), rate=new(); readonly Label stats=new(); bool onlyCritical=false;
    static readonly string[] Categories={"Все","Сервис","Качество товара","Скорость работы","ИТ-поддержка"};
    public AdminForm()
    {
        Text="Панель администратора";StartPosition=FormStartPosition.CenterParent;Size=new Size(950,580);
        cat.DropDownStyle=ComboBoxStyle.DropDownList;cat.Items.AddRange(Categories);cat.SelectedIndex=0;cat.SetBounds(20,18,220,30);
        rate.DropDownStyle=ComboBoxStyle.DropDownList;rate.Items.AddRange(new object[]{"Все оценки","1","2","3","4","5"});rate.SelectedIndex=0;rate.SetBounds(260,18,150,30);
        var refresh=new Button{Text="Показать",Location=new Point(430,18),Size=new Size(100,30)};refresh.Click+=(_,_)=>{onlyCritical=false;RefreshGrid();};
        var criticalButton=new Button{Text="Критические (1–2)",Location=new Point(545,18),Size=new Size(150,30)};criticalButton.Click+=(_,_)=>{onlyCritical=true;RefreshGrid();};
        grid.SetBounds(20,65,890,380);grid.ReadOnly=true;grid.AllowUserToAddRows=false;grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect;
        stats.SetBounds(20,465,890,65);stats.Font=new Font("Segoe UI",10,FontStyle.Bold);
        Controls.AddRange(new Control[]{cat,rate,refresh,criticalButton,grid,stats});RefreshGrid();
    }
    void RefreshGrid(){int r=rate.SelectedIndex;var filtered=ReviewStore.Filter(all,cat.Text,r==0?0:r);if(onlyCritical)filtered=filtered.Where(x=>x.Rating<=2).ToList();grid.DataSource=null;grid.DataSource=filtered.Select(x=>new{Name=x.Name,Date=x.Date.ToString("dd.MM.yyyy"),x.Category,Rating=x.Rating,Comment=x.Comment}).ToList();var avg=ReviewStore.Average(filtered);var critical=filtered.Count(x=>x.Rating<=2);stats.Text=$"Отзывов: {filtered.Count}    Средняя оценка: {(avg.HasValue?avg.Value.ToString("F2"):"нет данных")}    Критических (1–2): {critical}\n"+string.Join("    ",Categories.Skip(1).Select(c=>{var a=ReviewStore.Average(filtered.Where(x=>x.Category==c));return $"{c}: {(a.HasValue?a.Value.ToString("F2"):"нет данных")}";}));}
}




