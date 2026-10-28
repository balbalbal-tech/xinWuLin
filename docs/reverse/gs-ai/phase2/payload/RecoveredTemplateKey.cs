namespace GsAiStaticRecovery;

// Arithmetic core of4b306a, with f64d1c's ASCII-byte normalization.
// Native caller5f6eec supplies original file bytes, NOT decoded Unicode.
// This does not execute the loader, reproduce unsafe strcpy, or certify data.
public static class RecoveredTemplateKey
{
    public static uint HashNameBytes(ReadOnlySpan<byte> name, bool lowerAscii = true)
    {
        if (name.IsEmpty || name[0] == 0) return 0;
        uint hash = 0;
        int position = 0;
        foreach (byte raw in name)
        {
            if (raw == 0) break;
            int b = lowerAscii && raw is >= 65 and <= 90 ? raw + 32 : raw;
            position = unchecked(position + 1);
            uint sum = unchecked(hash + (uint)(unchecked((sbyte)b) * position));
            if (sum >= 0x8000000bU) sum -= 0x8000000bU;
            hash = unchecked(0U - sum * 17U);
        }
        return hash ^ 0x12345678U;
    }
}
