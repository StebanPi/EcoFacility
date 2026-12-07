using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Infraestructure;
using ProyectoIntegrador.Services;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Formularios
{
    /// <summary>
    /// Simulación de lecturas: un Timer genera, en cada tick, una lectura de un dispositivo encendido,
    /// la guarda y evalúa si es una anomalía.
    /// </summary>
    public partial class FrmSimulacion : Form
    {
        private readonly System.Windows.Forms.Timer _timer = new System.Windows.Forms.Timer();
        private readonly Random _rnd = new Random();
        private RepositoryLectura _repoL = null!;
        private List<Dispositivo> _dispositivos = new();
        private int _ultimoId;

        public FrmSimulacion()
        {
            InitializeComponent();

            _btnIniciar.Click += (s, e) => Iniciar();
            _btnDetener.Click += (s, e) => Detener();
            _btnUna.Click += (s, e) => GenerarLectura();
            _btnLimpiar.Click += (s, e) => Limpiar();
            _timer.Tick += (s, e) => GenerarLectura();

            FormClosing += (s, e) => _timer.Stop();
            Load += (s, e) => Cargar();
        }

        private void Cargar()
        {
            _repoL = new RepositoryLectura();
            _dispositivos = new RepositoryDispositivo().GetAll().Where(d => d.Estado == "Encendido").ToList();
            _ultimoId = _repoL.GetAll().Select(l => l.Id).DefaultIfEmpty(0).Max();
            ServiciosApp.Alertas.Precargar(_repoL.GetAll());

            if (_dispositivos.Count == 0)
            {
                _btnIniciar.Enabled = false;
                _btnUna.Enabled = false;
                _lblEstado.Text = "No hay dispositivos encendidos. Regístrelos o cargue los datos de demostración.";
            }
            Refrescar();
        }

        private void Iniciar()
        {
            _timer.Interval = (int)_numIntervalo.Value;
            _timer.Start();
            _btnIniciar.Enabled = false;
            _btnDetener.Enabled = true;
            _lblEstado.ForeColor = Color.DarkGreen;
            _lblEstado.Text = "Simulando...";
        }

        private void Detener()
        {
            _timer.Stop();
            _btnIniciar.Enabled = _dispositivos.Count > 0;
            _btnDetener.Enabled = false;
            _lblEstado.ForeColor = Color.Black;
            _lblEstado.Text = "Detenido";
        }

        private void GenerarLectura()
        {
            if (_dispositivos.Count == 0)
            {
                return;
            }

            Dispositivo d = _dispositivos[_rnd.Next(_dispositivos.Count)];
            DateTime ahora = DateTime.Now;
            double kwh = GeneradorLecturas.Kwh(d, ahora, _rnd, 0.05);

            Lectura lectura = new Lectura(++_ultimoId, d.Id, ahora, kwh, ConsumoService.CalcularCosto(kwh));
            _repoL.Guardar(lectura);

            Alerta? alerta = ServiciosApp.Alertas.Evaluar(lectura, d.ZonaId);
            if (alerta != null)
            {
                _lblEstado.ForeColor = Color.DarkOrange;
                _lblEstado.Text = "⚠ " + alerta;
            }
            Refrescar();
        }

        private void Limpiar()
        {
            if (MessageBox.Show("¿Borrar todo el historial de lecturas?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            foreach (Lectura l in _repoL.GetAll().ToList())
            {
                _repoL.Delete(l.Id);
            }
            _repoL.Commit();
            _ultimoId = 0;
            ServiciosApp.Alertas.Precargar(Enumerable.Empty<Lectura>());
            Refrescar();
        }

        private void Refrescar()
        {
            List<Lectura> todas = _repoL.GetAll().ToList();
            _lblTotal.Text = todas.Count.ToString("N0");
            _lblKwh.Text = $"{todas.Sum(l => l.KwhConsumidos):N1} kWh";
            _lblCosto.Text = Moneda.Cop(todas.Sum(l => l.CostoEstimado));
            _lblUltima.Text = todas.Count > 0 ? todas.OrderByDescending(l => l.Id).First().FechaHora.ToString("HH:mm:ss") : "—";

            _grid.DataSource = todas.OrderByDescending(l => l.Id).Take(200).Select(l => new
            {
                Id = l.Id,
                Dispositivo = l.DispositivoId,
                Fecha = l.FechaHora.ToString("yyyy-MM-dd HH:mm:ss"),
                kWh = l.KwhConsumidos.ToString("N3"),
                Costo = Moneda.Cop(l.CostoEstimado)
            }).ToList();
        }
    }
}
