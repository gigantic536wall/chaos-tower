namespace ChaosTower.Core.Utils
{
    // Allocation-free number formatting into a char buffer (for TMP_Text.SetCharArray). Russian style for now:
    // decimal comma, "м" after a space; Ф5 localization will pass the separator and unit.
    public static class NumberFormat
    {
        public const int HeightBufferSize = 16;

        // 1425 cm → "14,2 м" at start (floored to decimetres: never show more than was reached). Returns the end index,
        // which is the length when start = 0.
        public static int WriteHeight(int centimeters, char[] buffer, int start = 0, char decimalSeparator = ',', string unit = "м")
        {
            if (centimeters < 0)
                centimeters = 0;
            int decimeters = centimeters / 10;
            int length = WriteInt(decimeters / 10, buffer, start);
            buffer[length++] = decimalSeparator;
            buffer[length++] = (char)('0' + decimeters % 10);
            buffer[length++] = ' ';
            for (int i = 0; i < unit.Length; i++)
                buffer[length++] = unit[i];
            return length;
        }

        // Non-negative integer at start; returns the end index.
        public static int WriteInt(int value, char[] buffer, int start)
        {
            if (value < 0)
                value = 0;
            int digits = 1;
            for (int v = value; v >= 10; v /= 10)
                digits++;
            for (int i = digits - 1; i >= 0; i--)
            {
                buffer[start + i] = (char)('0' + value % 10);
                value /= 10;
            }
            return start + digits;
        }
    }
}
