using System.Security.Cryptography;
using System.Text;

namespace ProyectoIntegrador.Tools
{
    /// <summary>Contraseñas con sal aleatoria y PBKDF2-SHA256. Nunca se guarda la contraseña en texto plano.</summary>
    public static class Seguridad
    {
        private const int Iteraciones = 100_000;

        public static string NuevaSal()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
        }

        public static string Hash(string contrasena, string salBase64)
        {
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(contrasena), Convert.FromBase64String(salBase64),
                Iteraciones, HashAlgorithmName.SHA256, 32);
            return Convert.ToBase64String(hash);
        }

        public static bool Verificar(string contrasena, string salBase64, string hashEsperado)
        {
            byte[] calculado = Convert.FromBase64String(Hash(contrasena, salBase64));
            byte[] esperado = Convert.FromBase64String(hashEsperado);
            return CryptographicOperations.FixedTimeEquals(calculado, esperado);
        }
    }
}
