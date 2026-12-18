using System;
using System.Linq;

class Task3
{
    static bool IsAnagram(string s, string l)
    {
        return s.Length == l.Length
            && s.OrderBy(c => c).SequenceEqual(l.OrderBy(c => c));
    }

    static void Main()
    {
        string s = Console.ReadLine();
        string l = Console.ReadLine();
        Console.WriteLine(IsAnagram(s, l) ? "YES" : "NO");
    }
}