using System;
namespace Lab02
{
    public class Lab02Tasks
    {
        public static void Lab02Task01()
        {
            Console.Write("Введите первое число: ");
            int a = int.Parse(Console.ReadLine()!);
            Console.Write("Введите второе число: ");
            int b = int.Parse(Console.ReadLine()!);
            Console.Write("Введите третье число: ");
            int c = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Числа в интервале [1, 3]:");
            if (a >= 1 && a <= 3) Console.WriteLine(a);
            if (b >= 1 && b <= 3) Console.WriteLine(b);
            if (c >= 1 && c <= 3) Console.WriteLine(c);
        }
        public static void Lab02Task02()
        {
            Console.Write("Введите первое число: ");
            int a = int.Parse(Console.ReadLine()!);
            Console.Write("Введите второе число: ");
            int b = int.Parse(Console.ReadLine()!);
            Console.Write("Введите третье число: ");
            int c = int.Parse(Console.ReadLine()!);

            int min = a;
            if (b < min) min = b;
            if (c < min) min = c;

            Console.WriteLine("Минимальное из чисел: " + min);
        }
        public static void Lab02Task03()
        {
            Console.Write("Введите номер года: ");
            int year = int.Parse(Console.ReadLine()!);
            int days;

            if (year % 400 == 0) days = 366;
            else if (year % 100 == 0) days = 365;
            else if (year % 4 == 0) days = 366;
            else days = 365;

            Console.WriteLine("В " + year + " году " + days + " дней");
        }
        public static void Lab02Task04()
        {
            Console.Write("Введите стоимость покупки: ");
            int sum = int.Parse(Console.ReadLine()!);

            double sk;
            if (sum > 1000) sk = 0.95;
            else if (sum > 500) sk = 0.97;
            else sk = 1;

            Console.WriteLine("Итоговая стоимость покупки: " + (sum * sk));
        }
        public static void Lab02Task05()
        {
            Console.Write("Введите номер месяца 1-12: ");
            int num = int.Parse(Console.ReadLine()!);

            switch (num)
            {
                case 1: Console.WriteLine("Январь"); break;
                case 2: Console.WriteLine("Февраль"); break;
                case 3: Console.WriteLine("Март"); break;
                case 4: Console.WriteLine("Апрель"); break;
                case 5: Console.WriteLine("Май"); break;
                case 6: Console.WriteLine("Июнь"); break;
                case 7: Console.WriteLine("Июль"); break;
                case 8: Console.WriteLine("Август"); break;
                case 9: Console.WriteLine("Сентябрь"); break;
                case 10: Console.WriteLine("Октябрь"); break;
                case 11: Console.WriteLine("Ноябрь"); break;
                case 12: Console.WriteLine("Декабрь"); break;
                default: Console.WriteLine("Неверное число"); break;
            }
        }
        public static void Lab02Task06()
        {
            Console.Write("Введите первое число: ");
            int a = int.Parse(Console.ReadLine()!);
            Console.Write("Введите второе число: ");
            int b = int.Parse(Console.ReadLine()!);
            Console.Write("Введите третье число: ");
            int c = int.Parse(Console.ReadLine()!);

            int s = 0;
            if (a > 0) s++;
            if (b > 0) s++;
            if (c > 0) s++;

            Console.WriteLine("Количество положительных чисел: " + s);
        }
        public static void Lab02Task07()
        {
            Console.Write("Введите значение x: ");
            int x = int.Parse(Console.ReadLine()!);
            Console.Write("Введите значение y: ");
            int y = int.Parse(Console.ReadLine()!);

            if (x == 0 && y == 0) Console.WriteLine("Точка в начале координат");
            else if (x == 0) Console.WriteLine("Точка на оси ординат");
            else if (y == 0) Console.WriteLine("Точка на оси абсцисс");
            else if (x > 0 && y > 0) Console.WriteLine("Точка в I квадранте");
            else if (x < 0 && y > 0) Console.WriteLine("Точка в II квадранте");
            else if (x < 0 && y < 0) Console.WriteLine("Точка в III квадранте");
            else if (x > 0 && y < 0) Console.WriteLine("Точка в IV квадранте");
        }
        public static void Lab02Task08()
        {
            Console.Write("Введите цифру: ");
            int a = int.Parse(Console.ReadLine()!);

            switch (a)
            {
                case 0: Console.WriteLine("Ноль"); break;
                case 1: Console.WriteLine("Один"); break;
                case 2: Console.WriteLine("Два"); break;
                case 3: Console.WriteLine("Три"); break;
                case 4: Console.WriteLine("Четыре"); break;
                case 5: Console.WriteLine("Пять"); break;
                case 6: Console.WriteLine("Шесть"); break;
                case 7: Console.WriteLine("Семь"); break;
                case 8: Console.WriteLine("Восемь"); break;
                case 9: Console.WriteLine("Девять"); break;
                default: Console.WriteLine("Вы ввели не число"); break;
            }
        }
        public static void Lab02Task09()
        {
            Console.Write("Введите число 1-30: ");
            int k = int.Parse(Console.ReadLine()!);

            int K = k % 7;

            switch (K)
            {
                case 0: Console.WriteLine("Это воскресенье"); break;
                case 1: Console.WriteLine("Это понедельник"); break;
                case 2: Console.WriteLine("Это вторник"); break;
                case 3: Console.WriteLine("Это среда"); break;
                case 4: Console.WriteLine("Это четверг"); break;
                case 5: Console.WriteLine("Это пятница"); break;
                case 6: Console.WriteLine("Это суббота"); break;
                default: Console.WriteLine("Неправильное число"); break;
            }
        }
        public static void Lab02Task10()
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
        public static void Lab02Task11()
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
        public static void Lab02Task12()
        {
            Console.Write("Введите любое целое число и будет выведет его остаток от деления на 5 прописью: ");
            int n = int.Parse(Console.ReadLine()!);

            int N = n % 5;
            switch (N)
            {
                case 0: Console.WriteLine("Ноль"); break;
                case 1: Console.WriteLine("Один"); break;
                case 2: Console.WriteLine("Два"); break;
                case 3: Console.WriteLine("Три"); break;
                case 4: Console.WriteLine("Четыре"); break;
            }
        }
        public static void Lab02Task13()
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
        public static void Lab02Task14()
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
        public static void Lab02Task15()
        {
            Console.Write("Введите значение x: ");
            double x = double.Parse(Console.ReadLine()!);
            Console.Write("Введите значение y: ");
            double y = double.Parse(Console.ReadLine()!);
            Console.Write("Введите значение z: ");
            double z = double.Parse(Console.ReadLine()!);


            double abu = Math.Abs(x + Math.Pow(Math.Abs(y), 1.0 / 3.0));
            double u = Math.Cos(abu) + Math.Sin(z - (Math.Pow(x, 10)) / (1 + y * y + z * z));

            double v = Math.Pow(Math.E, -(x * x)) + Math.Pow(Math.Abs(x + y + z), 1.0 / 7.0) + Math.Pow(Math.E, y);

            double t;
            if ((u * u + v * v) >= 5)
            {
                t = Math.Log2(v) + u * u + Math.Pow(5, 1.0 / 5.0);
            }
            else
            {
                t = Math.Log(v) + Math.Pow(u, 2.0 / 3.0) + Math.Sin(Math.Sqrt(5));
            }

            Console.WriteLine(t);
        }
        public static void Lab02Task16()
        {
            Console.Write("Введите значение x: ");
            double x = double.Parse(Console.ReadLine()!);
            Console.Write("Введите значение y: ");
            double y = double.Parse(Console.ReadLine()!);

            double f;
            double u;

            if (Math.Abs(x) >= Math.Abs(y))
            {
                f = (Math.Log(Math.Abs(x + y))) / (Math.Log(Math.Abs(x)) + Math.Log(Math.Abs(y))) - Math.Sin(Math.Pow(Math.Pow(x, 8) + Math.Pow(y, 4), 1.0 / 5.0));
            }
            else
            {
                f = Math.Asin((Math.Abs(x)) / (Math.Sqrt(x * x + y * y))) + Math.Pow(Math.E, Math.Cos(Math.Sqrt(Math.Abs(x + y))));
            }

            if ((Math.Pow(x, 8) + Math.Pow(y, 8)) >= 12)
            {
                u = Math.Sin(Math.Abs(x - y / (Math.Pow(x, 8) + Math.Pow(y, 8))));
            }
            else
            {
                u = Math.Cos(Math.Abs(x - y / (Math.Pow(x, 8) + Math.Pow(y, 8))));
            }

            Console.WriteLine($"Значение f: {f}\nЗначение u: {u}");
        }
    }
}
