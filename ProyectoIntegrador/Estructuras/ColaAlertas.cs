using ProyectoIntegrador.Clases;

namespace ProyectoIntegrador.Estructuras
{
    public class ColaAlertas
    {
        private readonly List<Alerta> _alertas = new();

        public int Count => _alertas.Count;

        public void Encolar(Alerta alerta)
        {
            _alertas.Add(alerta);
        }

        public bool TryDesencolar(out Alerta? alerta)
        {
            alerta = ObtenerMasUrgente();
            if (alerta == null)
                return false;

            _alertas.Remove(alerta);
            return true;
        }

        public Alerta? Peek()
        {
            return ObtenerMasUrgente();
        }

        public List<Alerta> Snapshot()
        {
            return OrdenarAlertas().ToList();
        }

        public void Limpiar()
        {
            _alertas.Clear();
        }

        private IEnumerable<Alerta> OrdenarAlertas()
        {
            return _alertas
                .OrderByDescending(a => (int)a.Severidad)
                .ThenBy(a => a.FechaHora);
        }

        private Alerta? ObtenerMasUrgente()
        {
            return OrdenarAlertas().FirstOrDefault();
        }
    }
}