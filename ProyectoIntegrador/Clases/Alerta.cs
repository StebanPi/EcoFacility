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
        public int DispositivoId { get; set; }
        public int ZonaId { get; set; }
        public Severidad Severidad { get; set; }
        public string? Mensaje { get; set; }
        public DateTime FechaHora { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return $"[{Severidad}] {FechaHora:HH:mm:ss} Disp #{DispositivoId} (Zona {ZonaId}): {Mensaje}";
        }
    }
}