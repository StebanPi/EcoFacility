using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Estructuras;
using ProyectoIntegrador.Infraestructure;
using ProyectoIntegrador.Services;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Tests
{
    public class ServiciosTests : IDisposable
    {
        private readonly string _dir;

        public ServiciosTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "pi_serv_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_dir);
        }

        public void Dispose()
        {
            try { Directory.Delete(_dir, true); } catch { }
        }

        private string Ruta(string nombre) => Path.Combine(_dir, nombre);

        private static Lectura L(int id, int disp, DateTime f, double kwh)
        {
            return new Lectura(id, disp, f, kwh, (decimal)kwh * 850m);
        }

        // ---------- Históricos ----------
        [Fact]
        public void Historico_OrdenarPorFecha_YPorKwh()
        {
            DateTime t = new(2026, 3, 1);
            var datos = new[] { L(1, 1, t.AddDays(2), 5), L(2, 1, t, 9), L(3, 1, t.AddDays(1), 1) };

            Assert.Equal(new[] { 2, 3, 1 }, HistoricoService.OrdenarPorFecha(datos).Select(l => l.Id));
            Assert.Equal(new[] { 2, 1, 3 }, HistoricoService.OrdenarPorKwh(datos, descendente: true).Select(l => l.Id));
        }

        [Fact]
        public void Historico_MergeSort_CoincideConOrdenamientoDeLaBiblioteca()
        {
            Random rnd = new(42);
            DateTime t = new(2026, 1, 1);
            var datos = Enumerable.Range(0, 500).Select(i => L(i, 1, t.AddMinutes(rnd.Next(100000)), i)).ToList();

            var propio = HistoricoService.OrdenarPorFecha(datos).Select(l => l.FechaHora).ToList();
            var referencia = datos.Select(l => l.FechaHora).OrderBy(f => f).ToList();

            Assert.Equal(referencia, propio);
        }

        [Fact]
        public void Historico_BusquedaBinariaYRango()
        {
            DateTime t = new(2026, 3, 1);
            var ord = HistoricoService.OrdenarPorFecha(
                Enumerable.Range(0, 10).Select(i => L(i, 1, t.AddDays(i), i)));

            Assert.Equal(3, HistoricoService.PrimerIndiceDesde(ord, t.AddDays(3)));
            Assert.Equal(10, HistoricoService.PrimerIndiceDesde(ord, t.AddDays(30)));

            var rango = HistoricoService.FiltrarRango(ord, t.AddDays(2), t.AddDays(4));
            Assert.Equal(new[] { 2, 3, 4 }, rango.Select(l => l.Id));
        }

        [Fact]
        public void Historico_ClasificaPorNivel()
        {
            DateTime t = new(2026, 3, 1);
            var datos = new[] { L(1, 1, t, 1), L(2, 1, t, 10), L(3, 1, t, 19) }; // promedio 10
            var c = HistoricoService.ClasificarPorNivel(datos);

            Assert.Single(c["Bajo"]);
            Assert.Single(c["Normal"]);
            Assert.Single(c["Alto"]);
        }

        [Fact]
        public void Benchmark_DevuelveReporte()
        {
            DateTime t = new(2026, 3, 1);
            var datos = Enumerable.Range(0, 200).Select(i => L(i, 1, t.AddHours(i), i)).ToList();

            string reporte = BenchmarkService.Comparar(datos);

            Assert.Contains("Merge Sort", reporte);
            Assert.Contains("Binaria", reporte);
        }

        // ---------- Consumo y dashboard ----------
        [Fact]
        public void Consumo_AcumulaPorZona()
        {
            DateTime t = new(2026, 3, 1);
            var disp = new[]
            {
                new Dispositivo(1, 10, "A", "", "Encendido", 100),
                new Dispositivo(2, 10, "B", "", "Encendido", 100),
                new Dispositivo(3, 20, "C", "", "Encendido", 100)
            };
            var lecturas = new[] { L(1, 1, t, 2), L(2, 2, t, 3), L(3, 3, t, 4), L(4, 99, t, 100) };

            ConsumoService svc = new(disp, lecturas);
            var porZona = svc.ConsumoKwhPorZona();

            Assert.Equal(5, porZona[10]);
            Assert.Equal(4, porZona[20]);
            Assert.Equal(9, svc.TotalKwh());
            Assert.Equal(10, svc.ZonaMayorConsumo());
        }

        [Fact]
        public void Dashboard_CalculaAhorroContraLineaBase()
        {
            var zonas = new[] { new Zona(10, 1, "A", "") { Ancho = 10, Alto = 10 } };
            var disp = new[] { new Dispositivo(1, 10, "D", "", "Encendido", 100) };
            DateTime t = new(2026, 3, 3);
            var lecturas = new[]
            {
                L(1, 1, t.AddDays(-2), 10), L(2, 1, t.AddDays(-1), 10),   // línea base: 20 kWh
                L(3, 1, t, 8), L(4, 1, t.AddDays(1), 8)                   // periodo: 16 kWh
            };

            KpiDashboard k = DashboardService.Calcular(zonas, disp, lecturas, t, t.AddDays(1), 10);

            Assert.Equal(2, k.Dias);
            Assert.Equal(16, k.TotalKwh);
            Assert.Equal(20, k.ConsumoBaseKwh);
            Assert.Equal(20.0, k.AhorroPct, 6);
            Assert.True(k.MetaCumplida);
            Assert.Equal(0.16, k.KwhPorM2, 6);
            Assert.Equal(2, k.Serie.Count);
            Assert.Equal(9.0, k.MetaDiariaKwh, 6);   // 20 · 0.9 / 2
            Assert.Equal(10, k.ZonaMayorId);
        }

        [Fact]
        public void Dashboard_SinLineaBase_NoInventaAhorro()
        {
            var zonas = new[] { new Zona(10, 1, "A", "") };
            var disp = new[] { new Dispositivo(1, 10, "D", "", "Encendido", 100) };
            DateTime t = new(2026, 3, 3);

            KpiDashboard k = DashboardService.Calcular(zonas, disp, new[] { L(1, 1, t, 5) }, t, t, 10);

            Assert.Equal(0, k.AhorroPct);
            Assert.False(k.MetaCumplida);
        }

        [Fact]
        public void Dashboard_Ventana_SeAnclaEnLaUltimaLectura()
        {
            DateTime t = new(2026, 3, 10, 15, 0, 0);
            var lecturas = new[] { L(1, 1, t.AddDays(-20), 1), L(2, 1, t, 1) };

            var (desde, hasta) = DashboardService.Ventana(lecturas, 7);

            Assert.Equal(new DateTime(2026, 3, 10), hasta);
            Assert.Equal(new DateTime(2026, 3, 4), desde);
        }

        // ---------- Plan de ahorro (Lagrange) ----------
        [Fact]
        public void PlanAhorro_RepartePorLagrangeYCumpleLaMeta()
        {
            var zonas = new[] { new Zona(1, 1, "A", "") { Capacidad = 30 }, new Zona(2, 1, "B", "") { Capacidad = 30 } };
            var kwh = new Dictionary<int, double> { [1] = 100, [2] = 100 };

            PlanAhorro plan = PlanAhorroService.Calcular(zonas, kwh, 10);

            Assert.True(plan.Alcanzable);
            Assert.Equal(20.0, plan.MetaKwh, 6);
            Assert.Equal(20.0, plan.Filas.Sum(f => f.Reduccion), 6);
            Assert.Equal(10.0, plan.Filas[0].Reduccion, 6);   // pesos iguales → reparto igual
        }

        [Fact]
        public void PlanAhorro_ZonaConMasOcupantes_ReduceMenos()
        {
            var zonas = new[] { new Zona(1, 1, "A", "") { Capacidad = 10 }, new Zona(2, 1, "B", "") { Capacidad = 90 } };
            var kwh = new Dictionary<int, double> { [1] = 100, [2] = 100 };

            PlanAhorro plan = PlanAhorroService.Calcular(zonas, kwh, 10);

            Assert.True(plan.Filas[0].Reduccion > plan.Filas[1].Reduccion);
        }

        // ---------- Alertas ----------
        [Fact]
        public void Alertas_ConsumoAnomalo_GeneraCritica()
        {
            ColaAlertas cola = new();
            AlertaService svc = new(cola);
            DateTime t = new(2026, 3, 1);

            for (int i = 0; i < 5; i++)
            {
                Assert.Null(svc.Evaluar(L(i, 1, t.AddMinutes(i), 1.0), 10));
            }

            Alerta? a = svc.Evaluar(L(6, 1, t.AddMinutes(6), 4.0), 10);

            Assert.NotNull(a);
            Assert.Equal(Severidad.Critica, a!.Severidad);
            Assert.Equal(1, cola.Count);
        }

        [Fact]
        public void Alertas_ConsumoNormal_NoGeneraAlerta()
        {
            AlertaService svc = new(new ColaAlertas());
            DateTime t = new(2026, 3, 1);

            for (int i = 0; i < 10; i++)
            {
                Assert.Null(svc.Evaluar(L(i, 1, t.AddMinutes(i), 1.0), 10));
            }
        }

        [Fact]
        public void Alertas_Precargar_DaLineaBaseInmediata()
        {
            ColaAlertas cola = new();
            AlertaService svc = new(cola);
            DateTime t = new(2026, 3, 1);
            svc.Precargar(Enumerable.Range(0, 5).Select(i => L(i, 1, t.AddHours(i), 1.0)));

            Alerta? a = svc.Evaluar(L(9, 1, t.AddHours(9), 3.5), 10);

            Assert.NotNull(a);
            Assert.Equal(Severidad.Critica, a!.Severidad);
        }

        // ---------- Geometría, generador, demo ----------
        [Fact]
        public void Geometria_AsignaPosicionesSoloUnaVez()
        {
            var zonas = new[] { new Zona(1, 1, "A", ""), new Zona(2, 1, "B", ""), new Zona(3, 2, "C", "") };

            Assert.True(GeometriaService.AsegurarGeometria(zonas));
            Assert.True(zonas.All(z => z.TieneGeometria));
            Assert.NotEqual(zonas[0].X, zonas[1].X);
            Assert.False(GeometriaService.AsegurarGeometria(zonas));
        }

        [Fact]
        public void Generador_ElPicoMultiplicaElConsumo()
        {
            Dispositivo d = new(1, 1, "D", "", "Encendido", 1000);
            DateTime t = new(2026, 3, 1, 14, 0, 0);

            double normal = GeneradorLecturas.Kwh(d, t, new Random(5), 0.0);
            double pico = GeneradorLecturas.Kwh(d, t, new Random(5), 1.0);

            Assert.True(pico > normal * 1.7);
        }

        [Fact]
        public void DatosDemo_SiembraEstructuraCoherente()
        {
            RepositoryInstalacion ri = new(Ruta("i.txt"));
            RepositoryZona rz = new(Ruta("z.txt"));
            RepositoryDispositivo rd = new(Ruta("d.txt"));

            var (i, z, d) = DatosDemo.Sembrar(ri, rz, rd);

            Assert.Equal(2, i);
            Assert.Equal(7, z);
            Assert.Equal(d, new RepositoryDispositivo(Ruta("d.txt")).GetAll().Count());
            Assert.True(rd.GetAll().All(x => rz.Exist(x.ZonaId)));
            Assert.True(rz.GetAll().All(x => x.TieneGeometria && ri.Exist(x.InstalacionId)));
        }

        // ---------- Asíncrono ----------
        [Fact]
        public async Task Procesador_ResumeHistorico()
        {
            DateTime t = new(2026, 3, 1);
            var lecturas = new List<Lectura> { L(1, 1, t, 2), L(2, 2, t.AddDays(1), 3), L(3, 1, t.AddDays(1), 5) };
            var zonaDe = new Dictionary<int, int> { [1] = 10, [2] = 20 };

            ResumenHistorico r = await ProcesadorHistoricos.ProcesarAsync(lecturas, zonaDe);

            Assert.Equal(3, r.Total);
            Assert.Equal(10.0, r.TotalKwh, 6);
            Assert.Equal(7.0, r.KwhPorZona[10], 6);
            Assert.Equal(2, r.KwhPorDia.Count);
            Assert.Equal(5.0, r.TopPicos[0].KwhConsumidos, 6);
        }

        [Fact]
        public async Task Procesador_PuedeCancelarse()
        {
            using CancellationTokenSource cts = new();
            cts.Cancel();
            var lecturas = Enumerable.Range(0, 100).Select(i => L(i, 1, DateTime.Now, 1)).ToList();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
                ProcesadorHistoricos.ProcesarAsync(lecturas, new Dictionary<int, int>(), null, cts.Token));
        }

        [Fact]
        public async Task Generador_Historico_PersisteTodoEnUnCommit()
        {
            string ruta = Ruta("lect.txt");
            RepositoryLectura repo = new(ruta);
            var disp = new[]
            {
                new Dispositivo(1, 1, "A", "", "Encendido", 500),
                new Dispositivo(2, 1, "B", "", "Encendido", 800),
                new Dispositivo(3, 1, "C", "", "Apagado", 800)
            };

            int n = await ProcesadorHistoricos.GenerarAsync(disp, repo, 2, new DateTime(2026, 3, 10), semilla: 1);

            Assert.Equal(2 * 24 * 2, n);   // solo los encendidos
            Assert.Equal(n, new RepositoryLectura(ruta).GetAll().Count());
        }

        [Fact]
        public async Task Monitor_ProcesaPersisteYSeDetieneLimpio()
        {
            string ruta = Ruta("lect.txt");
            RepositoryLectura repo = new(ruta);
            var disp = new[] { new Dispositivo(1, 5, "A", "", "Encendido", 1000) };
            MonitorTiempoReal monitor = new(disp, repo, new AlertaService(new ColaAlertas()), _ => 5) { IntervaloMs = 20 };

            monitor.Start();
            await Task.Delay(500);
            await monitor.StopAsync();

            Assert.True(monitor.Procesadas > 3);
            Assert.False(monitor.EnEjecucion);
            Assert.Equal(monitor.Procesadas, new RepositoryLectura(ruta).GetAll().Count());
        }

        [Fact]
        public void Monitor_SinDispositivosEncendidos_Lanza()
        {
            MonitorTiempoReal monitor = new(new List<Dispositivo>(), new RepositoryLectura(Ruta("l.txt")),
                new AlertaService(new ColaAlertas()), _ => 0);

            Assert.Throws<ReglaNegocioException>(() => monitor.Start());
        }
    }
}
