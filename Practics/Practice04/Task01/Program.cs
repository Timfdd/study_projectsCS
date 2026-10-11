using System;
class Task
{
    static void Main()
    {
        long maxN = long.Parse(Console.ReadLine()!);
        long answer = 0, d = 1;

        while (d <= maxN)
        {
            answer += maxN / d;
            d = d * 2 + 1;
        }
        Console.WriteLine(answer);
    }
}