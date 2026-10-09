using System;
class Task11
{
    static void Main()
    {
        Console.Write("Введите тип фигуры: 1-S прямоугольника, 2-S параллелограмма, 3-S трапеции: ");
        int n = int.Parse(Console.ReadLine()!);

        Console.Write("Введите значение первой стороны: ");
        int a = int.Parse(Console.ReadLine()!);
        Console.Write("Введите значение второй стороны: ");
        int b = int.Parse(Console.ReadLine()!);

        switch (n)
        {
            case 1: Console.WriteLine("Площадь прямоугольника: " + (a * b)); break;
            case 2: Console.Write("Введите значение высоты: "); Console.WriteLine("Площадь параллелограмма: " + (a * (int.Parse(Console.ReadLine()!)))); break;
            case 3: Console.Write("Введите значение высоты: "); Console.WriteLine("Площадь трапеции: " + (((a + b) / 2.0) * (int.Parse(Console.ReadLine()!)))); break;
            default: Console.WriteLine("Неверная цифра"); break;
        }
    }
}