using System;
class Task
{
    static void Main()
    {
        string input = Console.In.ReadToEnd();
        var numbers = input.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

        int c = 0;
        int n = int.Parse(numbers[c++]);

        int bfirm = 0;
        double min = 100000.0;

        for (int i = 1; i <= n; i++)
        {
            double x1 = double.Parse(numbers[c++]);
            double y1 = double.Parse(numbers[c++]);
            double z1 = double.Parse(numbers[c++]);

            double x2 = double.Parse(numbers[c++]);
            double y2 = double.Parse(numbers[c++]);
            double z2 = double.Parse(numbers[c++]);

            double c1 = double.Parse(numbers[c++]);
            double c2 = double.Parse(numbers[c++]);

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

        Console.WriteLine(bfirm + " " + min.ToString("F2"));
    }
}
// Версия ввода/вывода с запятыми