using System;

class Counter
{
    private readonly Func<double, double> _f;
    public int Count { get; private set; }

    public Counter(Func<double, double> f) => _f = f;

    public double Eval(double x)
    {
        Count++;
        return _f(x);
    }

    public void Reset() => Count = 0;
}

class Program
{
    static double LeftRect(Func<double, double> f, double a, double b, int n)
    {
        double h = (b - a) / n;
        double s = 0;
        for (int i = 0; i < n; i++) s += f(a + i * h);
        return s * h;
    }

    static double MidRect(Func<double, double> f, double a, double b, int n)
    {
        double h = (b - a) / n;
        double s = 0;
        for (int i = 0; i < n; i++) s += f(a + (i + 0.5) * h);
        return s * h;
    }

    static double Trapezoid(Func<double, double> f, double a, double b, int n)
    {
        double h = (b - a) / n;
        double s = (f(a) + f(b)) / 2;
        for (int i = 1; i < n; i++) s += f(a + i * h);
        return s * h;
    }

    static double Simpson(Func<double, double> f, double a, double b, int n)
    {
        if (n % 2 != 0) throw new ArgumentException("n must be even");
        double h = (b - a) / n;
        double s = f(a) + f(b);
        for (int i = 1; i < n; i++) s += f(a + i * h) * (i % 2 == 0 ? 2 : 4);
        return s * h / 3;
    }

    static double Gauss2(Func<double, double> f, double a, double b, int m)
    {
        const double t = 0.5773502692;
        double h = (b - a) / m;
        double s = 0;
        for (int k = 0; k < m; k++)
        {
            double c = a + (k + 0.5) * h, half = h / 2;
            s += f(c - half * t) + f(c + half * t);
        }
        return s * h / 2;
    }

    static double Gauss3(Func<double, double> f, double a, double b, int m)
    {
        const double t = 0.7745966692414834;
        const double w1 = 5.0 / 9.0, w0 = 8.0 / 9.0;
        double h = (b - a) / m;
        double s = 0;
        for (int k = 0; k < m; k++)
        {
            double c = a + (k + 0.5) * h, half = h / 2;
            s += w1 * f(c - half * t) + w0 * f(c) + w1 * f(c + half * t);
        }
        return s * h / 2;
    }

    static int FindMinN(Func<Func<double, double>, double, double, int, double> method, Func<double, double> f, double a, double b, double exact, double tol)
    {
        int n = 2;
        while (Math.Abs(method(f, a, b, n) - exact) >= tol) n *= 2;
        int left = n / 2, right = n;
        while (left < right)
        {
            int mid = left + (right - left) / 2;
            if (Math.Abs(method(f, a, b, mid) - exact) < tol) right = mid;
            else left = mid + 1;
        }
        return left;
    }

    static void Main()
    {
        int[] ns = { 10, 20, 40, 80 };

        Console.WriteLine("=== ЗАДАНИЕ 1: x^2 на [0; 1], n = 10 ===");
        double ex1 = 1.0 / 3.0;
        double eLeft = Math.Abs(LeftRect(x => x * x, 0, 1, 10) - ex1);
        double eMid = Math.Abs(MidRect(x => x * x, 0, 1, 10) - ex1);
        double eTrap = Math.Abs(Trapezoid(x => x * x, 0, 1, 10) - ex1);
        Console.WriteLine($"Левые:    {LeftRect(x => x * x, 0, 1, 10):F6} | ошибка: {eLeft:E2}");
        Console.WriteLine($"Средние:  {MidRect(x => x * x, 0, 1, 10):F6} | ошибка: {eMid:E2}");
        Console.WriteLine($"Трапеции: {Trapezoid(x => x * x, 0, 1, 10):F6} | ошибка: {eTrap:E2}");
        Console.WriteLine($"Отношение ошибок трапеции/средние: {eTrap / eMid:F2}");

        Console.WriteLine("\n=== ЗАДАНИЕ 2: sin(x) на [0; pi], средние и трапеции ===");
        double exSin = 2.0;
        double prevM = 0, prevT = 0;
        foreach (int n in ns)
        {
            double vm = MidRect(Math.Sin, 0, Math.PI, n);
            double vt = Trapezoid(Math.Sin, 0, Math.PI, n);
            double em = Math.Abs(vm - exSin);
            double et = Math.Abs(vt - exSin);
            string rm = prevM == 0 ? "—" : $"{prevM / em:F1}";
            string rt = prevT == 0 ? "—" : $"{prevT / et:F1}";
            Console.WriteLine($"n={n,-2} | Средние: {vm:F8} ({em:E2}, x{rm}) | Трапеции: {vt:F8} ({et:E2}, x{rt})");
            prevM = em; prevT = et;
        }

        Console.WriteLine("\n=== ЗАДАНИЕ 3: Левые против трапеций ===");
        foreach (int n in new[] { 10, 20, 40 })
        {
            Console.WriteLine($"sin n={n,-2} | Левые: {LeftRect(Math.Sin, 0, Math.PI, n):F12} | Трапеции: {Trapezoid(Math.Sin, 0, Math.PI, n):F12}");
        }
        double prevL = 0;
        foreach (int n in ns)
        {
            double el = Math.Abs(LeftRect(x => x * x, 0, 1, n) - ex1);
            string rl = prevL == 0 ? "—" : $"{prevL / el:F2}";
            Console.WriteLine($"x^2 n={n,-2} | Левые ошибка: {el:E2} (падение: x{rl})");
            prevL = el;
        }

        Console.WriteLine("\n=== ЗАДАНИЕ 4: Минимальное n для ошибки < 1e-6 ===");
        var cSin = new Counter(Math.Sin);
        int minMidN = FindMinN(MidRect, Math.Sin, 0, Math.PI, exSin, 1e-6);
        cSin.Reset(); double valMinMid = MidRect(cSin.Eval, 0, Math.PI, minMidN);
        int callsMid = cSin.Count;

        int minTrapN = FindMinN(Trapezoid, Math.Sin, 0, Math.PI, exSin, 1e-6);
        cSin.Reset(); double valMinTrap = Trapezoid(cSin.Eval, 0, Math.PI, minTrapN);
        int callsTrap = cSin.Count;

        Console.WriteLine($"Средние:  n={minMidN} ({callsMid} вызовов), ответ={valMinMid:F8}");
        Console.WriteLine($"Трапеции: n={minTrapN} ({callsTrap} вызовов), ответ={valMinTrap:F8}");
        Console.WriteLine($"Трапеции дороже в {(double)callsTrap / callsMid:F2} раза");

        Console.WriteLine("\n=== ЗАДАНИЕ 5: x^3 на [0; 1] и sin(x) (Симпсон) ===");
        double sCube = Simpson(x => x * x * x, 0, 1, 2);
        Console.WriteLine($"x^3 (n=2): {sCube:F16} | ошибка: {Math.Abs(sCube - 0.25):E2}");
        double prevS = 0;
        foreach (int n in ns)
        {
            double vs = Simpson(Math.Sin, 0, Math.PI, n);
            double es = Math.Abs(vs - exSin);
            string rs = prevS == 0 ? "—" : $"{prevS / es:F1}";
            Console.WriteLine($"sin n={n,-2} | Симпсон: {vs:F8} ({es:E2}, x{rs})");
            prevS = es;
        }

        Console.WriteLine("\n=== ЗАДАНИЕ 6: Гаусс-2 на sin(x) ===");
        double prevG = 0;
        foreach (int m in ns)
        {
            double vg = Gauss2(Math.Sin, 0, Math.PI, m);
            double eg = Math.Abs(vg - exSin);
            string rg = prevG == 0 ? "—" : $"{prevG / eg:F1}";
            Console.WriteLine($"sin m={m,-2} | Гаусс-2: {vg:F8} ({eg:E2}, x{rg})");
            prevG = eg;
        }

        Console.WriteLine("\n=== ЗАДАНИЕ 7: Сквозная таблица ошибок и дуэль ===");
        foreach (int n in ns)
        {
            Console.WriteLine($"n={n,-2} | Mid: {Math.Abs(MidRect(Math.Sin, 0, Math.PI, n) - exSin):E2} | Trap: {Math.Abs(Trapezoid(Math.Sin, 0, Math.PI, n) - exSin):E2} | Simp: {Math.Abs(Simpson(Math.Sin, 0, Math.PI, n) - exSin):E2} | G2: {Math.Abs(Gauss2(Math.Sin, 0, Math.PI, n) - exSin):E2}");
        }
        Console.WriteLine("--- Дуэль (цена ~20 вызовов) ---");
        cSin.Reset(); double dM = MidRect(cSin.Eval, 0, Math.PI, 20);
        Console.WriteLine($"Средние (20 кусков)  | вызовов: {cSin.Count,2} | {dM:F8} | {Math.Abs(dM - exSin):E2}");
        cSin.Reset(); double dT = Trapezoid(cSin.Eval, 0, Math.PI, 20);
        Console.WriteLine($"Трапеции (20 кусков) | вызовов: {cSin.Count,2} | {dT:F8} | {Math.Abs(dT - exSin):E2}");
        cSin.Reset(); double dS = Simpson(cSin.Eval, 0, Math.PI, 20);
        Console.WriteLine($"Параболы (20 кусков) | вызовов: {cSin.Count,2} | {dS:F8} | {Math.Abs(dS - exSin):E2}");
        cSin.Reset(); double dG2 = Gauss2(cSin.Eval, 0, Math.PI, 10);
        Console.WriteLine($"Гаусс-2 (10 кусков)  | вызовов: {cSin.Count,2} | {dG2:F8} | {Math.Abs(dG2 - exSin):E2}");
        cSin.Reset(); double dG3 = Gauss3(cSin.Eval, 0, Math.PI, 6);
        Console.WriteLine($"Гаусс-3 (6 кусков)   | вызовов: {cSin.Count,2} | {dG3:F8} | {Math.Abs(dG3 - exSin):E2}");

        Console.WriteLine("\n=== ЗАДАНИЕ 8: Личный заезд (Вариант 1: x * e^x на [0; 1]) ===");
        Func<double, double> fVar = x => x * Math.Exp(x);
        double aVar = 0, bVar = 1, exVar = 1.0;
        var cVar = new Counter(fVar);

        cVar.Reset(); double vM = MidRect(cVar.Eval, aVar, bVar, 10);
        Console.WriteLine($"Средние (10)  | вызовов: {cVar.Count,2} | {vM:F8} | {Math.Abs(vM - exVar):E2}");
        cVar.Reset(); double vT = Trapezoid(cVar.Eval, aVar, bVar, 20);
        Console.WriteLine($"Трапеции (20) | вызовов: {cVar.Count,2} | {vT:F8} | {Math.Abs(vT - exVar):E2}");
        cVar.Reset(); double vS = Simpson(cVar.Eval, aVar, bVar, 20);
        Console.WriteLine($"Параболы (20) | вызовов: {cVar.Count,2} | {vS:F8} | {Math.Abs(vS - exVar):E2}");
        cVar.Reset(); double vG = Gauss2(cVar.Eval, aVar, bVar, 10);
        Console.WriteLine($"Гаусс-2 (10)  | вызовов: {cVar.Count,2} | {vG:F8} | {Math.Abs(vG - exVar):E2}");

        Console.WriteLine("\n=== ЗАДАНИЕ 9: Контрольный заезд на изломе sqrt(x) на [0; 1], m = 32 ===");
        double exSqrt = 2.0 / 3.0;
        var cSqrt = new Counter(Math.Sqrt);

        cSqrt.Reset(); double qM = MidRect(cSqrt.Eval, 0, 1, 32);
        Console.WriteLine($"Средние (32)  | вызовов: {cSqrt.Count,2} | {qM:F8} | {Math.Abs(qM - exSqrt):E2}");
        cSqrt.Reset(); double qT = Trapezoid(cSqrt.Eval, 0, 1, 32);
        Console.WriteLine($"Трапеции (32) | вызовов: {cSqrt.Count,2} | {qT:F8} | {Math.Abs(qT - exSqrt):E2}");
        cSqrt.Reset(); double qS = Simpson(cSqrt.Eval, 0, 1, 32);
        Console.WriteLine($"Параболы (32) | вызовов: {cSqrt.Count,2} | {qS:F8} | {Math.Abs(qS - exSqrt):E2}");
        cSqrt.Reset(); double qG = Gauss2(cSqrt.Eval, 0, 1, 32);
        Console.WriteLine($"Гаусс-2 (32)  | вызовов: {cSqrt.Count,2} | {qG:F8} | {Math.Abs(qG - exSqrt):E2}");
    }
}
