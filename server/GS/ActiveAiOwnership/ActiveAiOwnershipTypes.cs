using Jianxia2.Server.GS.ActiveEnemySearch;

namespace Jianxia2.Server.GS.ActiveAiOwnership;

/// <summary>NEW detached identity for this standalone projection. It is never a
/// Recovered_NpcFreshConstruction, native pointer, live-root grant or pool identity.</summary>
public sealed partial class DetachedAiNpcOwner
{
    private DetachedAiNpcOwner() { }
    public static DetachedAiNpcOwner NewCreate() => new();
}

public enum AiBindingDisposition { Applied, SourceIgnored, Unsupported }
public sealed record AiBindingResult(AiBindingDisposition Disposition, uint BoundaryPc, string Detail);
public enum AiTickDisposition { SourceNotDue, SourceReturnedWithoutCallback, Unsupported, SourceReturnedAfterCallback }
public sealed record AiTickResult(AiTickDisposition Disposition, uint BoundaryPc,
    bool StampWritten, uint StampBefore, uint StampAfter, uint? CallbackEntry,
    Table5StrategyHandle? StrategyThis, DetachedAiNpcOwner? OwnerArgument, string Detail, AiCommonPrefixResult? CommonPrefix = null);
public sealed record Ef8DetachedSnapshot(uint StampAt00, uint IntervalBitsAt1C,
    Table5StrategyHandle? CurrentAtA8, Table5StrategyHandle? BaselineAtB0,
    DetachedAiNpcOwner? OwnerAtB8, int SourceNoopReleaseCalls, bool NewDetachedDisposed);
public readonly record struct Table5RegistryCounters(int LogicalAllocations, int LogicalReleases, bool Slot3IsNull);

/// <summary>Opaque borrowed identity. Only its registry creates/releases it. Keeping
/// this reference or a snapshot does not keep the projected allocation live.</summary>
public sealed class Table5StrategyHandle
{
    internal Table5StrategyHandle(Recovered_Table5RegistryOwner registry)
    { Registry = registry; }
    internal Recovered_Table5RegistryOwner Registry { get; }
    internal bool Released { get; set; }
    public int RegistryId => 3;
    public ulong VtableSymbolVa => 0x1c25ac0;
    public ulong StoredVptrAddressPointVa => 0x1c25ad0;
    public uint TickVirtualEntry => 0xe09052;
    public bool IsReleased { get { lock (Registry.Sync) return Released; } }
}
