using System;
using System.Globalization;
using System.Linq;
namespace NewtonInterpolation
{
    internal class Program
    {
        static double[] Diagonal(double[] xs, double[] ys)
        {
            int n = xs.Length;
            double[] d = (double[])ys.Clone();
            for (int k = 0; k < n - 1; k++)
                for (int i = n - 1; i > k; i--)
                    d[i] = (d[i] - d[i - 1]) / (xs[i] - xs[i - k - 1]);
            return d;
        }
        static double Newton(double[] xs, double[] d, double x)
        {
            double p = 0, w = 1;
            for (int k = 0; k < d.Length; k++)
            {
                p += d[k] * w;
                w *= (x - xs[k]);
            }
            return p;
        }

        static double[] AddPoint(double[] xs, double[] d, double xNew, double yNew)
        {
            double p = 0, w = 1;
            for (int k = 0; k < d.Length; k++)
            {
                p += d[k] * w;
                w *= (xNew - xs[k]);
            }
            double[] nd = new double[d.Length + 1];
            Array.Copy(d, nd, d.Length);
            nd[d.Length] = (yNew - p) / w;
            return nd;
        }
        static string FormatArray(double[] arr)
        {
            return string.Join("; ", arr.Select(v => v.ToString("F4", CultureInfo.InvariantCulture)));
        }
        static double RungeFunc(double x) => 1.0 / (1.0 + x * x);

        static void Main()
        {
            Console.WriteLine("=== ЧАСТЬ 1. ПЕРВЫЙ ПРОГОН ===");
            double[] xs1 = { 1, 3, 5 };
            double[] ys1 = { 2, 6, 4 };
            double[] d1 = Diagonal(xs1, ys1);

            Console.WriteLine($"Диагональ разностей: {FormatArray(d1)}");
            Console.WriteLine($"P(2) = {Newton(xs1, d1, 2):F4}");
            Console.WriteLine($"P(4) = {Newton(xs1, d1, 4):F4}");
            Console.WriteLine($"P(6) = {Newton(xs1, d1, 6):F4}");

            double[] nodeDiffs1 = new double[xs1.Length];
            for (int i = 0; i < xs1.Length; i++)
                nodeDiffs1[i] = Newton(xs1, d1, xs1[i]) - ys1[i];
            Console.WriteLine($"Разности в узлах P(xs[i]) - ys[i]: {FormatArray(nodeDiffs1)}");

            Console.WriteLine("\n--- Наращивание точкой (6; 3) ---");
            double[] d1New = AddPoint(xs1, d1, 6, 3);
            double[] xs1New = { 1, 3, 5, 6 };

            Console.WriteLine($"Новая диагональ: {FormatArray(d1New)}");
            Console.WriteLine($"P4 в старых узлах (1, 3, 5): {Newton(xs1New, d1New, 1):F4}; {Newton(xs1New, d1New, 3):F4}; {Newton(xs1New, d1New, 5):F4}");
            Console.WriteLine($"P4(2) = {Newton(xs1New, d1New, 2):F4}, P4(4) = {Newton(xs1New, d1New, 4):F4}, P4(6) = {Newton(xs1New, d1New, 6):F4}");

            Console.WriteLine("\n=== ВТОРОЙ ПРОГОН ===");
            double[] xs2 = { 1, 2, 4 };
            double[] ys2 = { 3.5, 4.6, 6.7 };
            double[] d2 = Diagonal(xs2, ys2);

            Console.WriteLine($"Диагональ: {FormatArray(d2)}");
            Console.WriteLine($"P(3) = {Newton(xs2, d2, 3):F4}");

            
            Console.WriteLine("\n=== ЧАСТЬ 2. ЭКСПЕРИМЕНТ 1: ЧЕТВЁРТАЯ ТОЧКА (6; 9.8) ===");
            double[] d2New = AddPoint(xs2, d2, 6, 9.8);
            double[] xs2New = { 1, 2, 4, 6 };
            Console.WriteLine($"Новая диагональ: {FormatArray(d2New)}");

            double[] testPoints = { 1.5, 3.0, 3.5, 5.0 };
            foreach (double x in testPoints)
            {
                double p3 = Newton(xs2, d2, x);
                double p4 = Newton(xs2New, d2New, x);
                Console.WriteLine($"x = {x:F1}: P3 = {p3:F4} -> P4 = {p4:F4}");
            }
            Console.WriteLine($"Проверка нового узла P4(6) = {Newton(xs2New, d2New, 6):F4}");
            Console.WriteLine("\n=== ЧАСТЬ 2. ЭКСПЕРИМЕНТ 2: ПОРЯДОК УЗЛОВ ===");
            double[] xsPerm = { 4, 1, 2 };
            double[] ysPerm = { 6.7, 3.5, 4.6 };
            double[] dPerm = Diagonal(xsPerm, ysPerm);
            Console.WriteLine($"Диагональ после перестановки: {FormatArray(dPerm)}");
            Console.WriteLine($"P(3) после перестановки = {Newton(xsPerm, dPerm, 3):F4}");

            Console.WriteLine("\n=== ЧАСТЬ 2. ЭКСПЕРИМЕНТ 3: ОХОТА (ФЕНОМЕН РУНГЕ) ===");
            int[] ns = { 5, 7, 9, 11, 13, 15, 17, 19, 21 };
            foreach (int n in ns)
            {
                double[] rx = new double[n];
                double[] ry = new double[n];
                double step = 10.0 / (n - 1);
                for (int i = 0; i < n; i++)
                {
                    rx[i] = -5.0 + i * step;
                    ry[i] = RungeFunc(rx[i]);
                }

                double[] rd = Diagonal(rx, ry);
                double maxErr = -1;
                double maxX = 0;

                for (int j = 0; j <= 200; j++) 
                {
                    double x = -5.0 + j * 0.05;
                    double err = Math.Abs(Newton(rx, rd, x) - RungeFunc(x));
                    if (err > maxErr)
                    {
                        maxErr = err;
                        maxX = x;
                    }
                }
                Console.WriteLine($"n = {n,2}: max |P(x) - f(x)| = {maxErr:F4} в точке x = {maxX:F2}");
            }
        }
    }
}
