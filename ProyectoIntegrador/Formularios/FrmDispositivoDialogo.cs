using ProyectoIntegrador.Clases;

namespace ProyectoIntegrador.Formularios
{
    /// <summary>Ventana emergente para crear o editar un dispositivo.</summary>
    public partial class FrmDispositivoDialogo : Form
    {
        public int Id { get; }
        public string Nombre => _txtNombre.Text.Trim();
        public string Tipo => _cmbTipo.Text.Trim();
        public string Estado => _cmbEstado.Text;
        public double Watts => (double)_numWatts.Value;

        public FrmDispositivoDialogo(Dispositivo? existente, int id)
        {
            InitializeComponent();
            Id = id;
            _lblId.Text = id.ToString();
            Text = existente == null ? "Nuevo dispositivo" : "Editar dispositivo";

            if (existente != null)
            {
                _txtNombre.Text = existente.Nombre;
                _cmbTipo.Text = existente.Tipo;
                _cmbEstado.SelectedItem = existente.Estado;
                _numWatts.Value = (decimal)Math.Clamp(existente.ConsumoWatts, 0, 100000);
            }

            AcceptButton = _btnGuardar;
            CancelButton = _btnCancelar;
            _btnGuardar.Click += (s, e) => Aceptar();
        }

        private void Aceptar()
        {
            if (Nombre.Length == 0)
            {
                MessageBox.Show("Escriba el nombre del dispositivo.", "Dispositivo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtNombre.Focus();
                return;
            }
            DialogResult = DialogResult.OK;
        }
    }
}
