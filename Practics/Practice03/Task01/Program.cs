using System;
class Task
{
    static void Main()
    {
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
}