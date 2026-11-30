namespace _11
{
    class Program
    {
        static void Main()
        {
            const int M = 1000000007;

            string[] nk = Console.ReadLine().Split(" ");
            int n = int.Parse(nk[0]);
            int k = int.Parse(nk[1]);

            string[] nDobro = Console.ReadLine().Split(" ");
            long[] dobro = new long[n];
            for(int i = 0; i < n; i++) 
                dobro[i] = long.Parse(nDobro[i]);
            long dobroSuma = dobro.Sum() % M;

            long[] prev = new long[k+1];
            prev[0] = 1;

            long nkSuma = 0;
            long n1kSuma = 0;
            for(int i = 1; i <= n; i++)
            {
                long[] curr = new long[k+1];
                for (int j = 1; j <= k; j++) 
                    curr[j] = (j * prev[j] + prev[j - 1]) % M;
                if(i == n) 
                    nkSuma = curr[k];
                if (i == n - 1) 
                    n1kSuma = curr[k];
                prev = curr;
            }

            long suma = (nkSuma + (n - 1) * n1kSuma) % M;
            long wynik = (dobroSuma * suma) % M;
            Console.WriteLine(wynik);
        }
    }
}

/*
3 2
4 6 9

95
*/