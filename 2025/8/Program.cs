namespace _8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            string[] bin = new string[n];
            for(int i = 0; i < n; i++)
                bin[i] = Console.ReadLine();

            for(int i = 0; i < n; i++)
            {
                string b = bin[i];
                int jeden = 0;
                int zero = 0;

                for(int j = 0; j < b.Length; j++)
                {
                    if (b[j] == '1')
                        jeden++;
                    else
                        zero++;
                }
                if(jeden == 0)
                    Console.WriteLine(0);
                else
                {
                    Console.Write(1);
                    for(int j = 0; j < zero; j++)
                    {
                        Console.Write(0);
                    }
                    Console.WriteLine();
                }
            }
        }
    }
}
/*
3
1
101
1111

1
10
1
 */