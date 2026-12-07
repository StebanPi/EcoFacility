using System.Globalization;
using ProyectoIntegrador.Contracts;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Clases
{
    public class Zona : IEntity<int>, IFactory<Zona>, ISerialize<Zona>
    {
        public int Id { get; set; }
        public int InstalacionId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;

        // Geometría en metros dentro del plano del campus (0 = aún sin ubicar)
        public double X { get; set; }
        public double Y { get; set; }
        public double Ancho { get; set; }
        public double Alto { get; set; }
        public int Capacidad { get; set; } = 30;

        public double AreaM2 => Ancho * Alto;
        public bool TieneGeometria => Ancho > 0 && Alto > 0;

        public Zona()
        {
        }

        public Zona(int id, int instalacionId, string nombre, string tipo)
        {
            Id = id;
            InstalacionId = instalacionId;
            Nombre = nombre;
            Tipo = tipo;
        }

        public static Zona Create()
        {
            return new Zona();
        }

        public static Zona Create(string textCsv)
        {
            return Deserialize(textCsv);
        }

        public static string Serialize(Zona obj)
        {
            char s = Configuration.Separator;
            CultureInfo c = CultureInfo.InvariantCulture;
            return $"{obj.Id}{s}{obj.InstalacionId}{s}{obj.Nombre}{s}{obj.Tipo}{s}" +
                   $"{obj.X.ToString(c)}{s}{obj.Y.ToString(c)}{s}{obj.Ancho.ToString(c)}{s}{obj.Alto.ToString(c)}{s}{obj.Capacidad}";
        }

        public static Zona Deserialize(string textSCV)
        {
            string[] parts = textSCV.Split(Configuration.Separator);
            Zona z = new Zona
            {
                Id = int.Parse(parts[0]),
                InstalacionId = int.Parse(parts[1]),
                Nombre = parts[2],
                Tipo = parts[3]
            };

            // Compatibilidad: los archivos antiguos solo traen 4 campos
            if (parts.Length >= 9)
            {
                CultureInfo c = CultureInfo.InvariantCulture;
                z.X = double.Parse(parts[4], c);
                z.Y = double.Parse(parts[5], c);
                z.Ancho = double.Parse(parts[6], c);
                z.Alto = double.Parse(parts[7], c);
                z.Capacidad = int.Parse(parts[8]);
            }
            return z;
        }

        public override string ToString()
        {
            return $"{Nombre} ({Tipo})";
        }
    }
}
