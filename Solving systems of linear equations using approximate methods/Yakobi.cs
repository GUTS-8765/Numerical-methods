using System;
using System.Globalization;

class Program
{
    static void ValidateInput(double[,] A, double[] b, double eps, int maxSteps)
    {
        if (A == null) throw new ArgumentNullException(nameof(A));
        if (b == null) throw new ArgumentNullException(nameof(b));

        int n = b.Length;

        if (A.GetLength(0) != n || A.GetLength(1) != n)
            throw new ArgumentException(
                "Матрица A должна быть квадратной n×n, где n = b.Length.");

        if (eps <= 0)
            throw new ArgumentOutOfRangeException(nameof(eps), "eps должно быть > 0.");

        if (maxSteps <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxSteps), "maxSteps должно быть > 0.");

        for (int i = 0; i < n; i++)
        {
            if (A[i, i] == 0)
                throw new ArgumentException(
                    $"Нулевой диагональный элемент A[{i},{i}]. Метод Якоби без перестановки строк неприменим.");
        }
    }

    static double[] JacobiStep(double[,] A, double[] b, double[] x)
    {
        int n = b.Length;
        double[] next = new double[n];

        for (int i = 0; i < n; i++)
        {
            double s = 0;

            for (int j = 0; j < n; j++)
                if (j != i)
                    s += A[i, j] * x[j];

            next[i] = (b[i] - s) / A[i, i];
        }

        return next;
    }

    static (double[] x, int steps) Jacobi(
        double[,] A,
        double[] b,
        double eps,
        int maxSteps = 100,
        bool printTable = true)
    {
        ValidateInput(A, b, eps, maxSteps);

        int n = b.Length;
        double[] x = new double[n];

        if (printTable)
        {
            Console.Write(" k");

            for (int i = 0; i < n; i++)
                Console.Write(("x" + i).PadLeft(12));

            Console.WriteLine("d".PadLeft(14));
        }

        for (int k = 1; k <= maxSteps; k++)
        {
            double[] next = JacobiStep(A, b, x);

            double d = 0;

            for (int i = 0; i < n; i++)
                d = Math.Max(d, Math.Abs(next[i] - x[i]));

            x = next;

            if (printTable)
            {
                Console.Write($"{k,2}");

                for (int i = 0; i < n; i++)
                    Console.Write($"{x[i],12:F5}");

                Console.WriteLine($"{d,14:E1}");
            }

            if (double.IsNaN(d) || double.IsInfinity(d))
                return (x, -2);

            if (d < eps)
                return (x, k);
        }

        return (x, -1);
    }

    static void PrintVector(string name, double[] v)
    {
        Console.Write(name + " = (");

        for (int i = 0; i < v.Length; i++)
        {
            Console.Write($"{v[i]:F8}");

            if (i < v.Length - 1)
                Console.Write("; ");
        }

        Console.WriteLine(")");
    }

    static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        Console.WriteLine("=== 1. Рабочая система ===");

        double[,] A1 =
        {
            {10, 1, 2},
            {2, 10, 1},
            {1, 2, 10}
        };

        double[] b1 = { 18, 25, 35 };

        var r1 = Jacobi(A1, b1, 1e-6, 100);
        PrintVector("Ответ", r1.x);
        Console.WriteLine($"Итераций: {r1.steps}");

        Console.WriteLine("\n=== 2. Цена точности ===");

        foreach (double eps in new[] { 1e-2, 1e-4, 1e-6 })
        {
            var rr = Jacobi(A1, b1, eps, 100, printTable: false);
            Console.WriteLine($"eps={eps:E0}: steps={rr.steps}");
        }

        Console.WriteLine("\n=== 3. Разлёт: переставленная система ===");

        double[,] A3 =
        {
            {1, 3},
            {5, 1}
        };

        double[] b3 = { 14, 14 };

        var r3 = Jacobi(A3, b3, 1e-6, 10, printTable: false);

        PrintVector("Последнее приближение", r3.x);
        Console.WriteLine($"steps = {r3.steps} (-1 — лимит исчерпан, -2 — NaN/Inf)");

        Console.WriteLine("\n=== 4. Своя система ===");

        double[,] A4 =
        {
            {10,  1, -2},
            {-2, 10,  1},
            { 1, -1, 10}
        };

        double[] b4 = { 13, -11, 33 };

        var r4 = Jacobi(A4, b4, 1e-6, 100);
        PrintVector("Ответ", r4.x);
        Console.WriteLine($"Итераций: {r4.steps}");
    }
}
