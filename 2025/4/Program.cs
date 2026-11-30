namespace _4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            int[][] trojkat = new int[n + 1][];

            for (int i = 0; i <= n; i++)
            {
                trojkat[i] = new int[i + 1];
                for (int j = 0; j <= i; j++)
                    if (j == 0 || j == i) trojkat[i][j] = 1;
                    else trojkat[i][j] = trojkat[i - 1][j - 1] + trojkat[i - 1][j];
            }

            for(int i = 0; i <= n; i++)
            {
                foreach (var v in trojkat[i])
                    if (v % 2 == 0) Console.Write(" ");
                    else Console.Write("#");
                Console.WriteLine();
            }
        }
    }
}
/*
4

#  
##  
# # 
####
#   # 
*/