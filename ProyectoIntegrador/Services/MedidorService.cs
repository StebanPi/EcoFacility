using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Infraestructure;

namespace ProyectoIntegrador.Services
{
    /// <summary>Un medidor por zona y detección de consumo a partir de las lecturas de los dispositivos de la zona.</summary>
    public static class MedidorService
    {
        public static string CodigoPara(int zonaId) => $"MED-{zonaId:000}";

        /// <summary>Crea los medidores que faltan (uno por zona) y elimina los de zonas que ya no existen. Devuelve cuántos creó.</summary>
        public static int AsegurarMedidores(IEnumerable<Zona> zonas, RepositoryMedidor repo)
        {
            List<Zona> lista = zonas.ToList();
            HashSet<int> idsZonas = lista.Select(z => z.Id).ToHashSet();
            int cambios = 0;

            foreach (Medidor huerfano in repo.GetAll().Where(m => !idsZonas.Contains(m.ZonaId)).ToList())
            {
                repo.Delete(huerfano.Id);
                cambios++;
            }

            HashSet<int> conMedidor = repo.GetAll().Select(m => m.ZonaId).ToHashSet();
            int siguienteId = repo.GetAll().Select(m => m.Id).DefaultIfEmpty(0).Max() + 1;
            int creados = 0;

            foreach (Zona z in lista.OrderBy(z => z.Id))
            {
                if (!conMedidor.Contains(z.Id))
                {
                    repo.Add(new Medidor { Id = siguienteId++, ZonaId = z.Id, Codigo = CodigoPara(z.Id), Activo = true, FechaInstalacion = DateTime.Now });
                    creados++;
                }
            }

            if (cambios + creados > 0)
            {
                repo.Commit();
            }
            return creados;
        }

        /// <summary>
        /// Estado de cada medidor (clave = id de zona). Hay consumo si en la ventana (ahora − ventana, ahora]
        /// algún dispositivo de la zona registró kWh. Si además hay una alerta activa en la zona, el estado es Alerta.
        /// </summary>
        public static Dictionary<int, LecturaMedidor> Evaluar(IEnumerable<Medidor> medidores, IEnumerable<Dispositivo> dispositivos,
            IEnumerable<Lectura> lecturas, DateTime ahora, TimeSpan ventana, ISet<int>? zonasConAlerta = null)
        {
            Dictionary<int, int> zonaDeDispositivo = new();
            foreach (Dispositivo d in dispositivos)
            {
                zonaDeDispositivo[d.Id] = d.ZonaId;
            }

            Dictionary<int, double> acumulado = new();
            Dictionary<int, double> enVentana = new();
            Dictionary<int, DateTime> ultima = new();
            DateTime desde = ahora - ventana;

            foreach (Lectura l in lecturas)
            {
                if (!zonaDeDispositivo.TryGetValue(l.DispositivoId, out int zona))
                {
                    continue;
                }

                acumulado[zona] = acumulado.GetValueOrDefault(zona) + l.KwhConsumidos;
                if (l.FechaHora <= ahora)
                {
                    if (l.FechaHora > desde)
                    {
                        enVentana[zona] = enVentana.GetValueOrDefault(zona) + l.KwhConsumidos;
                    }
                    if (!ultima.TryGetValue(zona, out DateTime previa) || l.FechaHora > previa)
                    {
                        ultima[zona] = l.FechaHora;
                    }
                }
            }

            Dictionary<int, LecturaMedidor> resultado = new();
            foreach (Medidor m in medidores)
            {
                double kwhVentana = enVentana.GetValueOrDefault(m.ZonaId);
                EstadoMedidor estado = !m.Activo ? EstadoMedidor.Inactivo
                    : kwhVentana > 0 ? (zonasConAlerta != null && zonasConAlerta.Contains(m.ZonaId) ? EstadoMedidor.Alerta : EstadoMedidor.ConConsumo)
                    : EstadoMedidor.SinConsumo;

                resultado[m.ZonaId] = new LecturaMedidor(m, estado, kwhVentana, acumulado.GetValueOrDefault(m.ZonaId),
                    ultima.TryGetValue(m.ZonaId, out DateTime u) ? u : null);
            }
            return resultado;
        }

        public static string Texto(EstadoMedidor estado) => estado switch
        {
            EstadoMedidor.ConConsumo => "Con consumo",
            EstadoMedidor.SinConsumo => "Sin consumo",
            EstadoMedidor.Alerta => "Alerta de consumo",
            _ => "Inactivo"
        };
    }
}
