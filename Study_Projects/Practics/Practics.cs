using System;
using System.Globalization;
using System.Numerics;
namespace Practics
{
    public class Practics00
    {
        public static void Practice01()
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
        public static void Practice02()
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
        public static void Practice03()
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
        public static void Practice04()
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
        public static void Practice05()
        {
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
        }
        public static void Practice06()
        {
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
        }
        public static void Practice07()
        {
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
        }
        public static void Practice08()
        {
            Console.WriteLine("ВВОДИТЕ ДАННЫЕ ПО УСЛОВИЯМ ПРАКТИЧЕСКОГО ЗАДАНИЯ\n");

            string[] l1 = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            double a = int.Parse(l1[0]), b = int.Parse(l1[1]), c = int.Parse(l1[2]);
            string[] l2 = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            double sx = int.Parse(l2[0]), sy = int.Parse(l2[1]), sz = int.Parse(l2[2]);
            string[] l3 = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            double fx = int.Parse(l3[0]), fy = int.Parse(l3[1]), fz = int.Parse(l3[2]);

            double[] w = { b, b, a, a, a, a };
            double[] h = { c, c, c, c, b, b };
            int[,] nb = new int[6, 4];
            int[,] nbs = new int[6, 4];
            for (int i = 0; i < 6; i++) for (int s = 0; s < 4; s++) nb[i, s] = -1;
            int[] ed = { 0,0,2,0, 0,1,3,0, 1,0,2,1, 1,1,3,1, 0,2,4,0, 0,3,5,0,
             1,2,4,1, 1,3,5,1, 2,2,4,2, 2,3,5,2, 3,2,4,3, 3,3,5,3 };
            for (int i = 0; i < 12; i++)
            {
                int fa = ed[4 * i], sa = ed[4 * i + 1], fb = ed[4 * i + 2], sb = ed[4 * i + 3];
                nb[fa, sa] = fb; nbs[fa, sa] = sb;
                nb[fb, sb] = fa; nbs[fb, sb] = sa;
            }

            int[,] store = new int[720, 6];
            int[] slen = new int[720];
            double best = double.MaxValue;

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

                    int np = 0;
                    int[] seq = new int[6];
                    seq[0] = sf;
                    if (sf == tf) { store[np, 0] = sf; slen[np] = 1; np++; }
                    for (int i1 = 0; i1 < 4; i1++)
                    {
                        int f1 = nb[sf, i1];
                        if (f1 < 0) continue;
                        seq[1] = f1;
                        if (f1 == tf) { for (int q = 0; q < 2; q++) store[np, q] = seq[q]; slen[np] = 2; np++; }
                        else for (int i2 = 0; i2 < 4; i2++)
                        {
                            int f2 = nb[f1, i2];
                            if (f2 < 0 || f2 == sf || f2 == f1) continue;
                            seq[2] = f2;
                            if (f2 == tf) { for (int q = 0; q < 3; q++) store[np, q] = seq[q]; slen[np] = 3; np++; }
                            else for (int i3 = 0; i3 < 4; i3++)
                            {
                                int f3 = nb[f2, i3];
                                if (f3 < 0 || f3 == sf || f3 == f1 || f3 == f2) continue;
                                seq[3] = f3;
                                if (f3 == tf) { for (int q = 0; q < 4; q++) store[np, q] = seq[q]; slen[np] = 4; np++; }
                                else for (int i4 = 0; i4 < 4; i4++)
                                {
                                    int f4 = nb[f3, i4];
                                    if (f4 < 0 || f4 == sf || f4 == f1 || f4 == f2 || f4 == f3) continue;
                                    seq[4] = f4;
                                    if (f4 == tf) { for (int q = 0; q < 5; q++) store[np, q] = seq[q]; slen[np] = 5; np++; }
                                    else for (int i5 = 0; i5 < 4; i5++)
                                    {
                                        int f5 = nb[f4, i5];
                                        if (f5 < 0 || f5 == sf || f5 == f1 || f5 == f2 || f5 == f3 || f5 == f4) continue;
                                        seq[5] = f5;
                                        if (f5 == tf) { for (int q = 0; q < 6; q++) store[np, q] = seq[q]; slen[np] = 6; np++; }
                                    }
                                }
                            }
                        }
                    }

                    for (int pi = 0; pi < np; pi++)
                    {
                        int len = slen[pi];
                        double ox = 0, oy = 0, eux = 1, euy = 0, evx = 0, evy = 1;
                        double[] gx = new double[5], gy = new double[5], dx = new double[5], dy = new double[5], gl = new double[5];
                        for (int i = 0; i < len - 1; i++)
                        {
                            int A = store[pi, i], Bf = store[pi, i + 1];
                            int sA = -1;
                            for (int s = 0; s < 4; s++) if (nb[A, s] == Bf) { sA = s; break; }
                            int sB = nbs[A, sA];
                            double bx, by, ddx, ddy, nnx, nny, L;
                            if (sA == 0) { bx = 0; by = 0; ddx = 0; ddy = 1; nnx = -1; nny = 0; L = h[A]; }
                            else if (sA == 1) { bx = w[A]; by = 0; ddx = 0; ddy = 1; nnx = 1; nny = 0; L = h[A]; }
                            else if (sA == 2) { bx = 0; by = 0; ddx = 1; ddy = 0; nnx = 0; nny = -1; L = w[A]; }
                            else { bx = 0; by = h[A]; ddx = 1; ddy = 0; nnx = 0; nny = 1; L = w[A]; }
                            gx[i] = ox + bx * eux + by * evx;
                            gy[i] = oy + bx * euy + by * evy;
                            dx[i] = ddx * eux + ddy * evx;
                            dy[i] = ddx * euy + ddy * evy;
                            double npx = nnx * eux + nny * evx;
                            double npy = nnx * euy + nny * evy;
                            gl[i] = L;
                            double s0, d0, s1, d1, s2, d2;
                            if (sB == 0) { d0 = 0; s0 = 0; d1 = 1; s1 = 0; d2 = 0; s2 = 1; }
                            else if (sB == 1) { d0 = w[Bf]; s0 = 0; d1 = w[Bf] - 1; s1 = 0; d2 = w[Bf]; s2 = 1; }
                            else if (sB == 2) { d0 = 0; s0 = 0; d1 = 0; s1 = 1; d2 = 1; s2 = 0; }
                            else { d0 = h[Bf]; s0 = 0; d1 = h[Bf]; s1 = 1; d2 = h[Bf] - 1; s2 = 0; }
                            double nox = gx[i] + s0 * dx[i] + d0 * npx;
                            double noy = gy[i] + s0 * dy[i] + d0 * npy;
                            double neux = (s1 - s0) * dx[i] + (d1 - d0) * npx;
                            double neuy = (s1 - s0) * dy[i] + (d1 - d0) * npy;
                            double nevx = (s2 - s0) * dx[i] + (d2 - d0) * npx;
                            double nevy = (s2 - s0) * dy[i] + (d2 - d0) * npy;
                            ox = nox; oy = noy; eux = neux; euy = neuy; evx = nevx; evy = nevy;
                        }
                        double qx = ox + qu * eux + qv * evx;
                        double qy = oy + qu * euy + qv * evy;
                        double vx = qx - pu, vy = qy - pv;
                        bool okPath = true;
                        double tprev = 0;
                        for (int i = 0; i < len - 1; i++)
                        {
                            double den = vx * dy[i] - vy * dx[i];
                            if (Math.Abs(den) < 1e-12) { okPath = false; break; }
                            double t = ((gx[i] - pu) * dy[i] - (gy[i] - pv) * dx[i]) / den;
                            if (t <= tprev + 1e-12 || t >= 1 - 1e-12) { okPath = false; break; }
                            double cx = pu + t * vx, cy = pv + t * vy;
                            double s = (cx - gx[i]) * dx[i] + (cy - gy[i]) * dy[i];
                            if (s < -1e-9 || s > gl[i] + 1e-9) { okPath = false; break; }
                            tprev = t;
                        }
                        if (!okPath) continue;
                        double d = Math.Sqrt(vx * vx + vy * vy);
                        if (d < best) best = d;
                    }
                }
            }
            Console.WriteLine(best.ToString("0.000", CultureInfo.InvariantCulture));
        }
        public static void Practice09()
        {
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
        }
    }
}
