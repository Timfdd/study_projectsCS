using System;
class Task10
{
    static void Main()
    {
        Console.Write("Введите тип фигуры: 1-S круга, 2-V шара, 3-V цилиндра, 4-S пов. сферы: ");
        int n = int.Parse(Console.ReadLine()!);

        double p = Math.PI;

        Console.Write("Введите значение радиуса: ");
        int r = int.Parse(Console.ReadLine()!);

        switch (n)
        {
            case 1: Console.WriteLine("Площадь круга: " + (p * r * r)); break;
            case 2: Console.WriteLine("Объём шара: " + ((4.0 / 3.0) * p * r * r * r)); break;
            case 3: Console.Write("Введите значение высоты: "); Console.WriteLine("Объём цилиндра: " + (p * r * r * (int.Parse(Console.ReadLine()!)))); break;
            case 4: Console.WriteLine("Площадь поверхности сферы: " + (4 * p * r * r)); break;
            default: Console.WriteLine("Неверная цифра"); break;
        }
    }
}