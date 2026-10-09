using System;
class Task01
{
    static void Main()
    {
        Console.Write("Введите цену одного кг конфет: ");
        int s = int.Parse(Console.ReadLine()!);

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"Стоимость {i} кг конфет: {s * i}");
        }
    }
}