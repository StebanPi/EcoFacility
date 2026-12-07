using ProyectoIntegrador.Matematica;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Tests
{
    public class FuncionUsuarioTests
    {
        private static void Cerca(double esperado, double real, double tol = 1e-9)
        {
            Assert.True(Math.Abs(esperado - real) <= tol, $"esperado {esperado}, real {real}");
        }

        private static double Ev(string texto, double t = 0, double o = 0, double temp = 24)
        {
            return FuncionUsuario.Compilar(texto).Evaluar(t, o, temp);
        }

        [Fact]
        public void Aritmetica_RespetaPrecedenciaYParentesis()
        {
            Cerca(14, Ev("2+3*4"));
            Cerca(20, Ev("(2+3)*4"));
            Cerca(2.5, Ev("10/4"));
            Cerca(7, Ev(" 10 - 3 "));
        }

        [Fact]
        public void Potencia_EsAsociativaPorLaDerecha_YElMenosUnarioVaDespues()
        {
            Cerca(512, Ev("2^3^2"));
            Cerca(-4, Ev("-2^2"));
            Cerca(0.5, Ev("2^-1"));
        }

        [Fact]
        public void Variables_TOcT_SeLeenDeLosParametros()
        {
            // t = 2, o = 0.5, T = 20  →  2 + 10·0.5 + 20 = 27
            Cerca(27, Ev("t + 10*o + T", 2, 0.5, 20));
        }

        [Fact]
        public void Funciones_Y_Constantes()
        {
            Cerca(1, Ev("sin(pi/2)"));
            Cerca(1, Ev("ln(e)"));
            Cerca(3, Ev("max(1, min(5, 3))"));
            Cerca(6, Ev("sqrt(16) + abs(-2)"));
            Cerca(8, Ev("pow(2, 3)"));
            Cerca(2, Ev("log(100)"));
        }

        [Fact]
        public void NotacionCientifica_Y_SimbolosMatematicos()
        {
            Cerca(150, Ev("1.5e2"));
            Cerca(0.0015, Ev("1.5e-3"));
            Cerca(6, Ev("2 × 4 − 2"));
        }

        [Fact]
        public void FuncionPorDefecto_DaElMismoResultadoQueElModelo()
        {
            ModeloConsumo modelo = new(new ParametrosModelo(1.5, 10.0, 0.05));
            double esperado = modelo.Potencia(14, 0.8, 29);

            double real = Ev("1.5 + 10*o*(0.5 + 0.5*sin(pi*(t-8)/12)) + 0.05*(T-24)^2", 14, 0.8, 29);

            Cerca(10.75, esperado);
            Cerca(esperado, real);
        }

        [Fact]
        public void ModeloConFuncion_UsaLaFuncion_YElGradienteEsNumerico()
        {
            FuncionUsuario f = FuncionUsuario.Compilar("2*t + 3*o + 0.5*(T-24)^2");
            ModeloConsumo m = new(new ParametrosModelo(1, 1, 1), f.Evaluar);

            Assert.True(m.EsPersonalizado);
            Cerca(2 * 5 + 3 * 0.5 + 0.5 * 16, m.Potencia(5, 0.5, 28));

            var g = m.Gradiente(5, 0.5, 28);
            Cerca(2, g.Dt, 1e-4);
            Cerca(3, g.Do, 1e-4);
            Cerca(4, g.DT, 1e-4);   // ∂/∂T = (T − 24) = 4
        }

        [Fact]
        public void ModeloSinFuncion_NoEsPersonalizado()
        {
            Assert.False(new ModeloConsumo(new ParametrosModelo(1, 1, 1)).EsPersonalizado);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("2+")]
        [InlineData("(2+3")]
        [InlineData("2)")]
        [InlineData("2 3")]
        [InlineData("2o")]
        [InlineData("x + 1")]
        [InlineData("O * 2")]
        [InlineData("foo(1)")]
        [InlineData("sin(1, 2)")]
        [InlineData("max(1)")]
        [InlineData("1.2.3 + 1")]
        [InlineData("1/0")]
        [InlineData("sqrt(t - 30)")]
        [InlineData("ln(o - 1)")]
        public void TextoInvalido_LanzaReglaNegocio(string texto)
        {
            Assert.Throws<ReglaNegocioException>(() => FuncionUsuario.Compilar(texto));
        }

        [Fact]
        public void Campo_UsaLasVariablesXeY()
        {
            FuncionUsuario fx = FuncionUsuario.CompilarCampo("0.8*x");
            FuncionUsuario fy = FuncionUsuario.CompilarCampo("-0.3*y + x^2");

            Cerca(8, fx.EvaluarXY(10, 5));
            Cerca(-1.5 + 4, fy.EvaluarXY(2, 5));
        }

        [Fact]
        public void Campo_ReproduceElCampoLinealPorDefecto()
        {
            // F = (0.8x, -0.3y) → div F = 0.5 y flujo neto = 0.5 · área
            CampoFlujo campo = new(
                FuncionUsuario.CompilarCampo("0.8*x").EvaluarXY,
                FuncionUsuario.CompilarCampo("-0.3*y").EvaluarXY);

            Cerca(0.5, campo.Divergencia(7, 5), 1e-4);
            Cerca(0.5 * 14 * 10, campo.FlujoPorDivergencia(0, 14, 0, 10), 1e-3);
            Cerca(campo.FlujoPorFrontera(0, 14, 0, 10), campo.FlujoPorDivergencia(0, 14, 0, 10), 1e-2);
        }

        [Theory]
        [InlineData("t")]          // en un campo solo existen x e y
        [InlineData("T + 1")]
        [InlineData("o")]
        [InlineData("1/x")]        // indefinida en x = 0
        [InlineData("ln(y)")]      // indefinida en y = 0
        [InlineData("")]
        [InlineData("x +")]
        public void Campo_TextoInvalido_LanzaReglaNegocio(string texto)
        {
            Assert.Throws<ReglaNegocioException>(() => FuncionUsuario.CompilarCampo(texto));
        }

        [Theory]
        [InlineData("x")]          // en el modelo solo existen t, o, T
        [InlineData("y + 1")]
        public void Modelo_NoReconoceLasVariablesDelCampo(string texto)
        {
            Assert.Throws<ReglaNegocioException>(() => FuncionUsuario.Compilar(texto));
        }

        [Fact]
        public void TextoDemasiadoLargo_SeRechaza()
        {
            string largo = string.Join("+", Enumerable.Repeat("1", FuncionUsuario.LargoMaximo));
            Assert.Throws<ReglaNegocioException>(() => FuncionUsuario.Compilar(largo));
        }
    }
}
