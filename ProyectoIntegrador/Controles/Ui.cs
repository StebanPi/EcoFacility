using System.Globalization;

namespace ProyectoIntegrador.Controles
{
    /// <summary>Fábrica de controles con el estilo visual de EcoFacility.</summary>
    public static class Ui
    {
        public static readonly Color Azul = Color.FromArgb(24, 76, 120);
        public static readonly Color AzulClaro = Color.FromArgb(0, 123, 255);
        public static readonly Color Verde = Color.FromArgb(40, 167, 69);
        public static readonly Color Rojo = Color.FromArgb(220, 53, 69);
        public static readonly Color Naranja = Color.FromArgb(230, 126, 34);
        public static readonly Color Gris = Color.FromArgb(108, 117, 125);

        public static Font Fuente(float tam = 9.5F, bool negrita = false)
        {
            return new Font(negrita ? "Segoe UI Semibold" : "Segoe UI", tam, negrita ? FontStyle.Bold : FontStyle.Regular);
        }

        /// <summary>Tabla de diseño. Cada token es un tamaño absoluto ("46") o porcentual ("50%").</summary>
        public static TableLayoutPanel Layout(string columnas, string filas)
        {
            TableLayoutPanel t = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = Padding.Empty };

            foreach (string token in columnas.Split(','))
            {
                string s = token.Trim();
                bool pct = s.EndsWith("%");
                float v = float.Parse(s.TrimEnd('%'), CultureInfo.InvariantCulture);
                t.ColumnStyles.Add(new ColumnStyle(pct ? SizeType.Percent : SizeType.Absolute, v));
            }
            t.ColumnCount = t.ColumnStyles.Count;

            foreach (string token in filas.Split(','))
            {
                string s = token.Trim();
                bool pct = s.EndsWith("%");
                float v = float.Parse(s.TrimEnd('%'), CultureInfo.InvariantCulture);
                t.RowStyles.Add(new RowStyle(pct ? SizeType.Percent : SizeType.Absolute, v));
            }
            t.RowCount = t.RowStyles.Count;
            return t;
        }

        public static Button Boton(string texto, Color color, EventHandler click, int ancho = 130)
        {
            Button b = new Button
            {
                Text = texto,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = ancho,
                Height = 32,
                Cursor = Cursors.Hand,
                Margin = new Padding(3, 4, 3, 4),
                Font = Fuente(9.5F, true)
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += click;
            return b;
        }

        /// <summary>Habilita Esc para cerrar el formulario y, opcionalmente, un botón visible "Volver".</summary>
        public static void HabilitarVolver(Form formulario, bool botonVisible)
        {
            formulario.KeyPreview = true;
            formulario.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    formulario.Close();
                }
            };

            if (!botonVisible)
            {
                return;
            }

            Button volver = new Button
            {
                Text = "← Volver al menú",
                Width = 160,
                Height = 34,
                BackColor = Color.White,
                ForeColor = Azul,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = Fuente(9.5F, true),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(formulario.ClientSize.Width - 175, 12)
            };
            volver.FlatAppearance.BorderSize = 0;
            volver.Click += (s, e) => formulario.Close();
            formulario.Controls.Add(volver);
            volver.BringToFront();
        }

        public static Label Etiqueta(string texto, bool negrita = false)
        {
            return new Label
            {
                Text = texto,
                AutoSize = true,
                Margin = new Padding(8, 11, 3, 3),
                Font = Fuente(9.5F, negrita)
            };
        }

        public static FlowLayoutPanel Barra()
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = true,
                Padding = new Padding(4, 2, 4, 2),
                BackColor = Color.FromArgb(244, 247, 250)
            };
        }

        public static DataGridView Grid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };
        }

        public static NumericUpDown Numero(decimal min, decimal max, decimal valor, int decimales = 0, decimal paso = 1, int ancho = 70)
        {
            return new NumericUpDown
            {
                Minimum = min,
                Maximum = max,
                DecimalPlaces = decimales,
                Increment = paso,
                Value = valor,
                Width = ancho,
                Margin = new Padding(3, 8, 3, 3)
            };
        }

        public static ComboBox Combo(int ancho, params string[] items)
        {
            ComboBox c = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = ancho,
                Margin = new Padding(3, 8, 3, 3)
            };
            c.Items.AddRange(items);
            if (items.Length > 0)
            {
                c.SelectedIndex = 0;
            }
            return c;
        }

        public static Panel Encabezado(string titulo, string subtitulo)
        {
            Panel p = new Panel { Dock = DockStyle.Fill, BackColor = Azul };
            p.Controls.Add(new Label
            {
                Text = titulo,
                ForeColor = Color.White,
                Font = Fuente(14F, true),
                AutoSize = true,
                Location = new Point(14, 6)
            });
            p.Controls.Add(new Label
            {
                Text = subtitulo,
                ForeColor = Color.FromArgb(220, 235, 245),
                Font = Fuente(9F),
                AutoSize = true,
                Location = new Point(16, 36)
            });
            return p;
        }

        /// <summary>Tarjeta de indicador: título pequeño arriba y valor grande abajo.</summary>
        public static Panel Tarjeta(string titulo, Color color, out Label valor)
        {
            TableLayoutPanel t = Layout("100%", "22,100%");
            t.BackColor = Color.White;
            t.Margin = new Padding(4);
            t.Padding = new Padding(8, 4, 8, 4);

            Label lblTitulo = new Label
            {
                Text = titulo,
                Dock = DockStyle.Fill,
                ForeColor = Gris,
                Font = Fuente(8.5F),
                TextAlign = ContentAlignment.BottomLeft
            };
            valor = new Label
            {
                Text = "—",
                Dock = DockStyle.Fill,
                ForeColor = color,
                Font = Fuente(14F, true),
                TextAlign = ContentAlignment.MiddleLeft
            };
            t.Controls.Add(lblTitulo, 0, 0);
            t.Controls.Add(valor, 0, 1);

            Panel marco = new Panel { Dock = DockStyle.Fill, Margin = new Padding(4), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White };
            t.Dock = DockStyle.Fill;
            marco.Controls.Add(t);
            return marco;
        }
    }
}
