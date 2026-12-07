using ProyectoIntegrador.Clases;

namespace ProyectoIntegrador.Estructuras
{
    /// <summary>
    /// Min-heap (PriorityQueue) de alertas: sale primero la más severa y,
    /// a igual severidad, la más antigua. Enqueue/Dequeue: O(log n).
    /// </summary>
    public class ColaAlertas
    {
        private readonly PriorityQueue<Alerta, (int Prioridad, DateTime Fecha)> _heap = new();
        private readonly object _lock = new();

        public int Count
        {
            get { lock (_lock) { return _heap.Count; } }
        }

        public void Encolar(Alerta alerta)
        {
            lock (_lock)
            {
                _heap.Enqueue(alerta, (-(int)alerta.Severidad, alerta.FechaHora));
            }
        }

        public bool TryDesencolar(out Alerta? alerta)
        {
            lock (_lock)
            {
                if (_heap.TryDequeue(out Alerta? a, out _))
                {
                    alerta = a;
                    return true;
                }
            }
            alerta = null;
            return false;
        }

        public Alerta? Peek()
        {
            lock (_lock)
            {
                return _heap.TryPeek(out Alerta? a, out _) ? a : null;
            }
        }

        /// <summary>Copia ordenada por prioridad (sin alterar la cola).</summary>
        public List<Alerta> Snapshot()
        {
            lock (_lock)
            {
                return _heap.UnorderedItems
                    .OrderBy(x => x.Priority)
                    .Select(x => x.Element)
                    .ToList();
            }
        }

        public void Limpiar()
        {
            lock (_lock)
            {
                _heap.Clear();
            }
        }
    }
}
