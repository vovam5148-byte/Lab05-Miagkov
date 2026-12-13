
using System.ComponentModel.Design.Serialization;

int dayNumber = 6;

switch (dayNumber)
{
    case 6 or 7:
        Console.WriteLine("Выходной");
        break;

    default:
        Console.WriteLine("Будний");
        break;
}



int score = 78;

switch (score) {
    case >= 0 and < 40:
        Console.WriteLine("Неудовлетворительно");
        break;
    case >= 40 and < 60:
        Console.WriteLine("Удовлетворительно");
        break;
    case >= 60 and < 80:
        Console.WriteLine("Хорошо");
        break;
    case >= 80 and <= 100:
        Console.WriteLine("Отлично");
        break;
    default:
        Console.WriteLine("Некорректный балл");
        break;
}


int temperature = 22;
string temperatureResult = temperature switch {
    < 0 => "Мороз",
    >= 0 and <= 14 => "Прохладно",
    >= 15 and <= 24 => "Комфортно",
    >= 25 and <= 34 => "Жарко",
    >= 35 => "Очень жарко"
};

Console.WriteLine(temperatureResult);


string role = "teacher";

string roleResult = role switch {
    "admin" => "Полный доступ",
    "teacher" => "Доступ преподавателя",
    not "admin" => "Ограниченный доступ"
};

Console.WriteLine(roleResult);


int age = 20;
bool hasTicket = true;

switch (age) {
    case >= 18 when hasTicket:
        Console.WriteLine("Вход разрешён");
        break;
    case >= 18:
        Console.WriteLine("Нет билета");
        break;
    default:
        Console.WriteLine("Возраст не подходит");
        break;
}

int level = 2;
switch (level) {
    case 1:
        Console.WriteLine("Начальный уровень");
        break;
    case 2:
        Console.WriteLine("Средний уровень");
        goto case 1;
    case 3:
        Console.WriteLine("Продвинутый уровень");
        break;

}

// A. Время года
Console.WriteLine("Введите номер месяца: ");
int month = Convert.ToInt32(Console.ReadLine());
string season = month switch
{
    12 or 1 or 2 => "Зима",
    3 or 4 or 5 => "Весна",
    6 or 7 or 8 => "Лето",
    9 or 10 or 11 => "Осень",
    _ => "Неверный месяц"
};

Console.WriteLine(season);


// Б

Console.Write("Введите возраст: ");
int categAge = Convert.ToInt32(Console.ReadLine());

string category = categAge switch
{
    < 0 => "Ошибка",
    >= 0 and <= 6 => "Ребёнок",
    >= 7 and <= 17 => "Подросток",
    >= 18 and <= 64 => "Взрослый",
    >= 65 => "Пенсионер"
};

Console.WriteLine(category);

Console.WriteLine("Введите свою фамилию");
string surname = Console.ReadLine()!.Trim();

if (string.IsNullOrEmpty(surname)) {
    Console.WriteLine("Фамилия не введена. Завершение работы.");
    return;
}

Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);
var assigned = Enumerable.Range(1, 10)
    .OrderBy(_ => rnd.Next())
    .Take(2)
    .OrderBy(x => x)
    .ToList();

Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");

Console.WriteLine("==== 1 И 8 вариант ====");
Console.WriteLine("=== Вариант 1. Время года ===");

Console.Write("Введите номер месяца (1–12): ");
int month1 = Convert.ToInt32(Console.ReadLine());

string season2 = month1 switch
{
    12 or 1 or 2 => "Зима",
    3 or 4 or 5 => "Весна",
    6 or 7 or 8 => "Лето",
    9 or 10 or 11 => "Осень",
    _ => "Неверный месяц"
};

Console.WriteLine(season2);


Console.WriteLine("=== Вариант 8. Тип транспорта ===");

Console.Write("Введите тип транспорта: ");
string transport = Console.ReadLine()!.ToLower();

string result = transport switch
{
    "автобус" => "Наземный транспорт",
    "метро" => "Подземный транспорт",
    "такси" => "Индивидуальный транспорт",
    _ => "Неизвестный транспорт"
};

Console.WriteLine(result);

// Индивидуальное
int number = 42;
string result3 = number switch
{
    < 0 => "Отрицательное",
    >= 0 and <= 9 => "Однозначное",
    >= 10 and <= 99 => "Двузначное",
    _ => "Трёхзначное или больше"
};

Console.WriteLine($"Число: {number}");
Console.WriteLine(result3);