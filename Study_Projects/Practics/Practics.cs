using System;
using System.Globalization;
using System.Numerics;
using System.Collections.Generic;
namespace Practics
{
    public class Practics00
    {
        public static void Practice01()
        {
            Console.Clear();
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
            Console.WriteLine();

            Console.WriteLine("Нажмите Enter для возврата в меню...");
            Console.ReadLine();
            Console.Clear();
        }
        public static void Practice02()
        {
            Console.Clear();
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
            Console.WriteLine();

            Console.WriteLine("Нажмите Enter для возврата в меню...");
            Console.ReadLine();
            Console.Clear();
        }
        public static void Practice03()
        {
            Console.Clear();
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
            Console.WriteLine();

            Console.WriteLine("Нажмите Enter для возврата в меню...");
            Console.ReadLine();
            Console.Clear();
        }
        public static void Practice04()
        {
            Console.Clear();
            Console.WriteLine("ВВОДИТЕ ДАННЫЕ ПО УСЛОВИЯМ ПРАКТИЧЕСКОГО ЗАДАНИЯ\n");

            long maxN = long.Parse(Console.ReadLine()!);
            long answer = 0, d = 1;

            while (d <= maxN)
            {
                answer += maxN / d;
                d = d * 2 + 1;
            }
            Console.WriteLine(answer);
            Console.WriteLine();

            Console.WriteLine("Нажмите Enter для возврата в меню...");
            Console.ReadLine();
            Console.Clear();
        }
        public static void Practice05()
        {
            Console.Clear();
            Console.WriteLine("ВВОДИТЕ ДАННЫЕ ПО УСЛОВИЯМ ПРАКТИЧЕСКОГО ЗАДАНИЯ\n");

            string[] p = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int x = int.Parse(p[0]), y = int.Parse(p[1]), l = int.Parse(p[2]);
            int c1 = int.Parse(p[3]), c2 = int.Parse(p[4]), c3 = int.Parse(p[5]);
            int c4 = int.Parse(p[6]), c5 = int.Parse(p[7]), c6 = int.Parse(p[8]);

            int per = 2 * (x + y);
            int side = x > y ? x : y;
            int u = l < per ? l : per;
            long best = long.MaxValue;
            for (int r = 0; r <= side && r <= u; r++)
                for (int d = 0; d <= u - r; d++)
                {
                    long sum = (long)r * c1 + (long)d * (c2 + c3)
                             + (long)(l - r - d) * (c2 + c6)
                             + (long)(per - r - d) * (c4 + c5);
                    if (sum < best) best = sum;
                }
            Console.WriteLine(best);
            Console.WriteLine();

            Console.WriteLine("Нажмите Enter для возврата в меню...");
            Console.ReadLine();
            Console.Clear();
        }
        public static void Practice06()
        {
            Console.Clear();
            Console.WriteLine("ВВОДИТЕ ДАННЫЕ ПО УСЛОВИЯМ ПРАКТИЧЕСКОГО ЗАДАНИЯ\n");

            string[] lines = new string[100];
            int n = 0;
            while (n < 100)
            {
                string s = Console.ReadLine();
                if (s == null || s == "") break;
                lines[n++] = s;
            }

            string[] res = new string[n];
            for (int i = 0; i < n; i++)
            {
                string[] t = lines[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string concat = "";
                for (int j = 1; j < t.Length; j++)
                {
                    bool num = true;
                    foreach (char c in t[j]) if (!char.IsDigit(c)) { num = false; break; }
                    concat += num ? res[int.Parse(t[j]) - 1] : t[j];
                }
                if (t[0] == "MIX") res[i] = "MX" + concat + "XM";
                else if (t[0] == "WATER") res[i] = "WT" + concat + "TW";
                else if (t[0] == "DUST") res[i] = "DT" + concat + "TD";
                else res[i] = "FR" + concat + "RF";
            }
            Console.WriteLine(res[n - 1]);
            Console.WriteLine();

            Console.WriteLine("Нажмите Enter для возврата в меню...");
            Console.ReadLine();
            Console.Clear();
        }
        public static void Practice07()
        {
            Console.Clear();
            Console.WriteLine("ВВОДИТЕ ДАННЫЕ ПО УСЛОВИЯМ ПРАКТИЧЕСКОГО ЗАДАНИЯ\n");

            int n = int.Parse(Console.ReadLine()!);
            BigInteger a = 1, b = 0;
            for (int i = 0; i < n; i++)
            {
                string[] t = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                char s = t[0][0];
                string v = t[1];
                if (s == '*')
                {
                    BigInteger m = BigInteger.Parse(v);
                    a *= m;
                    b *= m;
                }
                else if (v == "x")
                {
                    if (s == '+') a += 1;
                    else a -= 1;
                }
                else
                {
                    BigInteger m = BigInteger.Parse(v);
                    if (s == '+') b += m;
                    else b -= m;
                }
            }
            BigInteger r = BigInteger.Parse(Console.ReadLine()!);
            Console.WriteLine((r - b) / a);
            Console.WriteLine();

            Console.WriteLine("Нажмите Enter для возврата в меню...");
            Console.ReadLine();
            Console.Clear();
        }
        public static void Practice08()
        {
            Console.Clear();
            Console.WriteLine("ВВОДИТЕ ДАННЫЕ ПО УСЛОВИЯМ ПРАКТИЧЕСКОГО ЗАДАНИЯ\n");

            string[] l1 = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            double a = int.Parse(l1[0]), b = int.Parse(l1[1]), c = int.Parse(l1[2]);
            string[] l2 = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            double sx = int.Parse(l2[0]), sy = int.Parse(l2[1]), sz = int.Parse(l2[2]);
            string[] l3 = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            double fx = int.Parse(l3[0]), fy = int.Parse(l3[1]), fz = int.Parse(l3[2]);

            double[] w = { b, b, a, a, a, a }, h = { c, c, c, c, b, b };
            int[,] nb = new int[6, 4], nbs = new int[6, 4];
            for (int i = 0; i < 6; i++) for (int s = 0; s < 4; s++) nb[i, s] = -1;
            int[] ed = { 0,0,2,0, 0,1,3,0, 1,0,2,1, 1,1,3,1, 0,2,4,0, 0,3,5,0,
                 1,2,4,1, 1,3,5,1, 2,2,4,2, 2,3,5,2, 3,2,4,3, 3,3,5,3 };
            for (int i = 0; i < 12; i++)
            {
                nb[ed[4 * i], ed[4 * i + 1]] = ed[4 * i + 2]; nbs[ed[4 * i], ed[4 * i + 1]] = ed[4 * i + 3];
                nb[ed[4 * i + 2], ed[4 * i + 3]] = ed[4 * i]; nbs[ed[4 * i + 2], ed[4 * i + 3]] = ed[4 * i + 1];
            }

            double best = double.MaxValue;
            int[] path = new int[6];
            bool[] used = new bool[6];

            double eval(int len, double pu, double pv, double qu, double qv)
            {
                double ox = 0, oy = 0, eux = 1, euy = 0, evx = 0, evy = 1;
                double[] gx = new double[5], gy = new double[5], dx = new double[5], dy = new double[5], gl = new double[5];
                for (int i = 0; i < len - 1; i++)
                {
                    int A = path[i], B = path[i + 1], sA = -1;
                    for (int s = 0; s < 4; s++) if (nb[A, s] == B) { sA = s; break; }
                    int sB = nbs[A, sA];
                    double bx = sA == 1 ? w[A] : 0, by = sA == 3 ? h[A] : 0;
                    double ddx = sA < 2 ? 0 : 1, ddy = sA < 2 ? 1 : 0;
                    double nnx = sA == 0 ? -1 : sA == 1 ? 1 : 0, nny = sA == 2 ? -1 : sA == 3 ? 1 : 0;
                    double L = sA < 2 ? h[A] : w[A];
                    gx[i] = ox + bx * eux + by * evx; gy[i] = oy + bx * euy + by * evy;
                    dx[i] = ddx * eux + ddy * evx; dy[i] = ddx * euy + ddy * evy;
                    double npx = nnx * eux + nny * evx, npy = nnx * euy + nny * evy; gl[i] = L;
                    double s0 = 0, d0 = sB == 1 ? w[B] : sB == 3 ? h[B] : 0;
                    double s1 = sB < 2 ? 0 : 1, d1 = sB == 0 ? 1 : sB == 1 ? w[B] - 1 : sB == 2 ? 0 : h[B];
                    double s2 = sB < 2 ? 1 : 0, d2 = sB == 2 ? 1 : sB == 3 ? h[B] - 1 : d0;
                    double nox = gx[i] + s0 * dx[i] + d0 * npx, noy = gy[i] + s0 * dy[i] + d0 * npy;
                    eux = (s1 - s0) * dx[i] + (d1 - d0) * npx; euy = (s1 - s0) * dy[i] + (d1 - d0) * npy;
                    evx = (s2 - s0) * dx[i] + (d2 - d0) * npx; evy = (s2 - s0) * dy[i] + (d2 - d0) * npy;
                    ox = nox; oy = noy;
                }
                double vx = ox + qu * eux + qv * evx - pu, vy = oy + qu * euy + qv * evy - pv;
                double tprev = 0;
                for (int i = 0; i < len - 1; i++)
                {
                    double den = vx * dy[i] - vy * dx[i];
                    if (Math.Abs(den) < 1e-12) return double.MaxValue;
                    double t = ((gx[i] - pu) * dy[i] - (gy[i] - pv) * dx[i]) / den;
                    if (t <= tprev + 1e-12 || t >= 1 - 1e-12) return double.MaxValue;
                    double s = (pu + t * vx - gx[i]) * dx[i] + (pv + t * vy - gy[i]) * dy[i];
                    if (s < -1e-9 || s > gl[i] + 1e-9) return double.MaxValue;
                    tprev = t;
                }
                return Math.Sqrt(vx * vx + vy * vy);
            }

            void dfs(int cf, int depth, int tf, double pu, double pv, double qu, double qv)
            {
                path[depth] = cf;
                if (cf == tf) { double d = eval(depth + 1, pu, pv, qu, qv); if (d < best) best = d; return; }
                if (depth == 5) return;
                for (int s = 0; s < 4; s++)
                {
                    int nx = nb[cf, s];
                    if (nx < 0 || used[nx]) continue;
                    used[nx] = true;
                    dfs(nx, depth + 1, tf, pu, pv, qu, qv);
                    used[nx] = false;
                }
            }

            for (int sf = 0; sf < 6; sf++)
            {
                bool ons = (sf == 0 && sx == 0) || (sf == 1 && sx == a) || (sf == 2 && sy == 0)
                        || (sf == 3 && sy == b) || (sf == 4 && sz == 0) || (sf == 5 && sz == c);
                if (!ons) continue;
                for (int tf = 0; tf < 6; tf++)
                {
                    bool onf = (tf == 0 && fx == 0) || (tf == 1 && fx == a) || (tf == 2 && fy == 0)
                            || (tf == 3 && fy == b) || (tf == 4 && fz == 0) || (tf == 5 && fz == c);
                    if (!onf) continue;
                    double pu, pv, qu, qv;
                    if (sf < 2) { pu = sy; pv = sz; } else if (sf < 4) { pu = sx; pv = sz; } else { pu = sx; pv = sy; }
                    if (tf < 2) { qu = fy; qv = fz; } else if (tf < 4) { qu = fx; qv = fz; } else { qu = fx; qv = fy; }
                    used = new bool[6];
                    used[sf] = true;
                    dfs(sf, 0, tf, pu, pv, qu, qv);
                }
            }
            Console.WriteLine(best.ToString("0.000", CultureInfo.InvariantCulture));
            Console.WriteLine();

            Console.WriteLine("Нажмите Enter для возврата в меню...");
            Console.ReadLine();
            Console.Clear();
        }
        public static void Practice09()
        {
            Console.Clear();
            Console.WriteLine("ВВОДИТЕ ДАННЫЕ ПО УСЛОВИЯМ ПРАКТИЧЕСКОГО ЗАДАНИЯ\n");

            string[] l1 = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int n1 = int.Parse(l1[0]);
            int[] cc = new int[4];
            for (int i = 0; i < n1 - 1; i++) cc[i] = int.Parse(l1[1 + i]);

            string[] l2 = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int k1 = int.Parse(l2[0]);
            int[] A = new int[k1];
            for (int i = 0; i < k1; i++) A[i] = int.Parse(l2[1 + i]);

            string[] l3 = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int n2 = int.Parse(l3[0]);
            int[] dd = new int[4];
            for (int i = 0; i < n2 - 1; i++) dd[i] = int.Parse(l3[1 + i]);

            string[] l4 = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int k2 = int.Parse(l4[0]);
            int[] B = new int[k2];
            for (int i = 0; i < k2; i++) B[i] = int.Parse(l4[1 + i]);

            string[] l5 = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            long[] E = new long[n1];
            for (int i = 0; i < n1; i++) E[i] = int.Parse(l5[i]);

            long[] F = new long[n1];
            for (int i = 0; i < n1; i++)
            {
                int cA = 0;
                for (int j = 0; j < k1; j++) if (A[j] <= E[i]) cA++;
                F[i] = E[i] - cA;
            }

            long[] mult = new long[n1];
            mult[n1 - 1] = 1;
            for (int i = n1 - 2; i >= 0; i--) mult[i] = mult[i + 1] * cc[i];
            long V = 0;
            for (int i = 0; i < n1; i++) V += F[i] * mult[i];

            long[] dm = new long[n2];
            dm[n2 - 1] = 1;
            for (int i = n2 - 2; i >= 0; i--) dm[i] = dm[i + 1] * dd[i];

            long[] T = new long[n2];
            long rem = V;
            for (int i = 0; i < n2; i++)
            {
                T[i] = rem / dm[i];
                rem %= dm[i];
            }

            string ans = "";
            for (int i = 0; i < n2; i++)
            {
                long S = T[i];
                while (true)
                {
                    int cB = 0;
                    for (int j = 0; j < k2; j++) if (B[j] <= S) cB++;
                    long ns = T[i] + cB;
                    if (ns == S) break;
                    S = ns;
                }
                ans += S + (i + 1 < n2 ? " " : "");
            }
            Console.WriteLine(ans);
            Console.WriteLine();

            Console.WriteLine("Нажмите Enter для возврата в меню...");
            Console.ReadLine();
            Console.Clear();
        }
        public static void PracticeFormsTask()
        {
            Console.Clear();
            Console.WriteLine("ВВОДИТЕ ДАННЫЕ ПО УСЛОВИЯМ ПРАКТИЧЕСКОГО ЗАДАНИЯ\n");

            string rev(string s)
            {
                char[] c = s.ToCharArray();
                Array.Reverse(c);
                return new string(c);
            }

            string canon(string[] g)
            {
                string[] v =
                {
                    g[0] + " " + g[1] + " " + g[2],
                    rev(g[2]) + " " + rev(g[1]) + " " + rev(g[0]),
                    rev(g[0]) + " " + rev(g[1]) + " " + rev(g[2]),
                    g[2] + " " + g[1] + " " + g[0]
                };
                string m = v[0];
                for (int i = 1; i < 4; i++) if (string.CompareOrdinal(v[i], m) < 0) m = v[i];
                return m;
            }

            int n = int.Parse(Console.ReadLine()!);
            string[][] parts = new string[n][];
            for (int i = 0; i < n; i++)
            {
                string[] t = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                parts[i] = new string[4];
                for (int g = 0; g < 4; g++)
                {
                    char[] cs = new char[5];
                    for (int k = 0; k < 5; k++) cs[k] = t[g * 5 + k][0];
                    parts[i][g] = new string(cs);
                }
            }
            string[][] halves = new string[2 * n][];
            for (int i = 0; i < 2 * n; i++)
            {
                string[] t = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                halves[i] = new string[3];
                for (int g = 0; g < 3; g++)
                {
                    char[] cs = new char[5];
                    for (int k = 0; k < 5; k++) cs[k] = t[g * 5 + k][0];
                    halves[i][g] = new string(cs);
                }
            }

            string[] hcanon = new string[2 * n];
            for (int i = 0; i < 2 * n; i++) hcanon[i] = canon(halves[i]);

            for (int i = 0; i < n; i++)
            {
                int h1 = -1, h2 = -1;
                for (int s = 0; s < 4 && h1 < 0; s++)
                    for (int d = 0; d < 2 && h1 < 0; d++)
                    {
                        string[] g = new string[4];
                        for (int q = 0; q < 4; q++)
                            g[q] = d == 0 ? parts[i][(s + q) % 4] : rev(parts[i][(s + q) % 4]);
                        for (int p = 0; p < 2 && h1 < 0; p++)
                        {
                            string[] X, Y;
                            if (p == 0) { X = new string[] { g[0], g[3], g[2] }; Y = new string[] { rev(g[0]), rev(g[1]), rev(g[2]) }; }
                            else { X = new string[] { g[1], g[0], g[3] }; Y = new string[] { rev(g[1]), rev(g[2]), rev(g[3]) }; }
                            string cx = canon(X), cy = canon(Y);
                            int a = -1, b = -1;
                            for (int q = 0; q < 2 * n && a < 0; q++) if (hcanon[q] == cx) a = q + 1;
                            for (int q = 0; q < 2 * n && b < 0; q++) if (hcanon[q] == cy) b = q + 1;
                            if (a > 0 && b > 0 && a != b)
                            {
                                h1 = Math.Min(a, b);
                                h2 = Math.Max(a, b);
                            }
                        }
                    }
                Console.WriteLine(h1 > 0 ? $"{h1} {h2}" : "не найдено");
            }

            Console.WriteLine("\nНажмите Enter для возврата в меню...");
            Console.ReadLine();
            Console.Clear();
        }
    }
}    