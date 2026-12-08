using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Matematica;

namespace ProyectoIntegrador.Services
{
    public static class GeneradorLecturas
    {
        public static double Kwh(Dispositivo dispositivo, DateTime momento, Random rnd, double probabilidadPico = 0.0)
        {
            double kw = dispositivo.ConsumoWatts / 1000.0;
            double hora = momento.Hour + momento.Minute / 60.0;
            double uso = 0.35 + 0.65 * ModeloConsumo.Horario(hora);
            double ruido = 0.9 + rnd.NextDouble() * 0.2;
            double kwh = kw * uso * ruido;

            if (probabilidadPico > 0 && rnd.NextDouble() < probabilidadPico)
            {
                kwh *= 1.8 + rnd.NextDouble() * 2.5;
            }

            return Math.Round(Math.Max(kwh, 0.001), 3);
        }
    }
}
