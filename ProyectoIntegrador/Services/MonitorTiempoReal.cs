using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Estructuras;
using ProyectoIntegrador.Infraestructure;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Services
{
    /// <summary>
    /// Pipeline productor-consumidor: sensores simulados → ColaEventos → procesador
    /// (persiste por lotes, evalúa alertas y las encola en el heap).
    /// Los eventos se disparan desde hilos de fondo: la UI debe usar BeginInvoke.
    /// </summary>
    public class MonitorTiempoReal
    {
        private readonly IReadOnlyList<Dispositivo> _dispositivos;
        private readonly RepositoryLectura _repo;
        private readonly AlertaService _alertas;
        private readonly Func<int, int> _zonaDe;
        private readonly ColaEventos<Lectura> _cola = new();
        private readonly Random _rnd = new();

        private CancellationTokenSource? _cts;
        private Task? _productor;
        private Task? _consumidor;
        private volatile bool _productorTerminado;
        private volatile bool _forzarPico;
        private int _ultimoId;
        private int _procesadas;

        public int IntervaloMs { get; set; } = 500;
        public double ProbabilidadPico { get; set; } = 0.05;
        public int Procesadas => Volatile.Read(ref _procesadas);
        public int Pendientes => _cola.Count;
        public bool EnEjecucion => _cts != null;

        public event Action<Lectura>? LecturaProcesada;
        public event Action<Alerta>? AlertaGenerada;
        public event Action<Exception>? ErrorOcurrido;

        public MonitorTiempoReal(IReadOnlyList<Dispositivo> dispositivos, RepositoryLectura repo,
            AlertaService alertas, Func<int, int> zonaDe)
        {
            _dispositivos = dispositivos;
            _repo = repo;
            _alertas = alertas;
            _zonaDe = zonaDe;
        }

        public void Start()
        {
            if (_cts != null)
            {
                return;
            }

            List<Dispositivo> activos = _dispositivos.Where(d => d.Estado == "Encendido").ToList();
            if (activos.Count == 0)
            {
                throw new ReglaNegocioException("No hay dispositivos encendidos para simular. Registre dispositivos primero.");
            }

            _ultimoId = _repo.GetAll().Select(l => l.Id).DefaultIfEmpty(0).Max();
            _productorTerminado = false;
            _cts = new CancellationTokenSource();
            CancellationToken ct = _cts.Token;

            _productor = Task.Run(() => ProducirAsync(activos, ct));
            _consumidor = Task.Run(ConsumirAsync);
        }

        /// <summary>La próxima lectura generada será un pico anómalo (útil para demostrar las alertas).</summary>
        public void ForzarPico()
        {
            _forzarPico = true;
        }

        public async Task StopAsync()
        {
            CancellationTokenSource? cts = _cts;
            if (cts == null)
            {
                return;
            }

            cts.Cancel();
            await Task.WhenAll(_productor!, _consumidor!);
            cts.Dispose();
            _cts = null;
        }

        /// <summary>Versión bloqueante (para FormClosing).</summary>
        public void Stop()
        {
            CancellationTokenSource? cts = _cts;
            if (cts == null)
            {
                return;
            }

            cts.Cancel();
            Task.WaitAll(new[] { _productor!, _consumidor! }, 5000);
            cts.Dispose();
            _cts = null;
        }

        private async Task ProducirAsync(List<Dispositivo> activos, CancellationToken ct)
        {
            try
            {
                while (!ct.IsCancellationRequested)
                {
                    Dispositivo d = activos[_rnd.Next(activos.Count)];
                    DateTime ahora = DateTime.Now;
                    double prob = _forzarPico ? 1.0 : ProbabilidadPico;
                    _forzarPico = false;
                    double kwh = GeneradorLecturas.Kwh(d, ahora, _rnd, prob);

                    _cola.Encolar(new Lectura
                    {
                        DispositivoId = d.Id,
                        FechaHora = ahora,
                        KwhConsumidos = kwh,
                        CostoEstimado = ConsumoService.CalcularCosto(kwh)
                    });

                    await Task.Delay(Math.Max(10, IntervaloMs), ct);
                }
            }
            catch (OperationCanceledException)
            {
                // parada normal
            }
            finally
            {
                _productorTerminado = true;
            }
        }

        private async Task ConsumirAsync()
        {
            while (true)
            {
                int n = Drenar();
                if (n == 0)
                {
                    if (_productorTerminado && _cola.Count == 0)
                    {
                        break;
                    }
                    await Task.Delay(50);
                }
            }
        }

        private int Drenar()
        {
            List<Lectura> lote = new();
            while (lote.Count < 200 && _cola.TryDesencolar(out Lectura? l))
            {
                lote.Add(l!);
            }

            if (lote.Count == 0)
            {
                return 0;
            }

            try
            {
                foreach (Lectura l in lote)
                {
                    l.Id = ++_ultimoId;
                    _repo.Add(l);
                    Alerta? alerta = _alertas.Evaluar(l, _zonaDe(l.DispositivoId));
                    Interlocked.Increment(ref _procesadas);
                    LecturaProcesada?.Invoke(l);
                    if (alerta != null)
                    {
                        AlertaGenerada?.Invoke(alerta);
                    }
                }
                _repo.Commit();
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "MonitorTiempoReal.Drenar");
                ErrorOcurrido?.Invoke(ex);
            }
            return lote.Count;
        }
    }
}
