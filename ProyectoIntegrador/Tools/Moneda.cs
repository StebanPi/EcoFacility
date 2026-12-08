using System.Globalization;
namespace ProyectoIntegrador.Tools
{
    public static class Moneda
    {
        public static readonly NumberFormatInfo Formato = new NumberFormatInfo
        {
            CurrencySymbol = "$",
            CurrencyDecimalDigits = 0,
            CurrencyGroupSeparator = ".",
            CurrencyDecimalSeparator = ",",
            CurrencyPositivePattern = 2,
            CurrencyNegativePattern = 9
        };

        public static string Cop(decimal valor)
        {
            return valor.ToString("C0", Formato);
        }
    }
}
