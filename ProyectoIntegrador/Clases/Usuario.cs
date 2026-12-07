using System.Globalization;
using ProyectoIntegrador.Contracts;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Clases
{
    public static class Roles
    {
        public const string Administrador = "Administrador";
        public const string Usuario = "Usuario";
    }

    public class Usuario : IEntity<int>, IFactory<Usuario>, ISerialize<Usuario>
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Rol { get; set; } = Roles.Usuario;
        public string Sal { get; set; } = string.Empty;
        public string Hash { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public static Usuario Create()
        {
            return new Usuario();
        }

        public static Usuario Create(string textCsv)
        {
            return Deserialize(textCsv);
        }

        public static string Serialize(Usuario u)
        {
            char s = Configuration.Separator;
            return $"{u.Id}{s}{u.NombreUsuario}{s}{u.NombreCompleto}{s}{u.Rol}{s}{u.Sal}{s}{u.Hash}{s}{u.FechaRegistro.ToString("o", CultureInfo.InvariantCulture)}";
        }

        public static Usuario Deserialize(string textSCV)
        {
            string[] p = textSCV.Split(Configuration.Separator);
            return new Usuario
            {
                Id = int.Parse(p[0]),
                NombreUsuario = p[1],
                NombreCompleto = p[2],
                Rol = p[3],
                Sal = p[4],
                Hash = p[5],
                FechaRegistro = DateTime.Parse(p[6], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
            };
        }

        public override string ToString()
        {
            return $"{NombreUsuario} ({Rol})";
        }
    }
}
