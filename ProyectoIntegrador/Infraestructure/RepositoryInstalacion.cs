using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Infraestructure
{
    public class RepositoryInstalacion : Repository<Instalacion, int>
    {
        private readonly Func<int, bool> _tieneZonas;

        public RepositoryInstalacion() : base(Configuration.InstalacionesPath)
        {
            _tieneZonas = id => new RepositoryZona().GetAll().Any(z => z.InstalacionId == id);
        }

        public RepositoryInstalacion(string path, Func<int, bool>? tieneZonas = null) : base(path)
        {
            _tieneZonas = tieneZonas ?? (_ => false);
        }

        public void Guardar(Instalacion instalacion)
        {
            if (string.IsNullOrWhiteSpace(instalacion.Nombre))
            {
                throw new InvalidOperationException("La instalación debe tener un nombre.");
            }

            if (Exist(instalacion.Id))
            {
                Update(instalacion);
            }
            else
            {
                Add(instalacion);
            }
            Commit();
        }

        public void Eliminar(int id)
        {
            if (_tieneZonas(id))
            {
                throw new InvalidOperationException("No se puede eliminar la instalación: aún tiene zonas registradas. Elimine primero sus zonas.");
            }
            Delete(id);
            Commit();
        }
    }
}
