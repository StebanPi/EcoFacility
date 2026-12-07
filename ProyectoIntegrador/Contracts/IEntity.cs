namespace ProyectoIntegrador.Contracts
{
    public interface IEntity<TId>
    {
        TId Id { get; }
    }
}
