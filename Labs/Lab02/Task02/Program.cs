using System;
class Task02
{
    static void Main()
    {
        Console.Write("Введите первое число: ");
        int a = int.Parse(Console.ReadLine()!);
        Console.Write("Введите второе число: ");
        int b = int.Parse(Console.ReadLine()!);
        Console.Write("Введите третье число: ");
        int c = int.Parse(Console.ReadLine()!);

        int min = a;
        if (b < min) min = b;
        if (c < min) min = c;

        Console.WriteLine("Минимальное из чисел: " + min);
    }
}