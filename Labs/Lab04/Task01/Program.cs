using System;
class Task01
{
    static void Main()
    {
        int sumprime = 0, count2 = 0, x;
        Console.WriteLine("Введите целые числа, 0 - конец ввода");
        while ((x = int.Parse(Console.ReadLine()!)) != 0)
        {
            int a = Math.Abs(x), digsum = 0;
            while (a > 0) { digsum += a % 10; a /= 10; }

            bool isprime = digsum >= 2;
            for (int d = 2; d * d <= digsum; d++)
                if (digsum % d == 0) { isprime = false; break; }
            if (isprime) sumprime += x;

            if (x > 0)
            {
                a = x;
                bool has2 = false;
                while (a > 0)
                {
                    if (a % 10 == 2) { has2 = true; break; }
                    a /= 10;
                }
                if (has2) count2++;
            }
        }
        Console.WriteLine($"а) сумма: {sumprime}");
        Console.WriteLine($"б) количество: {count2}");
    }
}