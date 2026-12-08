using System;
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

        public static Lectura Create(string text)
        {
            return Deserialize(text);
        }

        public static string Serialize(Lectura obj)
        {
            string fecha = obj.FechaHora.ToString("o");
            return $"{obj.Id}{Configuration.Separator}{obj.DispositivoId}{Configuration.Separator}{fecha}{Configuration.Separator}{obj.KwhConsumidos.ToString()}{Configuration.Separator}{obj.CostoEstimado.ToString()}";
        }

        public static Lectura Deserialize(string text)
        {
            string[] parts = text.Split(Configuration.Separator);
            return new Lectura
            {
                Id = int.Parse(parts[0]),
                DispositivoId = int.Parse(parts[1]),
                FechaHora = DateTime.Parse(parts[2]),
                KwhConsumidos = double.Parse(parts[3]),
                CostoEstimado = decimal.Parse(parts[4])
            };
        }

        public override string ToString()
        {
            return $"[{FechaHora:yyyy-MM-dd HH:mm:ss}] Disp #{DispositivoId} - {KwhConsumidos:F2} kWh (${CostoEstimado:N2})";
        }
    }
}
