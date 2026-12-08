using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Infraestructure;
using ProyectoIntegrador.Services;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Formularios
{
    public partial class FrmConfiguracion : Form
    {
        private readonly RepositoryInstalacion _repoI = new RepositoryInstalacion();
        private readonly RepositoryZona _repoZ = new RepositoryZona();
        private readonly RepositoryDispositivo _repoD = new RepositoryDispositivo();
        private readonly RepositoryMedidor _repoM = new RepositoryMedidor();

        private List<Instalacion> _edificios = new();
        private bool _cargando;

        public FrmConfiguracion()
        {
            InitializeComponent();

            _barraAcciones.Enabled = Sesion.EsAdministrador;
            if (!Sesion.EsAdministrador)
            {
                _lblNota.Text = "Solo el administrador puede modificar la configuración.";
            }

            _cmbFiltro.SelectedIndexChanged += (s, e) => { if (!_cargando) Refrescar(); };
            _btnToggleMedidor.Click += (s, e) => CambiarMedidor();
            _btnAsignar.Click += (s, e) => AsignarFaltantes();
            _btnNuevoUsuario.Click += (s, e) => NuevoUsuario();

            Load += (s, e) => Cargar();
        }

        private int? ZonaSeleccionada() => _grid.CurrentRow?.Cells["Id"].Value is int id ? id : (int?)null;

        private Instalacion? EdificioFiltrado =>
            _cmbFiltro.SelectedIndex > 0 && _cmbFiltro.SelectedIndex - 1 < _edificios.Count ? _edificios[_cmbFiltro.SelectedIndex - 1] : null;

        private void Cargar()
        {
            MedidorService.AsegurarMedidores(_repoZ.GetAll(), _repoM);

            _cargando = true;
            int previo = _cmbFiltro.SelectedIndex;
            _edificios = _repoI.GetAll().OrderBy(i => i.Id).ToList();
            _cmbFiltro.Items.Clear();
            _cmbFiltro.Items.Add("Todos los edificios");
            foreach (Instalacion i in _edificios)
            {
                _cmbFiltro.Items.Add(i.Nombre);
            }
            _cmbFiltro.SelectedIndex = previo >= 0 && previo < _cmbFiltro.Items.Count ? previo : 0;
            _cargando = false;

            Refrescar();
        }

        private void Refrescar()
        {
            Instalacion? filtro = EdificioFiltrado;
            Dictionary<int, string> nombres = _edificios.ToDictionary(i => i.Id, i => i.Nombre);
            Dictionary<int, int> dispositivosPorZona = _repoD.GetAll().GroupBy(d => d.ZonaId).ToDictionary(g => g.Key, g => g.Count());
            Dictionary<int, Medidor> medidores = _repoM.GetAll().ToDictionary(m => m.ZonaId, m => m);

            List<Zona> zonas = _repoZ.GetAll().Where(z => filtro == null || z.InstalacionId == filtro.Id)
                                     .OrderBy(z => z.InstalacionId).ThenBy(z => z.Id).ToList();

            _grid.DataSource = zonas.Select(z => new
            {
                Id = z.Id,
                Edificio = nombres.GetValueOrDefault(z.InstalacionId, "?"),
                Zona = z.Nombre,
                Tipo = z.Tipo,
                Capacidad = z.Capacidad,
                Medidor = medidores.TryGetValue(z.Id, out Medidor? m) ? m.Codigo : "—",
                Estado_medidor = medidores.TryGetValue(z.Id, out Medidor? m2) ? (m2.Activo ? "Activo" : "Inactivo") : "—",
                Dispositivos = dispositivosPorZona.GetValueOrDefault(z.Id)
            }).ToList();

            if (_grid.Columns["Estado_medidor"] != null)
            {
                _grid.Columns["Estado_medidor"]!.HeaderText = "Estado del medidor";
            }

            bool hay = zonas.Count > 0;
            _btnToggleMedidor.Enabled = hay;
        }

        private void CambiarMedidor()
        {
            int? id = ZonaSeleccionada();
            if (id == null) return;

            Medidor? m = _repoM.PorZona(id.Value);
            if (m == null) return;

            try
            {
                m.Activo = !m.Activo;
                _repoM.Guardar(m);
                Refrescar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Medidores", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void NuevoUsuario()
        {
            if (!Sesion.EsAdministrador) return;

            using FrmRegistroUsuario registro = new FrmRegistroUsuario(false);
            if (registro.ShowDialog(this) == DialogResult.OK)
            {
                MessageBox.Show($"Usuario «{registro.NombreUsuario}» creado correctamente.", "Usuarios",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void AsignarFaltantes()
        {
            try
            {
                int creados = MedidorService.AsegurarMedidores(_repoZ.GetAll(), _repoM);
                MessageBox.Show(creados == 0 ? "Todas las zonas ya tienen su medidor." : $"Se asignaron {creados} medidores.",
                    "Medidores", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Refrescar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Medidores", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void _cmbFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
