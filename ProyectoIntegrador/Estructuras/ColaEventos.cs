namespace ProyectoIntegrador.Estructuras
{
    public class ColaEventos<T>
    {
       private readonly Queue<T> _cola = new();

        public int Count => _cola.Count;

        public void Encolar(T evento)
        {
            _cola.Enqueue(evento);
        }

        public bool TryDesencolar(out T? evento)
        {
            if (_cola.Count == 0)
            {
                evento = default;
                return false;
            }

            evento = _cola.Dequeue();
            return true;
        }
    }
}
