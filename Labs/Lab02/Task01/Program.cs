using System;
class Task01
{
    static void Main()
    {
        Console.Write("Введите первое число: ");
        int a = int.Parse(Console.ReadLine()!);
        Console.Write("Введите второе число: ");
        int b = int.Parse(Console.ReadLine()!);
        Console.Write("Введите третье число: ");
        int c = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Числа в интервале [1, 3]:");
        if (a >= 1 && a <= 3) Console.WriteLine(a);
        if (b >= 1 && b <= 3) Console.WriteLine(b);
        if (c >= 1 && c <= 3) Console.WriteLine(c);
    }
}