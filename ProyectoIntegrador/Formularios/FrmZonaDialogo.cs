using ProyectoIntegrador.Clases;

namespace ProyectoIntegrador.Formularios
{
    /// <summary>Ventana emergente para crear o editar un espacio (zona).</summary>
    public partial class FrmZonaDialogo : Form
    {
        public int Id { get; }
        public string Nombre => _txtNombre.Text.Trim();
        public string Tipo => _cmbTipo.Text.Trim();
        public int Capacidad => (int)_numCapacidad.Value;

        public FrmZonaDialogo(Zona? existente, int id)
        {
            InitializeComponent();
            Id = id;
            _lblId.Text = id.ToString();
            Text = existente == null ? "Nuevo espacio" : "Editar espacio";

            if (existente != null)
            {
                _txtNombre.Text = existente.Nombre;
                _cmbTipo.Text = existente.Tipo;
                _numCapacidad.Value = Math.Clamp(existente.Capacidad, 1, 500);
            }

            AcceptButton = _btnGuardar;
            CancelButton = _btnCancelar;
            _btnGuardar.Click += (s, e) => Aceptar();
        }

        private void Aceptar()
        {
            if (Nombre.Length == 0)
            {
                MessageBox.Show("Escriba el nombre del espacio.", "Espacio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtNombre.Focus();
                return;
            }
            DialogResult = DialogResult.OK;
        }
    }
}
