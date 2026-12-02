using System;
using System.Linq;

class Program
{
    static bool HasDiagonalDominance(double[,] A)
    {
        int n = A.GetLength(0);
        for (int i = 0; i < n; i++)
        {
            double diag = Math.Abs(A[i, i]);
            double sum = 0;
            for (int j = 0; j < n; j++)
                if (j != i) sum += Math.Abs(A[i, j]);

            if (diag <= sum) return false;
        }
        return true;
    }

    static string Vec(double[] x)
        => string.Join(" ", x.Select(v => v.ToString("F8")));
     static (double[] x, int steps) Seidel(
        double[,] A, double[] b, double eps,
        int maxSteps = 100, bool print = true)
    {
        int n = b.Length;
        double[] x = new double[n]; 

        for (int k = 1; k <= maxSteps; k++)
        {
            double d = 0;

            for (int i = 0; i < n; i++)
            {
                double old = x[i];
                double s = 0;

                for (int j = 0; j < n; j++)
                    if (j != i)
                        s += A[i, j] * x[j]; 

                x[i] = (b[i] - s) / A[i, i];
                d = Math.Max(d, Math.Abs(x[i] - old));
            }

            if (print)
                Console.WriteLine($"{k,3}: {Vec(x),-45} d={d:E2}");

            if (d < eps) return (x, k);
        }

        return (x, -1); 
    }
    static (double[] x, int steps) Jacobi(
        double[,] A, double[] b, double eps,
        int maxSteps = 100, bool print = true)
    {
        int n = b.Length;
        double[] x = new double[n];
        double[] next = new double[n];

        for (int k = 1; k <= maxSteps; k++)
        {
            double d = 0;

            for (int i = 0; i < n; i++)
            {
                double s = 0;

                for (int j = 0; j < n; j++)
                    if (j != i)
                        s += A[i, j] * x[j]; 

                next[i] = (b[i] - s) / A[i, i];
                d = Math.Max(d, Math.Abs(next[i] - x[i]));
            }

            Array.Copy(next, x, n);

            if (print)
                Console.WriteLine($"{k,3}: {Vec(x),-45} d={d:E2}");

            if (d < eps) return (x, k);
        }

        return (x, -1);
    }
    static void Compare(string name, double[,] A, double[] b)
    {
        var j = Jacobi(A, b, 1e-6, 100, false);
        var s = Seidel(A, b, 1e-6, 100, false);
        Console.WriteLine($"{name}: Jacobi={j.steps}, Seidel={s.steps}");
    }
        static void Main()
    {
        double[,] A1 =
        {
            {10, 1, 2},
            { 2,10, 1},
            { 1, 2,10}
        };
        double[] b1 = { 18, 25, 35 };

        Console.WriteLine("A1 diagonal dominance: " + HasDiagonalDominance(A1));
        Console.WriteLine("Seidel A1, eps=1e-6:");
        var seidelA1 = Seidel(A1, b1, 1e-6);
        Console.WriteLine($"answer: {Vec(seidelA1.x)}, steps={seidelA1.steps}");

        double[,] A2 =
        {
            {3,1,1},
            {1,3,1},
            {1,1,3}
        };
        double[] b2 = { 8, 10, 12 };

        double[,] A3 =
        {
            {3,1},
            {1,4}
        };
        double[] b3 = { 5, 9 };

        Compare("system1", A1, b1);
        Compare("system2", A2, b2);
        Compare("system3", A3, b3);

        double[,] As =
        {
            { 2,10,1},
            {10, 1,2},
            { 1, 2,10}
        };
        double[] bs = { 25, 18, 35 };

        Console.WriteLine("swapped diagonal dominance: " + HasDiagonalDominance(As));
        Console.WriteLine("Seidel swapped, maxSteps=10:");
        var sw = Seidel(As, bs, 1e-6, 10);
        Console.WriteLine($"swapped steps={sw.steps} (ожидался разлёт)");

        Console.WriteLine("eps test for A1:");
        foreach (var eps in new[] { 1e-2, 1e-4, 1e-6 })
        {
            var s = Seidel(A1, b1, eps, 100, false);
            var j = Jacobi(A1, b1, eps, 100, false);
            Console.WriteLine($"eps={eps:E0}: Seidel={s.steps}, Jacobi={j.steps}");
        }
    }
}
