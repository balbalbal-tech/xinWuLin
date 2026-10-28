using GsAiStaticRecovery.HolderC0;
namespace GsAiStaticRecovery.C0Transition;
public interface ITransitionNative
{
    // Resolve exactly supplied pointer bits against caller-provided valid backing.
    IC0Image Resolve(ulong pointer);
    // Native _ZdaPv at13543C0,312B remains required; allocator/lifetime not supplied.
    void DeleteArray13543C0(ulong pointer);
}
public static class BoundaryTransition
{
    public static void Auxiliary59278C(IC0Image container, ITransitionNative native)
    {
        ulong first = container.ReadU64(0x10);
        HolderC0Core.ForwardNoEffect59276E(container, first);
        ulong allocation = container.ReadU64(0x18);
        Release593396(container, allocation, native);
        ulong cursor = container.ReadU64(0x28); // after unknown allocator effects
        ulong next = unchecked(cursor + 8);
        IC0Image window = container.AddressAt(0x10);
        Rebind5933C8(window, next, native);
        ulong fresh = container.ReadU64(0x18);
        container.WriteU64(0x10, fresh);
    }
    public static void Release593396(IC0Image receiver, ulong pointer, ITransitionNative native)
    {
        ulong factor = HolderC0Core.Factor591BF9(12);
        Release593BBA(receiver, pointer, factor, native);
    }
    public static void Release593BBA(IC0Image unused, ulong pointer, ulong unusedCount, ITransitionNative native)
        => native.DeleteArray13543C0(pointer); // no implicit pointer0 skip
    public static void Rebind5933C8(IC0Image window, ulong pointer, ITransitionNative native)
    {
        window.WriteU64(0x18, pointer); // BEFORE dereferencing pointer, may alias
        ulong pointed = native.Resolve(pointer).ReadU64(0);
        window.WriteU64(0x08, pointed);
        ulong fresh = window.ReadU64(0x08); // independent read, not cached pointed
        ulong factor = HolderC0Core.Factor593385();
        ulong bytes = unchecked(((factor + factor) + factor) << 2);
        window.WriteU64(0x10, unchecked(fresh + bytes));
    }
}
