
using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Estructuras;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Services
{
    public class AlertaService
    {
        private const int MinMuestras = 5;

        private readonly ColaAlertas _cola;
        private readonly Dictionary<int, (double Suma, int N)> _historial = new();

        public AlertaService(ColaAlertas cola)
        {
            _cola = cola;
        }

        public void Precargar(IEnumerable<Lectura> lecturas)
        {
            _historial.Clear();
            foreach (Lectura l in lecturas)
            {
                _historial.TryGetValue(l.DispositivoId, out (double Suma, int N) h);
                _historial[l.DispositivoId] = (h.Suma + l.KwhConsumidos, h.N + 1);
            }
        }

        public Alerta? Evaluar(Lectura lectura, int zonaId)
        {
            Alerta? alerta = null;

            _historial.TryGetValue(lectura.DispositivoId, out (double Suma, int N) h);

            if (h.N >= MinMuestras)
            {
                double promedio = h.Suma / h.N;
                if (promedio > 0)
                {
                    double ratio = lectura.KwhConsumidos / promedio;
                    Severidad? sev = ratio >= Configuration.RatioCritico ? Severidad.Critica
                                   : ratio >= Configuration.RatioAlto ? Severidad.Alta
                                   : ratio >= Configuration.RatioMedio ? Severidad.Media
                                   : null;

                    if (sev != null)
                    {
                        alerta = new Alerta
                        {
                            DispositivoId = lectura.DispositivoId,
                            ZonaId = zonaId,
                            Severidad = sev.Value,
                            FechaHora = lectura.FechaHora,
                            Mensaje = $"Consumo {lectura.KwhConsumidos:F2} kWh = {ratio:F1}x el promedio ({promedio:F2} kWh)"
                        };
                    }
                }
            }

            _historial[lectura.DispositivoId] = (h.Suma + lectura.KwhConsumidos, h.N + 1);

            if (alerta != null)
            {
                _cola.Encolar(alerta);
            }

            return alerta;
        }
    }
}
