using System;
class Task01
{
    static void Main()
    {
        string? k;

        Console.WriteLine("Идёт следующая секунда суток:");
        k = Console.ReadLine();

        int r = Convert.ToInt32(k);
        int h = r / 3600;
        int m = (r % 3600) / 60;
        int s = r % 60;

        Console.WriteLine("Столько прошло часов: {0}\nСтолько прошло минут: {1}\nСтолько прошло секунд: {2}", h, m, s);
    }
}