using System;
class Task_variant02
{
    static void Main()
    {
        long n = Convert.ToInt64(Console.ReadLine());

        if (n < 1 || n > 100_000_000) return;

        long l = Convert.ToInt64(Console.ReadLine());
        long w = Convert.ToInt64(Console.ReadLine());
        long k = Convert.ToInt64(Console.ReadLine());

        if (l < 1 || l > 100) return;
        if (w < 1 || w > 100) return;
        if (k < 1 || k > 100) return;

        long s = 2 * n * (l + w + k) + w * n * (n - 1); // математическая модель задачи

        Console.WriteLine(s);
    }
}