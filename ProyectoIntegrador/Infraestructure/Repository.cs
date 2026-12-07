using System.Collections.Generic;
using System.Linq;
using ProyectoIntegrador.Contracts;
using ProyectoIntegrador.Persistence;

namespace ProyectoIntegrador.Infraestructure
{
    public class Repository<T, E> : IUnidOfWork, IRepository<T, E> where T : class, IFactory<T>, IEntity<E>, ISerialize<T>
    {
        private List<T> _cache;
        private DataStore<T> _store;

        public Repository(string path)
        {
            _store = new DataStore<T>(path);
            _cache = _store.LoadAll().ToList();
        }

        public void Add(T entity)
        {
            _cache.Add(entity);
        }

        public void Delete(E id)
        {
            T entity = GetById(id);
            if (entity != null)
            {
                _cache.Remove(entity);
            }
        }

        public T GetById(E id)
        {
            return _cache.FirstOrDefault(d => d.Id != null && d.Id.Equals(id))!;
        }

        public IEnumerable<T> GetAll()
        {
            return _cache;
        }

        public void Update(T entity)
        {
            int index = _cache.FindIndex(d => d.Id != null && d.Id.Equals(entity.Id));
            if (index != -1)
            {
                _cache[index] = entity;
            }
        }

        public bool Exist(E id)
        {
            return _cache.Exists(d => d.Id != null && d.Id.Equals(id));
        }

        public void Commit()
        {
            _store.SaveAll(_cache);
        }
    }
}
