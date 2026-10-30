using System;
namespace Lab01
{
    public class Lab01Tasks
    {
        public static void Lab01Task01()
        {
            string? k;

            Console.WriteLine("Идёт следующая секунда суток:");
            k = Console.ReadLine();

            int r = Convert.ToInt32(k);
            int h = r / 3600;
            int m = (r % 3600) / 60;
            int s = r % 60;

            Console.WriteLine("Столько прошло часов: {0}\nСтолько прошло минут: {1}\nСтолько прошло секунд: {2}", h, m, s);
        }
        public static void Lab01Task02()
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
        public static void Lab01Task03()
        {
            double p = Math.PI;
            string? R;

            Console.WriteLine("Выберите значение радиуса:");
            R = Console.ReadLine();

            double r = Convert.ToDouble(R);

            double V_ball = (4.0 / 3.0) * p * (Math.Pow(r, 3));
            double S_circle = p * (Math.Pow(r, 2));
            double soot = V_ball / S_circle;

            Console.WriteLine("Объём шара: {0}\nПлощадь круга: {1}\nСоотношение между ними: {2}", V_ball, S_circle, soot);
        }
        public static void Lab01Task04()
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

            if (A + B <= C || A + C <= B || B + C <= A)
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
        public static void Lab01Task05()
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
        public static void Lab01Task06()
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
        public static void Lab01Task07()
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
        public static void Lab01Task08()
        {
            string? a;
            string? b;

            Console.WriteLine("Введите первое число:");
            a = Console.ReadLine();

            Console.WriteLine("Введите второе число:");
            b = Console.ReadLine();

            double A = Convert.ToDouble(a);
            double B = Convert.ToDouble(b);

            double mins = A - B;
            double absmins = Math.Sqrt(mins * mins);
            double max = (A + B + absmins) / 2;

            Console.WriteLine("Максимальное число: " + max);
        }
        public static void Lab01Task09()
        {
            string? a;
            string? b;

            Console.WriteLine("Введите первое число:");
            a = Console.ReadLine();

            Console.WriteLine("Введите второе число:");
            b = Console.ReadLine();

            double A = Convert.ToDouble(a);
            double B = Convert.ToDouble(b);

            Console.WriteLine("Числа до обмена: " + A + " " + B);

            A = A + B;
            B = A - B;
            A = A - B;

            Console.WriteLine("Числа после обмена: " + A + " " + B);
        }
        public static void Lab01Task10()
        {
            string? a;
            string? b;
            string? c;

            Console.WriteLine("Введите первое число:");
            a = Console.ReadLine();

            Console.WriteLine("Введите второе число:");
            b = Console.ReadLine();

            Console.WriteLine("Введите третье число:");
            c = Console.ReadLine();

            double A = Convert.ToDouble(a);
            double B = Convert.ToDouble(b);
            double C = Convert.ToDouble(c);

            double ar = (A + B + C) / 3.0;

            Console.WriteLine("Среднее арифметическое: " + Math.Round(ar, 2, MidpointRounding.AwayFromZero));
        }
        public static void Lab01Task11()
        {
            string? a;
            string? b;
            string? c;

            Console.WriteLine("Введите стоимость первого товара:");
            a = Console.ReadLine();

            Console.WriteLine("Введите стоимость второго товара:");
            b = Console.ReadLine();

            Console.WriteLine("Введите стоимость третьего товара:");
            c = Console.ReadLine();

            double A = Convert.ToDouble(a);
            double B = Convert.ToDouble(b);
            double C = Convert.ToDouble(c);

            double sum = A + B + C;
            double sk = sum * 0.13;

            Console.WriteLine("Общая сумма скидки: " + Math.Round(sk, 1, MidpointRounding.AwayFromZero));
        }
        public static void Lab01Task12()
        {
            string? a;

            Console.WriteLine("Введите трёхзначное число:");
            a = Console.ReadLine();

            int A = Convert.ToInt32(a);

            int b = A / 100;
            int c = (A / 10) % 10;
            int d = A % 10;

            int sum = b + c + d;

            Console.WriteLine(sum);
        }
        public static void Lab01Task13()
        {
            string? a;
            string? b;

            Console.WriteLine("Введите значение первого катета:");
            a = Console.ReadLine();

            Console.WriteLine("Введите значение второго катета:");
            b = Console.ReadLine();

            double A = Math.Pow(Convert.ToDouble(a), 2);
            double B = Math.Pow(Convert.ToDouble(b), 2);

            double c = Math.Pow(A + B, 1.0 / 2.0);

            Console.WriteLine("Значение гипотенузы: " + Math.Round(c, 5, MidpointRounding.AwayFromZero));
        }
    }
}