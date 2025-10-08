using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите трехзначное число: ");
        int number = int.Parse(Console.ReadLine());

        // Проверяем, что число трехзначное
        if (number < 100 || number > 999)
        {
            Console.WriteLine("Ошибка! Введите трехзначное число.");
            return;
        }

        // Разделяем число на цифры
        int firstDigit = number / 100;        // Первая цифра
        int lastTwoDigits = number % 100;     // Последние две цифры

        // Составляем новое число: последние две цифры становятся первыми,
        // а первая цифра добавляется в конец
        int result = lastTwoDigits * 10 + firstDigit;

        Console.WriteLine($"Исходное число: {number}");
        Console.WriteLine($"Полученное число: {result}");
    }
}