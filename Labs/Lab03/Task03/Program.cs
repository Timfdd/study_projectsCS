using System;
class Task03
{
    static void Main()
    {
        int n = 20;
        double sm = 0;

        for (int i = 1; i <= n; i++)
        {
            Console.WriteLine($"Введите стоимость {i} товара");
            sm += double.Parse(Console.ReadLine()!);
        }
        Console.WriteLine($"Средняя стоимость: {sm / n}");
    }
}