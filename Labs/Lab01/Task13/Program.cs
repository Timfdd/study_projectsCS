using System;
using System.Globalization;
class Task13
{
    static void Main()
    {
        string? a;
        string? b;

        Console.WriteLine("Введите значение первого катета:");
        a = Console.ReadLine();

        Console.WriteLine("Введите значение второго катета:");
        b = Console.ReadLine();

        double A = Math.Pow(Convert.ToDouble(a),2);
        double B = Math.Pow(Convert.ToDouble(b),2);

        double c = Math.Pow(A + B, 1.0 / 2.0);

        Console.WriteLine("Значение гипотенузы: " + Math.Round(c, 5, MidpointRounding.AwayFromZero));
    }
}