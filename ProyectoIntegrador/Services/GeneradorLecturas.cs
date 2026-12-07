using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Matematica;

namespace ProyectoIntegrador.Services
{
    /// <summary>
    /// Simula un sensor: cada lectura equivale a una hora de operación del dispositivo.
    /// kWh = kW · perfil horario · ruido, con picos anómalos ocasionales.
    /// </summary>
    public static class GeneradorLecturas
    {
        public static double Kwh(Dispositivo dispositivo, DateTime momento, Random rnd, double probabilidadPico = 0.0)
        {
            double kw = dispositivo.ConsumoWatts / 1000.0;
            double hora = momento.Hour + momento.Minute / 60.0;
            double uso = 0.35 + 0.65 * ModeloConsumo.Horario(hora);   // entre 35 % y 100 %
            double ruido = 0.9 + rnd.NextDouble() * 0.2;               // ±10 %
            double kwh = kw * uso * ruido;

            if (probabilidadPico > 0 && rnd.NextDouble() < probabilidadPico)
            {
                kwh *= 1.8 + rnd.NextDouble() * 2.5;                   // pico anómalo ×1.8 – ×4.3
            }

            return Math.Round(Math.Max(kwh, 0.001), 3);
        }
    }
}
