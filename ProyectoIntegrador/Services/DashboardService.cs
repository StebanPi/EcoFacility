using ProyectoIntegrador.Clases;

namespace ProyectoIntegrador.Services
{
    public record FilaZona(Zona Zona, double Kwh, decimal Costo, double KwhPorM2, double Porcentaje);

    public record KpiDashboard(
        DateTime Desde, DateTime Hasta, int Dias, int NLecturas,
        double TotalKwh, decimal TotalCosto,
        double ConsumoBaseKwh, double AhorroPct, double MetaPct, bool MetaCumplida,
        double KwhPorM2, decimal CostoProyectadoMes, int? ZonaMayorId,
        List<FilaZona> Zonas, List<(DateTime Dia, double Kwh)> Serie, double MetaDiariaKwh);

    /// <summary>Indicadores de consumo, costo, eficiencia y cumplimiento de metas de ahorro.</summary>
    public static class DashboardService
    {
        /// <summary>Ventana de análisis anclada en la última lectura (dias = null → todo el histórico).</summary>
        public static (DateTime Desde, DateTime Hasta) Ventana(IEnumerable<Lectura> lecturas, int? dias)
        {
            List<DateTime> fechas = lecturas.Select(l => l.FechaHora).ToList();
            if (fechas.Count == 0)
            {
                return (DateTime.Today, DateTime.Today);
            }

            DateTime hasta = fechas.Max().Date;
            DateTime desde = dias == null ? fechas.Min().Date : hasta.AddDays(-(dias.Value - 1));
            return (desde, hasta);
        }

        public static KpiDashboard Calcular(IEnumerable<Zona> zonas, IEnumerable<Dispositivo> dispositivos,
            IEnumerable<Lectura> lecturas, DateTime desde, DateTime hasta, double metaPct)
        {
            DateTime ini = desde.Date;
            DateTime finExcl = hasta.Date.AddDays(1);
            int dias = Math.Max(1, (finExcl - ini).Days);
            DateTime iniBase = ini.AddDays(-dias);

            List<Zona> listaZonas = zonas.ToList();
            Dictionary<int, int> zonaDeDisp = new();
            foreach (Dispositivo d in dispositivos)
            {
                zonaDeDisp[d.Id] = d.ZonaId;
            }

            Dictionary<int, double> kwhZona = new();
            Dictionary<int, decimal> costoZona = new();
            Dictionary<DateTime, double> kwhDia = new();
            double total = 0, baseKwh = 0;
            decimal costo = 0;
            int n = 0;

            foreach (Lectura l in lecturas)
            {
                if (l.FechaHora >= ini && l.FechaHora < finExcl)
                {
                    n++;
                    total += l.KwhConsumidos;
                    costo += l.CostoEstimado;
                    kwhDia[l.FechaHora.Date] = kwhDia.GetValueOrDefault(l.FechaHora.Date) + l.KwhConsumidos;

                    if (zonaDeDisp.TryGetValue(l.DispositivoId, out int z))
                    {
                        kwhZona[z] = kwhZona.GetValueOrDefault(z) + l.KwhConsumidos;
                        costoZona[z] = costoZona.GetValueOrDefault(z) + l.CostoEstimado;
                    }
                }
                else if (l.FechaHora >= iniBase && l.FechaHora < ini)
                {
                    baseKwh += l.KwhConsumidos;
                }
            }

            double areaTotal = listaZonas.Where(z => z.TieneGeometria).Sum(z => z.AreaM2);
            double sumaZonas = kwhZona.Values.Sum();

            List<FilaZona> filas = listaZonas
                .Where(z => kwhZona.ContainsKey(z.Id))
                .Select(z => new FilaZona(
                    z,
                    kwhZona[z.Id],
                    costoZona.GetValueOrDefault(z.Id),
                    z.AreaM2 > 0 ? kwhZona[z.Id] / z.AreaM2 : 0,
                    sumaZonas > 0 ? kwhZona[z.Id] / sumaZonas * 100.0 : 0))
                .OrderByDescending(f => f.Kwh)
                .ToList();

            List<(DateTime, double)> serie = new();
            for (int i = 0; i < dias; i++)
            {
                DateTime dia = ini.AddDays(i);
                serie.Add((dia, kwhDia.GetValueOrDefault(dia)));
            }

            double ahorro = baseKwh > 0 ? (baseKwh - total) / baseKwh * 100.0 : 0;
            double metaDiaria = baseKwh > 0 ? baseKwh * (1 - metaPct / 100.0) / dias : 0;

            return new KpiDashboard(
                ini, hasta.Date, dias, n, total, costo,
                baseKwh, ahorro, metaPct, baseKwh > 0 && ahorro >= metaPct,
                areaTotal > 0 ? total / areaTotal : 0,
                costo / dias * 30m,
                filas.Count > 0 ? filas[0].Zona.Id : null,
                filas, serie, metaDiaria);
        }
    }
}
