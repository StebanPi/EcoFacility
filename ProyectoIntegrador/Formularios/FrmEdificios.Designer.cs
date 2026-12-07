namespace ProyectoIntegrador.Formularios
{
    partial class FrmEdificios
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
            this._tabs = new System.Windows.Forms.TabControl();
            this._tabEdificios = new System.Windows.Forms.TabPage();
            this._tlpTab1 = new System.Windows.Forms.TableLayoutPanel();
            this._grpEdificio = new System.Windows.Forms.GroupBox();
            this._tlpEdificio = new System.Windows.Forms.TableLayoutPanel();
            this._tlpCampos1 = new System.Windows.Forms.TableLayoutPanel();
            this._lblCapEdificio = new System.Windows.Forms.Label();
            this._cmbEdificio = new System.Windows.Forms.ComboBox();
            this._lblCapUbic = new System.Windows.Forms.Label();
            this._lblEdUbicacion = new System.Windows.Forms.Label();
            this._lblCapTipo = new System.Windows.Forms.Label();
            this._lblEdTipo = new System.Windows.Forms.Label();
            this._lblCapRes = new System.Windows.Forms.Label();
            this._lblEdResumen = new System.Windows.Forms.Label();
            this._flpEdBotones = new System.Windows.Forms.FlowLayoutPanel();
            this._btnNuevoEdificio = new System.Windows.Forms.Button();
            this._btnEditarEdificio = new System.Windows.Forms.Button();
            this._btnEliminarEdificio = new System.Windows.Forms.Button();
            this._grpEspacios = new System.Windows.Forms.GroupBox();
            this._tlpEspacios = new System.Windows.Forms.TableLayoutPanel();
            this._gridZonas = new System.Windows.Forms.DataGridView();
            this._barraZonas = new System.Windows.Forms.FlowLayoutPanel();
            this._btnAgregarZona = new System.Windows.Forms.Button();
            this._btnEditarZona = new System.Windows.Forms.Button();
            this._btnEliminarZona = new System.Windows.Forms.Button();
            this._tabDispositivos = new System.Windows.Forms.TabPage();
            this._tlpTab2 = new System.Windows.Forms.TableLayoutPanel();
            this._grpEspacioDet = new System.Windows.Forms.GroupBox();
            this._tlpCampos2 = new System.Windows.Forms.TableLayoutPanel();
            this._lblCapEspacio = new System.Windows.Forms.Label();
            this._cmbEspacio = new System.Windows.Forms.ComboBox();
            this._lblCapEdif2 = new System.Windows.Forms.Label();
            this._lblEsEdificio = new System.Windows.Forms.Label();
            this._lblCapRes2 = new System.Windows.Forms.Label();
            this._lblEsResumen = new System.Windows.Forms.Label();
            this._grpDisp = new System.Windows.Forms.GroupBox();
            this._tlpDisp = new System.Windows.Forms.TableLayoutPanel();
            this._gridDisp = new System.Windows.Forms.DataGridView();
            this._barraDisp = new System.Windows.Forms.FlowLayoutPanel();
            this._btnAgregarDisp = new System.Windows.Forms.Button();
            this._btnEditarDisp = new System.Windows.Forms.Button();
            this._btnEliminarDisp = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this._gridZonas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._gridDisp)).BeginInit();
            this._tabs.SuspendLayout();
            this._tabEdificios.SuspendLayout();
            this._tlpTab1.SuspendLayout();
            this._grpEdificio.SuspendLayout();
            this._tlpEdificio.SuspendLayout();
            this._tlpCampos1.SuspendLayout();
            this._flpEdBotones.SuspendLayout();
            this._grpEspacios.SuspendLayout();
            this._tlpEspacios.SuspendLayout();
            this._barraZonas.SuspendLayout();
            this._tabDispositivos.SuspendLayout();
            this._tlpTab2.SuspendLayout();
            this._grpEspacioDet.SuspendLayout();
            this._tlpCampos2.SuspendLayout();
            this._grpDisp.SuspendLayout();
            this._tlpDisp.SuspendLayout();
            this._barraDisp.SuspendLayout();
            this.SuspendLayout();
            // _tabs
            this._tabs.Controls.Add(this._tabEdificios);
            this._tabs.Controls.Add(this._tabDispositivos);
            this._tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tabs.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this._tabs.ItemSize = new System.Drawing.Size(230, 34);
            this._tabs.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this._tabs.Name = "_tabs";
            // _tabEdificios
            this._tabEdificios.Controls.Add(this._tlpTab1);
            this._tabEdificios.BackColor = System.Drawing.Color.White;
            this._tabEdificios.Padding = new System.Windows.Forms.Padding(8);
            this._tabEdificios.Text = "1. Edificios y espacios";
            this._tabEdificios.Name = "_tabEdificios";
            // _tlpTab1
            this._tlpTab1.ColumnCount = 1;
            this._tlpTab1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpTab1.RowCount = 2;
            this._tlpTab1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this._tlpTab1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpTab1.Controls.Add(this._grpEdificio, 0, 0);
            this._tlpTab1.Controls.Add(this._grpEspacios, 0, 1);
            this._tlpTab1.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpTab1.Margin = new System.Windows.Forms.Padding(0);
            this._tlpTab1.Name = "_tlpTab1";
            // _grpEdificio
            this._grpEdificio.Controls.Add(this._tlpEdificio);
            this._grpEdificio.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grpEdificio.Margin = new System.Windows.Forms.Padding(6);
            this._grpEdificio.Padding = new System.Windows.Forms.Padding(10);
            this._grpEdificio.Text = "Detalle del edificio";
            this._grpEdificio.Name = "_grpEdificio";
            // _tlpEdificio
            this._tlpEdificio.ColumnCount = 2;
            this._tlpEdificio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpEdificio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 176F));
            this._tlpEdificio.RowCount = 1;
            this._tlpEdificio.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpEdificio.Controls.Add(this._tlpCampos1, 0, 0);
            this._tlpEdificio.Controls.Add(this._flpEdBotones, 1, 0);
            this._tlpEdificio.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpEdificio.Margin = new System.Windows.Forms.Padding(0);
            this._tlpEdificio.Name = "_tlpEdificio";
            // _tlpCampos1
            this._tlpCampos1.ColumnCount = 2;
            this._tlpCampos1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this._tlpCampos1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpCampos1.RowCount = 4;
            this._tlpCampos1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this._tlpCampos1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this._tlpCampos1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this._tlpCampos1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this._tlpCampos1.Controls.Add(this._lblCapEdificio, 0, 0);
            this._tlpCampos1.Controls.Add(this._cmbEdificio, 1, 0);
            this._tlpCampos1.Controls.Add(this._lblCapUbic, 0, 1);
            this._tlpCampos1.Controls.Add(this._lblEdUbicacion, 1, 1);
            this._tlpCampos1.Controls.Add(this._lblCapTipo, 0, 2);
            this._tlpCampos1.Controls.Add(this._lblEdTipo, 1, 2);
            this._tlpCampos1.Controls.Add(this._lblCapRes, 0, 3);
            this._tlpCampos1.Controls.Add(this._lblEdResumen, 1, 3);
            this._tlpCampos1.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpCampos1.Margin = new System.Windows.Forms.Padding(0);
            this._tlpCampos1.Name = "_tlpCampos1";
            // _lblCapEdificio
            this._lblCapEdificio.AutoSize = true;
            this._lblCapEdificio.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblCapEdificio.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._lblCapEdificio.Text = "Edificio:";
            this._lblCapEdificio.Name = "_lblCapEdificio";
            // _cmbEdificio
            this._cmbEdificio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbEdificio.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._cmbEdificio.Size = new System.Drawing.Size(340, 23);
            this._cmbEdificio.Name = "_cmbEdificio";
            // _lblCapUbic
            this._lblCapUbic.AutoSize = true;
            this._lblCapUbic.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblCapUbic.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._lblCapUbic.Text = "Ubicación:";
            this._lblCapUbic.Name = "_lblCapUbic";
            // _lblEdUbicacion
            this._lblEdUbicacion.AutoSize = true;
            this._lblEdUbicacion.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._lblEdUbicacion.Text = "—";
            this._lblEdUbicacion.Name = "_lblEdUbicacion";
            // _lblCapTipo
            this._lblCapTipo.AutoSize = true;
            this._lblCapTipo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblCapTipo.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._lblCapTipo.Text = "Tipo:";
            this._lblCapTipo.Name = "_lblCapTipo";
            // _lblEdTipo
            this._lblEdTipo.AutoSize = true;
            this._lblEdTipo.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._lblEdTipo.Text = "—";
            this._lblEdTipo.Name = "_lblEdTipo";
            // _lblCapRes
            this._lblCapRes.AutoSize = true;
            this._lblCapRes.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblCapRes.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._lblCapRes.Text = "Resumen:";
            this._lblCapRes.Name = "_lblCapRes";
            // _lblEdResumen
            this._lblEdResumen.AutoSize = true;
            this._lblEdResumen.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._lblEdResumen.Text = "—";
            this._lblEdResumen.Name = "_lblEdResumen";
            // _flpEdBotones
            this._flpEdBotones.Controls.Add(this._btnNuevoEdificio);
            this._flpEdBotones.Controls.Add(this._btnEditarEdificio);
            this._flpEdBotones.Controls.Add(this._btnEliminarEdificio);
            this._flpEdBotones.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flpEdBotones.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._flpEdBotones.WrapContents = false;
            this._flpEdBotones.Name = "_flpEdBotones";
            // _btnNuevoEdificio
            this._btnNuevoEdificio.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this._btnNuevoEdificio.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnNuevoEdificio.FlatAppearance.BorderSize = 0;
            this._btnNuevoEdificio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnNuevoEdificio.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnNuevoEdificio.ForeColor = System.Drawing.Color.White;
            this._btnNuevoEdificio.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnNuevoEdificio.Size = new System.Drawing.Size(160, 32);
            this._btnNuevoEdificio.Text = "Nuevo edificio";
            this._btnNuevoEdificio.UseVisualStyleBackColor = false;
            this._btnNuevoEdificio.Name = "_btnNuevoEdificio";
            // _btnEditarEdificio
            this._btnEditarEdificio.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
            this._btnEditarEdificio.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnEditarEdificio.FlatAppearance.BorderSize = 0;
            this._btnEditarEdificio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnEditarEdificio.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnEditarEdificio.ForeColor = System.Drawing.Color.White;
            this._btnEditarEdificio.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnEditarEdificio.Size = new System.Drawing.Size(160, 32);
            this._btnEditarEdificio.Text = "Editar edificio";
            this._btnEditarEdificio.UseVisualStyleBackColor = false;
            this._btnEditarEdificio.Name = "_btnEditarEdificio";
            // _btnEliminarEdificio
            this._btnEliminarEdificio.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this._btnEliminarEdificio.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnEliminarEdificio.FlatAppearance.BorderSize = 0;
            this._btnEliminarEdificio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnEliminarEdificio.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnEliminarEdificio.ForeColor = System.Drawing.Color.White;
            this._btnEliminarEdificio.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnEliminarEdificio.Size = new System.Drawing.Size(160, 32);
            this._btnEliminarEdificio.Text = "Eliminar edificio";
            this._btnEliminarEdificio.UseVisualStyleBackColor = false;
            this._btnEliminarEdificio.Name = "_btnEliminarEdificio";
            // _grpEspacios
            this._grpEspacios.Controls.Add(this._tlpEspacios);
            this._grpEspacios.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grpEspacios.Margin = new System.Windows.Forms.Padding(6);
            this._grpEspacios.Padding = new System.Windows.Forms.Padding(10);
            this._grpEspacios.Text = "Espacios de este edificio";
            this._grpEspacios.Name = "_grpEspacios";
            // _tlpEspacios
            this._tlpEspacios.ColumnCount = 1;
            this._tlpEspacios.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpEspacios.RowCount = 2;
            this._tlpEspacios.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpEspacios.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this._tlpEspacios.Controls.Add(this._gridZonas, 0, 0);
            this._tlpEspacios.Controls.Add(this._barraZonas, 0, 1);
            this._tlpEspacios.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpEspacios.Margin = new System.Windows.Forms.Padding(0);
            this._tlpEspacios.Name = "_tlpEspacios";
            // _gridZonas
            this._gridZonas.AllowUserToAddRows = false;
            this._gridZonas.AllowUserToDeleteRows = false;
            this._gridZonas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._gridZonas.BackgroundColor = System.Drawing.Color.White;
            this._gridZonas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._gridZonas.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridZonas.ReadOnly = true;
            this._gridZonas.RowHeadersVisible = false;
            this._gridZonas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._gridZonas.Name = "_gridZonas";
            // _barraZonas
            this._barraZonas.Controls.Add(this._btnAgregarZona);
            this._barraZonas.Controls.Add(this._btnEditarZona);
            this._barraZonas.Controls.Add(this._btnEliminarZona);
            this._barraZonas.BackColor = System.Drawing.Color.FromArgb(244, 247, 250);
            this._barraZonas.Dock = System.Windows.Forms.DockStyle.Fill;
            this._barraZonas.Padding = new System.Windows.Forms.Padding(4, 4, 4, 2);
            this._barraZonas.Name = "_barraZonas";
            // _btnAgregarZona
            this._btnAgregarZona.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this._btnAgregarZona.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnAgregarZona.FlatAppearance.BorderSize = 0;
            this._btnAgregarZona.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAgregarZona.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnAgregarZona.ForeColor = System.Drawing.Color.White;
            this._btnAgregarZona.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnAgregarZona.Size = new System.Drawing.Size(160, 32);
            this._btnAgregarZona.Text = "＋ Agregar espacio";
            this._btnAgregarZona.UseVisualStyleBackColor = false;
            this._btnAgregarZona.Name = "_btnAgregarZona";
            // _btnEditarZona
            this._btnEditarZona.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
            this._btnEditarZona.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnEditarZona.FlatAppearance.BorderSize = 0;
            this._btnEditarZona.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnEditarZona.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnEditarZona.ForeColor = System.Drawing.Color.White;
            this._btnEditarZona.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnEditarZona.Size = new System.Drawing.Size(140, 32);
            this._btnEditarZona.Text = "Editar espacio";
            this._btnEditarZona.UseVisualStyleBackColor = false;
            this._btnEditarZona.Name = "_btnEditarZona";
            // _btnEliminarZona
            this._btnEliminarZona.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this._btnEliminarZona.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnEliminarZona.FlatAppearance.BorderSize = 0;
            this._btnEliminarZona.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnEliminarZona.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnEliminarZona.ForeColor = System.Drawing.Color.White;
            this._btnEliminarZona.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnEliminarZona.Size = new System.Drawing.Size(150, 32);
            this._btnEliminarZona.Text = "Eliminar espacio";
            this._btnEliminarZona.UseVisualStyleBackColor = false;
            this._btnEliminarZona.Name = "_btnEliminarZona";
            // _tabDispositivos
            this._tabDispositivos.Controls.Add(this._tlpTab2);
            this._tabDispositivos.BackColor = System.Drawing.Color.White;
            this._tabDispositivos.Padding = new System.Windows.Forms.Padding(8);
            this._tabDispositivos.Text = "2. Dispositivos por espacio";
            this._tabDispositivos.Name = "_tabDispositivos";
            // _tlpTab2
            this._tlpTab2.ColumnCount = 1;
            this._tlpTab2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpTab2.RowCount = 2;
            this._tlpTab2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this._tlpTab2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpTab2.Controls.Add(this._grpEspacioDet, 0, 0);
            this._tlpTab2.Controls.Add(this._grpDisp, 0, 1);
            this._tlpTab2.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpTab2.Margin = new System.Windows.Forms.Padding(0);
            this._tlpTab2.Name = "_tlpTab2";
            // _grpEspacioDet
            this._grpEspacioDet.Controls.Add(this._tlpCampos2);
            this._grpEspacioDet.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grpEspacioDet.Margin = new System.Windows.Forms.Padding(6);
            this._grpEspacioDet.Padding = new System.Windows.Forms.Padding(10);
            this._grpEspacioDet.Text = "Detalle del espacio";
            this._grpEspacioDet.Name = "_grpEspacioDet";
            // _tlpCampos2
            this._tlpCampos2.ColumnCount = 2;
            this._tlpCampos2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this._tlpCampos2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpCampos2.RowCount = 3;
            this._tlpCampos2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this._tlpCampos2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this._tlpCampos2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this._tlpCampos2.Controls.Add(this._lblCapEspacio, 0, 0);
            this._tlpCampos2.Controls.Add(this._cmbEspacio, 1, 0);
            this._tlpCampos2.Controls.Add(this._lblCapEdif2, 0, 1);
            this._tlpCampos2.Controls.Add(this._lblEsEdificio, 1, 1);
            this._tlpCampos2.Controls.Add(this._lblCapRes2, 0, 2);
            this._tlpCampos2.Controls.Add(this._lblEsResumen, 1, 2);
            this._tlpCampos2.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpCampos2.Margin = new System.Windows.Forms.Padding(0);
            this._tlpCampos2.Name = "_tlpCampos2";
            // _lblCapEspacio
            this._lblCapEspacio.AutoSize = true;
            this._lblCapEspacio.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblCapEspacio.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._lblCapEspacio.Text = "Espacio:";
            this._lblCapEspacio.Name = "_lblCapEspacio";
            // _cmbEspacio
            this._cmbEspacio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbEspacio.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._cmbEspacio.Size = new System.Drawing.Size(420, 23);
            this._cmbEspacio.Name = "_cmbEspacio";
            // _lblCapEdif2
            this._lblCapEdif2.AutoSize = true;
            this._lblCapEdif2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblCapEdif2.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._lblCapEdif2.Text = "Edificio:";
            this._lblCapEdif2.Name = "_lblCapEdif2";
            // _lblEsEdificio
            this._lblEsEdificio.AutoSize = true;
            this._lblEsEdificio.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._lblEsEdificio.Text = "—";
            this._lblEsEdificio.Name = "_lblEsEdificio";
            // _lblCapRes2
            this._lblCapRes2.AutoSize = true;
            this._lblCapRes2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblCapRes2.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._lblCapRes2.Text = "Resumen:";
            this._lblCapRes2.Name = "_lblCapRes2";
            // _lblEsResumen
            this._lblEsResumen.AutoSize = true;
            this._lblEsResumen.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._lblEsResumen.Text = "—";
            this._lblEsResumen.Name = "_lblEsResumen";
            // _grpDisp
            this._grpDisp.Controls.Add(this._tlpDisp);
            this._grpDisp.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grpDisp.Margin = new System.Windows.Forms.Padding(6);
            this._grpDisp.Padding = new System.Windows.Forms.Padding(10);
            this._grpDisp.Text = "Dispositivos de este espacio";
            this._grpDisp.Name = "_grpDisp";
            // _tlpDisp
            this._tlpDisp.ColumnCount = 1;
            this._tlpDisp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpDisp.RowCount = 2;
            this._tlpDisp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpDisp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this._tlpDisp.Controls.Add(this._gridDisp, 0, 0);
            this._tlpDisp.Controls.Add(this._barraDisp, 0, 1);
            this._tlpDisp.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpDisp.Margin = new System.Windows.Forms.Padding(0);
            this._tlpDisp.Name = "_tlpDisp";
            // _gridDisp
            this._gridDisp.AllowUserToAddRows = false;
            this._gridDisp.AllowUserToDeleteRows = false;
            this._gridDisp.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._gridDisp.BackgroundColor = System.Drawing.Color.White;
            this._gridDisp.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._gridDisp.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridDisp.ReadOnly = true;
            this._gridDisp.RowHeadersVisible = false;
            this._gridDisp.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._gridDisp.Name = "_gridDisp";
            // _barraDisp
            this._barraDisp.Controls.Add(this._btnAgregarDisp);
            this._barraDisp.Controls.Add(this._btnEditarDisp);
            this._barraDisp.Controls.Add(this._btnEliminarDisp);
            this._barraDisp.BackColor = System.Drawing.Color.FromArgb(244, 247, 250);
            this._barraDisp.Dock = System.Windows.Forms.DockStyle.Fill;
            this._barraDisp.Padding = new System.Windows.Forms.Padding(4, 4, 4, 2);
            this._barraDisp.Name = "_barraDisp";
            // _btnAgregarDisp
            this._btnAgregarDisp.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this._btnAgregarDisp.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnAgregarDisp.FlatAppearance.BorderSize = 0;
            this._btnAgregarDisp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAgregarDisp.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnAgregarDisp.ForeColor = System.Drawing.Color.White;
            this._btnAgregarDisp.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnAgregarDisp.Size = new System.Drawing.Size(190, 32);
            this._btnAgregarDisp.Text = "＋ Agregar dispositivo";
            this._btnAgregarDisp.UseVisualStyleBackColor = false;
            this._btnAgregarDisp.Name = "_btnAgregarDisp";
            // _btnEditarDisp
            this._btnEditarDisp.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
            this._btnEditarDisp.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnEditarDisp.FlatAppearance.BorderSize = 0;
            this._btnEditarDisp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnEditarDisp.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnEditarDisp.ForeColor = System.Drawing.Color.White;
            this._btnEditarDisp.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnEditarDisp.Size = new System.Drawing.Size(160, 32);
            this._btnEditarDisp.Text = "Editar dispositivo";
            this._btnEditarDisp.UseVisualStyleBackColor = false;
            this._btnEditarDisp.Name = "_btnEditarDisp";
            // _btnEliminarDisp
            this._btnEliminarDisp.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this._btnEliminarDisp.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnEliminarDisp.FlatAppearance.BorderSize = 0;
            this._btnEliminarDisp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnEliminarDisp.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnEliminarDisp.ForeColor = System.Drawing.Color.White;
            this._btnEliminarDisp.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnEliminarDisp.Size = new System.Drawing.Size(170, 32);
            this._btnEliminarDisp.Text = "Eliminar dispositivo";
            this._btnEliminarDisp.UseVisualStyleBackColor = false;
            this._btnEliminarDisp.Name = "_btnEliminarDisp";
            // FrmEdificios
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1134, 661);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Registro de infraestructura";
            this.Controls.Add(this._tabs);
            this.Name = "FrmEdificios";
            ((System.ComponentModel.ISupportInitialize)(this._gridZonas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._gridDisp)).EndInit();
            this._barraDisp.ResumeLayout(false);
            this._tlpDisp.ResumeLayout(false);
            this._grpDisp.ResumeLayout(false);
            this._tlpCampos2.ResumeLayout(false);
            this._grpEspacioDet.ResumeLayout(false);
            this._tlpTab2.ResumeLayout(false);
            this._tabDispositivos.ResumeLayout(false);
            this._barraZonas.ResumeLayout(false);
            this._tlpEspacios.ResumeLayout(false);
            this._grpEspacios.ResumeLayout(false);
            this._flpEdBotones.ResumeLayout(false);
            this._tlpCampos1.ResumeLayout(false);
            this._tlpEdificio.ResumeLayout(false);
            this._grpEdificio.ResumeLayout(false);
            this._tlpTab1.ResumeLayout(false);
            this._tabEdificios.ResumeLayout(false);
            this._tabs.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl _tabs;
        private System.Windows.Forms.TabPage _tabEdificios;
        private System.Windows.Forms.TableLayoutPanel _tlpTab1;
        private System.Windows.Forms.GroupBox _grpEdificio;
        private System.Windows.Forms.TableLayoutPanel _tlpEdificio;
        private System.Windows.Forms.TableLayoutPanel _tlpCampos1;
        private System.Windows.Forms.Label _lblCapEdificio;
        private System.Windows.Forms.ComboBox _cmbEdificio;
        private System.Windows.Forms.Label _lblCapUbic;
        private System.Windows.Forms.Label _lblEdUbicacion;
        private System.Windows.Forms.Label _lblCapTipo;
        private System.Windows.Forms.Label _lblEdTipo;
        private System.Windows.Forms.Label _lblCapRes;
        private System.Windows.Forms.Label _lblEdResumen;
        private System.Windows.Forms.FlowLayoutPanel _flpEdBotones;
        private System.Windows.Forms.Button _btnNuevoEdificio;
        private System.Windows.Forms.Button _btnEditarEdificio;
        private System.Windows.Forms.Button _btnEliminarEdificio;
        private System.Windows.Forms.GroupBox _grpEspacios;
        private System.Windows.Forms.TableLayoutPanel _tlpEspacios;
        private System.Windows.Forms.DataGridView _gridZonas;
        private System.Windows.Forms.FlowLayoutPanel _barraZonas;
        private System.Windows.Forms.Button _btnAgregarZona;
        private System.Windows.Forms.Button _btnEditarZona;
        private System.Windows.Forms.Button _btnEliminarZona;
        private System.Windows.Forms.TabPage _tabDispositivos;
        private System.Windows.Forms.TableLayoutPanel _tlpTab2;
        private System.Windows.Forms.GroupBox _grpEspacioDet;
        private System.Windows.Forms.TableLayoutPanel _tlpCampos2;
        private System.Windows.Forms.Label _lblCapEspacio;
        private System.Windows.Forms.ComboBox _cmbEspacio;
        private System.Windows.Forms.Label _lblCapEdif2;
        private System.Windows.Forms.Label _lblEsEdificio;
        private System.Windows.Forms.Label _lblCapRes2;
        private System.Windows.Forms.Label _lblEsResumen;
        private System.Windows.Forms.GroupBox _grpDisp;
        private System.Windows.Forms.TableLayoutPanel _tlpDisp;
        private System.Windows.Forms.DataGridView _gridDisp;
        private System.Windows.Forms.FlowLayoutPanel _barraDisp;
        private System.Windows.Forms.Button _btnAgregarDisp;
        private System.Windows.Forms.Button _btnEditarDisp;
        private System.Windows.Forms.Button _btnEliminarDisp;
    }
}
