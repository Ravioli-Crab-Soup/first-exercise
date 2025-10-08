using System;

class Program
{
    static double CalculateTerm(double a, double b, double c)
    {
        return (a + Math.Sin(a)) / (b + Math.Cos(c));
    }

    static void Main()
    {
        
        double x = CalculateTerm(2, 5, 5)
                 + CalculateTerm(3, 7, 5)
                 + CalculateTerm(5, 11, 11);

        
        Console.WriteLine($"x = {x:F3}");
    }
}