using System;
namespace Lab03
{
    public class Lab03Tasks
    {
        public static void Lab03Task01()
        {
            Console.Write("Введите цену одного кг конфет: ");
            int s = int.Parse(Console.ReadLine()!);

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"Стоимость {i} кг конфет: {s * i}");
            }
        }
        public static void Lab03Task02()
        {
            Console.Write("Введите значение a: ");
            int a = int.Parse(Console.ReadLine()!);
            Console.Write("Введите значение b: ");
            int b = int.Parse(Console.ReadLine()!);

            long sum = 0;
            int c = 0;

            for (int i = a; i <= b; i++)
            {
                sum += i;
                c++;
            }

            double sr = (double)sum / c;

            if (c > 0)
            {
                Console.WriteLine($"Среднее арифметическое чисел в диапозоне от {a} до {b}: {sr}");
            }
            else
            {
                Console.WriteLine("Диапозон пуст");
            }
        }
        public static void Lab03Task03()
        {
            int n = 20;
            double sm = 0;

            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine($"Введите стоимость {i} товара");
                sm += double.Parse(Console.ReadLine()!);
            }
            Console.WriteLine($"Средняя стоимость: {sm / n}");
        }
        public static void Lab03Task04()
        {
            int a = 1;

            for (int h = 3; h <= 24; h += 3)
            {
                Console.WriteLine($"{a *= 2} клеток через {h} часов");
            }
        }
        public static void Lab03Task05()
        {
            double dis = 10;
            double d7 = 0;

            Console.WriteLine("Пробег: ");
            for (int d = 1; d <= 10; d++)
            {
                Console.WriteLine($"День {d}: {dis:F2}");
                if (d <= 7)
                {
                    d7 += dis;
                }
                dis *= 1.1;
            }
            Console.WriteLine($"Путь за 7 дней: {d7:F3}");
        }
        public static void Lab03Task06()
        {
            Console.Write("Введите значение n: ");
            int n = int.Parse(Console.ReadLine()!);

            int sum = 0;
            int cPlus = 0;

            for (int i = 1; i <= n; i++)
            {
                Console.Write($"{i} число: ");
                int nm = int.Parse(Console.ReadLine()!);
                sum += nm;
                if (nm > 0)
                {
                    cPlus++;
                }
            }
            Console.WriteLine($"\nСумма всех элементов: {sum}\nКоличество положительных элементов: {cPlus}");
        }
        public static void Lab03Task07()
        {
            double x = 0;

            for (int i = 1; i <= 10; i++)
            {
                x += 1.0 / i;
            }

            Console.WriteLine($"Значение переменной x: {x}");
        }
        public static void Lab03Task08()
        {
            long z = 1;

            for (int i = 2; i <= 20; i += 2)
            {
                z *= i;
            }

            Console.WriteLine($"Значение z: {z}");
        }
        public static void Lab03Task09()
        {
            Console.Write("Введите значение x: ");
            double x = double.Parse(Console.ReadLine()!);

            double y = 0;
            int minus = -1;

            for (int i = 1; i <= 9; i++)
            {
                y += minus * i * i * x;
                minus *= -1;
            }

            Console.WriteLine($"Значение y: {y}");
        }
        public static void Lab03Task10()
        {
            Console.Write("Введите значение x: ");
            double x = double.Parse(Console.ReadLine()!);

            double y = 0;

            for (int i = 1; i <= 17; i += 2)
            {
                y += x / i;
            }

            Console.WriteLine($"Значение y: {y}");
        }
        public static void Lab03Task11()
        {
            Console.Write("Введите значение n: ");
            double n = double.Parse(Console.ReadLine()!);

            double y = 1;

            for (int i = 1; i <= n; i++)
            {
                y *= i;
            }

            Console.WriteLine($"Значение y: {y}");
        }
        public static void Lab03Task12()
        {
            double y = 0;
            int minus = 1;

            for (int i = 0; i <= 10; i++)
            {
                y += minus * Math.Pow(3, i);
                minus *= -1;
            }

            Console.WriteLine($"Значение y: {y}");
        }
        public static void Lab03Task13()
        {
            Console.Write("Введите значение n: ");
            int n = int.Parse(Console.ReadLine()!);

            if (n < 3) return;

            int counter = 0;
            double first = double.Parse(Console.ReadLine()!);
            double second = double.Parse(Console.ReadLine()!);

            for (int i = 3; i <= n; i++)
            {
                double next = double.Parse(Console.ReadLine()!);

                if (second > first && second > next)
                {
                    counter++;
                }

                first = second;
                second = next;
            }

            Console.WriteLine($"Количество чисел, которые больше своих соседей: {counter}");
        }
        public static void Lab03Task14()
        {
            Console.Write("Введите значение n: ");
            int n = int.Parse(Console.ReadLine()!);

            if (n < 2) return;

            int counter = 0;
            int first = int.Parse(Console.ReadLine()!);

            for (int i = 2; i <= n; i++)
            {
                int next = int.Parse(Console.ReadLine()!);

                if ((first < 0 && next > 0) || (first > 0 && next < 0))
                {
                    counter++;
                }

                first = next;
            }

            Console.WriteLine($"{counter} раз меняется знак");
        }
        public static void Lab03Task15()
        {
            Console.Write("Введите положительное натуральное число: ");
            int n = int.Parse(Console.ReadLine()!);
            if (n <= 0) return;

            int dsum = 0;

            for (int i = 1; i < n; i++)
            {
                if (n % i == 0) dsum += i;
            }

            if (dsum == n)
                Console.WriteLine($"{n} - совершённое число");
            else
                Console.WriteLine($"{n} - не совершённое число");
        }
    }
}
