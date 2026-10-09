using System;
class Task06
{
    static void Main()
    {
        Console.Write("Введите значение n: ");
        int n = int.Parse(Console.ReadLine()!);

        int sum = 0;
        int cPlus = 0;

        for (int i = 1; i <= n; i++)
        {
            Console.Write($"{i} число: ");
            int nm = int.Parse(Console.ReadLine()!);
            sum += nm;
            if (nm > 0)
            {
                cPlus++;
            }
        }
        Console.WriteLine($"\nСумма всех элементов: {sum}\nКоличество положительных элементов: {cPlus}");
    }
}