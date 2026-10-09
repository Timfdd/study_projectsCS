using System;
class Task12
{
    static void Main()
    {
        Console.Write("Введите любое целое число и будет выведет его остаток от деления на 5 прописью: ");
        int n = int.Parse(Console.ReadLine()!);

        int N = n % 5;
        switch (N)
        {
            case 0: Console.WriteLine("Ноль"); break;
            case 1: Console.WriteLine("Один"); break;
            case 2: Console.WriteLine("Два"); break;
            case 3: Console.WriteLine("Три"); break;
            case 4: Console.WriteLine("Четыре"); break;
        }
    }
}