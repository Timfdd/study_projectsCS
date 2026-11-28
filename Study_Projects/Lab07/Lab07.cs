using System;
namespace Lab07
{
    public static class Lab07Tasks
    {
        static int[][] readjag(string name)
        {
            Console.WriteLine(name);
            Console.Write("n = ");
            int n = int.Parse(Console.ReadLine()!);
            int[][] a = new int[n][];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"  строка {i}: количество элементов = ");
                int m = int.Parse(Console.ReadLine()!);
                a[i] = new int[m];
                for (int j = 0; j < m; j++)
                {
                    Console.Write($"    a[{i}][{j}] = ");
                    a[i][j] = int.Parse(Console.ReadLine()!);
                }
            }
            return a;
        }

        static void printjag(int[][] a, string name)
        {
            Console.WriteLine(name);
            for (int i = 0; i < a.Length; i++)
            {
                Console.Write($"  строка {i}: ");
                for (int j = 0; j < a[i].Length; j++) Console.Write($"{a[i][j]} ");
                Console.WriteLine();
            }
        }

        public static void Lab07Task01()
        {
            int[][] a = readjag("Введите зубчатый массив:");
            for (int i = 0; i < a.Length; i++)
            {
                int sum = 0;
                for (int j = 0; j < a[i].Length; j++) sum += a[i][j];
                Console.WriteLine($"Сумма строки {i} = {sum}");
            }
        }
        public static void Lab07Task02()
        {
            int[][] a = readjag("Введите зубчатый массив:");
            int num = -1, len = -1;
            for (int i = 0; i < a.Length; i++)
            {
                bool ok = false;
                for (int j = 0; j < a[i].Length; j++) if (a[i][j] > 0) { ok = true; break; }
                if (ok && a[i].Length > len) { len = a[i].Length; num = i; }
            }
            Console.WriteLine(num >= 0 ? $"Номер строки: {num}" : "Таких строк нет");
        }
        public static void Lab07Task03()
        {
            int[][] a = readjag("Введите зубчатый массив:");
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i].Length == 0) { Console.WriteLine($"строка {i}: EMPTY"); continue; }
                int max = a[i][0];
                for (int j = 1; j < a[i].Length; j++) if (a[i][j] > max) max = a[i][j];
                Console.WriteLine($"строка {i}: макс = {max}");
            }
        }
        public static void Lab07Task04()
        {
            int[][] a = readjag("Введите зубчатый массив:");
            for (int i = 0; i < a.Length; i++)
                for (int l = 0, r = a[i].Length - 1; l < r; l++, r--)
                {
                    int t = a[i][l]; a[i][l] = a[i][r]; a[i][r] = t;
                }
            printjag(a, "Результат:");
        }
        public static void Lab07Task05()
        {
            Console.Write("n = ");
            int n = int.Parse(Console.ReadLine()!);
            int[][] a = new int[n][];
            for (int i = 0; i < n; i++)
            {
                a[i] = new int[i + 1];
                for (int j = 0; j <= i; j++) a[i][j] = i + j;
            }
            printjag(a, "Результат:");
        }
        public static void Lab07Task06()
        {
            int[][] a = readjag("Введите зубчатый массив:");
            Console.Write("k = ");
            int k = int.Parse(Console.ReadLine()!);
            bool ok = false;
            for (int i = 0; i < a.Length; i++)
                if (k >= 0 && k < a[i].Length)
                {
                    Console.WriteLine($"строка {i}: a[{i}][{k}] = {a[i][k]}");
                    ok = true;
                }
            if (!ok) Console.WriteLine("Элемента с таким индексом нет");
        }
        public static void Lab07Task07()
        {
            int[][] a = readjag("Введите зубчатый массив:");
            int num = -1;
            double max = double.MinValue;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i].Length == 0) continue;
                double sum = 0;
                for (int j = 0; j < a[i].Length; j++) sum += a[i][j];
                double avg = sum / a[i].Length;
                if (avg > max) { max = avg; num = i; }
            }
            Console.WriteLine(num >= 0 ? $"Строка {num}, среднее {max}" : "-1");
        }
        public static void Lab07Task08()
        {
            int[][] a = readjag("Введите зубчатый массив:");
            int[] mx = new int[a.Length];
            int all = 0;
            for (int i = 0; i < a.Length; i++)
            {
                for (int j = 0; j < a[i].Length; j++)
                {
                    int cnt = 0;
                    for (int p = 0; p < a[i].Length; p++) if (a[i][p] == a[i][j]) cnt++;
                    if (cnt > mx[i]) mx[i] = cnt;
                }
                if (mx[i] > all) all = mx[i];
            }
            if (all == 0) { Console.WriteLine("Все строки пустые"); return; }
            int num = -1;
            for (int i = 0; i < a.Length; i++) if (mx[i] == all) num = i;
            Console.WriteLine($"Номер строки: {num}");
        }
        public static void Lab07Task09()
        {
            int[][] a = readjag("Введите массив a:");
            int[][] b = readjag("Введите массив b:");
            int[][] c = new int[a.Length + b.Length][];
            int p = 0, i = 0, j = 0;
            while (i < a.Length && j < b.Length)
            {
                c[p++] = a[i++];
                c[p++] = b[j++];
            }
            while (i < a.Length) c[p++] = a[i++];
            while (j < b.Length) c[p++] = b[j++];
            printjag(c, "Результат:");
        }
    }
}