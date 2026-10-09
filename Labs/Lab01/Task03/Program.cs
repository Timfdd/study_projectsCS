using System;
class Task03
{
    static void Main()
    {
        double p = Math.PI;
        string? R;

        Console.WriteLine("Выберите значение радиуса:");
        R = Console.ReadLine();

        double r = Convert.ToDouble(R);

        double V_ball = (4.0 / 3.0) * p * (Math.Pow(r, 3));
        double S_circle = p * (Math.Pow(r, 2));
        double soot = V_ball / S_circle;

        Console.WriteLine("Объём шара: {0}\nПлощадь круга: {1}\nСоотношение между ними: {2}", V_ball, S_circle,soot);
    }
}