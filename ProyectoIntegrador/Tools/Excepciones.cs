namespace ProyectoIntegrador.Tools
{
    /// <summary>Violación de una regla de integridad (se muestra tal cual al usuario).</summary>
    public class ReglaNegocioException : Exception
    {
        public ReglaNegocioException(string mensaje) : base(mensaje) { }
    }
}
