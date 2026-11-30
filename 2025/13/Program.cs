namespace _13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            string[] s = Console.ReadLine().Split(" ");
            var tab = new int[n];
            for (int i = 0; i < n; i++)
                tab[i] = int.Parse(s[i]);

            var lis = new List<int>();
            foreach(var v in tab) 
            { 
                int index = lis.BinarySearch(v);
                if (index < 0) index = ~index;
                if (index == lis.Count) lis.Add(v);
                else lis[index] = v;
            }

            Console.WriteLine(n - lis.Count);
        }
    }
}
/*
5
2 4 3 5 1

2
*/