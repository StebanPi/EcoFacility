namespace ProyectoIntegrador.Contracts
{
    public interface ISerialize<T>
    {
        static abstract T Deserialize(string text);
        static abstract string Serialize(T obj);
    }
}
