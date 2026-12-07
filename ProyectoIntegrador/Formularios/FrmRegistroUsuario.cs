using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Infraestructure;
using ProyectoIntegrador.Services;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Formularios
{
    /// <summary>
    /// Registro de usuarios. Con primerAdministrador = true se usa en la configuración inicial
    /// y crea la cuenta del Administrador; en los demás casos crea usuarios normales.
    /// </summary>
    public partial class FrmRegistroUsuario : Form
    {
        private readonly AuthService _auth = new AuthService(new RepositoryUsuario());
        private readonly bool _primerAdministrador;

        public string NombreUsuario { get; private set; } = string.Empty;

        public FrmRegistroUsuario(bool primerAdministrador)
        {
            InitializeComponent();
            _primerAdministrador = primerAdministrador;
            AcceptButton = _btnCrear;

            if (primerAdministrador)
            {
                Text = "EcoFacility - Configuración inicial";
                _lblCab_Titulo().Text = "Configuración inicial";
                _lblCab_Sub().Text = "Cree la cuenta del administrador del sistema";
                _btnCrear.Text = "Crear administrador";
                _btnCancelar.Text = "Salir";
            }
            else
            {
                Text = "EcoFacility - Nuevo usuario";
                _lblCab_Titulo().Text = "Nuevo usuario";
                _lblCab_Sub().Text = "Alta de usuario (solo administrador)";
                _btnCrear.Text = "Crear usuario";
            }

            _btnCrear.Click += (s, e) => Crear();
        }

        private Label _lblCab_Titulo() => _lblTitulo;

        private Label _lblCab_Sub() => _lblSub;

        private void Crear()
        {
            try
            {
                string rol = _primerAdministrador ? Roles.Administrador : Roles.Usuario;
                Usuario u = _auth.Registrar(_txtUsuario.Text, _txtNombre.Text, _txtContrasena.Text, _txtConfirmar.Text, rol);
                NombreUsuario = u.NombreUsuario;
                DialogResult = DialogResult.OK;
            }
            catch (ReglaNegocioException ex)
            {
                _lblInfo.Text = ex.Message;
            }
        }
    }
}
