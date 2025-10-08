using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите значение x: ");
        double x = double.Parse(Console.ReadLine());

        double result = CalculateFunction(x);
        Console.WriteLine($"f({x}) = {result}");
    }

    static double CalculateFunction(double x)
    {
        return Math.Sqrt(Math.Pow(2, x) + x * x + Math.Pow(x, 3));
    }
}