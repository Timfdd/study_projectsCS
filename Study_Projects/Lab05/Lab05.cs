using System;
namespace Lab05
{
    public static class Lab05Tasks
    {
        public static void Lab05Task01()
        {
            Console.Write("Введите число n = ");
            int n = int.Parse(Console.ReadLine()!);
            int[] X = new int[n];
            Console.WriteLine("Введите элементы массива:");
            for (int i = 0; i < n; i++) X[i] = int.Parse(Console.ReadLine()!);

            Console.Write("Введите число m = ");
            int m = int.Parse(Console.ReadLine()!);

            int countY = 0;
            for (int i = 0; i < n; i++)
            {
                int mod = X[i] < 0 ? -X[i] : X[i];
                if (mod > m) countY++;
            }
            int[] Y = new int[countY];
            int k = 0;
            for (int i = 0; i < n; i++)
            {
                int mod = X[i] < 0 ? -X[i] : X[i];
                if (mod > m) { Y[k] = X[i]; k++; }
            }
            Console.WriteLine("\nЧисло m = " + m);
            Console.Write("Массив X: ");
            for (int i = 0; i < n; i++) Console.Write(X[i] + " ");
            Console.WriteLine();
            Console.Write("Массив Y: ");
            for (int i = 0; i < countY; i++) Console.Write(Y[i] + " ");
        }
        public static void Lab05Task02()
        {
            Console.WriteLine("Введите элементы массива: ");
            int[] a = new int[15];
            for (int i = 0; i < 15; i++) a[i] = int.Parse(Console.ReadLine()!);

            int countmin = 0, current = 0, maxmin = 0;
            for (int i = 0; i < 15; i++)
            {
                if (a[i] < 0)
                {
                    countmin++;
                    current++;
                    if (current > maxmin) maxmin = current;
                }
                else current = 0;
            }
            Console.WriteLine($"Кол-во отрицательных чисел = {countmin}\nМакс число подряд отрицательных чисел = {maxmin}");
        }
        public static void Lab05Task03()
        {
            int[] a = new int[15];
            Console.WriteLine("Введите 15 целых чисел:");
            for (int i = 0; i < 15; i++) a[i] = int.Parse(Console.ReadLine()!);

            int max = a[0], count = 0;
            for (int i = 0; i < 15; i++)
            {
                if (a[i] > max) { max = a[i]; count = 1; }
                else if (a[i] == max) count++;
            }
            Console.WriteLine("Максимум = " + max + ", встречается " + count + " раз");
        }
        public static void Lab05Task04()
        {
            Console.Write("Введите кол-во элементов массива цен товаров: ");
            int n = int.Parse(Console.ReadLine()!);
            double[] m = new double[n];
            Console.WriteLine("Введите цены товаров:");
            for (int i = 0; i < n; i++) m[i] = double.Parse(Console.ReadLine()!);

            Console.Write("Введите значение x = ");
            double x = double.Parse(Console.ReadLine()!);

            for (int i = 0; i < n; i++)
            {
                m[i] = m[i] < x ? Math.Round((m[i] * 0.97), 2) : Math.Round((m[i] * 0.95), 2);
            }
            double min = m[0], max = m[0];
            for (int i = 0; i < n; i++)
            {
                if (m[i] < min) min = m[i];
                if (m[i] > max) max = m[i];
            }
            Console.WriteLine("Массив с новыми ценами:");
            for (int i = 0; i < n; i++) Console.Write(m[i] + " ");
            Console.WriteLine();
            Console.WriteLine($"Максимвльное: {max}, минимальное {min}");
        }
        public static void Lab05Task05()
        {
            Console.Write("Введите кол-во элементов массива: n = ");
            int n = int.Parse(Console.ReadLine()!);
            int[] a = new int[n];
            Console.WriteLine("Введите элементы массива:");
            for (int i = 0; i < n; i++) a[i] = int.Parse(Console.ReadLine()!);

            int max = a[0];
            for (int i = 0; i < n; i++)
            {
                if (a[i] > max) max = a[i];
            }
            Console.WriteLine("\nМаксимальный элемент = " + max);
            Console.WriteLine("В обратном порядке: ");
            for (int i = n - 1; i >= 0; i--) Console.Write(a[i] + " ");
        }
        public static void Lab05Task06()
        {
            Console.Write("Введите кол-во элементов массива: n = ");
            int n = int.Parse(Console.ReadLine()!);
            int[] d = new int[n];
            Console.WriteLine("Введите элементы массива D:");
            for (int i = 0; i < n; i++) d[i] = int.Parse(Console.ReadLine()!);

            int sum = 0;
            for (int i = 1; i < n; i += 2) sum += d[i];

            Console.Write("D: ");
            for (int i = 0; i < n; i++) Console.Write(d[i] + " ");
            Console.WriteLine();
            Console.WriteLine($"Сумма элементов с нечётными индексами = {sum}");
        }
        public static void Lab05Task07()
        {
            Console.Write("Введите кол-во элементов массива: n = ");
            int n = int.Parse(Console.ReadLine()!);
            int[] a = new int[n];
            Console.WriteLine("Введите элементы массива:");
            for (int i = 0; i < n; i++) a[i] = int.Parse(Console.ReadLine()!);

            bool found = false;
            for (int i = 0; i < n; i++)
            {
                bool wasbefore = false;
                for (int j = 0; j < i; j++)
                    if (a[j] == a[i]) { wasbefore = true; break; }
                if (wasbefore) continue;

                bool hasafter = false;
                for (int j = i + 1; j < n; j++)
                    if (a[j] == a[i]) { hasafter = true; break; }

                if (hasafter)
                {
                    if (!found) { Console.Write("Повторяющиеся элементы: "); found = true; }
                    Console.Write(a[i] + " ");
                }
            }
            if (!found) Console.WriteLine("Повторяющихся элементов нет");
        }
        public static void Lab05Task08()
        {
            int[,] a = new int[3, 4];
            Console.WriteLine("Введите 3 строки по 4 элемента (1 элемент в каждой строке командной строки):");
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 4; j++)
                    a[i, j] = int.Parse(Console.ReadLine()!);

            long prod = 1;
            bool haspos = false;
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 4; j++)
                    if (a[i, j] > 0) { prod *= a[i, j]; haspos = true; }

            if (haspos) Console.WriteLine($"Произведение положительных = {prod}");
            else Console.WriteLine("Положительных элементов нет");

            for (int i = 0; i < 3; i++)
            {
                int max = a[i, 0];
                for (int j = 1; j < 4; j++)
                    if (a[i, j] > max) max = a[i, j];
                Console.WriteLine($"Максимум в строке с индексом {i} = {max}");
            }
        }
        public static void Lab05Task09()
        {
            Console.Write("n из двумерного массива: ");
            int n = int.Parse(Console.ReadLine()!);
            Console.Write("m из двумерного массива: ");
            int m = int.Parse(Console.ReadLine()!);

            if (m < 2) { Console.WriteLine("Введите m >= 2"); return; }

            int[,] a = new int[n, m];
            Console.WriteLine("Введите элементы матрицы по строкам:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    a[i, j] = int.Parse(Console.ReadLine()!);

            Console.Write("Индекс строки с равномерно убывающей последовательностью: ");
            bool found = false;
            for (int i = 0; i < n; i++)
            {
                int d = a[i, 1] - a[i, 0];
                bool ok = d < 0;
                for (int j = 2; j < m && ok; j++)
                    if (a[i, j] - a[i, j - 1] != d) ok = false;
                if (ok) { Console.Write(i + " "); found = true; }
            }
            if (!found) Console.Write("нет таковых");
        }
        public static void Lab05Task10()
        {
            Console.Write("n из двумерного массива: ");
            int n = int.Parse(Console.ReadLine()!);
            Console.Write("m из двумерного массива: ");
            int m = int.Parse(Console.ReadLine()!);
            int[,] a = new int[n, m];
            Console.WriteLine("Введите элементы матрицы по строкам:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    a[i, j] = int.Parse(Console.ReadLine()!);

            bool foundpair = false;
            for (int r1 = 0; r1 < n - 1; r1++)
                for (int r2 = r1 + 1; r2 < n; r2++)
                {
                    bool same = true;
                    for (int j = 0; j < m && same; j++)
                    {
                        int v = a[r1, j];
                        bool first = true;
                        for (int t = 0; t < j; t++)
                            if (a[r1, t] == v) { first = false; break; }
                        if (!first) continue;

                        int c1 = 0, c2 = 0;
                        for (int t = 0; t < m; t++)
                        {
                            if (a[r1, t] == v) c1++;
                            if (a[r2, t] == v) c2++;
                        }
                        if (c1 != c2) same = false;
                    }
                    if (same)
                    {
                        Console.WriteLine($"Пара строк с индексами: ({r1}, {r2})");
                        foundpair = true;
                    }
                }
            if (!foundpair) Console.WriteLine("Таких пар строк нет");
        }
        public static void Lab05Task11()
        {
            Console.Write("n из двумерного массива: ");
            int n = int.Parse(Console.ReadLine()!);
            Console.Write("m из двумерного массива: ");
            int m = int.Parse(Console.ReadLine()!);
            int[,] a = new int[n, m];

            Console.WriteLine("Введите матрицу по столбцам: сначала все строки столбца 0 сверху вниз, затем столбца 1 и т.д.");
            for (int j = 0; j < m; j++)
            {
                Console.WriteLine($"    Столбец {j}    ");
                for (int i = 0; i < n; i++)
                {
                    Console.Write($"  строка {i}:  ");
                    a[i, j] = int.Parse(Console.ReadLine()!);
                }
            }
            Console.WriteLine("\nВведённая матрица:");
            Console.Write("        ");
            for (int j = 0; j < m; j++) Console.Write("ст." + j + "\t");
            Console.WriteLine();
            for (int i = 0; i < n; i++)
            {
                Console.Write("стр." + i + ":  ");
                for (int j = 0; j < m; j++) Console.Write(a[i, j] + "\t");
                Console.WriteLine();
            }
            Console.Write("Столбцы, где сумма больше произведения: ");
            bool found = false;
            for (int j = 0; j < m; j++)
            {
                long sum = 0, prod = 1;
                for (int i = 0; i < n; i++) { sum += a[i, j]; prod *= a[i, j]; }
                if (sum > prod) { Console.Write(j + " "); found = true; }
            }
            if (!found) Console.Write("нет");
        }
        public static void Lab05Task12()
        {
            Console.Write("значение n: ");
            int n = int.Parse(Console.ReadLine()!);
            int[,] a = new int[n, n];
            Console.WriteLine("Введите элементы матрицы по строкам:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    a[i, j] = int.Parse(Console.ReadLine()!);

            double sum = 0;
            int cnt = 0;
            for (int i = 0; i < n; i++)
                for (int j = i + 1; j < n; j++)
                {
                    sum += a[i, j];
                    cnt++;
                }

            if (cnt > 0) Console.WriteLine($"Среднее арифметическое выше главной диагонали = {(sum / cnt)}");
            else Console.WriteLine("Элементов выше диагонали нет");
        }
        public static void Lab05Task13()
        {
            Console.Write("n из двумерного массива: ");
            int n = int.Parse(Console.ReadLine()!);
            Console.Write("m из двумерного массива: ");
            int m = int.Parse(Console.ReadLine()!);
            int[,] a = new int[n, m];
            Console.WriteLine("Введите элементы матрицы по строкам:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    a[i, j] = int.Parse(Console.ReadLine()!);

            int[] rowmin = new int[n], rowmax = new int[n];
            int[] colmin = new int[m], colmax = new int[m];
            for (int i = 0; i < n; i++) { rowmin[i] = a[i, 0]; rowmax[i] = a[i, 0]; }
            for (int j = 0; j < m; j++) { colmin[j] = a[0, j]; colmax[j] = a[0, j]; }
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                {
                    if (a[i, j] < rowmin[i]) rowmin[i] = a[i, j];
                    if (a[i, j] > rowmax[i]) rowmax[i] = a[i, j];
                    if (a[i, j] < colmin[j]) colmin[j] = a[i, j];
                    if (a[i, j] > colmax[j]) colmax[j] = a[i, j];
                }

            bool found = false;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                {
                    bool saddle = (a[i, j] == rowmin[i] && a[i, j] == colmax[j]) || (a[i, j] == rowmax[i] && a[i, j] == colmin[j]);
                    if (saddle)
                    {
                        Console.WriteLine($"Седловая точка: значение {a[i, j]}, индекс строки {i}, индекс столбца {j}");
                        found = true;
                    }
                }
            if (!found) Console.WriteLine("Седловых точек нет");
        }
        public static void Lab05Task14()
        {
            Console.Write("n из двумерного массива: ");
            int n = int.Parse(Console.ReadLine()!);
            Console.Write("m из двумерного массива: ");
            int m = int.Parse(Console.ReadLine()!);
            int[,] a = new int[n, m];
            Console.WriteLine("Введите элементы матрицы по строкам:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    a[i, j] = int.Parse(Console.ReadLine()!);

            bool magic = (n == m);
            if (magic)
            {
                long s = 0;
                for (int j = 0; j < n; j++) s += a[0, j];
                for (int i = 1; i < n && magic; i++)
                {
                    long rs = 0;
                    for (int j = 0; j < n; j++) rs += a[i, j];
                    if (rs != s) magic = false;
                }
                for (int j = 0; j < n && magic; j++)
                {
                    long cs = 0;
                    for (int i = 0; i < n; i++) cs += a[i, j];
                    if (cs != s) magic = false;
                }
                if (magic)
                {
                    long d1 = 0, d2 = 0;
                    for (int i = 0; i < n; i++) { d1 += a[i, i]; d2 += a[i, n - 1 - i]; }
                    if (d1 != s || d2 != s) magic = false;
                }
            }
            Console.WriteLine(magic ? "Магический квадрат" : "Не магический квадрат");
        }
        public static void Lab05Task15()
        {
            Console.Write("n из двумерного массива: ");
            int n = int.Parse(Console.ReadLine()!);
            Console.Write("m из двумерного массива: ");
            int m = int.Parse(Console.ReadLine()!);
            int[,] a = new int[n, m];
            Console.WriteLine("Введите элементы матрицы по строкам:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    a[i, j] = int.Parse(Console.ReadLine()!);

            int imax = 0, jmax = 0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    if (a[i, j] > a[imax, jmax]) { imax = i; jmax = j; }

            for (int j = 0; j < m; j++)
            {
                int t = a[0, j];
                a[0, j] = a[imax, j];
                a[imax, j] = t;
            }
            for (int i = 0; i < n; i++)
            {
                int t = a[i, 0];
                a[i, 0] = a[i, jmax];
                a[i, jmax] = t;
            }

            Console.WriteLine("Полученная матрица:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++) Console.Write(a[i, j] + "\t");
                Console.WriteLine();
            }
        }
        public static void Lab05Task16()
        {
            Console.Write("n из двумерного массива: ");
            int n = int.Parse(Console.ReadLine()!);
            Console.Write("m из двумерного массива: ");
            int m = int.Parse(Console.ReadLine()!);
            int[,] a = new int[n, m];
            Console.WriteLine("Введите элементы матрицы по строкам:");
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    a[i, j] = int.Parse(Console.ReadLine()!);

            long[] key = new long[m];
            for (int j = 0; j < m; j++)
            {
                long sum = 0;
                bool has = false;
                int max = a[0, j];
                for (int i = 0; i < n; i++)
                {
                    if (a[i, j] % 2 == 0) { sum += a[i, j]; has = true; }
                    if (a[i, j] > max) max = a[i, j];
                }
                key[j] = has ? sum : max;
            }
            for (int p = 0; p < m - 1; p++)
            {
                int best = p;
                for (int q = p + 1; q < m; q++)
                    if (key[q] > key[best]) best = q;
                if (best != p)
                {
                    for (int i = 0; i < n; i++)
                    {
                        int t = a[i, p];
                        a[i, p] = a[i, best];
                        a[i, best] = t;
                    }
                    long tk = key[p];
                    key[p] = key[best];
                    key[best] = tk;
                }
            }
            Console.WriteLine("Матрица после сортировки столбцов:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++) Console.Write(a[i, j] + "\t");
                Console.WriteLine();
            }
            Console.Write("Ключи столбцов: ");
            for (int j = 0; j < m; j++) Console.Write(key[j] + " ");
        }
    }
}