using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Matematica;

namespace ProyectoIntegrador.Services
{
    public record FilaPlan(Zona Zona, double KwhActual, double Reduccion, double KwhObjetivo, double PctReduccion);

    public record PlanAhorro(List<FilaPlan> Filas, double Lambda, double MetaKwh, bool Alcanzable, double CostoEsfuerzo);

    /// <summary>Convierte una meta porcentual de ahorro en un reparto óptimo por zona (Lagrange).</summary>
    public static class PlanAhorroService
    {
        /// <param name="maxReduccionPct">Tope de reducción por zona (% de su consumo actual).</param>
        public static PlanAhorro Calcular(IEnumerable<Zona> zonas, IReadOnlyDictionary<int, double> kwhPorZona,
            double metaPct, double maxReduccionPct = 40)
        {
            List<Zona> activas = zonas.Where(z => kwhPorZona.TryGetValue(z.Id, out double k) && k > 0)
                                      .OrderBy(z => z.Id).ToList();
            if (activas.Count == 0)
            {
                return new PlanAhorro(new List<FilaPlan>(), 0, 0, true, 0);
            }

            double total = activas.Sum(z => kwhPorZona[z.Id]);
            double meta = total * metaPct / 100.0;

            // Reducir en zonas con más ocupantes cuesta más (peso mayor)
            double[] pesos = activas.Select(z => 0.5 + Math.Max(z.Capacidad, 1) / 30.0).ToArray();
            double[] topes = activas.Select(z => kwhPorZona[z.Id] * maxReduccionPct / 100.0).ToArray();

            ResultadoLagrange r = Optimizador.DistribuirAhorro(pesos, topes, meta);

            List<FilaPlan> filas = new();
            for (int i = 0; i < activas.Count; i++)
            {
                double actual = kwhPorZona[activas[i].Id];
                filas.Add(new FilaPlan(activas[i], actual, r.Reducciones[i], actual - r.Reducciones[i],
                    actual > 0 ? r.Reducciones[i] / actual * 100.0 : 0));
            }
            return new PlanAhorro(filas, r.Lambda, meta, r.MetaAlcanzable, r.CostoEsfuerzo);
        }
    }
}
