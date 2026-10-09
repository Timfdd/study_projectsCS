using System;
class Task09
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

        Console.WriteLine("Числа до обмена: " + A + " " + B);

        A = A + B;
        B = A - B;
        A = A - B;

        Console.WriteLine("Числа после обмена: " + A + " " + B);
    }
}