using System;
class Task03
{
    static void Main()
    {
        Console.WriteLine("Введите целые числа, 0 - конец:");
        int bestval = 0, bestpos = 0, pos = 0, x;
        bool found = false;
        while ((x = int.Parse(Console.ReadLine()!)) != 0)
        {
            pos++;
            if (x < 0)
            {
                int t = Math.Abs(x), odddig = 0;
                while (t > 0)
                {
                    if (t % 2 == 1) odddig++;
                    t /= 10;
                }
                if (odddig % 2 == 0 && (!found || x > bestval))
                { bestval = x; bestpos = pos; found = true; }
            }
        }
        Console.WriteLine(found ? $"Номер: {bestpos}, значение: {bestval}": "Таких чисел нет");
    }
}