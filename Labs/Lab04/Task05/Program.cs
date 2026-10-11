using System;
class Task05
{
    static void Main()
    {
        Console.Write("Введите число N > 0: ");
        int n = int.Parse(Console.ReadLine()!);
        int count = 0, sum = 0;
        while (n > 0) { sum += n % 10; n /= 10; count++; }
        Console.WriteLine($"Количество цифр: {count}, сумма цифр: {sum}");
    }
}