using System;

class Task11
{
    static void Main()
    {
        Console.WriteLine("Введите ненулевые числа, 0 - конец");
        int first = int.Parse(Console.ReadLine()!);
        int firstsign = first > 0 ? 1 : -1;
        int count = 0, x;
        while ((x = int.Parse(Console.ReadLine()!)) != 0)
        {
            int sign = x > 0 ? 1 : -1;
            if (sign != firstsign) count++;
            firstsign = sign;
        }
        Console.WriteLine($"{count} раз менялся знак");
    }
}