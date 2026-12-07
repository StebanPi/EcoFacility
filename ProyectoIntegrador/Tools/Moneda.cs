using System.Globalization;

namespace ProyectoIntegrador.Tools
{
    /// <summary>Formato de moneda fijo en pesos colombianos, sin depender de la configuración regional del equipo.</summary>
    public static class Moneda
    {
        public static readonly NumberFormatInfo Formato = new NumberFormatInfo
        {
            CurrencySymbol = "$",
            CurrencyDecimalDigits = 0,
            CurrencyGroupSeparator = ".",
            CurrencyDecimalSeparator = ",",
            CurrencyPositivePattern = 2,   // $ 1.234
            CurrencyNegativePattern = 9    // -$ 1.234
        };

        /// <summary>Ejemplo: 24916772 → "$ 24.916.772".</summary>
        public static string Cop(decimal valor)
        {
            return valor.ToString("C0", Formato);
        }
    }
}
