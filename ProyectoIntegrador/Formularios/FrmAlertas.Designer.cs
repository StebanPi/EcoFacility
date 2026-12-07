namespace ProyectoIntegrador.Formularios
{
    partial class FrmAlertas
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
            this._lblIntervalo = new System.Windows.Forms.Label();
            this._numIntervalo = new System.Windows.Forms.NumericUpDown();
            this._lblPicos = new System.Windows.Forms.Label();
            this._numPico = new System.Windows.Forms.NumericUpDown();
            this._btnForzar = new System.Windows.Forms.Button();
            this._btnAtender = new System.Windows.Forms.Button();
            this._btnVaciar = new System.Windows.Forms.Button();
            this._barraContadores = new System.Windows.Forms.FlowLayoutPanel();
            this._lblProcesadas = new System.Windows.Forms.Label();
            this._lblPendientes = new System.Windows.Forms.Label();
            this._lblAlertas = new System.Windows.Forms.Label();
            this._lblEstado = new System.Windows.Forms.Label();
            this._tlpCentro = new System.Windows.Forms.TableLayoutPanel();
            this._tlpIzq = new System.Windows.Forms.TableLayoutPanel();
            this._lblTituloLecturas = new System.Windows.Forms.Label();
            this._lvLecturas = new System.Windows.Forms.ListView();
            this._tlpDer = new System.Windows.Forms.TableLayoutPanel();
            this._lblTituloAlertas = new System.Windows.Forms.Label();
            this._lvAlertas = new System.Windows.Forms.ListView();
            this._lvLecturas_c0 = new System.Windows.Forms.ColumnHeader();
            this._lvLecturas_c1 = new System.Windows.Forms.ColumnHeader();
            this._lvLecturas_c2 = new System.Windows.Forms.ColumnHeader();
            this._lvLecturas_c3 = new System.Windows.Forms.ColumnHeader();
            this._lvLecturas_c4 = new System.Windows.Forms.ColumnHeader();
            this._lvAlertas_c0 = new System.Windows.Forms.ColumnHeader();
            this._lvAlertas_c1 = new System.Windows.Forms.ColumnHeader();
            this._lvAlertas_c2 = new System.Windows.Forms.ColumnHeader();
            this._lvAlertas_c3 = new System.Windows.Forms.ColumnHeader();
            this._lvAlertas_c4 = new System.Windows.Forms.ColumnHeader();
            ((System.ComponentModel.ISupportInitialize)(this._numIntervalo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._numPico)).BeginInit();
            this._tlpRaiz.SuspendLayout();
            this._barraControles.SuspendLayout();
            this._barraContadores.SuspendLayout();
            this._tlpCentro.SuspendLayout();
            this._tlpIzq.SuspendLayout();
            this._tlpDer.SuspendLayout();
            this.SuspendLayout();
            // _tlpRaiz
            this._tlpRaiz.ColumnCount = 1;
            this._tlpRaiz.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpRaiz.RowCount = 3;
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this._tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpRaiz.Controls.Add(this._barraControles, 0, 0);
            this._tlpRaiz.Controls.Add(this._barraContadores, 0, 1);
            this._tlpRaiz.Controls.Add(this._tlpCentro, 0, 2);
            this._tlpRaiz.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpRaiz.Margin = new System.Windows.Forms.Padding(0);
            this._tlpRaiz.Name = "_tlpRaiz";
            // _barraControles
            this._barraControles.Controls.Add(this._btnIniciar);
            this._barraControles.Controls.Add(this._btnDetener);
            this._barraControles.Controls.Add(this._lblIntervalo);
            this._barraControles.Controls.Add(this._numIntervalo);
            this._barraControles.Controls.Add(this._lblPicos);
            this._barraControles.Controls.Add(this._numPico);
            this._barraControles.Controls.Add(this._btnForzar);
            this._barraControles.Controls.Add(this._btnAtender);
            this._barraControles.Controls.Add(this._btnVaciar);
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
            // _lblIntervalo
            this._lblIntervalo.AutoSize = true;
            this._lblIntervalo.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblIntervalo.Text = "Intervalo (ms):";
            this._lblIntervalo.Name = "_lblIntervalo";
            // _numIntervalo
            this._numIntervalo.DecimalPlaces = 0;
            this._numIntervalo.Increment = new decimal(new int[] {50, 0, 0, 0});
            this._numIntervalo.Maximum = new decimal(new int[] {5000, 0, 0, 0});
            this._numIntervalo.Minimum = new decimal(new int[] {50, 0, 0, 0});
            this._numIntervalo.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._numIntervalo.Size = new System.Drawing.Size(80, 23);
            this._numIntervalo.Value = new decimal(new int[] {500, 0, 0, 0});
            this._numIntervalo.Name = "_numIntervalo";
            // _lblPicos
            this._lblPicos.AutoSize = true;
            this._lblPicos.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblPicos.Text = "Picos anómalos (%):";
            this._lblPicos.Name = "_lblPicos";
            // _numPico
            this._numPico.DecimalPlaces = 0;
            this._numPico.Increment = new decimal(new int[] {1, 0, 0, 0});
            this._numPico.Maximum = new decimal(new int[] {100, 0, 0, 0});
            this._numPico.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this._numPico.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this._numPico.Size = new System.Drawing.Size(60, 23);
            this._numPico.Value = new decimal(new int[] {5, 0, 0, 0});
            this._numPico.Name = "_numPico";
            // _btnForzar
            this._btnForzar.BackColor = System.Drawing.Color.FromArgb(230, 126, 34);
            this._btnForzar.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnForzar.FlatAppearance.BorderSize = 0;
            this._btnForzar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnForzar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnForzar.ForeColor = System.Drawing.Color.White;
            this._btnForzar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnForzar.Size = new System.Drawing.Size(120, 32);
            this._btnForzar.Text = "⚡ Forzar pico";
            this._btnForzar.UseVisualStyleBackColor = false;
            this._btnForzar.Name = "_btnForzar";
            // _btnAtender
            this._btnAtender.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
            this._btnAtender.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnAtender.FlatAppearance.BorderSize = 0;
            this._btnAtender.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAtender.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnAtender.ForeColor = System.Drawing.Color.White;
            this._btnAtender.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnAtender.Size = new System.Drawing.Size(150, 32);
            this._btnAtender.Text = "Atender siguiente";
            this._btnAtender.UseVisualStyleBackColor = false;
            this._btnAtender.Name = "_btnAtender";
            // _btnVaciar
            this._btnVaciar.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this._btnVaciar.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnVaciar.FlatAppearance.BorderSize = 0;
            this._btnVaciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnVaciar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnVaciar.ForeColor = System.Drawing.Color.White;
            this._btnVaciar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this._btnVaciar.Size = new System.Drawing.Size(110, 32);
            this._btnVaciar.Text = "Vaciar cola";
            this._btnVaciar.UseVisualStyleBackColor = false;
            this._btnVaciar.Name = "_btnVaciar";
            // _barraContadores
            this._barraContadores.Controls.Add(this._lblProcesadas);
            this._barraContadores.Controls.Add(this._lblPendientes);
            this._barraContadores.Controls.Add(this._lblAlertas);
            this._barraContadores.Controls.Add(this._lblEstado);
            this._barraContadores.BackColor = System.Drawing.Color.FromArgb(244, 247, 250);
            this._barraContadores.Dock = System.Windows.Forms.DockStyle.Fill;
            this._barraContadores.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this._barraContadores.Name = "_barraContadores";
            // _lblProcesadas
            this._lblProcesadas.AutoSize = true;
            this._lblProcesadas.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblProcesadas.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblProcesadas.Text = "Procesadas: 0";
            this._lblProcesadas.Name = "_lblProcesadas";
            // _lblPendientes
            this._lblPendientes.AutoSize = true;
            this._lblPendientes.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblPendientes.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblPendientes.Text = "En cola de eventos: 0";
            this._lblPendientes.Name = "_lblPendientes";
            // _lblAlertas
            this._lblAlertas.AutoSize = true;
            this._lblAlertas.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblAlertas.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblAlertas.Text = "Alertas activas: 0";
            this._lblAlertas.Name = "_lblAlertas";
            // _lblEstado
            this._lblEstado.AutoSize = true;
            this._lblEstado.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblEstado.Text = "Detenido";
            this._lblEstado.Name = "_lblEstado";
            // _tlpCentro
            this._tlpCentro.ColumnCount = 2;
            this._tlpCentro.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this._tlpCentro.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this._tlpCentro.RowCount = 1;
            this._tlpCentro.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpCentro.Controls.Add(this._tlpIzq, 0, 0);
            this._tlpCentro.Controls.Add(this._tlpDer, 1, 0);
            this._tlpCentro.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpCentro.Margin = new System.Windows.Forms.Padding(0);
            this._tlpCentro.Name = "_tlpCentro";
            // _tlpIzq
            this._tlpIzq.ColumnCount = 1;
            this._tlpIzq.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpIzq.RowCount = 2;
            this._tlpIzq.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this._tlpIzq.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpIzq.Controls.Add(this._lblTituloLecturas, 0, 0);
            this._tlpIzq.Controls.Add(this._lvLecturas, 0, 1);
            this._tlpIzq.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpIzq.Margin = new System.Windows.Forms.Padding(0);
            this._tlpIzq.Name = "_tlpIzq";
            // _lblTituloLecturas
            this._lblTituloLecturas.AutoSize = true;
            this._lblTituloLecturas.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblTituloLecturas.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblTituloLecturas.Text = "Lecturas procesadas (más reciente arriba)";
            this._lblTituloLecturas.Name = "_lblTituloLecturas";
            // _lvLecturas
            this._lvLecturas.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { _lvLecturas_c0, _lvLecturas_c1, _lvLecturas_c2, _lvLecturas_c3, _lvLecturas_c4 });
            this._lvLecturas_c0.Text = "Hora";
            this._lvLecturas_c0.Width = 80;
            this._lvLecturas_c1.Text = "Dispositivo";
            this._lvLecturas_c1.Width = 85;
            this._lvLecturas_c2.Text = "Zona";
            this._lvLecturas_c2.Width = 55;
            this._lvLecturas_c3.Text = "kWh";
            this._lvLecturas_c3.Width = 70;
            this._lvLecturas_c4.Text = "Costo";
            this._lvLecturas_c4.Width = 90;
            this._lvLecturas.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lvLecturas.FullRowSelect = true;
            this._lvLecturas.GridLines = true;
            this._lvLecturas.HideSelection = false;
            this._lvLecturas.View = System.Windows.Forms.View.Details;
            this._lvLecturas.Name = "_lvLecturas";
            // _tlpDer
            this._tlpDer.ColumnCount = 1;
            this._tlpDer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpDer.RowCount = 2;
            this._tlpDer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this._tlpDer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tlpDer.Controls.Add(this._lblTituloAlertas, 0, 0);
            this._tlpDer.Controls.Add(this._lvAlertas, 0, 1);
            this._tlpDer.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tlpDer.Margin = new System.Windows.Forms.Padding(0);
            this._tlpDer.Name = "_tlpDer";
            // _lblTituloAlertas
            this._lblTituloAlertas.AutoSize = true;
            this._lblTituloAlertas.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblTituloAlertas.Margin = new System.Windows.Forms.Padding(8, 11, 3, 3);
            this._lblTituloAlertas.Text = "Cola de alertas por prioridad (la primera sale antes)";
            this._lblTituloAlertas.Name = "_lblTituloAlertas";
            // _lvAlertas
            this._lvAlertas.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { _lvAlertas_c0, _lvAlertas_c1, _lvAlertas_c2, _lvAlertas_c3, _lvAlertas_c4 });
            this._lvAlertas_c0.Text = "Severidad";
            this._lvAlertas_c0.Width = 80;
            this._lvAlertas_c1.Text = "Hora";
            this._lvAlertas_c1.Width = 75;
            this._lvAlertas_c2.Text = "Disp.";
            this._lvAlertas_c2.Width = 55;
            this._lvAlertas_c3.Text = "Zona";
            this._lvAlertas_c3.Width = 50;
            this._lvAlertas_c4.Text = "Detalle";
            this._lvAlertas_c4.Width = 300;
            this._lvAlertas.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lvAlertas.FullRowSelect = true;
            this._lvAlertas.GridLines = true;
            this._lvAlertas.HideSelection = false;
            this._lvAlertas.View = System.Windows.Forms.View.Details;
            this._lvAlertas.Name = "_lvAlertas";
            // FrmAlertas
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1134, 641);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "EcoFacility - Monitor en tiempo real y alertas";
            this.Controls.Add(this._tlpRaiz);
            this.Name = "FrmAlertas";
            ((System.ComponentModel.ISupportInitialize)(this._numIntervalo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._numPico)).EndInit();
            this._tlpDer.ResumeLayout(false);
            this._tlpIzq.ResumeLayout(false);
            this._tlpCentro.ResumeLayout(false);
            this._barraContadores.ResumeLayout(false);
            this._barraControles.ResumeLayout(false);
            this._tlpRaiz.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _tlpRaiz;
        private System.Windows.Forms.FlowLayoutPanel _barraControles;
        private System.Windows.Forms.Button _btnIniciar;
        private System.Windows.Forms.Button _btnDetener;
        private System.Windows.Forms.Label _lblIntervalo;
        private System.Windows.Forms.NumericUpDown _numIntervalo;
        private System.Windows.Forms.Label _lblPicos;
        private System.Windows.Forms.NumericUpDown _numPico;
        private System.Windows.Forms.Button _btnForzar;
        private System.Windows.Forms.Button _btnAtender;
        private System.Windows.Forms.Button _btnVaciar;
        private System.Windows.Forms.FlowLayoutPanel _barraContadores;
        private System.Windows.Forms.Label _lblProcesadas;
        private System.Windows.Forms.Label _lblPendientes;
        private System.Windows.Forms.Label _lblAlertas;
        private System.Windows.Forms.Label _lblEstado;
        private System.Windows.Forms.TableLayoutPanel _tlpCentro;
        private System.Windows.Forms.TableLayoutPanel _tlpIzq;
        private System.Windows.Forms.Label _lblTituloLecturas;
        private System.Windows.Forms.ListView _lvLecturas;
        private System.Windows.Forms.ColumnHeader _lvLecturas_c0;
        private System.Windows.Forms.ColumnHeader _lvLecturas_c1;
        private System.Windows.Forms.ColumnHeader _lvLecturas_c2;
        private System.Windows.Forms.ColumnHeader _lvLecturas_c3;
        private System.Windows.Forms.ColumnHeader _lvLecturas_c4;
        private System.Windows.Forms.TableLayoutPanel _tlpDer;
        private System.Windows.Forms.Label _lblTituloAlertas;
        private System.Windows.Forms.ListView _lvAlertas;
        private System.Windows.Forms.ColumnHeader _lvAlertas_c0;
        private System.Windows.Forms.ColumnHeader _lvAlertas_c1;
        private System.Windows.Forms.ColumnHeader _lvAlertas_c2;
        private System.Windows.Forms.ColumnHeader _lvAlertas_c3;
        private System.Windows.Forms.ColumnHeader _lvAlertas_c4;
    }
}
