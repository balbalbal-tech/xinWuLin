using Jianxia2.Server.GS.ActiveAiOwnership;
using Jianxia2.Server.GS.ActiveEnemySearch;

int checks = 0;
void Check(bool value, string name) { if (!value) throw new Exception(name); checks++; Console.WriteLine("PASS " + name); }
SearchObserved<T> K<T>(T value) => SearchObserved<T>.Of(value);
AiCommonPrefixState Idle() => new() { OwnerVirtual10Result = K(1), TimerF64 = K(0), TargetUidEFC = K(0u), ObjectIndexF08 = K(0) };
(Recovered_Table5RegistryOwner Registry, Recovered_Ef8DetachedBinding Binding, DetachedAiNpcOwner Owner) Make(AiCommonPrefixState state, bool baseline = true)
{
    var registry = Recovered_Table5RegistryOwner.NewConstructSlot3Projection();
    var owner = DetachedAiNpcOwner.NewCreateWithObservedCommonState(state);
    var binding = Recovered_Ef8DetachedBinding.NewCreateProjection(registry, owner);
    binding.ApplyTemplateInterval(9); binding.InstallTable5(baseline);
    return (registry, binding, owner);
}
var unknownGlobals = new AiCommonPrefixGlobals(default, default);
var missing = Make(new());
Check(missing.Binding.DispatchWithCommonPrefixAt58B392(K(10u), unknownGlobals, K(99u)).BoundaryPc == 0xe0907c && missing.Binding.Snapshot().StampAt00 == 0,
    "unknown real owner virtual gate stops without stamp");
Check(missing.Binding.DispatchScheduleAt58B392(K(10u), K(99u)).BoundaryPc == 0x58b41b,
    "legacy schedule entry retains its explicit unsupported boundary");

var gate = Make(new() { OwnerVirtual10Result = K(0) });
var gateResult = gate.Binding.DispatchWithCommonPrefixAt58B392(K(10u), unknownGlobals, K(11u));
Check(gateResult is { Disposition: AiTickDisposition.SourceReturnedAfterCallback, StampAfter: 11, CommonPrefix.SourceReturned: true }
    && gateResult.CommonPrefix.Writes.Count == 0, "owner virtual zero returns1 before unknown scalar reads");

var timeout = Make(new() { OwnerVirtual10Result = K(1), TimerF64 = K(1) });
var expired = timeout.Binding.DispatchWithCommonPrefixAt58B392(K(10u), new(K(20u), K(1)), K(30u));
var after = timeout.Owner.SnapshotObservedCommonState();
Check(expired is { Disposition: AiTickDisposition.SourceReturnedAfterCallback, StampAfter: 30 }
    && after.TimerF64 is { IsKnown: true, Value: 0 } && after.TargetUidEFC is { IsKnown: true, Value: 0 }
    && after.TargetIndexF00 is { IsKnown: true, Value: 0 } && after.FlagF24 is { IsKnown: true, Value: 1 }
    && after.StateF5C is { IsKnown: true, Value: 0 }, "timeout writes five source fields even when overwritten originals were unknown");
Check(expired.CommonPrefix!.Writes.SequenceEqual(new[] { new AiCommonFieldWrite(0xe090f4, 0xf64, 0), new AiCommonFieldWrite(0xe09102, 0xefc, 0),
    new AiCommonFieldWrite(0xe09110, 0xf00, 0), new AiCommonFieldWrite(0xe0911e, 0xf24, 1), new AiCommonFieldWrite(0xe0912c, 0xf5c, 0) })
    && timeout.Binding.Snapshot().SourceNoopReleaseCalls == 1, "baseline virtual30 precedes exact ordered source writes");

var equal = Make(Idle() with { TimerF64 = K(1), TargetUidEFC = K(55u), ObjectIndexF08 = default });
var equalResult = equal.Binding.DispatchWithCommonPrefixAt58B392(K(10u), new(K(19u), K(1)), default);
Check(equalResult is { Disposition: AiTickDisposition.Unsupported, BoundaryPc: 0xe091dd, StampWritten: false }
    && equalResult.CommonPrefix!.PendingMember == new AiResolvedMember(0xa0, 0xc1, 0, 0xc0, 0xe0b0fa),
    "timeout equality falls through to actual registry existing-target token and adjustor");
var negativeElapsed = Make(Idle() with { TimerF64 = K(10), TargetUidEFC = K(55u) });
Check(negativeElapsed.Binding.DispatchWithCommonPrefixAt58B392(K(10u), new(K(uint.MaxValue), K(0)), default).BoundaryPc == 0xe091dd,
    "common timer elapsed uses wrapped signed subtraction rather than schedule unsigned comparison");
var thresholdWrap = Make(new() { OwnerVirtual10Result = K(1), TimerF64 = K(10) });
Check(thresholdWrap.Binding.DispatchWithCommonPrefixAt58B392(K(10u), new(K(9u), K(int.MaxValue)), K(10u)).Disposition == AiTickDisposition.SourceReturnedAfterCallback,
    "config multiply18 retains native int32 overflow");
var noConfig = Make(Idle() with { TimerF64 = K(1) });
Check(noConfig.Binding.DispatchWithCommonPrefixAt58B392(K(10u), new(K(100u), default), K(100u)).BoundaryPc == 0xe090cb
    && noConfig.Owner.SnapshotObservedCommonState().TimerF64.Value == 1, "unknown required original config stops before writes");

var proactive = Make(Idle());
var searchBoundary = proactive.Binding.DispatchWithCommonPrefixAt58B392(K(10u), unknownGlobals, default);
Check(searchBoundary is { Disposition: AiTickDisposition.Unsupported, BoundaryPc: 0xe09991, StampWritten: false }
    && searchBoundary.CommonPrefix!.PendingMember == new AiResolvedMember(0x50, 0x79, 0, 0x78, 0xe0a656),
    "f64 zero skips config then resolves actual proactive member without pretending world search");
Check(proactive.Binding.Snapshot().StampAt00 == 0 && proactive.Owner.SnapshotObservedCommonState() == Idle(),
    "unsupported proactive call neither changes owner fields nor stamps completion");

var objectTarget = Make(Idle() with { ObjectIndexF08 = K(9), ObjectUidF04 = default });
var objectResult = objectTarget.Binding.DispatchWithCommonPrefixAt58B392(K(10u), unknownGlobals, K(12u));
Check(objectResult.Disposition == AiTickDisposition.SourceReturnedAfterCallback && objectResult.CommonPrefix!.Writes.SequenceEqual(
    new[] { new AiCommonFieldWrite(0xe0977b, 0xf08, 0), new AiCommonFieldWrite(0xe09789, 0xf04, 0) })
    && objectTarget.Owner.SnapshotObservedCommonState().ObjectUidF04 is { IsKnown: true, Value: 0 },
    "table5 null object-action member clears object pair without object-pool lookup");
var missingObject = Make(Idle() with { ObjectIndexF08 = default });
Check(missingObject.Binding.DispatchWithCommonPrefixAt58B392(K(10u), unknownGlobals, default).BoundaryPc == 0xe096a2,
    "unknown object index stops before proactive member");

var nullBaseline = Make(new() { OwnerVirtual10Result = K(1), TimerF64 = K(1) }, false);
var originalThis = nullBaseline.Registry.LookupSlot3At4F2EEE();
var nullResult = nullBaseline.Binding.DispatchWithCommonPrefixAt58B392(K(10u), new(K(20u), K(1)), K(21u));
Check(nullBaseline.Binding.Snapshot().CurrentAtA8 is null && ReferenceEquals(nullResult.StrategyThis, originalThis)
    && nullResult.Disposition == AiTickDisposition.SourceReturnedAfterCallback,
    "timeout can restore null baseline while return receipt preserves original callback this");

var suspend = Make(new() { OwnerVirtual10Result = K(1), TimerF64 = K(1) });
var stopped = suspend.Binding.DispatchWithCommonPrefixAt58B392(K(10u), new(K(20u), K(1)), default);
Check(stopped is { Disposition: AiTickDisposition.Unsupported, BoundaryPc: 0x58b427, StampWritten: false, CommonPrefix.SourceReturned: true }
    && suspend.Binding.HasPendingCommonPrefixStamp && suspend.Owner.SnapshotObservedCommonState().FlagF24.Value == 1,
    "unknown post-call frame retains completed callback writes and a continuation");
int releaseCalls = suspend.Binding.Snapshot().SourceNoopReleaseCalls;
Check(suspend.Binding.DispatchWithCommonPrefixAt58B392(K(100u), new(K(100u), K(1)), K(100u)).BoundaryPc == 0x58b427
    && suspend.Binding.InstallTable5().Disposition == AiBindingDisposition.Unsupported
    && suspend.Binding.SetDetachedOwnerAt58B22A(null).Disposition == AiBindingDisposition.Unsupported
    && suspend.Binding.Snapshot().SourceNoopReleaseCalls == releaseCalls, "pending continuation blocks callback replay and owner replacement");
Check(suspend.Binding.ResumeCommonPrefixStampAt58B427(default).Disposition == AiTickDisposition.Unsupported
    && suspend.Binding.HasPendingCommonPrefixStamp, "unknown resumed frame keeps pending continuation");
var resumed = suspend.Binding.ResumeCommonPrefixStampAt58B427(K(44u));
Check(resumed is { Disposition: AiTickDisposition.SourceReturnedAfterCallback, StampAfter: 44 }
    && !suspend.Binding.HasPendingCommonPrefixStamp && suspend.Binding.Snapshot().SourceNoopReleaseCalls == releaseCalls,
    "resume writes only post-call stamp without replaying source callback");
Check(suspend.Binding.ResumeCommonPrefixStampAt58B427(K(99u)).Disposition == AiTickDisposition.Unsupported
    && suspend.Binding.Snapshot().StampAt00 == 44, "completed continuation cannot be replayed");
Console.WriteLine($"PASS {checks} common-prefix checks; no original ELF, live NPC, search-world or command3 execution.");
