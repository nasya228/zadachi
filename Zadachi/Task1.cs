using System;
using System.Linq;

class Task1
{
    static int DigitProduct(int n)
    {
        n = Math.Abs(n);
        return (n / 10) * (n % 10);
    }

    static void Main()
    {
        int[] a = Console.ReadLine()
            .Split((char[])null, StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToArray();

        int bestStart = 0, bestLen = 1, start = 0;

        for (int i = 1; i < a.Length; i++)
        {
            if (DigitProduct(a[i]) != DigitProduct(a[i - 1]))
                start = i;

            if (i - start + 1 > bestLen)
            {
                bestLen = i - start + 1;
                bestStart = start;
            }
        }

        Console.WriteLine(bestLen + " " + string.Join(" ", a.Skip(bestStart).Take(bestLen)));
    }
}