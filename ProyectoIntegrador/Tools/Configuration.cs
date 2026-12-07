namespace ProyectoIntegrador.Tools
{
    public static class Configuration
    {
        // Los archivos viven en <carpeta del ejecutable>/Data
        public static string CarpetaDatos = Path.Combine(AppContext.BaseDirectory, "Data");

        public static string InstalacionesPath = Ruta("instalaciones.txt");
        public static string ZonasPath = Ruta("zonas.txt");
        public static string DispositivosPath = Ruta("dispositivos.txt");
        public static string LecturasPath = Ruta("lecturas.txt");
        public static string PreferenciasPath = Ruta("preferencias.txt");
        public static string LogPath = Ruta("log.txt");
        public static string UsuariosPath = Ruta("usuarios.txt");
        public static string MedidoresPath = Ruta("medidores.txt");
        public static char Separator = ';';

        // Medidores: minutos hacia atrás en los que se busca consumo para considerarlo "activo"
        public static int VentanaDeteccionMinutos = 5;

        // Costos
        public static decimal TarifaPorKwh = 850m;

        // Alertas: consumo de la lectura / promedio histórico del dispositivo
        public static double RatioMedio = 1.5;
        public static double RatioAlto = 2.0;
        public static double RatioCritico = 3.0;

        private static string Ruta(string archivo)
        {
            try { Directory.CreateDirectory(CarpetaDatos); } catch { /* se reportará al guardar */ }
            return Path.Combine(CarpetaDatos, archivo);
        }
    }
}
