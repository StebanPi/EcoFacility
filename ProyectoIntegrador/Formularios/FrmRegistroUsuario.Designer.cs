namespace ProyectoIntegrador.Formularios
{
    partial class FrmRegistroUsuario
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
            this._lblCab = new System.Windows.Forms.Panel();
            this._lblTitulo = new System.Windows.Forms.Label();
            this._lblSub = new System.Windows.Forms.Label();
            this._tlpCampos = new System.Windows.Forms.TableLayoutPanel();
            this._cap1 = new System.Windows.Forms.Label();
            this._txtUsuario = new System.Windows.Forms.TextBox();
            this._cap2 = new System.Windows.Forms.Label();
            this._txtNombre = new System.Windows.Forms.TextBox();
            this._cap3 = new System.Windows.Forms.Label();
            this._txtContrasena = new System.Windows.Forms.TextBox();
            this._cap4 = new System.Windows.Forms.Label();
            this._txtConfirmar = new System.Windows.Forms.TextBox();
            this._lblInfo = new System.Windows.Forms.Label();
            this._flpBotones = new System.Windows.Forms.FlowLayoutPanel();
            this._btnCrear = new System.Windows.Forms.Button();
            this._btnCancelar = new System.Windows.Forms.Button();
            this._tlpRaiz.SuspendLayout();
            this._lblCab.SuspendLayout();
            this._tlpCampos.SuspendLayout();
            this._flpBotones.SuspendLayout();
            this.SuspendLayout();
            // _tlpRaiz
            this._tlpRaiz.ColumnCount = 1;
            this._tlpRaiz.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpRaiz.RowCount = 2;
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpRaiz.Controls.Add(this._lblCab, 0, 0);
            this._tlpRaiz.Controls.Add(this._tlpCampos, 0, 1);
            this._tlpRaiz.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpRaiz.Margin = new System.Windows.Forms.Padding(0);
            this._tlpRaiz.Name = "_tlpRaiz";
            // _lblCab
            this._lblCab.Controls.Add(this._lblTitulo);
            this._lblCab.Controls.Add(this._lblSub);
            this._lblCab.BackColor = System.Drawing.Color.FromArgb(24, 76, 120);
            this._lblCab.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblCab.Margin = new System.Windows.Forms.Padding(0);
            this._lblCab.Name = "_lblCab";
            // _lblTitulo
            this._lblTitulo.AutoSize = true;
            this._lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this._lblTitulo.ForeColor = System.Drawing.Color.White;
            this._lblTitulo.Location = new System.Drawing.Point(22, 14);
            this._lblTitulo.Text = "Crear cuenta";
            this._lblTitulo.Name = "_lblTitulo";
            // _lblSub
            this._lblSub.AutoSize = true;
            this._lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblSub.ForeColor = System.Drawing.Color.FromArgb(220, 235, 245);
            this._lblSub.Location = new System.Drawing.Point(24, 56);
            this._lblSub.Text = "Regístrese para usar EcoFacility";
            this._lblSub.Name = "_lblSub";
            // _tlpCampos
            this._tlpCampos.ColumnCount = 2;
            this._tlpCampos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this._tlpCampos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpCampos.RowCount = 6;
            this._tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this._tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this._tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this._tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this._tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this._tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this._tlpCampos.Controls.Add(this._cap1, 0, 0);
            this._tlpCampos.Controls.Add(this._txtUsuario, 1, 0);
            this._tlpCampos.Controls.Add(this._cap2, 0, 1);
            this._tlpCampos.Controls.Add(this._txtNombre, 1, 1);
            this._tlpCampos.Controls.Add(this._cap3, 0, 2);
            this._tlpCampos.Controls.Add(this._txtContrasena, 1, 2);
            this._tlpCampos.Controls.Add(this._cap4, 0, 3);
            this._tlpCampos.Controls.Add(this._txtConfirmar, 1, 3);
            this._tlpCampos.Controls.Add(this._lblInfo, 0, 4);
            this._tlpCampos.SetColumnSpan(this._lblInfo, 2);
            this._tlpCampos.Controls.Add(this._flpBotones, 0, 5);
            this._tlpCampos.SetColumnSpan(this._flpBotones, 2);
            this._tlpCampos.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpCampos.Margin = new System.Windows.Forms.Padding(0);
            this._tlpCampos.Padding = new System.Windows.Forms.Padding(24, 14, 24, 8);
            this._tlpCampos.Name = "_tlpCampos";
            // _cap1
            this._cap1.AutoSize = true;
            this._cap1.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._cap1.Text = "Usuario:";
            this._cap1.Name = "_cap1";
            // _txtUsuario
            this._txtUsuario.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtUsuario.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._txtUsuario.Name = "_txtUsuario";
            // _cap2
            this._cap2.AutoSize = true;
            this._cap2.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._cap2.Text = "Nombre completo:";
            this._cap2.Name = "_cap2";
            // _txtNombre
            this._txtNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtNombre.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._txtNombre.Name = "_txtNombre";
            // _cap3
            this._cap3.AutoSize = true;
            this._cap3.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._cap3.Text = "Contraseña:";
            this._cap3.Name = "_cap3";
            // _txtContrasena
            this._txtContrasena.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtContrasena.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._txtContrasena.UseSystemPasswordChar = true;
            this._txtContrasena.Name = "_txtContrasena";
            // _cap4
            this._cap4.AutoSize = true;
            this._cap4.Margin = new System.Windows.Forms.Padding(3, 11, 3, 3);
            this._cap4.Text = "Confirmar contraseña:";
            this._cap4.Name = "_cap4";
            // _txtConfirmar
            this._txtConfirmar.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtConfirmar.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._txtConfirmar.UseSystemPasswordChar = true;
            this._txtConfirmar.Name = "_txtConfirmar";
            // _lblInfo
            this._lblInfo.AutoSize = true;
            this._lblInfo.ForeColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this._lblInfo.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this._lblInfo.Text = "";
            this._lblInfo.Name = "_lblInfo";
            // _flpBotones
            this._flpBotones.Controls.Add(this._btnCrear);
            this._flpBotones.Controls.Add(this._btnCancelar);
            this._flpBotones.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flpBotones.Name = "_flpBotones";
            // _btnCrear
            this._btnCrear.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this._btnCrear.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCrear.FlatAppearance.BorderSize = 0;
            this._btnCrear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCrear.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnCrear.ForeColor = System.Drawing.Color.White;
            this._btnCrear.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnCrear.Size = new System.Drawing.Size(140, 32);
            this._btnCrear.Text = "Crear cuenta";
            this._btnCrear.UseVisualStyleBackColor = false;
            this._btnCrear.Name = "_btnCrear";
            // _btnCancelar
            this._btnCancelar.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this._btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCancelar.FlatAppearance.BorderSize = 0;
            this._btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCancelar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnCancelar.ForeColor = System.Drawing.Color.White;
            this._btnCancelar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnCancelar.Size = new System.Drawing.Size(110, 32);
            this._btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._btnCancelar.Text = "Cancelar";
            this._btnCancelar.UseVisualStyleBackColor = false;
            this._btnCancelar.Name = "_btnCancelar";
            // FrmRegistroUsuario
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(460, 470);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "EcoFacility - Registro";
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Controls.Add(this._tlpRaiz);
            this.Name = "FrmRegistroUsuario";
            this._flpBotones.ResumeLayout(false);
            this._tlpCampos.ResumeLayout(false);
            this._lblCab.ResumeLayout(false);
            this._tlpRaiz.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _tlpRaiz;
        private System.Windows.Forms.Panel _lblCab;
        private System.Windows.Forms.Label _lblTitulo;
        private System.Windows.Forms.Label _lblSub;
        private System.Windows.Forms.TableLayoutPanel _tlpCampos;
        private System.Windows.Forms.Label _cap1;
        private System.Windows.Forms.TextBox _txtUsuario;
        private System.Windows.Forms.Label _cap2;
        private System.Windows.Forms.TextBox _txtNombre;
        private System.Windows.Forms.Label _cap3;
        private System.Windows.Forms.TextBox _txtContrasena;
        private System.Windows.Forms.Label _cap4;
        private System.Windows.Forms.TextBox _txtConfirmar;
        private System.Windows.Forms.Label _lblInfo;
        private System.Windows.Forms.FlowLayoutPanel _flpBotones;
        private System.Windows.Forms.Button _btnCrear;
        private System.Windows.Forms.Button _btnCancelar;
    }
}
