using System;
using System.Globalization;
using ProyectoIntegrador.Contracts;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Clases
{
    public class Lectura : IEntity<int>, IFactory<Lectura>, ISerialize<Lectura>
    {
        public int Id { get; set; }
        public int DispositivoId { get; set; }
        public DateTime FechaHora { get; set; } = DateTime.Now;
        public double KwhConsumidos { get; set; }
        public decimal CostoEstimado { get; set; }

        public Lectura()
        {
        }

        public Lectura(int id, int dispositivoId, DateTime fechaHora, double kwhConsumidos, decimal costoEstimado)
        {
            Id = id;
            DispositivoId = dispositivoId;
            FechaHora = fechaHora;
            KwhConsumidos = kwhConsumidos;
            CostoEstimado = costoEstimado;
        }

        public static Lectura Create()
        {
            return new Lectura();
        }

        public static Lectura Create(string textCsv)
        {
            return Deserialize(textCsv);
        }

        public static string Serialize(Lectura obj)
        {
            string fecha = obj.FechaHora.ToString("o");
            return $"{obj.Id}{Configuration.Separator}{obj.DispositivoId}{Configuration.Separator}{fecha}{Configuration.Separator}{obj.KwhConsumidos.ToString(CultureInfo.InvariantCulture)}{Configuration.Separator}{obj.CostoEstimado.ToString(CultureInfo.InvariantCulture)}";
        }

        public static Lectura Deserialize(string textSCV)
        {
            string[] parts = textSCV.Split(Configuration.Separator);
            return new Lectura
            {
                Id = int.Parse(parts[0]),
                DispositivoId = int.Parse(parts[1]),
                FechaHora = DateTime.Parse(parts[2], null, DateTimeStyles.RoundtripKind),
                KwhConsumidos = double.Parse(parts[3], CultureInfo.InvariantCulture),
                CostoEstimado = decimal.Parse(parts[4], CultureInfo.InvariantCulture)
            };
        }

        public override string ToString()
        {
            return $"[{FechaHora:yyyy-MM-dd HH:mm:ss}] Disp #{DispositivoId} - {KwhConsumidos:F2} kWh (${CostoEstimado:N2})";
        }
    }
}
