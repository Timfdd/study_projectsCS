using System;
class Task10
{
    static void Main()
    {
        string? a;
        string? b;
        string? c;

        Console.WriteLine("Введите первое число:");
        a = Console.ReadLine();

        Console.WriteLine("Введите второе число:");
        b = Console.ReadLine();

        Console.WriteLine("Введите третье число:");
        c = Console.ReadLine();

        double A = Convert.ToDouble(a);
        double B = Convert.ToDouble(b);
        double C = Convert.ToDouble(c);

        double ar = (A + B + C) / 3.0;

        Console.WriteLine("Среднее арифметическое: "+Math.Round(ar, 2, MidpointRounding.AwayFromZero));
    }
}