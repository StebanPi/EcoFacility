using System.Drawing.Drawing2D;

namespace ProyectoIntegrador.Controles
{
    /// <summary>Gráfico de barras o líneas dibujado con GDI+ (sin librerías externas).</summary>
    public class GraficoSimple : Control
    {
        private enum Modo { Ninguno, Barras, Lineas }

        private Modo _modo = Modo.Ninguno;
        private string _titulo = string.Empty;
        private string[] _etiquetas = Array.Empty<string>();
        private double[] _serie1 = Array.Empty<double>();
        private double[]? _serie2;
        private string _nombre1 = string.Empty;
        private string _nombre2 = string.Empty;

        private static readonly Color Color1 = Color.FromArgb(0, 123, 255);
        private static readonly Color Color2 = Color.FromArgb(220, 53, 69);

        public GraficoSimple()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 8.5F);
            MinimumSize = new Size(120, 100);
        }

        public void Barras(string titulo, IList<string> etiquetas, IList<double> valores)
        {
            _modo = Modo.Barras;
            _titulo = titulo;
            _etiquetas = etiquetas.ToArray();
            _serie1 = valores.ToArray();
            _serie2 = null;
            _nombre1 = string.Empty;
            _nombre2 = string.Empty;
            Invalidate();
        }

        public void Lineas(string titulo, IList<string> etiquetas, IList<double> serie1, string nombre1,
            IList<double>? serie2 = null, string nombre2 = "")
        {
            _modo = Modo.Lineas;
            _titulo = titulo;
            _etiquetas = etiquetas.ToArray();
            _serie1 = serie1.ToArray();
            _serie2 = serie2?.ToArray();
            _nombre1 = nombre1;
            _nombre2 = nombre2;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            using Font fTitulo = new Font("Segoe UI Semibold", 10F);
            using Brush texto = new SolidBrush(Color.FromArgb(60, 60, 60));
            g.DrawString(_titulo, fTitulo, texto, 8, 4);

            if (_modo == Modo.Ninguno || _serie1.Length == 0)
            {
                g.DrawString("Sin datos para mostrar", Font, texto, 20, 40);
                return;
            }

            const int ml = 60, mr = 14, mt = 30, mb = 46;
            Rectangle area = new Rectangle(ml, mt, Width - ml - mr, Height - mt - mb);
            if (area.Width < 20 || area.Height < 20)
            {
                return;
            }

            double max = _serie1.Max();
            if (_serie2 != null && _serie2.Length > 0)
            {
                max = Math.Max(max, _serie2.Max());
            }
            if (max <= 0 || double.IsNaN(max))
            {
                max = 1;
            }
            max *= 1.1;

            using Pen rejilla = new Pen(Color.FromArgb(225, 225, 225));
            for (int i = 0; i <= 4; i++)
            {
                int y = area.Bottom - (int)(area.Height * i / 4.0);
                g.DrawLine(rejilla, area.Left, y, area.Right, y);
                string txt = (max * i / 4.0).ToString("N1");
                SizeF sz = g.MeasureString(txt, Font);
                g.DrawString(txt, Font, texto, area.Left - sz.Width - 3, y - sz.Height / 2);
            }

            using Pen eje = new Pen(Color.Gray);
            g.DrawLine(eje, area.Left, area.Bottom, area.Right, area.Bottom);
            g.DrawLine(eje, area.Left, area.Top, area.Left, area.Bottom);

            int n = _serie1.Length;
            float paso = (float)area.Width / n;

            if (_modo == Modo.Barras)
            {
                using Brush barra = new SolidBrush(Color1);
                float anchoBarra = paso * 0.7f;
                for (int i = 0; i < n; i++)
                {
                    float h = (float)(_serie1[i] / max * area.Height);
                    float x = area.Left + i * paso + (paso - anchoBarra) / 2f;
                    g.FillRectangle(barra, x, area.Bottom - h, anchoBarra, h);
                }
            }
            else
            {
                DibujarLinea(g, _serie1, Color1, area, max, paso, false);
                if (_serie2 != null && _serie2.Length == n)
                {
                    DibujarLinea(g, _serie2, Color2, area, max, paso, true);
                }

                int lx = area.Right - 150;
                if (_nombre1.Length > 0)
                {
                    using Brush b1 = new SolidBrush(Color1);
                    g.FillRectangle(b1, lx, 8, 10, 10);
                    g.DrawString(_nombre1, Font, texto, lx + 14, 5);
                }
                if (_nombre2.Length > 0 && _serie2 != null)
                {
                    using Brush b2 = new SolidBrush(Color2);
                    g.FillRectangle(b2, lx, 22, 10, 10);
                    g.DrawString(_nombre2, Font, texto, lx + 14, 19);
                }
            }

            int cada = Math.Max(1, (int)Math.Ceiling(n / Math.Max(1.0, area.Width / 60.0)));
            for (int i = 0; i < n; i += cada)
            {
                string et = i < _etiquetas.Length ? _etiquetas[i] : string.Empty;
                if (et.Length > 10)
                {
                    et = et.Substring(0, 10);
                }
                float x = area.Left + i * paso + paso / 2f;
                SizeF sz = g.MeasureString(et, Font);
                g.DrawString(et, Font, texto, x - sz.Width / 2f, area.Bottom + 4);
            }
        }

        private static void DibujarLinea(Graphics g, double[] datos, Color color, Rectangle area, double max, float paso, bool punteada)
        {
            PointF[] puntos = new PointF[datos.Length];
            for (int i = 0; i < datos.Length; i++)
            {
                puntos[i] = new PointF(
                    area.Left + i * paso + paso / 2f,
                    (float)(area.Bottom - datos[i] / max * area.Height));
            }

            using Pen lapiz = new Pen(color, 2f);
            lapiz.DashStyle = punteada ? DashStyle.Dash : DashStyle.Solid;
            if (puntos.Length >= 2)
            {
                g.DrawLines(lapiz, puntos);
            }

            if (puntos.Length <= 40)
            {
                using Brush relleno = new SolidBrush(color);
                foreach (PointF p in puntos)
                {
                    g.FillEllipse(relleno, p.X - 3, p.Y - 3, 6, 6);
                }
            }
        }
    }
}
