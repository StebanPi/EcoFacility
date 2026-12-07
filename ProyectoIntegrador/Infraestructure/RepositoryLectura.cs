using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Infraestructure
{
    public class RepositoryLectura : Repository<Lectura, int>
    {
        public RepositoryLectura() : base(Configuration.LecturasPath)
        {
        }

        public RepositoryLectura(string path) : base(path)
        {
        }

        public void Guardar(Lectura lectura)
        {
            if (Exist(lectura.Id))
            {
                Update(lectura);
            }
            else
            {
                Add(lectura);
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
