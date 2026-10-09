using System;
class Task06
{
    static void Main()
    {
        string? r;
        double p = Math.PI;

        Console.WriteLine("Введите значение радиуса:");
        r = Console.ReadLine();

        double R = Convert.ToDouble(r);

        double V_ball = Math.Round(((4.0 / 3.0) * p * R * R * R), 3);
        double S_pov = Math.Round((4 * p * R * R), 3);

        Console.WriteLine("Объём шара: {0}\nПлощадь поверхности шара: {1}", V_ball, S_pov);
    }
}