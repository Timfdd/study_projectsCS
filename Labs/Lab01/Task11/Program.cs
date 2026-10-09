using System;
class Task11
{
    static void Main()
    {
        string? a;
        string? b;
        string? c;

        Console.WriteLine("Введите стоимость первого товара:");
        a = Console.ReadLine();

        Console.WriteLine("Введите стоимость второго товара:");
        b = Console.ReadLine();

        Console.WriteLine("Введите стоимость третьего товара:");
        c = Console.ReadLine();

        double A = Convert.ToDouble(a);
        double B = Convert.ToDouble(b);
        double C = Convert.ToDouble(c);

        double sum = A + B + C;
        double sk = sum * 0.13;

        Console.WriteLine("Общая сумма скидки: " + Math.Round(sk, 1, MidpointRounding.AwayFromZero));
    }
}