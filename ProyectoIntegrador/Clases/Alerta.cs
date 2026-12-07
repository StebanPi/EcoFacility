namespace ProyectoIntegrador.Clases
{
    public enum Severidad
    {
        Baja = 1,
        Media = 2,
        Alta = 3,
        Critica = 4
    }

    public class Alerta
    {
        public int DispositivoId { get; init; }
        public int ZonaId { get; init; }
        public Severidad Severidad { get; init; }
        public string Mensaje { get; init; } = string.Empty;
        public DateTime FechaHora { get; init; } = DateTime.Now;

        public override string ToString()
        {
            return $"[{Severidad}] {FechaHora:HH:mm:ss} Disp #{DispositivoId} (Zona {ZonaId}): {Mensaje}";
        }
    }
}
