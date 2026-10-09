using System;
class Task08
{
    static void Main()
    {
        long z = 1;

        for (int i = 2; i <= 20; i += 2)
        {
            z *= i;
        }

        Console.WriteLine($"Значение z: {z}");
    }
}