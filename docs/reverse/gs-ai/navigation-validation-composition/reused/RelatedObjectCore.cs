namespace GsAiStaticRecovery.RelatedObject;
// Required real backing projection. Addresses are opaque original-domain tokens.
// No native dereference, production mapping, missing-read default or identity join.
public interface IRelatedMemory
{
    int ReadI32(ulong address);
    ulong ReadU64(ulong address);
}
public sealed class RelatedObjectCore(IRelatedMemory memory)
{
    public int Flags138And200_4B9EEE(ulong actor)
        => memory.ReadI32(unchecked(actor + 0x138UL)) & 0x200;
    public ulong Resolve5FFB94(ulong actor)
    {
        if (Flags138And200_4B9EEE(actor) == 0) return 0;
        int index = memory.ReadI32(unchecked(actor + 0x13cUL));
        ulong root = memory.ReadU64(0x1e8e4c8UL);
        ulong pool = memory.ReadU64(unchecked(root + 0x12a9e0UL));
        return PoolLookup4D4F3C(pool, index);
    }
    public ulong PoolLookup4D4F3C(ulong pool, int index)
    {
        if (index < 0) return 0;
        if (memory.ReadI32(unchecked(pool + 8UL)) <= index) return 0;
        ulong array = memory.ReadU64(pool);
        return memory.ReadU64(unchecked(array + ((ulong)(long)index << 3)));
    }
}
