namespace ProyectoIntegrador.Formularios
{
    partial class FrmConfiguracion
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            _tlpRaiz = new TableLayoutPanel();
            _barraFiltro = new FlowLayoutPanel();
            _lblFiltro = new Label();
            _cmbFiltro = new ComboBox();
            _lblNota = new Label();
            _grid = new DataGridView();
            _barraAcciones = new FlowLayoutPanel();
            _btnToggleMedidor = new Button();
            _btnAsignar = new Button();
            _btnNuevoUsuario = new Button();
            _tlpRaiz.SuspendLayout();
            _barraFiltro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
            _barraAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // _tlpRaiz
            // 
            _tlpRaiz.ColumnCount = 1;
            _tlpRaiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tlpRaiz.Controls.Add(_barraFiltro, 0, 0);
            _tlpRaiz.Controls.Add(_grid, 0, 1);
            _tlpRaiz.Controls.Add(_barraAcciones, 0, 2);
            _tlpRaiz.Dock = DockStyle.Fill;
            _tlpRaiz.Location = new Point(0, 0);
            _tlpRaiz.Margin = new Padding(0);
            _tlpRaiz.Name = "_tlpRaiz";
            _tlpRaiz.RowCount = 3;
            _tlpRaiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 69F));
            _tlpRaiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _tlpRaiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 67F));
            _tlpRaiz.Size = new Size(1296, 881);
            _tlpRaiz.TabIndex = 0;
            // 
            // _barraFiltro
            // 
            _barraFiltro.BackColor = Color.FromArgb(244, 247, 250);
            _barraFiltro.Controls.Add(_lblFiltro);
            _barraFiltro.Controls.Add(_cmbFiltro);
            _barraFiltro.Controls.Add(_lblNota);
            _barraFiltro.Dock = DockStyle.Fill;
            _barraFiltro.Location = new Point(3, 4);
            _barraFiltro.Margin = new Padding(3, 4, 3, 4);
            _barraFiltro.Name = "_barraFiltro";
            _barraFiltro.Padding = new Padding(5, 3, 5, 3);
            _barraFiltro.Size = new Size(1290, 61);
            _barraFiltro.TabIndex = 0;
            // 
            // _lblFiltro
            // 
            _lblFiltro.AutoSize = true;
            _lblFiltro.Location = new Point(14, 18);
            _lblFiltro.Margin = new Padding(9, 15, 3, 4);
            _lblFiltro.Name = "_lblFiltro";
            _lblFiltro.Size = new Size(62, 20);
            _lblFiltro.TabIndex = 0;
            _lblFiltro.Text = "Edificio:";
            // 
            // _cmbFiltro
            // 
            _cmbFiltro.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbFiltro.Location = new Point(82, 14);
            _cmbFiltro.Margin = new Padding(3, 11, 3, 4);
            _cmbFiltro.Name = "_cmbFiltro";
            _cmbFiltro.Size = new Size(319, 28);
            _cmbFiltro.TabIndex = 1;
            _cmbFiltro.SelectedIndexChanged += _cmbFiltro_SelectedIndexChanged;
            // 
            // _lblNota
            // 
            _lblNota.AutoSize = true;
            _lblNota.Location = new Point(413, 18);
            _lblNota.Margin = new Padding(9, 15, 3, 4);
            _lblNota.Name = "_lblNota";
            _lblNota.Size = new Size(715, 20);
            _lblNota.TabIndex = 2;
            _lblNota.Text = "Cada espacio (zona) tiene un medidor asignado automáticamente. Las zonas se crean y editan en Registro.";
            // 
            // _grid
            // 
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.BackgroundColor = Color.White;
            _grid.BorderStyle = BorderStyle.None;
            _grid.ColumnHeadersHeight = 29;
            _grid.Dock = DockStyle.Fill;
            _grid.Location = new Point(3, 73);
            _grid.Margin = new Padding(3, 4, 3, 4);
            _grid.Name = "_grid";
            _grid.ReadOnly = true;
            _grid.RowHeadersVisible = false;
            _grid.RowHeadersWidth = 51;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.Size = new Size(1290, 737);
            _grid.TabIndex = 1;
            // 
            // _barraAcciones
            // 
            _barraAcciones.AutoScroll = true;
            _barraAcciones.BackColor = Color.FromArgb(244, 247, 250);
            _barraAcciones.Controls.Add(_btnToggleMedidor);
            _barraAcciones.Controls.Add(_btnAsignar);
            _barraAcciones.Controls.Add(_btnNuevoUsuario);
            _barraAcciones.Dock = DockStyle.Fill;
            _barraAcciones.Location = new Point(3, 818);
            _barraAcciones.Margin = new Padding(3, 4, 3, 4);
            _barraAcciones.Name = "_barraAcciones";
            _barraAcciones.Padding = new Padding(5, 3, 5, 3);
            _barraAcciones.Size = new Size(1290, 59);
            _barraAcciones.TabIndex = 2;
            _barraAcciones.WrapContents = false;
            // 
            // _btnToggleMedidor
            // 
            _btnToggleMedidor.BackColor = Color.FromArgb(230, 126, 34);
            _btnToggleMedidor.Cursor = Cursors.Hand;
            _btnToggleMedidor.FlatAppearance.BorderSize = 0;
            _btnToggleMedidor.FlatStyle = FlatStyle.Flat;
            _btnToggleMedidor.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            _btnToggleMedidor.ForeColor = Color.White;
            _btnToggleMedidor.Location = new Point(8, 8);
            _btnToggleMedidor.Margin = new Padding(3, 5, 3, 5);
            _btnToggleMedidor.Name = "_btnToggleMedidor";
            _btnToggleMedidor.Size = new Size(217, 43);
            _btnToggleMedidor.TabIndex = 0;
            _btnToggleMedidor.Text = "Activar / desactivar";
            _btnToggleMedidor.UseVisualStyleBackColor = false;
            // 
            // _btnAsignar
            // 
            _btnAsignar.BackColor = Color.FromArgb(24, 76, 120);
            _btnAsignar.Cursor = Cursors.Hand;
            _btnAsignar.FlatAppearance.BorderSize = 0;
            _btnAsignar.FlatStyle = FlatStyle.Flat;
            _btnAsignar.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            _btnAsignar.ForeColor = Color.White;
            _btnAsignar.Location = new Point(231, 8);
            _btnAsignar.Margin = new Padding(3, 5, 3, 5);
            _btnAsignar.Name = "_btnAsignar";
            _btnAsignar.Size = new Size(217, 43);
            _btnAsignar.TabIndex = 1;
            _btnAsignar.Text = "Asignar medidores";
            _btnAsignar.UseVisualStyleBackColor = false;
            // 
            // _btnNuevoUsuario
            // 
            _btnNuevoUsuario.BackColor = Color.FromArgb(0, 123, 255);
            _btnNuevoUsuario.Cursor = Cursors.Hand;
            _btnNuevoUsuario.FlatAppearance.BorderSize = 0;
            _btnNuevoUsuario.FlatStyle = FlatStyle.Flat;
            _btnNuevoUsuario.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            _btnNuevoUsuario.ForeColor = Color.White;
            _btnNuevoUsuario.Location = new Point(454, 8);
            _btnNuevoUsuario.Margin = new Padding(3, 5, 3, 5);
            _btnNuevoUsuario.Name = "_btnNuevoUsuario";
            _btnNuevoUsuario.Size = new Size(160, 43);
            _btnNuevoUsuario.TabIndex = 2;
            _btnNuevoUsuario.Text = "👤 Nuevo usuario";
            _btnNuevoUsuario.UseVisualStyleBackColor = false;
            // 
            // FrmConfiguracion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1296, 881);
            Controls.Add(_tlpRaiz);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmConfiguracion";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Configuración de medidores y usuarios";
            _tlpRaiz.ResumeLayout(false);
            _barraFiltro.ResumeLayout(false);
            _barraFiltro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
            _barraAcciones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _tlpRaiz;
        private System.Windows.Forms.FlowLayoutPanel _barraFiltro;
        private System.Windows.Forms.Label _lblFiltro;
        private System.Windows.Forms.ComboBox _cmbFiltro;
        private System.Windows.Forms.Label _lblNota;
        private System.Windows.Forms.DataGridView _grid;
        private System.Windows.Forms.FlowLayoutPanel _barraAcciones;
        private System.Windows.Forms.Button _btnToggleMedidor;
        private System.Windows.Forms.Button _btnAsignar;
        private System.Windows.Forms.Button _btnNuevoUsuario;
    }
}
