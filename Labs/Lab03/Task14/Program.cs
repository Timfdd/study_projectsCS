using System;
class Task14
{
    static void Main()
    {
        Console.Write("Введите значение n: ");
        int n = int.Parse(Console.ReadLine()!);

        if (n < 2) return;

        int counter = 0;
        int first = int.Parse(Console.ReadLine()!);

        for (int i = 2; i <= n; i++)
        {
            int next = int.Parse(Console.ReadLine()!);
            
            if ((first < 0 && next > 0) || (first > 0 && next < 0))
            {
                counter++;
            }

            first = next;
        }

        Console.WriteLine($"{counter} раз меняется знак");
    }
}