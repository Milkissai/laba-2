using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Лабораторная работа №2");
Console.WriteLine("Введение в C# и .NET");
Console.WriteLine(new string('-', 42));

var profile = ReadProfile();
PrintProfile(profile);

Console.WriteLine();
Console.WriteLine("Проверка простого цикла:");
for (var index = 1; index <= 3; index++)
{
    Console.WriteLine($"  Итерация {index}: {profile.FirstName}");
}

Console.WriteLine();
Console.WriteLine("Работа завершена. Нажмите Enter для выхода.");
Console.ReadLine();

static StudentProfile ReadProfile()
{
    var firstName = ReadRequired("Введите имя");
    var lastName = ReadRequired("Введите фамилию");
    var group = ReadRequired("Введите группу");
    var birthYear = ReadYear("Введите год рождения");

    return new StudentProfile(firstName, lastName, group, birthYear);
}

static string ReadRequired(string prompt)
{
    while (true)
    {
        Console.Write($"{prompt}: ");
        var value = Console.ReadLine()?.Trim() ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(value))
            return value;

        Console.WriteLine("Значение не должно быть пустым.");
    }
}

static int ReadYear(string prompt)
{
    while (true)
    {
        Console.Write($"{prompt}: ");
        var value = Console.ReadLine()?.Trim() ?? string.Empty;
        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var year)
            && year is >= 1900 and <= 2026)
        {
            return year;
        }

        Console.WriteLine("Введите корректный год от 1900 до 2026.");
    }
}

static void PrintProfile(StudentProfile profile)
{
    Console.WriteLine();
    Console.WriteLine("Профиль студента:");
    Console.WriteLine($"  ФИО: {profile.FirstName} {profile.LastName}");
    Console.WriteLine($"  Группа: {profile.Group}");
    Console.WriteLine($"  Год рождения: {profile.BirthYear}");
    Console.WriteLine($"  Возраст: {profile.GetAge(2026)}");
}

internal sealed record StudentProfile(
    string FirstName,
    string LastName,
    string Group,
    int BirthYear)
{
    public int GetAge(int currentYear) => currentYear - BirthYear;
}
