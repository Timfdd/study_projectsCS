using System;
class Task04
{
    static void Main()
    {
        Console.Write("Введите стоимость покупки: ");
        int sum = int.Parse(Console.ReadLine()!);

        double sk;
        if (sum > 1000) sk = 0.95;
        else if (sum > 500) sk = 0.97;
        else sk = 1;

        Console.WriteLine("Итоговая стоимость покупки: " + (sum * sk));
    }
}