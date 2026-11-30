namespace _3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string s = Console.ReadLine();
            int wynik = 0;
            for(int i = 0; i < s.Length; i++)
                if (s[i] == '(') wynik++;
                else wynik--;
            Console.WriteLine(wynik);
        }
    }
}
/*
(())
0
))(((((
3
())
-1
*/