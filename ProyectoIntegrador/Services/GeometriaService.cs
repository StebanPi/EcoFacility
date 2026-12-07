using ProyectoIntegrador.Clases;

namespace ProyectoIntegrador.Services
{
    public static class GeometriaService
    {
        public const double AnchoPlano = 100.0;
        public const double AltoPlano = 60.0;

        /// <summary>
        /// Asigna posición y tamaño por defecto a las zonas que aún no tienen geometría:
        /// una fila por instalación, zonas de 12×8 m separadas 4 m. Devuelve true si cambió algo.
        /// </summary>
        public static bool AsegurarGeometria(IEnumerable<Zona> zonas)
        {
            bool cambio = false;
            List<Zona> lista = zonas.ToList();

            foreach (IGrouping<int, Zona> grupo in lista.GroupBy(z => z.InstalacionId).OrderBy(g => g.Key))
            {
                int fila = grupo.Key;
                int idxInstalacion = lista.Select(z => z.InstalacionId).Distinct().OrderBy(i => i).ToList().IndexOf(fila);
                double y = 4 + idxInstalacion * 16;
                double x = 4;

                foreach (Zona z in grupo.OrderBy(z => z.Id))
                {
                    if (z.TieneGeometria)
                    {
                        x = Math.Max(x, z.X + z.Ancho + 4);
                        continue;
                    }

                    z.Ancho = 12;
                    z.Alto = 8;
                    z.X = x;
                    z.Y = y;
                    x += 16;
                    cambio = true;
                }
            }
            return cambio;
        }
    }
}
