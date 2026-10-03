namespace Jianxia2.Server.GS.LuaStringHash;

/// <summary>
/// Complete finite hash at f8eacf..f8eb39. Length and every byte read come from the same actual span.
/// This function does not intern strings, construct objects or execute Lua/native code.
/// </summary>
public static class Recovered_StringHashAtF8eacf
{
    public static ulong Compute(ReadOnlySpan<byte> input)
    {
        ulong hash = (ulong)input.Length;
        ulong remaining = hash;
        ulong step = (hash >> 5) | 1UL;
        int index = 0;
        while (remaining >= step)
        {
            hash = unchecked(hash ^ ((hash << 5) + (hash >> 2) + input[index]));
            index++; // f8eb1d: pointer adds ONE, independently of the length decrement.
            remaining -= step;
        }
        return hash;
    }
}
