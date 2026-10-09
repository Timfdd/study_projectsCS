using System;
class Task02
{
    static void Main()
    {
        Console.Write("Введите значение a: ");
        int a = int.Parse(Console.ReadLine()!);
        Console.Write("Введите значение b: ");
        int b = int.Parse(Console.ReadLine()!);

        long sum = 0;
        int c = 0;

        for (int i = a; i <= b; i++)
        {
            sum += i;
            c++;
        }

        double sr = (double)sum / c;

        if (c > 0)
        {
            Console.WriteLine($"Среднее арифметическое чисел в диапозоне от {a} до {b}: {sr}");
        }
        else
        {
            Console.WriteLine("Диапозон пуст");
        }
    }
}