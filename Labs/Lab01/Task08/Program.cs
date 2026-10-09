using System;
class Task08
{
    static void Main()
    {
        string? a;
        string? b;

        Console.WriteLine("Введите первое число:");
        a = Console.ReadLine();

        Console.WriteLine("Введите второе число:");
        b = Console.ReadLine();

        double A = Convert.ToDouble(a);
        double B = Convert.ToDouble(b);

        double mins = A - B;
        double absmins = Math.Sqrt(mins * mins);
        double max = (A + B + absmins) / 2;

        Console.WriteLine("Максимальное число: " + max);
    }
}