using ProyectoIntegrador.Estructuras;

namespace ProyectoIntegrador.Services
{
    public static class ServiciosApp
    {
        public static ColaAlertas ColaAlertas { get; } = new ColaAlertas();
        public static AlertaService Alertas { get; } = new AlertaService(ColaAlertas);
    }
}
