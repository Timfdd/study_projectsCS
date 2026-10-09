using System;
class Task07
{
    static void Main()
    {
        Console.Write("Введите значение x: ");
        int x = int.Parse(Console.ReadLine()!);
        Console.Write("Введите значение y: ");
        int y = int.Parse(Console.ReadLine()!);

        if (x == 0 && y == 0) Console.WriteLine("Точка в начале координат");
        else if (x == 0) Console.WriteLine("Точка на оси ординат");
        else if (y == 0) Console.WriteLine("Точка на оси абсцисс");
        else if (x > 0 && y > 0) Console.WriteLine("Точка в I квадранте");
        else if (x < 0 && y > 0) Console.WriteLine("Точка в II квадранте");
        else if (x < 0 && y < 0) Console.WriteLine("Точка в III квадранте");
        else if (x > 0 && y < 0) Console.WriteLine("Точка в IV квадранте");
    }
}