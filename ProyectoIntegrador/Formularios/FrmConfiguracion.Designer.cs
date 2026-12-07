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
            this._tlpRaiz = new System.Windows.Forms.TableLayoutPanel();
            this._barraFiltro = new System.Windows.Forms.FlowLayoutPanel();
            this._lblFiltro = new System.Windows.Forms.Label();
            this._cmbFiltro = new System.Windows.Forms.ComboBox();
            this._lblNota = new System.Windows.Forms.Label();
            this._grid = new System.Windows.Forms.DataGridView();
            this._barraAcciones = new System.Windows.Forms.FlowLayoutPanel();
            this._btnToggleMedidor = new System.Windows.Forms.Button();
            this._btnAsignar = new System.Windows.Forms.Button();
            this._btnNuevoUsuario = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this._tlpRaiz.SuspendLayout();
            this._barraFiltro.SuspendLayout();
            this._barraAcciones.SuspendLayout();
            this.SuspendLayout();
            // _tlpRaiz
            this._tlpRaiz.ColumnCount = 1;
            this._tlpRaiz.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpRaiz.RowCount = 3;
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this._tlpRaiz.Controls.Add(this._barraFiltro, 0, 0);
            this._tlpRaiz.Controls.Add(this._grid, 0, 1);
            this._tlpRaiz.Controls.Add(this._barraAcciones, 0, 2);
            this._tlpRaiz.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpRaiz.Margin = new System.Windows.Forms.Padding(0);
            this._tlpRaiz.Name = "_tlpRaiz";
            // _barraFiltro
            this._barraFiltro.Controls.Add(this._lblFiltro);
            this._barraFiltro.Controls.Add(this._cmbFiltro);
            this._barraFiltro.Controls.Add(this._lblNota);
            this._barraFiltro.BackColor = System.Drawing.Color.FromArgb(244, 247, 250);
            this._barraFiltro.Dock = System.Windows.Forms.DockStyle.Fill;
            this._barraFiltro.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._barraFiltro.Name = "_barraFiltro";
            // _lblFiltro
            this._lblFiltro.AutoSize = true;
            this._lblFiltro.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblFiltro.Text = "Edificio:";
            this._lblFiltro.Name = "_lblFiltro";
            // _cmbFiltro
            this._cmbFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbFiltro.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._cmbFiltro.Size = new System.Drawing.Size(280, 23);
            this._cmbFiltro.Name = "_cmbFiltro";
            // _lblNota
            this._lblNota.AutoSize = true;
            this._lblNota.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblNota.Text = "Cada espacio (zona) tiene un medidor asignado automáticamente. Las zonas se crean y editan en Registro.";
            this._lblNota.Name = "_lblNota";
            // _grid
            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.ReadOnly = true;
            this._grid.RowHeadersVisible = false;
            this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._grid.Name = "_grid";
            // _barraAcciones
            this._barraAcciones.Controls.Add(this._btnToggleMedidor);
            this._barraAcciones.Controls.Add(this._btnAsignar);
            this._barraAcciones.Controls.Add(this._btnNuevoUsuario);
            this._barraAcciones.BackColor = System.Drawing.Color.FromArgb(244, 247, 250);
            this._barraAcciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this._barraAcciones.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._barraAcciones.WrapContents = false;
            this._barraAcciones.AutoScroll = true;
            this._barraAcciones.Name = "_barraAcciones";
            // _btnToggleMedidor
            this._btnToggleMedidor.BackColor = System.Drawing.Color.FromArgb(230, 126, 34);
            this._btnToggleMedidor.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnToggleMedidor.FlatAppearance.BorderSize = 0;
            this._btnToggleMedidor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnToggleMedidor.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnToggleMedidor.ForeColor = System.Drawing.Color.White;
            this._btnToggleMedidor.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnToggleMedidor.Size = new System.Drawing.Size(190, 32);
            this._btnToggleMedidor.Text = "Activar / desactivar";
            this._btnToggleMedidor.UseVisualStyleBackColor = false;
            this._btnToggleMedidor.Name = "_btnToggleMedidor";
            // _btnAsignar
            this._btnAsignar.BackColor = System.Drawing.Color.FromArgb(24, 76, 120);
            this._btnAsignar.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnAsignar.FlatAppearance.BorderSize = 0;
            this._btnAsignar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAsignar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnAsignar.ForeColor = System.Drawing.Color.White;
            this._btnAsignar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnAsignar.Size = new System.Drawing.Size(190, 32);
            this._btnAsignar.Text = "Asignar medidores";
            this._btnAsignar.UseVisualStyleBackColor = false;
            this._btnAsignar.Name = "_btnAsignar";
            // _btnNuevoUsuario
            this._btnNuevoUsuario.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
            this._btnNuevoUsuario.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnNuevoUsuario.FlatAppearance.BorderSize = 0;
            this._btnNuevoUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnNuevoUsuario.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnNuevoUsuario.ForeColor = System.Drawing.Color.White;
            this._btnNuevoUsuario.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnNuevoUsuario.Size = new System.Drawing.Size(140, 32);
            this._btnNuevoUsuario.Text = "👤 Nuevo usuario";
            this._btnNuevoUsuario.UseVisualStyleBackColor = false;
            this._btnNuevoUsuario.Name = "_btnNuevoUsuario";
            // FrmConfiguracion
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1134, 661);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Configuración de medidores y usuarios";
            this.Controls.Add(this._tlpRaiz);
            this.Name = "FrmConfiguracion";
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this._barraAcciones.ResumeLayout(false);
            this._barraFiltro.ResumeLayout(false);
            this._tlpRaiz.ResumeLayout(false);
            this.ResumeLayout(false);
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
