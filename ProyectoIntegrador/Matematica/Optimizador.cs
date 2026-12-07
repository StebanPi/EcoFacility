namespace ProyectoIntegrador.Matematica
{
    public record ResultadoLagrange(double[] Reducciones, double Lambda, double CostoEsfuerzo, bool MetaAlcanzable);

    /// <summary>Optimización con restricciones mediante multiplicadores de Lagrange.</summary>
    public static class Optimizador
    {
        /// <summary>
        /// Reparte una meta de ahorro total A entre n zonas minimizando el costo de esfuerzo
        ///   minimizar  Σ wᵢ rᵢ²     sujeto a  Σ rᵢ = A,  0 ≤ rᵢ ≤ capᵢ
        /// Lagrangiano L = Σ wᵢ rᵢ² − λ (Σ rᵢ − A)  ⇒  2 wᵢ rᵢ = λ  ⇒  rᵢ = λ / (2 wᵢ),
        /// con λ = 2A / Σ(1/wᵢ). Si alguna rᵢ supera su tope se fija en capᵢ y se
        /// resuelve de nuevo para las zonas restantes (condiciones de Kuhn-Tucker).
        /// </summary>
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
            double capacidadTotal = topes.Sum();
            bool alcanzable = meta <= capacidadTotal + 1e-9;

            if (meta <= 0)
            {
                return new ResultadoLagrange(r, 0, 0, true);
            }

            if (!alcanzable)
            {
                Array.Copy(topes, r, n);
                return new ResultadoLagrange(r, double.NaN, Costo(pesos, r), false);
            }

            List<int> libres = Enumerable.Range(0, n).ToList();
            double restante = meta;
            double lambda = 0;

            while (libres.Count > 0)
            {
                double sumaInversos = libres.Sum(i => 1.0 / pesos[i]);
                lambda = 2.0 * restante / sumaInversos;

                List<int> exceden = libres.Where(i => lambda / (2.0 * pesos[i]) > topes[i]).ToList();
                if (exceden.Count == 0)
                {
                    foreach (int i in libres)
                    {
                        r[i] = lambda / (2.0 * pesos[i]);
                    }
                    break;
                }

                foreach (int i in exceden)
                {
                    r[i] = topes[i];
                    restante -= topes[i];
                    libres.Remove(i);
                }

                if (restante <= 1e-12)
                {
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
