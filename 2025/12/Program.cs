namespace _12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            var x = new List<int>();
            x.Add(0);
            var y = new List<int>();
            y.Add(0);

            for(int i = 0; i < n - 1; i++)
            {
                string[] s = Console.ReadLine().Split(" ");
                x.Add(int.Parse(s[0]));
                y.Add(int.Parse(s[1]));
            }

            int wynik = 2 * ((x.Max() + 2) - (x.Min() - 2)) + 2 * ((y.Max() + 2) - (y.Min() - 2));
            Console.WriteLine(wynik);
        }
    }
}
/*
5
-1 2
-3 -2
1 -3
1 1

34
 */