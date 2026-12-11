using Lab01;
using Lab02;
using Lab03;
using Lab04;
using Lab05;
using Lab06;
using Lab07;
using Lab08;
using Lab09;
using Lab10;
using Lab11;
using Practics;
using System;
using System.Globalization;

namespace Menu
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
                Console.Clear();
                Console.WriteLine("                   MENU\n            ");
                Console.WriteLine("Laboratory01 (L1)        Practice01 (P1)");
                Console.WriteLine("Laboratory02 (L2)        Practice02 (P2)");
                Console.WriteLine("Laboratory03 (L3)        Practice03 (P3)");
                Console.WriteLine("Laboratory04 (L4)        Practice04 (P4)");
                Console.WriteLine("Laboratory05 (L5)        Practice05 (P5)");
                Console.WriteLine("Laboratory06 (L6)        Practice06 (P6)");
                Console.WriteLine("Laboratory07 (L7)        Practice07 (P7)");
                Console.WriteLine("Laboratory08 (L8)        Practice08 (P8)");
                Console.WriteLine("Laboratory09 (L9)        Practice09 (P9)");
                Console.WriteLine("Laboratory10 (L10)       PracticeForms (PF)");
                Console.WriteLine("Laboratory11 (L11)");
                Console.WriteLine("\nВыход - 0");
                Console.Write("\n\nВаш выбор: ");
                string choise = Console.ReadLine()!.ToUpper();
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
                    case "L7": Lab07Menu(); break;
                    case "L8": Lab08Menu(); break;
                    case "L9": Lab09Menu(); break;
                    case "L10": Lab10Menu(); break;
                    case "L11": Lab11Menu(); break;
                    case "P1": Practics00.Practice01(); break;
                    case "P2": Practics00.Practice02(); break;
                    case "P3": Practics00.Practice03(); break;
                    case "P4": Practics00.Practice04(); break;
                    case "P5": Practics00.Practice05(); break;
                    case "P6": Practics00.Practice06(); break;
                    case "P7": Practics00.Practice07(); break;
                    case "P8": Practics00.Practice08(); break;
                    case "P9": Practics00.Practice09(); break;
                    case "PF": Practics00.PracticeFormsTask(); break;
                    default: Console.WriteLine("Неверный номер"); break;
                }
            }
            Console.Clear();
        }

        static void Lab01Menu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n     Laboratory01");
                Console.WriteLine("Task01           Task08");
                Console.WriteLine("Task02           Task09");
                Console.WriteLine("Task03           Task10");
                Console.WriteLine("Task04           Task11");
                Console.WriteLine("Task05           Task12");
                Console.WriteLine("Task06           Task13");
                Console.WriteLine("Task07");
                Console.WriteLine("\nВыход - 0");
                Console.Write("\n\nВаш выбор: ");
                int t = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                Console.WriteLine($"    ЗАДАНИЕ {t}:\n");
                if (t == 0) break;
                do
                {
                    Console.Clear();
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
                        default: Console.WriteLine("Неверный номер"); break;
                    }
                } while (t >= 1 && t <= 13 && askrepeat());
            }
        }

        static void Lab02Menu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n     Laboratory02");
                Console.WriteLine("Task01           Task09");
                Console.WriteLine("Task02           Task10");
                Console.WriteLine("Task03           Task11");
                Console.WriteLine("Task04           Task12");
                Console.WriteLine("Task05           Task13");
                Console.WriteLine("Task06           Task14");
                Console.WriteLine("Task07           Task15");
                Console.WriteLine("Task08           Task16");
                Console.WriteLine("\nВыход - 0");
                Console.Write("\n\nВаш выбор: ");
                int t = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                Console.WriteLine($"    ЗАДАНИЕ {t}:\n");
                if (t == 0) break;
                do
                {
                    Console.Clear();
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
                        default: Console.WriteLine("Неверный номер"); break;
                    }
                } while (t >= 1 && t <= 16 && askrepeat());
            }
        }

        static void Lab03Menu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n     Laboratory03");
                Console.WriteLine("Task01           Task09");
                Console.WriteLine("Task02           Task10");
                Console.WriteLine("Task03           Task11");
                Console.WriteLine("Task04           Task12");
                Console.WriteLine("Task05           Task13");
                Console.WriteLine("Task06           Task14");
                Console.WriteLine("Task07           Task15");
                Console.WriteLine("Task08");
                Console.WriteLine("\nВыход - 0");
                Console.Write("\n\nВаш выбор: ");
                int t = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                Console.WriteLine($"    ЗАДАНИЕ {t}:\n");
                if (t == 0) break;
                do
                {
                    Console.Clear();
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
                        default: Console.WriteLine("Неверный номер"); break;
                    }
                } while (t >= 1 && t <= 15 && askrepeat());
            }
        }

        static void Lab04Menu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n     Laboratory04");
                Console.WriteLine("Task01           Task08");
                Console.WriteLine("Task02           Task09");
                Console.WriteLine("Task03           Task10");
                Console.WriteLine("Task04           Task11");
                Console.WriteLine("Task05           Task12");
                Console.WriteLine("Task06           Task13");
                Console.WriteLine("Task07");
                Console.WriteLine("\nВыход - 0");
                Console.Write("\n\nВаш выбор: ");
                int t = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                Console.WriteLine($"    ЗАДАНИЕ {t}:\n");
                if (t == 0) break;
                do
                {
                    Console.Clear();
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
                        default: Console.WriteLine("Неверный номер"); break;
                    }
                } while (t >= 1 && t <= 13 && askrepeat());
            }
        }

        static void Lab05Menu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n     Laboratory05");
                Console.WriteLine("Task01           Task09");
                Console.WriteLine("Task02           Task10");
                Console.WriteLine("Task03           Task11");
                Console.WriteLine("Task04           Task12");
                Console.WriteLine("Task05           Task13");
                Console.WriteLine("Task06           Task14");
                Console.WriteLine("Task07           Task15");
                Console.WriteLine("Task08           Task16");
                Console.WriteLine("\nВыход - 0");
                Console.Write("\n\nВаш выбор: ");
                int t = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                Console.WriteLine($"    ЗАДАНИЕ {t}:\n");
                if (t == 0) break;
                do
                {
                    Console.Clear();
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
                        default: Console.WriteLine("Неверный номер"); break;
                    }
                } while (t >= 1 && t <= 16 && askrepeat());
            }
        }

        static void Lab06Menu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n     Laboratory06");
                Console.WriteLine("Task01           Task04");
                Console.WriteLine("Task02           Task05");
                Console.WriteLine("Task03           Task06");
                Console.WriteLine("\nВыход - 0");
                Console.Write("\n\nВаш выбор: ");
                int t = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                Console.WriteLine($"    ЗАДАНИЕ {t}:\n");
                if (t == 0) break;
                do
                {
                    Console.Clear();
                    switch (t)
                    {
                        case 1: Lab06Tasks.Lab06Task01(); break;
                        case 2: Lab06Tasks.Lab06Task02(); break;
                        case 3: Lab06Tasks.Lab06Task03(); break;
                        case 4: Lab06Tasks.Lab06Task04(); break;
                        case 5: Lab06Tasks.Lab06Task05(); break;
                        case 6: Lab06Tasks.Lab06Task06(); break;
                        default: Console.WriteLine("Неверный номер"); break;
                    }
                } while (t >= 1 && t <= 6 && askrepeat());
            }
        }

        static void Lab07Menu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n     Laboratory07");
                Console.WriteLine("Task01           Task06");
                Console.WriteLine("Task02           Task07");
                Console.WriteLine("Task03           Task08");
                Console.WriteLine("Task04           Task09");
                Console.WriteLine("Task05");
                Console.WriteLine("\nВыход - 0");
                Console.Write("\n\nВаш выбор: ");
                int t = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                Console.WriteLine($"    ЗАДАНИЕ {t}:\n");
                if (t == 0) break;
                do
                {
                    Console.Clear();
                    switch (t)
                    {
                        case 1: Lab07Tasks.Lab07Task01(); break;
                        case 2: Lab07Tasks.Lab07Task02(); break;
                        case 3: Lab07Tasks.Lab07Task03(); break;
                        case 4: Lab07Tasks.Lab07Task04(); break;
                        case 5: Lab07Tasks.Lab07Task05(); break;
                        case 6: Lab07Tasks.Lab07Task06(); break;
                        case 7: Lab07Tasks.Lab07Task07(); break;
                        case 8: Lab07Tasks.Lab07Task08(); break;
                        case 9: Lab07Tasks.Lab07Task09(); break;
                        default: Console.WriteLine("Неверный номер"); break;
                    }
                } while (t >= 1 && t <= 9 && askrepeat());
            }
        }

        static void Lab08Menu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n     Laboratory08");
                Console.WriteLine("Task01           Task12");
                Console.WriteLine("Task02           Task13");
                Console.WriteLine("Task03           Task14");
                Console.WriteLine("Task04           Task15");
                Console.WriteLine("Task05           Task16");
                Console.WriteLine("Task06           Task17");
                Console.WriteLine("Task07           Task18");
                Console.WriteLine("Task08           Task19");
                Console.WriteLine("Task09           Task20");
                Console.WriteLine("Task10           Task21");
                Console.WriteLine("Task11");
                Console.WriteLine("\nВыход - 0");
                Console.Write("\n\nВаш выбор: ");
                int t = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                Console.WriteLine($"    ЗАДАНИЕ {t}:\n");
                if (t == 0) break;
                do
                {
                    Console.Clear();
                    switch (t)
                    {
                        case 1: Lab08Tasks.Lab08Task01(); break;
                        case 2: Lab08Tasks.Lab08Task02(); break;
                        case 3: Lab08Tasks.Lab08Task03(); break;
                        case 4: Lab08Tasks.Lab08Task04(); break;
                        case 5: Lab08Tasks.Lab08Task05(); break;
                        case 6: Lab08Tasks.Lab08Task06(); break;
                        case 7: Lab08Tasks.Lab08Task07(); break;
                        case 8: Lab08Tasks.Lab08Task08(); break;
                        case 9: Lab08Tasks.Lab08Task09(); break;
                        case 10: Lab08Tasks.Lab08Task10(); break;
                        case 11: Lab08Tasks.Lab08Task11(); break;
                        case 12: Lab08Tasks.Lab08Task12(); break;
                        case 13: Lab08Tasks.Lab08Task13(); break;
                        case 14: Lab08Tasks.Lab08Task14(); break;
                        case 15: Lab08Tasks.Lab08Task15(); break;
                        case 16: Lab08Tasks.Lab08Task16(); break;
                        case 17: Lab08Tasks.Lab08Task17(); break;
                        case 18: Lab08Tasks.Lab08Task18(); break;
                        case 19: Lab08Tasks.Lab08Task19(); break;
                        case 20: Lab08Tasks.Lab08Task20(); break;
                        case 21: Lab08Tasks.Lab08Task21(); break;
                        default: Console.WriteLine("Неверный номер"); break;
                    }
                } while (t >= 1 && t <= 21 && askrepeat());
            }
        }

        static void Lab09Menu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n     Laboratory09");
                Console.WriteLine("Task01           Task10");
                Console.WriteLine("Task02           Task11");
                Console.WriteLine("Task03           Task12");
                Console.WriteLine("Task04           Task13");
                Console.WriteLine("Task05           Task14");
                Console.WriteLine("Task06           Task15");
                Console.WriteLine("Task07           Task16");
                Console.WriteLine("Task08           Task17");
                Console.WriteLine("Task09");
                Console.WriteLine("\nВыход - 0");
                Console.Write("\n\nВаш выбор: ");
                int t = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                Console.WriteLine($"    ЗАДАНИЕ {t}:\n");
                if (t == 0) break;
                do
                {
                    Console.Clear();
                    switch (t)
                    {
                        case 1: Lab09Tasks.Lab09Task01(); break;
                        case 2: Lab09Tasks.Lab09Task02(); break;
                        case 3: Lab09Tasks.Lab09Task03(); break;
                        case 4: Lab09Tasks.Lab09Task04(); break;
                        case 5: Lab09Tasks.Lab09Task05(); break;
                        case 6: Lab09Tasks.Lab09Task06(); break;
                        case 7: Lab09Tasks.Lab09Task07(); break;
                        case 8: Lab09Tasks.Lab09Task08(); break;
                        case 9: Lab09Tasks.Lab09Task09(); break;
                        case 10: Lab09Tasks.Lab09Task10(); break;
                        case 11: Lab09Tasks.Lab09Task11(); break;
                        case 12: Lab09Tasks.Lab09Task12(); break;
                        case 13: Lab09Tasks.Lab09Task13(); break;
                        case 14: Lab09Tasks.Lab09Task14(); break;
                        case 15: Lab09Tasks.Lab09Task15(); break;
                        case 16: Lab09Tasks.Lab09Task16(); break;
                        case 17: Lab09Tasks.Lab09Task17(); break;
                        default: Console.WriteLine("Неверный номер"); break;
                    }
                } while (t >= 1 && t <= 17 && askrepeat());
            }
        }

        static void Lab10Menu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n     Laboratory10");
                Console.WriteLine("Task01           Task09");
                Console.WriteLine("Task02           Task10");
                Console.WriteLine("Task03           Task11");
                Console.WriteLine("Task04           Task12");
                Console.WriteLine("Task05           Task13");
                Console.WriteLine("Task06           Task14");
                Console.WriteLine("Task07           Task15");
                Console.WriteLine("Task08           Task16");
                Console.WriteLine("\nВыход - 0");
                Console.Write("\n\nВаш выбор: ");
                int t = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                Console.WriteLine($"    ЗАДАНИЕ {t}:\n");
                if (t == 0) break;
                do
                {
                    Console.Clear();
                    switch (t)
                    {
                        case 1: Lab10Tasks.Lab10Task01(); break;
                        case 2: Lab10Tasks.Lab10Task02(); break;
                        case 3: Lab10Tasks.Lab10Task03(); break;
                        case 4: Lab10Tasks.Lab10Task04(); break;
                        case 5: Lab10Tasks.Lab10Task05(); break;
                        case 6: Lab10Tasks.Lab10Task06(); break;
                        case 7: Lab10Tasks.Lab10Task07(); break;
                        case 8: Lab10Tasks.Lab10Task08(); break;
                        case 9: Lab10Tasks.Lab10Task09(); break;
                        case 10: Lab10Tasks.Lab10Task10(); break;
                        case 11: Lab10Tasks.Lab10Task11(); break;
                        case 12: Lab10Tasks.Lab10Task12(); break;
                        case 13: Lab10Tasks.Lab10Task13(); break;
                        case 14: Lab10Tasks.Lab10Task14(); break;
                        case 15: Lab10Tasks.Lab10Task15(); break;
                        case 16: Lab10Tasks.Lab10Task16(); break;
                        default: Console.WriteLine("Неверный номер"); break;
                    }
                } while (t >= 1 && t <= 16 && askrepeat());
            }
        }

        static void Lab11Menu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n     Laboratory10");
                Console.WriteLine("Task01           Task06");
                Console.WriteLine("Task02           Task07");
                Console.WriteLine("Task03           Task08");
                Console.WriteLine("Task04           Task09");
                Console.WriteLine("Task05");
                Console.WriteLine("\nВыход - 0");
                Console.Write("\n\nВаш выбор: ");
                int t = int.Parse(Console.ReadLine()!);
                Console.WriteLine();
                Console.WriteLine($"    ЗАДАНИЕ {t}:\n");
                if (t == 0) break;
                do
                {
                    Console.Clear();
                    switch (t)
                    {
                        case 1: Lab11Tasks.Lab11Task01(); break;
                        case 2: Lab11Tasks.Lab11Task02(); break;
                        case 3: Lab11Tasks.Lab11Task03(); break;
                        case 4: Lab11Tasks.Lab11Task04(); break;
                        case 5: Lab11Tasks.Lab11Task05(); break;
                        case 6: Lab11Tasks.Lab11Task06(); break;
                        case 7: Lab11Tasks.Lab11Task07(); break;
                        case 8: Lab11Tasks.Lab11Task08(); break;
                        case 9: Lab11Tasks.Lab11Task09(); break;
                        default: Console.WriteLine("Неверный номер"); break;
                    }
                } while (t >= 1 && t <= 9 && askrepeat());
            }
        }
    }
}