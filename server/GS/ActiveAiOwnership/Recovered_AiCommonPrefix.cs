using System.Buffers.Binary;
using Jianxia2.Server.GS.ActiveEnemySearch;

namespace Jianxia2.Server.GS.ActiveAiOwnership;

/// <summary>NEW observed fields held only by a detached owner. These do not prove
/// a real NPC vptr, current scalar producer or live-root write capability.</summary>
public sealed record AiCommonPrefixState
{
    public SearchObserved<int> OwnerVirtual10Result { get; init; }
    public SearchObserved<int> TimerF64 { get; init; }
    public SearchObserved<uint> TargetUidEFC { get; init; }
    public SearchObserved<int> TargetIndexF00 { get; init; }
    public SearchObserved<uint> ObjectUidF04 { get; init; }
    public SearchObserved<int> ObjectIndexF08 { get; init; }
    public SearchObserved<int> FlagF24 { get; init; }
    public SearchObserved<int> StateF5C { get; init; }
}
public sealed record AiCommonPrefixGlobals(SearchObserved<uint> FrameAtGlobal1C, SearchObserved<int> Config126F94);
public readonly record struct AiCommonFieldWrite(uint Pc, int NpcOffset, uint Bits);
public sealed record AiResolvedMember(int ObjectOffset, ulong EncodedToken, long ThisAdjustment, int VirtualOffset, uint EntryPc);
public sealed record AiCommonPrefixResult(bool SourceReturned, uint BoundaryPc, string Detail,
    IReadOnlyList<AiCommonFieldWrite> Writes, AiResolvedMember? PendingMember = null);

public sealed partial class DetachedAiNpcOwner
{
    internal object CommonSync { get; } = new();
    internal AiCommonPrefixState CommonState { get; set; } = new();
    public static DetachedAiNpcOwner NewCreateWithObservedCommonState(AiCommonPrefixState observations)
    { ArgumentNullException.ThrowIfNull(observations); return new() { CommonState = observations }; }
    public AiCommonPrefixState SnapshotObservedCommonState() { lock (CommonSync) return CommonState; }
}

public sealed partial class Recovered_Ef8DetachedBinding
{
    private sealed record PendingCommonStamp(uint StampBefore, Table5StrategyHandle StrategyThis,
        DetachedAiNpcOwner OwnerArgument, AiCommonPrefixResult Prefix);
    private PendingCommonStamp? commonPending;
    private bool CommonStampPending => commonPending is not null;
    public bool HasPendingCommonPrefixStamp { get { lock (registry.Sync) return CommonStampPending; } }

    /// <summary>NEW single held continuation of an already returned callback whose
    /// second frame read was unknown. No callback or owner write is replayed.</summary>
    public AiTickResult ResumeCommonPrefixStampAt58B427(SearchObserved<uint> frameAt58B427)
    {
        lock (registry.Sync)
        {
            var pending = commonPending;
            if (disposed || pending is null)
                return new(AiTickDisposition.Unsupported, 0x58b427, false, stamp, stamp, null, null, null,
                    "NEW no live pending common-loop continuation.");
            if (!frameAt58B427.IsKnown)
                return new(AiTickDisposition.Unsupported, 0x58b427, false, pending.StampBefore, stamp,
                    pending.StrategyThis.TickVirtualEntry, pending.StrategyThis, pending.OwnerArgument,
                    "Second source frame remains unknown; continuation retained.", pending.Prefix);
            stamp = frameAt58B427.Value; commonPending = null;
            return new(AiTickDisposition.SourceReturnedAfterCallback, 0x58b434, true, pending.StampBefore, stamp,
                pending.StrategyThis.TickVirtualEntry, pending.StrategyThis, pending.OwnerArgument,
                "Resumed only original post-call frame store; callback and prior writes were not replayed.", pending.Prefix);
        }
    }

    /// <summary>58b41b resolves owned registry3 virtual+10, then executes the finite
    /// e09052 prefix. No caller delegate, Host scan, native root or command3 is used.</summary>
    public AiTickResult DispatchWithCommonPrefixAt58B392(SearchObserved<uint> frameAt58B3A8,
        AiCommonPrefixGlobals globals, SearchObserved<uint> frameAt58B427)
    { ArgumentNullException.ThrowIfNull(globals); return DispatchScheduleCore(frameAt58B3A8, frameAt58B427, globals); }

    private AiCommonPrefixResult ContinueOwnedCommonPrefix(Table5StrategyHandle strategyThis,
        DetachedAiNpcOwner owner, AiCommonPrefixGlobals globals)
    { lock (owner.CommonSync) return Recovered_Table5CommonPrefix.Continue(strategyThis, new DetachedContext(this, owner), globals); }

    private sealed class DetachedContext(Recovered_Ef8DetachedBinding binding, DetachedAiNpcOwner owner) : IAiCommonPrefixContext
    {
        public AiCommonPrefixState ReadState() => owner.CommonState;
        public AiBindingResult RestoreBaseline() => binding.RestoreBaselineAt58B2A4();
        public void ApplyWrites(IReadOnlyList<AiCommonFieldWrite> writes)
        {
            var s = owner.CommonState;
            foreach (var w in writes) s = w.NpcOffset switch
            {
                0xf64 => s with { TimerF64 = SearchObserved<int>.Of(unchecked((int)w.Bits)) },
                0xefc => s with { TargetUidEFC = SearchObserved<uint>.Of(w.Bits) },
                0xf00 => s with { TargetIndexF00 = SearchObserved<int>.Of(unchecked((int)w.Bits)) },
                0xf24 => s with { FlagF24 = SearchObserved<int>.Of(unchecked((int)w.Bits)) },
                0xf5c => s with { StateF5C = SearchObserved<int>.Of(unchecked((int)w.Bits)) },
                0xf08 => s with { ObjectIndexF08 = SearchObserved<int>.Of(unchecked((int)w.Bits)) },
                0xf04 => s with { ObjectUidF04 = SearchObserved<uint>.Of(w.Bits) },
                _ => throw new InvalidOperationException("Unknown finite common-prefix write.")
            };
            owner.CommonState = s;
        }
    }
}
