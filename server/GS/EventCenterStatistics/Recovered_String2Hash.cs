namespace Jianxia2.Gs.EventCenterStatistics;

/// <summary>E5699E Lua String2Hash -> F566E9. Raw C-string bytes, case-sensitive.
/// This is not F5680B's normalized resource-path hash.</summary>
public static class RecoveredString2Hash
{
    public static uint Compute(ReadOnlySpan<byte> bytes)
    {
        uint hash = 0;
        for (int i = 0; i < bytes.Length && bytes[i] != 0; i++)
        {
            uint value = unchecked(hash + (uint)((i + 1) * (sbyte)bytes[i]));
            if (value >= 0x8000000bU) value = unchecked(value - 0x8000000bU);
            hash = unchecked(0U - 17U * value);
        }
        return hash ^ 0x12345678U;
    }
}
