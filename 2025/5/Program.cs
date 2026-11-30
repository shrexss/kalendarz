namespace _5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] w1 = Console.ReadLine().Split(" ");
            int n = int.Parse(w1[0]);
            int p = int.Parse(w1[1]);

            string[] w2 = Console.ReadLine().Split(" ");
            int[] wymagane = new int[n];
            for(int i = 0; i < n; i++)
                wymagane[i] = int.Parse(w2[i]);

            string[] w3 = Console.ReadLine().Split(" ");
            int[] dostepne = new int[n];
            for (int i = 0; i < n; i++)
                dostepne[i] = int.Parse(w3[i]);

            bool czyKoniec = true;
            int licznik = 0;
            while (czyKoniec)
            {
                for (int i = 0; i < n; i++)
                {
                    if (wymagane[i] <= dostepne[i])
                    {
                        dostepne[i] -= wymagane[i];
                    }
                    else if (wymagane[i] <= dostepne[i] + p && p >= wymagane[i] - dostepne[i]) 
                    {
                        p -= wymagane[i] - dostepne[i];
                        dostepne[i] = 0;
                    }
                    else
                    {
                        czyKoniec = false;
                        break;
                    }
                }
                if(czyKoniec)
                    licznik++;
            }
            Console.WriteLine(licznik);
        }
    }
}
/*
3 5
1 3 2
4 8 10

4
--
2 3
3 4
5 7

2
*/
