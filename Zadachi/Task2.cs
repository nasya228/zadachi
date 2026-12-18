using System;
using System.Collections.Generic;
using System.Globalization;

class Task2
{
    static double Apply(char op, double a, double b)
    {
        switch (op)
        {
            case '+': return a + b;
            case '-': return a - b;
            case '*': return a * b;
            case '/': return a / b;
            default: return Math.Pow(a, b);
        }
    }

    static double? Evaluate(string s)
    {
        var stack = new Stack<double>();

        foreach (string t in s.Split((char[])null, StringSplitOptions.RemoveEmptyEntries))
        {
            double num;
            if (double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out num))
            {
                stack.Push(num);
                continue;
            }

            if (t.Length != 1 || "+-*/^∧".IndexOf(t[0]) < 0 || stack.Count < 2)
                return null;

            double b = stack.Pop(), a = stack.Pop();
            double r = Apply(t[0], a, b);

            if (double.IsNaN(r) || double.IsInfinity(r)) return null; 
            stack.Push(r);
        }

        return stack.Count == 1 ? stack.Pop() : (double?)null;
    }

    static void Main()
    {
        double? result = Evaluate(Console.ReadLine());
        Console.WriteLine(result.HasValue ? result.Value.ToString(CultureInfo.InvariantCulture) : "NULL");
    }
}