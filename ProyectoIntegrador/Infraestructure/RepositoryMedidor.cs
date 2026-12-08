using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Infraestructure
{
    public class RepositoryMedidor : Repository<Medidor, int>
    {
        private readonly Func<int, bool> _zonaExiste;

        public RepositoryMedidor() : base(Configuration.MedidoresPath)
        {
            _zonaExiste = id => new RepositoryZona().Exist(id);
        }

        public RepositoryMedidor(string path, Func<int, bool>? zonaExiste = null) : base(path)
        {
            _zonaExiste = zonaExiste ?? (_ => true);
        }

        public Medidor? PorZona(int zonaId)
        {
            return GetAll().FirstOrDefault(m => m.ZonaId == zonaId);
        }

        public void Guardar(Medidor medidor)
        {
            if (string.IsNullOrWhiteSpace(medidor.Codigo))
            {
                throw new InvalidOperationException("El medidor debe tener un código.");
            }
            if (!_zonaExiste(medidor.ZonaId))
            {
                throw new InvalidOperationException($"La zona #{medidor.ZonaId} no existe.");
            }
            if (GetAll().Any(m => m.ZonaId == medidor.ZonaId && m.Id != medidor.Id))
            {
                throw new InvalidOperationException("Esa zona ya tiene un medidor asignado: solo se permite uno por zona.");
            }

            if (Exist(medidor.Id))
            {
                Update(medidor);
            }
            else
            {
                Add(medidor);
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
