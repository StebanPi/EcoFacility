
namespace ProyectoIntegrador.Tools
{
    public static class Logger
    {
        public static string? RutaOverride { get; set; }

        public static event Action<string>? Mensaje;

        public static void Info(string texto) => Escribir("INFO", texto);

        public static void Error(Exception ex, string contexto = "")
        {
            Escribir("ERROR", $"{contexto} {ex.GetType().Name}: {ex.Message}");
        }

        public static void Advertencia(string texto) => Escribir("WARN", texto);

        private static void Escribir(string nivel, string texto)
        {
            string linea = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{nivel}] {texto}";
            try
            {
                File.AppendAllText(RutaOverride ?? Configuration.LogPath, linea + Environment.NewLine);
                Mensaje?.Invoke(linea);
            }
            catch
            {
            }
        }
    }
}
