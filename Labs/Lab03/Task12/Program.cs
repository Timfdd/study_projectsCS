using System;
class Task12
{
    static void Main()
    {
        double y = 0;
        int minus = 1;

        for (int i = 0; i <= 10; i++)
        {
            y += minus * Math.Pow(3, i);
            minus *= -1;
        }

        Console.WriteLine($"Значение y: {y}");
    }
}