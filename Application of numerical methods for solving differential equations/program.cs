using System;

const double EndTime = 10.0;
const double Threshold = 50.0;

Console.WriteLine("=== ОПЫТ 1: ПОСТОЯННАЯ ТЕМПЕРАТУРА ВОЗДУХА (60 °C) ===\n");
int[] stepsConst = { 5, 10, 20 };
foreach (int n in stepsConst)
{
    RunExperiment(n, isLinearHeating: false);
}

Console.WriteLine("\n=== ОПЫТ 2: ПЛАВНЫЙ НАГРЕВ ВОЗДУХА (20 + 2t °C) ===\n");
int[] stepsLinear = { 5, 10 };
foreach (int n in stepsLinear)
{
    RunExperiment(n, isLinearHeating: true);
}

static void RunExperiment(int n, bool isLinearHeating)
{
    double h = EndTime / n;
    double tempEuler = 20.0;
    double tempRk = 20.0;

    double? first50Euler = null;
    double? first50Rk = null;

    Console.WriteLine($"--- Прогон при n = {n} (шаг h = {h:F1} мин) ---");
    if (isLinearHeating)
    {
        Console.WriteLine("Время (мин) | Воздух (°C) | Эйлер (°C) |   RK4 (°C)");
        Console.WriteLine($"{0.0,11:F1} | {Air(0.0, true),11:F4} | {tempEuler,10:F4} | {tempRk,10:F4}");
    }
    else
    {
        Console.WriteLine("Время (мин) | Эйлер (°C) |   RK4 (°C)");
        Console.WriteLine($"{0.0,11:F1} | {tempEuler,10:F4} | {tempRk,10:F4}");
    }

    for (int i = 0; i < n; i++)
    {
        double t = i * h;
        double nextT = (i + 1) * h;

        tempEuler = EulerStep(t, tempEuler, h, isLinearHeating);
        tempRk = Rk4Step(t, tempRk, h, isLinearHeating);

        if (first50Euler == null && tempEuler >= Threshold)
            first50Euler = nextT;

        if (first50Rk == null && tempRk >= Threshold)
            first50Rk = nextT;

        if (isLinearHeating)
            Console.WriteLine($"{nextT,11:F1} | {Air(nextT, true),11:F4} | {tempEuler,10:F4} | {tempRk,10:F4}");
        else
            Console.WriteLine($"{nextT,11:F1} | {tempEuler,10:F4} | {tempRk,10:F4}");
    }

    double exact = isLinearHeating
        ? 10.0 + 2.0 * EndTime + 10.0 * Math.Exp(-EndTime / 5.0)
        : 60.0 - 40.0 * Math.Exp(-EndTime / 5.0);

    double errEuler = Math.Abs(tempEuler - exact);
    double errRk = Math.Abs(tempRk - exact);

    string reachEuler = first50Euler.HasValue ? $"{first50Euler.Value:F1} мин" : "порог не достигнут";
    string reachRk = first50Rk.HasValue ? $"{first50Rk.Value:F1} мин" : "порог не достигнут";

    Console.WriteLine($"\nИтоги при t = {EndTime:F0} мин (Точное значение: {exact:F8} °C):");
    Console.WriteLine($"  Эйлер : {tempEuler:F8} °C | Ошибка: {errEuler:F8} °C | Порог 50 °C: {reachEuler}");
    Console.WriteLine($"  RK4   : {tempRk:F8} °C | Ошибка: {errRk:F8} °C | Порог 50 °C: {reachRk}");

    if (isLinearHeating)
    {
        double airEnd = Air(EndTime, true);
        Console.WriteLine($"  Отставание от воздуха (по точному значению): {airEnd - exact:F4} °C (по RK4: {airEnd - tempRk:F4} °C, по Эйлеру: {airEnd - tempEuler:F4} °C)");
    }
    Console.WriteLine();
}

static double Air(double t, bool isLinearHeating) => isLinearHeating ? 20.0 + 2.0 * t : 60.0;

static double Rate(double t, double temp, bool isLinearHeating) => (Air(t, isLinearHeating) - temp) / 5.0;

static double EulerStep(double t, double temp, double h, bool isLinearHeating)
{
    return temp + h * Rate(t, temp, isLinearHeating);
}

static double Rk4Step(double t, double temp, double h, bool isLinearHeating)
{
    double k1 = Rate(t, temp, isLinearHeating);
    double k2 = Rate(t + h / 2.0, temp + h * k1 / 2.0, isLinearHeating);
    double k3 = Rate(t + h / 2.0, temp + h * k2 / 2.0, isLinearHeating);
    double k4 = Rate(t + h, temp + h * k3, isLinearHeating);

    return temp + h * (k1 + 2.0 * k2 + 2.0 * k3 + k4) / 6.0;
}
