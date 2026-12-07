using ProyectoIntegrador.Contracts;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Clases
{
    public class Dispositivo : IEntity<int>, IFactory<Dispositivo>, ISerialize<Dispositivo>
    {
        public int Id { get; set; }
        public int ZonaId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Estado { get; set; } = "Encendido";
        public double ConsumoWatts { get; set; }

        public Dispositivo()
        {
        }

        public Dispositivo(int id, int zonaId, string nombre, string tipo, string estado, double consumoWatts)
        {
            Id = id;
            ZonaId = zonaId;
            Nombre = nombre;
            Tipo = tipo;
            Estado = estado;
            ConsumoWatts = consumoWatts;
        }

        public static Dispositivo Create()
        {
            return new Dispositivo();
        }

        public static Dispositivo Create(string textCsv)
        {
            return Deserialize(textCsv);
        }

        public static string Serialize(Dispositivo obj)
        {
            return $"{obj.Id}{Configuration.Separator}{obj.ZonaId}{Configuration.Separator}{obj.Nombre}{Configuration.Separator}{obj.Tipo}{Configuration.Separator}{obj.Estado}{Configuration.Separator}{obj.ConsumoWatts}";
        }

        public static Dispositivo Deserialize(string textSCV)
        {
            string[] parts = textSCV.Split(Configuration.Separator);
            return new Dispositivo
            {
                Id = int.Parse(parts[0]),
                ZonaId = int.Parse(parts[1]),
                Nombre = parts[2],
                Tipo = parts[3],
                Estado = parts[4],
                ConsumoWatts = double.Parse(parts[5])
            };
        }

        public override string ToString()
        {
            return $"{Nombre} - {Tipo} ({Estado}) - {ConsumoWatts}W";
        }
    }
}
