using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Services
{
    /// <summary>Acumulación de consumo y costo por zona usando diccionarios (O(n)).</summary>
    public class ConsumoService
    {
        private readonly Dictionary<int, int> _zonaDeDispositivo = new();
        private readonly IEnumerable<Lectura> _lecturas;

        public ConsumoService(IEnumerable<Dispositivo> dispositivos, IEnumerable<Lectura> lecturas)
        {
            foreach (Dispositivo d in dispositivos)
            {
                _zonaDeDispositivo[d.Id] = d.ZonaId;
            }
            _lecturas = lecturas;
        }

        public Dictionary<int, double> ConsumoKwhPorZona(DateTime? desde = null, DateTime? hasta = null)
        {
            Dictionary<int, double> total = new();
            foreach (Lectura l in _lecturas)
            {
                if (!EnRango(l, desde, hasta) || !_zonaDeDispositivo.TryGetValue(l.DispositivoId, out int zonaId))
                {
                    continue;
                }
                total[zonaId] = total.GetValueOrDefault(zonaId) + l.KwhConsumidos;
            }
            return total;
        }

        public Dictionary<int, decimal> CostoPorZona(DateTime? desde = null, DateTime? hasta = null)
        {
            Dictionary<int, decimal> total = new();
            foreach (Lectura l in _lecturas)
            {
                if (!EnRango(l, desde, hasta) || !_zonaDeDispositivo.TryGetValue(l.DispositivoId, out int zonaId))
                {
                    continue;
                }
                total[zonaId] = total.GetValueOrDefault(zonaId) + l.CostoEstimado;
            }
            return total;
        }

        public double TotalKwh(DateTime? desde = null, DateTime? hasta = null)
        {
            return ConsumoKwhPorZona(desde, hasta).Values.Sum();
        }

        /// <summary>Id de la zona con más consumo, o null si no hay lecturas.</summary>
        public int? ZonaMayorConsumo(DateTime? desde = null, DateTime? hasta = null)
        {
            Dictionary<int, double> porZona = ConsumoKwhPorZona(desde, hasta);
            if (porZona.Count == 0)
            {
                return null;
            }
            return porZona.MaxBy(p => p.Value).Key;
        }

        public int? ZonaDe(int dispositivoId)
        {
            return _zonaDeDispositivo.TryGetValue(dispositivoId, out int z) ? z : null;
        }

        public static decimal CalcularCosto(double kwh)
        {
            return (decimal)kwh * Configuration.TarifaPorKwh;
        }

        private static bool EnRango(Lectura l, DateTime? desde, DateTime? hasta)
        {
            return (desde == null || l.FechaHora >= desde) && (hasta == null || l.FechaHora <= hasta);
        }
    }
}
