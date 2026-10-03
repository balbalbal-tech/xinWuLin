namespace Jianxia2.Server.GS.Actors;

/// <summary>Complete unsigned 64-bit arithmetic at source 0x591bf9. No allocation,
/// global state, native callbacks, storage initialization or object-readiness result.</summary>
public static class Recovered_BufferElementCount
{
    public static ulong Recovered_ComputeAt591bf9(ulong elementWidth)
    {
        // Source CMP size,0x1ff / JA is unsigned and bypasses DIV for every larger value.
        if (elementWidth > 0x1ffUL) return 1;
        // Source reaches x86 DIV with divisor zero and faults. NEW managed representation:
        // report DivideByZeroException, without generating a native signal or claiming its ABI.
        if (elementWidth == 0) throw new DivideByZeroException("Source 0x591bf9 has no zero-width guard and reaches DIV by zero.");
        return 0x200UL / elementWidth;
    }
}
