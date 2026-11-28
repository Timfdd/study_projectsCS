using System;
namespace Lab09
{
    public static class Lab09Tasks
    {
        static string[] readstr(string name)
        {
            Console.Write("n = ");
            int n = int.Parse(Console.ReadLine()!);
            string[] a = new string[n];
            Console.WriteLine(name);
            for (int i = 0; i < n; i++)
            {
                Console.Write($"  s[{i}] = ");
                a[i] = Console.ReadLine()!;
            }
            return a;
        }

        static string key(string s)
        {
            char[] c = s.ToCharArray();
            Array.Sort(c);
            return new string(c);
        }

        static char shift(char c, int n)
        {
            string[] al =
            {
                "abcdefghijklmnopqrstuvwxyz", "ABCDEFGHIJKLMNOPQRSTUVWXYZ",
                "абвгдеёжзийклмнопрстуфхцчшщъыьэюя", "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ"
            };
            foreach (string s in al)
            {
                int i = s.IndexOf(c);
                if (i >= 0) return s[((i + n) % s.Length + s.Length) % s.Length];
            }
            return c;
        }

        static bool less(string x, string y)
        {
            if (x.Length != y.Length) return x.Length < y.Length;
            return string.CompareOrdinal(x, y) < 0;
        }

        public static void Lab09Task01()
        {
            string[] a = readstr("Введите массив строк:");
            for (int i = 0; i < a.Length; i++) a[i] = a[i].ToUpper();
            Console.WriteLine("Результат: " + string.Join(", ", a));
        }
        public static void Lab09Task02()
        {
            string[] a = readstr("Введите массив строк:");
            int imin = 0, imax = 0;
            for (int i = 1; i < a.Length; i++)
            {
                if (a[i].Length < a[imin].Length) imin = i;
                if (a[i].Length > a[imax].Length) imax = i;
            }
            Console.WriteLine($"Мин: \"{a[imin]}\" (индекс {imin})");
            Console.WriteLine($"Макс: \"{a[imax]}\" (индекс {imax})");
        }
        public static void Lab09Task03()
        {
            string[] a = readstr("Введите массив строк:");
            Console.Write("Символ: ");
            char c = Console.ReadLine()![0];
            Console.WriteLine("Строки, начинающиеся с него:");
            bool ok = false;
            foreach (string s in a) if (s.Length > 0 && s[0] == c) { Console.WriteLine("  " + s); ok = true; }
            if (!ok) Console.WriteLine("  нет");
        }
        public static void Lab09Task04()
        {
            string[] a = readstr("Введите массив строк:");
            Console.Write("Строка для сравнения: ");
            string t = Console.ReadLine()!;
            int cnt = 0;
            foreach (string s in a) if (string.Equals(s, t, StringComparison.OrdinalIgnoreCase)) cnt++;
            Console.WriteLine($"Равных без учёта регистра: {cnt}");
        }
        public static void Lab09Task05()
        {
            string[] a = readstr("Введите массив строк:");
            Console.Write("Разделитель: ");
            string sep = Console.ReadLine()!;
            Console.WriteLine($"Результат: {string.Join(sep, a)}");
        }
        public static void Lab09Task06()
        {
            string[] a = readstr("Введите массив строк:");
            string[] res = new string[a.Length];
            int cnt = 0;
            foreach (string s in a)
            {
                bool was = false;
                for (int i = 0; i < cnt; i++)
                    if (string.Equals(res[i], s, StringComparison.OrdinalIgnoreCase)) { was = true; break; }
                if (!was) res[cnt++] = s;
            }
            Console.WriteLine("Результат: " + string.Join(", ", res, 0, cnt));
        }
        public static void Lab09Task07()
        {
            string[] a = readstr("Введите массив слов:");
            string[] words = new string[a.Length];
            int[] fr = new int[a.Length];
            int cnt = 0;
            foreach (string s in a)
            {
                int i = 0;
                while (i < cnt && !string.Equals(words[i], s, StringComparison.OrdinalIgnoreCase)) i++;
                if (i == cnt) words[cnt++] = s;
                fr[i]++;
            }
            Array.Sort(words, fr, 0, cnt, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine("Слово — частота:");
            for (int i = 0; i < cnt; i++) Console.WriteLine($"  {words[i]} — {fr[i]}");
        }
        public static void Lab09Task08()
        {
            string[] a = readstr("Введите массив строк:");
            for (int i = 1; i < a.Length; i++)
            {
                string t = a[i];
                int j = i - 1;
                while (j >= 0 && less(t, a[j])) { a[j + 1] = a[j]; j--; }
                a[j + 1] = t;
            }
            Console.WriteLine("Результат: " + string.Join(", ", a));
        }
        public static void Lab09Task09()
        {
            string[] a = readstr("Введите массив из N слов:");
            Console.Write("k = ");
            int k = int.Parse(Console.ReadLine()!);
            string[] need = new string[k];
            Console.WriteLine("Введите обязательные слова:");
            for (int i = 0; i < k; i++) need[i] = Console.ReadLine()!;

            int best = -1;
            for (int l = 0; l < a.Length; l++)
            {
                int[] have = new int[k];
                int cov = 0;
                for (int r = l; r < a.Length; r++)
                {
                    for (int t = 0; t < k; t++)
                        if (a[r] == need[t])
                        {
                            have[t]++;
                            if (have[t] == 1) cov++;
                            break;
                        }
                    if (cov == k)
                    {
                        int len = r - l + 1;
                        if (best == -1 || len < best) best = len;
                        break;
                    }
                }
            }
            Console.WriteLine(best == -1 ? "-1" : $"Мин. длина участка: {best}");
        }
        public static void Lab09Task10()
        {
            Console.WriteLine("Введите строку:");
            string s = Console.ReadLine()!;
            Console.Write("n = ");
            int n = int.Parse(Console.ReadLine()!);
            Console.Write("Режим (1 — шифр, 2 — дешифр): ");
            int m = int.Parse(Console.ReadLine()!);
            int k = m == 1 ? n : -n;
            string res = "";
            foreach (char c in s) res += shift(c, k);
            Console.WriteLine($"Результат: {res}");
        }
        public static void Lab09Task11()
        {
            Console.WriteLine("Введите строку:");
            string s = Console.ReadLine()!;
            int lat = 0, dig = 0, ws = 0, other = 0;
            foreach (char c in s)
            {
                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z')) lat++;
                else if (char.IsDigit(c)) dig++;
                else if (char.IsWhiteSpace(c)) ws++;
                else other++;
            }
            Console.WriteLine($"Букв: {lat}, цифр: {dig}, пробелов: {ws}, прочих: {other}");
        }
        public static void Lab09Task12()
        {
            Console.WriteLine("Введите строку из '(' и ')':");
            string s = Console.ReadLine()!;
            int bal = 0, need = 0;
            foreach (char c in s)
            {
                if (c == '(') bal++;
                else if (c == ')')
                {
                    if (bal > 0) bal--;
                    else need++;
                }
            }
            Console.WriteLine($"Вставить скобок: {need + bal}");
        }
        public static void Lab09Task13()
        {
            string[] a = readstr("Введите массив ФИО:");
            Console.WriteLine("Все ФИО:");
            foreach (string s in a) Console.WriteLine("  " + s);

            string[] sort = (string[])a.Clone();
            Array.Sort(sort, StringComparer.CurrentCulture);
            Console.WriteLine("По алфавиту:");
            foreach (string s in sort) Console.WriteLine("  " + s);

            Console.WriteLine("Имя на 'А':");
            bool ok = false;
            foreach (string s in a)
            {
                string[] p = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string name = p.Length > 1 ? p[1] : p[0];
                if (name.StartsWith("А", StringComparison.OrdinalIgnoreCase)) { Console.WriteLine("  " + s); ok = true; }
            }
            if (!ok) Console.WriteLine("  нет");

            int len = 0;
            foreach (string s in a) len += s.Length;
            Console.WriteLine($"Общая длина: {len}");
        }
        public static void Lab09Task14()
        {
            string[] a = readstr("Введите набор слов:");
            int cnt = 0;
            Console.WriteLine("Пары анаграмм:");
            for (int i = 0; i < a.Length - 1; i++)
                for (int j = i + 1; j < a.Length; j++)
                    if (key(a[i]) == key(a[j]))
                    {
                        Console.WriteLine($"  ({i}, {j}): {a[i]} — {a[j]}");
                        cnt++;
                    }
            Console.WriteLine($"Всего пар: {cnt}");
        }
        public static void Lab09Task15()
        {
            Console.WriteLine("Введите текст (по одному пробелу):");
            string s = Console.ReadLine()!;
            string[] w = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (w.Length == 0) return;
            string last = w[w.Length - 1];
            Console.Write("Палиндромы, отличные от последнего: ");
            bool ok = false;
            foreach (string x in w)
            {
                if (x == last) continue;
                bool pal = true;
                for (int l = 0, r = x.Length - 1; l < r; l++, r--)
                    if (x[l] != x[r]) { pal = false; break; }
                if (pal) { Console.Write(x + " "); ok = true; }
            }
            if (!ok) Console.Write("нет");
            Console.WriteLine();
        }
        public static void Lab09Task16()
        {
            Console.WriteLine("Введите текст (по одному пробелу):");
            string s = Console.ReadLine()!;
            string[] w = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int min = w[0].Length;
            foreach (string x in w) if (x.Length < min) min = x.Length;
            Console.Write("Общие символы на тех же позициях: ");
            bool ok = false;
            for (int p = 0; p < min; p++)
            {
                char c = w[0][p];
                bool same = true;
                foreach (string x in w) if (x[p] != c) { same = false; break; }
                if (same) { Console.Write(c + " "); ok = true; }
            }
            if (!ok) Console.Write("нет");
            Console.WriteLine();
        }
        public static void Lab09Task17()
        {
            Console.WriteLine("Введите строку из заглавных латинских:");
            string s = Console.ReadLine()!;
            string res = "";
            int i = 0;
            while (i < s.Length)
            {
                char c = s[i];
                int cnt = 0;
                while (i < s.Length && s[i] == c) { cnt++; i++; }
                res += c.ToString() + cnt;
            }
            Console.WriteLine($"RLE: {res}");
        }
    }
}