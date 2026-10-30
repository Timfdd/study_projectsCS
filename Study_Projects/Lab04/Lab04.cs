using System;
namespace Lab04
{
    public static class Lab04Tasks
    {
        public static void Lab04Task01()
        {
            int sumprime = 0, count2 = 0, x;
            Console.WriteLine("Введите целые числа, 0 - конец ввода");
            while ((x = int.Parse(Console.ReadLine()!)) != 0)
            {
                int a = Math.Abs(x), digsum = 0;
                while (a > 0) { digsum += a % 10; a /= 10; }

                bool isprime = digsum >= 2;
                for (int d = 2; d * d <= digsum; d++)
                    if (digsum % d == 0) { isprime = false; break; }
                if (isprime) sumprime += x;

                if (x > 0)
                {
                    a = x;
                    bool has2 = false;
                    while (a > 0)
                    {
                        if (a % 10 == 2) { has2 = true; break; }
                        a /= 10;
                    }
                    if (has2) count2++;
                }
            }
            Console.WriteLine($"а) сумма: {sumprime}");
            Console.WriteLine($"б) количество: {count2}");
        }
        public static void Lab04Task02()
        {
            Console.Write("Введите натуральное число n = ");
            int n = int.Parse(Console.ReadLine()!);
            int prod = 1;

            while (n > 0) { prod *= n % 10; n /= 10; }
            Console.WriteLine($"Произведение цифр: {prod}");
        }
        public static void Lab04Task03()
        {
            Console.WriteLine("Введите целые числа, 0 - конец ввода:");
            int bestval = 0, bestpos = 0, pos = 0, x;
            bool found = false;
            while ((x = int.Parse(Console.ReadLine()!)) != 0)
            {
                pos++;
                if (x < 0)
                {
                    int t = Math.Abs(x), odddig = 0;
                    while (t > 0)
                    {
                        if (t % 2 == 1) odddig++;
                        t /= 10;
                    }
                    if (odddig % 2 == 0 && (!found || x > bestval))
                    { bestval = x; bestpos = pos; found = true; }
                }
            }
            Console.WriteLine(found ? $"Номер: {bestpos}, значение: {bestval}" : "Таких чисел нет");
        }
        public static void Lab04Task04()
        {
            Console.WriteLine("Введите неотрицательные вещественные числа, отрицательное - конец ввода");
            int count = 0;
            double a = double.Parse(Console.ReadLine()!);
            if (a >= 0)
            {
                double b = double.Parse(Console.ReadLine()!);
                if (b >= 0)
                {
                    double c = double.Parse(Console.ReadLine()!);
                    while (c >= 0)
                    {
                        if (b > a && b > c) count++;
                        a = b; b = c;
                        c = double.Parse(Console.ReadLine()!);
                    }
                }
            }
            Console.WriteLine($"Количество: {count}");
        }
        public static void Lab04Task05()
        {
            Console.Write("Введите число N > 0: ");
            int n = int.Parse(Console.ReadLine()!);
            int count = 0, sum = 0;
            while (n > 0) { sum += n % 10; n /= 10; count++; }
            Console.WriteLine($"Количество цифр: {count}, сумма цифр: {sum}");
        }
        public static void Lab04Task06()
        {
            Console.Write("Введите значение x = ");
            double x = double.Parse(Console.ReadLine()!);
            double eps = 0.00001, sum = 0, t = 1;
            int n = 0;
            while (Math.Abs(t) > eps)
            {
                sum += t;
                t = t * x / (n + 1);
                n++;
            }
            Console.WriteLine($"Сумма ряда: {sum}");
            Console.WriteLine($"Math.Exp(x): {Math.Exp(x)}");
            Console.WriteLine($"Разница: {Math.Abs(sum - Math.Exp(x))}");
        }
        public static void Lab04Task07()
        {
            Console.Write("Введите значение x = ");
            double x = double.Parse(Console.ReadLine()!);
            double eps = 0.00001, sum = 0, t = x;
            int n = 0;
            while (Math.Abs(t) > eps)
            {
                sum += t;
                t = -t * x * x / ((2 * n + 2) * (2 * n + 3));
                n++;
            }
            Console.WriteLine($"Сумма ряда: {sum}");
            Console.WriteLine($"Math.Sin(x): {Math.Sin(x)}");
        }
        public static void Lab04Task08()
        {
            Console.Write("Введите значение x = ");
            double x = double.Parse(Console.ReadLine()!);
            double eps = 0.0001, sum = 0, t = 1;
            int n = 0;
            while (Math.Abs(t) > eps)
            {
                sum += t;
                t = -t * x * x / ((2 * n + 1) * (2 * n + 2));
                n++;
            }
            Console.WriteLine($"Сумма ряда: {sum}");
            Console.WriteLine($"Math.Cos(x): {Math.Cos(x)}");
            Console.WriteLine($"Разница: {Math.Abs(sum - Math.Cos(x))}");
        }
        public static void Lab04Task10()
        {
            Console.WriteLine("Введите целые числа, 0 - конец ввода");
            int bestval = 0, bestpos = 0, pos = 0, x;
            bool found = false;
            while ((x = int.Parse(Console.ReadLine()!)) != 0)
            {
                pos++;
                if (x < 0 && (!found || x > bestval))
                { bestval = x; bestpos = pos; found = true; }
            }
            Console.WriteLine(found ? $"Номер: {bestpos}, значение: {bestval}" : "Отрицательных чисел нет");
        }
        public static void Lab04Task11()
        {
            Console.WriteLine("Введите ненулевые числа, 0 - конец ввода");
            int first = int.Parse(Console.ReadLine()!);
            int firstsign = first > 0 ? 1 : -1;
            int count = 0, x;
            while ((x = int.Parse(Console.ReadLine()!)) != 0)
            {
                int sign = x > 0 ? 1 : -1;
                if (sign != firstsign) count++;
                firstsign = sign;
            }
            Console.WriteLine($"{count} раз менялся знак");
        }
        public static void Lab04Task12()
        {
            int a = 1, b = 1, sum = 0;
            while (a <= 1000)
            {
                sum += a;
                int c = a + b;
                a = b; b = c;
            }
            Console.WriteLine($"Сумма всех чисел Фибоначчи меньших 1000: {sum}");
        }
        public static void Lab04Task13()
        {
            Console.Write("Введите натуральное число n = ");
            int n = int.Parse(Console.ReadLine()!);
            int orig = n, rev = 0;

            while (n > 0) { rev = rev * 10 + n % 10; n /= 10; }
            Console.WriteLine(rev == orig ? "Число - палиндром" : "Число - не палиндром");
        }
    }
}