namespace ProyectoIntegrador.Matematica
{
    public static class Integrales
    {
        public static double Simpson(Func<double, double> f, double a, double b, int n = 100)
        {
            if (n < 2) n = 2;
            if (n % 2 != 0) n++;

            double h = (b - a) / n;
            double suma = f(a) + f(b);
            for (int i = 1; i < n; i++)
            {
                suma += f(a + i * h) * (i % 2 == 0 ? 2 : 4);
            }
            return suma * h / 3.0;
        }

        public static double Doble(Func<double, double, double> f, double ax, double bx, double ay, double by, int n = 40)
        {
            return Simpson(x => Simpson(y => f(x, y), ay, by, n), ax, bx, n);
        }

        public static double Triple(Func<double, double, double, double> f,
            double ax, double bx, double ay, double by, double az, double bz, int n = 12)
        {
            return Simpson(x => Doble((y, z) => f(x, y, z), ay, by, az, bz, n), ax, bx, n);
        }

        public static double Superficie(Func<double, double, double, double> f, Func<double, double, double> g,
            double ax, double bx, double ay, double by, int n = 40)
        {
            const double h = 1e-5;
            return Doble((x, y) =>
            {
                double gx = (g(x + h, y) - g(x - h, y)) / (2 * h);
                double gy = (g(x, y + h) - g(x, y - h)) / (2 * h);
                return f(x, y, g(x, y)) * Math.Sqrt(1 + gx * gx + gy * gy);
            }, ax, bx, ay, by, n);
        }
    }
}
