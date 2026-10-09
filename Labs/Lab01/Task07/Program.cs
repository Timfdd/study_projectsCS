using System;
class Task07
{
    static void Main()
    {
        string? x1;
        string? y1;
        string? x2;
        string? y2;

        Console.WriteLine("Введите координату x1:");
        x1 = Console.ReadLine();

        Console.WriteLine("Введите координату y1:");
        y1 = Console.ReadLine();

        Console.WriteLine("Введите координату x2:");
        x2 = Console.ReadLine();

        Console.WriteLine("Введите координату y2:");
        y2 = Console.ReadLine();

        double X1 = Convert.ToDouble(x1);
        double Y1 = Convert.ToDouble(y1);
        double X2 = Convert.ToDouble(x2);
        double Y2 = Convert.ToDouble(y2);

        double d = Math.Sqrt((Math.Pow((X2 - X1), 2) + (Math.Pow((Y2 - Y1), 2))));

        Console.WriteLine("Расстояние между точками: " + d);
    }
}