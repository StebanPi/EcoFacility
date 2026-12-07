using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Infraestructure;

namespace ProyectoIntegrador.Services
{
    /// <summary>Datos de demostración: 2 instalaciones, 7 zonas y sus dispositivos.</summary>
    public static class DatosDemo
    {
        public static (int Instalaciones, int Zonas, int Dispositivos) Sembrar(
            RepositoryInstalacion instalaciones, RepositoryZona zonas, RepositoryDispositivo dispositivos,
            RepositoryMedidor? medidores = null)
        {
            instalaciones.Add(new Instalacion(1, "Edificio de Sistemas", "Sede Norte", "Edificio académico"));
            instalaciones.Add(new Instalacion(2, "Bloque de Ingeniería", "Sede Sur", "Edificio académico"));

            (int Id, int Inst, string Nombre, string Tipo, double X, double Y, double W, double H, int Cap)[] zs =
            {
                (1, 1, "Laboratorio de Cómputo 1", "Laboratorio de Cómputo", 4, 4, 14, 10, 30),
                (2, 1, "Laboratorio de Cómputo 2", "Laboratorio de Cómputo", 22, 4, 14, 10, 30),
                (3, 1, "Laboratorio de Redes", "Laboratorio de Cómputo", 40, 4, 12, 10, 24),
                (4, 1, "Sala de Servidores", "Centro de datos", 56, 4, 8, 10, 4),
                (5, 2, "Laboratorio de Cómputo 3", "Laboratorio de Cómputo", 4, 26, 14, 10, 35),
                (6, 2, "Aula de Simulación", "Laboratorio de Cómputo", 22, 26, 16, 10, 40),
                (7, 2, "Biblioteca Digital", "Sala de estudio", 42, 26, 18, 10, 50)
            };

            foreach (var z in zs)
            {
                zonas.Add(new Zona(z.Id, z.Inst, z.Nombre, z.Tipo)
                {
                    X = z.X, Y = z.Y, Ancho = z.W, Alto = z.H, Capacidad = z.Cap
                });
            }

            int nDisp = 0;
            foreach (var z in zs)
            {
                if (z.Id == 4)
                {
                    dispositivos.Add(new Dispositivo(z.Id * 10 + 1, z.Id, "Servidores rack", "Equipos", "Encendido", 2500));
                    dispositivos.Add(new Dispositivo(z.Id * 10 + 2, z.Id, "Aire de precisión", "Climatización", "Encendido", 3000));
                    dispositivos.Add(new Dispositivo(z.Id * 10 + 3, z.Id, "UPS", "Energía", "Encendido", 400));
                    nDisp += 3;
                    continue;
                }

                dispositivos.Add(new Dispositivo(z.Id * 10 + 1, z.Id, "Bloque de PCs", "Equipos", "Encendido", 4500));
                dispositivos.Add(new Dispositivo(z.Id * 10 + 2, z.Id, "Aire acondicionado", "Climatización", "Encendido", 3500));
                dispositivos.Add(new Dispositivo(z.Id * 10 + 3, z.Id, "Iluminación LED", "Iluminación", "Encendido", 600));
                dispositivos.Add(new Dispositivo(z.Id * 10 + 4, z.Id, "Proyector", "Audiovisual", z.Id == 7 ? "Apagado" : "Encendido", 300));
                nDisp += 4;
            }

            instalaciones.Commit();
            zonas.Commit();
            dispositivos.Commit();
            if (medidores != null)
            {
                MedidorService.AsegurarMedidores(zonas.GetAll(), medidores);
            }
            return (2, zs.Length, nDisp);
        }
    }
}
