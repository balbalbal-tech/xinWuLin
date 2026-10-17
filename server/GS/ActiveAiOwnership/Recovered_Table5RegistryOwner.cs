using System.Buffers.Binary;
using Jianxia2.Server.GS.ActiveEnemySearch;

namespace Jianxia2.Server.GS.ActiveAiOwnership;

/// <summary>NEW owned managed projection of ONLY original registry slot 3.
/// The original manager owns 24 slots; this does not fabricate the other 23 as null.
/// No native allocation is performed and no live global registry is replaced.</summary>
public sealed class Recovered_Table5RegistryOwner
{
    internal object Sync { get; } = new();
    private readonly Table5StrategyHandle allocation;
    private Table5StrategyHandle? slot3;
    private byte?[]? scalar;
    private int releases;
    private Recovered_Table5RegistryOwner()
    {
        allocation = new(this);
        scalar = new byte?[0xd0]; // Original request at 55490b is d0 bytes.
        // e08b78: +10..cf zero; +08=-1; +0c..0f padding is not initialized.
        Array.Fill<byte?>(scalar, 0, 0x10, 0xc0);
        Write32(0x08, uint.MaxValue);
        var strategy = Recovered_Table5Strategy.Resolve(SearchObserved<short>.Of(5)).Strategy!;
        foreach (var member in strategy.Members)
        {
            Write64(member.ObjectOffset, member.EncodedToken);
            Write64(member.ObjectOffset + 8, unchecked((ulong)member.ThisAdjustment));
        }
        // 55494b stores registry slot3; its virtual18(0,3) at 554976 ->
        // e0b932 writes scalar+08=3. The vptr is typed metadata, not a CLR pointer.
        slot3 = allocation;
        Write32(0x08, 3);
    }
    public static Recovered_Table5RegistryOwner NewConstructSlot3Projection() => new();
    public Table5StrategyHandle? LookupSlot3At4F2EEE() { lock (Sync) return slot3; }
    public Table5RegistryCounters Counters { get { lock (Sync) return new(1, releases, slot3 is null); } }

    /// <summary>e0b96c virtual+20 selector leaf: selector0 reads scalar+08;
    /// every other selector returns -1. NEW lifetime/owner failure stays unknown.</summary>
    public SearchObserved<int> ReadVirtual20AtE0B96C(Table5StrategyHandle handle, int selector)
    {
        ArgumentNullException.ThrowIfNull(handle);
        lock (Sync)
        {
            if (!ReferenceEquals(handle, allocation) || handle.Released || scalar is null) return default;
            if (selector != 0) return SearchObserved<int>.Of(-1);
            Span<byte> observed = stackalloc byte[4];
            for (int i = 0; i < 4; i++) observed[i] = scalar[8 + i]!.Value;
            return SearchObserved<int>.Of(BinaryPrimitives.ReadInt32LittleEndian(observed));
        }
    }

    /// <summary>Read a copied SOURCE-known scalar image, not host pointer bytes.
    /// +00..07 vptr bytes and +0c..0f padding remain unknown in this representation.</summary>
    public bool TryCopyScalarObservations(Table5StrategyHandle handle, out byte?[]? bytes)
    {
        ArgumentNullException.ThrowIfNull(handle);
        lock (Sync)
        {
            if (!ReferenceEquals(handle, allocation) || handle.Released || scalar is null) { bytes = null; return false; }
            bytes = (byte?[])scalar.Clone(); return true;
        }
    }

    /// <summary>Projected slot3 branch of 5546b6: delete[] at5546ef then null store
    /// at5546fe. Native code does not clear borrowers. NEW checked users detect dead
    /// handles instead of dereferencing dangling memory; no per-NPC release occurs.</summary>
    public bool ReleaseSlot3At5546B6()
    {
        lock (Sync)
        {
            if (slot3 is null) return false;
            allocation.Released = true; scalar = null; releases++;
            slot3 = null; return true;
        }
    }
    private void Write32(int offset, uint value)
    {
        Span<byte> bytes = stackalloc byte[4]; BinaryPrimitives.WriteUInt32LittleEndian(bytes, value);
        for (int i = 0; i < 4; i++) scalar![offset + i] = bytes[i];
    }
    private void Write64(int offset, ulong value)
    {
        Span<byte> bytes = stackalloc byte[8]; BinaryPrimitives.WriteUInt64LittleEndian(bytes, value);
        for (int i = 0; i < 8; i++) scalar![offset + i] = bytes[i];
    }
}
