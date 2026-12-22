using System;

class Counter
{
    private readonly Func<double, double> _f;
    public int Count { get; private set; }

    public Counter(Func<double, double> f)
    {
        _f = f;
    }

    public double Eval(double x)
    {
        Count++;
        return _f(x);
    }

    public void Reset() => Count = 0;
}

class Program
{
    static double MidRect(Func<double, double> f, double a, double b, int n)
    {
        double h = (b - a) / n, s = 0;
        for (int i = 0; i < n; i++) s += f(a + (i + 0.5) * h);
        return s * h;
    }

    static double Trapezoid(Func<double, double> f, double a, double b, int n)
    {
        double h = (b - a) / n, s = (f(a) + f(b)) / 2;
        for (int i = 1; i < n; i++) s += f(a + i * h);
        return s * h;
    }

    static double Simpson(Func<double, double> f, double a, double b, int m)
    {
        if (m % 2 != 0) throw new ArgumentException("m must be even");
        double h = (b - a) / m, s = f(a) + f(b);
        for (int i = 1; i < m; i++) s += f(a + i * h) * (i % 2 == 0 ? 2 : 4);
        return s * h / 3;
    }

    static double Gauss2(double a, double b, Func<double, double> f)
    {
        double m = (a + b) / 2, t = (b - a) / 2;
        double node = 0.577350269189626;
        return t * (f(m - t * node) + f(m + t * node));
    }

    static double Gauss2Comp(Func<double, double> f, double a, double b, int m)
    {
        double h = (b - a) / m, s = 0;
        for (int k = 0; k < m; k++) s += Gauss2(a + k * h, a + (k + 1) * h, f);
        return s;
    }

    static void PrintRow(string name, double res, double exact, int calls)
    {
        Console.WriteLine($"{name,-24} | {res,12:F8} | {Math.Abs(res - exact),10:E2} | {calls,6}");
    }

    static void Main()
    {
        Console.WriteLine("=== ЗАДАНИЕ 1: x^2 на [0; 1] ===");
        double exact1 = 1.0 / 3.0;
        var c1 = new Counter(x => x * x);

        c1.Reset(); double r1 = MidRect(c1.Eval, 0, 1, 10);
        PrintRow("Средние (n=10)", r1, exact1, c1.Count);

        c1.Reset(); double r2 = Trapezoid(c1.Eval, 0, 1, 10);
        PrintRow("Трапеции (n=10)", r2, exact1, c1.Count);

        c1.Reset(); double r3 = Simpson(c1.Eval, 0, 1, 10);
        PrintRow("Параболы (m=10)", r3, exact1, c1.Count);

        c1.Reset(); double r4 = Gauss2Comp(c1.Eval, 0, 1, 10);
        PrintRow("Гаусс-2 сост. (m=10)", r4, exact1, c1.Count);

        c1.Reset(); double r5 = Gauss2(0, 1, c1.Eval);
        PrintRow("Гаусс-2 (1 отрезок)", r5, exact1, c1.Count);

        Console.WriteLine("\n=== ЗАДАНИЕ 2: e^x на [0; 2] ===");
        double exact2 = Math.Exp(2) - 1.0;
        var c2 = new Counter(Math.Exp);

        c2.Reset(); double g2 = Gauss2(0, 2, c2.Eval);
        PrintRow("Гаусс-2 (1 отрезок)", g2, exact2, c2.Count);

        c2.Reset(); double tr2 = Trapezoid(c2.Eval, 0, 2, 2);
        PrintRow("Трапеции (n=2)", tr2, exact2, c2.Count);

        c2.Reset(); double sm2 = Simpson(c2.Eval, 0, 2, 2);
        PrintRow("Параболы (m=2)", sm2, exact2, c2.Count);

        Console.WriteLine("\n=== ЗАДАНИЕ 3: sin(x) на [0; pi], составной Гаусс-2 ===");
        double exact3 = 2.0;
        var c3 = new Counter(Math.Sin);
        double prevErr = 0;

        for (int m = 1; m <= 16; m *= 2)
        {
            c3.Reset();
            double res = Gauss2Comp(c3.Eval, 0, Math.PI, m);
            double err = Math.Abs(res - exact3);
            string ratio = m == 1 ? "—" : $"{prevErr / err:F1}";
            Console.WriteLine($"m={m,-2} | {res,12:F8} | {err,10:E2} | падение: {ratio,-5} | вызовов: {c3.Count}");
            prevErr = err;
        }

        Console.WriteLine("\n=== ЗАДАНИЕ 4: Дуэль на sin(x) по [0; pi] (~20 вызовов) ===");
        var c4 = new Counter(Math.Sin);

        c4.Reset(); double d1 = MidRect(c4.Eval, 0, Math.PI, 20);
        PrintRow("Средние (n=20)", d1, exact3, c4.Count);

        c4.Reset(); double d2 = Trapezoid(c4.Eval, 0, Math.PI, 20);
        PrintRow("Трапеции (n=20)", d2, exact3, c4.Count);

        c4.Reset(); double d3 = Simpson(c4.Eval, 0, Math.PI, 20);
        PrintRow("Параболы (m=20)", d3, exact3, c4.Count);

        c4.Reset(); double d4 = Gauss2Comp(c4.Eval, 0, Math.PI, 10);
        PrintRow("Гаусс-2 (m=10)", d4, exact3, c4.Count);

        Console.WriteLine("\n=== ЗАДАНИЕ 5: Испытание sqrt(x) на [0; 1] ===");
        double exact5 = 2.0 / 3.0;
        var c5 = new Counter(Math.Sqrt);

        c5.Reset(); double u1 = MidRect(c5.Eval, 0, 1, 32);
        PrintRow("Средние (n=32)", u1, exact5, c5.Count);

        c5.Reset(); double u2 = Trapezoid(c5.Eval, 0, 1, 32);
        PrintRow("Трапеции (n=32)", u2, exact5, c5.Count);

        c5.Reset(); double u3 = Simpson(c5.Eval, 0, 1, 32);
        PrintRow("Параболы (m=32)", u3, exact5, c5.Count);

        c5.Reset(); double u4 = Gauss2Comp(c5.Eval, 0, 1, 32);
        PrintRow("Гаусс-2 (m=32)", u4, exact5, c5.Count);

        c5.Reset(); double s32_sqrt = Gauss2Comp(c5.Eval, 0, 1, 32);
        c5.Reset(); double s64_sqrt = Gauss2Comp(c5.Eval, 0, 1, 64);
        Console.WriteLine($"sqrt(x) Гаусс-2: S(32)={s32_sqrt:F8}, S(64)={s64_sqrt:F8}, |S(64)-S(32)|={Math.Abs(s64_sqrt - s32_sqrt):E2}");

        c4.Reset(); double s32_sin = Gauss2Comp(c4.Eval, 0, Math.PI, 32);
        c4.Reset(); double s64_sin = Gauss2Comp(c4.Eval, 0, Math.PI, 64);
        Console.WriteLine($"sin(x)  Гаусс-2: S(32)={s32_sin:F8}, S(64)={s64_sin:F8}, |S(64)-S(32)|={Math.Abs(s64_sin - s32_sin):E2}");
    }
}
