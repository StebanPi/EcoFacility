using ProyectoIntegrador.Clases;

namespace ProyectoIntegrador.Formularios
{
    /// <summary>Ventana emergente para crear o editar un edificio.</summary>
    public partial class FrmEdificioDialogo : Form
    {
        public int Id { get; }
        public string Nombre => _txtNombre.Text.Trim();
        public string Ubicacion => _txtUbicacion.Text.Trim();
        public string Tipo => _cmbTipo.Text.Trim();

        public FrmEdificioDialogo(Instalacion? existente, int id)
        {
            InitializeComponent();
            Id = id;
            _lblId.Text = id.ToString();
            Text = existente == null ? "Nuevo edificio" : "Editar edificio";

            if (existente != null)
            {
                _txtNombre.Text = existente.Nombre;
                _txtUbicacion.Text = existente.Ubicacion;
                _cmbTipo.Text = existente.Tipo;
            }

            AcceptButton = _btnGuardar;
            CancelButton = _btnCancelar;
            _btnGuardar.Click += (s, e) => Aceptar();
        }

        private void Aceptar()
        {
            if (Nombre.Length == 0)
            {
                MessageBox.Show("Escriba el nombre del edificio.", "Edificio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtNombre.Focus();
                return;
            }
            DialogResult = DialogResult.OK;
        }
    }
}
