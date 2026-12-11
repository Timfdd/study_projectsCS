using System;
namespace Lab10
{
    public static class Lab10Tasks
    {
        public static void Lab10Task01()
        {
            int sum(int a, int b) => a + b;
            Console.Write("a = "); int a = int.Parse(Console.ReadLine()!);
            Console.Write("b = "); int b = int.Parse(Console.ReadLine()!);
            Console.WriteLine($"Сумма = {sum(a, b)}");
        }
        public static void Lab10Task02()
        {
            bool iseven(int n) => n % 2 == 0;
            Console.Write("n = "); int n = int.Parse(Console.ReadLine()!);
            Console.WriteLine(iseven(n) ? "Чётное" : "Нечётное");
        }
        public static void Lab10Task03()
        {
            string concat(params string[] parts) => string.Concat(parts);
            Console.WriteLine("Введите строки (пустая строка — конец):");
            string[] p = new string[100];
            int cnt = 0;
            while (true)
            {
                string s = Console.ReadLine()!;
                if (s == "") break;
                p[cnt++] = s;
            }
            Console.WriteLine($"Сцепление: {concat(p)}");
        }
        public static void Lab10Task04()
        {
            void swap(ref int a, ref int b) { int t = a; a = b; b = t; }
            Console.Write("a = "); int a = int.Parse(Console.ReadLine()!);
            Console.Write("b = "); int b = int.Parse(Console.ReadLine()!);
            swap(ref a, ref b);
            Console.WriteLine($"После обмена: a = {a}, b = {b}");
        }
        public static void Lab10Task05()
        {
            int divmod(int a, int b, out int rem) { rem = a % b; return a / b; }
            Console.Write("a = "); int a = int.Parse(Console.ReadLine()!);
            Console.Write("b = "); int b = int.Parse(Console.ReadLine()!);
            int rem;
            int q = divmod(a, b, out rem);
            Console.WriteLine($"Частное = {q}, остаток = {rem}");
        }
        public static void Lab10Task06()
        {
            int sumany(params int[] nums) { int s = 0; foreach (int x in nums) s += x; return s; }
            Console.WriteLine("Введите числа (пустая строка — конец):");
            int[] nums = new int[100];
            int cnt = 0;
            while (true)
            {
                string s = Console.ReadLine()!;
                if (s == "") break;
                nums[cnt++] = int.Parse(s);
            }
            Console.WriteLine($"Сумма = {sumany(nums)}");
        }
        public static void Lab10Task07()
        {
            double calc(double a, double b, char op)
            {
                if (op == '+') return a + b;
                if (op == '-') return a - b;
                if (op == '*') return a * b;
                if (op == '/') return b == 0 ? double.NaN : a / b;
                return double.NaN;
            }
            Console.Write("a = "); double a = double.Parse(Console.ReadLine()!);
            Console.Write("b = "); double b = double.Parse(Console.ReadLine()!);
            Console.Write("Оператор (+ - * /): "); char op = Console.ReadLine()![0];
            double res = calc(a, b, op);
            Console.WriteLine(double.IsNaN(res) ? "Недопустимая операция" : $"Результат = {res}");
        }
        public static void Lab10Task08()
        {
            long factiter(int n) { long r = 1; for (int i = 2; i <= n; i++) r *= i; return r; }
            long factrec(int n) => n <= 1 ? 1 : n * factrec(n - 1);
            Console.Write("n = "); int n = int.Parse(Console.ReadLine()!);
            Console.WriteLine($"Факториал итеративно = {factiter(n)}");
            Console.WriteLine($"Факториал рекурсивно = {factrec(n)}");
        }
        public static void Lab10Task09()
        {
            int vowels(string s)
            {
                string gl = "аеёиоуыэюяaeiouyАЕЁИОУЫЭЮЯAEIOUY";
                int cnt = 0;
                foreach (char c in s) if (gl.Contains(c)) cnt++;
                return cnt;
            }
            Console.WriteLine("Введите строку:");
            string s = Console.ReadLine()!;
            Console.WriteLine($"Гласных = {vowels(s)}");
        }
        public static void Lab10Task10()
        {
            int indexofsub(string s, string sub)
            {
                if (sub.Length == 0) return 0;
                for (int i = 0; i <= s.Length - sub.Length; i++)
                {
                    bool ok = true;
                    for (int j = 0; j < sub.Length; j++) if (s[i + j] != sub[j]) { ok = false; break; }
                    if (ok) return i;
                }
                return -1;
            }
            Console.WriteLine("Введите строку:");
            string s = Console.ReadLine()!;
            Console.Write("Подстрока: "); string sub = Console.ReadLine()!;
            Console.WriteLine($"Индекс первого вхождения = {indexofsub(s, sub)}");
        }
        public static void Lab10Task11()
        {
            string reversewords(string s)
            {
                string[] w = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                Array.Reverse(w);
                return string.Join(" ", w);
            }
            Console.WriteLine("Введите предложение:");
            string s = Console.ReadLine()!;
            Console.WriteLine($"Перевёрнутые слова: {reversewords(s)}");
        }
        public static void Lab10Task12()
        {
            long fibiter(int n)
            {
                if (n <= 2) return 1;
                long a = 1, b = 1;
                for (int i = 3; i <= n; i++) { long c = a + b; a = b; b = c; }
                return b;
            }
            long fibrec(int n) => n <= 2 ? 1 : fibrec(n - 1) + fibrec(n - 2);
            Console.Write("n = "); int n = int.Parse(Console.ReadLine()!);
            Console.WriteLine($"Фибоначчи итеративно = {fibiter(n)}");
            Console.WriteLine($"Фибоначчи рекурсивно = {fibrec(n)}");
        }
        public static void Lab10Task13()
        {
            int[] distinct(int[] a)
            {
                int[] res = new int[a.Length];
                int cnt = 0;
                foreach (int x in a)
                {
                    bool was = false;
                    for (int i = 0; i < cnt; i++) if (res[i] == x) { was = true; break; }
                    if (!was) res[cnt++] = x;
                }
                int[] outp = new int[cnt];
                for (int i = 0; i < cnt; i++) outp[i] = res[i];
                return outp;
            }
            Console.Write("n = "); int n = int.Parse(Console.ReadLine()!);
            int[] a = new int[n];
            Console.WriteLine("Введите элементы:");
            for (int i = 0; i < n; i++) a[i] = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Без повторов: " + string.Join(" ", distinct(a)));
        }
        public static void Lab10Task14()
        {
            string prefix(string[] arr)
            {
                if (arr.Length == 0) return "";
                string pref = arr[0];
                foreach (string s in arr)
                    while (!s.StartsWith(pref)) pref = pref.Substring(0, pref.Length - 1);
                return pref;
            }
            Console.Write("n = "); int n = int.Parse(Console.ReadLine()!);
            string[] a = new string[n];
            Console.WriteLine("Введите строки:");
            for (int i = 0; i < n; i++) a[i] = Console.ReadLine()!;
            Console.WriteLine($"Общий префикс: \"{prefix(a)}\"");
        }
        public static void Lab10Task15()
        {
            bool anagram(string a, string b)
            {
                char[] ca = a.ToCharArray(); Array.Sort(ca);
                char[] cb = b.ToCharArray(); Array.Sort(cb);
                return new string(ca) == new string(cb);
            }
            Console.Write("Строка 1: "); string a = Console.ReadLine()!;
            Console.Write("Строка 2: "); string b = Console.ReadLine()!;
            Console.WriteLine(anagram(a, b) ? "Анаграммы" : "Не анаграммы");
        }
        public static void Lab10Task16()
        {
            int digitsum(int n) => n == 0 ? 0 : digitsum(n / 10) + n % 10;
            Console.Write("n = "); int n = int.Parse(Console.ReadLine()!);
            Console.WriteLine($"Сумма цифр (рекурсия) = {digitsum(Math.Abs(n))}");
        }
    }
}