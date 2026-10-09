using System;
class Task05
{
    static void Main()
    {
        double dis = 10;
        double d7 = 0;

        Console.WriteLine("Пробег: ");
        for (int d = 1; d <= 10; d++)
        {
            Console.WriteLine($"День {d}: {dis:F2}");
            if (d <= 7)
            {
                d7 += dis;
            }
            dis *= 1.1;
        }
        Console.WriteLine($"Путь за 7 дней: {d7:F3}");
    }
}