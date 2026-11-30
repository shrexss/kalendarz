namespace _6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            var lista = new HashSet<string>();

            for(int i = 0; i < s.Length; i++)
                if (s[i] == 'H')
                {
                    lista.Add(s.Substring(0, i) + "OH" + s.Substring(i + 1));
                    lista.Add(s.Substring(0, i) + "HO" + s.Substring(i + 1));
                }
                else
                    lista.Add(s.Substring(0, i) + "HH" + s.Substring(i + 1));

            Console.WriteLine(lista.Count());
        }
    }
}
/*
HOHOHO
7
 */
