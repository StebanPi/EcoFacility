using System.Diagnostics;
using System.Text;
using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Controles;
using ProyectoIntegrador.Infraestructure;
using ProyectoIntegrador.Services;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Formularios
{
    public partial class FrmHistoricos : Form
    {
        private RepositoryLectura _repo = null!;
        private List<Lectura> _todas = new();
        private CancellationTokenSource? _cts;

        public FrmHistoricos()
        {
            InitializeComponent();
            Ui.HabilitarVolver(this, false);

            _btnBuscar.Click += (s, e) => Buscar();
            _btnBenchmark.Click += async (s, e) => await Benchmark();
            _btnResumen.Click += async (s, e) => await Resumen();
            _btnGenerar.Click += async (s, e) => await Generar();
            _btnCancelar.Click += (s, e) => _cts?.Cancel();

            Load += async (s, e) => await CargarAsync();
            FormClosing += (s, e) => _cts?.Cancel();
        }

        private void SetOcupado(bool ocupado)
        {
            _btnGenerar.Enabled = !ocupado;
            _btnResumen.Enabled = !ocupado;
            _btnBenchmark.Enabled = !ocupado;
            _btnBuscar.Enabled = !ocupado;
            _btnCancelar.Enabled = ocupado;
            if (!ocupado)
            {
                _barra.Value = 0;
            }
        }

        private IProgress<int> NuevoProgreso()
        {
            return new Progress<int>(p => _barra.Value = Math.Clamp(p, 0, 100));
        }

        private async Task CargarAsync()
        {
            SetOcupado(true);
            _lblEstado.Text = "Cargando histórico...";
            try
            {
                _repo = await Task.Run(() => new RepositoryLectura());
                _todas = await Task.Run(() => HistoricoService.OrdenarPorFecha(_repo.GetAll()));

                if (_todas.Count > 0)
                {
                    _dtpDesde.Value = _todas[0].FechaHora.Date;
                    _dtpHasta.Value = _todas[_todas.Count - 1].FechaHora.Date;
                }
                _lblEstado.Text = $"{_todas.Count:N0} lecturas cargadas.";
            }
            finally
            {
                SetOcupado(false);
            }
            Buscar();
        }

        private void Buscar()
        {
            Stopwatch reloj = Stopwatch.StartNew();

            DateTime hasta = _dtpHasta.Value.Date.AddDays(1).AddTicks(-1);
            List<Lectura> lista = HistoricoService.FiltrarRango(_todas, _dtpDesde.Value.Date, hasta);

            if (int.TryParse(_txtDispositivo.Text.Trim(), out int dispositivoId))
            {
                lista = lista.Where(l => l.DispositivoId == dispositivoId).ToList();
            }

            if (_cmbNivel.SelectedIndex > 0)
            {
                string nivel = _cmbNivel.SelectedItem?.ToString() ?? "Normal";
                lista = HistoricoService.ClasificarPorNivel(lista)[nivel];
            }

            switch (_cmbOrden.SelectedIndex)
            {
                case 1:
                    lista = HistoricoService.Ordenar(lista, (a, b) => b.FechaHora.CompareTo(a.FechaHora));
                    break;
                case 2:
                    lista = HistoricoService.OrdenarPorKwh(lista, false);
                    break;
                case 3:
                    lista = HistoricoService.OrdenarPorKwh(lista, true);
                    break;
            }

            reloj.Stop();
            _grid.DataSource = null;
            _grid.DataSource = lista;
            DarFormato();
            _lblEstado.Text = $"{lista.Count:N0} resultados en {reloj.Elapsed.TotalMilliseconds:F1} ms  |  {lista.Sum(l => l.KwhConsumidos):N1} kWh";
        }

        private void DarFormato()
        {
            DataGridViewColumn? fecha = _grid.Columns["FechaHora"];
            if (fecha != null) fecha.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
            DataGridViewColumn? kwh = _grid.Columns["KwhConsumidos"];
            if (kwh != null) kwh.DefaultCellStyle.Format = "N3";
            DataGridViewColumn? costo = _grid.Columns["CostoEstimado"];
            if (costo != null)
            {
                costo.DefaultCellStyle.Format = "C0";
                costo.DefaultCellStyle.FormatProvider = Moneda.Formato;
            }
        }

        private async Task Generar()
        {
            List<Dispositivo> dispositivos = new RepositoryDispositivo().GetAll().ToList();
            if (!dispositivos.Any(d => d.Estado == "Encendido"))
            {
                MessageBox.Show("No hay dispositivos encendidos. Registre dispositivos o cargue los datos de demostración desde el menú principal.",
                    "Históricos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _cts = new CancellationTokenSource();
            SetOcupado(true);
            _lblEstado.Text = "Generando histórico...";
            try
            {
                int n = await ProcesadorHistoricos.GenerarAsync(dispositivos, _repo, (int)_numDias.Value,
                    DateTime.Today, null, NuevoProgreso(), _cts.Token);

                _todas = HistoricoService.OrdenarPorFecha(_repo.GetAll());
                _dtpDesde.Value = _todas[0].FechaHora.Date;
                _dtpHasta.Value = _todas[_todas.Count - 1].FechaHora.Date;
                _lblEstado.Text = $"{n:N0} lecturas generadas y guardadas.";
            }
            catch (OperationCanceledException)
            {
                _lblEstado.Text = "Generación cancelada: no se guardó nada.";
            }
            catch (Exception ex)
            {
                _lblEstado.Text = "Error al generar histórico.";
                MessageBox.Show(ex.Message, "Históricos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _cts.Dispose();
                _cts = null;
                SetOcupado(false);
            }
            Buscar();
        }

        private async Task Resumen()
        {
            if (_todas.Count == 0)
            {
                MessageBox.Show("No hay lecturas para procesar.", "Históricos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Dictionary<int, int> zonaDe = new RepositoryDispositivo().GetAll().ToDictionary(d => d.Id, d => d.ZonaId);
            Dictionary<int, string> nombres = new RepositoryZona().GetAll().ToDictionary(z => z.Id, z => z.Nombre);

            _cts = new CancellationTokenSource();
            SetOcupado(true);
            _lblEstado.Text = "Procesando...";
            try
            {
                ResumenHistorico r = await ProcesadorHistoricos.ProcesarAsync(_todas, zonaDe, NuevoProgreso(), _cts.Token);

                KeyValuePair<int, double> zonaTop = r.KwhPorZona.Count > 0 ? r.KwhPorZona.MaxBy(p => p.Value) : default;
                KeyValuePair<DateTime, double> diaPico = r.KwhPorDia.MaxBy(p => p.Value);

                StringBuilder sb = new();
                sb.AppendLine($"Lecturas procesadas: {r.Total:N0}");
                sb.AppendLine($"Energía total: {r.TotalKwh:N1} kWh");
                sb.AppendLine($"Costo total: {Moneda.Cop(r.TotalCosto)}");
                sb.AppendLine($"Promedio diario: {r.TotalKwh / r.KwhPorDia.Count:N1} kWh");
                sb.AppendLine($"Día de mayor consumo: {diaPico.Key:yyyy-MM-dd} ({diaPico.Value:N1} kWh)");
                if (r.KwhPorZona.Count > 0)
                {
                    sb.AppendLine($"Zona de mayor consumo: {nombres.GetValueOrDefault(zonaTop.Key, "#" + zonaTop.Key)} ({zonaTop.Value:N1} kWh)");
                }
                sb.AppendLine();
                sb.AppendLine("Top 3 lecturas más altas:");
                foreach (Lectura l in r.TopPicos.Take(3))
                {
                    sb.AppendLine("  " + l);
                }
                sb.AppendLine();
                sb.AppendLine($"Tiempo de procesamiento: {r.Duracion.TotalMilliseconds:F0} ms");

                MessageBox.Show(sb.ToString(), "Resumen del histórico", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _lblEstado.Text = "Resumen completado.";
            }
            catch (OperationCanceledException)
            {
                _lblEstado.Text = "Procesamiento cancelado.";
            }
            catch (Exception ex)
            {
                _lblEstado.Text = "Error al procesar histórico.";
                MessageBox.Show(ex.Message, "Históricos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _cts.Dispose();
                _cts = null;
                SetOcupado(false);
            }
        }

        private async Task Benchmark()
        {
            SetOcupado(true);
            _lblEstado.Text = "Comparando algoritmos...";
            try
            {
                string reporte = await Task.Run(() => BenchmarkService.Comparar(_todas));
                MessageBox.Show(reporte, "Comparación de algoritmos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _lblEstado.Text = "Comparación completada.";
            }
            finally
            {
                SetOcupado(false);
            }
        }
    }
}
