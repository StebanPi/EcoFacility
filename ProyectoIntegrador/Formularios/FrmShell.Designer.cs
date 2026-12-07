namespace ProyectoIntegrador.Formularios
{
    partial class FrmShell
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
            tlpRaiz = new TableLayoutPanel();
            pnlLateral = new Panel();
            tlpLateral = new TableLayoutPanel();
            pnlMarca = new Panel();
            lblMarca = new Label();
            lblSubMarca = new Label();
            lblUsuario = new Label();
            flpMenu = new FlowLayoutPanel();
            btnDashboard = new Button();
            btnRegistro = new Button();
            btnConfig = new Button();
            btnLecturas = new Button();
            btnAlertas = new Button();
            btnHistoricos = new Button();
            btnModelo = new Button();
            btnDemo = new Button();
            btnCerrarSesion = new Button();
            btnSalir = new Button();
            pnlContenido = new Panel();
            tlpRaiz.SuspendLayout();
            pnlLateral.SuspendLayout();
            tlpLateral.SuspendLayout();
            pnlMarca.SuspendLayout();
            flpMenu.SuspendLayout();
            SuspendLayout();
            // 
            // tlpRaiz
            // 
            tlpRaiz.ColumnCount = 2;
            tlpRaiz.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 263F));
            tlpRaiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRaiz.Controls.Add(pnlLateral, 0, 0);
            tlpRaiz.Controls.Add(pnlContenido, 1, 0);
            tlpRaiz.Dock = DockStyle.Fill;
            tlpRaiz.Location = new Point(0, 0);
            tlpRaiz.Margin = new Padding(0);
            tlpRaiz.Name = "tlpRaiz";
            tlpRaiz.RowCount = 1;
            tlpRaiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRaiz.Size = new Size(1371, 960);
            tlpRaiz.TabIndex = 0;
            // 
            // pnlLateral
            // 
            pnlLateral.BackColor = Color.FromArgb(24, 76, 120);
            pnlLateral.Controls.Add(tlpLateral);
            pnlLateral.Dock = DockStyle.Fill;
            pnlLateral.Location = new Point(0, 0);
            pnlLateral.Margin = new Padding(0);
            pnlLateral.Name = "pnlLateral";
            pnlLateral.Size = new Size(263, 960);
            pnlLateral.TabIndex = 0;
            // 
            // tlpLateral
            // 
            tlpLateral.ColumnCount = 1;
            tlpLateral.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLateral.Controls.Add(pnlMarca, 0, 0);
            tlpLateral.Controls.Add(flpMenu, 0, 1);
            tlpLateral.Dock = DockStyle.Fill;
            tlpLateral.Location = new Point(0, 0);
            tlpLateral.Margin = new Padding(0);
            tlpLateral.Name = "tlpLateral";
            tlpLateral.RowCount = 2;
            tlpLateral.RowStyles.Add(new RowStyle(SizeType.Absolute, 133F));
            tlpLateral.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLateral.Size = new Size(263, 960);
            tlpLateral.TabIndex = 0;
            // 
            // pnlMarca
            // 
            pnlMarca.BackColor = Color.FromArgb(24, 76, 120);
            pnlMarca.Controls.Add(lblMarca);
            pnlMarca.Controls.Add(lblSubMarca);
            pnlMarca.Controls.Add(lblUsuario);
            pnlMarca.Dock = DockStyle.Fill;
            pnlMarca.Location = new Point(0, 0);
            pnlMarca.Margin = new Padding(0);
            pnlMarca.Name = "pnlMarca";
            pnlMarca.Size = new Size(263, 133);
            pnlMarca.TabIndex = 0;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            lblMarca.ForeColor = Color.White;
            lblMarca.Location = new Point(21, 19);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(145, 37);
            lblMarca.TabIndex = 0;
            lblMarca.Text = "EcoFacility";
            // 
            // lblSubMarca
            // 
            lblSubMarca.AutoSize = true;
            lblSubMarca.Font = new Font("Segoe UI", 8.5F);
            lblSubMarca.ForeColor = Color.FromArgb(200, 220, 235);
            lblSubMarca.Location = new Point(23, 61);
            lblSubMarca.Name = "lblSubMarca";
            lblSubMarca.Size = new Size(133, 20);
            lblSubMarca.TabIndex = 1;
            lblSubMarca.Text = "Gestión energética";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblUsuario.ForeColor = Color.White;
            lblUsuario.Location = new Point(23, 96);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(0, 20);
            lblUsuario.TabIndex = 2;
            // 
            // flpMenu
            // 
            flpMenu.BackColor = Color.FromArgb(24, 76, 120);
            flpMenu.Controls.Add(btnDashboard);
            flpMenu.Controls.Add(btnRegistro);
            flpMenu.Controls.Add(btnConfig);
            flpMenu.Controls.Add(btnLecturas);
            flpMenu.Controls.Add(btnAlertas);
            flpMenu.Controls.Add(btnHistoricos);
            flpMenu.Controls.Add(btnModelo);
            flpMenu.Controls.Add(btnDemo);
            flpMenu.Controls.Add(btnCerrarSesion);
            flpMenu.Controls.Add(btnSalir);
            flpMenu.Dock = DockStyle.Fill;
            flpMenu.FlowDirection = FlowDirection.TopDown;
            flpMenu.Location = new Point(0, 133);
            flpMenu.Margin = new Padding(0);
            flpMenu.Name = "flpMenu";
            flpMenu.Size = new Size(263, 827);
            flpMenu.TabIndex = 1;
            flpMenu.WrapContents = false;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(24, 76, 120);
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 95, 145);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10.5F);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(0, 0);
            btnDashboard.Margin = new Padding(0);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(18, 0, 0, 0);
            btnDashboard.Size = new Size(263, 61);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "📊  Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // btnRegistro
            // 
            btnRegistro.BackColor = Color.FromArgb(24, 76, 120);
            btnRegistro.Cursor = Cursors.Hand;
            btnRegistro.FlatAppearance.BorderSize = 0;
            btnRegistro.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 95, 145);
            btnRegistro.FlatStyle = FlatStyle.Flat;
            btnRegistro.Font = new Font("Segoe UI", 10.5F);
            btnRegistro.ForeColor = Color.White;
            btnRegistro.Location = new Point(0, 61);
            btnRegistro.Margin = new Padding(0);
            btnRegistro.Name = "btnRegistro";
            btnRegistro.Padding = new Padding(18, 0, 0, 0);
            btnRegistro.Size = new Size(263, 61);
            btnRegistro.TabIndex = 1;
            btnRegistro.Text = "🏢  Registro";
            btnRegistro.TextAlign = ContentAlignment.MiddleLeft;
            btnRegistro.UseVisualStyleBackColor = false;
            // 
            // btnConfig
            // 
            btnConfig.BackColor = Color.FromArgb(24, 76, 120);
            btnConfig.Cursor = Cursors.Hand;
            btnConfig.FlatAppearance.BorderSize = 0;
            btnConfig.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 95, 145);
            btnConfig.FlatStyle = FlatStyle.Flat;
            btnConfig.Font = new Font("Segoe UI", 10.5F);
            btnConfig.ForeColor = Color.White;
            btnConfig.Location = new Point(0, 122);
            btnConfig.Margin = new Padding(0);
            btnConfig.Name = "btnConfig";
            btnConfig.Padding = new Padding(18, 0, 0, 0);
            btnConfig.Size = new Size(263, 61);
            btnConfig.TabIndex = 2;
            btnConfig.Text = "⚙  Configuración";
            btnConfig.TextAlign = ContentAlignment.MiddleLeft;
            btnConfig.UseVisualStyleBackColor = false;
            // 
            // btnLecturas
            // 
            btnLecturas.BackColor = Color.FromArgb(24, 76, 120);
            btnLecturas.Cursor = Cursors.Hand;
            btnLecturas.FlatAppearance.BorderSize = 0;
            btnLecturas.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 95, 145);
            btnLecturas.FlatStyle = FlatStyle.Flat;
            btnLecturas.Font = new Font("Segoe UI", 10.5F);
            btnLecturas.ForeColor = Color.White;
            btnLecturas.Location = new Point(0, 183);
            btnLecturas.Margin = new Padding(0);
            btnLecturas.Name = "btnLecturas";
            btnLecturas.Padding = new Padding(18, 0, 0, 0);
            btnLecturas.Size = new Size(263, 61);
            btnLecturas.TabIndex = 3;
            btnLecturas.Text = "⚡  Simulación de lecturas";
            btnLecturas.TextAlign = ContentAlignment.MiddleLeft;
            btnLecturas.UseVisualStyleBackColor = false;
            // 
            // btnAlertas
            // 
            btnAlertas.BackColor = Color.FromArgb(24, 76, 120);
            btnAlertas.Cursor = Cursors.Hand;
            btnAlertas.FlatAppearance.BorderSize = 0;
            btnAlertas.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 95, 145);
            btnAlertas.FlatStyle = FlatStyle.Flat;
            btnAlertas.Font = new Font("Segoe UI", 10.5F);
            btnAlertas.ForeColor = Color.White;
            btnAlertas.Location = new Point(0, 244);
            btnAlertas.Margin = new Padding(0);
            btnAlertas.Name = "btnAlertas";
            btnAlertas.Padding = new Padding(18, 0, 0, 0);
            btnAlertas.Size = new Size(263, 61);
            btnAlertas.TabIndex = 4;
            btnAlertas.Text = "📡  Monitor y alertas";
            btnAlertas.TextAlign = ContentAlignment.MiddleLeft;
            btnAlertas.UseVisualStyleBackColor = false;
            // 
            // btnHistoricos
            // 
            btnHistoricos.BackColor = Color.FromArgb(24, 76, 120);
            btnHistoricos.Cursor = Cursors.Hand;
            btnHistoricos.FlatAppearance.BorderSize = 0;
            btnHistoricos.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 95, 145);
            btnHistoricos.FlatStyle = FlatStyle.Flat;
            btnHistoricos.Font = new Font("Segoe UI", 10.5F);
            btnHistoricos.ForeColor = Color.White;
            btnHistoricos.Location = new Point(0, 305);
            btnHistoricos.Margin = new Padding(0);
            btnHistoricos.Name = "btnHistoricos";
            btnHistoricos.Padding = new Padding(18, 0, 0, 0);
            btnHistoricos.Size = new Size(263, 61);
            btnHistoricos.TabIndex = 5;
            btnHistoricos.Text = "🗂  Históricos";
            btnHistoricos.TextAlign = ContentAlignment.MiddleLeft;
            btnHistoricos.UseVisualStyleBackColor = false;
            // 
            // btnModelo
            // 
            btnModelo.BackColor = Color.FromArgb(24, 76, 120);
            btnModelo.Cursor = Cursors.Hand;
            btnModelo.FlatAppearance.BorderSize = 0;
            btnModelo.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 95, 145);
            btnModelo.FlatStyle = FlatStyle.Flat;
            btnModelo.Font = new Font("Segoe UI", 10.5F);
            btnModelo.ForeColor = Color.White;
            btnModelo.Location = new Point(0, 427);
            btnModelo.Margin = new Padding(0);
            btnModelo.Name = "btnModelo";
            btnModelo.Padding = new Padding(18, 0, 0, 0);
            btnModelo.Size = new Size(263, 61);
            btnModelo.TabIndex = 7;
            btnModelo.Text = "∂  Modelo matemático";
            btnModelo.TextAlign = ContentAlignment.MiddleLeft;
            btnModelo.UseVisualStyleBackColor = false;
            // 
            // btnDemo
            // 
            btnDemo.BackColor = Color.FromArgb(24, 76, 120);
            btnDemo.Cursor = Cursors.Hand;
            btnDemo.FlatAppearance.BorderSize = 0;
            btnDemo.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 95, 145);
            btnDemo.FlatStyle = FlatStyle.Flat;
            btnDemo.Font = new Font("Segoe UI", 10.5F);
            btnDemo.ForeColor = Color.White;
            btnDemo.Location = new Point(0, 549);
            btnDemo.Margin = new Padding(0);
            btnDemo.Name = "btnDemo";
            btnDemo.Padding = new Padding(18, 0, 0, 0);
            btnDemo.Size = new Size(263, 61);
            btnDemo.TabIndex = 9;
            btnDemo.Text = "\U0001f9ea  Datos de demostración";
            btnDemo.TextAlign = ContentAlignment.MiddleLeft;
            btnDemo.UseVisualStyleBackColor = false;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.BackColor = Color.FromArgb(24, 76, 120);
            btnCerrarSesion.Cursor = Cursors.Hand;
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 95, 145);
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.Font = new Font("Segoe UI", 10.5F);
            btnCerrarSesion.ForeColor = Color.White;
            btnCerrarSesion.Location = new Point(0, 610);
            btnCerrarSesion.Margin = new Padding(0);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Padding = new Padding(18, 0, 0, 0);
            btnCerrarSesion.Size = new Size(263, 61);
            btnCerrarSesion.TabIndex = 10;
            btnCerrarSesion.Text = "🔓  Cerrar sesión";
            btnCerrarSesion.TextAlign = ContentAlignment.MiddleLeft;
            btnCerrarSesion.UseVisualStyleBackColor = false;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(24, 76, 120);
            btnSalir.Cursor = Cursors.Hand;
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 95, 145);
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 10.5F);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(0, 671);
            btnSalir.Margin = new Padding(0);
            btnSalir.Name = "btnSalir";
            btnSalir.Padding = new Padding(18, 0, 0, 0);
            btnSalir.Size = new Size(263, 61);
            btnSalir.TabIndex = 11;
            btnSalir.Text = "\u23fb  Salir";
            btnSalir.TextAlign = ContentAlignment.MiddleLeft;
            btnSalir.UseVisualStyleBackColor = false;
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.FromArgb(244, 247, 250);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(263, 0);
            pnlContenido.Margin = new Padding(0);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(1108, 960);
            pnlContenido.TabIndex = 1;
            // 
            // FrmShell
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1371, 960);
            Controls.Add(tlpRaiz);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1140, 891);
            Name = "FrmShell";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EcoFacility";
            tlpRaiz.ResumeLayout(false);
            pnlLateral.ResumeLayout(false);
            tlpLateral.ResumeLayout(false);
            pnlMarca.ResumeLayout(false);
            pnlMarca.PerformLayout();
            flpMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRaiz;
        private System.Windows.Forms.Panel pnlLateral;
        private System.Windows.Forms.TableLayoutPanel tlpLateral;
        private System.Windows.Forms.Panel pnlMarca;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblSubMarca;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.FlowLayoutPanel flpMenu;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnRegistro;
        private System.Windows.Forms.Button btnConfig;
        private System.Windows.Forms.Button btnLecturas;
        private System.Windows.Forms.Button btnAlertas;
        private System.Windows.Forms.Button btnHistoricos;
        private System.Windows.Forms.Button btnModelo;
        private System.Windows.Forms.Button btnDemo;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Panel pnlContenido;
    }
}
