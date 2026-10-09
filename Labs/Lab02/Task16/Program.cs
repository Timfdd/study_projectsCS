using System;
class Task16
{
    static void Main()
    {
        Console.Write("Введите значение x: ");
        double x = double.Parse(Console.ReadLine()!);
        Console.Write("Введите значение y: ");
        double y = double.Parse(Console.ReadLine()!);

        double f;
        double u;

        if (Math.Abs(x) >= Math.Abs(y))
        {
            f = (Math.Log(Math.Abs(x + y))) / (Math.Log(Math.Abs(x)) + Math.Log(Math.Abs(y))) - Math.Sin(Math.Pow(Math.Pow(x, 8) + Math.Pow(y, 4), 1.0 / 5.0));
        }
        else
        {
            f = Math.Asin((Math.Abs(x)) / (Math.Sqrt(x * x + y * y))) + Math.Pow(Math.E, Math.Cos(Math.Sqrt(Math.Abs(x + y))));
        }

        if ((Math.Pow(x, 8) + Math.Pow(y, 8)) >= 12)
        {
            u = Math.Sin(Math.Abs(x - y / (Math.Pow(x, 8) + Math.Pow(y, 8))));
        }
        else
        {
            u = Math.Cos(Math.Abs(x - y / (Math.Pow(x, 8) + Math.Pow(y, 8))));
        }

        Console.WriteLine($"Значение f: {f}\nЗначение u: {u}");
    }
}