namespace _10
{
    internal class Program
    {

        static string zGremlin(string s)
        {
            string w = "";
            
            for(int i = 0; i < s.Length; i++)
            {
                if (s[i] != ':')
                    w += s[i];
                else
                {
                    for (int j = 0; j < s[i + 1] - '0'; j++)
                        w += 0;
                    i += 2;
                }

            }
            return w;
        }
        static string doGremlin(string s)
        {
            string w = "";
            int zera = 0;
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '0')
                    zera++;
                else
                {
                    if (zera >= 3)
                        w += ":" + zera + ":";
                    else
                        w += new string('0', zera);
                    w += s[i];
                    zera = 0;
                }
            }
            if (zera >= 3)
                w += ":" + zera;
            else
                w += new string('0', zera);

            return w;
        }
        static string suma(string s1, string s2)
        {
            string w = "";

            int i = s1.Length-1;
            int j = s2.Length-1;
            int p = 0;
            while (i >= 0 || j >= 0 || p > 0)
            {
                int a = (i>=0) ? s1[i] - '0' : 0;
                int b = (j>=0) ? s2[j] - '0' : 0;

                int s = a + b + p;

                if(s >= 10)
                {
                    p = 1;
                    s -= 10;
                }
                else
                    p = 0;

                w = s + w;

                i--;
                j--;
            }
            return w;
        }
        static void Main()
        {
            int n = int.Parse(Console.ReadLine());
            string[] wyniki = new string[n];

            for(int i = 0; i < n; i++)
            {
                string s1 = Console.ReadLine();
                string s2 = Console.ReadLine();

                string w1 = zGremlin(s1);
                string w2 = zGremlin(s2);

                wyniki[i] = doGremlin(suma(w1, w2));
            }
            foreach (var v in wyniki)
                Console.WriteLine(v);
        }
    }
}

/*
4
5445
4556
54455445:3
45564555:3
1:8:100
1:8:900
1:4:100
1:3:98:4

1:3:1
1:3:2:7
2:7:1:3
1010980100
*/
