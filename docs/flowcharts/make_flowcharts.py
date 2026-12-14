"""Строит блок-схемы и диаграммы отчёта (SVG -> PNG через rsvg-convert)."""
import os, subprocess
from html import escape

OUT = os.path.dirname(os.path.abspath(__file__))
FONT = 'Liberation Serif, Times New Roman, serif'


class Chart:
    def __init__(self, w, h):
        self.w, self.h, self.body = w, h, []

    def text(self, x, y, s, size=17, anchor='middle'):
        lines = s.split('\n')
        top = y - (len(lines) - 1) * size * 0.6 + size * 0.34
        for i, line in enumerate(lines):
            self.body.append(f'<text x="{x}" y="{top + i * size * 1.2}" font-size="{size}" '
                             f'text-anchor="{anchor}">{escape(line)}</text>')

    def node(self, kind, x, y, s, w=230, h=56):
        a = 'fill="white" stroke="black" stroke-width="1.6"'
        l, r, t, b = x - w / 2, x + w / 2, y - h / 2, y + h / 2
        if kind == 'term':
            self.body.append(f'<rect x="{l}" y="{t}" width="{w}" height="{h}" rx="{h/2}" {a}/>')
        elif kind == 'proc':
            self.body.append(f'<rect x="{l}" y="{t}" width="{w}" height="{h}" {a}/>')
        elif kind == 'io':
            k = 18
            self.body.append(f'<polygon points="{l+k},{t} {r},{t} {r-k},{b} {l},{b}" {a}/>')
        elif kind == 'if':
            self.body.append(f'<polygon points="{x},{t} {r},{y} {x},{b} {l},{y}" {a}/>')
        self.text(x, y, s)

    def line(self, *pts, arrow=True, label=None, at=None):
        d = 'M' + ' L'.join(f'{x},{y}' for x, y in pts)
        m = ' marker-end="url(#a)"' if arrow else ''
        self.body.append(f'<path d="{d}" fill="none" stroke="black" stroke-width="1.6"{m}/>')
        if label:
            self.text(at[0], at[1], label, 16)

    def save(self, name):
        svg = (f'<svg xmlns="http://www.w3.org/2000/svg" width="{self.w}" height="{self.h}" '
               f'viewBox="0 0 {self.w} {self.h}" font-family="{FONT}">'
               '<defs><marker id="a" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="8" '
               'markerHeight="8" orient="auto"><path d="M0,0 L10,5 L0,10 z"/></marker></defs>'
               f'<rect width="100%" height="100%" fill="white"/>{"".join(self.body)}</svg>')
        path = os.path.join(OUT, name)
        with open(path + '.svg', 'w', encoding='utf-8') as f:
            f.write(svg)
        subprocess.run(['rsvg-convert', '-z', '2.2', path + '.svg', '-o', path + '.png'], check=True)


# 1. Вход и разграничение ролей
c = Chart(760, 820)
x = 270
c.node('term', x, 40, 'Начало', 160, 44)
c.node('io', x, 125, 'Главное окно:\nвыбор действия')
c.node('if', x, 235, 'Выбран вход\nадминистратора?', 260, 96)
c.node('io', 590, 235, 'Форма отзыва\n(роль «Пользователь»)', 260, 60)
c.node('io', x, 355, 'Ввод пароля')
c.node('if', x, 465, 'Нажата\n«Отмена»?', 220, 90)
c.node('if', x, 590, 'Пароль верный?', 240, 90)
c.node('proc', 590, 590, 'Сообщение\n«Неверный пароль»', 230)
c.node('proc', x, 705, 'Панель администратора:\nсписок и статистика', 280)
c.node('term', x, 790, 'Конец', 160, 44)
c.line((x, 62), (x, 97)); c.line((x, 153), (x, 187))
c.line((400, 235), (460, 235), label='Нет', at=(428, 220))
c.line((x, 283), (x, 327), label='Да', at=(x + 20, 303))
c.line((x, 383), (x, 420))
c.line((x, 510), (x, 545), label='Нет', at=(x + 24, 526))
c.line((160, 465), (60, 465), (60, 125), (162, 125), label='Да', at=(135, 450))
c.line((390, 590), (475, 590), label='Нет', at=(430, 575))
c.line((x, 635), (x, 677), label='Да', at=(x + 20, 655))
c.line((590, 562), (590, 355), (385, 355))
c.line((x, 733), (x, 768))
# после отправки отзыва работа завершается
c.line((711, 235), (750, 235), (750, 790), (350, 790))
c.save('1_login')

# 2. Добавление отзыва с проверкой
c = Chart(780, 1190)
x = 270
c.node('term', x, 32, 'Начало', 160, 44)
c.node('io', x, 112, 'Ввод имени, даты, категории,\nоценки и текста', 310, 60)
checks = [('Имя заполнено\nи ≤ 50 символов?', 222), ('Дата существует и\nне позже сегодня?', 332),
          ('Категория\nвыбрана?', 442), ('Оценка — целое\nот 1 до 5?', 552),
          ('Текст заполнен\nи ≤ 500 символов?', 662)]
c.line((x, 54), (x, 82))
c.line((x, 142), (x, 177))
for i, (s, y) in enumerate(checks):
    c.node('if', x, y, s, 300, 90)
    c.line((x + 150, y), (500, y), arrow=False, label='Нет', at=(445, y - 14))
    if i < 4:
        c.line((x, y + 45), (x, y + 65), label='Да', at=(x + 20, y + 54))
c.line((500, 662), (500, 222), arrow=False)
c.node('io', 645, 222, 'Сообщение\nоб ошибке', 210, 60)
c.line((500, 222), (549, 222))
c.line((645, 192), (645, 112), (416, 112))
c.line((x, 707), (x, 742), label='Да', at=(x + 20, 722))
c.node('proc', x, 770, 'Загрузка reviews.json', 270)
c.line((x, 798), (x, 825))
c.node('if', x, 870, 'Файл повреждён?', 260, 90)
c.node('proc', 620, 870, 'Резервная копия файла\nи предупреждение', 260, 60)
c.line((400, 870), (490, 870), label='Да', at=(440, 855))
c.line((x, 915), (x, 955), label='Нет', at=(x + 24, 932))
c.line((620, 900), (620, 937), (x, 937))
c.node('proc', x, 983, 'Добавление и сохранение\nотзыва', 270)
c.line((x, 1011), (x, 1040))
c.node('io', x, 1068, '«Отзыв сохранён»', 250)
c.line((x, 1096), (x, 1130))
c.node('term', x, 1154, 'Конец', 160, 44)
c.save('2_validation')

# 3. Расчёт средней оценки
c = Chart(720, 920)
x = 280
c.node('term', x, 32, 'Начало', 160, 44)
c.node('io', x, 112, 'Ввод фильтров:\nкатегория, оценка', 270, 60)
c.node('proc', x, 210, 'Отбор отзывов\n(список из n записей)', 270, 60)
c.node('if', x, 320, 'n = 0?', 200, 90)
c.node('io', 585, 320, 'Вывод\n«нет данных»', 210, 60)
c.node('proc', x, 440, 'sum = 0, i = 1', 230)
c.node('if', x, 545, 'i ≤ n?', 200, 90)
c.node('proc', x, 660, 'sum = sum + оценка[i]\ni = i + 1', 260, 60)
c.node('proc', 585, 545, 'avg = sum / n', 210)
c.node('io', 585, 660, 'Вывод avg', 190)
c.node('term', x, 870, 'Конец', 160, 44)
c.line((x, 54), (x, 82)); c.line((x, 142), (x, 180)); c.line((x, 240), (x, 275))
c.line((380, 320), (480, 320), label='Да', at=(425, 305))
c.line((x, 365), (x, 412), label='Нет', at=(x + 24, 386))
c.line((x, 468), (x, 500))
c.line((x, 590), (x, 630), label='Да', at=(x + 20, 608))
c.line((x, 690), (x, 735), (90, 735), (90, 545), (180, 545))
c.line((380, 545), (480, 545), label='Нет', at=(425, 530))
c.line((585, 573), (585, 632))
c.line((585, 688), (585, 800), (x, 800))
c.line((681, 320), (710, 320), (710, 800), (585, 800), arrow=False)
c.line((x, 800), (x, 848))
c.save('3_average')

# 4. Структура приложения
c = Chart(900, 560)
def box(x, y, title, sub, w=190, h=70):
    c.node('proc', x, y, '', w, h)
    c.text(x, y - 12, title, 18)
    c.text(x, y + 14, sub, 14)
c.text(20, 30, 'Forms — интерфейс', 18, 'start')
box(450, 60, 'HomeForm', 'выбор роли')
box(120, 190, 'GuestForm', 'ввод отзыва')
box(450, 190, 'PasswordForm', 'вход администратора')
box(780, 190, 'AdminForm', 'список и статистика')
c.text(140, 290, 'Services — логика', 18, 'start')
box(120, 340, 'ReviewValidator', 'проверка ввода')
box(340, 340, 'AdminAuth', 'проверка пароля')
box(560, 340, 'ReviewStore', 'чтение и запись')
box(780, 340, 'ReviewStatistics', 'фильтры и средние')
c.text(20, 450, 'Данные', 18, 'start')
box(340, 490, 'Review, Categories', 'модель (Models)', 230)
box(640, 490, 'reviews.json', 'файл на диске')
c.line((390, 95), (120, 155)); c.line((450, 95), (450, 155)); c.line((510, 95), (780, 155))
c.line((120, 225), (120, 305))
c.line((400, 225), (340, 305))
c.line((730, 225), (600, 305)); c.line((790, 225), (790, 305))
c.line((590, 375), (630, 455))
c.line((120, 375), (300, 455))
c.line((760, 375), (400, 455))
c.save('4_structure')

# 5. Диаграмма вариантов использования
c = Chart(900, 520)
def actor(x, y, name):
    a = 'fill="none" stroke="black" stroke-width="1.8"'
    c.body.append(f'<circle cx="{x}" cy="{y-40}" r="14" {a}/><path d="M{x},{y-26} V{y+14} M{x-24},{y-10} H{x+24} '
                  f'M{x},{y+14} L{x-20},{y+44} M{x},{y+14} L{x+20},{y+44}" {a}/>')
    c.text(x, y + 68, name, 18)
def use(y, s):
    c.body.append(f'<ellipse cx="450" cy="{y}" rx="170" ry="34" fill="white" stroke="black" stroke-width="1.6"/>')
    c.text(450, y, s)
c.body.append('<rect x="240" y="15" width="420" height="490" fill="none" stroke="black"/>')
c.text(450, 38, 'Модуль сбора и анализа отзывов', 17)
for y, s in [(90, 'Отправить отзыв'), (170, 'Войти по паролю'), (250, 'Просмотреть отзывы'),
             (330, 'Отфильтровать по категории\nи оценке'), (400, 'Посмотреть средние оценки'),
             (470, 'Выявить критические отзывы')]:
    use(y, s)
actor(90, 110, 'Пользователь')
actor(810, 280, 'Администратор')
c.line((125, 100), (280, 90), arrow=False)
for y in (170, 250, 330, 400, 470):
    c.line((775, 270), (620, y), arrow=False)
c.save('5_usecase')
