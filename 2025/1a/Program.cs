namespace _1a
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            double[] X = new double[n];
            double[] Y = new double[n];
            for (int i = 0; i < n; i++)
            {
                var temp = Console.ReadLine().Split(" ");
                X[i] = double.Parse(temp[0]);
                Y[i] = double.Parse(temp[1]);
            }

            int min = 0;
            int max = 0;
            for(int i = 1; i < n; i++)
            {
                double p = X[i] / Y[i];
                double pmin = X[min] / Y[min];
                double pmax = X[max] / Y[max];
                if (p < pmin)
                    min = i;
                if (p > pmax)
                    max = i;
            }
            Console.WriteLine(X[min] + " " + Y[min] + "\n" + X[max] + " " + Y[max]);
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