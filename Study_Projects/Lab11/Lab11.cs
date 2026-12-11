using System;
namespace Lab11
{
    public static class Lab11Tasks
    {
        public static void Lab11Task01()
        {
            long fact(int n) => n <= 1 ? 1 : n * fact(n - 1);
            int n;
            while (true)
            {
                Console.Write("n = ");
                n = int.Parse(Console.ReadLine()!);
                if (n >= 0) break;
                Console.WriteLine("Ошибка: n не может быть отрицательным, повторите ввод");
            }
            Console.WriteLine($"{n}! = {fact(n)}");
        }
        public static void Lab11Task02()
        {
            long fib(int n) => n <= 1 ? 0 : n == 2 ? 1 : fib(n - 1) + fib(n - 2);
            Console.Write("n = "); int n = int.Parse(Console.ReadLine()!);
            Console.WriteLine($"f({n}) = {fib(n)}");
        }
        public static void Lab11Task03()
        {
            string revstr(string s) => s.Length <= 1 ? s : revstr(s.Substring(1)) + s[0];
            Console.WriteLine("Введите строку:");
            string s = Console.ReadLine()!;
            Console.WriteLine($"Перевёрнутая: {revstr(s)}");
        }
        public static void Lab11Task04()
        {
            int ways(int[] coins, int i, int sum)
            {
                if (sum == 0) return 1;
                if (i == coins.Length || sum < 0) return 0;
                return ways(coins, i, sum - coins[i]) + ways(coins, i + 1, sum);
            }
            Console.Write("k — количество номиналов, k = ");
            int k = int.Parse(Console.ReadLine()!);
            int[] coins = new int[k];
            Console.WriteLine("Введите номиналы:");
            for (int i = 0; i < k; i++) coins[i] = int.Parse(Console.ReadLine()!);
            Console.Write("S = ");
            int s = int.Parse(Console.ReadLine()!);
            Console.WriteLine($"Способов набрать сумму: {ways(coins, 0, s)}");
        }
        public static void Lab11Task05()
        {
            int dsum(int n) => n == 0 ? 0 : dsum(n / 10) + n % 10;
            Console.Write("n = "); int n = int.Parse(Console.ReadLine()!);
            Console.WriteLine($"Сумма цифр = {dsum(Math.Abs(n))}");
        }
        public static void Lab11Task06()
        {
            string tobin(int n) => n < 2 ? n.ToString() : tobin(n / 2) + (n % 2).ToString();
            Console.Write("n = "); int n = int.Parse(Console.ReadLine()!);
            Console.WriteLine($"Двоичная запись: {tobin(Math.Abs(n))}");
        }
        public static void Lab11Task07()
        {
            int gcd(int a, int b) => b == 0 ? a : gcd(b, a % b);
            Console.Write("a = "); int a = int.Parse(Console.ReadLine()!);
            Console.Write("b = "); int b = int.Parse(Console.ReadLine()!);
            Console.WriteLine($"НОД = {gcd(Math.Abs(a), Math.Abs(b))}");
        }
        public static void Lab11Task08()
        {
            int bsearch(int[] a, int l, int r, int x)
            {
                if (l > r) return -1;
                int m = (l + r) / 2;
                if (a[m] == x) return m;
                if (a[m] < x) return bsearch(a, m + 1, r, x);
                return bsearch(a, l, m - 1, x);
            }
            Console.Write("n = "); int n = int.Parse(Console.ReadLine()!);
            int[] a = new int[n];
            Console.WriteLine("Введите отсортированный массив:");
            for (int i = 0; i < n; i++) a[i] = int.Parse(Console.ReadLine()!);
            Console.Write("x = "); int x = int.Parse(Console.ReadLine()!);
            Console.WriteLine($"Индекс x = {bsearch(a, 0, n - 1, x)}");
        }
        public static void Lab11Task09()
        {
            int[][] subsets(int[] a, int i)
            {
                if (i == a.Length) return new int[][] { new int[0] };
                int[][] rest = subsets(a, i + 1);
                int[][] res = new int[rest.Length * 2][];
                for (int k = 0; k < rest.Length; k++)
                {
                    res[k] = rest[k];
                    res[rest.Length + k] = new int[rest[k].Length + 1];
                    res[rest.Length + k][0] = a[i];
                    for (int q = 0; q < rest[k].Length; q++) res[rest.Length + k][q + 1] = rest[k][q];
                }
                return res;
            }
            Console.Write("n = "); int n = int.Parse(Console.ReadLine()!);
            int[] a = new int[n];
            Console.WriteLine("Введите массив:");
            for (int i = 0; i < n; i++) a[i] = int.Parse(Console.ReadLine()!);
            int[][] sub = subsets(a, 0);
            Console.WriteLine($"Подмножеств: {sub.Length}");
            for (int i = 0; i < sub.Length; i++)
                Console.WriteLine("{" + string.Join(" ", sub[i]) + "}");
        }
    }
}