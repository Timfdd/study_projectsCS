using System;
class Task12
{
    static void Main()
    {
        string? a;

        Console.WriteLine("Введите трёхзначное число:");
        a = Console.ReadLine();

        int A = Convert.ToInt32(a);

        int b = A / 100;
        int c = (A / 10) % 10;
        int d = A % 10;

        int sum = b + c + d;

        Console.WriteLine(sum);
    }
}