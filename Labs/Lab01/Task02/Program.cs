using System;
class Task02
{
    static void Main()
    {
        string? a;
        string? b;
        string? h;

        Console.WriteLine("Введите значение a: ");
        a = Console.ReadLine();

        Console.WriteLine("Введите значение b: ");
        b = Console.ReadLine();

        Console.WriteLine("Введите значение h: ");
        h = Console.ReadLine();

        double A = Convert.ToDouble(a);
        double B = Convert.ToDouble(b);
        double H = Convert.ToDouble(h);

        double S_trap = ((A + B) / 2.0) * H;
        double V_kon = (1.0 / 3.0) * H * (A + (Math.Sqrt(A * B)) + B);

        Console.WriteLine("Площадь трапеции: {0}\nОбъём усечённого конуса: {1}", S_trap, V_kon);
    }
}
