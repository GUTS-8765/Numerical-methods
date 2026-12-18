using System;
using System.Globalization;
using System.Linq;

namespace SplineInterpolation
{
    internal class Program
    {
        static int PieceIndex(double[] xs, double x)
        {
            int i = 0;
            while (i < xs.Length - 2 && x > xs[i + 1]) i++;
            return i;
        }

        static double LinearSpline(double[] xs, double[] ys, double x)
        {
            int i = PieceIndex(xs, x);
            double k = (ys[i + 1] - ys[i]) / (xs[i + 1] - xs[i]);
            return ys[i] + k * (x - xs[i]);
        }
        static double[] Gauss(double[] a, double[] r)
        {
            int n = r.Length;
            double[,] m = new double[n, n + 1];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++) m[i, j] = a[i * n + j];
                m[i, n] = r[i];
            }

            for (int k = 0; k < n; k++)
            {
                int maxRow = k;
                for (int i = k + 1; i < n; i++)
                    if (Math.Abs(m[i, k]) > Math.Abs(m[maxRow, k])) maxRow = i;

                for (int j = k; j <= n; j++)
                {
                    double tmp = m[k, j];
                    m[k, j] = m[maxRow, j];
                    m[maxRow, j] = tmp;
                }

                for (int i = k + 1; i < n; i++)
                {
                    double factor = m[i, k] / m[k, k];
                    for (int j = k; j <= n; j++)
                        m[i, j] -= factor * m[k, j];
                }
            }
            double[] res = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                double sum = 0;
                for (int j = i + 1; j < n; j++) sum += m[i, j] * res[j];
                res[i] = (m[i, n] - sum) / m[i, i];
            }
            return res;
        }
        static double[] SolveM(double[] xs, double[] ys)
        {
            int n = xs.Length - 1;
            double[] h = new double[n];
            for (int i = 0; i < n; i++) h[i] = xs[i + 1] - xs[i];
            int m = n - 1;
            double[] a = new double[m * m], r = new double[m];
            for (int i = 0; i < m; i++)
            {
                if (i > 0) a[i * m + i - 1] = h[i];
                a[i * m + i] = 2 * (h[i] + h[i + 1]);
                if (i < m - 1) a[i * m + i + 1] = h[i + 1];
                r[i] = 6 * ((ys[i + 2] - ys[i + 1]) / h[i + 1]
                            - (ys[i + 1] - ys[i]) / h[i]);
            }
            double[] mi = Gauss(a, r);
            double[] M = new double[n + 1];
            M[0] = 0; M[n] = 0;
            for (int i = 0; i < m; i++) M[i + 1] = mi[i];
            return M;
        }
        static (double[] b, double[] c, double[] d) GetCubicCoeffs(double[] xs, double[] ys, double[] M)
        {
            int n = xs.Length - 1;
            double[] h = new double[n], b = new double[n], c = new double[n], d = new double[n];
            for (int i = 0; i < n; i++)
            {
                h[i] = xs[i + 1] - xs[i];
                b[i] = (ys[i + 1] - ys[i]) / h[i] - h[i] * (2 * M[i] + M[i + 1]) / 6.0;
                c[i] = M[i] / 2.0;
                d[i] = (M[i + 1] - M[i]) / (6.0 * h[i]);
            }
            return (b, c, d);
        }

        static double CubicValue(double[] xs, double[] ys, double[] M, double x)
        {
            var (b, c, d) = GetCubicCoeffs(xs, ys, M);
            int j = PieceIndex(xs, x);
            double t = x - xs[j];
            return ys[j] + b[j] * t + c[j] * t * t + d[j] * t * t * t;
        }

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
        static void Main()
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            Console.WriteLine("=== ЧАСТЬ 1. ЛОМАНАЯ ===");
            double[] xs1 = { 1, 3, 5 };
            double[] ys1 = { 2, 6, 4 };

            for (int i = 0; i < xs1.Length - 1; i++)
            {
                double k = (ys1[i + 1] - ys1[i]) / (xs1[i + 1] - xs1[i]);
                Console.WriteLine($"Кусок [{xs1[i]}; {xs1[i + 1]}]: наклон k = {k}, формула s = {ys1[i]} + ({k})*(x - {xs1[i]})");
            }
            Console.WriteLine($"В узлах: {LinearSpline(xs1, ys1, 1)}, {LinearSpline(xs1, ys1, 3)}, {LinearSpline(xs1, ys1, 5)}");
            Console.WriteLine($"За краем LinearSpline(7) = {LinearSpline(xs1, ys1, 7)} (экстраполяция без предупреждения)");

            Console.WriteLine("\n=== ЧАСТЬ 2. КУБИЧЕСКИЙ СПЛАЙН ===");
            double[] M1 = SolveM(xs1, ys1);
            Console.WriteLine($"M = [{string.Join("; ", M1.Select(v => v.ToString("F4")))}]");
            var (b1, c1, d1) = GetCubicCoeffs(xs1, ys1, M1);
            for (int i = 0; i < b1.Length; i++)
                Console.WriteLine($"Кусок S{i}: y={ys1[i]}, b={b1[i]:F4}, c={c1[i]:F4}, d={d1[i]:F4}");

            Console.WriteLine($"CubicValue в узлах (1, 3, 5): {CubicValue(xs1, ys1, M1, 1):F4}; {CubicValue(xs1, ys1, M1, 3):F4}; {CubicValue(xs1, ys1, M1, 5):F4}");

            double tLeft = 3.0 - xs1[0];
            double valLeft = ys1[0] + b1[0] * tLeft + c1[0] * tLeft * tLeft + d1[0] * tLeft * tLeft * tLeft;
            double slopeLeft = b1[0] + 2 * c1[0] * tLeft + 3 * d1[0] * tLeft * tLeft;
            double curvLeft = 2 * c1[0] + 6 * d1[0] * tLeft;

            double valRight = ys1[1];
            double slopeRight = b1[1];
            double curvRight = 2 * c1[1];

            Console.WriteLine($"Склейка в узле 3 (кубический): значение {valLeft:F4} и {valRight:F4}, наклон {slopeLeft:F4} и {slopeRight:F4}, кривизна {curvLeft:F4} и {curvRight:F4}");
            Console.WriteLine($"Склейка в узле 3 (ломаная): наклон слева = {(ys1[1] - ys1[0]) / (xs1[1] - xs1[0])}, справа = {(ys1[2] - ys1[1]) / (xs1[2] - xs1[1])}");

            Console.WriteLine("\nСетка 1.0 - 7.0 (шаг 0.5):");
            Console.WriteLine("  x  | Ломаная | Кубический | Ньютон  | Ньютон - Ломаная");
            double[] diagN1 = Diagonal(xs1, ys1);
            for (double x = 1.0; x <= 7.001; x += 0.5)
            {
                double lin = LinearSpline(xs1, ys1, x);
                double cub = CubicValue(xs1, ys1, M1, x);
                double newt = Newton(xs1, diagN1, x);
                Console.WriteLine($"{x,4:F1} | {lin,7:F4} | {cub,10:F4} | {newt,7:F4} | {newt - lin,16:F4}");
            }

            Console.WriteLine("\n=== ЧАСТЬ 3. ОХОТА НА sin(x) ===");
            double[] xsSin = { 0.0, 0.5, 1.0 };
            double[] ysSin = xsSin.Select(Math.Sin).ToArray();
            Console.WriteLine($"Значения sin: {string.Join("; ", ysSin.Select(v => v.ToString("F6")))}");
            Console.WriteLine($"Наклоны ломаной: {(ysSin[1] - ysSin[0]) / 0.5:F6} и {(ysSin[2] - ysSin[1]) / 0.5:F6}");

            double[] diagSin = Diagonal(xsSin, ysSin);
            Console.WriteLine($"Разности Ньютона: {string.Join("; ", diagSin.Select(v => v.ToString("F6")))}");

            double[] mSin = SolveM(xsSin, ysSin);
            Console.WriteLine($"Кубический сплайн M1 = {mSin[1]:F6}");

            Console.WriteLine("\nЗамер ошибок на сетке 1.0 - 5.0 (шаг 0.5):");
            Console.WriteLine("  x  |  sin(x) | |Ломаная-sin| | |Кубич.-sin| | |Ньютон-sin|");
            double maxErrLin = -1, maxXLin = 0;
            double maxErrCub = -1, maxXCub = 0;
            double maxErrNewt = -1, maxXNewt = 0;

            for (double x = 1.0; x <= 5.001; x += 0.5)
            {
                double exact = Math.Sin(x);
                double errLin = Math.Abs(LinearSpline(xsSin, ysSin, x) - exact);
                double errCub = Math.Abs(CubicValue(xsSin, ysSin, mSin, x) - exact);
                double errNewt = Math.Abs(Newton(xsSin, diagSin, x) - exact);
                if (errLin > maxErrLin) { maxErrLin = errLin; maxXLin = x; }
                if (errCub > maxErrCub) { maxErrCub = errCub; maxXCub = x; }
                if (errNewt > maxErrNewt) { maxErrNewt = errNewt; maxXNewt = x; }
                Console.WriteLine($"{x,4:F1} | {exact,7:F4} | {errLin,13:F4} | {errCub,12:F4} | {errNewt,12:F4}");
            }
            Console.WriteLine($"Максимумы ошибок: Ломаная = {maxErrLin:F4} (x={maxXLin:F1}), Кубический = {maxErrCub:F4} (x={maxXCub:F1}), Ньютон = {maxErrNewt:F4} (x={maxXNewt:F1})");
            Console.WriteLine("\n=== ЭФФЕКТ ЧЕТВЁРТОГО УЗЛА (x = 1.5) ===");
            double[] xsSin4 = { 0.0, 0.5, 1.0, 1.5 };
            double[] ysSin4 = xsSin4.Select(Math.Sin).ToArray();
            double[] diagSin4 = Diagonal(xsSin4, ysSin4);
            double kNew = (ysSin4[3] - ysSin4[2]) / (xsSin4[3] - xsSin4[2]);
            Console.WriteLine($"Новый кусок ломаной на [1.0; 1.5]: наклон k = {kNew:F6}");
            double maxErrLin4 = -1, maxXLin4 = 0, maxErrNewt4 = -1;
            Console.WriteLine("  x  | |Ломаная-sin| (3 -> 4 узла) | |Ньютон-sin| (3 -> 4 узла)");
            for (double x = 1.0; x <= 1.501; x += 0.1)
            {
                double exact = Math.Sin(x);
                double eL3 = Math.Abs(LinearSpline(xsSin, ysSin, x) - exact);
                double eL4 = Math.Abs(LinearSpline(xsSin4, ysSin4, x) - exact);
                double eN3 = Math.Abs(Newton(xsSin, diagSin, x) - exact);
                double eN4 = Math.Abs(Newton(xsSin4, diagSin4, x) - exact);
                if (eL4 > maxErrLin4) { maxErrLin4 = eL4; maxXLin4 = x; }
                if (eN4 > maxErrNewt4) { maxErrNewt4 = eN4; }
                Console.WriteLine($"{x,4:F1} |     {eL3:F4} -> {eL4:F4}        |     {eN3:F4} -> {eN4:F4}");
            }
            Console.WriteLine($"Новый максимум на [1.0; 1.5]: Ломаная = {maxErrLin4:F4} (x={maxXLin4:F1}), Ньютон = {maxErrNewt4:F4}");
        }
    }
}
