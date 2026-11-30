namespace _14
{
    internal class Program
    {
        static int arabska(string r)
        {
            var rzymskie = new Dictionary<char, int> 
            {
                { 'I', 1 },
                { 'V', 5 },
                { 'X', 10 },
                { 'L', 50 },
                { 'C', 100 },
                { 'D', 500 },
                { 'M', 1000 }
            };
            int wynik = 0;
            int prev = 0;

            for (int i = r.Length - 1; i >= 0; i--)
            {
                char c = r[i];
                int l = rzymskie[c];

                if (l < prev)
                    wynik -= l;
                else
                    wynik += l;
            }

            return wynik;
        }
        static string rzymska(int a1, int a2)
        {
            var arabskie = new Dictionary<int, string>
            {
                { 1000, "M" },
                { 900, "CM" },
                { 500, "D" },
                { 400, "CD" },
                { 100, "C" },
                { 90, "XC" },
                { 50, "L" },
                { 40, "XL" },
                { 10, "X" },
                { 9, "IX" },
                { 5, "V" },
                { 4, "IV" },
                { 1, "I" }
            };
            int dodane = a1 + a2;
            string wynik = "";

            foreach (var v in arabskie)
            {
                while (dodane >= v.Key)
                {
                    wynik += v.Value;
                    dodane -= v.Key;
                }
            }

            return wynik;
        }

        static void Main(string[] args)
        {
            string[] s = Console.ReadLine().Split(" ");

            int l1 = arabska(s[0]);
            int l2 = arabska(s[1]);

            Console.WriteLine(rzymska(l1, l2));
        }
    }
}
/*
I I
II
---
LXV VII
LXXII
*/