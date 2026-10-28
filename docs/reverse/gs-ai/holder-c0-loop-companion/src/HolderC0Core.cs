namespace GsAiStaticRecovery.HolderC0;

public static class HolderC0Core
{
    // 591C22..591C60. Test all64 result bits for nonzero, not signed>0 or head!=null.
    // No bound, retry limit, cycle detection or guarantee this terminates.
    public static void Repeat591C22(IC0Image holder, IC0Native native)
    {
        while (Measure591C7A(holder.AddressAt(0xc0)) != 0)
            Step591C94(holder.AddressAt(0xc0), native); // recompute C0 each body
    }
    // 591C7A..591C94 and591C94..591CAE: exact forwarding wrappers.
    public static ulong Measure591C7A(IC0Image container) => Measure591EE4(container);
    public static void Step591C94(IC0Image container, IC0Native native) => Step591F0E(container, native);

    // 591EE4..591F0D. Address+10 is formed BEFORE address+30, although argument1
    // of the arithmetic helper is +30 and argument2 is +10.
    public static ulong Measure591EE4(IC0Image container)
    {
        IC0Image second = container.AddressAt(0x10);
        IC0Image first = container.AddressAt(0x30);
        return DifferenceBits5926B3(first, second);
    }

    // 591F0E..591F6E. Three separate +10 reads on the unequal branch.
    public static void Step591F0E(IC0Image container, IC0Native native)
    {
        ulong current = container.ReadU64(0x10);
        ulong end = container.ReadU64(0x20);
        if (current != unchecked(end - 12UL))
        {
            ulong forwarded = container.ReadU64(0x10);
            ForwardNoEffect59276E(container, forwarded); // instruction-proved leaf
            ulong fresh = container.ReadU64(0x10);
            container.WriteU64(0x10, unchecked(fresh + 12UL));
        }
        else native.Unknown59278C(container); // NO extra outer increment on return
    }

    // 5926B3..592763. Low64 arithmetic exactly as emitted; not generally /12.
    public static ulong DifferenceBits5926B3(IC0Image first, IC0Image second)
    {
        unchecked
        {
            ulong factor = Factor593385(); // completes before any word read
            ulong first18 = first.ReadU64(0x18);
            ulong second18 = second.ReadU64(0x18);
            long difference18 = (long)(first18 - second18);
            ulong result = factor * (ulong)((difference18 >> 3) - 1);
            ulong first00 = first.ReadU64(0x00);
            ulong first08 = first.ReadU64(0x08);
            long firstDifference = (long)(first00 - first08);
            result += (ulong)(firstDifference >> 2) * 0xaaaaaaaaaaaaaaabUL;
            ulong second10 = second.ReadU64(0x10);
            ulong second00 = second.ReadU64(0x00);
            long secondDifference = (long)(second10 - second00);
            result += (ulong)(secondDifference >> 2) * 0xaaaaaaaaaaaaaaabUL;
            return result;
        }
    }

    // 593385..593395 forwards constant12 to591BF9..591C22; exact result42.
    public static ulong Factor593385() => Factor591BF9(12);
    // Generic input0 is outside normal-return domain (native DIV fault).
    // C# exception for0 is NOT native fault/ABI equivalence. Actual caller uses12.
    public static ulong Factor591BF9(ulong divisor) => divisor > 511 ? 1UL : 512UL / divisor;

    // 59276E..59278C forwards only second argument to592764..59276E.
    // The10-byte leaf stores its argument in a private stack local and returns;
    // no external read/write/call. Not a guessed default callback or "destructor".
    public static void ForwardNoEffect59276E(IC0Image unused, ulong pointerBits) => NoEffect592764(pointerBits);
    public static void NoEffect592764(ulong unusedPointerBits) { }
}
