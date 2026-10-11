using System;
class Task04
{
    static void Main()
    {
        Console.WriteLine("Введите неотрицательные вещественные числа, отрицательное - конец");
        int count = 0;
        double a = double.Parse(Console.ReadLine()!);
        if (a >= 0)
        {
            double b = double.Parse(Console.ReadLine()!);
            if (b >= 0)
            {
                double c = double.Parse(Console.ReadLine()!);
                while (c >= 0)
                {
                    if (b > a && b > c) count++;
                    a = b; b = c;
                    c = double.Parse(Console.ReadLine()!);
                }
            }
        }
        Console.WriteLine($"Количество: {count}");
    }
}