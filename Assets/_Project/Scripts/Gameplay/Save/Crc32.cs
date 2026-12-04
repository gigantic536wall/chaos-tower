namespace ChaosTower.Gameplay.Save
{
    // CRC-32 (IEEE 802.3) of a string's UTF-8 bytes, encoded on the fly without allocations. Detects truncated or
    // damaged saves; it is not protection against cheating.
    public static class Crc32
    {
        private static readonly uint[] Table = BuildTable();

        public static long Compute(string text)
        {
            uint crc = 0xFFFFFFFFu;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c < 0x80)
                {
                    crc = Step(crc, (byte)c);
                }
                else if (c < 0x800)
                {
                    crc = Step(crc, (byte)(0xC0 | (c >> 6)));
                    crc = Step(crc, (byte)(0x80 | (c & 0x3F)));
                }
                else
                {
                    // Surrogates are encoded one by one: the save format only needs a stable checksum.
                    crc = Step(crc, (byte)(0xE0 | (c >> 12)));
                    crc = Step(crc, (byte)(0x80 | ((c >> 6) & 0x3F)));
                    crc = Step(crc, (byte)(0x80 | (c & 0x3F)));
                }
            }
            return ~crc;
        }

        private static uint Step(uint crc, byte value) => Table[(crc ^ value) & 0xFF] ^ (crc >> 8);

        private static uint[] BuildTable()
        {
            var table = new uint[256];
            for (uint i = 0; i < 256; i++)
            {
                uint value = i;
                for (int bit = 0; bit < 8; bit++)
                    value = (value & 1) != 0 ? 0xEDB88320u ^ (value >> 1) : value >> 1;
                table[i] = value;
            }
            return table;
        }
    }
}
