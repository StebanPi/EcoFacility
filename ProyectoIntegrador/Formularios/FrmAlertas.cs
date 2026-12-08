using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Controles;
using ProyectoIntegrador.Estructuras;
using ProyectoIntegrador.Infraestructure;
using ProyectoIntegrador.Services;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Formularios
{
    public partial class FrmAlertas : Form
    {
        private readonly System.Windows.Forms.Timer _timer = new System.Windows.Forms.Timer { Interval = 500 };

        private MonitorTiempoReal? _monitor;
        private int _vistaAlertas = -1;

        public FrmAlertas()
        {
            InitializeComponent();
            Ui.HabilitarVolver(this, false);

            _btnIniciar.Click += (s, e) => Iniciar();
            _btnDetener.Click += async (s, e) => await Detener();
            _btnForzar.Click += (s, e) => _monitor?.ForzarPico();
            _btnAtender.Click += (s, e) => AtenderSiguiente();
            _btnVaciar.Click += (s, e) => VaciarCola();

            _timer.Tick += (s, e) => RefrescarContadores();
            Load += (s, e) => Preparar();
            FormClosing += (s, e) =>
            {
                _timer.Stop();
                _monitor?.Stop();
            };
        }

        private void Preparar()
        {
            RepositoryLectura repoLecturas = new RepositoryLectura();
            List<Dispositivo> dispositivos = new RepositoryDispositivo().GetAll().ToList();
            Dictionary<int, int> zonaDe = dispositivos.ToDictionary(d => d.Id, d => d.ZonaId);

            ServiciosApp.Alertas.Precargar(repoLecturas.GetAll());

            _monitor = new MonitorTiempoReal(dispositivos, repoLecturas, ServiciosApp.Alertas,
                id => zonaDe.GetValueOrDefault(id));
            _monitor.LecturaProcesada += l => EnUi(() => AgregarLectura(l, zonaDe));
            _monitor.AlertaGenerada += a => EnUi(RefrescarAlertas);
            _monitor.ErrorOcurrido += ex => EnUi(() => _lblEstado.Text = "Error: " + ex.Message);

            if (!dispositivos.Any(d => d.Estado == "Encendido"))
            {
                _btnIniciar.Enabled = false;
                _lblEstado.Text = "No hay dispositivos encendidos: registre dispositivos o cargue los datos de demostración.";
            }

            RefrescarAlertas();
            _timer.Start();
        }

        private void EnUi(Action accion)
        {
            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }

            try
            {
                BeginInvoke(accion);
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void Iniciar()
        {
            if (_monitor == null)
            {
                return;
            }

            _monitor.IntervaloMs = (int)_numIntervalo.Value;
            _monitor.ProbabilidadPico = (double)_numPico.Value / 100.0;
            try
            {
                _monitor.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Alertas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _btnIniciar.Enabled = false;
            _btnDetener.Enabled = true;
            _lblEstado.Text = "Monitoreando...";
        }

        private async Task Detener()
        {
            if (_monitor == null)
            {
                return;
            }

            _btnDetener.Enabled = false;
            _lblEstado.Text = "Deteniendo y guardando...";
            await _monitor.StopAsync();
            _btnIniciar.Enabled = true;
            _lblEstado.Text = "Detenido";
            RefrescarContadores();
        }

        private void AgregarLectura(Lectura l, Dictionary<int, int> zonaDe)
        {
            ListViewItem item = new ListViewItem(new[]
            {
                l.FechaHora.ToString("HH:mm:ss"),
                $"#{l.DispositivoId}",
                zonaDe.GetValueOrDefault(l.DispositivoId).ToString(),
                l.KwhConsumidos.ToString("N3"),
                Moneda.Cop(l.CostoEstimado)
            });
            _lvLecturas.Items.Insert(0, item);
            while (_lvLecturas.Items.Count > 300)
            {
                _lvLecturas.Items.RemoveAt(_lvLecturas.Items.Count - 1);
            }
        }

        private void RefrescarContadores()
        {
            if (_monitor != null)
            {
                _lblProcesadas.Text = $"Procesadas: {_monitor.Procesadas}";
                _lblPendientes.Text = $"En cola de eventos: {_monitor.Pendientes}";
            }

            if (ServiciosApp.ColaAlertas.Count != _vistaAlertas)
            {
                RefrescarAlertas();
            }
        }

        private void RefrescarAlertas()
        {
            List<Alerta> alertas = ServiciosApp.ColaAlertas.Snapshot();
            _vistaAlertas = alertas.Count;
            _lblAlertas.Text = $"Alertas activas: {alertas.Count}";

            _lvAlertas.BeginUpdate();
            _lvAlertas.Items.Clear();
            foreach (Alerta a in alertas.Take(200))
            {
                ListViewItem item = new ListViewItem(new[]
                {
                    a.Severidad.ToString(),
                    a.FechaHora.ToString("HH:mm:ss"),
                    $"#{a.DispositivoId}",
                    a.ZonaId.ToString(),
                    a.Mensaje
                })
                {
                    BackColor = ColorSeveridad(a.Severidad)
                };
                _lvAlertas.Items.Add(item);
            }
            _lvAlertas.EndUpdate();
        }

        private static Color ColorSeveridad(Severidad s)
        {
            return s switch
            {
                Severidad.Critica => Color.FromArgb(255, 205, 210),
                Severidad.Alta => Color.FromArgb(255, 224, 178),
                Severidad.Media => Color.FromArgb(255, 249, 196),
                _ => Color.FromArgb(225, 245, 254)
            };
        }

        private void AtenderSiguiente()
        {
            if (ServiciosApp.ColaAlertas.TryDesencolar(out Alerta? alerta) && alerta != null)
            {
                Logger.Info("Alerta atendida: " + alerta);
                RefrescarAlertas();
                MessageBox.Show(alerta.ToString(), "Alerta atendida (mayor prioridad)", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("No hay alertas pendientes.", "Alertas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void VaciarCola()
        {
            ServiciosApp.ColaAlertas.Limpiar();
            RefrescarAlertas();
        }
    }
}
