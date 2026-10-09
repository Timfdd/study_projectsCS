using System;
class Task15
{
    static void Main()
    {
        Console.Write("Введите положительное натуральное число: ");
        int n = int.Parse(Console.ReadLine()!);
        if (n <= 0) return;

        int dsum = 0;

        for (int i = 1; i < n; i++)
        {
            if (n % i == 0) dsum += i;
        }

        if (dsum == n)
            Console.WriteLine($"{n} - совершённое число");
        else
            Console.WriteLine($"{n} - не совершённое число");
    }
}