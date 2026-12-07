namespace ProyectoIntegrador.Formularios
{
    partial class FrmLogin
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
            this._txtContrasena = new System.Windows.Forms.TextBox();
            this._lblError = new System.Windows.Forms.Label();
            this._flpBotones = new System.Windows.Forms.FlowLayoutPanel();
            this._btnIngresar = new System.Windows.Forms.Button();
            this._btnSalir = new System.Windows.Forms.Button();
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
            this._lblTitulo.Text = "EcoFacility";
            this._lblTitulo.Name = "_lblTitulo";
            // _lblSub
            this._lblSub.AutoSize = true;
            this._lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblSub.ForeColor = System.Drawing.Color.FromArgb(220, 235, 245);
            this._lblSub.Location = new System.Drawing.Point(24, 56);
            this._lblSub.Text = "Inicie sesión para continuar";
            this._lblSub.Name = "_lblSub";
            // _tlpCampos
            this._tlpCampos.ColumnCount = 2;
            this._tlpCampos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this._tlpCampos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpCampos.RowCount = 4;
            this._tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this._tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this._tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this._tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this._tlpCampos.Controls.Add(this._cap1, 0, 0);
            this._tlpCampos.Controls.Add(this._txtUsuario, 1, 0);
            this._tlpCampos.Controls.Add(this._cap2, 0, 1);
            this._tlpCampos.Controls.Add(this._txtContrasena, 1, 1);
            this._tlpCampos.Controls.Add(this._lblError, 0, 2);
            this._tlpCampos.SetColumnSpan(this._lblError, 2);
            this._tlpCampos.Controls.Add(this._flpBotones, 0, 3);
            this._tlpCampos.SetColumnSpan(this._flpBotones, 2);
            this._tlpCampos.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpCampos.Margin = new System.Windows.Forms.Padding(0);
            this._tlpCampos.Padding = new System.Windows.Forms.Padding(24, 16, 24, 8);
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
            this._cap2.Text = "Contraseña:";
            this._cap2.Name = "_cap2";
            // _txtContrasena
            this._txtContrasena.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtContrasena.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._txtContrasena.UseSystemPasswordChar = true;
            this._txtContrasena.Name = "_txtContrasena";
            // _lblError
            this._lblError.AutoSize = true;
            this._lblError.ForeColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this._lblError.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this._lblError.Text = "";
            this._lblError.Name = "_lblError";
            // _flpBotones
            this._flpBotones.Controls.Add(this._btnIngresar);
            this._flpBotones.Controls.Add(this._btnSalir);
            this._flpBotones.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flpBotones.Name = "_flpBotones";
            // _btnIngresar
            this._btnIngresar.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this._btnIngresar.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnIngresar.FlatAppearance.BorderSize = 0;
            this._btnIngresar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnIngresar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnIngresar.ForeColor = System.Drawing.Color.White;
            this._btnIngresar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnIngresar.Size = new System.Drawing.Size(110, 32);
            this._btnIngresar.Text = "Ingresar";
            this._btnIngresar.UseVisualStyleBackColor = false;
            this._btnIngresar.Name = "_btnIngresar";
            // _btnSalir
            this._btnSalir.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this._btnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnSalir.FlatAppearance.BorderSize = 0;
            this._btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSalir.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnSalir.ForeColor = System.Drawing.Color.White;
            this._btnSalir.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnSalir.Size = new System.Drawing.Size(90, 32);
            this._btnSalir.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._btnSalir.Text = "Salir";
            this._btnSalir.UseVisualStyleBackColor = false;
            this._btnSalir.Name = "_btnSalir";
            // FrmLogin
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 380);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EcoFacility - Iniciar sesión";
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Controls.Add(this._tlpRaiz);
            this.Name = "FrmLogin";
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
        private System.Windows.Forms.TextBox _txtContrasena;
        private System.Windows.Forms.Label _lblError;
        private System.Windows.Forms.FlowLayoutPanel _flpBotones;
        private System.Windows.Forms.Button _btnIngresar;
        private System.Windows.Forms.Button _btnSalir;
    }
}
