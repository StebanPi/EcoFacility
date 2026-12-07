namespace ProyectoIntegrador.Matematica
{
    /// <summary>
    /// Campo vectorial F(x,y) = (Fx, Fy) que modela el flujo de un recurso (agua, aire) sobre una zona.
    /// Divergencia &gt; 0 → fuente; &lt; 0 → sumidero.
    /// </summary>
    public class CampoFlujo
    {
        public Func<double, double, double> Fx { get; }
        public Func<double, double, double> Fy { get; }

        public CampoFlujo(Func<double, double, double> fx, Func<double, double, double> fy)
        {
            Fx = fx;
            Fy = fy;
        }

        /// <summary>F(x,y) = (a·x + b·y, c·x + d·y); divergencia constante a + d.</summary>
        public static CampoFlujo Lineal(double a, double b, double c, double d)
        {
            return new CampoFlujo((x, y) => a * x + b * y, (x, y) => c * x + d * y);
        }

        public double Divergencia(double x, double y)
        {
            const double h = 1e-5;
            return (Fx(x + h, y) - Fx(x - h, y)) / (2 * h) + (Fy(x, y + h) - Fy(x, y - h)) / (2 * h);
        }

        /// <summary>Flujo neto saliente por la frontera del rectángulo (integrales de línea).</summary>
        public double FlujoPorFrontera(double ax, double bx, double ay, double by, int n = 200)
        {
            double derecha = Integrales.Simpson(y => Fx(bx, y), ay, by, n);
            double izquierda = Integrales.Simpson(y => Fx(ax, y), ay, by, n);
            double arriba = Integrales.Simpson(x => Fy(x, by), ax, bx, n);
            double abajo = Integrales.Simpson(x => Fy(x, ay), ax, bx, n);
            return derecha - izquierda + arriba - abajo;
        }

        /// <summary>Mismo flujo vía Teorema de la divergencia: ∬ div F dA.</summary>
        public double FlujoPorDivergencia(double ax, double bx, double ay, double by, int n = 40)
        {
            return Integrales.Doble(Divergencia, ax, bx, ay, by, n);
        }
    }
}
