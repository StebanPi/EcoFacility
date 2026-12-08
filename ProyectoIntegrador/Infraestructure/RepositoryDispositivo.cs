using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Infraestructure
{
    public class RepositoryDispositivo : Repository<Dispositivo, int>
    {
        private readonly Func<int, bool> _zonaExiste;

        public RepositoryDispositivo() : base(Configuration.DispositivosPath)
        {
            _zonaExiste = id => new RepositoryZona().Exist(id);
        }

        public RepositoryDispositivo(string path, Func<int, bool>? zonaExiste = null) : base(path)
        {
            _zonaExiste = zonaExiste ?? (_ => true);
        }

        public void Guardar(Dispositivo dispositivo)
        {
            if (dispositivo.ConsumoWatts < 0)
            {
                throw new InvalidOperationException("El consumo en watts no puede ser negativo.");
            }
            if (!_zonaExiste(dispositivo.ZonaId))
            {
                throw new InvalidOperationException($"La zona #{dispositivo.ZonaId} no existe.");
            }

            if (Exist(dispositivo.Id))
            {
                Update(dispositivo);
            }
            else
            {
                Add(dispositivo);
            }
            Commit();
        }

        public void Eliminar(int id)
        {
            Delete(id);
            Commit();
        }
    }
}
