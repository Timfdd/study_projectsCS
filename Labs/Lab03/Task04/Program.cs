using System;
class Task04
{
    static void Main()
    {
        int a = 1;

        for (int h = 3; h <= 24; h += 3)
        {
            Console.WriteLine($"{a *= 2} клеток через {h} часов");
        }
    }
}