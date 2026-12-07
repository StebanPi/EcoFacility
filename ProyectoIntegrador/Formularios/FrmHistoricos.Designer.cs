namespace ProyectoIntegrador.Formularios
{
    partial class FrmHistoricos
    {
        /// <summary>Variable del diseñador necesaria.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Limpiar los recursos que se estén usando.</summary>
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
            this._barraFiltros = new System.Windows.Forms.FlowLayoutPanel();
            this._lblDesde = new System.Windows.Forms.Label();
            this._dtpDesde = new System.Windows.Forms.DateTimePicker();
            this._lblHasta = new System.Windows.Forms.Label();
            this._dtpHasta = new System.Windows.Forms.DateTimePicker();
            this._lblDisp = new System.Windows.Forms.Label();
            this._txtDispositivo = new System.Windows.Forms.TextBox();
            this._lblNivel = new System.Windows.Forms.Label();
            this._cmbNivel = new System.Windows.Forms.ComboBox();
            this._lblOrden = new System.Windows.Forms.Label();
            this._cmbOrden = new System.Windows.Forms.ComboBox();
            this._btnBuscar = new System.Windows.Forms.Button();
            this._barraAcciones = new System.Windows.Forms.FlowLayoutPanel();
            this._lblDias = new System.Windows.Forms.Label();
            this._numDias = new System.Windows.Forms.NumericUpDown();
            this._btnGenerar = new System.Windows.Forms.Button();
            this._btnResumen = new System.Windows.Forms.Button();
            this._btnBenchmark = new System.Windows.Forms.Button();
            this._btnCancelar = new System.Windows.Forms.Button();
            this._tlpEstado = new System.Windows.Forms.TableLayoutPanel();
            this._barra = new System.Windows.Forms.ProgressBar();
            this._lblEstado = new System.Windows.Forms.Label();
            this._grid = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this._numDias)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this._tlpRaiz.SuspendLayout();
            this._barraFiltros.SuspendLayout();
            this._barraAcciones.SuspendLayout();
            this._tlpEstado.SuspendLayout();
            this.SuspendLayout();
            // _tlpRaiz
            this._tlpRaiz.ColumnCount = 1;
            this._tlpRaiz.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpRaiz.RowCount = 4;
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpRaiz.Controls.Add(this._barraFiltros, 0, 0);
            this._tlpRaiz.Controls.Add(this._barraAcciones, 0, 1);
            this._tlpRaiz.Controls.Add(this._tlpEstado, 0, 2);
            this._tlpRaiz.Controls.Add(this._grid, 0, 3);
            this._tlpRaiz.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpRaiz.Margin = new System.Windows.Forms.Padding(0);
            this._tlpRaiz.Name = "_tlpRaiz";
            // _barraFiltros
            this._barraFiltros.Controls.Add(this._lblDesde);
            this._barraFiltros.Controls.Add(this._dtpDesde);
            this._barraFiltros.Controls.Add(this._lblHasta);
            this._barraFiltros.Controls.Add(this._dtpHasta);
            this._barraFiltros.Controls.Add(this._lblDisp);
            this._barraFiltros.Controls.Add(this._txtDispositivo);
            this._barraFiltros.Controls.Add(this._lblNivel);
            this._barraFiltros.Controls.Add(this._cmbNivel);
            this._barraFiltros.Controls.Add(this._lblOrden);
            this._barraFiltros.Controls.Add(this._cmbOrden);
            this._barraFiltros.Controls.Add(this._btnBuscar);
            this._barraFiltros.BackColor = System.Drawing.Color.FromArgb(244, 247, 250);
            this._barraFiltros.Dock = System.Windows.Forms.DockStyle.Fill;
            this._barraFiltros.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._barraFiltros.Name = "_barraFiltros";
            // _lblDesde
            this._lblDesde.AutoSize = true;
            this._lblDesde.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblDesde.Text = "Desde:";
            this._lblDesde.Name = "_lblDesde";
            // _dtpDesde
            this._dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtpDesde.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._dtpDesde.Size = new System.Drawing.Size(110, 23);
            this._dtpDesde.Name = "_dtpDesde";
            // _lblHasta
            this._lblHasta.AutoSize = true;
            this._lblHasta.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblHasta.Text = "Hasta:";
            this._lblHasta.Name = "_lblHasta";
            // _dtpHasta
            this._dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtpHasta.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._dtpHasta.Size = new System.Drawing.Size(110, 23);
            this._dtpHasta.Name = "_dtpHasta";
            // _lblDisp
            this._lblDisp.AutoSize = true;
            this._lblDisp.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblDisp.Text = "Dispositivo #:";
            this._lblDisp.Name = "_lblDisp";
            // _txtDispositivo
            this._txtDispositivo.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._txtDispositivo.Size = new System.Drawing.Size(60, 23);
            this._txtDispositivo.Name = "_txtDispositivo";
            // _lblNivel
            this._lblNivel.AutoSize = true;
            this._lblNivel.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblNivel.Text = "Nivel:";
            this._lblNivel.Name = "_lblNivel";
            // _cmbNivel
            this._cmbNivel.Items.AddRange(new object[] { "Todos", "Bajo", "Normal", "Alto" });
            this._cmbNivel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbNivel.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._cmbNivel.Size = new System.Drawing.Size(110, 23);
            this._cmbNivel.SelectedIndex = 0;
            this._cmbNivel.Name = "_cmbNivel";
            // _lblOrden
            this._lblOrden.AutoSize = true;
            this._lblOrden.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblOrden.Text = "Orden:";
            this._lblOrden.Name = "_lblOrden";
            // _cmbOrden
            this._cmbOrden.Items.AddRange(new object[] { "Fecha ↑", "Fecha ↓", "kWh ↑", "kWh ↓" });
            this._cmbOrden.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbOrden.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._cmbOrden.Size = new System.Drawing.Size(130, 23);
            this._cmbOrden.SelectedIndex = 0;
            this._cmbOrden.Name = "_cmbOrden";
            // _btnBuscar
            this._btnBuscar.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
            this._btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnBuscar.FlatAppearance.BorderSize = 0;
            this._btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnBuscar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnBuscar.ForeColor = System.Drawing.Color.White;
            this._btnBuscar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnBuscar.Size = new System.Drawing.Size(100, 32);
            this._btnBuscar.Text = "🔍 Buscar";
            this._btnBuscar.UseVisualStyleBackColor = false;
            this._btnBuscar.Name = "_btnBuscar";
            // _barraAcciones
            this._barraAcciones.Controls.Add(this._lblDias);
            this._barraAcciones.Controls.Add(this._numDias);
            this._barraAcciones.Controls.Add(this._btnGenerar);
            this._barraAcciones.Controls.Add(this._btnResumen);
            this._barraAcciones.Controls.Add(this._btnBenchmark);
            this._barraAcciones.Controls.Add(this._btnCancelar);
            this._barraAcciones.BackColor = System.Drawing.Color.FromArgb(244, 247, 250);
            this._barraAcciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this._barraAcciones.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._barraAcciones.Name = "_barraAcciones";
            // _lblDias
            this._lblDias.AutoSize = true;
            this._lblDias.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblDias.Text = "Días a generar:";
            this._lblDias.Name = "_lblDias";
            // _numDias
            this._numDias.DecimalPlaces = 0;
            this._numDias.Increment = new decimal(new int[] {1, 0, 0, 0});
            this._numDias.Maximum = new decimal(new int[] {365, 0, 0, 0});
            this._numDias.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this._numDias.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._numDias.Size = new System.Drawing.Size(65, 23);
            this._numDias.Value = new decimal(new int[] {30, 0, 0, 0});
            this._numDias.Name = "_numDias";
            // _btnGenerar
            this._btnGenerar.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this._btnGenerar.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnGenerar.FlatAppearance.BorderSize = 0;
            this._btnGenerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnGenerar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnGenerar.ForeColor = System.Drawing.Color.White;
            this._btnGenerar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnGenerar.Size = new System.Drawing.Size(140, 32);
            this._btnGenerar.Text = "Generar histórico";
            this._btnGenerar.UseVisualStyleBackColor = false;
            this._btnGenerar.Name = "_btnGenerar";
            // _btnResumen
            this._btnResumen.BackColor = System.Drawing.Color.FromArgb(24, 76, 120);
            this._btnResumen.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnResumen.FlatAppearance.BorderSize = 0;
            this._btnResumen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnResumen.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnResumen.ForeColor = System.Drawing.Color.White;
            this._btnResumen.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnResumen.Size = new System.Drawing.Size(150, 32);
            this._btnResumen.Text = "Resumen asíncrono";
            this._btnResumen.UseVisualStyleBackColor = false;
            this._btnResumen.Name = "_btnResumen";
            // _btnBenchmark
            this._btnBenchmark.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this._btnBenchmark.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnBenchmark.FlatAppearance.BorderSize = 0;
            this._btnBenchmark.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnBenchmark.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnBenchmark.ForeColor = System.Drawing.Color.White;
            this._btnBenchmark.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnBenchmark.Size = new System.Drawing.Size(160, 32);
            this._btnBenchmark.Text = "Comparar algoritmos";
            this._btnBenchmark.UseVisualStyleBackColor = false;
            this._btnBenchmark.Name = "_btnBenchmark";
            // _btnCancelar
            this._btnCancelar.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this._btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCancelar.FlatAppearance.BorderSize = 0;
            this._btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCancelar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnCancelar.ForeColor = System.Drawing.Color.White;
            this._btnCancelar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnCancelar.Size = new System.Drawing.Size(90, 32);
            this._btnCancelar.Enabled = false;
            this._btnCancelar.Text = "Cancelar";
            this._btnCancelar.UseVisualStyleBackColor = false;
            this._btnCancelar.Name = "_btnCancelar";
            // _tlpEstado
            this._tlpEstado.ColumnCount = 2;
            this._tlpEstado.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 260F));
            this._tlpEstado.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpEstado.RowCount = 1;
            this._tlpEstado.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpEstado.Controls.Add(this._barra, 0, 0);
            this._tlpEstado.Controls.Add(this._lblEstado, 1, 0);
            this._tlpEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpEstado.Margin = new System.Windows.Forms.Padding(0);
            this._tlpEstado.Name = "_tlpEstado";
            // _barra
            this._barra.Dock = System.Windows.Forms.DockStyle.Fill;
            this._barra.Margin = new System.Windows.Forms.Padding(6);
            this._barra.Name = "_barra";
            // _lblEstado
            this._lblEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblEstado.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this._lblEstado.Text = "";
            this._lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblEstado.Name = "_lblEstado";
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
            // FrmHistoricos
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1134, 661);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "EcoFacility - Históricos de consumo";
            this.Controls.Add(this._tlpRaiz);
            this.Name = "FrmHistoricos";
            ((System.ComponentModel.ISupportInitialize)(this._numDias)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this._tlpEstado.ResumeLayout(false);
            this._barraAcciones.ResumeLayout(false);
            this._barraFiltros.ResumeLayout(false);
            this._tlpRaiz.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _tlpRaiz;
        private System.Windows.Forms.FlowLayoutPanel _barraFiltros;
        private System.Windows.Forms.Label _lblDesde;
        private System.Windows.Forms.DateTimePicker _dtpDesde;
        private System.Windows.Forms.Label _lblHasta;
        private System.Windows.Forms.DateTimePicker _dtpHasta;
        private System.Windows.Forms.Label _lblDisp;
        private System.Windows.Forms.TextBox _txtDispositivo;
        private System.Windows.Forms.Label _lblNivel;
        private System.Windows.Forms.ComboBox _cmbNivel;
        private System.Windows.Forms.Label _lblOrden;
        private System.Windows.Forms.ComboBox _cmbOrden;
        private System.Windows.Forms.Button _btnBuscar;
        private System.Windows.Forms.FlowLayoutPanel _barraAcciones;
        private System.Windows.Forms.Label _lblDias;
        private System.Windows.Forms.NumericUpDown _numDias;
        private System.Windows.Forms.Button _btnGenerar;
        private System.Windows.Forms.Button _btnResumen;
        private System.Windows.Forms.Button _btnBenchmark;
        private System.Windows.Forms.Button _btnCancelar;
        private System.Windows.Forms.TableLayoutPanel _tlpEstado;
        private System.Windows.Forms.ProgressBar _barra;
        private System.Windows.Forms.Label _lblEstado;
        private System.Windows.Forms.DataGridView _grid;
    }
}
