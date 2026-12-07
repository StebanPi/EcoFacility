namespace ProyectoIntegrador.Estructuras
{
    /// <summary>Cola FIFO segura para hilos (productor: simulador, consumidor: procesador).</summary>
    public class ColaEventos<T>
    {
        private readonly Queue<T> _cola = new();
        private readonly object _lock = new();

        public int Count
        {
            get { lock (_lock) { return _cola.Count; } }
        }

        public void Encolar(T evento)
        {
            lock (_lock)
            {
                _cola.Enqueue(evento);
            }
        }

        public bool TryDesencolar(out T? evento)
        {
            lock (_lock)
            {
                if (_cola.TryDequeue(out T? e))
                {
                    evento = e;
                    return true;
                }
            }
            evento = default;
            return false;
        }
    }
}
