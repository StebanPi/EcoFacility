using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Infraestructure;
using ProyectoIntegrador.Services;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Formularios
{
    /// <summary>Inicio de sesión. Se exige antes de abrir la aplicación.</summary>
    public partial class FrmLogin : Form
    {
        private readonly AuthService _auth = new AuthService(new RepositoryUsuario());
        private int _intentos;

        public FrmLogin()
        {
            InitializeComponent();
            AcceptButton = _btnIngresar;

            _btnIngresar.Click += (s, e) => Ingresar();
        }

        private void Ingresar()
        {
            Usuario? usuario = _auth.Autenticar(_txtUsuario.Text, _txtContrasena.Text);
            if (usuario == null)
            {
                _intentos++;
                _lblError.ForeColor = Color.FromArgb(220, 53, 69);
                _lblError.Text = $"Usuario o contraseña incorrectos (intento {_intentos}).";
                _txtContrasena.Clear();
                _txtContrasena.Focus();
                return;
            }

            Sesion.Actual = usuario;
            DialogResult = DialogResult.OK;
        }
    }
}
