using System;
class Task07
{
    static void Main()
    {
        double x = 0;

        for (int i = 1; i <= 10; i++)
        {
            x += 1.0 / i;
        }

        Console.WriteLine($"Значение переменной x: {x}");
    }
}