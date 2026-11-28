using System;
namespace Lab08
{
    public static class Lab08Tasks
    {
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

        public static void Lab08Task01()
        {
            Console.WriteLine("Введите строку:");
            string s = Console.ReadLine()!;
            int cnt = 0;
            foreach (char c in s) if (c == 't') cnt++;
            Console.WriteLine($"Количество 't': {cnt}");
        }
        public static void Lab08Task02()
        {
            Console.WriteLine("Введите строку с '(' и ')':");
            string s = Console.ReadLine()!;
            int l = s.IndexOf('('), r = s.IndexOf(')');
            if (l < 0 || r < 0) { Console.WriteLine("Пара скобок не найдена"); return; }
            int a = Math.Min(l, r) + 1, b = Math.Max(l, r);
            Console.WriteLine($"Внутри скобок: {s.Substring(a, b - a)}");
        }
        public static void Lab08Task03()
        {
            Console.WriteLine("Введите строку:");
            string s = Console.ReadLine()!;
            string[] w = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Console.Write("Слова на 'x': ");
            bool ok = false;
            foreach (string x in w) if (x.EndsWith("x")) { Console.Write(x + " "); ok = true; }
            if (!ok) Console.Write("нет");
            Console.WriteLine();
        }
        public static void Lab08Task04()
        {
            Console.WriteLine("Введите строку:");
            string s = Console.ReadLine()!;
            string[] w = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Console.Write("Начинаются на 'a': ");
            foreach (string x in w) if (x.StartsWith("a")) Console.Write(x + " ");
            Console.WriteLine();
            Console.Write("Оканчиваются на 'y': ");
            foreach (string x in w) if (x.EndsWith("y")) Console.Write(x + " ");
            Console.WriteLine();
        }
        public static void Lab08Task05()
        {
            Console.WriteLine("Введите строку:");
            string s = Console.ReadLine()!;
            int max = 0, cur = 0;
            foreach (char c in s)
            {
                if (c == 'n') { cur++; if (cur > max) max = cur; }
                else cur = 0;
            }
            Console.WriteLine($"Серия 'n': {max}");
            Console.WriteLine($"После замены: {s.Replace('!', '.')}");
        }
        public static void Lab08Task06()
        {
            Console.WriteLine("Введите текст:");
            string s = Console.ReadLine()!;
            Console.Write("Слово: ");
            string t = Console.ReadLine()!;
            int cnt = 0;
            foreach (string x in s.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                if (x == t) cnt++;
            Console.WriteLine($"Встреч раз: {cnt}");
        }
        public static void Lab08Task07()
        {
            Console.WriteLine("Введите 20 символов:");
            string s = Console.ReadLine()!;
            Console.Write("Строчные латинские: ");
            foreach (char c in s) if (c >= 'a' && c <= 'z') Console.Write(c);
            Console.WriteLine();
        }
        public static void Lab08Task08()
        {
            Console.WriteLine("Введите строку:");
            string s = Console.ReadLine()!;
            int ca = 0, cb = 0;
            foreach (char c in s) { if (c == 'a') ca++; if (c == 'b') cb++; }
            Console.WriteLine($"'a': {ca}, 'b': {cb}");
        }
        public static void Lab08Task09()
        {
            Console.WriteLine("Введите последовательность с 'у':");
            string s = Console.ReadLine()!;
            int i = s.IndexOf('у');
            Console.WriteLine(i >= 0 ? $"Номер 'у': {i + 1}" : "Символа 'у' нет");
        }
        public static void Lab08Task10()
        {
            Console.WriteLine("Введите текст из 100 литер:");
            string s = Console.ReadLine()!;
            bool[] ok = new bool[26];
            foreach (char c in s) if (c >= 'a' && c <= 'z') ok[c - 'a'] = true;
            Console.Write("Различные строчные по алфавиту: ");
            for (int i = 0; i < 26; i++) if (ok[i]) Console.Write((char)('a' + i) + " ");
            Console.WriteLine();
        }
        public static void Lab08Task11()
        {
            Console.WriteLine("Введите строку:");
            string s = Console.ReadLine()!;
            bool ok = true;
            for (int l = 0, r = s.Length - 1; l < r; l++, r--)
                if (s[l] != s[r]) { ok = false; break; }
            Console.WriteLine(ok ? "Симметрична" : "Не симметрична");
        }
        public static void Lab08Task12()
        {
            Console.WriteLine("Введите текст:");
            string s = Console.ReadLine()!;
            string res = "";
            for (int i = 0; i < s.Length; i++)
                if (s[i] == 'b' && i > 0 && s[i - 1] == 'c') continue;
                else res += s[i];
            Console.WriteLine($"Результат: {res}");
        }
        public static void Lab08Task13()
        {
            Console.WriteLine("Введите текст:");
            string s = Console.ReadLine()!;
            string gl = "аеёиоуыэюяaeiouyАЕЁИОУЫЭЮЯAEIOUY";
            Console.Write("Позиции гласных (с 1): ");
            for (int i = 0; i < s.Length; i++) if (gl.Contains(s[i])) Console.Write($"{i + 1} ");
            Console.WriteLine();
        }
        public static void Lab08Task14()
        {
            Console.WriteLine("Введите текст из 60 символов:");
            string s = Console.ReadLine()!;
            string res = "";
            foreach (char c in s)
            {
                if (char.IsLetter(c) && res.IndexOf(c) >= 0) continue;
                res += c;
            }
            Console.WriteLine($"Результат: {res}");
        }
        public static void Lab08Task15()
        {
            Console.WriteLine("Введите строку (слова, в конце точка):");
            string s = Console.ReadLine()!.TrimEnd('.');
            int cnt = 0;
            foreach (string x in s.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                if (x.Length % 2 == 0) cnt++;
            Console.WriteLine($"Слов чётной длины: {cnt}");
        }
        public static void Lab08Task16()
        {
            Console.WriteLine("Введите текст:");
            string s = Console.ReadLine()!;
            string[] w = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (w.Length < 2) { Console.WriteLine(s); return; }
            string t = w[0]; w[0] = w[w.Length - 1]; w[w.Length - 1] = t;
            Console.WriteLine($"Результат: {string.Join(" ", w)}");
        }
        public static void Lab08Task17()
        {
            Console.WriteLine("Введите последовательность (запятые, в конце точка):");
            string s = Console.ReadLine()!.TrimEnd('.');
            string[] w = s.Split(',');
            for (int i = 0; i < w.Length; i++) w[i] = w[i].Trim();
            Array.Reverse(w);
            Console.WriteLine($"Результат: {string.Join(", ", w)}.");
        }
        public static void Lab08Task18()
        {
            Console.WriteLine("Введите текст (цифры и буквы):");
            string s = Console.ReadLine()!;
            string hex = "0123456789abcdefABCDEF";
            bool b = s.Length > 0, d = s.Length > 0, h = s.Length > 0;
            foreach (char c in s)
            {
                if (c != '0' && c != '1') b = false;
                if (!char.IsDigit(c)) d = false;
                if (!hex.Contains(c)) h = false;
            }
            if (b) Console.WriteLine("Двоичная запись");
            else if (d) Console.WriteLine("Десятичная запись");
            else if (h) Console.WriteLine("Шестнадцатеричная запись");
            else Console.WriteLine("Не число в этих системах");
        }
        public static void Lab08Task19()
        {
            Console.WriteLine("Введите текст:");
            string s = Console.ReadLine()!;
            Console.Write("Слова-палиндромы: ");
            bool ok = false;
            foreach (string x in s.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                bool pal = true;
                for (int l = 0, r = x.Length - 1; l < r; l++, r--)
                    if (x[l] != x[r]) { pal = false; break; }
                if (pal) { Console.Write(x + " "); ok = true; }
            }
            if (!ok) Console.Write("нет");
            Console.WriteLine();
        }
        public static void Lab08Task20()
        {
            Console.WriteLine("Введите текст:");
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
        public static void Lab08Task21()
        {
            Console.WriteLine("Введите последовательность (запятые, в конце точка):");
            string s = Console.ReadLine()!.TrimEnd('.');
            string[] w = s.Split(',');
            for (int i = 0; i < w.Length; i++) w[i] = w[i].Trim();
            Console.Write("Слова с одинаковыми соседями: ");
            bool ok = false;
            for (int i = 1; i < w.Length - 1; i++)
                if (w[i - 1] == w[i + 1]) { Console.Write(w[i] + " "); ok = true; }
            if (!ok) Console.Write("нет");
            Console.WriteLine();
        }
    }
}