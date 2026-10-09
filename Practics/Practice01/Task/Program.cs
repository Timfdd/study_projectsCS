using System;
class Task_variant01
{
    static void Main()
    {
        long n = Convert.ToInt64(Console.ReadLine());

        if (n < 1 || n > 100_000_000) return;

        string[] parts = Console.ReadLine()!.Split(" ");
        if (parts.Length < 3) return;
            
        long l = Convert.ToInt64(parts[0]);
        long w = Convert.ToInt64(parts[1]);
        long k = Convert.ToInt64(parts[2]);

        if (l < 1 || l > 100) return;
        if (w < 1 || w > 100) return;
        if (k < 1 || k > 100) return;

        long s = 2 * n * (l + w + k) + w * n * (n - 1); // математическая модель задачи

        Console.WriteLine(s);
    }
}