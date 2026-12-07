using System.Diagnostics;
using System.Text;
using ProyectoIntegrador.Clases;

namespace ProyectoIntegrador.Services
{
    /// <summary>Compara algoritmos propios contra los de la biblioteca (útil en la sustentación).</summary>
    public static class BenchmarkService
    {
        public static string Comparar(IReadOnlyList<Lectura> lecturas)
        {
            int n = lecturas.Count;
            if (n < 2)
            {
                return "Se necesitan al menos 2 lecturas para comparar.";
            }

            Stopwatch sw = Stopwatch.StartNew();
            List<Lectura> ordenadas = HistoricoService.OrdenarPorFecha(lecturas);
            double msMerge = sw.Elapsed.TotalMilliseconds;

            Lectura[] copia = lecturas.ToArray();
            sw.Restart();
            Array.Sort(copia, (a, b) => a.FechaHora.CompareTo(b.FechaHora));
            double msArray = sw.Elapsed.TotalMilliseconds;

            DateTime objetivo = ordenadas[n / 2].FechaHora;
            const int repeticiones = 2000;

            sw.Restart();
            for (int i = 0; i < repeticiones; i++)
            {
                HistoricoService.PrimerIndiceDesde(ordenadas, objetivo);
            }
            double usBinaria = sw.Elapsed.TotalMilliseconds * 1000.0 / repeticiones;

            sw.Restart();
            for (int i = 0; i < repeticiones; i++)
            {
                ordenadas.FindIndex(l => l.FechaHora >= objetivo);
            }
            double usLineal = sw.Elapsed.TotalMilliseconds * 1000.0 / repeticiones;

            StringBuilder sb = new();
            sb.AppendLine($"Elementos: {n:N0}");
            sb.AppendLine();
            sb.AppendLine("ORDENAMIENTO por fecha");
            sb.AppendLine($"  Merge Sort propio O(n log n): {msMerge:F2} ms");
            sb.AppendLine($"  Array.Sort (introsort):       {msArray:F2} ms");
            sb.AppendLine();
            sb.AppendLine("BÚSQUEDA de una fecha (promedio)");
            sb.AppendLine($"  Binaria O(log n): {usBinaria:F2} µs");
            sb.AppendLine($"  Lineal  O(n):     {usLineal:F2} µs");
            return sb.ToString();
        }
    }
}
