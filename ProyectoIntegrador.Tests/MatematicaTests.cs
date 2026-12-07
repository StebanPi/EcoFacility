using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Matematica;

namespace ProyectoIntegrador.Tests
{
    public class MatematicaTests
    {
        private static void Cerca(double esperado, double real, double tol)
        {
            Assert.True(Math.Abs(esperado - real) <= tol, $"esperado {esperado}, real {real}");
        }

        [Fact]
        public void Simpson_IntegraSeno()
        {
            Cerca(2.0, Integrales.Simpson(Math.Sin, 0, Math.PI, 200), 1e-6);
        }

        [Fact]
        public void IntegralDoble_Producto()
        {
            // ∬ x·y sobre [0,2]×[0,3] = (2²/2)(3²/2) = 9
            Cerca(9.0, Integrales.Doble((x, y) => x * y, 0, 2, 0, 3), 1e-9);
        }

        [Fact]
        public void IntegralTriple_Suma()
        {
            // ∭ (x+y+z) sobre el cubo unidad = 1.5
            Cerca(1.5, Integrales.Triple((x, y, z) => x + y + z, 0, 1, 0, 1, 0, 1), 1e-9);
        }

        [Fact]
        public void IntegralSuperficie_PlanoInclinado()
        {
            // Área del plano z = x + y sobre el cuadrado unidad = √3
            Cerca(Math.Sqrt(3), Integrales.Superficie((x, y, z) => 1.0, (x, y) => x + y, 0, 1, 0, 1), 1e-6);
        }

        [Fact]
        public void Modelo_GradienteAnaliticoCoincideConNumerico()
        {
            ModeloConsumo m = new(new ParametrosModelo(2.0, 10.0, 0.05));

            var a = m.Gradiente(10.5, 0.6, 30.0);
            var n = m.GradienteNumerico(10.5, 0.6, 30.0);

            Cerca(a.Dt, n.Dt, 1e-5);
            Cerca(a.Do, n.Do, 1e-5);
            Cerca(a.DT, n.DT, 1e-5);
        }

        [Fact]
        public void Modelo_PotenciaMaximaAlMediodiaConPlenaOcupacion()
        {
            ModeloConsumo m = new(new ParametrosModelo(2.0, 10.0, 0.05));

            Cerca(12.0, m.Potencia(14, 1.0, 24.0), 1e-9);   // P0 + PMax (h(14) = 1)
            Cerca(2.0, m.Potencia(2, 1.0, 24.0), 1e-9);     // h(2) = 0 → solo P0
        }

        [Fact]
        public void Modelo_EnergiaConstanteEsPotenciaPorHoras()
        {
            ModeloConsumo m = new(new ParametrosModelo(2.0, 10.0, 0.05));

            double kwh = m.EnergiaKwh(_ => 0.0, _ => 24.0, 0, 24);

            Cerca(48.0, kwh, 1e-6);
        }

        [Fact]
        public void Modelo_PorZonaCalibraConDispositivosEncendidos()
        {
            var disp = new[]
            {
                new Dispositivo(1, 1, "A", "", "Encendido", 2000),
                new Dispositivo(2, 1, "B", "", "Apagado", 9000)
            };

            ModeloConsumo m = ModeloConsumo.PorZona(disp);

            Cerca(2.0, m.Parametros.PMax, 1e-9);
            Cerca(0.3, m.Parametros.P0, 1e-9);
        }

        [Fact]
        public void DensidadEspacial_IntegraALaPotenciaTotal()
        {
            var densidad = ModeloConsumo.DensidadEspacial(8.0, 14, 10);

            Cerca(8.0, Integrales.Doble(densidad, 0, 14, 0, 10, 60), 1e-3);
        }

        [Fact]
        public void Lagrange_IgualaCostosMarginalesYSumaLaMeta()
        {
            double[] w = { 1, 2, 4 };
            double[] topes = { 100, 100, 100 };

            ResultadoLagrange r = Optimizador.DistribuirAhorro(w, topes, 7);

            Assert.True(r.MetaAlcanzable);
            Cerca(7.0, r.Reducciones.Sum(), 1e-9);
            Cerca(4.0, r.Reducciones[0], 1e-9);
            Cerca(2.0, r.Reducciones[1], 1e-9);
            Cerca(1.0, r.Reducciones[2], 1e-9);
            Cerca(8.0, r.Lambda, 1e-9);
            for (int i = 0; i < 3; i++)
            {
                Cerca(r.Lambda, 2 * w[i] * r.Reducciones[i], 1e-9);   // ∂L/∂rᵢ = 0
            }
        }

        [Fact]
        public void Lagrange_RespetaTopes()
        {
            ResultadoLagrange r = Optimizador.DistribuirAhorro(new double[] { 1, 1 }, new double[] { 1, 10 }, 5);

            Cerca(1.0, r.Reducciones[0], 1e-9);
            Cerca(4.0, r.Reducciones[1], 1e-9);
        }

        [Fact]
        public void Lagrange_MetaImposible_UsaTodosLosTopes()
        {
            ResultadoLagrange r = Optimizador.DistribuirAhorro(new double[] { 1, 1 }, new double[] { 1, 2 }, 50);

            Assert.False(r.MetaAlcanzable);
            Cerca(3.0, r.Reducciones.Sum(), 1e-9);
        }

        [Fact]
        public void Lagrange_PesosInvalidos_Lanza()
        {
            Assert.Throws<ArgumentException>(() => Optimizador.DistribuirAhorro(new double[] { 0, 1 }, new double[] { 1, 1 }, 1));
        }

        [Fact]
        public void CampoFlujo_FronteraYDivergenciaCoinciden()
        {
            CampoFlujo f = CampoFlujo.Lineal(1, 0, 0, 2);   // div F = 3

            double porFrontera = f.FlujoPorFrontera(0, 2, 0, 3);
            double porDivergencia = f.FlujoPorDivergencia(0, 2, 0, 3);

            Cerca(18.0, porFrontera, 1e-6);          // 3 · área(6)
            Cerca(porFrontera, porDivergencia, 1e-4);
        }
    }
}
