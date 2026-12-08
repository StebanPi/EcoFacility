using ProyectoIntegrador.Clases;

namespace ProyectoIntegrador.Tools
{
    public static class Sesion
    {
        public static Usuario? Actual { get; set; }

        public static bool EsAdministrador => Actual?.Rol == Roles.Administrador;

        public static void Cerrar()
        {
            Actual = null;
        }
    }
}
