using System;
class Task13
{
    static void Main()
    {
        Console.Write("Введите значение n: ");
        int n = int.Parse(Console.ReadLine()!);

        if (n < 3) return;

        int counter = 0;
        double first = double.Parse(Console.ReadLine()!);
        double second = double.Parse(Console.ReadLine()!);

        for (int i = 3; i <= n; i++)
        {
            double next = double.Parse(Console.ReadLine()!);

            if (second > first && second > next)
            {
                counter++;
            }

            first = second;
            second = next;
        }

        Console.WriteLine($"Количество чисел, которые больше своих соседей: {counter}");
    }
}