using System;
class Task13
{
    static void Main()
    {
        double expr1 = 2 * (Math.Pow(10 + Math.Pow(10, 1.0 / 10), 1.0 / 10)) + 2 * Math.Pow(10, -3);
        double expr2 = (Math.PI / 12) + Math.Asin(Math.Sqrt(3) / 2);

        double func;
        if ((1.0 / expr1) > expr2)
        {
            func = Math.Acos((expr1 - expr2) / (1 + expr1 * Math.Sin(expr2)));
        }
        else
        {
            func = (Math.Sin(expr2)) / (expr1 * Math.Sqrt(expr1)) + Math.Pow(Math.E, Math.Pow(expr1, 2) - 1);
        }

        Console.WriteLine(func);
    }
}