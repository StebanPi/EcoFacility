using ProyectoIntegrador.Clases;

namespace ProyectoIntegrador.Matematica
{
    /// <param name="P0">Potencia base (kW): equipos en espera, iluminación mínima.</param>
    /// <param name="PMax">Potencia dependiente de la ocupación a pleno uso (kW).</param>
    /// <param name="Beta">Penalización climática (kW/°C²) por desviación de la temperatura de confort.</param>
    /// <param name="TConf">Temperatura de confort (°C).</param>
    public record ParametrosModelo(double P0, double PMax, double Beta, double TConf = 24.0);

    /// <summary>
    /// Modelo multivariable de potencia de una zona:
    /// f(t, o, T) = P0 + PMax · o · h(t) + β (T − Tconf)²
    /// con h(t) = ½ + ½ sin(π (t − 8) / 12)   (máximo a las 14 h, mínimo a las 2 h).
    /// t = hora del día [0,24], o = ocupación [0,1], T = temperatura (°C).
    /// </summary>
    public class ModeloConsumo
    {
        private readonly Func<double, double, double, double>? _funcion;

        public ParametrosModelo Parametros { get; }

        /// <summary>true si la potencia viene de una función escrita por el usuario en lugar del modelo por defecto.</summary>
        public bool EsPersonalizado => _funcion != null;

        /// <param name="funcion">Opcional: f(t, o, T) que reemplaza a la fórmula por defecto.</param>
        public ModeloConsumo(ParametrosModelo parametros, Func<double, double, double, double>? funcion = null)
        {
            Parametros = parametros;
            _funcion = funcion;
        }

        /// <summary>Calibra el modelo con los dispositivos encendidos de una zona.</summary>
        public static ModeloConsumo PorZona(IEnumerable<Dispositivo> dispositivosZona)
        {
            double pmaxKw = dispositivosZona.Where(d => d.Estado == "Encendido").Sum(d => d.ConsumoWatts) / 1000.0;
            if (pmaxKw <= 0)
            {
                pmaxKw = 1.0;
            }
            return new ModeloConsumo(new ParametrosModelo(0.15 * pmaxKw, pmaxKw, 0.01 * Math.Max(pmaxKw, 1.0)));
        }

        /// <summary>Perfil horario normalizado h(t) ∈ [0,1].</summary>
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

        /// <summary>∇f = (∂f/∂t, ∂f/∂o, ∂f/∂T) calculado analíticamente.</summary>
        public (double Dt, double Do, double DT) Gradiente(double t, double ocupacion, double temperatura)
        {
            if (_funcion != null)
            {
                return GradienteNumerico(t, ocupacion, temperatura);   // una función arbitraria no tiene derivada analítica disponible
            }

            double dt = Parametros.PMax * ocupacion * DerivadaHorario(t);
            double dO = Parametros.PMax * Horario(t);
            double dTemp = 2.0 * Parametros.Beta * (temperatura - Parametros.TConf);
            return (dt, dO, dTemp);
        }

        /// <summary>∇f por diferencias centrales (verificación del cálculo analítico).</summary>
        public (double Dt, double Do, double DT) GradienteNumerico(double t, double ocupacion, double temperatura, double h = 1e-5)
        {
            double dt = (Potencia(t + h, ocupacion, temperatura) - Potencia(t - h, ocupacion, temperatura)) / (2 * h);
            double dO = (Potencia(t, ocupacion + h, temperatura) - Potencia(t, ocupacion - h, temperatura)) / (2 * h);
            double dTemp = (Potencia(t, ocupacion, temperatura + h) - Potencia(t, ocupacion, temperatura - h)) / (2 * h);
            return (dt, dO, dTemp);
        }

        /// <summary>Energía acumulada (kWh) = ∫ f(t, o(t), T(t)) dt entre t0 y t1 (horas).</summary>
        public double EnergiaKwh(Func<double, double> ocupacion, Func<double, double> temperatura, double t0, double t1, int n = 200)
        {
            return Integrales.Simpson(t => Potencia(t, ocupacion(t), temperatura(t)), t0, t1, n);
        }

        /// <summary>
        /// Densidad espacial de potencia δ(x,y) (kW/m²) sobre un rectángulo ancho×alto: carga uniforme
        /// más un foco de equipos en el centro. Está normalizada: ∬ δ dA = potencia total.
        /// </summary>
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
