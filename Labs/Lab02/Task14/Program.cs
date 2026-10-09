using System;
class Task14
{
    static void Main()
    {
        double sin3 = Math.Pow(Math.Sin(2.0 / 3.0), 3);
        double p = Math.Pow(Math.E, sin3) + Math.Log(Math.Atan(2.0 / 3.0));

        double sfq1 = Math.Pow(2.8, 1.0 / 3.0);
        double sfq2 = Math.Pow(1.2, 1.0 / 3.0);
        double q = 7.5 * Math.Pow(sfq1, -8.0) - Math.Log10(Math.Pow(1.6, sfq2));

        double u;
        double f;
        if ((p * p) > q)
        {
            u = Math.Pow(p * p - q, 1.0 / 5.0);
            f = Math.Sin(p * p);
        }
        else
        {
            u = 2 * Math.Asin((p * p) / q);
            f = Math.Sin(q);
        }

        Console.WriteLine($"Значение u: {u}\nЗначение f: {f}");
    }
}