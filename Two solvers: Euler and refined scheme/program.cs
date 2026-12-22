using System;

class Program
{
    static void Main()
    {
        Func<double, double, double> fExp = (x, y) => y;
        double exactExp1 = Math.Exp(1.0);

        Console.WriteLine("=== ЗАДАНИЕ 1: Эйлер на y' = y, h = 0.25 ===");
        double x1 = 0, y1 = 1, h1 = 0.25;
        while (x1 < 1.0 - 1e-12)
        {
            y1 = y1 + h1 * fExp(x1, y1);
            x1 = x1 + h1;
            Console.WriteLine($"x = {x1:F2} | y = {y1:F6}");
        }
        double err1 = Math.Abs(y1 - exactExp1);
        Console.WriteLine($"Итог: y(1) = {y1:F6}, точное = {exactExp1:F6}, ошибка = {err1:F6} ({err1 / exactExp1 * 100:F1}%)");

        Console.WriteLine("\n=== ЗАДАНИЕ 2: Сетка шагов (Эйлер) ===");
        double[] steps = { 0.5, 0.25, 0.125, 0.0625, 0.03125, 0.01 };
        double prevErrE = 0;
        foreach (double h in steps)
        {
            double res = Solvers.Euler(fExp, 0, 1, h, 1);
            double err = Math.Abs(res - exactExp1);
            string ratio = (prevErrE == 0 || h == 0.01) ? "—" : $"{prevErrE / err:F2} раза";
            Console.WriteLine($"h = {h,-7} | y(1) = {res:F6} | ошибка = {err:F6} | меньше в: {ratio}");
            prevErrE = err;
        }
        double err01 = Math.Abs(Solvers.Euler(fExp, 0, 1, 0.1, 1) - exactExp1);
        double err001 = Math.Abs(Solvers.Euler(fExp, 0, 1, 0.01, 1) - exactExp1);
        Console.WriteLine($"Контроль 0.1 -> 0.01: {err01:F6} / {err001:F6} = в {err01 / err001:F2} раза");

        Console.WriteLine("\n=== ЗАДАНИЕ 3: Уточнённая схема (Хойна) ===");
        double x3 = 0, y3 = 1, h3 = 0.25;
        int stepNum = 1;
        while (x3 < 1.0 - 1e-12)
        {
            double yp = y3 + h3 * fExp(x3, y3);
            y3 = y3 + (h3 / 2.0) * (fExp(x3, y3) + fExp(x3 + h3, yp));
            x3 = x3 + h3;
            Console.WriteLine($"Шаг {stepNum++} | прогноз = {yp:F6} | новый y = {y3:F6}");
        }

        Console.WriteLine("\n--- Сводная таблица ошибок (Эйлер vs Уточнённая) ---");
        double prevErrH = 0;
        foreach (double h in steps)
        {
            double errE = Math.Abs(Solvers.Euler(fExp, 0, 1, h, 1) - exactExp1);
            double errH = Math.Abs(Solvers.EulerHeun(fExp, 0, 1, h, 1) - exactExp1);
            string ratioH = (prevErrH == 0 || h == 0.01) ? "—" : $"{prevErrH / errH:F2}";
            Console.WriteLine($"h = {h,-7} | Эйлер: {errE:F6} | Уточнённая: {errH:F6} | выигрыш: x{errE / errH:F1} | падение H: x{ratioH}");
            prevErrH = errH;
        }

        Console.WriteLine("\n=== ЗАДАНИЕ 4: Остывающий кофе (t от 0 до 10, h = 0.5) ===");
        Func<double, double, double> fCoffee = (t, T) => -0.1 * (T - 20.0);
        Func<double, double> exactCoffee = t => 20.0 + 75.0 * Math.Exp(-0.1 * t);

        for (int t = 2; t <= 10; t += 2)
        {
            double exT = exactCoffee(t);
            double euT = Solvers.Euler(fCoffee, 0, 95, 0.5, t);
            double heT = Solvers.EulerHeun(fCoffee, 0, 95, 0.5, t);
            Console.WriteLine($"t = {t,-2} мин | Точное: {exT:F6} | Эйлер: {euT:F6} | Уточнённая: {heT:F6}");
        }

        double errCoffeeE = Math.Abs(Solvers.Euler(fCoffee, 0, 95, 0.5, 10) - exactCoffee(10));
        double errCoffeeH = Math.Abs(Solvers.EulerHeun(fCoffee, 0, 95, 0.5, 10) - exactCoffee(10));
        Console.WriteLine($"Финал t=10: ошибка Эйлера = {errCoffeeE:F6}, Уточнённой = {errCoffeeH:F6} (точнее в {errCoffeeE / errCoffeeH:F0} раз)");

        Console.WriteLine("\n--- Цена шага Эйлера на кофе (t = 10) ---");
        foreach (double h in new[] { 1.0, 0.5, 0.1 })
        {
            double euT = Solvers.Euler(fCoffee, 0, 95, h, 10);
            Console.WriteLine($"h = {h:F1} | T(10) = {euT:F6} | ошибка = {Math.Abs(euT - exactCoffee(10)):F6}");
        }
    }
}

