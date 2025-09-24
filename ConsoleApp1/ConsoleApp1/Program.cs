using System;

class Program
{
    static void Main()
    {
        // Сохраняем оригинальный цвет консоли
        ConsoleColor originalColor = Console.ForegroundColor;

        Console.WriteLine("=== Стихотворение с разноцветным выводом ===\n");

        // Вывод автора - зеленым цветом
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Автор: Александр Пушкин");

        // Вывод названия - желтым цветом
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Название: \"Я помню чудное мгновенье...\"");
        Console.WriteLine();

        // Вывод строфы стихотворения разными цветами
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("Я помню ");

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write("чудное мгновенье: ");

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.Write("Передо мной ");

        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("явилась ты, ");
        