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
    {
        lock (owner.CommonSync)
        {
            AiCommonPrefixResult Stop(uint pc, string why, AiResolvedMember? member = null) =>
                new(false, pc, why, Array.Empty<AiCommonFieldWrite>(), member);
            var s = owner.CommonState;
            // e0907c calls OWNER virtual+10, not AI virtual+10 a second time.
            if (!s.OwnerVirtual10Result.IsKnown) return Stop(0xe0907c, "Unknown owner virtual+10 result; detached identity proves no real KNpc vtable.");
            if (s.OwnerVirtual10Result.Value == 0)
                return new(true, 0xe09b32, "Source owner virtual gate returned0; common loop returns1.", Array.Empty<AiCommonFieldWrite>());
            if (!s.TimerF64.IsKnown) return Stop(0xe0909e, "Unknown NPC+f64 timer.");
            if (s.TimerF64.Value > 0)
            {
                if (!globals.FrameAtGlobal1C.IsKnown) return Stop(0xe090b3, "Unknown common-loop global frame read.");
                if (!globals.Config126F94.IsKnown) return Stop(0xe090cb, "Unknown original global+126f94 config.");
                int elapsed = unchecked((int)globals.FrameAtGlobal1C.Value - s.TimerF64.Value);
                int limit = unchecked(globals.Config126F94.Value * 18); // shift/add/add e090d3..d8
                if (elapsed > limit)
                {
                    var restore = RestoreBaselineAt58B2A4();
                    if (restore.Disposition != AiBindingDisposition.Applied)
                        return Stop(restore.BoundaryPc, "Baseline restoration stopped: " + restore.Detail);
                    owner.CommonState = s with
                    {
                        TimerF64 = SearchObserved<int>.Of(0), TargetUidEFC = SearchObserved<uint>.Of(0),
                        TargetIndexF00 = SearchObserved<int>.Of(0), FlagF24 = SearchObserved<int>.Of(1), StateF5C = SearchObserved<int>.Of(0)
                    };
                    return new(true, 0xe0913b, "Source timeout restored baseline and performed five ordered NPC writes; returns1.",
                        Array.AsReadOnly(new[] { new AiCommonFieldWrite(0xe090f4, 0xf64, 0), new AiCommonFieldWrite(0xe09102, 0xefc, 0),
                            new AiCommonFieldWrite(0xe09110, 0xf00, 0), new AiCommonFieldWrite(0xe0911e, 0xf24, 1), new AiCommonFieldWrite(0xe0912c, 0xf5c, 0) }));
                }
            }
            if (!s.TargetUidEFC.IsKnown) return Stop(0xe09144, "Unknown NPC+efc target UID.");
            if (!registry.TryCopyScalarObservations(strategyThis, out var raw) || raw is null)
                return Stop(0xe09165, "NEW owned strategy image is unavailable.");

            // All member data comes from the held registry allocation's source image.
            // No caller-supplied token/adjustor or arbitrary callback is accepted.
            ulong Token(int offset)
            {
                Span<byte> bytes = stackalloc byte[8];
                for (int i = 0; i < 8; i++) bytes[i] = raw[offset + i]!.Value;
                return BinaryPrimitives.ReadUInt64LittleEndian(bytes);
            }
            AiResolvedMember? Resolve(int offset)
            {
                ulong token = Token(offset); long adjustor = unchecked((long)Token(offset + 8));
                var described = Recovered_Table5Strategy.Resolve(SearchObserved<short>.Of(5)).Strategy!.Members.SingleOrDefault(m => m.ObjectOffset == offset);
                if (token == 0 || (token & 1) == 0 || adjustor != 0 || token != described.EncodedToken || described.ThisAdjustment != 0) return null;
                return new(offset, token, adjustor, checked((int)(token - 1)), described.VirtualEntry);
            }
            if (s.TargetUidEFC.Value != 0)
            {
                if (Token(0xa0) == 0) return Stop(0xe09319, "Null existing-target resolver reaches unimplemented target validation.");
                var member = Resolve(0xa0);
                if (member is null) return Stop(0xe091dd, "Unsupported existing-target token/adjustor; no fabricated dispatch.");
                return Stop(0xe091dd, "Original existing-target member call is reached; e0b0fa body remains unsupported.", member);
            }
            if (!s.ObjectIndexF08.IsKnown) return Stop(0xe096a2, "Unknown NPC+f08 object index.");
            if (s.ObjectIndexF08.Value > 0)
            {
                if (Token(0x90) != 0) return Stop(0xe096ca, "Unexpected object-action member needs original object-pool producer.");
                // Table5 ctor left member90 null: source short-circuits object lookup.
                owner.CommonState = s with { ObjectIndexF08 = SearchObserved<int>.Of(0), ObjectUidF04 = SearchObserved<uint>.Of(0) };
                return new(true, 0xe09b32, "Source null object-action member cleared f08/f04 and returns1.",
                    Array.AsReadOnly(new[] { new AiCommonFieldWrite(0xe0977b, 0xf08, 0), new AiCommonFieldWrite(0xe09789, 0xf04, 0) }));
            }
            if (Token(0x60) != 0) return Stop(0xe097fe, "Object search member is outside this table5 prefix.");
            if (Token(0x70) != 0) return Stop(0xe098be, "Alternate target member is outside this table5 prefix.");
            if (Token(0x50) == 0) return Stop(0xe09ab8, "Null proactive member reaches unimplemented idle member.");
            var proactive = Resolve(0x50);
            if (proactive is null) return Stop(0xe09991, "Unsupported proactive token/adjustor; no fabricated dispatch.");
            return Stop(0xe09991, "Original proactive member is reached; no real region/pool/relation producer, so search is not invoked.", proactive);
        }
    }
}
