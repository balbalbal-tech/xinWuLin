namespace Jianxia2.Server.GS.InplaceAttributeCallers;

/// <summary>
/// NEW synchronous, exact-width read boundary for opaque source addresses. No native
/// pointer is dereferenced by this module. Every call is a fresh original-source load.
/// Providers may inspect the live checker but must not mutate it, retain a borrowed
/// span, reenter, or perform asynchronous reads. Readability and identity are external.
/// </summary>
public interface IRecovered_CheckerRawMemory
{
    byte Read8(ulong address);
    ushort Read16(ulong address);
    uint Read32(ulong address);
    ulong Read64(ulong address);
}
