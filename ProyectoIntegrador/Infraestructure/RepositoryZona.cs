using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Infraestructure
{
    public class RepositoryZona : Repository<Zona, int>
    {
        private readonly Func<int, bool> _instalacionExiste;
        private readonly Func<int, bool> _tieneDispositivos;

        public RepositoryZona() : base(Configuration.ZonasPath)
        {
            _instalacionExiste = id => new RepositoryInstalacion().Exist(id);
            _tieneDispositivos = id => new RepositoryDispositivo().GetAll().Any(d => d.ZonaId == id);
        }

        public RepositoryZona(string path, Func<int, bool>? instalacionExiste = null, Func<int, bool>? tieneDispositivos = null) : base(path)
        {
            _instalacionExiste = instalacionExiste ?? (_ => true);
            _tieneDispositivos = tieneDispositivos ?? (_ => false);
        }

        public void Guardar(Zona zona)
        {
            if (string.IsNullOrWhiteSpace(zona.Nombre))
            {
                throw new ReglaNegocioException("La zona debe tener un nombre.");
            }
            if (!_instalacionExiste(zona.InstalacionId))
            {
                throw new ReglaNegocioException($"La instalación #{zona.InstalacionId} no existe.");
            }

            if (Exist(zona.Id))
            {
                // Los formularios antiguos no conocen la geometría: no se debe perder al editar el nombre.
                Zona actual = GetById(zona.Id);
                if (!zona.TieneGeometria)
                {
                    zona.X = actual.X;
                    zona.Y = actual.Y;
                    zona.Ancho = actual.Ancho;
                    zona.Alto = actual.Alto;
                    zona.Capacidad = actual.Capacidad;
                }
                Update(zona);
            }
            else
            {
                Add(zona);
            }
            Commit();
        }

        public void Eliminar(int id)
        {
            if (_tieneDispositivos(id))
            {
                throw new ReglaNegocioException("No se puede eliminar la zona: tiene dispositivos asociados. Elimínelos primero.");
            }
            Delete(id);
            Commit();
        }
    }
}
