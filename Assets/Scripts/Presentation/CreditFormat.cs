using System.Globalization;

namespace SlotGame.Presentation
{
    /// <summary>One place that defines how credit amounts are written.</summary>
    public static class CreditFormat
    {
        public static string Format(long credits) => credits.ToString("N0", CultureInfo.InvariantCulture);
    }
}
