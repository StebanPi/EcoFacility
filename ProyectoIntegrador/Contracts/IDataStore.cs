using System.Collections.Generic;

namespace ProyectoIntegrador.Contracts
{
    public interface IDataStore<T>
    {
        IEnumerable<T> LoadAll();
        void SaveAll(IEnumerable<T> list);
    }
}
