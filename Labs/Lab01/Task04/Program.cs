using System;
class Task04
{
    static void Main()
    {
        string? a;
        string? b;
        string? c;

        Console.WriteLine("Введите значение стороны a:");
        a = Console.ReadLine();

        Console.WriteLine("Введите значение стороны b:");
        b = Console.ReadLine();

        Console.WriteLine("Введите значение стороны c:");
        c = Console.ReadLine();

        double A = Convert.ToDouble(a);
        double B = Convert.ToDouble(b);
        double C = Convert.ToDouble(c);

        if (A+B<=C || A+C<=B || B+C<=A)
        {
            Console.WriteLine("Треугольника с такими сторонами не существует");
        }
        else
        {
            double m1 = Math.Sqrt(2 * A * A + 2 * B * B - C * C) / 2.0;
            double m2 = Math.Sqrt(2 * B * B + 2 * C * C - A * A) / 2.0;
            double m3 = Math.Sqrt(2 * A * A + 2 * C * C - B * B) / 2.0;

            Console.WriteLine("Длина медианы к стороне c: {0}\nДлина медианы к стороне a: {1}\nДлина медианы к стороне b: {2}", m1, m2, m3);
        }
    }
}