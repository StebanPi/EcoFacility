using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Controles;
using ProyectoIntegrador.Infraestructure;
using ProyectoIntegrador.Services;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Formularios
{
    /// <summary>
    /// Registro de infraestructura con patrón maestro-detalle:
    /// arriba el detalle del edificio (o espacio) y abajo la grilla de lo que contiene.
    /// Agregar y editar se hacen en ventanas emergentes.
    /// </summary>
    public partial class FrmEdificios : Form
    {
        private readonly RepositoryInstalacion _repoI = new RepositoryInstalacion();
        private readonly RepositoryZona _repoZ = new RepositoryZona();
        private readonly RepositoryDispositivo _repoD = new RepositoryDispositivo();
        private readonly RepositoryMedidor _repoM = new RepositoryMedidor();

        private List<Instalacion> _edificios = new();
        private List<Zona> _espacios = new();
        private bool _cargando;

        public FrmEdificios()
        {
            InitializeComponent();

            _cmbEdificio.SelectedIndexChanged += (s, e) => { if (!_cargando) MostrarEdificio(); };
            _cmbEspacio.SelectedIndexChanged += (s, e) => { if (!_cargando) MostrarEspacio(); };

            _btnNuevoEdificio.Click += (s, e) => NuevoEdificio();
            _btnEditarEdificio.Click += (s, e) => EditarEdificio();
            _btnEliminarEdificio.Click += (s, e) => EliminarEdificio();
            _btnAgregarZona.Click += (s, e) => AgregarZona();
            _btnEditarZona.Click += (s, e) => EditarZona();
            _btnEliminarZona.Click += (s, e) => EliminarZona();
            _btnAgregarDisp.Click += (s, e) => AgregarDispositivo();
            _btnEditarDisp.Click += (s, e) => EditarDispositivo();
            _btnEliminarDisp.Click += (s, e) => EliminarDispositivo();

            Load += (s, e) => CargarTodo(null, null);
        }

        // ---------------------------------------------------------------- utilidades
        private static int SiguienteId(IEnumerable<int> ids) => ids.DefaultIfEmpty(0).Max() + 1;

        private static int? IdSeleccionado(DataGridView grid)
        {
            return grid.CurrentRow?.Cells["Id"].Value is int id ? id : (int?)null;
        }

        private Instalacion? EdificioActual =>
            _cmbEdificio.SelectedIndex >= 0 && _cmbEdificio.SelectedIndex < _edificios.Count ? _edificios[_cmbEdificio.SelectedIndex] : null;

        private Zona? EspacioActual =>
            _cmbEspacio.SelectedIndex >= 0 && _cmbEspacio.SelectedIndex < _espacios.Count ? _espacios[_cmbEspacio.SelectedIndex] : null;

        private static void Aviso(string texto)
        {
            MessageBox.Show(texto, "Registro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static bool Confirmar(string texto)
        {
            return MessageBox.Show(texto, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        // ---------------------------------------------------------------- carga
        private void CargarTodo(int? edificioId, int? espacioId)
        {
            _cargando = true;

            _edificios = _repoI.GetAll().OrderBy(i => i.Id).ToList();
            _cmbEdificio.Items.Clear();
            foreach (Instalacion i in _edificios)
            {
                _cmbEdificio.Items.Add(i.Nombre);
            }
            int idx = edificioId.HasValue ? _edificios.FindIndex(i => i.Id == edificioId.Value) : -1;
            _cmbEdificio.SelectedIndex = idx >= 0 ? idx : (_edificios.Count > 0 ? 0 : -1);

            CargarEspacios(espacioId);

            _cargando = false;
            MostrarEdificio();
            MostrarEspacio();
        }

        private void CargarEspacios(int? espacioId)
        {
            bool previo = _cargando;
            _cargando = true;

            Dictionary<int, string> nombres = _edificios.ToDictionary(i => i.Id, i => i.Nombre);
            _espacios = _repoZ.GetAll().OrderBy(z => z.InstalacionId).ThenBy(z => z.Id).ToList();
            _cmbEspacio.Items.Clear();
            foreach (Zona z in _espacios)
            {
                _cmbEspacio.Items.Add($"{nombres.GetValueOrDefault(z.InstalacionId, "?")}  ›  {z.Nombre}");
            }
            int idx = espacioId.HasValue ? _espacios.FindIndex(z => z.Id == espacioId.Value) : -1;
            _cmbEspacio.SelectedIndex = idx >= 0 ? idx : (_espacios.Count > 0 ? 0 : -1);

            _cargando = previo;
        }

        // ---------------------------------------------------------------- pestaña 1: edificio y sus espacios
        private void MostrarEdificio()
        {
            Instalacion? e = EdificioActual;
            bool hay = e != null;
            _btnEditarEdificio.Enabled = hay;
            _btnEliminarEdificio.Enabled = hay;
            _btnAgregarZona.Enabled = hay;

            if (e == null)
            {
                _lblEdUbicacion.Text = "—";
                _lblEdTipo.Text = "—";
                _lblEdResumen.Text = "Registre un edificio con «Nuevo edificio».";
                _gridZonas.DataSource = null;
                _btnEditarZona.Enabled = false;
                _btnEliminarZona.Enabled = false;
                return;
            }

            List<Zona> zonas = _repoZ.GetAll().Where(z => z.InstalacionId == e.Id).OrderBy(z => z.Id).ToList();
            HashSet<int> idsZonas = zonas.Select(z => z.Id).ToHashSet();
            double kw = _repoD.GetAll().Where(d => idsZonas.Contains(d.ZonaId) && d.Estado == "Encendido").Sum(d => d.ConsumoWatts) / 1000.0;
            double area = zonas.Sum(z => z.AreaM2);

            _lblEdUbicacion.Text = e.Ubicacion;
            _lblEdTipo.Text = e.Tipo;
            _lblEdResumen.Text = $"{zonas.Count} espacios  ·  {area:N0} m²  ·  {kw:N1} kW instalados (encendidos)";

            _gridZonas.DataSource = zonas.Select(z => new
            {
                Id = z.Id,
                Nombre = z.Nombre,
                Tipo = z.Tipo,
                Capacidad = z.Capacidad,
                Area = z.AreaM2 > 0 ? z.AreaM2.ToString("N0") + " m²" : "—"
            }).ToList();
            if (_gridZonas.Columns["Area"] != null) _gridZonas.Columns["Area"]!.HeaderText = "Área";

            _btnEditarZona.Enabled = zonas.Count > 0;
            _btnEliminarZona.Enabled = zonas.Count > 0;
        }

        private void NuevoEdificio()
        {
            using FrmEdificioDialogo dlg = new FrmEdificioDialogo(null, SiguienteId(_repoI.GetAll().Select(i => i.Id)));
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            _repoI.Guardar(new Instalacion(dlg.Id, dlg.Nombre, dlg.Ubicacion, dlg.Tipo));
            CargarTodo(dlg.Id, null);
        }

        private void EditarEdificio()
        {
            Instalacion? e = EdificioActual;
            if (e == null) return;

            using FrmEdificioDialogo dlg = new FrmEdificioDialogo(e, e.Id);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            _repoI.Guardar(new Instalacion(e.Id, dlg.Nombre, dlg.Ubicacion, dlg.Tipo));
            CargarTodo(e.Id, EspacioActual?.Id);
        }

        private void EliminarEdificio()
        {
            Instalacion? e = EdificioActual;
            if (e == null || !Confirmar($"¿Eliminar el edificio «{e.Nombre}»?")) return;

            try
            {
                _repoI.Eliminar(e.Id);
                CargarTodo(null, null);
            }
            catch (ReglaNegocioException ex)
            {
                Aviso(ex.Message);
            }
        }

        private void AgregarZona()
        {
            Instalacion? e = EdificioActual;
            if (e == null) return;

            using FrmZonaDialogo dlg = new FrmZonaDialogo(null, SiguienteId(_repoZ.GetAll().Select(z => z.Id)));
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            _repoZ.Guardar(new Zona(dlg.Id, e.Id, dlg.Nombre, dlg.Tipo) { Capacidad = dlg.Capacidad });
            MedidorService.AsegurarMedidores(_repoZ.GetAll(), _repoM);   // un medidor por cada espacio nuevo
            CargarEspacios(EspacioActual?.Id);
            MostrarEdificio();
            MostrarEspacio();
        }

        private void EditarZona()
        {
            int? id = IdSeleccionado(_gridZonas);
            if (id == null) return;

            Zona zona = _repoZ.GetById(id.Value);
            using FrmZonaDialogo dlg = new FrmZonaDialogo(zona, zona.Id);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            zona.Nombre = dlg.Nombre;
            zona.Tipo = dlg.Tipo;
            zona.Capacidad = dlg.Capacidad;
            _repoZ.Guardar(zona);

            CargarEspacios(EspacioActual?.Id);
            MostrarEdificio();
            MostrarEspacio();
        }

        private void EliminarZona()
        {
            int? id = IdSeleccionado(_gridZonas);
            if (id == null) return;

            Zona zona = _repoZ.GetById(id.Value);
            if (!Confirmar($"¿Eliminar el espacio «{zona.Nombre}»?")) return;

            try
            {
                _repoZ.Eliminar(zona.Id);
                MedidorService.AsegurarMedidores(_repoZ.GetAll(), _repoM);   // retira el medidor del espacio eliminado
                CargarEspacios(null);
                MostrarEdificio();
                MostrarEspacio();
            }
            catch (ReglaNegocioException ex)
            {
                Aviso(ex.Message);
            }
        }

        // ---------------------------------------------------------------- pestaña 2: espacio y sus dispositivos
        private void MostrarEspacio()
        {
            Zona? z = EspacioActual;
            bool hay = z != null;
            _btnAgregarDisp.Enabled = hay;

            if (z == null)
            {
                _lblEsEdificio.Text = "—";
                _lblEsResumen.Text = "Primero registre un espacio en la pestaña 1.";
                _gridDisp.DataSource = null;
                _btnEditarDisp.Enabled = false;
                _btnEliminarDisp.Enabled = false;
                return;
            }

            List<Dispositivo> disp = _repoD.GetAll().Where(d => d.ZonaId == z.Id).OrderBy(d => d.Id).ToList();
            double kw = disp.Where(d => d.Estado == "Encendido").Sum(d => d.ConsumoWatts) / 1000.0;

            _lblEsEdificio.Text = _edificios.FirstOrDefault(i => i.Id == z.InstalacionId)?.Nombre ?? "—";
            _lblEsResumen.Text = $"{z.Tipo}  ·  capacidad {z.Capacidad}  ·  {disp.Count} dispositivos  ·  {kw:N1} kW encendidos";

            _gridDisp.DataSource = disp.Select(d => new
            {
                Id = d.Id,
                Nombre = d.Nombre,
                Tipo = d.Tipo,
                Estado = d.Estado,
                Consumo = d.ConsumoWatts.ToString("N0") + " W"
            }).ToList();

            _btnEditarDisp.Enabled = disp.Count > 0;
            _btnEliminarDisp.Enabled = disp.Count > 0;
        }

        private void AgregarDispositivo()
        {
            Zona? z = EspacioActual;
            if (z == null) return;

            using FrmDispositivoDialogo dlg = new FrmDispositivoDialogo(null, SiguienteId(_repoD.GetAll().Select(d => d.Id)));
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            _repoD.Guardar(new Dispositivo(dlg.Id, z.Id, dlg.Nombre, dlg.Tipo, dlg.Estado, dlg.Watts));
            MostrarEspacio();
            MostrarEdificio();
        }

        private void EditarDispositivo()
        {
            Zona? z = EspacioActual;
            int? id = IdSeleccionado(_gridDisp);
            if (z == null || id == null) return;

            Dispositivo actual = _repoD.GetById(id.Value);
            using FrmDispositivoDialogo dlg = new FrmDispositivoDialogo(actual, actual.Id);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            _repoD.Guardar(new Dispositivo(actual.Id, z.Id, dlg.Nombre, dlg.Tipo, dlg.Estado, dlg.Watts));
            MostrarEspacio();
            MostrarEdificio();
        }

        private void EliminarDispositivo()
        {
            int? id = IdSeleccionado(_gridDisp);
            if (id == null) return;

            Dispositivo d = _repoD.GetById(id.Value);
            if (!Confirmar($"¿Eliminar el dispositivo «{d.Nombre}»?")) return;

            _repoD.Eliminar(d.Id);
            MostrarEspacio();
            MostrarEdificio();
        }
    }
}
