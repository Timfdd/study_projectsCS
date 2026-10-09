using System;
class Task03
{
    static void Main()
    {
        Console.Write("Введите номер года: ");
        int year = int.Parse(Console.ReadLine()!);
        int days;

        if (year % 400 == 0) days = 366;
        else if (year % 100 == 0) days = 365;
        else if (year % 4 == 0) days = 366;
        else days = 365;

        Console.WriteLine("В " + year + " году " + days + " дней");
    }
}