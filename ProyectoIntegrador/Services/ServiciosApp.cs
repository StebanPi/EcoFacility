using ProyectoIntegrador.Estructuras;

namespace ProyectoIntegrador.Services
{
    /// <summary>Servicios compartidos por toda la aplicación (la cola de alertas sobrevive entre formularios).</summary>
    public static class ServiciosApp
    {
        public static ColaAlertas ColaAlertas { get; } = new ColaAlertas();
        public static AlertaService Alertas { get; } = new AlertaService(ColaAlertas);
    }
}
