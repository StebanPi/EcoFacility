using System.Text;
using ProyectoIntegrador.Contracts;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Persistence
{
    public class DataStore<T> : IDataStore<T> where T : class, IFactory<T>, ISerialize<T>
    {
        private readonly string _path;

        /// <summary>Líneas que no se pudieron leer en la última carga.</summary>
        public int LineasInvalidas { get; private set; }

        public DataStore(string path)
        {
            _path = path;
        }

        public IEnumerable<T> LoadAll()
        {
            List<T> list = new();
            LineasInvalidas = 0;

            if (!File.Exists(_path))
            {
                return list;
            }

            int numero = 0;
            foreach (string linea in File.ReadLines(_path))
            {
                numero++;
                if (string.IsNullOrWhiteSpace(linea))
                {
                    continue;
                }

                try
                {
                    list.Add(T.Create(linea));
                }
                catch (Exception ex) when (ex is FormatException || ex is IndexOutOfRangeException || ex is OverflowException || ex is ArgumentException)
                {
                    LineasInvalidas++;
                    Logger.Advertencia($"{Path.GetFileName(_path)} línea {numero} ignorada ({ex.GetType().Name}): {linea}");
                }
            }

            return list;
        }

        /// <summary>Escritura atómica: se escribe a un temporal y luego se reemplaza el archivo.</summary>
        public void SaveAll(IEnumerable<T> list)
        {
            StringBuilder sb = new();
            foreach (T item in list)
            {
                sb.AppendLine(T.Serialize(item));
            }

            string tmp = _path + ".tmp";
            try
            {
                string? carpeta = Path.GetDirectoryName(Path.GetFullPath(_path));
                if (!string.IsNullOrEmpty(carpeta))
                {
                    Directory.CreateDirectory(carpeta);
                }
                File.WriteAllText(tmp, sb.ToString(), Encoding.UTF8);
                File.Move(tmp, _path, true);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Logger.Error(ex, $"DataStore.SaveAll({_path})");
                throw;
            }
        }
    }
}
