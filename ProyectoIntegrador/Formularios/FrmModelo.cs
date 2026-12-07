using System.Text;
using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Controles;
using ProyectoIntegrador.Infraestructure;
using ProyectoIntegrador.Matematica;
using ProyectoIntegrador.Services;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Formularios
{
    /// <summary>
    /// Módulo de cálculo multivariable: f(t, o, T), gradiente, integrales doble/triple/de superficie,
    /// campo de flujo y optimización de la meta de ahorro con multiplicadores de Lagrange.
    /// </summary>
    public partial class FrmModelo : Form
    {
        private List<Zona> _zonas = new();
        private List<Dispositivo> _dispositivos = new();
        private List<Lectura> _lecturas = new();
        private bool _listo;
        private FuncionUsuario? _funcion;

        private const string AyudaFuncion =
            "f(t,o,T): t hora 0–24, o ocupación 0–1, T °C  ·  F(x,y): x, y en metros  ·  + - * / ^ ( )  ·  sin cos tan exp ln log sqrt abs min max pow  ·  pi, e";

        // Campo de flujo F(x,y) = (Fx, Fy). Por defecto un campo lineal de demostración, visible y editable en las cajas.
        private const string FxPorDefecto = "0.8*x";
        private const string FyPorDefecto = "-0.3*y";
        private FuncionUsuario _campoFx = FuncionUsuario.CompilarCampo(FxPorDefecto);
        private FuncionUsuario _campoFy = FuncionUsuario.CompilarCampo(FyPorDefecto);

        public FrmModelo()
        {
            InitializeComponent();
            Ui.HabilitarVolver(this, false);

            _numMeta.Value = (decimal)Math.Clamp(Preferencias.Actual.GetDouble("MetaAhorroPct", 10), 0, 90);

            EventHandler recalcular = (s, e) => Recalcular();
            _cmbZona.SelectedIndexChanged += recalcular;
            _numHora.ValueChanged += recalcular;
            _numOcupacion.ValueChanged += recalcular;
            _numTemperatura.ValueChanged += recalcular;
            _numMeta.ValueChanged += (s, e) =>
            {
                Preferencias.Actual.SetDouble("MetaAhorroPct", (double)_numMeta.Value);
                Recalcular();
            };

            // Caja de texto para implementar la función f(t, o, T)
            _lblFuncionEstado.Text = AyudaFuncion;
            _btnAplicarFuncion.Click += (s, e) => AplicarFuncion();
            _btnRestablecerFuncion.Click += (s, e) => RestablecerFuncion();
            _txtFuncion.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    AplicarFuncion();
                }
            };

            // Caja de texto para definir el campo de flujo F(x, y) = (Fx, Fy)
            _txtFx.Text = FxPorDefecto;
            _txtFy.Text = FyPorDefecto;
            _btnAplicarCampo.Click += (s, e) => AplicarCampo();
            _btnRestablecerCampo.Click += (s, e) => RestablecerCampo();
            KeyEventHandler enterCampo = (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    AplicarCampo();
                }
            };
            _txtFx.KeyDown += enterCampo;
            _txtFy.KeyDown += enterCampo;

            Load += (s, e) => Cargar();
        }

        private void Cargar()
        {
            _zonas = new RepositoryZona().GetAll().ToList();
            _dispositivos = new RepositoryDispositivo().GetAll().ToList();
            _lecturas = new RepositoryLectura().GetAll().ToList();

            _cmbZona.Items.Add("Zona genérica (parámetros por defecto)");
            foreach (Zona z in _zonas)
            {
                _cmbZona.Items.Add(z);
            }
            _cmbZona.SelectedIndex = _zonas.Count > 0 ? 1 : 0;
            _listo = true;
            Recalcular();
        }

        private Zona? ZonaElegida => _cmbZona.SelectedItem as Zona;

        private ModeloConsumo ObtenerModelo()
        {
            Zona? z = ZonaElegida;
            ModeloConsumo porDefecto = z == null
                ? new ModeloConsumo(new ParametrosModelo(1.5, 10.0, 0.05))
                : ModeloConsumo.PorZona(_dispositivos.Where(d => d.ZonaId == z.Id));

            // Si el usuario escribió una función, reemplaza a la fórmula por defecto
            return _funcion == null ? porDefecto : new ModeloConsumo(porDefecto.Parametros, _funcion.Evaluar);
        }

        private void AplicarFuncion()
        {
            if (_txtFuncion.Text.Trim().Length == 0)
            {
                RestablecerFuncion();
                return;
            }

            try
            {
                _funcion = FuncionUsuario.Compilar(_txtFuncion.Text);
                _txtFuncion.Text = _funcion.Texto;
                _lblFuncionEstado.ForeColor = Color.FromArgb(40, 167, 69);
                _lblFuncionEstado.Text = "✔ Función aplicada: el reporte, el gradiente, las integrales y la gráfica usan f(t, o, T) escrita arriba.";
                Recalcular();
            }
            catch (ReglaNegocioException ex)
            {
                // la función anterior (si había) sigue activa; se informa el motivo
                _lblFuncionEstado.ForeColor = Color.FromArgb(220, 53, 69);
                _lblFuncionEstado.Text = "✖ " + ex.Message;
            }
        }

        private void AplicarCampo()
        {
            try
            {
                FuncionUsuario fx = FuncionUsuario.CompilarCampo(_txtFx.Text);
                FuncionUsuario fy = FuncionUsuario.CompilarCampo(_txtFy.Text);
                _campoFx = fx;
                _campoFy = fy;
                _txtFx.Text = fx.Texto;
                _txtFy.Text = fy.Texto;
                _lblFuncionEstado.ForeColor = Color.FromArgb(40, 167, 69);
                _lblFuncionEstado.Text = "✔ Campo de flujo aplicado: se recalcularon la divergencia y el flujo por frontera.";
                Recalcular();
            }
            catch (ReglaNegocioException ex)
            {
                // el campo anterior sigue activo; se informa el motivo
                _lblFuncionEstado.ForeColor = Color.FromArgb(220, 53, 69);
                _lblFuncionEstado.Text = "✖ Campo de flujo: " + ex.Message;
            }
        }

        private void RestablecerCampo()
        {
            _txtFx.Text = FxPorDefecto;
            _txtFy.Text = FyPorDefecto;
            AplicarCampo();
        }

        private static string FormatoFlujo(double valor)
        {
            return double.IsFinite(valor) ? valor.ToString("F2") : "no definido (el campo no es derivable en la frontera)";
        }

        private void RestablecerFuncion()
        {
            _funcion = null;
            _txtFuncion.Clear();
            _lblFuncionEstado.ForeColor = SystemColors.GrayText;
            _lblFuncionEstado.Text = AyudaFuncion;
            Recalcular();
        }

        private void Recalcular()
        {
            if (!_listo)
            {
                return;
            }

            ModeloConsumo modelo = ObtenerModelo();
            ParametrosModelo p = modelo.Parametros;
            double t = (double)_numHora.Value;
            double o = (double)_numOcupacion.Value / 100.0;
            double temp = (double)_numTemperatura.Value;
            Zona? zona = ZonaElegida;
            double ancho = zona != null && zona.TieneGeometria ? zona.Ancho : 14;
            double alto = zona != null && zona.TieneGeometria ? zona.Alto : 10;

            double f = modelo.Potencia(t, o, temp);
            if (!double.IsFinite(f))
            {
                _txtReporte.Text = "La función no produce un valor numérico con estos parámetros. Cambie los valores o la función.";
                return;
            }
            var ga = modelo.Gradiente(t, o, temp);
            var gn = modelo.GradienteNumerico(t, o, temp);

            // Integral doble: ∬ δ dA = potencia
            Func<double, double, double> densidad = ModeloConsumo.DensidadEspacial(f, ancho, alto);
            double potenciaIntegral = Integrales.Doble(densidad, 0, ancho, 0, alto, 40);

            // Integral triple: energía diaria = ∫₀²⁴ ∬ P(t)·σ(x,y) dA dt, con σ de potencia unitaria
            Func<double, double, double> forma = ModeloConsumo.DensidadEspacial(1.0, ancho, alto);
            double energiaTriple = Integrales.Triple((x, y, tt) => modelo.Potencia(tt, o, temp) * forma(x, y),
                0, ancho, 0, alto, 0, 24, 12);
            double energiaSimple = modelo.EnergiaKwh(_ => o, _ => temp, 0, 24);

            // Integral de superficie: heterogeneidad de la superficie z = δ(x,y)/δ̄
            double media = f / (ancho * alto);
            double areaSuperficie = Integrales.Superficie((x, y, z) => 1.0,
                (x, y) => media > 0 ? densidad(x, y) / media : 0, 0, ancho, 0, alto, 40);
            double heterogeneidad = areaSuperficie / (ancho * alto) - 1.0;

            // Campo de flujo F(x,y) = (Fx, Fy) escrito en las cajas de texto
            CampoFlujo campo = new CampoFlujo(_campoFx.EvaluarXY, _campoFy.EvaluarXY);
            double flujoFrontera = campo.FlujoPorFrontera(0, ancho, 0, alto);
            double flujoDiv = campo.FlujoPorDivergencia(0, ancho, 0, alto);
            double divCentro = campo.Divergencia(ancho / 2.0, alto / 2.0);

            StringBuilder sb = new();
            if (modelo.EsPersonalizado)
            {
                sb.AppendLine("FUNCIÓN DEL USUARIO  f(t,o,T) = " + _funcion!.Texto);
                sb.AppendLine("  (reemplaza el modelo por defecto; las derivadas se calculan por diferencias centrales)");
            }
            else
            {
                sb.AppendLine("MODELO  f(t,o,T) = P0 + Pmax·o·h(t) + β·(T−Tconf)²");
                sb.AppendLine($"  P0={p.P0:F2} kW   Pmax={p.PMax:F2} kW   β={p.Beta:F3} kW/°C²   Tconf={p.TConf:F0} °C");
                sb.AppendLine($"  h(t) = ½ + ½·sen(π(t−8)/12)   →  h({t:F1}) = {ModeloConsumo.Horario(t):F3}");
            }
            sb.AppendLine();
            sb.AppendLine($"POTENCIA  f({t:F1} h, {o:P0}, {temp:F1} °C) = {f:F3} kW");
            sb.AppendLine();
            sb.AppendLine("GRADIENTE  ∇f = (∂f/∂t, ∂f/∂o, ∂f/∂T)");
            if (!modelo.EsPersonalizado)
            {
                sb.AppendLine($"  analítico: ({ga.Dt:F4}, {ga.Do:F4}, {ga.DT:F4})");
            }
            sb.AppendLine($"  numérico : ({gn.Dt:F4}, {gn.Do:F4}, {gn.DT:F4})");
            sb.AppendLine($"  +1 h → {ga.Dt:+0.000;-0.000} kW | +10 % ocup. → {ga.Do * 0.1:+0.000;-0.000} kW | +1 °C → {ga.DT:+0.000;-0.000} kW");
            sb.AppendLine($"  Variable más sensible: {VariableDominante(ga.Dt, ga.Do * 0.1, ga.DT)}");
            sb.AppendLine();
            sb.AppendLine($"INTEGRAL DOBLE  ∬ δ(x,y) dA sobre {ancho:F1}×{alto:F1} m");
            sb.AppendLine($"  = {potenciaIntegral:F3} kW   (debe igualar f = {f:F3} kW)");
            sb.AppendLine();
            sb.AppendLine("INTEGRAL TRIPLE  energía diaria = ∭ P(t)·σ(x,y) dx dy dt");
            sb.AppendLine($"  = {energiaTriple:F2} kWh   (∫ f dt = {energiaSimple:F2} kWh)");
            sb.AppendLine($"  Costo diario estimado: {Moneda.Cop(ConsumoService.CalcularCosto(energiaSimple))}");
            sb.AppendLine();
            sb.AppendLine("INTEGRAL DE SUPERFICIE  área de z = δ(x,y)/δ̄");
            sb.AppendLine($"  = {areaSuperficie:F2} m²  (planta {ancho * alto:F1} m²)");
            sb.AppendLine($"  Índice de heterogeneidad espacial: {heterogeneidad:P1}");
            sb.AppendLine();
            sb.AppendLine($"CAMPO DE FLUJO  F(x,y) = ({_campoFx.Texto},  {_campoFy.Texto})  sobre {ancho:F1}×{alto:F1} m");
            sb.AppendLine($"  div F en el centro  : {FormatoFlujo(divCentro)}");
            sb.AppendLine($"  Flujo por frontera  : {FormatoFlujo(flujoFrontera)}   (∮ F·n ds)");
            sb.AppendLine($"  Flujo por ∬ div F dA: {FormatoFlujo(flujoDiv)}   (Teorema de la divergencia)");
            if (double.IsFinite(flujoDiv))
            {
                sb.AppendLine("  " + (Math.Abs(flujoDiv) < 1e-6 ? "Flujo neto nulo: lo que entra a la zona sale de ella."
                    : flujoDiv > 0 ? "Flujo neto positivo: la zona se comporta como fuente."
                    : "Flujo neto negativo: la zona se comporta como sumidero."));
            }

            MostrarPlan(sb);
            _txtReporte.Text = sb.ToString();

            // Gráfica f(t) en 24 horas
            List<string> horas = Enumerable.Range(0, 25).Select(h => h.ToString()).ToList();
            List<double> conOcupacion = Enumerable.Range(0, 25).Select(h => modelo.Potencia(h, o, temp)).ToList();
            List<double> vacio = Enumerable.Range(0, 25).Select(h => modelo.Potencia(h, 0, temp)).ToList();
            if (conOcupacion.All(double.IsFinite) && vacio.All(double.IsFinite))
            {
                _grafico.Lineas("Potencia durante el día (kW)", horas, conOcupacion, $"o = {o:P0}", vacio, "Sin ocupación");
            }
        }

        private static string VariableDominante(double dt, double dO, double dT)
        {
            double a = Math.Abs(dt), b = Math.Abs(dO), c = Math.Abs(dT);
            if (b >= a && b >= c) return "ocupación";
            return a >= c ? "hora del día" : "temperatura";
        }

        private void MostrarPlan(StringBuilder sb)
        {
            (DateTime desde, DateTime hasta) = DashboardService.Ventana(_lecturas, 30);
            KpiDashboard k = DashboardService.Calcular(_zonas, _dispositivos, _lecturas, desde, hasta, (double)_numMeta.Value);
            Dictionary<int, double> kwh = k.Zonas.ToDictionary(f => f.Zona.Id, f => f.Kwh);
            PlanAhorro plan = PlanAhorroService.Calcular(_zonas, kwh, (double)_numMeta.Value);

            sb.AppendLine();
            sb.AppendLine("OPTIMIZACIÓN (Lagrange)  min Σ wᵢ·rᵢ²  s.a.  Σ rᵢ = A");
            if (plan.Filas.Count == 0)
            {
                sb.AppendLine("  Sin lecturas: genere un histórico para calcular el plan.");
                _tabla.DataSource = null;
                return;
            }

            sb.AppendLine($"  Meta total A = {plan.MetaKwh:F1} kWh   λ = {plan.Lambda:F3}");
            sb.AppendLine($"  Σ rᵢ = {plan.Filas.Sum(f => f.Reduccion):F1} kWh   costo de esfuerzo = {plan.CostoEsfuerzo:F2}");
            sb.AppendLine(plan.Alcanzable ? "  La meta es alcanzable con los topes por zona." : "  ¡Meta NO alcanzable con el tope de reducción por zona!");

            _tabla.DataSource = plan.Filas.Select(f => new
            {
                Zona = f.Zona.Nombre,
                kWh_actual = f.KwhActual.ToString("N1"),
                Reduccion = f.Reduccion.ToString("N1"),
                kWh_objetivo = f.KwhObjetivo.ToString("N1"),
                Pct = f.PctReduccion.ToString("N1") + " %"
            }).ToList();
        }
    }
}
