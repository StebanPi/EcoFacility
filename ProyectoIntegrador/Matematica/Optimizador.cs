namespace ProyectoIntegrador.Matematica
{
    public record ResultadoLagrange(double[] Reducciones, double Lambda, double CostoEsfuerzo, bool MetaAlcanzable);

    public static class Optimizador
    {
        public static ResultadoLagrange DistribuirAhorro(double[] pesos, double[] topes, double meta)
        {
            int n = pesos.Length;
            if (n == 0 || topes.Length != n)
            {
                throw new ArgumentException("Los arreglos de pesos y topes deben tener la misma longitud (>0).");
            }
            if (pesos.Any(w => w <= 0))
            {
                throw new ArgumentException("Todos los pesos deben ser positivos.");
            }

            double[] r = new double[n];
            if (meta <= 0)
            {
                return new ResultadoLagrange(r, 0, 0, true);
            }

            if (meta > topes.Sum() + 1e-9)
            {
                Array.Copy(topes, r, n);
                return new ResultadoLagrange(r, double.NaN, Costo(pesos, r), false);
            }

            bool[] fijado = new bool[n];
            double restante = meta;
            double lambda = 0;

            while (restante > 1e-12)
            {
                double sumaInversos = 0;
                for (int i = 0; i < n; i++)
                {
                    if (!fijado[i]) sumaInversos += 1.0 / pesos[i];
                }
                if (sumaInversos == 0) break;

                lambda = 2.0 * restante / sumaInversos;
                bool excedido = false;

                for (int i = 0; i < n; i++)
                {
                    if (!fijado[i] && lambda / (2.0 * pesos[i]) > topes[i])
                    {
                        r[i] = topes[i];
                        restante -= topes[i];
                        fijado[i] = true;
                        excedido = true;
                    }
                }

                if (!excedido)
                {
                    for (int i = 0; i < n; i++)
                    {
                        if (!fijado[i]) r[i] = lambda / (2.0 * pesos[i]);
                    }
                    break;
                }
            }

            return new ResultadoLagrange(r, lambda, Costo(pesos, r), true);
        }

        private static double Costo(double[] w, double[] r)
        {
            double c = 0;
            for (int i = 0; i < w.Length; i++)
            {
                c += w[i] * r[i] * r[i];
            }
            return c;
        }
    }
}
