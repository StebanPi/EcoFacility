namespace ProyectoIntegrador.Formularios
{
    partial class FrmModelo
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
            this._barraParametros = new System.Windows.Forms.FlowLayoutPanel();
            this._lblZonaM = new System.Windows.Forms.Label();
            this._cmbZona = new System.Windows.Forms.ComboBox();
            this._lblHora = new System.Windows.Forms.Label();
            this._numHora = new System.Windows.Forms.NumericUpDown();
            this._lblOcup = new System.Windows.Forms.Label();
            this._numOcupacion = new System.Windows.Forms.NumericUpDown();
            this._lblTemp = new System.Windows.Forms.Label();
            this._numTemperatura = new System.Windows.Forms.NumericUpDown();
            this._lblMetaM = new System.Windows.Forms.Label();
            this._numMeta = new System.Windows.Forms.NumericUpDown();
            this._barraFuncion = new System.Windows.Forms.TableLayoutPanel();
            this._lblFuncion = new System.Windows.Forms.Label();
            this._txtFuncion = new System.Windows.Forms.TextBox();
            this._btnAplicarFuncion = new System.Windows.Forms.Button();
            this._btnRestablecerFuncion = new System.Windows.Forms.Button();
            this._lblFuncionEstado = new System.Windows.Forms.Label();
            this._tlpCampo = new System.Windows.Forms.TableLayoutPanel();
            this._lblCampo = new System.Windows.Forms.Label();
            this._txtFx = new System.Windows.Forms.TextBox();
            this._lblFy = new System.Windows.Forms.Label();
            this._txtFy = new System.Windows.Forms.TextBox();
            this._btnAplicarCampo = new System.Windows.Forms.Button();
            this._btnRestablecerCampo = new System.Windows.Forms.Button();
            this._tlpCentro = new System.Windows.Forms.TableLayoutPanel();
            this._txtReporte = new System.Windows.Forms.TextBox();
            this._tlpDerecha = new System.Windows.Forms.TableLayoutPanel();
            this._grafico = new ProyectoIntegrador.Controles.GraficoSimple();
            this._tlpPlan = new System.Windows.Forms.TableLayoutPanel();
            this._lblPlan = new System.Windows.Forms.Label();
            this._tabla = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this._numHora)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._numOcupacion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._numTemperatura)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._numMeta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._tabla)).BeginInit();
            this._tlpRaiz.SuspendLayout();
            this._barraParametros.SuspendLayout();
            this._barraFuncion.SuspendLayout();
            this._tlpCampo.SuspendLayout();
            this._tlpCentro.SuspendLayout();
            this._tlpDerecha.SuspendLayout();
            this._tlpPlan.SuspendLayout();
            this.SuspendLayout();
            // _tlpRaiz
            this._tlpRaiz.ColumnCount = 1;
            this._tlpRaiz.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpRaiz.RowCount = 3;
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 108F));
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpRaiz.Controls.Add(this._barraParametros, 0, 0);
            this._tlpRaiz.Controls.Add(this._barraFuncion, 0, 1);
            this._tlpRaiz.Controls.Add(this._tlpCentro, 0, 2);
            this._tlpRaiz.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpRaiz.Margin = new System.Windows.Forms.Padding(0);
            this._tlpRaiz.Name = "_tlpRaiz";
            // _barraParametros
            this._barraParametros.Controls.Add(this._lblZonaM);
            this._barraParametros.Controls.Add(this._cmbZona);
            this._barraParametros.Controls.Add(this._lblHora);
            this._barraParametros.Controls.Add(this._numHora);
            this._barraParametros.Controls.Add(this._lblOcup);
            this._barraParametros.Controls.Add(this._numOcupacion);
            this._barraParametros.Controls.Add(this._lblTemp);
            this._barraParametros.Controls.Add(this._numTemperatura);
            this._barraParametros.Controls.Add(this._lblMetaM);
            this._barraParametros.Controls.Add(this._numMeta);
            this._barraParametros.BackColor = System.Drawing.Color.FromArgb(244, 247, 250);
            this._barraParametros.Dock = System.Windows.Forms.DockStyle.Fill;
            this._barraParametros.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._barraParametros.Name = "_barraParametros";
            // _lblZonaM
            this._lblZonaM.AutoSize = true;
            this._lblZonaM.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblZonaM.Text = "Zona:";
            this._lblZonaM.Name = "_lblZonaM";
            // _cmbZona
            this._cmbZona.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbZona.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._cmbZona.Size = new System.Drawing.Size(260, 23);
            this._cmbZona.Name = "_cmbZona";
            // _lblHora
            this._lblHora.AutoSize = true;
            this._lblHora.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblHora.Text = "Hora t:";
            this._lblHora.Name = "_lblHora";
            // _numHora
            this._numHora.DecimalPlaces = 1;
            this._numHora.Increment = new decimal(new int[] {5, 0, 0, 65536});
            this._numHora.Maximum = new decimal(new int[] {24, 0, 0, 0});
            this._numHora.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this._numHora.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._numHora.Size = new System.Drawing.Size(70, 23);
            this._numHora.Value = new decimal(new int[] {14, 0, 0, 0});
            this._numHora.Name = "_numHora";
            // _lblOcup
            this._lblOcup.AutoSize = true;
            this._lblOcup.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblOcup.Text = "Ocupación o (%):";
            this._lblOcup.Name = "_lblOcup";
            // _numOcupacion
            this._numOcupacion.DecimalPlaces = 0;
            this._numOcupacion.Increment = new decimal(new int[] {5, 0, 0, 0});
            this._numOcupacion.Maximum = new decimal(new int[] {100, 0, 0, 0});
            this._numOcupacion.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this._numOcupacion.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._numOcupacion.Size = new System.Drawing.Size(70, 23);
            this._numOcupacion.Value = new decimal(new int[] {80, 0, 0, 0});
            this._numOcupacion.Name = "_numOcupacion";
            // _lblTemp
            this._lblTemp.AutoSize = true;
            this._lblTemp.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblTemp.Text = "Temperatura T (°C):";
            this._lblTemp.Name = "_lblTemp";
            // _numTemperatura
            this._numTemperatura.DecimalPlaces = 1;
            this._numTemperatura.Increment = new decimal(new int[] {1, 0, 0, 0});
            this._numTemperatura.Maximum = new decimal(new int[] {45, 0, 0, 0});
            this._numTemperatura.Minimum = new decimal(new int[] {10, 0, 0, 0});
            this._numTemperatura.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._numTemperatura.Size = new System.Drawing.Size(70, 23);
            this._numTemperatura.Value = new decimal(new int[] {29, 0, 0, 0});
            this._numTemperatura.Name = "_numTemperatura";
            // _lblMetaM
            this._lblMetaM.AutoSize = true;
            this._lblMetaM.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblMetaM.Text = "Meta de ahorro (%):";
            this._lblMetaM.Name = "_lblMetaM";
            // _numMeta
            this._numMeta.DecimalPlaces = 1;
            this._numMeta.Increment = new decimal(new int[] {1, 0, 0, 0});
            this._numMeta.Maximum = new decimal(new int[] {90, 0, 0, 0});
            this._numMeta.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this._numMeta.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._numMeta.Size = new System.Drawing.Size(70, 23);
            this._numMeta.Value = new decimal(new int[] {10, 0, 0, 0});
            this._numMeta.Name = "_numMeta";
            // _barraFuncion
            this._barraFuncion.BackColor = System.Drawing.Color.FromArgb(244, 247, 250);
            this._barraFuncion.ColumnCount = 4;
            this._barraFuncion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this._barraFuncion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._barraFuncion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this._barraFuncion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this._barraFuncion.RowCount = 3;
            this._barraFuncion.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this._barraFuncion.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this._barraFuncion.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._barraFuncion.Controls.Add(this._lblFuncion, 0, 0);
            this._barraFuncion.Controls.Add(this._txtFuncion, 1, 0);
            this._barraFuncion.Controls.Add(this._btnAplicarFuncion, 2, 0);
            this._barraFuncion.Controls.Add(this._btnRestablecerFuncion, 3, 0);
            this._barraFuncion.Controls.Add(this._tlpCampo, 0, 1);
            this._barraFuncion.SetColumnSpan(this._tlpCampo, 4);
            this._barraFuncion.Controls.Add(this._lblFuncionEstado, 0, 2);
            this._barraFuncion.SetColumnSpan(this._lblFuncionEstado, 4);
            this._barraFuncion.Dock = System.Windows.Forms.DockStyle.Fill;
            this._barraFuncion.Margin = new System.Windows.Forms.Padding(0);
            this._barraFuncion.Padding = new System.Windows.Forms.Padding(4, 2, 4, 0);
            this._barraFuncion.Name = "_barraFuncion";
            // _lblFuncion
            this._lblFuncion.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._lblFuncion.AutoSize = true;
            this._lblFuncion.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblFuncion.Margin = new System.Windows.Forms.Padding(8, 0, 3, 0);
            this._lblFuncion.Text = "f(t, o, T) =";
            this._lblFuncion.Name = "_lblFuncion";
            // _txtFuncion
            this._txtFuncion.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this._txtFuncion.Font = new System.Drawing.Font("Consolas", 10F);
            this._txtFuncion.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this._txtFuncion.MaxLength = 300;
            this._txtFuncion.PlaceholderText = "Ej.: 1.5 + 10*o*(0.5 + 0.5*sin(pi*(t-8)/12)) + 0.05*(T-24)^2   (vacío = modelo por defecto)";
            this._txtFuncion.Name = "_txtFuncion";
            // _btnAplicarFuncion
            this._btnAplicarFuncion.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._btnAplicarFuncion.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this._btnAplicarFuncion.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnAplicarFuncion.FlatAppearance.BorderSize = 0;
            this._btnAplicarFuncion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAplicarFuncion.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnAplicarFuncion.ForeColor = System.Drawing.Color.White;
            this._btnAplicarFuncion.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this._btnAplicarFuncion.Size = new System.Drawing.Size(130, 32);
            this._btnAplicarFuncion.Text = "Aplicar función";
            this._btnAplicarFuncion.UseVisualStyleBackColor = false;
            this._btnAplicarFuncion.Name = "_btnAplicarFuncion";
            // _btnRestablecerFuncion
            this._btnRestablecerFuncion.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._btnRestablecerFuncion.BackColor = System.Drawing.Color.FromArgb(24, 76, 120);
            this._btnRestablecerFuncion.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnRestablecerFuncion.FlatAppearance.BorderSize = 0;
            this._btnRestablecerFuncion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnRestablecerFuncion.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnRestablecerFuncion.ForeColor = System.Drawing.Color.White;
            this._btnRestablecerFuncion.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this._btnRestablecerFuncion.Size = new System.Drawing.Size(110, 32);
            this._btnRestablecerFuncion.Text = "Restablecer";
            this._btnRestablecerFuncion.UseVisualStyleBackColor = false;
            this._btnRestablecerFuncion.Name = "_btnRestablecerFuncion";
            // _lblFuncionEstado
            this._lblFuncionEstado.AutoEllipsis = true;
            this._lblFuncionEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblFuncionEstado.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblFuncionEstado.ForeColor = System.Drawing.SystemColors.GrayText;
            this._lblFuncionEstado.Margin = new System.Windows.Forms.Padding(8, 0, 3, 0);
            this._lblFuncionEstado.Text = "";
            this._lblFuncionEstado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblFuncionEstado.Name = "_lblFuncionEstado";
            // _tlpCampo
            this._tlpCampo.ColumnCount = 6;
            this._tlpCampo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this._tlpCampo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._tlpCampo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this._tlpCampo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._tlpCampo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this._tlpCampo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this._tlpCampo.RowCount = 1;
            this._tlpCampo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpCampo.Controls.Add(this._lblCampo, 0, 0);
            this._tlpCampo.Controls.Add(this._txtFx, 1, 0);
            this._tlpCampo.Controls.Add(this._lblFy, 2, 0);
            this._tlpCampo.Controls.Add(this._txtFy, 3, 0);
            this._tlpCampo.Controls.Add(this._btnAplicarCampo, 4, 0);
            this._tlpCampo.Controls.Add(this._btnRestablecerCampo, 5, 0);
            this._tlpCampo.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpCampo.Margin = new System.Windows.Forms.Padding(0);
            this._tlpCampo.Name = "_tlpCampo";
            // _lblCampo
            this._lblCampo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._lblCampo.AutoSize = true;
            this._lblCampo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblCampo.Margin = new System.Windows.Forms.Padding(4, 0, 3, 0);
            this._lblCampo.Text = "Campo de flujo F(x, y):   Fx =";
            this._lblCampo.Name = "_lblCampo";
            // _txtFx
            this._txtFx.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this._txtFx.Font = new System.Drawing.Font("Consolas", 10F);
            this._txtFx.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this._txtFx.MaxLength = 300;
            this._txtFx.Name = "_txtFx";
            // _lblFy
            this._lblFy.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._lblFy.AutoSize = true;
            this._lblFy.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblFy.Margin = new System.Windows.Forms.Padding(8, 0, 3, 0);
            this._lblFy.Text = "Fy =";
            this._lblFy.Name = "_lblFy";
            // _txtFy
            this._txtFy.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this._txtFy.Font = new System.Drawing.Font("Consolas", 10F);
            this._txtFy.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this._txtFy.MaxLength = 300;
            this._txtFy.Name = "_txtFy";
            // _btnAplicarCampo
            this._btnAplicarCampo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._btnAplicarCampo.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this._btnAplicarCampo.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnAplicarCampo.FlatAppearance.BorderSize = 0;
            this._btnAplicarCampo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAplicarCampo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnAplicarCampo.ForeColor = System.Drawing.Color.White;
            this._btnAplicarCampo.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this._btnAplicarCampo.Size = new System.Drawing.Size(130, 32);
            this._btnAplicarCampo.Text = "Aplicar campo";
            this._btnAplicarCampo.UseVisualStyleBackColor = false;
            this._btnAplicarCampo.Name = "_btnAplicarCampo";
            // _btnRestablecerCampo
            this._btnRestablecerCampo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._btnRestablecerCampo.BackColor = System.Drawing.Color.FromArgb(24, 76, 120);
            this._btnRestablecerCampo.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnRestablecerCampo.FlatAppearance.BorderSize = 0;
            this._btnRestablecerCampo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnRestablecerCampo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnRestablecerCampo.ForeColor = System.Drawing.Color.White;
            this._btnRestablecerCampo.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this._btnRestablecerCampo.Size = new System.Drawing.Size(140, 32);
            this._btnRestablecerCampo.Text = "Campo por defecto";
            this._btnRestablecerCampo.UseVisualStyleBackColor = false;
            this._btnRestablecerCampo.Name = "_btnRestablecerCampo";
            // _tlpCentro
            this._tlpCentro.ColumnCount = 2;
            this._tlpCentro.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this._tlpCentro.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this._tlpCentro.RowCount = 1;
            this._tlpCentro.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpCentro.Controls.Add(this._txtReporte, 0, 0);
            this._tlpCentro.Controls.Add(this._tlpDerecha, 1, 0);
            this._tlpCentro.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpCentro.Margin = new System.Windows.Forms.Padding(0);
            this._tlpCentro.Name = "_tlpCentro";
            // _txtReporte
            this._txtReporte.BackColor = System.Drawing.Color.White;
            this._txtReporte.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtReporte.Font = new System.Drawing.Font("Consolas", 9.5F);
            this._txtReporte.Multiline = true;
            this._txtReporte.ReadOnly = true;
            this._txtReporte.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._txtReporte.Name = "_txtReporte";
            // _tlpDerecha
            this._tlpDerecha.ColumnCount = 1;
            this._tlpDerecha.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpDerecha.RowCount = 2;
            this._tlpDerecha.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._tlpDerecha.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._tlpDerecha.Controls.Add(this._grafico, 0, 0);
            this._tlpDerecha.Controls.Add(this._tlpPlan, 0, 1);
            this._tlpDerecha.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpDerecha.Margin = new System.Windows.Forms.Padding(0);
            this._tlpDerecha.Name = "_tlpDerecha";
            // _grafico
            this._grafico.BackColor = System.Drawing.Color.White;
            this._grafico.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grafico.Margin = new System.Windows.Forms.Padding(4);
            this._grafico.Name = "_grafico";
            // _tlpPlan
            this._tlpPlan.ColumnCount = 1;
            this._tlpPlan.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpPlan.RowCount = 2;
            this._tlpPlan.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this._tlpPlan.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpPlan.Controls.Add(this._lblPlan, 0, 0);
            this._tlpPlan.Controls.Add(this._tabla, 0, 1);
            this._tlpPlan.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpPlan.Margin = new System.Windows.Forms.Padding(0);
            this._tlpPlan.Name = "_tlpPlan";
            // _lblPlan
            this._lblPlan.AutoSize = true;
            this._lblPlan.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblPlan.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblPlan.Text = "Plan de ahorro óptimo (Lagrange)";
            this._lblPlan.Name = "_lblPlan";
            // _tabla
            this._tabla.AllowUserToAddRows = false;
            this._tabla.AllowUserToDeleteRows = false;
            this._tabla.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._tabla.BackgroundColor = System.Drawing.Color.White;
            this._tabla.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._tabla.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tabla.ReadOnly = true;
            this._tabla.RowHeadersVisible = false;
            this._tabla.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._tabla.Name = "_tabla";
            // FrmModelo
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 741);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "EcoFacility - Modelo matemático y optimización";
            this.Controls.Add(this._tlpRaiz);
            this.Name = "FrmModelo";
            ((System.ComponentModel.ISupportInitialize)(this._numHora)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._numOcupacion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._numTemperatura)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._numMeta)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._tabla)).EndInit();
            this._tlpPlan.ResumeLayout(false);
            this._tlpDerecha.ResumeLayout(false);
            this._tlpCentro.ResumeLayout(false);
            this._barraParametros.ResumeLayout(false);
            this._tlpCampo.ResumeLayout(false);
            this._tlpCampo.PerformLayout();
            this._barraFuncion.ResumeLayout(false);
            this._barraFuncion.PerformLayout();
            this._tlpRaiz.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _tlpRaiz;
        private System.Windows.Forms.FlowLayoutPanel _barraParametros;
        private System.Windows.Forms.Label _lblZonaM;
        private System.Windows.Forms.ComboBox _cmbZona;
        private System.Windows.Forms.Label _lblHora;
        private System.Windows.Forms.NumericUpDown _numHora;
        private System.Windows.Forms.Label _lblOcup;
        private System.Windows.Forms.NumericUpDown _numOcupacion;
        private System.Windows.Forms.Label _lblTemp;
        private System.Windows.Forms.NumericUpDown _numTemperatura;
        private System.Windows.Forms.Label _lblMetaM;
        private System.Windows.Forms.NumericUpDown _numMeta;
        private System.Windows.Forms.TableLayoutPanel _barraFuncion;
        private System.Windows.Forms.Label _lblFuncion;
        private System.Windows.Forms.TextBox _txtFuncion;
        private System.Windows.Forms.Button _btnAplicarFuncion;
        private System.Windows.Forms.Button _btnRestablecerFuncion;
        private System.Windows.Forms.Label _lblFuncionEstado;
        private System.Windows.Forms.TableLayoutPanel _tlpCampo;
        private System.Windows.Forms.Label _lblCampo;
        private System.Windows.Forms.TextBox _txtFx;
        private System.Windows.Forms.Label _lblFy;
        private System.Windows.Forms.TextBox _txtFy;
        private System.Windows.Forms.Button _btnAplicarCampo;
        private System.Windows.Forms.Button _btnRestablecerCampo;
        private System.Windows.Forms.TableLayoutPanel _tlpCentro;
        private System.Windows.Forms.TextBox _txtReporte;
        private System.Windows.Forms.TableLayoutPanel _tlpDerecha;
        private ProyectoIntegrador.Controles.GraficoSimple _grafico;
        private System.Windows.Forms.TableLayoutPanel _tlpPlan;
        private System.Windows.Forms.Label _lblPlan;
        private System.Windows.Forms.DataGridView _tabla;
    }
}
