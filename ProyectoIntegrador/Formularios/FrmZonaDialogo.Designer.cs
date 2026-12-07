namespace ProyectoIntegrador.Formularios
{
    partial class FrmZonaDialogo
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
            this._tlpDialogo = new System.Windows.Forms.TableLayoutPanel();
            this._cap1 = new System.Windows.Forms.Label();
            this._lblId = new System.Windows.Forms.Label();
            this._cap2 = new System.Windows.Forms.Label();
            this._txtNombre = new System.Windows.Forms.TextBox();
            this._cap3 = new System.Windows.Forms.Label();
            this._cmbTipo = new System.Windows.Forms.ComboBox();
            this._cap4 = new System.Windows.Forms.Label();
            this._numCapacidad = new System.Windows.Forms.NumericUpDown();
            this._flpBotones = new System.Windows.Forms.FlowLayoutPanel();
            this._btnGuardar = new System.Windows.Forms.Button();
            this._btnCancelar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this._numCapacidad)).BeginInit();
            this._tlpDialogo.SuspendLayout();
            this._flpBotones.SuspendLayout();
            this.SuspendLayout();
            // _tlpDialogo
            this._tlpDialogo.ColumnCount = 2;
            this._tlpDialogo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this._tlpDialogo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpDialogo.RowCount = 5;
            this._tlpDialogo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this._tlpDialogo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this._tlpDialogo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this._tlpDialogo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this._tlpDialogo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this._tlpDialogo.Controls.Add(this._cap1, 0, 0);
            this._tlpDialogo.Controls.Add(this._lblId, 1, 0);
            this._tlpDialogo.Controls.Add(this._cap2, 0, 1);
            this._tlpDialogo.Controls.Add(this._txtNombre, 1, 1);
            this._tlpDialogo.Controls.Add(this._cap3, 0, 2);
            this._tlpDialogo.Controls.Add(this._cmbTipo, 1, 2);
            this._tlpDialogo.Controls.Add(this._cap4, 0, 3);
            this._tlpDialogo.Controls.Add(this._numCapacidad, 1, 3);
            this._tlpDialogo.Controls.Add(this._flpBotones, 0, 4);
            this._tlpDialogo.SetColumnSpan(this._flpBotones, 2);
            this._tlpDialogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpDialogo.Margin = new System.Windows.Forms.Padding(0);
            this._tlpDialogo.Padding = new System.Windows.Forms.Padding(16, 12, 16, 8);
            this._tlpDialogo.Name = "_tlpDialogo";
            // _cap1
            this._cap1.AutoSize = true;
            this._cap1.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._cap1.Text = "Código:";
            this._cap1.Name = "_cap1";
            // _lblId
            this._lblId.AutoSize = true;
            this._lblId.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._lblId.Text = "—";
            this._lblId.Name = "_lblId";
            // _cap2
            this._cap2.AutoSize = true;
            this._cap2.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._cap2.Text = "Nombre:";
            this._cap2.Name = "_cap2";
            // _txtNombre
            this._txtNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtNombre.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._txtNombre.Name = "_txtNombre";
            // _cap3
            this._cap3.AutoSize = true;
            this._cap3.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._cap3.Text = "Tipo:";
            this._cap3.Name = "_cap3";
            // _cmbTipo
            this._cmbTipo.Items.AddRange(new object[] { "Laboratorio de Cómputo", "Aula", "Sala de servidores", "Sala de estudio", "Oficina" });
            this._cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this._cmbTipo.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._cmbTipo.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cmbTipo.SelectedIndex = 0;
            this._cmbTipo.Name = "_cmbTipo";
            // _cap4
            this._cap4.AutoSize = true;
            this._cap4.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._cap4.Text = "Capacidad (personas):";
            this._cap4.Name = "_cap4";
            // _numCapacidad
            this._numCapacidad.DecimalPlaces = 0;
            this._numCapacidad.Increment = new decimal(new int[] {1, 0, 0, 0});
            this._numCapacidad.Maximum = new decimal(new int[] {500, 0, 0, 0});
            this._numCapacidad.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this._numCapacidad.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._numCapacidad.Size = new System.Drawing.Size(100, 23);
            this._numCapacidad.Value = new decimal(new int[] {30, 0, 0, 0});
            this._numCapacidad.Name = "_numCapacidad";
            // _flpBotones
            this._flpBotones.Controls.Add(this._btnGuardar);
            this._flpBotones.Controls.Add(this._btnCancelar);
            this._flpBotones.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flpBotones.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this._flpBotones.Name = "_flpBotones";
            // _btnGuardar
            this._btnGuardar.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this._btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnGuardar.FlatAppearance.BorderSize = 0;
            this._btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnGuardar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnGuardar.ForeColor = System.Drawing.Color.White;
            this._btnGuardar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnGuardar.Size = new System.Drawing.Size(110, 32);
            this._btnGuardar.Text = "Guardar";
            this._btnGuardar.UseVisualStyleBackColor = false;
            this._btnGuardar.Name = "_btnGuardar";
            // _btnCancelar
            this._btnCancelar.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this._btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCancelar.FlatAppearance.BorderSize = 0;
            this._btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCancelar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnCancelar.ForeColor = System.Drawing.Color.White;
            this._btnCancelar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnCancelar.Size = new System.Drawing.Size(110, 32);
            this._btnCancelar.Text = "Cancelar";
            this._btnCancelar.UseVisualStyleBackColor = false;
            this._btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._btnCancelar.Name = "_btnCancelar";
            // FrmZonaDialogo
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(440, 300);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Espacio";
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Controls.Add(this._tlpDialogo);
            this.Name = "FrmZonaDialogo";
            ((System.ComponentModel.ISupportInitialize)(this._numCapacidad)).EndInit();
            this._flpBotones.ResumeLayout(false);
            this._tlpDialogo.ResumeLayout(false);
            this.ResumeLayout(false);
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
        private System.Windows.Forms.NumericUpDown _numCapacidad;
        private System.Windows.Forms.FlowLayoutPanel _flpBotones;
        private System.Windows.Forms.Button _btnGuardar;
        private System.Windows.Forms.Button _btnCancelar;
    }
}
