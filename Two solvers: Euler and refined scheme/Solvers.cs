using System;

public static class Solvers
{
    public static double Euler(Func<double, double, double> f, double x0, double y0, double h, double xEnd)
    {
        double x = x0;
        double y = y0;
        while (x < xEnd - 1e-12)
        {
            y = y + h * f(x, y);
            x = x + h;
        }
        return y;
    }

    public static double EulerHeun(Func<double, double, double> f, double x0, double y0, double h, double xEnd)
    {
        double x = x0;
        double y = y0;
        while (x < xEnd - 1e-12)
        {
            double yp = y + h * f(x, y);
            y = y + (h / 2.0) * (f(x, y) + f(x + h, yp));
            x = x + h;
        }
        return y;
    }
}

