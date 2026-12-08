using ProyectoIntegrador.Clases;

namespace ProyectoIntegrador.Matematica
{
    public record ParametrosModelo(double P0, double PMax, double Beta, double TConf = 24.0);

    public class ModeloConsumo
    {
        private readonly Func<double, double, double, double>? _funcion;

        public ParametrosModelo Parametros { get; }

        public bool EsPersonalizado => _funcion != null;

        public ModeloConsumo(ParametrosModelo parametros, Func<double, double, double, double>? funcion = null)
        {
            Parametros = parametros;
            _funcion = funcion;
        }

        public static ModeloConsumo PorZona(IEnumerable<Dispositivo> dispositivosZona)
        {
            double pmaxKw = dispositivosZona.Where(d => d.Estado == "Encendido").Sum(d => d.ConsumoWatts) / 1000.0;
            if (pmaxKw <= 0)
            {
                pmaxKw = 1.0;
            }
            return new ModeloConsumo(new ParametrosModelo(0.15 * pmaxKw, pmaxKw, 0.01 * Math.Max(pmaxKw, 1.0)));
        }

        public static double Horario(double t) => 0.5 + 0.5 * Math.Sin(Math.PI * (t - 8.0) / 12.0);

        public static double DerivadaHorario(double t) => 0.5 * Math.PI / 12.0 * Math.Cos(Math.PI * (t - 8.0) / 12.0);

        public double Potencia(double t, double ocupacion, double temperatura)
        {
            if (_funcion != null)
            {
                return _funcion(t, ocupacion, temperatura);
            }

            double dT = temperatura - Parametros.TConf;
            return Parametros.P0 + Parametros.PMax * ocupacion * Horario(t) + Parametros.Beta * dT * dT;
        }

        public (double Dt, double Do, double DT) Gradiente(double t, double ocupacion, double temperatura)
        {
            if (_funcion != null)
            {
                return GradienteNumerico(t, ocupacion, temperatura);
            }

            double dt = Parametros.PMax * ocupacion * DerivadaHorario(t);
            double dO = Parametros.PMax * Horario(t);
            double dTemp = 2.0 * Parametros.Beta * (temperatura - Parametros.TConf);
            return (dt, dO, dTemp);
        }

        public (double Dt, double Do, double DT) GradienteNumerico(double t, double ocupacion, double temperatura, double h = 1e-5)
        {
            double dt = (Potencia(t + h, ocupacion, temperatura) - Potencia(t - h, ocupacion, temperatura)) / (2 * h);
            double dO = (Potencia(t, ocupacion + h, temperatura) - Potencia(t, ocupacion - h, temperatura)) / (2 * h);
            double dTemp = (Potencia(t, ocupacion, temperatura + h) - Potencia(t, ocupacion, temperatura - h)) / (2 * h);
            return (dt, dO, dTemp);
        }

        public double EnergiaKwh(Func<double, double> ocupacion, Func<double, double> temperatura, double t0, double t1, int n = 200)
        {
            return Integrales.Simpson(t => Potencia(t, ocupacion(t), temperatura(t)), t0, t1, n);
        }

        public static Func<double, double, double> DensidadEspacial(double potenciaKw, double ancho, double alto)
        {
            double sigma = 0.25 * Math.Min(ancho, alto);
            double xc = ancho / 2.0, yc = alto / 2.0;
            const double amplitud = 1.5;

            Func<double, double, double> forma = (x, y) =>
                1.0 + amplitud * Math.Exp(-((x - xc) * (x - xc) + (y - yc) * (y - yc)) / (2 * sigma * sigma));

            double norma = Integrales.Doble(forma, 0, ancho, 0, alto, 30);
            return (x, y) => potenciaKw * forma(x, y) / norma;
        }
    }
}
