using System;
class Task09
{
    static void Main()
    {
        Console.Write("Введите число 1-30: ");
        int k = int.Parse(Console.ReadLine()!);

        int K = k % 7;

        switch (K)
        {
            case 0: Console.WriteLine("Это воскресенье"); break;
            case 1: Console.WriteLine("Это понедельник"); break;
            case 2: Console.WriteLine("Это вторник"); break;
            case 3: Console.WriteLine("Это среда"); break;
            case 4: Console.WriteLine("Это четверг"); break;
            case 5: Console.WriteLine("Это пятница"); break;
            case 6: Console.WriteLine("Это суббота"); break;
            default: Console.WriteLine("Неправильное число"); break;
        }
    }
}