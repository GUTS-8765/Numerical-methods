using System;

namespace Integrator
{
    internal class Program
    {
        static double LeftRect(Func<double, double> f, double a, double b, int n)
        {
            double h = (b - a) / n, s = 0;
            for (int i = 0; i < n; i++) s += f(a + i * h);
            return h * s;
        }

        static double RightRect(Func<double, double> f, double a, double b, int n)
        {
            double h = (b - a) / n, s = 0;
            for (int i = 1; i <= n; i++) s += f(a + i * h);
            return h * s;
        }
        static double MidRect(Func<double, double> f, double a, double b, int n)
        {
            double h = (b - a) / n, s = 0;
            for (int i = 0; i < n; i++) s += f(a + (i + 0.5) * h);
            return h * s;
        }
        static double Trapeze(Func<double, double> f, double a, double b, int n)
        {
            double h = (b - a) / n, s = f(a) + f(b);
            for (int i = 1; i < n; i++) s += 2 * f(a + i * h);
            return h * s / 2;
        }

        static double Simpson(Func<double, double> f, double a, double b, int n)
        {
            if (n % 2 != 0)
                throw new ArgumentException("Число разбиений n для метода Симпсона должно быть чётным.", nameof(n));

            double h = (b - a) / n, s = f(a) + f(b);
            for (int i = 1; i < n; i++) s += f(a + i * h) * (i % 2 == 0 ? 2 : 4);
            return h * s / 3;
        }

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== ЧАСТЬ 1. Контрольный прогон: f(x) = 4/(1+x^2) на [0; 1], n = 10 ===");
            Func<double, double> fPi = x => 4.0 / (1.0 + x * x);
            int nCtrl = 10;

            double left = LeftRect(fPi, 0, 1, nCtrl);
            double right = RightRect(fPi, 0, 1, nCtrl);
            double mid = MidRect(fPi, 0, 1, nCtrl);
            double trap = Trapeze(fPi, 0, 1, nCtrl);
            double simp = Simpson(fPi, 0, 1, nCtrl);

            Console.WriteLine($"левые    {left:F6}  ошибка {Math.Abs(left - Math.PI):F6} (перебор: {left - Math.PI:F3})");
            Console.WriteLine($"правые   {right:F6}  ошибка {Math.Abs(right - Math.PI):F6} (недобор: {Math.PI - right:F3})");
            Console.WriteLine($"средние  {mid:F6}  ошибка {Math.Abs(mid - Math.PI):F6}");
            Console.WriteLine($"трапеции {trap:F6}  ошибка {Math.Abs(trap - Math.PI):F6}");
            Console.WriteLine($"Симпсон  {simp:F9}  ошибка {Math.Abs(simp - Math.PI):E2}");
            Console.WriteLine();

            Console.WriteLine("=== Проверка на полиноме: f(x) = x^3 на [0; 1], n = 2 ===");
            Func<double, double> fCube = x => x * x * x;
            double exactCube = 0.25;

            double midC = MidRect(fCube, 0, 1, 2);
            double trapC = Trapeze(fCube, 0, 1, 2);
            double simpC = Simpson(fCube, 0, 1, 2);

            Console.WriteLine($"средние  {midC:F5}   ошибка {Math.Abs(midC - exactCube):F5}");
            Console.WriteLine($"трапеции {trapC:F5}   ошибка {Math.Abs(trapC - exactCube):F5}");
            Console.WriteLine($"Симпсон  {simpC:F9}   точность (|S - 0.25| < 1e-12): {Math.Abs(simpC - exactCube) < 1e-12}");
            Console.WriteLine();

            Func<double, double> fGauss = x => Math.Exp(-x * x);
            const double exactGauss = 0.746824132812427; // 0.746824133

            Console.WriteLine("=== ЧАСТЬ 2.1. Сходимость при удвоении n для exp(-x^2) на [0; 1] ===");
            Console.WriteLine($"{"n",-5} | {"Трапеции",-11} | {"Ош. трап.",-10} | {"Симпсон",-11} | {"Ош. Симпс.",-10} | {"Падение (Т / С)"}");
            Console.WriteLine(new string('-', 72));

            int[] ns = { 10, 20, 40, 80, 160 };
            double prevT = 0, prevS = 0;

            foreach (int n in ns)
            {
                double tVal = Trapeze(fGauss, 0, 1, n);
                double sVal = Simpson(fGauss, 0, 1, n);
                double et = Math.Abs(tVal - exactGauss);
                double es = Math.Abs(sVal - exactGauss);

                string drop = n == 10 ? "-" : $"{prevT / et:F1} / {prevS / es:F1}";
                Console.WriteLine($"{n,-5} | {tVal,-11:F9} | {et,-10:E2} | {sVal,-11:F9} | {es,-10:E2} | {drop}");

                prevT = et;
                prevS = es;
            }
            Console.WriteLine();
            Console.WriteLine("=== ЧАСТЬ 2.2. Поиск минимального n для допуска eps = 1e-6 ===");
            double eps = 1e-6;

            int nTrap = 2;
            double resTrap = 0;
            while (true)
            {
                resTrap = Trapeze(fGauss, 0, 1, nTrap);
                if (Math.Abs(resTrap - exactGauss) < eps) break;
                nTrap++;
            }

            int nSimp = 2;
            double resSimp = 0;
            while (true)
            {
                resSimp = Simpson(fGauss, 0, 1, nSimp);
                if (Math.Abs(resSimp - exactGauss) < eps) break;
                nSimp += 2; 
            }

            Console.WriteLine($"Трапеции: минимальное n = {nTrap}, I = {resTrap:F9}, ошибка = {Math.Abs(resTrap - exactGauss):E2}");
            Console.WriteLine($"Симпсон:  минимальное n = {nSimp}, I = {resSimp:F9}, ошибка = {Math.Abs(resSimp - exactGauss):E2}");
        }
    }
}
