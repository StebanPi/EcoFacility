using System.Globalization;

namespace ProyectoIntegrador.Tools
{
    /// <summary>Preferencias clave=valor persistidas en archivo (ej. meta de ahorro).</summary>
    public class Preferencias
    {
        private readonly string _path;
        private readonly Dictionary<string, string> _valores = new();

        public static Preferencias Actual { get; } = new Preferencias(Configuration.PreferenciasPath);

        public Preferencias(string path)
        {
            _path = path;
            Cargar();
        }

        public double GetDouble(string clave, double porDefecto)
        {
            return _valores.TryGetValue(clave, out string? v) &&
                   double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out double d)
                ? d : porDefecto;
        }

        public void SetDouble(string clave, double valor)
        {
            _valores[clave] = valor.ToString(CultureInfo.InvariantCulture);
            Guardar();
        }

        private void Cargar()
        {
            try
            {
                if (!File.Exists(_path)) return;
                foreach (string linea in File.ReadAllLines(_path))
                {
                    int i = linea.IndexOf('=');
                    if (i > 0) _valores[linea.Substring(0, i).Trim()] = linea.Substring(i + 1).Trim();
                }
            }
            catch (IOException ex) { Logger.Error(ex, "Preferencias.Cargar"); }
        }

        private void Guardar()
        {
            try
            {
                File.WriteAllLines(_path, _valores.Select(p => $"{p.Key}={p.Value}"));
            }
            catch (IOException ex) { Logger.Error(ex, "Preferencias.Guardar"); }
        }
    }
}
