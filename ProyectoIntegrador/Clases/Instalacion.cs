using ProyectoIntegrador.Contracts;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Clases
{
    public class Instalacion : IEntity<int>, IFactory<Instalacion>, ISerialize<Instalacion>
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Ubicacion { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;

        public Instalacion()
        {
        }

        public Instalacion(int id, string nombre, string ubicacion, string tipo)
        {
            Id = id;
            Nombre = nombre;
            Ubicacion = ubicacion;
            Tipo = tipo;
        }

        public static Instalacion Create()
        {
            return new Instalacion();
        }

        public static Instalacion Create(string textCsv)
        {
            return Deserialize(textCsv);
        }

        public static string Serialize(Instalacion obj)
        {
            return $"{obj.Id}{Configuration.Separator}{obj.Nombre}{Configuration.Separator}{obj.Ubicacion}{Configuration.Separator}{obj.Tipo}";
        }

        public static Instalacion Deserialize(string textSCV)
        {
            string[] parts = textSCV.Split(Configuration.Separator);
            return new Instalacion
            {
                Id = int.Parse(parts[0]),
                Nombre = parts[1],
                Ubicacion = parts[2],
                Tipo = parts[3]
            };
        }

        public override string ToString()
        {
            return $"{Nombre} ({Tipo})";
        }
    }
}
