using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите длину ребра тетраэдра: ");
        double a = double.Parse(Console.ReadLine());

        
        if (a <= 0)
        {
            Console.WriteLine("Ошибка! Длина ребра должна быть положительной.");
            return;
        }

        
        double volume = (Math.Pow(a, 3) * Math.Sqrt(2)) / 12;

        
        double surfaceArea = Math.Pow(a, 2) * Math.Sqrt(3);

        
        Console.WriteLine($"Длина ребра тетраэдра: {a}");
        Console.WriteLine($"Объем тетраэдра: {volume:F4}");
        Console.WriteLine($"Площадь поверхности: {surfaceArea:F4}");
    }
}