using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Infraestructure;

namespace ProyectoIntegrador.Services
{
    public record ResumenHistorico(
        int Total, double TotalKwh, decimal TotalCosto,
        Dictionary<int, double> KwhPorZona, Dictionary<DateTime, double> KwhPorDia,
        List<Lectura> TopPicos, TimeSpan Duracion);

    /// <summary>Procesamiento asíncrono de históricos: resumen y generación con progreso y cancelación.</summary>
    public static class ProcesadorHistoricos
    {
        public static Task<ResumenHistorico> ProcesarAsync(IReadOnlyList<Lectura> lecturas,
            IReadOnlyDictionary<int, int> zonaDeDispositivo, IProgress<int>? progreso = null, CancellationToken ct = default)
        {
            return Task.Run(() =>
            {
                DateTime inicio = DateTime.Now;
                Dictionary<int, double> porZona = new();
                Dictionary<DateTime, double> porDia = new();
                double totalKwh = 0;
                decimal totalCosto = 0;
                int paso = Math.Max(1, lecturas.Count / 100);

                for (int i = 0; i < lecturas.Count; i++)
                {
                    if (i % paso == 0)
                    {
                        ct.ThrowIfCancellationRequested();
                        progreso?.Report((int)(100L * i / Math.Max(1, lecturas.Count)));
                    }

                    Lectura l = lecturas[i];
                    totalKwh += l.KwhConsumidos;
                    totalCosto += l.CostoEstimado;
                    porDia[l.FechaHora.Date] = porDia.GetValueOrDefault(l.FechaHora.Date) + l.KwhConsumidos;
                    if (zonaDeDispositivo.TryGetValue(l.DispositivoId, out int z))
                    {
                        porZona[z] = porZona.GetValueOrDefault(z) + l.KwhConsumidos;
                    }
                }

                ct.ThrowIfCancellationRequested();
                List<Lectura> top = HistoricoService.OrdenarPorKwh(lecturas, descendente: true).Take(10).ToList();
                progreso?.Report(100);

                return new ResumenHistorico(lecturas.Count, totalKwh, totalCosto, porZona, porDia, top, DateTime.Now - inicio);
            }, ct);
        }

        /// <summary>
        /// Genera lecturas horarias simuladas de los últimos <paramref name="dias"/> días para todos los
        /// dispositivos encendidos y las persiste en un solo Commit. Devuelve la cantidad creada.
        /// </summary>
        public static Task<int> GenerarAsync(IReadOnlyList<Dispositivo> dispositivos, RepositoryLectura repo,
            int dias, DateTime hasta, int? semilla = null, IProgress<int>? progreso = null, CancellationToken ct = default)
        {
            return Task.Run(() =>
            {
                Random rnd = semilla.HasValue ? new Random(semilla.Value) : new Random();
                List<Dispositivo> activos = dispositivos.Where(d => d.Estado == "Encendido").ToList();
                int siguienteId = repo.GetAll().Select(l => l.Id).DefaultIfEmpty(0).Max() + 1;
                DateTime primerDia = hasta.Date.AddDays(-(dias - 1));
                List<Lectura> nuevas = new(dias * 24 * Math.Max(1, activos.Count));

                for (int d = 0; d < dias; d++)
                {
                    ct.ThrowIfCancellationRequested();
                    for (int h = 0; h < 24; h++)
                    {
                        DateTime momento = primerDia.AddDays(d).AddHours(h);
                        foreach (Dispositivo disp in activos)
                        {
                            double kwh = GeneradorLecturas.Kwh(disp, momento, rnd, 0.01);
                            nuevas.Add(new Lectura(siguienteId++, disp.Id, momento, kwh, ConsumoService.CalcularCosto(kwh)));
                        }
                    }
                    progreso?.Report((int)(90L * (d + 1) / dias));
                }

                ct.ThrowIfCancellationRequested();
                foreach (Lectura l in nuevas)
                {
                    repo.Add(l);
                }
                repo.Commit();
                progreso?.Report(100);
                return nuevas.Count;
            }, ct);
        }
    }
}
