using System.Buffers.Binary;

namespace Jianxia2.Server.GS.CacheReset;

/// <summary>
/// Proven checker DATA-state transitions, projected onto an explicitly owned
/// little-endian byte view. This is not a native struct mapper, C++ constructor,
/// complete native function emulation, scheduler or transport implementation.
/// The method-table area is preserved. Owner/vector words are opaque bits: never
/// dereferenced, allocated, freed or converted into managed/native pointers.
/// Caller serializes access and owns any external relation storage/lifecycle.
/// </summary>
public static class Recovered_CheckerDataReset
{
    public const int CheckerDataViewBytes = 0x1c0;
    public const ulong ResetSourceAddress = 0x52f3a2;
    public const ulong PartialResetSourceAddress = 0x52fab2;

    /// <summary>
    /// The data-state subset of 0x52f1e4's normal initialization: relation words
    /// null, then reset with a null owner word. Does NOT initialize or validate
    /// the first 0xa0 method-table bytes. A caller integrating a real checker
    /// would still need its independently valid method table and owner binding;
    /// this initializer never makes a byte view eligible for native dispatch.
    /// Fresh-data initialization only, not a replacement for an allocated vector's
    /// reset: using it to forget live allocation words is outside supported use.
    /// </summary>
    public static void Recovered_InitializeDataState(Span<byte> checker)
    {
        New_ValidateView(checker);
        // Vector data constructor 0x539a94/539a9f/539aab.
        Write64(checker, 0x150, 0);
        Write64(checker, 0x158, 0);
        Write64(checker, 0x160, 0);
        Recovered_ResetDataState(checker, 0);
    }

    /// <summary>
    /// All observed DATA writes of normal full reset 0x52f3a2. Requires a valid
    /// constructed relation container in native use; this pure view only models
    /// its finish-word assignment and does not validate/execute native lifetime.
    /// Pending count becomes zero while the twenty old pair bytes survive.
    /// +0x146 is WORD 2, not zero; every unwritten byte remains unchanged.
    /// The owner argument is an opaque 64-bit word, not an address we use.
    /// Logical source order is retained, not JIT/concurrency store granularity.
    /// </summary>
    public static void Recovered_ResetDataState(Span<byte> checker, ulong opaqueOwnerWord)
    {
        New_ValidateView(checker);
        Write64(checker, 0x1a0, opaqueOwnerWord); // 0x52f3ba
        Write32(checker, 0xa0, 0); // 0x52f3c5
        Write64(checker, 0xa8, 0); // 0x52f3d3
        Write32(checker, 0xc4, 0); // 0x52f3e2
        Write32(checker, 0xb0, 0); // 0x52f3f0
        Write32(checker, 0xc8, 0); // 0x52f3fe
        Write32(checker, 0xb4, 0); // 0x52f40c
        checker[0x1bc] = 0; // 0x52f41a
        Write32(checker, 0xb8, 0); // 0x52f425
        checker[0xbc] = 0; // 0x52f433
        checker[0xbd] = 0; // 0x52f43e
        Write32(checker, 0xcc, 0); // 0x52f449
        Write32(checker, 0xd0, 0); // 0x52f457
        Write32(checker, 0xd4, 0); // 0x52f465
        Write32(checker, 0xd8, 0); // 0x52f473
        Write32(checker, 0xdc, 0); // 0x52f481
        Write32(checker, 0xe0, 0); // 0x52f48f
        Write32(checker, 0x134, 0); // 0x52f49d
        Write16(checker, 0xe4, 0); // 0x52f4ab
        Write16(checker, 0xe6, 0); // 0x52f4b8
        Write16(checker, 0xe8, 0); // 0x52f4c5
        Write16(checker, 0xea, 0); // 0x52f4d2
        Write16(checker, 0xec, 0); // 0x52f4df
        Write16(checker, 0xf4, 0); // 0x52f4ec
        Write16(checker, 0xf6, 0); // 0x52f4f9
        Write16(checker, 0xf8, 0); // 0x52f506
        Write16(checker, 0xfa, 0); // 0x52f513
        Write16(checker, 0xfc, 0); // 0x52f520
        Write16(checker, 0xbe, 0); // 0x52f52d
        Write16(checker, 0xc0, 0); // 0x52f53a
        Write32(checker, 0xd4, 0); // 0x52f547
        Write16(checker, 0xf0, 0); // 0x52f555
        Write16(checker, 0xf2, 0); // 0x52f562
        Write16(checker, 0xfe, 0); // 0x52f56f
        Write16(checker, 0x100, 0); // 0x52f57c
        Write16(checker, 0x102, 0); // 0x52f589
        Write16(checker, 0x106, 0); // 0x52f596
        Write16(checker, 0x108, 0); // 0x52f5a3
        Write32(checker, 0x10c, 0); // 0x52f5b0
        Write16(checker, 0x110, 0); // 0x52f5be
        Write16(checker, 0xee, 0); // 0x52f5cb
        Write16(checker, 0x118, 0); // 0x52f5d8
        Write16(checker, 0x11a, 0); // 0x52f5e5
        Write16(checker, 0x11c, 0); // 0x52f5f2
        Write16(checker, 0x11e, 0); // 0x52f5ff
        Write16(checker, 0x104, 0); // 0x52f60c
        Write32(checker, 0x114, 0); // 0x52f619
        Write16(checker, 0x138, 0); // 0x52f627
        Write16(checker, 0x13a, 0); // 0x52f634
        Write16(checker, 0x13c, 0); // 0x52f641
        Write16(checker, 0x13e, 0); // 0x52f64e
        Write32(checker, 0x140, 0); // 0x52f65b
        Write16(checker, 0x144, 0); // 0x52f669
        Write16(checker, 0x146, 2); // 0x52f676
        // 0x52f68c -> 0x539292 -> 0x53950e/0x53954c:
        // finish = begin. Preserve begin, capacity-end and external element bytes.
        Write64(checker, 0x158, BinaryPrimitives.ReadUInt64LittleEndian(checker[0x150..]));
        checker.Slice(0x17c, 36).Clear(); // 0x52f6a8, cached broadcast subset
        Write32(checker, 0x148, 0); // 0x52f6b1
        Write16(checker, 0x120, 0); // 0x52f6bf
        Write16(checker, 0x122, 0); // 0x52f6cc
        Write16(checker, 0x124, 0); // 0x52f6d9
        Write16(checker, 0x126, 0); // 0x52f6e6
        Write16(checker, 0x12c, 0); // 0x52f6f3
        Write16(checker, 0x12e, 0); // 0x52f700
        Write16(checker, 0x130, 0); // 0x52f70d
        Write16(checker, 0x128, 0); // 0x52f71a
        Write16(checker, 0x12a, 0); // 0x52f727
        checker.Slice(0x168, 20).Clear(); // 0x52f747, ten slot9 cache WORDs
    }

    /// <summary>
    /// Entire observed DATA write set of 0x52fab2, selected by C2S_Notify 0x0e.
    /// This does not parse/validate a request or emit an update. It zeros exactly
    /// 31 distinct cache locations (32 source stores: +0xd4 repeats). It preserves
    /// slot, count, all pending bytes, +0xa8, owner, relation words and later caches.
    /// A zero current value does not become a forced send through this operation.
    /// </summary>
    public static void Recovered_ResetNotify0eCache(Span<byte> checker)
    {
        New_ValidateView(checker);
        Write32(checker, 0xc4, 0); // 0x52fabe
        Write32(checker, 0xb0, 0); // 0x52facc
        Write32(checker, 0xc8, 0); // 0x52fada
        Write32(checker, 0xb4, 0); // 0x52fae8
        Write32(checker, 0xcc, 0); // 0x52faf6
        Write32(checker, 0xd0, 0); // 0x52fb04
        Write32(checker, 0xd4, 0); // 0x52fb12
        Write32(checker, 0xd8, 0); // 0x52fb20
        Write32(checker, 0xdc, 0); // 0x52fb2e
        Write32(checker, 0xe0, 0); // 0x52fb3c
        Write16(checker, 0xe4, 0); // 0x52fb4a
        Write16(checker, 0xe6, 0); // 0x52fb57
        Write16(checker, 0xe8, 0); // 0x52fb64
        Write16(checker, 0xea, 0); // 0x52fb71
        Write16(checker, 0xec, 0); // 0x52fb7e
        Write16(checker, 0xf4, 0); // 0x52fb8b
        Write16(checker, 0xf6, 0); // 0x52fb98
        Write16(checker, 0xf8, 0); // 0x52fba5
        Write16(checker, 0xfa, 0); // 0x52fbb2
        Write16(checker, 0xfc, 0); // 0x52fbbf
        Write32(checker, 0xb8, 0); // 0x52fbcc
        Write32(checker, 0xd4, 0); // 0x52fbda
        Write16(checker, 0xf0, 0); // 0x52fbe8
        Write16(checker, 0xf2, 0); // 0x52fbf5
        Write16(checker, 0xfe, 0); // 0x52fc02
        Write16(checker, 0x100, 0); // 0x52fc0f
        Write16(checker, 0x102, 0); // 0x52fc1c
        Write16(checker, 0xee, 0); // 0x52fc29
        Write16(checker, 0xbe, 0); // 0x52fc36
        Write16(checker, 0x17e, 0); // 0x52fc43
        Write16(checker, 0x180, 0); // 0x52fc50
        Write16(checker, 0x18c, 0); // 0x52fc5d
    }

    private static void Write16(Span<byte> view, int offset, ushort value)
        => BinaryPrimitives.WriteUInt16LittleEndian(view[offset..], value);
    private static void Write32(Span<byte> view, int offset, uint value)
        => BinaryPrimitives.WriteUInt32LittleEndian(view[offset..], value);
    private static void Write64(Span<byte> view, int offset, ulong value)
        => BinaryPrimitives.WriteUInt64LittleEndian(view[offset..], value);

    private static void New_ValidateView(Span<byte> checker)
    {
        // NEW exact-length guard, before any mutation; not native invalid-state
        // behavior. No invented slot/count/owner/vector checks are added here.
        if (checker.Length != CheckerDataViewBytes)
            throw new ArgumentException("NEW safety guard: checker data view must be exactly 0x1c0 bytes.", nameof(checker));
    }
}
