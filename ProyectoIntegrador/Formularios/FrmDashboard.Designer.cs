namespace ProyectoIntegrador.Formularios
{
    partial class FrmDashboard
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
            this._lblPeriodo = new System.Windows.Forms.Label();
            this._cmbPeriodo = new System.Windows.Forms.ComboBox();
            this._lblMeta = new System.Windows.Forms.Label();
            this._numMeta = new System.Windows.Forms.NumericUpDown();
            this._btnActualizar = new System.Windows.Forms.Button();
            this._tlpKpis = new System.Windows.Forms.TableLayoutPanel();
            this._pnlConsumo = new System.Windows.Forms.Panel();
            this._tlpConsumo = new System.Windows.Forms.TableLayoutPanel();
            this._lblTituloConsumo = new System.Windows.Forms.Label();
            this._lblConsumo = new System.Windows.Forms.Label();
            this._pnlCosto = new System.Windows.Forms.Panel();
            this._tlpCosto = new System.Windows.Forms.TableLayoutPanel();
            this._lblTituloCosto = new System.Windows.Forms.Label();
            this._lblCosto = new System.Windows.Forms.Label();
            this._pnlAhorro = new System.Windows.Forms.Panel();
            this._tlpAhorro = new System.Windows.Forms.TableLayoutPanel();
            this._lblTituloAhorro = new System.Windows.Forms.Label();
            this._lblAhorro = new System.Windows.Forms.Label();
            this._pnlIntensidad = new System.Windows.Forms.Panel();
            this._tlpIntensidad = new System.Windows.Forms.TableLayoutPanel();
            this._lblTituloIntensidad = new System.Windows.Forms.Label();
            this._lblIntensidad = new System.Windows.Forms.Label();
            this._pnlProyeccion = new System.Windows.Forms.Panel();
            this._tlpProyeccion = new System.Windows.Forms.TableLayoutPanel();
            this._lblTituloProyeccion = new System.Windows.Forms.Label();
            this._lblProyeccion = new System.Windows.Forms.Label();
            this._pnlZona = new System.Windows.Forms.Panel();
            this._tlpZona = new System.Windows.Forms.TableLayoutPanel();
            this._lblTituloZona = new System.Windows.Forms.Label();
            this._lblZona = new System.Windows.Forms.Label();
            this._barraMetaPanel = new System.Windows.Forms.FlowLayoutPanel();
            this._lblAvance = new System.Windows.Forms.Label();
            this._barraMeta = new System.Windows.Forms.ProgressBar();
            this._lblEstadoMeta = new System.Windows.Forms.Label();
            this._tlpGraficos = new System.Windows.Forms.TableLayoutPanel();
            this._graficoZonas = new ProyectoIntegrador.Controles.GraficoSimple();
            this._graficoDias = new ProyectoIntegrador.Controles.GraficoSimple();
            this._tabla = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this._numMeta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._tabla)).BeginInit();
            this._tlpRaiz.SuspendLayout();
            this._barraFiltros.SuspendLayout();
            this._tlpKpis.SuspendLayout();
            this._pnlConsumo.SuspendLayout();
            this._tlpConsumo.SuspendLayout();
            this._pnlCosto.SuspendLayout();
            this._tlpCosto.SuspendLayout();
            this._pnlAhorro.SuspendLayout();
            this._tlpAhorro.SuspendLayout();
            this._pnlIntensidad.SuspendLayout();
            this._tlpIntensidad.SuspendLayout();
            this._pnlProyeccion.SuspendLayout();
            this._tlpProyeccion.SuspendLayout();
            this._pnlZona.SuspendLayout();
            this._tlpZona.SuspendLayout();
            this._barraMetaPanel.SuspendLayout();
            this._tlpGraficos.SuspendLayout();
            this.SuspendLayout();
            // _tlpRaiz
            this._tlpRaiz.ColumnCount = 1;
            this._tlpRaiz.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpRaiz.RowCount = 5;
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this._tlpRaiz.Controls.Add(this._barraFiltros, 0, 0);
            this._tlpRaiz.Controls.Add(this._tlpKpis, 0, 1);
            this._tlpRaiz.Controls.Add(this._barraMetaPanel, 0, 2);
            this._tlpRaiz.Controls.Add(this._tlpGraficos, 0, 3);
            this._tlpRaiz.Controls.Add(this._tabla, 0, 4);
            this._tlpRaiz.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpRaiz.Margin = new System.Windows.Forms.Padding(0);
            this._tlpRaiz.Name = "_tlpRaiz";
            // _barraFiltros
            this._barraFiltros.Controls.Add(this._lblPeriodo);
            this._barraFiltros.Controls.Add(this._cmbPeriodo);
            this._barraFiltros.Controls.Add(this._lblMeta);
            this._barraFiltros.Controls.Add(this._numMeta);
            this._barraFiltros.Controls.Add(this._btnActualizar);
            this._barraFiltros.BackColor = System.Drawing.Color.FromArgb(244, 247, 250);
            this._barraFiltros.Dock = System.Windows.Forms.DockStyle.Fill;
            this._barraFiltros.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._barraFiltros.Name = "_barraFiltros";
            // _lblPeriodo
            this._lblPeriodo.AutoSize = true;
            this._lblPeriodo.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblPeriodo.Text = "Periodo:";
            this._lblPeriodo.Name = "_lblPeriodo";
            // _cmbPeriodo
            this._cmbPeriodo.Items.AddRange(new object[] { "Últimos 7 días", "Últimos 30 días", "Todo el histórico" });
            this._cmbPeriodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbPeriodo.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._cmbPeriodo.Size = new System.Drawing.Size(160, 23);
            this._cmbPeriodo.SelectedIndex = 1;
            this._cmbPeriodo.Name = "_cmbPeriodo";
            // _lblMeta
            this._lblMeta.AutoSize = true;
            this._lblMeta.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblMeta.Text = "Meta de ahorro (%):";
            this._lblMeta.Name = "_lblMeta";
            // _numMeta
            this._numMeta.DecimalPlaces = 1;
            this._numMeta.Increment = new decimal(new int[] {1, 0, 0, 0});
            this._numMeta.Maximum = new decimal(new int[] {90, 0, 0, 0});
            this._numMeta.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this._numMeta.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._numMeta.Size = new System.Drawing.Size(70, 23);
            this._numMeta.Value = new decimal(new int[] {10, 0, 0, 0});
            this._numMeta.Name = "_numMeta";
            // _btnActualizar
            this._btnActualizar.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
            this._btnActualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnActualizar.FlatAppearance.BorderSize = 0;
            this._btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnActualizar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnActualizar.ForeColor = System.Drawing.Color.White;
            this._btnActualizar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnActualizar.Size = new System.Drawing.Size(110, 32);
            this._btnActualizar.Text = "Actualizar";
            this._btnActualizar.UseVisualStyleBackColor = false;
            this._btnActualizar.Name = "_btnActualizar";
            // _tlpKpis
            this._tlpKpis.ColumnCount = 6;
            this._tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.6F));
            this._tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.6F));
            this._tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.6F));
            this._tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.6F));
            this._tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.6F));
            this._tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this._tlpKpis.RowCount = 1;
            this._tlpKpis.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpKpis.Controls.Add(this._pnlConsumo, 0, 0);
            this._tlpKpis.Controls.Add(this._pnlCosto, 1, 0);
            this._tlpKpis.Controls.Add(this._pnlAhorro, 2, 0);
            this._tlpKpis.Controls.Add(this._pnlIntensidad, 3, 0);
            this._tlpKpis.Controls.Add(this._pnlProyeccion, 4, 0);
            this._tlpKpis.Controls.Add(this._pnlZona, 5, 0);
            this._tlpKpis.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpKpis.Margin = new System.Windows.Forms.Padding(0);
            this._tlpKpis.Name = "_tlpKpis";
            // _pnlConsumo
            this._pnlConsumo.Controls.Add(this._tlpConsumo);
            this._pnlConsumo.BackColor = System.Drawing.Color.White;
            this._pnlConsumo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._pnlConsumo.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlConsumo.Margin = new System.Windows.Forms.Padding(4);
            this._pnlConsumo.Name = "_pnlConsumo";
            // _tlpConsumo
            this._tlpConsumo.ColumnCount = 1;
            this._tlpConsumo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpConsumo.RowCount = 2;
            this._tlpConsumo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this._tlpConsumo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpConsumo.Controls.Add(this._lblTituloConsumo, 0, 0);
            this._tlpConsumo.Controls.Add(this._lblConsumo, 0, 1);
            this._tlpConsumo.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpConsumo.Margin = new System.Windows.Forms.Padding(0);
            this._tlpConsumo.BackColor = System.Drawing.Color.White;
            this._tlpConsumo.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this._tlpConsumo.Name = "_tlpConsumo";
            // _lblTituloConsumo
            this._lblTituloConsumo.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblTituloConsumo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblTituloConsumo.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this._lblTituloConsumo.Text = "Consumo total";
            this._lblTituloConsumo.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this._lblTituloConsumo.Name = "_lblTituloConsumo";
            // _lblConsumo
            this._lblConsumo.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblConsumo.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this._lblConsumo.ForeColor = System.Drawing.Color.FromArgb(0, 123, 255);
            this._lblConsumo.Text = "—";
            this._lblConsumo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblConsumo.Name = "_lblConsumo";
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
            this._lblTituloCosto.Text = "Costo total";
            this._lblTituloCosto.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this._lblTituloCosto.Name = "_lblTituloCosto";
            // _lblCosto
            this._lblCosto.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblCosto.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this._lblCosto.ForeColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this._lblCosto.Text = "—";
            this._lblCosto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblCosto.Name = "_lblCosto";
            // _pnlAhorro
            this._pnlAhorro.Controls.Add(this._tlpAhorro);
            this._pnlAhorro.BackColor = System.Drawing.Color.White;
            this._pnlAhorro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._pnlAhorro.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlAhorro.Margin = new System.Windows.Forms.Padding(4);
            this._pnlAhorro.Name = "_pnlAhorro";
            // _tlpAhorro
            this._tlpAhorro.ColumnCount = 1;
            this._tlpAhorro.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpAhorro.RowCount = 2;
            this._tlpAhorro.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this._tlpAhorro.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpAhorro.Controls.Add(this._lblTituloAhorro, 0, 0);
            this._tlpAhorro.Controls.Add(this._lblAhorro, 0, 1);
            this._tlpAhorro.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpAhorro.Margin = new System.Windows.Forms.Padding(0);
            this._tlpAhorro.BackColor = System.Drawing.Color.White;
            this._tlpAhorro.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this._tlpAhorro.Name = "_tlpAhorro";
            // _lblTituloAhorro
            this._lblTituloAhorro.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblTituloAhorro.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblTituloAhorro.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this._lblTituloAhorro.Text = "Ahorro vs periodo anterior";
            this._lblTituloAhorro.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this._lblTituloAhorro.Name = "_lblTituloAhorro";
            // _lblAhorro
            this._lblAhorro.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblAhorro.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this._lblAhorro.ForeColor = System.Drawing.Color.FromArgb(230, 126, 34);
            this._lblAhorro.Text = "—";
            this._lblAhorro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblAhorro.Name = "_lblAhorro";
            // _pnlIntensidad
            this._pnlIntensidad.Controls.Add(this._tlpIntensidad);
            this._pnlIntensidad.BackColor = System.Drawing.Color.White;
            this._pnlIntensidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._pnlIntensidad.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlIntensidad.Margin = new System.Windows.Forms.Padding(4);
            this._pnlIntensidad.Name = "_pnlIntensidad";
            // _tlpIntensidad
            this._tlpIntensidad.ColumnCount = 1;
            this._tlpIntensidad.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpIntensidad.RowCount = 2;
            this._tlpIntensidad.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this._tlpIntensidad.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpIntensidad.Controls.Add(this._lblTituloIntensidad, 0, 0);
            this._tlpIntensidad.Controls.Add(this._lblIntensidad, 0, 1);
            this._tlpIntensidad.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpIntensidad.Margin = new System.Windows.Forms.Padding(0);
            this._tlpIntensidad.BackColor = System.Drawing.Color.White;
            this._tlpIntensidad.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this._tlpIntensidad.Name = "_tlpIntensidad";
            // _lblTituloIntensidad
            this._lblTituloIntensidad.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblTituloIntensidad.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblTituloIntensidad.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this._lblTituloIntensidad.Text = "Intensidad energética";
            this._lblTituloIntensidad.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this._lblTituloIntensidad.Name = "_lblTituloIntensidad";
            // _lblIntensidad
            this._lblIntensidad.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblIntensidad.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this._lblIntensidad.ForeColor = System.Drawing.Color.FromArgb(24, 76, 120);
            this._lblIntensidad.Text = "—";
            this._lblIntensidad.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblIntensidad.Name = "_lblIntensidad";
            // _pnlProyeccion
            this._pnlProyeccion.Controls.Add(this._tlpProyeccion);
            this._pnlProyeccion.BackColor = System.Drawing.Color.White;
            this._pnlProyeccion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._pnlProyeccion.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlProyeccion.Margin = new System.Windows.Forms.Padding(4);
            this._pnlProyeccion.Name = "_pnlProyeccion";
            // _tlpProyeccion
            this._tlpProyeccion.ColumnCount = 1;
            this._tlpProyeccion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpProyeccion.RowCount = 2;
            this._tlpProyeccion.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this._tlpProyeccion.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpProyeccion.Controls.Add(this._lblTituloProyeccion, 0, 0);
            this._tlpProyeccion.Controls.Add(this._lblProyeccion, 0, 1);
            this._tlpProyeccion.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpProyeccion.Margin = new System.Windows.Forms.Padding(0);
            this._tlpProyeccion.BackColor = System.Drawing.Color.White;
            this._tlpProyeccion.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this._tlpProyeccion.Name = "_tlpProyeccion";
            // _lblTituloProyeccion
            this._lblTituloProyeccion.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblTituloProyeccion.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblTituloProyeccion.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this._lblTituloProyeccion.Text = "Costo proyectado (30 días)";
            this._lblTituloProyeccion.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this._lblTituloProyeccion.Name = "_lblTituloProyeccion";
            // _lblProyeccion
            this._lblProyeccion.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblProyeccion.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this._lblProyeccion.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this._lblProyeccion.Text = "—";
            this._lblProyeccion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblProyeccion.Name = "_lblProyeccion";
            // _pnlZona
            this._pnlZona.Controls.Add(this._tlpZona);
            this._pnlZona.BackColor = System.Drawing.Color.White;
            this._pnlZona.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._pnlZona.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlZona.Margin = new System.Windows.Forms.Padding(4);
            this._pnlZona.Name = "_pnlZona";
            // _tlpZona
            this._tlpZona.ColumnCount = 1;
            this._tlpZona.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpZona.RowCount = 2;
            this._tlpZona.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this._tlpZona.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpZona.Controls.Add(this._lblTituloZona, 0, 0);
            this._tlpZona.Controls.Add(this._lblZona, 0, 1);
            this._tlpZona.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpZona.Margin = new System.Windows.Forms.Padding(0);
            this._tlpZona.BackColor = System.Drawing.Color.White;
            this._tlpZona.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this._tlpZona.Name = "_tlpZona";
            // _lblTituloZona
            this._lblTituloZona.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblTituloZona.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblTituloZona.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this._lblTituloZona.Text = "Zona de mayor consumo";
            this._lblTituloZona.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this._lblTituloZona.Name = "_lblTituloZona";
            // _lblZona
            this._lblZona.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblZona.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this._lblZona.ForeColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this._lblZona.Text = "—";
            this._lblZona.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblZona.Name = "_lblZona";
            // _barraMetaPanel
            this._barraMetaPanel.Controls.Add(this._lblAvance);
            this._barraMetaPanel.Controls.Add(this._barraMeta);
            this._barraMetaPanel.Controls.Add(this._lblEstadoMeta);
            this._barraMetaPanel.BackColor = System.Drawing.Color.FromArgb(244, 247, 250);
            this._barraMetaPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._barraMetaPanel.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._barraMetaPanel.Name = "_barraMetaPanel";
            // _lblAvance
            this._lblAvance.AutoSize = true;
            this._lblAvance.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblAvance.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblAvance.Text = "Avance hacia la meta:";
            this._lblAvance.Name = "_lblAvance";
            // _barraMeta
            this._barraMeta.Margin = new System.Windows.Forms.Padding(6, 10, 6, 3);
            this._barraMeta.Size = new System.Drawing.Size(360, 18);
            this._barraMeta.Name = "_barraMeta";
            // _lblEstadoMeta
            this._lblEstadoMeta.AutoSize = true;
            this._lblEstadoMeta.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblEstadoMeta.Margin = new System.Windows.Forms.Padding(6, 11, 3, 3);
            this._lblEstadoMeta.Text = "";
            this._lblEstadoMeta.Name = "_lblEstadoMeta";
            // _tlpGraficos
            this._tlpGraficos.ColumnCount = 2;
            this._tlpGraficos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._tlpGraficos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._tlpGraficos.RowCount = 1;
            this._tlpGraficos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpGraficos.Controls.Add(this._graficoZonas, 0, 0);
            this._tlpGraficos.Controls.Add(this._graficoDias, 1, 0);
            this._tlpGraficos.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpGraficos.Margin = new System.Windows.Forms.Padding(0);
            this._tlpGraficos.Name = "_tlpGraficos";
            // _graficoZonas
            this._graficoZonas.BackColor = System.Drawing.Color.White;
            this._graficoZonas.Dock = System.Windows.Forms.DockStyle.Fill;
            this._graficoZonas.Margin = new System.Windows.Forms.Padding(4);
            this._graficoZonas.Name = "_graficoZonas";
            // _graficoDias
            this._graficoDias.BackColor = System.Drawing.Color.White;
            this._graficoDias.Dock = System.Windows.Forms.DockStyle.Fill;
            this._graficoDias.Margin = new System.Windows.Forms.Padding(4);
            this._graficoDias.Name = "_graficoDias";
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
            // FrmDashboard
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 721);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "EcoFacility - Dashboard de consumo y eficiencia";
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 250);
            this.Controls.Add(this._tlpRaiz);
            this.Name = "FrmDashboard";
            ((System.ComponentModel.ISupportInitialize)(this._numMeta)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._tabla)).EndInit();
            this._tlpGraficos.ResumeLayout(false);
            this._barraMetaPanel.ResumeLayout(false);
            this._tlpZona.ResumeLayout(false);
            this._pnlZona.ResumeLayout(false);
            this._tlpProyeccion.ResumeLayout(false);
            this._pnlProyeccion.ResumeLayout(false);
            this._tlpIntensidad.ResumeLayout(false);
            this._pnlIntensidad.ResumeLayout(false);
            this._tlpAhorro.ResumeLayout(false);
            this._pnlAhorro.ResumeLayout(false);
            this._tlpCosto.ResumeLayout(false);
            this._pnlCosto.ResumeLayout(false);
            this._tlpConsumo.ResumeLayout(false);
            this._pnlConsumo.ResumeLayout(false);
            this._tlpKpis.ResumeLayout(false);
            this._barraFiltros.ResumeLayout(false);
            this._tlpRaiz.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _tlpRaiz;
        private System.Windows.Forms.FlowLayoutPanel _barraFiltros;
        private System.Windows.Forms.Label _lblPeriodo;
        private System.Windows.Forms.ComboBox _cmbPeriodo;
        private System.Windows.Forms.Label _lblMeta;
        private System.Windows.Forms.NumericUpDown _numMeta;
        private System.Windows.Forms.Button _btnActualizar;
        private System.Windows.Forms.TableLayoutPanel _tlpKpis;
        private System.Windows.Forms.Panel _pnlConsumo;
        private System.Windows.Forms.TableLayoutPanel _tlpConsumo;
        private System.Windows.Forms.Label _lblTituloConsumo;
        private System.Windows.Forms.Label _lblConsumo;
        private System.Windows.Forms.Panel _pnlCosto;
        private System.Windows.Forms.TableLayoutPanel _tlpCosto;
        private System.Windows.Forms.Label _lblTituloCosto;
        private System.Windows.Forms.Label _lblCosto;
        private System.Windows.Forms.Panel _pnlAhorro;
        private System.Windows.Forms.TableLayoutPanel _tlpAhorro;
        private System.Windows.Forms.Label _lblTituloAhorro;
        private System.Windows.Forms.Label _lblAhorro;
        private System.Windows.Forms.Panel _pnlIntensidad;
        private System.Windows.Forms.TableLayoutPanel _tlpIntensidad;
        private System.Windows.Forms.Label _lblTituloIntensidad;
        private System.Windows.Forms.Label _lblIntensidad;
        private System.Windows.Forms.Panel _pnlProyeccion;
        private System.Windows.Forms.TableLayoutPanel _tlpProyeccion;
        private System.Windows.Forms.Label _lblTituloProyeccion;
        private System.Windows.Forms.Label _lblProyeccion;
        private System.Windows.Forms.Panel _pnlZona;
        private System.Windows.Forms.TableLayoutPanel _tlpZona;
        private System.Windows.Forms.Label _lblTituloZona;
        private System.Windows.Forms.Label _lblZona;
        private System.Windows.Forms.FlowLayoutPanel _barraMetaPanel;
        private System.Windows.Forms.Label _lblAvance;
        private System.Windows.Forms.ProgressBar _barraMeta;
        private System.Windows.Forms.Label _lblEstadoMeta;
        private System.Windows.Forms.TableLayoutPanel _tlpGraficos;
        private ProyectoIntegrador.Controles.GraficoSimple _graficoZonas;
        private ProyectoIntegrador.Controles.GraficoSimple _graficoDias;
        private System.Windows.Forms.DataGridView _tabla;
    }
}
