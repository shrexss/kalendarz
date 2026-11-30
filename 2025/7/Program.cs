namespace _7
{
    internal class Program
    {
        static string Oblicz(string s1, string s2)
        {
            string wynik = "";
            int p = 0;
            for(int i=1; i<=s1.Length; i++)
            {
                if (s2.Length < i)
                {
                    if (p == 0)
                        for(int j = i; j <= s1.Length; j++)
                        {
                            int c = s1[s1.Length - j] - '0';
                            wynik = c.ToString() + wynik;
                        }
                    else
                        for (int j = i; j <= s1.Length; j++)
                        {
                            int c = s1[s1.Length - j] - '0';
                            int x = c - p;

                            if (x < 0)
                            {
                                x += 10;
                                p = 1;
                            }
                            else
                                p = 0;

                            wynik = x.ToString() + wynik;
                        }
                    break;
                }
                  
                int c1 = s1[s1.Length - i] - '0';
                int c2 = s2[s2.Length - i] - '0';

                int r = c1 - c2 - p;
                if (r < 0)
                {
                    r += 10;
                    p = 1;
                }
                else
                    p = 0;

                wynik = r.ToString() + wynik;
            }
            return wynik.TrimStart('0');
        }
        static void Main(string[] args)
        {
            string[] s1 = Console.ReadLine().Split(" ");
            string[] s2 = Console.ReadLine().Split(" ");

            string[] wynik = new string[3];

            for(int i = 0; i < 3; i++)
                wynik[i] = Oblicz(s1[i], s2[i]);

            Console.Write($"{wynik[0]} {wynik[1]} {wynik[2]}");
        }
    }
}
/*
25394 66572 84124
3274 5382 21940

22120 61190 62184
-----------------
25394 66572 84124
23274 5382 21940

2120 61190 62184 
*/