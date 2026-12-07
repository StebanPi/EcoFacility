namespace ProyectoIntegrador.Formularios
{
    partial class FrmSimulacion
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
            this._barraControles = new System.Windows.Forms.FlowLayoutPanel();
            this._btnIniciar = new System.Windows.Forms.Button();
            this._btnDetener = new System.Windows.Forms.Button();
            this._btnUna = new System.Windows.Forms.Button();
            this._lblIntervalo = new System.Windows.Forms.Label();
            this._numIntervalo = new System.Windows.Forms.NumericUpDown();
            this._btnLimpiar = new System.Windows.Forms.Button();
            this._lblEstado = new System.Windows.Forms.Label();
            this._tlpKpis = new System.Windows.Forms.TableLayoutPanel();
            this._pnlTotal = new System.Windows.Forms.Panel();
            this._tlpTotal = new System.Windows.Forms.TableLayoutPanel();
            this._lblTituloTotal = new System.Windows.Forms.Label();
            this._lblTotal = new System.Windows.Forms.Label();
            this._pnlKwh = new System.Windows.Forms.Panel();
            this._tlpKwh = new System.Windows.Forms.TableLayoutPanel();
            this._lblTituloKwh = new System.Windows.Forms.Label();
            this._lblKwh = new System.Windows.Forms.Label();
            this._pnlCosto = new System.Windows.Forms.Panel();
            this._tlpCosto = new System.Windows.Forms.TableLayoutPanel();
            this._lblTituloCosto = new System.Windows.Forms.Label();
            this._lblCosto = new System.Windows.Forms.Label();
            this._pnlUltima = new System.Windows.Forms.Panel();
            this._tlpUltima = new System.Windows.Forms.TableLayoutPanel();
            this._lblTituloUltima = new System.Windows.Forms.Label();
            this._lblUltima = new System.Windows.Forms.Label();
            this._grid = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this._numIntervalo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this._tlpRaiz.SuspendLayout();
            this._barraControles.SuspendLayout();
            this._tlpKpis.SuspendLayout();
            this._pnlTotal.SuspendLayout();
            this._tlpTotal.SuspendLayout();
            this._pnlKwh.SuspendLayout();
            this._tlpKwh.SuspendLayout();
            this._pnlCosto.SuspendLayout();
            this._tlpCosto.SuspendLayout();
            this._pnlUltima.SuspendLayout();
            this._tlpUltima.SuspendLayout();
            this.SuspendLayout();
            // _tlpRaiz
            this._tlpRaiz.ColumnCount = 1;
            this._tlpRaiz.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpRaiz.RowCount = 3;
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpRaiz.Controls.Add(this._barraControles, 0, 0);
            this._tlpRaiz.Controls.Add(this._tlpKpis, 0, 1);
            this._tlpRaiz.Controls.Add(this._grid, 0, 2);
            this._tlpRaiz.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpRaiz.Margin = new System.Windows.Forms.Padding(0);
            this._tlpRaiz.Name = "_tlpRaiz";
            // _barraControles
            this._barraControles.Controls.Add(this._btnIniciar);
            this._barraControles.Controls.Add(this._btnDetener);
            this._barraControles.Controls.Add(this._btnUna);
            this._barraControles.Controls.Add(this._lblIntervalo);
            this._barraControles.Controls.Add(this._numIntervalo);
            this._barraControles.Controls.Add(this._btnLimpiar);
            this._barraControles.Controls.Add(this._lblEstado);
            this._barraControles.BackColor = System.Drawing.Color.FromArgb(244, 247, 250);
            this._barraControles.Dock = System.Windows.Forms.DockStyle.Fill;
            this._barraControles.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._barraControles.Name = "_barraControles";
            // _btnIniciar
            this._btnIniciar.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this._btnIniciar.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnIniciar.FlatAppearance.BorderSize = 0;
            this._btnIniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnIniciar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnIniciar.ForeColor = System.Drawing.Color.White;
            this._btnIniciar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnIniciar.Size = new System.Drawing.Size(110, 32);
            this._btnIniciar.Text = "▶ Iniciar";
            this._btnIniciar.UseVisualStyleBackColor = false;
            this._btnIniciar.Name = "_btnIniciar";
            // _btnDetener
            this._btnDetener.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this._btnDetener.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnDetener.FlatAppearance.BorderSize = 0;
            this._btnDetener.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDetener.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnDetener.ForeColor = System.Drawing.Color.White;
            this._btnDetener.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnDetener.Size = new System.Drawing.Size(110, 32);
            this._btnDetener.Enabled = false;
            this._btnDetener.Text = "■ Detener";
            this._btnDetener.UseVisualStyleBackColor = false;
            this._btnDetener.Name = "_btnDetener";
            // _btnUna
            this._btnUna.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
            this._btnUna.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnUna.FlatAppearance.BorderSize = 0;
            this._btnUna.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnUna.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnUna.ForeColor = System.Drawing.Color.White;
            this._btnUna.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnUna.Size = new System.Drawing.Size(150, 32);
            this._btnUna.Text = "Generar 1 lectura";
            this._btnUna.UseVisualStyleBackColor = false;
            this._btnUna.Name = "_btnUna";
            // _lblIntervalo
            this._lblIntervalo.AutoSize = true;
            this._lblIntervalo.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblIntervalo.Text = "Intervalo (ms):";
            this._lblIntervalo.Name = "_lblIntervalo";
            // _numIntervalo
            this._numIntervalo.DecimalPlaces = 0;
            this._numIntervalo.Increment = new decimal(new int[] {100, 0, 0, 0});
            this._numIntervalo.Maximum = new decimal(new int[] {5000, 0, 0, 0});
            this._numIntervalo.Minimum = new decimal(new int[] {200, 0, 0, 0});
            this._numIntervalo.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._numIntervalo.Size = new System.Drawing.Size(80, 23);
            this._numIntervalo.Value = new decimal(new int[] {1000, 0, 0, 0});
            this._numIntervalo.Name = "_numIntervalo";
            // _btnLimpiar
            this._btnLimpiar.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this._btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnLimpiar.FlatAppearance.BorderSize = 0;
            this._btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnLimpiar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnLimpiar.ForeColor = System.Drawing.Color.White;
            this._btnLimpiar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnLimpiar.Size = new System.Drawing.Size(140, 32);
            this._btnLimpiar.Text = "Limpiar historial";
            this._btnLimpiar.UseVisualStyleBackColor = false;
            this._btnLimpiar.Name = "_btnLimpiar";
            // _lblEstado
            this._lblEstado.AutoSize = true;
            this._lblEstado.Margin = new System.Windows.Forms.Padding(12, 11, 3, 3);
            this._lblEstado.Text = "Detenido";
            this._lblEstado.Name = "_lblEstado";
            // _tlpKpis
            this._tlpKpis.ColumnCount = 4;
            this._tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._tlpKpis.RowCount = 1;
            this._tlpKpis.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpKpis.Controls.Add(this._pnlTotal, 0, 0);
            this._tlpKpis.Controls.Add(this._pnlKwh, 1, 0);
            this._tlpKpis.Controls.Add(this._pnlCosto, 2, 0);
            this._tlpKpis.Controls.Add(this._pnlUltima, 3, 0);
            this._tlpKpis.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpKpis.Margin = new System.Windows.Forms.Padding(0);
            this._tlpKpis.Name = "_tlpKpis";
            // _pnlTotal
            this._pnlTotal.Controls.Add(this._tlpTotal);
            this._pnlTotal.BackColor = System.Drawing.Color.White;
            this._pnlTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._pnlTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlTotal.Margin = new System.Windows.Forms.Padding(4);
            this._pnlTotal.Name = "_pnlTotal";
            // _tlpTotal
            this._tlpTotal.ColumnCount = 1;
            this._tlpTotal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpTotal.RowCount = 2;
            this._tlpTotal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this._tlpTotal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpTotal.Controls.Add(this._lblTituloTotal, 0, 0);
            this._tlpTotal.Controls.Add(this._lblTotal, 0, 1);
            this._tlpTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpTotal.Margin = new System.Windows.Forms.Padding(0);
            this._tlpTotal.BackColor = System.Drawing.Color.White;
            this._tlpTotal.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this._tlpTotal.Name = "_tlpTotal";
            // _lblTituloTotal
            this._lblTituloTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblTituloTotal.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblTituloTotal.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this._lblTituloTotal.Text = "Lecturas registradas";
            this._lblTituloTotal.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this._lblTituloTotal.Name = "_lblTituloTotal";
            // _lblTotal
            this._lblTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this._lblTotal.ForeColor = System.Drawing.Color.FromArgb(0, 123, 255);
            this._lblTotal.Text = "—";
            this._lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblTotal.Name = "_lblTotal";
            // _pnlKwh
            this._pnlKwh.Controls.Add(this._tlpKwh);
            this._pnlKwh.BackColor = System.Drawing.Color.White;
            this._pnlKwh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._pnlKwh.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlKwh.Margin = new System.Windows.Forms.Padding(4);
            this._pnlKwh.Name = "_pnlKwh";
            // _tlpKwh
            this._tlpKwh.ColumnCount = 1;
            this._tlpKwh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpKwh.RowCount = 2;
            this._tlpKwh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this._tlpKwh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpKwh.Controls.Add(this._lblTituloKwh, 0, 0);
            this._tlpKwh.Controls.Add(this._lblKwh, 0, 1);
            this._tlpKwh.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpKwh.Margin = new System.Windows.Forms.Padding(0);
            this._tlpKwh.BackColor = System.Drawing.Color.White;
            this._tlpKwh.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this._tlpKwh.Name = "_tlpKwh";
            // _lblTituloKwh
            this._lblTituloKwh.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblTituloKwh.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblTituloKwh.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this._lblTituloKwh.Text = "Consumo acumulado";
            this._lblTituloKwh.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this._lblTituloKwh.Name = "_lblTituloKwh";
            // _lblKwh
            this._lblKwh.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblKwh.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this._lblKwh.ForeColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this._lblKwh.Text = "—";
            this._lblKwh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblKwh.Name = "_lblKwh";
            // _pnlCosto
            this._pnlCosto.Controls.Add(this._tlpCosto);
            this._pnlCosto.BackColor = System.Drawing.Color.White;
            this._pnlCosto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._pnlCosto.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlCosto.Margin = new System.Windows.Forms.Padding(4);
            this._pnlCosto.Name = "_pnlCosto";
            // _tlpCosto
            this._tlpCosto.ColumnCount = 1;
            this._tlpCosto.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpCosto.RowCount = 2;
            this._tlpCosto.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this._tlpCosto.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpCosto.Controls.Add(this._lblTituloCosto, 0, 0);
            this._tlpCosto.Controls.Add(this._lblCosto, 0, 1);
            this._tlpCosto.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpCosto.Margin = new System.Windows.Forms.Padding(0);
            this._tlpCosto.BackColor = System.Drawing.Color.White;
            this._tlpCosto.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this._tlpCosto.Name = "_tlpCosto";
            // _lblTituloCosto
            this._lblTituloCosto.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblTituloCosto.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblTituloCosto.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this._lblTituloCosto.Text = "Costo acumulado";
            this._lblTituloCosto.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this._lblTituloCosto.Name = "_lblTituloCosto";
            // _lblCosto
            this._lblCosto.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblCosto.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this._lblCosto.ForeColor = System.Drawing.Color.FromArgb(230, 126, 34);
            this._lblCosto.Text = "—";
            this._lblCosto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblCosto.Name = "_lblCosto";
            // _pnlUltima
            this._pnlUltima.Controls.Add(this._tlpUltima);
            this._pnlUltima.BackColor = System.Drawing.Color.White;
            this._pnlUltima.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._pnlUltima.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlUltima.Margin = new System.Windows.Forms.Padding(4);
            this._pnlUltima.Name = "_pnlUltima";
            // _tlpUltima
            this._tlpUltima.ColumnCount = 1;
            this._tlpUltima.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpUltima.RowCount = 2;
            this._tlpUltima.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this._tlpUltima.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpUltima.Controls.Add(this._lblTituloUltima, 0, 0);
            this._tlpUltima.Controls.Add(this._lblUltima, 0, 1);
            this._tlpUltima.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpUltima.Margin = new System.Windows.Forms.Padding(0);
            this._tlpUltima.BackColor = System.Drawing.Color.White;
            this._tlpUltima.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this._tlpUltima.Name = "_tlpUltima";
            // _lblTituloUltima
            this._lblTituloUltima.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblTituloUltima.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblTituloUltima.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this._lblTituloUltima.Text = "Última lectura";
            this._lblTituloUltima.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this._lblTituloUltima.Name = "_lblTituloUltima";
            // _lblUltima
            this._lblUltima.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblUltima.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this._lblUltima.ForeColor = System.Drawing.Color.FromArgb(24, 76, 120);
            this._lblUltima.Text = "—";
            this._lblUltima.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblUltima.Name = "_lblUltima";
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
            // FrmSimulacion
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 661);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Simulación de lecturas";
            this.Controls.Add(this._tlpRaiz);
            this.Name = "FrmSimulacion";
            ((System.ComponentModel.ISupportInitialize)(this._numIntervalo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this._tlpUltima.ResumeLayout(false);
            this._pnlUltima.ResumeLayout(false);
            this._tlpCosto.ResumeLayout(false);
            this._pnlCosto.ResumeLayout(false);
            this._tlpKwh.ResumeLayout(false);
            this._pnlKwh.ResumeLayout(false);
            this._tlpTotal.ResumeLayout(false);
            this._pnlTotal.ResumeLayout(false);
            this._tlpKpis.ResumeLayout(false);
            this._barraControles.ResumeLayout(false);
            this._tlpRaiz.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _tlpRaiz;
        private System.Windows.Forms.FlowLayoutPanel _barraControles;
        private System.Windows.Forms.Button _btnIniciar;
        private System.Windows.Forms.Button _btnDetener;
        private System.Windows.Forms.Button _btnUna;
        private System.Windows.Forms.Label _lblIntervalo;
        private System.Windows.Forms.NumericUpDown _numIntervalo;
        private System.Windows.Forms.Button _btnLimpiar;
        private System.Windows.Forms.Label _lblEstado;
        private System.Windows.Forms.TableLayoutPanel _tlpKpis;
        private System.Windows.Forms.Panel _pnlTotal;
        private System.Windows.Forms.TableLayoutPanel _tlpTotal;
        private System.Windows.Forms.Label _lblTituloTotal;
        private System.Windows.Forms.Label _lblTotal;
        private System.Windows.Forms.Panel _pnlKwh;
        private System.Windows.Forms.TableLayoutPanel _tlpKwh;
        private System.Windows.Forms.Label _lblTituloKwh;
        private System.Windows.Forms.Label _lblKwh;
        private System.Windows.Forms.Panel _pnlCosto;
        private System.Windows.Forms.TableLayoutPanel _tlpCosto;
        private System.Windows.Forms.Label _lblTituloCosto;
        private System.Windows.Forms.Label _lblCosto;
        private System.Windows.Forms.Panel _pnlUltima;
        private System.Windows.Forms.TableLayoutPanel _tlpUltima;
        private System.Windows.Forms.Label _lblTituloUltima;
        private System.Windows.Forms.Label _lblUltima;
        private System.Windows.Forms.DataGridView _grid;
    }
}
