using System;
class Task02
{
    static void Main()
    {
        Console.Write("Введите натуральное число: ");
        int n = int.Parse(Console.ReadLine()!);
        int prod = 1;

        while (n > 0) { prod *= n % 10; n /= 10; }
        Console.WriteLine($"Произведение цифр: {prod}");
    }
}