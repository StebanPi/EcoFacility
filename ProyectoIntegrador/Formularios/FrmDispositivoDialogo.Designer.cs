namespace ProyectoIntegrador.Formularios
{
    partial class FrmDispositivoDialogo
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
            _tlpDialogo = new TableLayoutPanel();
            _cap1 = new Label();
            _lblId = new Label();
            _cap2 = new Label();
            _txtNombre = new TextBox();
            _cap3 = new Label();
            _cmbTipo = new ComboBox();
            _cap4 = new Label();
            _cmbEstado = new ComboBox();
            _cap5 = new Label();
            _numWatts = new NumericUpDown();
            _flpBotones = new FlowLayoutPanel();
            _btnGuardar = new Button();
            _btnCancelar = new Button();
            _tlpDialogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_numWatts).BeginInit();
            _flpBotones.SuspendLayout();
            SuspendLayout();
            // 
            // _tlpDialogo
            // 
            _tlpDialogo.ColumnCount = 2;
            _tlpDialogo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 137F));
            _tlpDialogo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tlpDialogo.Controls.Add(_cap1, 0, 0);
            _tlpDialogo.Controls.Add(_lblId, 1, 0);
            _tlpDialogo.Controls.Add(_cap2, 0, 1);
            _tlpDialogo.Controls.Add(_txtNombre, 1, 1);
            _tlpDialogo.Controls.Add(_cap3, 0, 2);
            _tlpDialogo.Controls.Add(_cmbTipo, 1, 2);
            _tlpDialogo.Controls.Add(_cap4, 0, 3);
            _tlpDialogo.Controls.Add(_cmbEstado, 1, 3);
            _tlpDialogo.Controls.Add(_cap5, 0, 4);
            _tlpDialogo.Controls.Add(_numWatts, 1, 4);
            _tlpDialogo.Controls.Add(_flpBotones, 0, 5);
            _tlpDialogo.Dock = DockStyle.Fill;
            _tlpDialogo.Location = new Point(0, 0);
            _tlpDialogo.Margin = new Padding(0);
            _tlpDialogo.Name = "_tlpDialogo";
            _tlpDialogo.Padding = new Padding(18, 16, 18, 11);
            _tlpDialogo.RowCount = 6;
            _tlpDialogo.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
            _tlpDialogo.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
            _tlpDialogo.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
            _tlpDialogo.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
            _tlpDialogo.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
            _tlpDialogo.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            _tlpDialogo.Size = new Size(503, 453);
            _tlpDialogo.TabIndex = 0;
            // 
            // _cap1
            // 
            _cap1.AutoSize = true;
            _cap1.Location = new Point(21, 31);
            _cap1.Margin = new Padding(3, 15, 3, 4);
            _cap1.Name = "_cap1";
            _cap1.Size = new Size(61, 20);
            _cap1.TabIndex = 0;
            _cap1.Text = "Código:";
            // 
            // _lblId
            // 
            _lblId.AutoSize = true;
            _lblId.Location = new Point(158, 31);
            _lblId.Margin = new Padding(3, 15, 3, 4);
            _lblId.Name = "_lblId";
            _lblId.Size = new Size(24, 20);
            _lblId.TabIndex = 1;
            _lblId.Text = "—";
            // 
            // _cap2
            // 
            _cap2.AutoSize = true;
            _cap2.Location = new Point(21, 84);
            _cap2.Margin = new Padding(3, 15, 3, 4);
            _cap2.Name = "_cap2";
            _cap2.Size = new Size(67, 20);
            _cap2.TabIndex = 2;
            _cap2.Text = "Nombre:";
            // 
            // _txtNombre
            // 
            _txtNombre.Dock = DockStyle.Fill;
            _txtNombre.Location = new Point(158, 80);
            _txtNombre.Margin = new Padding(3, 11, 3, 4);
            _txtNombre.Name = "_txtNombre";
            _txtNombre.Size = new Size(324, 27);
            _txtNombre.TabIndex = 3;
            // 
            // _cap3
            // 
            _cap3.AutoSize = true;
            _cap3.Location = new Point(21, 137);
            _cap3.Margin = new Padding(3, 15, 3, 4);
            _cap3.Name = "_cap3";
            _cap3.Size = new Size(42, 20);
            _cap3.TabIndex = 4;
            _cap3.Text = "Tipo:";
            // 
            // _cmbTipo
            // 
            _cmbTipo.Dock = DockStyle.Fill;
            _cmbTipo.Items.AddRange(new object[] { "Equipos", "Climatización", "Iluminación", "Audiovisual", "Energía" });
            _cmbTipo.Location = new Point(158, 133);
            _cmbTipo.Margin = new Padding(3, 11, 3, 4);
            _cmbTipo.Name = "_cmbTipo";
            _cmbTipo.Size = new Size(324, 28);
            _cmbTipo.TabIndex = 5;
            // 
            // _cap4
            // 
            _cap4.AutoSize = true;
            _cap4.Location = new Point(21, 190);
            _cap4.Margin = new Padding(3, 15, 3, 4);
            _cap4.Name = "_cap4";
            _cap4.Size = new Size(57, 20);
            _cap4.TabIndex = 6;
            _cap4.Text = "Estado:";
            // 
            // _cmbEstado
            // 
            _cmbEstado.Dock = DockStyle.Fill;
            _cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbEstado.Items.AddRange(new object[] { "Encendido", "Apagado" });
            _cmbEstado.Location = new Point(158, 186);
            _cmbEstado.Margin = new Padding(3, 11, 3, 4);
            _cmbEstado.Name = "_cmbEstado";
            _cmbEstado.Size = new Size(324, 28);
            _cmbEstado.TabIndex = 7;
            // 
            // _cap5
            // 
            _cap5.AutoSize = true;
            _cap5.Location = new Point(21, 243);
            _cap5.Margin = new Padding(3, 15, 3, 4);
            _cap5.Name = "_cap5";
            _cap5.Size = new Size(102, 20);
            _cap5.TabIndex = 8;
            _cap5.Text = "Consumo (W):";
            // 
            // _numWatts
            // 
            _numWatts.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            _numWatts.Location = new Point(158, 239);
            _numWatts.Margin = new Padding(3, 11, 3, 4);
            _numWatts.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            _numWatts.Name = "_numWatts";
            _numWatts.Size = new Size(137, 27);
            _numWatts.TabIndex = 9;
            _numWatts.Value = new decimal(new int[] { 500, 0, 0, 0 });
            // 
            // _flpBotones
            // 
            _tlpDialogo.SetColumnSpan(_flpBotones, 2);
            _flpBotones.Controls.Add(_btnGuardar);
            _flpBotones.Controls.Add(_btnCancelar);
            _flpBotones.Dock = DockStyle.Fill;
            _flpBotones.FlowDirection = FlowDirection.RightToLeft;
            _flpBotones.Location = new Point(21, 285);
            _flpBotones.Margin = new Padding(3, 4, 3, 4);
            _flpBotones.Name = "_flpBotones";
            _flpBotones.Size = new Size(461, 153);
            _flpBotones.TabIndex = 10;
            // 
            // _btnGuardar
            // 
            _btnGuardar.BackColor = Color.FromArgb(40, 167, 69);
            _btnGuardar.Cursor = Cursors.Hand;
            _btnGuardar.FlatAppearance.BorderSize = 0;
            _btnGuardar.FlatStyle = FlatStyle.Flat;
            _btnGuardar.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            _btnGuardar.ForeColor = Color.White;
            _btnGuardar.Location = new Point(332, 5);
            _btnGuardar.Margin = new Padding(3, 5, 3, 5);
            _btnGuardar.Name = "_btnGuardar";
            _btnGuardar.Size = new Size(126, 43);
            _btnGuardar.TabIndex = 0;
            _btnGuardar.Text = "Guardar";
            _btnGuardar.UseVisualStyleBackColor = false;
            // 
            // _btnCancelar
            // 
            _btnCancelar.BackColor = Color.FromArgb(108, 117, 125);
            _btnCancelar.Cursor = Cursors.Hand;
            _btnCancelar.DialogResult = DialogResult.Cancel;
            _btnCancelar.FlatAppearance.BorderSize = 0;
            _btnCancelar.FlatStyle = FlatStyle.Flat;
            _btnCancelar.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            _btnCancelar.ForeColor = Color.White;
            _btnCancelar.Location = new Point(200, 5);
            _btnCancelar.Margin = new Padding(3, 5, 3, 5);
            _btnCancelar.Name = "_btnCancelar";
            _btnCancelar.Size = new Size(126, 43);
            _btnCancelar.TabIndex = 1;
            _btnCancelar.Text = "Cancelar";
            _btnCancelar.UseVisualStyleBackColor = false;
            // 
            // FrmDispositivoDialogo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(503, 453);
            Controls.Add(_tlpDialogo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmDispositivoDialogo";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Dispositivo";
            _tlpDialogo.ResumeLayout(false);
            _tlpDialogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)_numWatts).EndInit();
            _flpBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _tlpDialogo;
        private System.Windows.Forms.Label _cap1;
        private System.Windows.Forms.Label _lblId;
        private System.Windows.Forms.Label _cap2;
        private System.Windows.Forms.TextBox _txtNombre;
        private System.Windows.Forms.Label _cap3;
        private System.Windows.Forms.ComboBox _cmbTipo;
        private System.Windows.Forms.Label _cap4;
        private System.Windows.Forms.ComboBox _cmbEstado;
        private System.Windows.Forms.Label _cap5;
        private System.Windows.Forms.NumericUpDown _numWatts;
        private System.Windows.Forms.FlowLayoutPanel _flpBotones;
        private System.Windows.Forms.Button _btnGuardar;
        private System.Windows.Forms.Button _btnCancelar;
    }
}
