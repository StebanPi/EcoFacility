namespace ProyectoIntegrador.Contracts
{
    public interface ISerialize<T>
    {
        static abstract T Deserialize(string textSCV);
        static abstract string Serialize(T obj);
    }
}
