
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        string n = Console.ReadLine();

        char m1 = '0', m2 = '0';

        foreach (char c in n)
        {
            if (c > m1)
            {
                m2 = m1;
                m1 = c;
            }
            else if (c > m2 && c < m1)
            {
                m2 = c;
            }
            int p1 = n.IndexOf(m1) + 1;
            int p2 = n.IndexOf(m2) + 1;
        Console.WriteLine($"a, ot nachala: {p1} and {p2}");
        }
    }
}