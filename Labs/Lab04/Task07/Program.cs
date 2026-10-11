using System;
class Task07
{
    static void Main()
    {
        Console.Write("Введите значение x: ");
        double x = double.Parse(Console.ReadLine()!);
        double eps = 0.00001, sum = 0, t = x;
        int n = 0;
        while (Math.Abs(t) > eps)
        {
            sum += t;
            t = -t * x * x / ((2 * n + 2) * (2 * n + 3));
            n++;
        }
        Console.WriteLine($"Сумма ряда: {sum}");
        Console.WriteLine($"Math.Sin(x): {Math.Sin(x)}");
    }
}