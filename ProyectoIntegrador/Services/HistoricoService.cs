using ProyectoIntegrador.Clases;

namespace ProyectoIntegrador.Services
{
    /// <summary>Ordenamiento (Merge Sort propio), búsqueda binaria y clasificación de históricos.</summary>
    public static class HistoricoService
    {
        // ---------- Ordenamiento: O(n log n), estable ----------
        public static List<Lectura> Ordenar(IEnumerable<Lectura> datos, Comparison<Lectura> comparador)
        {
            Lectura[] arr = datos.ToArray();
            if (arr.Length < 2)
            {
                return arr.ToList();
            }

            Lectura[] tmp = new Lectura[arr.Length];
            MergeSort(arr, tmp, 0, arr.Length - 1, comparador);
            return arr.ToList();
        }

        public static List<Lectura> OrdenarPorFecha(IEnumerable<Lectura> datos)
        {
            return Ordenar(datos, (a, b) => a.FechaHora.CompareTo(b.FechaHora));
        }

        public static List<Lectura> OrdenarPorKwh(IEnumerable<Lectura> datos, bool descendente = false)
        {
            return Ordenar(datos, (a, b) =>
                descendente ? b.KwhConsumidos.CompareTo(a.KwhConsumidos) : a.KwhConsumidos.CompareTo(b.KwhConsumidos));
        }

        private static void MergeSort(Lectura[] a, Lectura[] t, int lo, int hi, Comparison<Lectura> cmp)
        {
            if (lo >= hi)
            {
                return;
            }

            int mid = lo + (hi - lo) / 2;
            MergeSort(a, t, lo, mid, cmp);
            MergeSort(a, t, mid + 1, hi, cmp);

            int i = lo, j = mid + 1, k = lo;
            while (i <= mid && j <= hi)
            {
                t[k++] = cmp(a[i], a[j]) <= 0 ? a[i++] : a[j++];
            }
            while (i <= mid) t[k++] = a[i++];
            while (j <= hi) t[k++] = a[j++];

            Array.Copy(t, lo, a, lo, hi - lo + 1);
        }

        // ---------- Búsqueda binaria: O(log n). La lista DEBE estar ordenada por fecha ----------
        /// <summary>Índice de la primera lectura con FechaHora >= fecha (Count si no hay).</summary>
        public static int PrimerIndiceDesde(IReadOnlyList<Lectura> ordenadaPorFecha, DateTime fecha)
        {
            int lo = 0, hi = ordenadaPorFecha.Count;
            while (lo < hi)
            {
                int mid = lo + (hi - lo) / 2;
                if (ordenadaPorFecha[mid].FechaHora < fecha)
                {
                    lo = mid + 1;
                }
                else
                {
                    hi = mid;
                }
            }
            return lo;
        }

        public static List<Lectura> FiltrarRango(IReadOnlyList<Lectura> ordenadaPorFecha, DateTime desde, DateTime hasta)
        {
            List<Lectura> resultado = new();
            for (int i = PrimerIndiceDesde(ordenadaPorFecha, desde);
                 i < ordenadaPorFecha.Count && ordenadaPorFecha[i].FechaHora <= hasta;
                 i++)
            {
                resultado.Add(ordenadaPorFecha[i]);
            }
            return resultado;
        }

        // ---------- Agrupación y clasificación ----------
        public static Dictionary<int, List<Lectura>> AgruparPorDispositivo(IEnumerable<Lectura> datos)
        {
            Dictionary<int, List<Lectura>> grupos = new();
            foreach (Lectura l in datos)
            {
                if (!grupos.TryGetValue(l.DispositivoId, out List<Lectura>? lista))
                {
                    lista = new List<Lectura>();
                    grupos[l.DispositivoId] = lista;
                }
                lista.Add(l);
            }
            return grupos;
        }

        /// <summary>Clasifica en "Bajo" (&lt; 50% del promedio), "Normal" y "Alto" (&gt; 150%).</summary>
        public static Dictionary<string, List<Lectura>> ClasificarPorNivel(IReadOnlyCollection<Lectura> datos)
        {
            Dictionary<string, List<Lectura>> r = new()
            {
                ["Bajo"] = new List<Lectura>(),
                ["Normal"] = new List<Lectura>(),
                ["Alto"] = new List<Lectura>()
            };

            if (datos.Count == 0)
            {
                return r;
            }

            double promedio = datos.Average(l => l.KwhConsumidos);
            foreach (Lectura l in datos)
            {
                string nivel = l.KwhConsumidos < promedio * 0.5 ? "Bajo"
                             : l.KwhConsumidos > promedio * 1.5 ? "Alto"
                             : "Normal";
                r[nivel].Add(l);
            }
            return r;
        }
    }
}
