namespace _1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            int[] X = new int[n];
            int[] Y = new int[n];
            for (int i = 0; i < n; i++) 
            {
                var temp = Console.ReadLine().Split(" ");
                X[i] = int.Parse(temp[0]);
                Y[i] = int.Parse(temp[1]);
            }

            double[] katy = new double[n];
            int min = 0;
            int max = 0;
            for (int i = 0; i < n; i++)
            {
                katy[i] = Math.Atan2(X[i], Y[i]);
                if (katy[i] < katy[min])
                    min = i;
                if (katy[i] > katy[max])
                    max = i;
            }
            Console.WriteLine(X[min] + " " + Y[min] + "\n" + X[max]+" " + Y[max]);
        }
    }
}
/*

4
-2 2
1 3
2 1
3 3

*/