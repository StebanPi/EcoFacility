using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Infraestructure;
using ProyectoIntegrador.Services;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Formularios
{
    /// <summary>Ventana principal con menú lateral (sidebar). Cada módulo se incrusta en el panel de contenido.</summary>
    public partial class FrmShell : Form
    {
        private Form? _actual;

        /// <summary>true si el usuario pidió cerrar sesión (Program vuelve a mostrar el login).</summary>
        public bool CerrarSesionSolicitada { get; private set; }

        public FrmShell()
        {
            InitializeComponent();

            Usuario? usuario = Sesion.Actual;
            lblUsuario.Text = usuario == null ? string.Empty : $"👤 {usuario.NombreUsuario} · {usuario.Rol}";

            // Solo el administrador puede configurar zonas y medidores
            if (!Sesion.EsAdministrador)
            {
                btnConfig.Enabled = false;
                btnConfig.Text += "  🔒";
            }

            btnDashboard.Click += (s, e) => Abrir(btnDashboard, () => new FrmDashboard());
            btnRegistro.Click += (s, e) => Abrir(btnRegistro, () => new FrmEdificios());
            btnConfig.Click += (s, e) => Abrir(btnConfig, () => new FrmConfiguracion());
            btnLecturas.Click += (s, e) => Abrir(btnLecturas, () => new FrmSimulacion());
            btnAlertas.Click += (s, e) => Abrir(btnAlertas, () => new FrmAlertas());
            btnHistoricos.Click += (s, e) => Abrir(btnHistoricos, () => new FrmHistoricos());
            btnModelo.Click += (s, e) => Abrir(btnModelo, () => new FrmModelo());
            btnDemo.Click += async (s, e) => await CargarDemo();
            btnCerrarSesion.Click += (s, e) =>
            {
                CerrarSesionSolicitada = true;
                Close();
            };
            btnSalir.Click += (s, e) => Close();

            // Al cerrar la ventana se cierra el módulo activo (detiene el monitor, guarda el mapa, etc.)
            FormClosing += (s, e) => _actual?.Close();
            Load += (s, e) => Abrir(btnRegistro, () => new FrmEdificios());
        }

        /// <summary>Cierra el módulo anterior, marca el botón activo e incrusta el nuevo módulo en el panel.</summary>
        private void Abrir(Button boton, Func<Form> crear)
        {
            _actual?.Close();
            _actual?.Dispose();

            foreach (Button b in flpMenu.Controls.OfType<Button>())
            {
                b.BackColor = b == boton ? Color.FromArgb(0, 123, 255) : Color.FromArgb(24, 76, 120);
            }

            Form modulo = crear();
            modulo.TopLevel = false;
            modulo.FormBorderStyle = FormBorderStyle.None;
            modulo.Dock = DockStyle.Fill;

            // El botón "Volver al menú" de los formularios antiguos ya no hace falta
            foreach (Button volver in modulo.Controls.OfType<Button>().Where(b => b.Text.StartsWith("←")))
            {
                volver.Visible = false;
            }

            pnlContenido.Controls.Add(modulo);
            modulo.Show();
            _actual = modulo;
        }

        private async Task CargarDemo()
        {
            RepositoryInstalacion instalaciones = new RepositoryInstalacion();
            RepositoryZona zonas = new RepositoryZona();
            RepositoryDispositivo dispositivos = new RepositoryDispositivo();

            if (instalaciones.GetAll().Any() || zonas.GetAll().Any() || dispositivos.GetAll().Any())
            {
                MessageBox.Show("Ya existen datos registrados. Los datos de demostración solo se cargan con el sistema vacío.",
                    "Datos de demostración", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var (i, z, d) = DatosDemo.Sembrar(instalaciones, zonas, dispositivos, new RepositoryMedidor());

            DialogResult generar = MessageBox.Show(
                $"Se cargaron {i} instalaciones, {z} zonas (con su medidor) y {d} dispositivos.\n\n¿Generar también 30 días de histórico de lecturas?",
                "Datos de demostración", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (generar == DialogResult.Yes)
            {
                UseWaitCursor = true;
                try
                {
                    int n = await ProcesadorHistoricos.GenerarAsync(dispositivos.GetAll().ToList(), new RepositoryLectura(), 30, DateTime.Today);
                    MessageBox.Show($"Se generaron {n:N0} lecturas.", "Datos de demostración", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                finally
                {
                    UseWaitCursor = false;
                }
            }

            Abrir(btnRegistro, () => new FrmEdificios());
        }

        private void btnRegistro_Click(object sender, EventArgs e)
        {

        }
    }
}
