using System;
class Task08
{
    static void Main()
    {
        Console.Write("Введите цифру: ");
        int a = int.Parse(Console.ReadLine()!);

        switch (a)
        {
            case 0: Console.WriteLine("Ноль"); break;
            case 1: Console.WriteLine("Один"); break;
            case 2: Console.WriteLine("Два"); break;
            case 3: Console.WriteLine("Три"); break;
            case 4: Console.WriteLine("Четыре"); break;
            case 5: Console.WriteLine("Пять"); break;
            case 6: Console.WriteLine("Шесть"); break;
            case 7: Console.WriteLine("Семь"); break;
            case 8: Console.WriteLine("Восемь"); break;
            case 9: Console.WriteLine("Девять"); break;
            default: Console.WriteLine("Вы ввели не число"); break;
        }
    }
}