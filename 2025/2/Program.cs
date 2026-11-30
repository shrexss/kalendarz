namespace _2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool czyPasuje(string s1, string s2)
            {
                if (s1.Length != s2.Length)
                    return false;

                Dictionary<char, int> ds1 = new Dictionary<char, int>();
                int liczPytaj1 = 0;
                Dictionary<char, int> ds2 = new Dictionary<char, int>();
                int liczPytaj2 = 0;
                foreach (char c in s1)
                {
                    if (c == '?')
                    {
                        liczPytaj1++;
                        continue;
                    }
                    if (!ds1.ContainsKey(c))
                        ds1[c] = 1;
                    else
                        ds1[c]++;
                }
                foreach (char c in s2)
                {
                    if (c == '?')
                    {
                        liczPytaj2++;
                        continue;
                    }
                    if (!ds2.ContainsKey(c))
                        ds2[c] = 1;
                    else
                        ds2[c]++;
                }

                int roznica1 = 0;
                foreach(var v in ds1)
                {
                    if (!ds2.ContainsKey(v.Key))
                        roznica1 += v.Value;
                    else if (ds2[v.Key] < v.Value)
                        roznica1 += v.Value - ds2[v.Key];
                }
                int roznica2 = 0;
                foreach(var v in ds2)
                {
                    if (!ds1.ContainsKey(v.Key))
                        roznica2 += v.Value;
                    else if (ds1[v.Key] < v.Value)
                        roznica2 += v.Value - ds1[v.Key];
                }
                if (roznica1 <= liczPytaj2 && roznica2 <= liczPytaj1)
                    return true;
                return false;
            }

            int n = int.Parse(Console.ReadLine());
            string[] wynik = new string[n];
            for(int i = 0; i < n; i++)
            {
                string[] wejscie = Console.ReadLine().Split(" ");
                if (czyPasuje(wejscie[0], wejscie[1]))
                    wynik[i] = "TAK";
                else
                    wynik[i] = "NIE";
            }

            foreach(string w in wynik)
            {
                Console.WriteLine(w);
            }
        }
    }
}
/*
 * 
6 
choinka kochani 
gwiazda gwizdek 
prezent czekolada 
?arton kont?a 
?o? t?? 
dom?k modny 

TAK
NIE
NIE
TAK
TAK
NIE

 */