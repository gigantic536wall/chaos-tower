using ChaosTower.Core.Utils;

namespace ChaosTower.UI.Localization
{
    // Texts built on screen changes (not per frame): heights with the language's separator and unit.
    public static class UiFormat
    {
        private static readonly char[] Buffer = new char[NumberFormat.HeightBufferSize];

        public static string Height(LocalizationService localization, int centimeters)
        {
            int length = NumberFormat.WriteHeight(centimeters, Buffer, 0,
                localization.Get(UiKeys.DecimalSeparator)[0], localization.Get(UiKeys.Meter));
            return new string(Buffer, 0, length);
        }

        // «Рекорд 23,2 м» / «Best 23.2 m».
        public static string Record(LocalizationService localization, int centimeters) =>
            localization.Get(UiKeys.Record) + " " + Height(localization, centimeters);
    }
}
