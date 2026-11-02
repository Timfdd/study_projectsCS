using Lab01;
using Lab02;
using Lab03;
using Lab04;
using Lab05;
using Lab06;
using System;
using System.Globalization;

namespace Main_Menu
{
    class Menu
    {
        static bool askrepeat()
        {
            Console.WriteLine();
            Console.Write("Повторить это задание с другими данными? (1 - да, 0 - нет): ");
            string answer = Console.ReadLine()!;
            Console.WriteLine("");
            return answer == "1" || answer == "да" || answer == "y";
        }

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("                   MENU\n            ");
                Console.WriteLine("Laboratory01 (L1)        Practice01 (P1)");
                Console.WriteLine("Laboratory02 (L2)        Practice02 (P2)");
                Console.WriteLine("Laboratory03 (L3)        Practice03 (P3)");
                Console.WriteLine("Laboratory04 (L4)        Practice04 (P4)");
                Console.WriteLine("Laboratory05 (L5)");
                Console.WriteLine("Laboratory06 (L6)");
                Console.WriteLine("\nExit - 0");
                Console.Write("\n\nYour choise: ");
                string choise = Console.ReadLine()!.Trim().ToUpper();
                Console.WriteLine();
                if (choise == "0") break;
                
                switch (choise)
                {
                    case "L1": Lab01Menu(); break;
                    case "L2": Lab02Menu(); break;
                    case "L3": Lab03Menu(); break;
                    case "L4": Lab04Menu(); break;
                    case "L5": Lab05Menu(); break;
                    case "L6": Lab06Menu(); break;
                    case "P1": Practice01(); break;
                    case "P2": Practice02(); break;
                    case "P3": Practice03(); break;
                    case "P4": Practice04(); break;
                    default: Console.WriteLine("Wrong code"); break;
                }
            }
        }

        static void Lab01Menu()
        {
            while (true)
            {
                Console.WriteLine("\n     Laboratory01");
                Console.WriteLine("Task01           Task08");
                Console.WriteLine("Task02           Task09");
                Console.WriteLine("Task03           Task10");
                Console.WriteLine("Task04           Task11");
                Console.WriteLine("Task05           Task12");
                Console.WriteLine("Task06           Task13");
                Console.WriteLine("Task07");
                Console.WriteLine("\nExit - 0");
                Console.Write("\n\nYour task: ");
                int t = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                Console.WriteLine($"    TASK{t}:\n");
                if (t == 0) break;
                do
                {
                    switch (t)
                    {
                        case 1: Lab01Tasks.Lab01Task01(); break;
                        case 2: Lab01Tasks.Lab01Task02(); break;
                        case 3: Lab01Tasks.Lab01Task03(); break;
                        case 4: Lab01Tasks.Lab01Task04(); break;
                        case 5: Lab01Tasks.Lab01Task05(); break;
                        case 6: Lab01Tasks.Lab01Task06(); break;
                        case 7: Lab01Tasks.Lab01Task07(); break;
                        case 8: Lab01Tasks.Lab01Task08(); break;
                        case 9: Lab01Tasks.Lab01Task09(); break;
                        case 10: Lab01Tasks.Lab01Task10(); break;
                        case 11: Lab01Tasks.Lab01Task11(); break;
                        case 12: Lab01Tasks.Lab01Task12(); break;
                        case 13: Lab01Tasks.Lab01Task13(); break;
                        default: Console.WriteLine("Wrong number"); break;
                    }
                } while (t >= 1 && t <= 13 && askrepeat());
            }
        }

        static void Lab02Menu()
        {
            while (true)
            {
                Console.WriteLine("\n     Laboratory02");
                Console.WriteLine("Task01           Task09");
                Console.WriteLine("Task02           Task10");
                Console.WriteLine("Task03           Task11");
                Console.WriteLine("Task04           Task12");
                Console.WriteLine("Task05           Task13");
                Console.WriteLine("Task06           Task14");
                Console.WriteLine("Task07           Task15");
                Console.WriteLine("Task08           Task16");
                Console.WriteLine("\nExit - 0");
                Console.Write("\n\nYour task: ");
                int t = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                Console.WriteLine($"    TASK{t}:\n");
                if (t == 0) break;
                do
                {
                    switch (t)
                    {
                        case 1: Lab02Tasks.Lab02Task01(); break;
                        case 2: Lab02Tasks.Lab02Task02(); break;
                        case 3: Lab02Tasks.Lab02Task03(); break;
                        case 4: Lab02Tasks.Lab02Task04(); break;
                        case 5: Lab02Tasks.Lab02Task05(); break;
                        case 6: Lab02Tasks.Lab02Task06(); break;
                        case 7: Lab02Tasks.Lab02Task07(); break;
                        case 8: Lab02Tasks.Lab02Task08(); break;
                        case 9: Lab02Tasks.Lab02Task09(); break;
                        case 10: Lab02Tasks.Lab02Task10(); break;
                        case 11: Lab02Tasks.Lab02Task11(); break;
                        case 12: Lab02Tasks.Lab02Task12(); break;
                        case 13: Lab02Tasks.Lab02Task13(); break;
                        case 14: Lab02Tasks.Lab02Task14(); break;
                        case 15: Lab02Tasks.Lab02Task15(); break;
                        case 16: Lab02Tasks.Lab02Task16(); break;
                        default: Console.WriteLine("Wrong number"); break;
                    }
                } while (t >= 1 && t <= 16 && askrepeat());
            }
        }

        static void Lab03Menu()
        {
            while (true)
            {
                Console.WriteLine("\n     Laboratory03");
                Console.WriteLine("Task01           Task09");
                Console.WriteLine("Task02           Task10");
                Console.WriteLine("Task03           Task11");
                Console.WriteLine("Task04           Task12");
                Console.WriteLine("Task05           Task13");
                Console.WriteLine("Task06           Task14");
                Console.WriteLine("Task07           Task15");
                Console.WriteLine("Task08");
                Console.WriteLine("\nExit - 0");
                Console.Write("\n\nYour task: ");
                int t = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                Console.WriteLine($"    TASK{t}:\n");
                if (t == 0) break;
                do
                {
                    switch (t)
                    {
                        case 1: Lab03Tasks.Lab03Task01(); break;
                        case 2: Lab03Tasks.Lab03Task02(); break;
                        case 3: Lab03Tasks.Lab03Task03(); break;
                        case 4: Lab03Tasks.Lab03Task04(); break;
                        case 5: Lab03Tasks.Lab03Task05(); break;
                        case 6: Lab03Tasks.Lab03Task06(); break;
                        case 7: Lab03Tasks.Lab03Task07(); break;
                        case 8: Lab03Tasks.Lab03Task08(); break;
                        case 9: Lab03Tasks.Lab03Task09(); break;
                        case 10: Lab03Tasks.Lab03Task10(); break;
                        case 11: Lab03Tasks.Lab03Task11(); break;
                        case 12: Lab03Tasks.Lab03Task12(); break;
                        case 13: Lab03Tasks.Lab03Task13(); break;
                        case 14: Lab03Tasks.Lab03Task14(); break;
                        case 15: Lab03Tasks.Lab03Task15(); break;
                        default: Console.WriteLine("Wrong number"); break;
                    }
                } while (t >= 1 && t <= 15 && askrepeat());
            }
        }

        static void Lab04Menu()
        {
            while (true)
            {
                Console.WriteLine("\n     Laboratory04");
                Console.WriteLine("Task01           Task08");
                Console.WriteLine("Task02           Task09");
                Console.WriteLine("Task03           Task10");
                Console.WriteLine("Task04           Task11");
                Console.WriteLine("Task05           Task12");
                Console.WriteLine("Task06           Task13");
                Console.WriteLine("Task07");
                Console.WriteLine("\nExit - 0");
                Console.Write("\n\nYour task: ");
                int t = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                Console.WriteLine($"    TASK{t}:\n");
                if (t == 0) break;
                do
                {
                    switch (t)
                    {
                        case 1: Lab04Tasks.Lab04Task01(); break;
                        case 2: Lab04Tasks.Lab04Task02(); break;
                        case 3: Lab04Tasks.Lab04Task03(); break;
                        case 4: Lab04Tasks.Lab04Task04(); break;
                        case 5: Lab04Tasks.Lab04Task05(); break;
                        case 6: Lab04Tasks.Lab04Task06(); break;
                        case 7: Lab04Tasks.Lab04Task07(); break;
                        case 8: Lab04Tasks.Lab04Task08(); break;
                        case 9: Lab04Tasks.Lab04Task02(); break;
                        case 10: Lab04Tasks.Lab04Task10(); break;
                        case 11: Lab04Tasks.Lab04Task11(); break;
                        case 12: Lab04Tasks.Lab04Task12(); break;
                        case 13: Lab04Tasks.Lab04Task13(); break;
                        default: Console.WriteLine("Wrong number"); break;
                    }
                } while (t >= 1 && t <= 13 && askrepeat());
            }
        }

        static void Lab05Menu()
        {
            while (true)
            {
                Console.WriteLine("\n     Laboratory05");
                Console.WriteLine("Task01           Task09");
                Console.WriteLine("Task02           Task10");
                Console.WriteLine("Task03           Task11");
                Console.WriteLine("Task04           Task12");
                Console.WriteLine("Task05           Task13");
                Console.WriteLine("Task06           Task14");
                Console.WriteLine("Task07           Task15");
                Console.WriteLine("Task08           Task16");
                Console.WriteLine("\nExit - 0");
                Console.Write("\n\nYour task: ");
                int t = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                Console.WriteLine($"    TASK{t}:\n");
                if (t == 0) break;
                do
                {
                    switch (t)
                    {
                        case 1: Lab05Tasks.Lab05Task01(); break;
                        case 2: Lab05Tasks.Lab05Task02(); break;
                        case 3: Lab05Tasks.Lab05Task03(); break;
                        case 4: Lab05Tasks.Lab05Task04(); break;
                        case 5: Lab05Tasks.Lab05Task05(); break;
                        case 6: Lab05Tasks.Lab05Task06(); break;
                        case 7: Lab05Tasks.Lab05Task07(); break;
                        case 8: Lab05Tasks.Lab05Task08(); break;
                        case 9: Lab05Tasks.Lab05Task09(); break;
                        case 10: Lab05Tasks.Lab05Task10(); break;
                        case 11: Lab05Tasks.Lab05Task11(); break;
                        case 12: Lab05Tasks.Lab05Task12(); break;
                        case 13: Lab05Tasks.Lab05Task13(); break;
                        case 14: Lab05Tasks.Lab05Task14(); break;
                        case 15: Lab05Tasks.Lab05Task15(); break;
                        case 16: Lab05Tasks.Lab05Task16(); break;
                        default: Console.WriteLine("Wrong number"); break;
                    }
                } while (t >= 1 && t <= 16 && askrepeat());
            }
        }

        static void Lab06Menu()
        {
            while (true)
            {
                Console.WriteLine("\n     Laboratory06");
                Console.WriteLine("Task01           Task04");
                Console.WriteLine("Task02           Task05");
                Console.WriteLine("Task03           Task06");
                Console.WriteLine("\nExit - 0");
                Console.Write("\n\nYour task: ");
                int t = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                Console.WriteLine($"    TASK{t}:\n");
                if (t == 0) break;
                do
                {
                    switch (t)
                    {
                        case 1: Lab06Tasks.Lab06Task01(); break;
                        case 2: Lab06Tasks.Lab06Task02(); break;
                        case 3: Lab06Tasks.Lab06Task03(); break;
                        case 4: Lab06Tasks.Lab06Task04(); break;
                        case 5: Lab06Tasks.Lab06Task05(); break;
                        case 6: Lab06Tasks.Lab06Task06(); break;
                        default: Console.WriteLine("Wrong number"); break;
                    }
                } while (t >= 1 && t <= 6 && askrepeat());
            }
        }

        static void Practice01()
        {
            Console.WriteLine("ВВОДИТЕ ДАННЫЕ ПО УСЛОВИЯМ ПРАКТИЧЕСКОГО ЗАДАНИЯ\n");


            long n = Convert.ToInt64(Console.ReadLine());

            if (n < 1 || n > 100_000_000) return;

            long l = Convert.ToInt64(Console.ReadLine());
            long w = Convert.ToInt64(Console.ReadLine());
            long k = Convert.ToInt64(Console.ReadLine());

            if (l < 1 || l > 100) return;
            if (w < 1 || w > 100) return;
            if (k < 1 || k > 100) return;

            long s = 2 * n * (l + w + k) + w * n * (n - 1); // математическая модель задачи

            Console.WriteLine(s);
        }

        static void Practice02()
        {
            Console.WriteLine("ВВОДИТЕ ДАННЫЕ ПО УСЛОВИЯМ ПРАКТИЧЕСКОГО ЗАДАНИЯ\n");


            CultureInfo cul = CultureInfo.InvariantCulture;

            string input = Console.In.ReadToEnd();
            var numbers = input.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            int c = 0;
            int n = int.Parse(numbers[c++]);

            int bfirm = 0;
            double min = 100000.0;

            for (int i = 1; i <= n; i++)
            {
                double x1 = double.Parse(numbers[c++], cul);
                double y1 = double.Parse(numbers[c++], cul);
                double z1 = double.Parse(numbers[c++], cul);

                double x2 = double.Parse(numbers[c++], cul);
                double y2 = double.Parse(numbers[c++], cul);
                double z2 = double.Parse(numbers[c++], cul);

                double c1 = double.Parse(numbers[c++], cul);
                double c2 = double.Parse(numbers[c++], cul);

                double s1 = 2.0 * (x1 * y1 + y1 * z1 + x1 * z1);
                double s2 = 2.0 * (x2 * y2 + y2 * z2 + x2 * z2);

                double v1 = (x1 * y1 * z1) / 1000.0;
                double v2 = (x2 * y2 * z2) / 1000.0;

                double m = (c1 * s2 - c2 * s1) / (v1 * s2 - v2 * s1);
                double mr = Math.Round(m, 2);

                if (mr < min)
                {
                    min = mr;
                    bfirm = i;
                }
            }

            Console.WriteLine(bfirm + " " + min.ToString("F2", cul));
        }

        static void Practice03()
        {
            Console.WriteLine("ВВОДИТЕ ДАННЫЕ ПО УСЛОВИЯМ ПРАКТИЧЕСКОГО ЗАДАНИЯ\n");


            long n = long.Parse(Console.ReadLine()!);
            long t = 1, s = n, ans = 0;

            while (true)
            {
                long mr = s / t;
                long b = s - mr * t;
                long a = t - b;

                if (mr > 3)
                {
                    t = t * 2;
                    continue;
                }
                ans += mr == 3 ? a : 0;

                if (mr + 1 > 3 && b > 0)
                {
                    s = b * (mr + 1);
                    t = b;
                    continue;
                }
                ans += mr + 1 == 3 ? b : 0;

                break;
            }
            Console.WriteLine(ans);
        }

        static void Practice04()
        {
            Console.WriteLine("ВВОДИТЕ ДАННЫЕ ПО УСЛОВИЯМ ПРАКТИЧЕСКОГО ЗАДАНИЯ\n");


            long maxN = long.Parse(Console.ReadLine()!);
            long answer = 0, d = 1;

            while (d <= maxN)
            {
                answer += maxN / d;
                d = d * 2 + 1;
            }
            Console.WriteLine(answer);
        }
    }
}