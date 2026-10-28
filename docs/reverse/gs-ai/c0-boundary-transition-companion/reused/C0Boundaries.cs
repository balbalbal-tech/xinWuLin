namespace GsAiStaticRecovery.HolderC0;

// Address/window images; not a declared container type or recovered allocation.
public interface IC0Image
{
    IC0Image AddressAt(long offset); // pure same-base+offset, preserve identity
    ulong ReadU64(int offset); // raw pointer/word bits; never a fabricated count
    void WriteU64(int offset, ulong value);
}
public interface IC0Native
{
    // Full107B FDE pinned, unexpanded. Side effects/normal return/backing required.
    void Unknown59278C(IC0Image container);
}
