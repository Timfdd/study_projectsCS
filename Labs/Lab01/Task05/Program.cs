using System;
class Task05
{
    static void Main()
    {
        string? r;
        string? h;
        double p = Math.PI;

        Console.WriteLine("Введите значение радиуса:");
        r = Console.ReadLine();

        Console.WriteLine("Введите значение высоты:");
        h = Console.ReadLine();

        double R = Convert.ToDouble(r);
        double H = Convert.ToDouble(h);

        double S_pov = p * R * (R + (Math.Sqrt(R * R + H * H)));
        double V_kon = (1.0 / 3.0) * p * R * R * H;

        Console.WriteLine("Площадь поверхности конуса: {0}\nОбъём конуса: {1}", S_pov, V_kon);
    }
}