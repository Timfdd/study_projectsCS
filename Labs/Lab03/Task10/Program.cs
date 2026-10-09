using System;
class Task10
{
    static void Main()
    {
        Console.Write("Введите значение x: ");
        double x = double.Parse(Console.ReadLine()!);

        double y = 0;

        for (int i = 1; i <= 17; i += 2)
        {
            y += x / i;
        }

        Console.WriteLine($"Значение y: {y}");
    }
}