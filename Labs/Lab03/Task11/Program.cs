using System;
class Task11
{
    static void Main()
    {
        Console.Write("Введите значение n: ");
        double n = double.Parse(Console.ReadLine()!);

        double y = 1;

        for (int i = 1; i <= n; i++)
        {
            y *= i;
        }

        Console.WriteLine($"Значение y: {y}");
    }
}