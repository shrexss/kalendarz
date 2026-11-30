namespace _9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] x = Console.ReadLine().Split(' ');
            int n = int.Parse(x[0]);
            int m = int.Parse(x[1]);

            var przystankiTab = new string[n];
            var przystanki = new Dictionary<string, long>();
            for(int i = 0; i < n; i++)
            {
                string nazwa = Console.ReadLine();
                przystankiTab[i] = nazwa;
                przystanki[nazwa] = 0;
            }
            for(int i = 0; i < m; i++)
            {
                string[] wycieczka = Console.ReadLine().Split(" ");
                string start = wycieczka[0];
                string koniec = wycieczka[1];
                int skrzat = int.Parse(wycieczka[2]);
                int gnom = int.Parse(wycieczka[3]) * 2;
                int gremlin = int.Parse(wycieczka[4]) * 3;
                int grupa = skrzat + gnom + gremlin;

                int sIndex = Array.IndexOf(przystankiTab, start);
                int kIndex = Array.IndexOf(przystankiTab, koniec);

                for(int j=sIndex; j<kIndex; j++)
                {
                    przystanki[przystankiTab[j]] += grupa;
                }

                if(kIndex != przystankiTab.Count()-1)
                    przystanki[przystankiTab[kIndex+1]] -= grupa;
            }
            
            Console.WriteLine(przystanki.Values.Max());
        }
    }
}
/*
4 5
Skrzatow
Gremlinowo
Gnomtown
Trollowo
Skrzatow Gnomtown 1 2 3
Gremlinowo Trollowo 2 1 2
Gnomtown Trollowo 1 1 1
Skrzatow Trollowo 1 0 2
Skrzatow Gremlinowo 1 0 0

31
*/