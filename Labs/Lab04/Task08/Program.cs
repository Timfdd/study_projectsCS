using System;

class Task08
{
    static void Main()
    {
        Console.Write("Введите значение x: ");
        double x = double.Parse(Console.ReadLine()!);
        double eps = 0.0001, sum = 0, t = 1;
        int n = 0;
        while (Math.Abs(t) > eps)
        {
            sum += t;
            t = -t * x * x / ((2 * n + 1) * (2 * n + 2));
            n++;
        }
        Console.WriteLine($"Сумма ряда: {sum}");
        Console.WriteLine($"Math.Cos(x): {Math.Cos(x)}");
        Console.WriteLine($"Разница: {Math.Abs(sum - Math.Cos(x))}");
    }
}