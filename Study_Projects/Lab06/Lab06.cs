using System;
namespace Lab06
{
    public static class Lab06Tasks
    {
        public static void Lab06Task01()
        {
            Console.Write("Размерность квадратной матрицы: N = ");
            int n = int.Parse(Console.ReadLine()!);
            int[,] a = new int[n, n];
            int[,] b = new int[n, n];

            Console.WriteLine("Введите матрицу A по строкам:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"A[{i},{j}] = ");
                    a[i, j] = int.Parse(Console.ReadLine()!);
                }
            Console.WriteLine("Введите матрицу B по строкам:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"B[{i},{j}] = ");
                    b[i, j] = int.Parse(Console.ReadLine()!);
                }

            int[,] c = new int[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    int s = 0;
                    for (int k = 0; k < n; k++) s += a[i, k] * b[k, j];
                    c[i, j] = s;
                }

            Console.WriteLine("Произведение A * B = С:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++) Console.Write($"{c[i, j]}\t");
                Console.WriteLine();
            }
        }
        public static void Lab06Task02()
        {
            Console.Write("Количество строк матрицы: n = ");
            int n = int.Parse(Console.ReadLine()!);
            Console.Write("Количество столбцов матрицы: m = ");
            int m = int.Parse(Console.ReadLine()!);
            double[,] a = new double[n, m];
            Console.WriteLine("Введите матрицу по строкам:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                {
                    Console.Write($"a[{i},{j}] = ");
                    a[i, j] = double.Parse(Console.ReadLine()!);
                }

            int imax = 0, jmax = 0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    if (a[i, j] > a[imax, jmax]) { imax = i; jmax = j; }

            for (int i = 0; i < n; i++)
            {
                if (i == imax) continue;
                for (int j = 0; j < m; j++) a[i, j] -= a[imax, j];
            }

            Console.WriteLine($"Строка с наибольшим элементом: {imax} (a[{imax},{jmax}] = {a[imax, jmax]})");
            Console.WriteLine("Полученная матрица:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++) Console.Write($"{a[i, j]}\t");
                Console.WriteLine();
            }
        }
        public static void Lab06Task03()
        {
            Console.Write("Количество строк матрицы: n = ");
            int n = int.Parse(Console.ReadLine()!);
            Console.Write("Количество столбцов матрицы: m = ");
            int m = int.Parse(Console.ReadLine()!);
            double[,] a = new double[n, m];
            Console.WriteLine("Введите матрицу по строкам:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                {
                    Console.Write($"a[{i},{j}] = ");
                    a[i, j] = double.Parse(Console.ReadLine()!);
                }

            Console.Write("Столбцы с возрастающей последовательностью: ");
            bool found = false;
            for (int j = 0; j < m; j++)
            {
                bool ok = true;
                for (int i = 1; i < n && ok; i++)
                    if (a[i, j] <= a[i - 1, j]) ok = false;
                if (ok) { Console.Write($"{j} "); found = true; }
            }
            if (!found) Console.Write("нет");
            Console.WriteLine();
        }
        public static void Lab06Task04()
        {
            Console.Write("Размерность квадратной матрицы: n = ");
            int n = int.Parse(Console.ReadLine()!);
            double[,] a = new double[n, n];
            Console.WriteLine("Введите квадратную матрицу по строкам:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"a[{i},{j}] = ");
                    a[i, j] = double.Parse(Console.ReadLine()!);
                }

            int cnt = n * (n - 1) / 2;
            double[] b = new double[cnt];
            int k = 0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < i; j++)
                    b[k++] = a[i, j];

            Console.Write("Последовательность b: ");
            for (int i = 0; i < cnt; i++) Console.Write($"{b[i]} ");
            Console.WriteLine();

            if (cnt < 3)
            {
                Console.WriteLine("Под диагональю меньше трёх элементов");
                return;
            }

            for (int p = 0; p < cnt - 1; p++)
                for (int q = 0; q < cnt - 1 - p; q++)
                    if (b[q] > b[q + 1])
                    {
                        double t = b[q]; b[q] = b[q + 1]; b[q + 1] = t;
                    }

            Console.WriteLine($"Три наименьших: {b[0]}, {b[1]}, {b[2]}");
        }
        public static void Lab06Task05()
        {
            Console.Write("Размерность квадратной матрицы: n = ");
            int n = int.Parse(Console.ReadLine()!);
            int[,] a = new int[n, n];
            Console.WriteLine("Введите квадратную матрицу по строкам:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"a[{i},{j}] = ");
                    a[i, j] = int.Parse(Console.ReadLine()!);
                }

            int ci = n / 2, cj = n / 2;
            int[] di = { 0, 1, 0, -1 };
            int[] dj = { 1, 0, -1, 0 };
            bool[,] vis = new bool[n, n];
            int dir = 0, count = 0;

            Console.Write("Обход по спирали из центра: ");
            while (count < n * n)
            {
                Console.Write($"{a[ci, cj]} ");
                vis[ci, cj] = true;
                count++;
                if (count == n * n) break;
                int turns = 0;
                while (turns < 4)
                {
                    int ni = ci + di[dir];
                    int nj = cj + dj[dir];
                    if (ni >= 0 && ni < n && nj >= 0 && nj < n && !vis[ni, nj])
                    {
                        ci = ni; cj = nj;
                        break;
                    }
                    dir = (dir + 1) % 4;
                    turns++;
                }
            };
        }
        public static void Lab06Task06()
        {
            Console.Write("Размерность квадратной матрицы: n = ");
            int n = int.Parse(Console.ReadLine()!);
            Console.Write("Сторона квадрата: k = ");
            int k = int.Parse(Console.ReadLine()!);
            if (k <= 0 || n % k != 0)
            {
                Console.WriteLine("n должно делиться на k");
                return;
            }

            int t = n / k;
            int count = 0;
            Console.Write("Пересекаемые квадраты: ");
            for (int p = 0; p < t; p++)
                for (int q = 0; q < t; q++)
                {
                    double lo = p * k > q * k ? p * k : q * k;
                    double hi = (p + 1) * k < (q + 1) * k ? (p + 1) * k : (q + 1) * k;
                    if (hi > lo)
                    {
                        count++;
                        Console.Write($"({p},{q})");
                    }
                }
            Console.WriteLine($"\nЧисло квадратов, пересекаемых главной диагональю: {count}");
        }
    }
}