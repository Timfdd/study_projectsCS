using System;
class Task06
{
    static void Main()
    {
        Console.Write("Введите значение x: ");
        double x = double.Parse(Console.ReadLine()!);
        double eps = 0.00001, sum = 0, t = 1;
        int n = 0;
        while (Math.Abs(t) > eps)
        {
            sum += t;
            t = t * x / (n + 1);
            n++;
        }
        Console.WriteLine($"Сумма ряда: {sum}");
        Console.WriteLine($"Math.Exp(x): {Math.Exp(x)}");
        Console.WriteLine($"Разница: {Math.Abs(sum - Math.Exp(x))}");
    }
}