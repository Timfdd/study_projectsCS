using System;
class Task13
{
    static void Main()
    {
        Console.Write("Введите натуральное число: ");
        int n = int.Parse(Console.ReadLine()!);
        int orig = n, rev = 0;

        while (n > 0) { rev = rev * 10 + n % 10; n /= 10; }
        Console.WriteLine(rev == orig ? "Число - палиндром" : "Число - не палиндром");
    }
}