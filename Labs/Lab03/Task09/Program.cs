using System;
class Task09
{
    static void Main()
    {
        Console.Write("Введите значение x: ");
        double x = double.Parse(Console.ReadLine()!);

        double y = 0;
        int minus = -1;
        
        for (int i = 1; i <= 9; i++)
        {
            y += minus * i * i * x;
            minus *= -1;
        }

        Console.WriteLine($"Значение y: {y}");
    }
}