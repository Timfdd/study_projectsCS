using System;
class Task15
{
    static void Main()
    {
        Console.Write("Введите значение x: ");
        double x = double.Parse(Console.ReadLine()!);
        Console.Write("Введите значение y: ");
        double y = double.Parse(Console.ReadLine()!);
        Console.Write("Введите значение z: ");
        double z = double.Parse(Console.ReadLine()!);


        double abu = Math.Abs(x + Math.Pow(Math.Abs(y), 1.0 / 3.0));
        double u = Math.Cos(abu) + Math.Sin(z - (Math.Pow(x, 10)) / (1 + y * y + z * z));

        double v = Math.Pow(Math.E, -(x * x)) + Math.Pow(Math.Abs(x + y + z), 1.0 / 7.0) + Math.Pow(Math.E, y);

        double t;
        if ((u * u + v * v) >= 5)
        {
            t = Math.Log2(v) + u * u + Math.Pow(5, 1.0 / 5.0);
        }
        else
        {
            t = Math.Log(v) + Math.Pow(u, 2.0 / 3.0) + Math.Sin(Math.Sqrt(5));
        }

        Console.WriteLine(t);
    }
}