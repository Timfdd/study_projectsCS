using System;
class Task12
{
    static void Main()
    {
        int a = 1, b = 1, sum = 0;
        while (a <= 1000)
        {
            sum += a;
            int c = a + b;
            a = b; b = c;
        }
        Console.WriteLine($"Сумма всех чисел Фибоначчи меньших 1000: {sum}");
    }
}