using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Infraestructure
{
    public class RepositoryUsuario : Repository<Usuario, int>
    {
        public RepositoryUsuario() : base(Configuration.UsuariosPath)
        {
        }

        public RepositoryUsuario(string path) : base(path)
        {
        }

        public Usuario? BuscarPorNombre(string nombreUsuario)
        {
            return GetAll().FirstOrDefault(u => string.Equals(u.NombreUsuario, nombreUsuario, StringComparison.OrdinalIgnoreCase));
        }
    }
}
