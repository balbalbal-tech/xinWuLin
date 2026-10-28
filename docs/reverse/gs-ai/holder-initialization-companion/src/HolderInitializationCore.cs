namespace GsAiStaticRecovery.HolderInitialization;

// Void control projections, not inferred original C++ declarations/ABI returns.
public static class HolderInitializationCore
{
    // Full FDE58B040..58B1BB,379B. Never replace this ordered prefix with zero-all.
    public static void Initialize58B040(IInitializationHolder holder,
        IInitializationOwnerImage? capturedOwner, IInitializationNative native)
    {
        holder.WriteI32(0x00, 0);
        holder.WriteI32(0x04, 0);
        holder.WriteI32(0x08, 0);
        holder.WriteI32(0x0c, 0);
        holder.WriteI32(0x10, 0);
        holder.WriteI32(0x14, -1);
        holder.WriteI32(0x18, 0);
        holder.WriteI32(0x1c, 0);
        holder.WriteI32(0x2c, 0); // deliberately before20/24/28
        holder.WriteI32(0x20, 0);
        holder.WriteI32(0x24, 0);
        holder.WriteI32(0x28, 0);
        holder.WriteI32(0x6c, 0); // deliberately before68
        holder.WriteI32(0x68, 0);
        holder.WriteU8(0x30, 0);
        native.Memset44B268(holder.AddressAt(0x34), -1, 0x10);
        native.Memset44B268(holder.AddressAt(0x54), 0, 0x10);
        holder.WriteNullPointer(0xa8);
        holder.WriteNullPointer(0xb0);
        holder.WriteI32(0x64, 0);
        holder.WriteI32(0x70, 0);
        native.Memset44B268(holder.AddressAt(0x74), 0, 0x1c);
        holder.WriteU8(0x8a, 100); // follows fill74..8F, not before it
        native.Memset44B268(holder.AddressAt(0x90), 0, 0x14);
        native.Unknown591C22(holder); // effects unknown; no owner write yet
        SetOwner58B22A(holder, capturedOwner); // same captured argument after call
    }

    // Full FDE58B22A..58B247,29B. No null/equality/type check, no other field write.
    public static void SetOwner58B22A(IInitializationHolder holder,
        IInitializationOwnerImage? capturedOwner)
    {
        holder.WriteOwnerB8(capturedOwner);
    }
}
