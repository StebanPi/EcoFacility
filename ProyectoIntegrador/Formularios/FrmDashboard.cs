using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Controles;
using ProyectoIntegrador.Infraestructure;
using ProyectoIntegrador.Services;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Formularios
{
    /// <summary>Dashboard de consumo, costo, eficiencia y metas de ahorro.</summary>
    public partial class FrmDashboard : Form
    {
        private List<Zona> _zonas = new();
        private List<Dispositivo> _dispositivos = new();
        private List<Lectura> _lecturas = new();

        public FrmDashboard()
        {
            InitializeComponent();
            Ui.HabilitarVolver(this, false);

            _numMeta.Value = (decimal)Math.Clamp(Preferencias.Actual.GetDouble("MetaAhorroPct", 10), 0, 90);

            _btnActualizar.Click += (s, e) => Recargar(true);
            _cmbPeriodo.SelectedIndexChanged += (s, e) => Recargar(false);
            _numMeta.ValueChanged += (s, e) =>
            {
                Preferencias.Actual.SetDouble("MetaAhorroPct", (double)_numMeta.Value);
                Recargar(false);
            };
            Load += (s, e) => Recargar(true);
        }

        private void Recargar(bool leerArchivos)
        {
            if (leerArchivos || _zonas.Count == 0 && _lecturas.Count == 0)
            {
                _zonas = new RepositoryZona().GetAll().ToList();
                _dispositivos = new RepositoryDispositivo().GetAll().ToList();
                _lecturas = new RepositoryLectura().GetAll().ToList();
            }

            int? dias = _cmbPeriodo.SelectedIndex == 0 ? 7 : _cmbPeriodo.SelectedIndex == 1 ? 30 : (int?)null;
            (DateTime desde, DateTime hasta) = DashboardService.Ventana(_lecturas, dias);
            KpiDashboard k = DashboardService.Calcular(_zonas, _dispositivos, _lecturas, desde, hasta, (double)_numMeta.Value);
            Pintar(k);
        }

        private void Pintar(KpiDashboard k)
        {
            _lblConsumo.Text = $"{k.TotalKwh:N1} kWh";
            _lblCosto.Text = Moneda.Cop(k.TotalCosto);
            _lblAhorro.Text = k.ConsumoBaseKwh > 0 ? $"{k.AhorroPct:+0.0;-0.0;0.0} %" : "Sin línea base";
            _lblIntensidad.Text = k.KwhPorM2 > 0 ? $"{k.KwhPorM2:N2} kWh/m²" : "—";
            _lblProyeccion.Text = Moneda.Cop(k.CostoProyectadoMes);
            _lblZona.Text = k.Zonas.Count > 0 ? k.Zonas[0].Zona.Nombre : "—";

            if (k.NLecturas == 0)
            {
                _barraMeta.Value = 0;
                _lblEstadoMeta.ForeColor = Ui.Gris;
                _lblEstadoMeta.Text = "Sin lecturas en el periodo. Genere un histórico en el módulo de Históricos.";
            }
            else if (k.ConsumoBaseKwh <= 0)
            {
                _barraMeta.Value = 0;
                _lblEstadoMeta.ForeColor = Ui.Gris;
                _lblEstadoMeta.Text = "Se necesita un periodo anterior con datos para medir el ahorro.";
            }
            else
            {
                double avance = k.MetaPct > 0 ? k.AhorroPct / k.MetaPct * 100.0 : 0;
                _barraMeta.Value = (int)Math.Clamp(avance, 0, 100);
                _lblEstadoMeta.ForeColor = k.MetaCumplida ? Ui.Verde : Ui.Naranja;
                _lblEstadoMeta.Text = k.MetaCumplida
                    ? $"Meta cumplida: {k.AhorroPct:F1} % de ahorro (meta {k.MetaPct:F1} %)"
                    : $"En progreso: {k.AhorroPct:F1} % de {k.MetaPct:F1} % — faltan {Math.Max(0, k.MetaPct - k.AhorroPct):F1} puntos";
            }

            _graficoZonas.Barras("Consumo por zona (kWh)",
                k.Zonas.Select(f => f.Zona.Nombre).ToList(),
                k.Zonas.Select(f => f.Kwh).ToList());

            List<string> etiquetas = k.Serie.Select(p => p.Dia.ToString("dd/MM")).ToList();
            List<double> consumo = k.Serie.Select(p => p.Kwh).ToList();
            List<double>? meta = k.MetaDiariaKwh > 0 ? k.Serie.Select(_ => k.MetaDiariaKwh).ToList() : null;
            _graficoDias.Lineas("Consumo diario (kWh)", etiquetas, consumo, "Consumo", meta, "Meta diaria");

            _tabla.DataSource = k.Zonas.Select(f => new
            {
                Zona = f.Zona.Nombre,
                kWh = f.Kwh.ToString("N1"),
                Costo = Moneda.Cop(f.Costo),
                kWh_por_m2 = f.KwhPorM2 > 0 ? f.KwhPorM2.ToString("N2") : "—",
                Participacion = f.Porcentaje.ToString("N1") + " %"
            }).ToList();
        }
    }
}
