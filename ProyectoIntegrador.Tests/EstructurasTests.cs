using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Estructuras;

namespace ProyectoIntegrador.Tests
{
    public class EstructurasTests
    {
        [Fact]
        public void ColaAlertas_SaleLaMasSeveraPrimero()
        {
            ColaAlertas cola = new();
            DateTime t = new(2026, 1, 1, 8, 0, 0);
            cola.Encolar(new Alerta { Severidad = Severidad.Baja, FechaHora = t, Mensaje = "baja" });
            cola.Encolar(new Alerta { Severidad = Severidad.Critica, FechaHora = t.AddMinutes(5), Mensaje = "critica" });
            cola.Encolar(new Alerta { Severidad = Severidad.Alta, FechaHora = t.AddMinutes(1), Mensaje = "alta" });

            Assert.True(cola.TryDesencolar(out Alerta? a1));
            Assert.Equal("critica", a1!.Mensaje);
            Assert.True(cola.TryDesencolar(out Alerta? a2));
            Assert.Equal("alta", a2!.Mensaje);
            Assert.True(cola.TryDesencolar(out Alerta? a3));
            Assert.Equal("baja", a3!.Mensaje);
            Assert.False(cola.TryDesencolar(out _));
        }

        [Fact]
        public void ColaAlertas_MismaSeveridad_SaleLaMasAntigua()
        {
            ColaAlertas cola = new();
            DateTime t = new(2026, 1, 1);
            cola.Encolar(new Alerta { Severidad = Severidad.Alta, FechaHora = t.AddHours(2), Mensaje = "nueva" });
            cola.Encolar(new Alerta { Severidad = Severidad.Alta, FechaHora = t, Mensaje = "vieja" });

            cola.TryDesencolar(out Alerta? primera);
            Assert.Equal("vieja", primera!.Mensaje);
        }

        [Fact]
        public void ColaAlertas_SnapshotOrdenadoYSinConsumir()
        {
            ColaAlertas cola = new();
            DateTime t = new(2026, 1, 1);
            cola.Encolar(new Alerta { Severidad = Severidad.Media, FechaHora = t, Mensaje = "m" });
            cola.Encolar(new Alerta { Severidad = Severidad.Critica, FechaHora = t, Mensaje = "c" });
            cola.Encolar(new Alerta { Severidad = Severidad.Baja, FechaHora = t, Mensaje = "b" });

            List<Alerta> snap = cola.Snapshot();

            Assert.Equal(new[] { "c", "m", "b" }, snap.Select(a => a.Mensaje));
            Assert.Equal(3, cola.Count);
        }

        [Fact]
        public void ColaEventos_EsFifo()
        {
            ColaEventos<int> cola = new();
            cola.Encolar(1);
            cola.Encolar(2);

            Assert.True(cola.TryDesencolar(out int a));
            Assert.True(cola.TryDesencolar(out int b));
            Assert.Equal(1, a);
            Assert.Equal(2, b);
            Assert.Equal(0, cola.Count);
        }
    }
}
