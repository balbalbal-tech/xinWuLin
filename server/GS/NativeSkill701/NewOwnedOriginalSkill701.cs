using System.Buffers.Binary;

namespace Jianxia2.Server.GS.NativeSkill701;

public enum NewSkill701LoadState { Fresh, UnsupportedOriginalLuaScriptLookup, Released, UnsupportedOriginalLevelNormalization, FailedModernLuaAdapter, LoadedOriginal701Level2 }
public readonly record struct NewSkill701LoadStop(NewSkill701LoadState State, ulong NextSourcePc, bool OriginalLoaderReturned, bool ManagerCacheAdmitted);
public readonly record struct NewSkill701OwnershipObservation(bool Held, int AllocationSize, ulong SourceVtableStart,
    ulong SourceVptrAddressPoint, int TreeColor, bool EmptyTreeRoot, bool LeftIsOwnSentinel, bool RightIsOwnSentinel,
    ulong TreeCount, int ReleaseCount);

/// <summary>NEW exclusive managed owner of the actual recovered KSkill byte layout.
/// Source vtables are identity metadata, never executable addresses. No global manager, NPC
/// publication, native pointer, caller-supplied field, or stand-in skill projection is accepted.</summary>
public sealed partial class NewOwnedOriginalSkill701 : IDisposable
{
    public const int RecoveredAllocationSize = 0x18110; // 0x6c0594 before allocator / 0x69c01c ctor
    public const int RecoveredLevelStride = 0x160;
    private readonly object gate = new();
    private byte[]? storage;
    private readonly object treeSentinel = new();
    private int treeColor;
    private object? treeRoot;
    private object? treeLeft;
    private object? treeRight;
    private ulong treeCount;
    private ulong vptr;
    private int releases;
    private NewSkill701LoadState state;
    private byte[]? pendingScript;

    private NewOwnedOriginalSkill701()
    {
        storage = new byte[RecoveredAllocationSize];
        vptr = 0x1c22910; // 6b169a -> ISkill address point
        vptr = 0x1c228b0; // 69c046 -> KSkill address point, symbol start 1c228a0
        // 69c056 -> 6b171a -> 6b18b0 -> 6b1aec; allocator ctor 6b2792 is empty.
        // Header +8 color0, +10 rootnull, +18/+20 first null, +28 count0;
        // 6b21f4 repeats color/root and makes both links point to its own +8 sentinel.
        treeColor = 0; treeRoot = null; treeLeft = null; treeRight = null; treeCount = 0;
        treeColor = 0; treeRoot = null;
        treeLeft = treeSentinel; treeRight = treeSentinel;
        // The nine original memset calls, 69c070..69c150. No claim about map padding.
        foreach (var (offset, length) in new (int,int)[] {
            (0x8,0x90), (0x98,0x1ce0), (0x1d78,0xc), (0x1d84,0x54),
            (0x1dd8,0x7620), (0x93f8,0x54), (0x944c,0x7620),
            (0x10a6c,0x54), (0x10ac0,0x7620) })
            storage.AsSpan(offset, length).Clear();
    }

    public static NewOwnedOriginalSkill701 NewAllocateUnpublished() => new();

    /// <summary>Runs virtual+28's loaded=false path for the canonical original row 663, level2.
    /// This is a suspended call, not success: Lua lookup at 6a6c8e and its cache caller are unknown.</summary>
    public NewSkill701LoadStop RecoveredLoadOriginal701Level2Prefix()
    {
        lock (gate)
        {
            RequireHeld();
            if (state != NewSkill701LoadState.Fresh) throw new InvalidOperationException("The original suspended load cannot be replayed.");
            pendingScript = Recovered_Skill701Loader.LoadPrefix(storage!);
            state = NewSkill701LoadState.UnsupportedOriginalLuaScriptLookup;
            return new(state, 0x6a6c8e, false, false);
        }
    }

    public NewSkill701OwnershipObservation NewInspectOwnership()
    {
        lock (gate) return new(storage is not null, RecoveredAllocationSize,
            vptr == 0x1c228b0 ? 0x1c228a0UL : 0x1c22900UL, vptr,
            treeColor, treeRoot is null, ReferenceEquals(treeLeft, treeSentinel),
            ReferenceEquals(treeRight, treeSentinel), treeCount, releases);
    }

    // Pure bounded observation of constructor-known bytes only. Native vptr/map pointers/padding
    // are represented separately, so implicit CLR zeros cannot masquerade as source observations.
    public bool NewTryReadKnownInt32(int offset, out int value)
    {
        lock (gate)
        {
            value = 0;
            if (storage is null || offset < 8 || offset > 0x180dc || offset % 4 != 0) return false;
            value = BinaryPrimitives.ReadInt32LittleEndian(storage.AsSpan(offset, 4)); return true;
        }
    }

    /// <summary>Actual selector getter 6b13e4, restricted to proven header words.</summary>
    public bool RecoveredTryReadHeaderSelector(int selector, out int value)
    {
        value = 0;
        return selector >= 0 && selector < 36 && NewTryReadKnownInt32(8 + selector * 4, out value);
    }

    public byte[] NewCopyPendingScriptBytes()
    {
        lock (gate) { RequireHeld(); return pendingScript?.ToArray() ?? []; }
    }

    public void Dispose()
    {
        lock (gate)
        {
            if (storage is null) return; // NEW idempotence, no duplicate native delete.
            vptr = 0x1c228b0; // 69c19c destructor entry
            if (treeRoot is not null || treeCount != 0) throw new NotSupportedException("Nonempty original tree destruction is unsupported.");
            // 6b174e -> 6b194e obtains null root; 6b18e4 null branch erases no nodes.
            // 6b1734 -> 6b18ca -> 6b1b78 allocator destructor has no body.
            vptr = 0x1c22910; // 69c1d9 -> 6b1388 base destructor
            storage = null; pendingScript = null; releases++;
            state = NewSkill701LoadState.Released; // 69c1fc -> 69c21b delete; NEW managed lifetime
        }
    }

    private void RequireHeld()
    {
        if (storage is null) throw new ObjectDisposedException(nameof(NewOwnedOriginalSkill701));
    }
}
