using System;
using System.Globalization;

class Program
{
ы
    static double[] Basis(double[] xs, double x)
    {
        double[] li = new double[xs.Length];

        for (int i = 0; i < xs.Length; i++)
        {
            li[i] = 1.0;

            for (int j = 0; j < xs.Length; j++)
            {
                if (j != i) 
                    li[i] *= (x - xs[j]) / (xs[i] - xs[j]);
            }
        }

        return li;
    }

    static double Lagrange(double[] xs, double[] ys, double x)
    {
        double[] li = Basis(xs, x);
        double p = 0.0;

        for (int i = 0; i < xs.Length; i++)
            p += ys[i] * li[i];

        return p;
    }

    static void PrintBasis(double[] xs, double x)
    {
        double[] li = Basis(xs, x);
        double sum = 0.0;

        for (int i = 0; i < li.Length; i++)
        {
            Console.WriteLine($"  l{i}({x:F6}) = {li[i]:F6}");
            sum += li[i];
        }

        Console.WriteLine($"  sum l_i = {sum:F6}");
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        Console.WriteLine("=== Часть 1. Задание 1: базис и P(3) ===");
        double[] xs1 = { 1, 2, 4 };
        double[] ys1 = { 3.5, 4.6, 6.7 };

        PrintBasis(xs1, 3.0);
        Console.WriteLine($"  P(3) = {Lagrange(xs1, ys1, 3.0):F6}");

        Console.WriteLine("\n=== Часть 1. Задание 2: проверка в узлах ===");
        for (int i = 0; i < xs1.Length; i++)
        {
            double diff = Lagrange(xs1, ys1, xs1[i]) - ys1[i];
            Console.WriteLine($"  P({xs1[i]}) - y[{i}] = {diff:E3}");
        }

        Console.WriteLine("\n=== Часть 1. Задание 3: парабола x^2 ===");
        double[] xs2 = { 2, 3, 5 };
        double[] ys2 = { 4, 9, 25 };
        double[] checkX = { 2.5, 3.8, 4.4 };

        foreach (double x in checkX)
        {
            double p = Lagrange(xs2, ys2, x);
            Console.WriteLine($"  x={x:F1}: P={p:F6}, x^2={x * x:F6}, diff={p - x * x:E3}");
        }

        Console.WriteLine("\n=== Часть 2. Задание 1: четвёртая точка (6; 9.8) ===");
        double[] xs3 = { 1, 2, 4 };
        double[] ys3 = { 3.5, 4.6, 6.7 };

        double[] xs4 = { 1, 2, 4, 6 };
        double[] ys4 = { 3.5, 4.6, 6.7, 9.8 };

        double[] points = { 1.5, 2.5, 3.0, 3.5, 5.0 };

        Console.WriteLine("  x       P3        P4        P4-P3");
        foreach (double x in points)
        {
            double p3 = Lagrange(xs3, ys3, x);
            double p4 = Lagrange(xs4, ys4, x);
            Console.WriteLine($"  {x,4:F1}  {p3,9:F6} {p4,9:F6} {p4 - p3,9:F6}");
        }
        Console.WriteLine("\n=== Часть 2. Задание 2: sin, 3 узла 0; 0.5; 1 ===");
        double[] xsSin3 = { 0.0, 0.5, 1.0 };
        double[] ysSin3 =
        {
            Math.Sin(xsSin3[0]),
            Math.Sin(xsSin3[1]),
            Math.Sin(xsSin3[2])
        };

        double max3 = 0.0;

        Console.WriteLine("  x     P(x)      sin(x)    |P-sin|");
        for (int k = 0; k <= 10; k++)
        {
            double x = k * 0.1;
            double p = Lagrange(xsSin3, ysSin3, x);
            double err = Math.Abs(p - Math.Sin(x));
            max3 = Math.Max(max3, err);

            Console.WriteLine($"  {x:F1}  {p:F8}  {Math.Sin(x):F8}  {err:F6}");
        }

        Console.WriteLine($"  max |P-sin| на [0;1] = {max3:F6}");

        Console.WriteLine("\n=== Часть 2. Задание 3: sin, 4 узла 0; 0.5; 1; 1.5 ===");
        double[] xsSin4 = { 0.0, 0.5, 1.0, 1.5 };
        double[] ysSin4 =
        {
            Math.Sin(xsSin4[0]),
            Math.Sin(xsSin4[1]),
            Math.Sin(xsSin4[2]),
            Math.Sin(xsSin4[3])
        };

        double max4 = 0.0;

        Console.WriteLine("  x     |P3-sin|  |P4-sin|");
        for (int k = 0; k <= 10; k++)
        {
            double x = k * 0.1;
            double e3 = Math.Abs(Lagrange(xsSin3, ysSin3, x) - Math.Sin(x));
            double e4 = Math.Abs(Lagrange(xsSin4, ysSin4, x) - Math.Sin(x));

            max4 = Math.Max(max4, e4);
            Console.WriteLine($"  {x:F1}  {e3:F6}  {e4:F6}");
        }

        Console.WriteLine($"  max |P4-sin| на [0;1] = {max4:F6}");

        double x14 = 1.4;
        double e3_14 = Math.Abs(Lagrange(xsSin3, ysSin3, x14) - Math.Sin(x14));
        double e4_14 = Math.Abs(Lagrange(xsSin4, ysSin4, x14) - Math.Sin(x14));

        Console.WriteLine($"  x=1.4: |P3-sin| = {e3_14:F6}, |P4-sin| = {e4_14:F6}");
    }
}
