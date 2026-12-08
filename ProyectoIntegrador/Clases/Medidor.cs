using ProyectoIntegrador.Contracts;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Clases
{
    public enum EstadoMedidor
    {
        Inactivo,
        SinConsumo,
        ConConsumo,
        Alerta
    }

    public class Medidor : IEntity<int>, IFactory<Medidor>, ISerialize<Medidor>
    {
        public int Id { get; set; }
        public int ZonaId { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
        public DateTime FechaInstalacion { get; set; } = DateTime.Now;

        public static Medidor Create()
        {
            return new Medidor();
        }

        public static Medidor Create(string text)
        {
            return Deserialize(text);
        }

        public static string Serialize(Medidor m)
        {
            char s = Configuration.Separator;
            return $"{m.Id}{s}{m.ZonaId}{s}{m.Codigo}{s}{m.Activo}{s}{m.FechaInstalacion.ToString("o")}";
        }

        public static Medidor Deserialize(string text)
        {
            string[] p = text.Split(Configuration.Separator);
            return new Medidor
            {
                Id = int.Parse(p[0]),
                ZonaId = int.Parse(p[1]),
                Codigo = p[2],
                Activo = bool.Parse(p[3]),
                FechaInstalacion = DateTime.Parse(p[4])
            };
        }

        public override string ToString()
        {
            return $"{Codigo} (zona {ZonaId})";
        }
    }

    public record LecturaMedidor(Medidor Medidor, EstadoMedidor Estado, double KwhVentana, double KwhAcumulado, DateTime? UltimaLectura);
}
