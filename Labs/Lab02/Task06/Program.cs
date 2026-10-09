using System;
class Task06
{
    static void Main()
    {
        Console.Write("Введите первое число: ");
        int a = int.Parse(Console.ReadLine()!);
        Console.Write("Введите второе число: ");
        int b = int.Parse(Console.ReadLine()!);
        Console.Write("Введите третье число: ");
        int c = int.Parse(Console.ReadLine()!);

        int s = 0;
        if (a > 0) s++;
        if (b > 0) s++;
        if (c > 0) s++;

        Console.WriteLine("Количество положительных чисел: " + s);
    }
}