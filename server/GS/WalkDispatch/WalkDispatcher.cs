using Jianxia2.Server.GS.MobileRegionSampling;

namespace Jianxia2.Server.GS.WalkDispatch;

/// <summary>Finite source-command/action slice, NOT a heartbeat, admission, map adapter,
/// movement ticker, or mobile controller. Unknown branches stop with a committed prefix.</summary>
public static class WalkDispatcher
{
    public const ulong IdleCallback = 0x5bc85e;
    public const ulong WalkCallback = 0x5bcb1e;

    public static WalkVisitResult ContinueAtCommandBoundary(AcceptedCoreFrame frame,
        WalkState state, CommandBoundaryEvidence evidence, IWalkEstablishmentResolver? resolver = null)
    {
        ArgumentNullException.ThrowIfNull(state);
        lock (state.Gate)
        {
            state.AssertStandalone();
            return ContinueCore(frame, state, evidence, resolver, owned: false);
        }
    }

    internal static WalkVisitResult DispatchOwned(AcceptedCoreFrame frame, WalkState state,
        CommandBoundaryEvidence evidence, object owner, IWalkEstablishmentResolver? resolver = null)
    {
        ArgumentNullException.ThrowIfNull(state);
        lock (state.Gate)
        {
            state.AssertOwner(owner);
            return ContinueCore(frame, state, evidence, resolver, owned: true);
        }
    }

    internal static WalkVisitResult DispatchReached(AcceptedCoreFrame frame,WalkState state,
        ReachedCommandBoundary reached,object owner,IWalkEstablishmentResolver? resolver=null, INewSelectedSpatialAdapter? spatial=null)
    {
        state.AssertOwner(owner);
        reached.Consume(owner,state,frame);
        return ContinueCore(frame,state,null,resolver,owned:true,reachedPrefix:true,spatial:spatial);
    }

    private static WalkVisitResult ContinueCore(AcceptedCoreFrame frame, WalkState state,
        CommandBoundaryEvidence? evidence, IWalkEstablishmentResolver? resolver, bool owned, bool reachedPrefix=false, INewSelectedSpatialAdapter? spatial=null)
    {
        ArgumentNullException.ThrowIfNull(frame); ArgumentNullException.ThrowIfNull(state);
        if(evidence is null && !reachedPrefix) throw new ArgumentNullException(nameof(evidence));
        if (state.Visiting) throw new InvalidOperationException("NEW nonreentrant single-owner boundary");
        // NEW conservative reservation: refuse before even CurrentCopy if a possible pop
        // cannot advance its queue fence. Both owned and standalone entries use this.
        if (state.Queue.Count > 0 && state.Queue.MutationVersion == long.MaxValue)
            throw new InvalidOperationException("NEW raw FIFO mutation version exhausted before dispatch writes.");
        state.Visiting = true;
        var visitToken = new object();
        var trace = new List<WalkTraceEvent>();
        var dispatch = DispatchStatus.NoHead;
        var action = ActionStatus.NotInvoked;
        int consumed = 0;
        bool dispatchFinished = false;
        void Mark(string stage) => trace.Add(new(stage, state.Snapshot()));
        try
        {
            // NEW boundary attestation; no independent NPC stamp or blanket heartbeat bypass.
            uint id = Read(state.Data.SourceId, 0x5aaa6a, "+08 source ID");
            if (evidence is not null && (evidence.Frame != frame.Context.Frame || evidence.SourceId != id || string.IsNullOrWhiteSpace(evidence.Basis)))
                Fail(0x5aaa6a, "Missing matching held-root command-boundary evidence");
            if(!reachedPrefix || state.Queue.Count>0)
            {
            int oldAction = Read(state.Data.Action140, 0x5ae9ee, "+140 action");
            if (oldAction is not (0 or 1)) Fail(0x5ae9ee, "Current action outside finite 0/1 domain");
            if ((Read(state.Data.Flags138, 0x4b9eee, "+138 flags") & 0x200) == 0 &&
                (Read(state.Data.Flags138,0x4b9eee,"+138 flags")!=0 || Read(state.Data.Kind15C,0x5aeba2,"+15c kind")!=0 || spatial is null))
                Fail(0x4b9eee, "Non-player walk requires bounded kind0 spatial ownership");
            if (Read(state.Data.Kind15C, 0x5aeba2, "+15c kind") == 7)
                Fail(0x5aeba2, "Kind7 readiness owner-control branch unsupported");
            if(!reachedPrefix) CheckPair(state);
            }
            if (state.Queue.Recovered_TryPeekRaw(out var head))
            {
                if (head.KindAt0x00 is not (1 or 2)) Fail(0x5ae9ee, "Only command1/2 readiness supported");
                Mark("Readiness");
                state.Data = state.Data with { C = Known<Jianxia2.Server.GS.Actors.Recovered_RawNpcCommand>.Of(head) };
                Mark("CurrentCopy");
                if (!state.Queue.Recovered_TryPopRaw(out var popped) || popped != head)
                    throw new InvalidOperationException("NEW serialization violation: FIFO changed during visit");
                consumed = 1; Mark("Pop");
                spatial?.ObservePoppedCommand(state,visitToken,popped);
                state.Data = state.Data with { D = state.Data.C }; Mark("DequeuedCopy");
                state.Data = state.Data with { DispatchFlag158 = Known<byte>.Of(0) }; Mark("DispatchEntry");
                bool established;
                if (head.KindAt0x00 == 1) { if(spatial is null) Stop(state, Mark); else spatial.ApplyPoppedStop(state,visitToken,Mark); established = true; }
                else if (state.Queue.Count > 1) { Mark("RemainingCountDiscard"); established = false; }
                else established = spatial is null ? EstablishNear(state, Mark, resolver, visitToken, owned) : spatial.TryEstablishWalk(state,visitToken,Mark);
                // In this finite slice helpers never replace C; restoring the LOCAL NEW C
                // when 158==0 is therefore an identity assignment, never restoring old C.
                if (Read(state.Data.DispatchFlag158, 0x5ae845, "+158") == 0)
                { state.Data = state.Data with { C = Known<Jianxia2.Server.GS.Actors.Recovered_RawNpcCommand>.Of(head) }; Mark("RestoreNewCurrent"); }
                if (established)
                {
                    state.Data = state.Data with { S = state.Data.C }; Mark("SuccessfulCopy");
                    bool playerRoot=(Read(state.Data.Flags138,0x4b9eee,"+138 flags")&0x200)!=0;
                    if(!playerRoot && head.KindAt0x00==2)
                    {
                        var c=Read(state.Data.C,0x5af9b9,"Current command");
                        // Source command-notification metadata. Metric route tokens in
                        // operands1/2 remain a separate explicit NEW spatial adaptation.
                        state.Data=state.Data with {C=Known<Jianxia2.Server.GS.Actors.Recovered_RawNpcCommand>.Of(c with {OperandAt0x0c=unchecked(Attribute(state,0x99,0x5af9ce)<<16)})};
                        Mark("OrdinaryCommandSpeedPacked");
                    }
                    bool suppressed=playerRoot && ReadPlayer(state,0x5af9ff).Control5B20==id;
                    if(spatial is null) _ = Read(state.Data.Location, 0x5afa98, "Notification authoritative position");
                    Mark(suppressed ? "SuppressedByPlayerControl" : "CommandNotificationRequested");
                    if(spatial is not null) spatial.CaptureEstablishedEvent(state,visitToken,Mark,!suppressed);
                    dispatch = DispatchStatus.EstablishedWithNotificationDisposition;
                }
                else dispatch = DispatchStatus.ConsumedWithoutEstablish;
            }
            dispatchFinished = true;
            // Real prefix route selects only the POST-dispatch pair. A source-null
            // callback does not read the adjustment or invoke an action.
            if(reachedPrefix && Read(state.Data.Callback148,0x5aaa73,"+148 callback")==0)
            {
                Mark("NullActionCallback");
                return new(frame.Context.Frame,dispatch,ActionStatus.NotInvoked,consumed,null,trace.AsReadOnly());
            }
            CheckPair(state);
            int selected = Read(state.Data.Action140, 0x5aaa6f, "+140 action");
            Mark("ActionInvocation"); // select once; never recurse if action1 stops to action0
            if (selected == 0)
            {
                int counter = Read(state.Data.Idle18C4, 0x5bc86f, "+18c4 idle counter");
                if (counter > 180) Fail(0x5bc880, "UnsupportedIdleRegen", UnsupportedKind.IdleRegeneration);
                state.Data = state.Data with { Idle18C4 = Known<int>.Of(counter + 1) };
                action = ActionStatus.IdleIncremented; Mark("IdleIncrement");
            }
            else
            {
                if ((Attribute(state, 0xa8, 0x5bcb3d) & 2) != 0)
                { if(spatial is null) Stop(state, Mark); else spatial.ApplyForcedStop(state,visitToken,Mark); action = ActionStatus.Stopped; Mark("ActionStopped"); }
                else
                {
                    ClearMode(state, Mark);
                    if (Attribute(state, 0x177, 0x5bcbbe) > 0)
                        Fail(0x5bcbd0, "Positive A177 action accumulation unsupported");
                    if(spatial is not null)
                    { action=spatial.ApplySelectedWalk(frame,state,visitToken,Mark); return new(frame.Context.Frame,dispatch,action,consumed,null,trace.AsReadOnly()); }
                    var c = Read(state.Data.C, 0x5bcd91, "Current command");
                    int speed = (int)(unchecked((uint)c.OperandAt0x0c) >> 16);
                    if (speed == 0) speed = Attribute(state, 0x99, 0x5bcdea);
                    Mark("StepBoundary");
                    Fail(0x5bbd96, $"UnsupportedActionStep: selected native speed {speed}; target {c.OperandAt0x04},{c.OperandAt0x08}", UnsupportedKind.ActionStep);
                }
            }
            return new(frame.Context.Frame, dispatch, action, consumed, null, trace.AsReadOnly());
        }
        catch (FiniteBoundaryException ex)
        {
            if (!dispatchFinished) dispatch = consumed == 0 ? DispatchStatus.UnsupportedBeforePop : DispatchStatus.UnsupportedAfterPop;
            else action = ActionStatus.Unsupported;
            Mark("Unsupported");
            return new(frame.Context.Frame, dispatch, action, consumed, new(ex.PC, ex.Message, ex.Kind), trace.AsReadOnly());
        }
        finally { spatial?.EndVisit(state,visitToken); state.Visiting = false; }
    }

    private static bool EstablishNear(WalkState s, Action<string> mark, IWalkEstablishmentResolver? resolver, object visitToken, bool owned)
    {
        if(!NewEstablishmentPrelude(s,mark))return false;
        var location = Read(s.Data.Location, 0x5b68fc, "5ffd12 exact location/base coordinate result");
        var context = Read(s.Data.Context, 0x5e9ea4, "Movement context words");
        var c = Read(s.Data.C, 0x5b698e, "Current command");
        long fx = (long)location.BaseX * 1024 + location.OffsetX;
        long fy = (long)location.BaseY * 1024 + location.OffsetY;
        if (fx < int.MinValue || fx > int.MaxValue || fy < int.MinValue || fy > int.MaxValue)
            Fail(0x5b68fc, "NEW finite int32 fixed-coordinate domain exceeded", UnsupportedKind.ArithmeticDomain);
        long dx = (fx >> 10) - c.OperandAt0x04, dy = (fy >> 10) - c.OperandAt0x08;
        // Bound each difference before multiplication to avoid Int64 overflow.
        if (dx < -46340 || dx > 46340 || dy < -46340 || dy > 46340 || dx*dx + dy*dy > int.MaxValue)
            Fail(0x5ea5f0, "NEW finite signed-int32 distance domain exceeded", UnsupportedKind.ArithmeticDomain);
        if (dx*dx + dy*dy >= 256)
        {
            if (resolver is null) Fail(0x5e9f27, "UnsupportedDirectionBranch: non-near resolver requires direction/terrain dependencies", UnsupportedKind.DirectionResolver);
            var dataAtRequest = s.Data;
            var request = new WalkEstablishmentRequest(s.Snapshot(), (int)fx, (int)fy,
                visitToken, s.Queue.MutationVersion);
            var result = resolver!.Resolve(request);
            // NEW exact prefix/request fence before any resolver-derived root write.
            if (result is null || !ReferenceEquals(result.Request, request) ||
                !ReferenceEquals(s.Data, dataAtRequest) || s.Queue.MutationVersion != request.QueueMutationVersion)
                Fail(0x5b698e, "Resolver response is not bound to the exact active prefix", UnsupportedKind.DirectionResolver);
            if (result is WalkEstablishmentResolution.Unsupported unsupported)
                Fail(unsupported.PC, unsupported.Reason, UnsupportedKind.DirectionResolver);
            if (result is not WalkEstablishmentResolution.Supported)
                Fail(0x5b698e, "Unsupported resolver response kind", UnsupportedKind.DirectionResolver);
            var supported = (WalkEstablishmentResolution.Supported)result;
            if (supported.ContextBefore != context || supported.DirectionBefore != location.Direction ||
                supported.ContextAfter != (context with { Word14 = 0 }) ||
                supported.DirectionAfter < 0 || supported.DirectionAfter >= 64 ||
                supported.ProbeEvidence.Step != 10 || supported.ProbeEvidence.QueryResult != 0 ||
                string.IsNullOrWhiteSpace(supported.ProbeEvidence.Basis))
                Fail(0x5b698e, "Resolver changed fields outside the direct-clear profile", UnsupportedKind.DirectionResolver);
            // Source 5b698e ignores the numeric helper result, including zero or negative.
            s.Data = s.Data with { Context = Known<MovementContext>.Of(supported.ContextAfter) };
            mark("ClearEstablishmentContext14");
            s.Data = s.Data with { Location = Known<SourceLocation>.Of(location with { Direction = supported.DirectionAfter }) };
            mark("EstablishmentDirectionStore"); // 5b699f -> 6005ae, unconditionally.
        }
        else
        {
            s.Data = s.Data with { Context = Known<MovementContext>.Of(context with { Word10=0, Word14=0, Word1C=0 }) };
            mark("NearResolverReturnedZero"); // Native caller ignores numerical zero and retains direction.
            if (owned || resolver is not null)
            {
                s.Data = s.Data with { Location = Known<SourceLocation>.Of(location) };
                mark("EstablishmentDirectionStore"); // Explicit source same-value store in opt-in trace.
            }
        }
        if (Read(s.Data.Action140, 0x5b69ab, "+140") == 1)
        { s.Data = s.Data with { DispatchFlag158 = Known<byte>.Of(1) }; mark("RefreshAction1"); }
        else Install(s, 1, mark);
        return true;
    }
    internal static bool NewEstablishmentPrelude(WalkState s,Action<string> mark)
    {
        if (Attribute(s, 0x177, 0x5b65ec) > 0) Fail(0x5b65f5, "Positive A177 establishment accumulation unsupported");
        s.Data = s.Data with { Counter18CC = Known<int>.Of(0) }; mark("Reset18CC");
        ClearMode(s, mark);
        if (Attribute(s, 0x99, 0x5b66d6) <= 0) { mark("SourceSpeedFailure"); return false; }
        if ((Read(s.Data.Flags138,0x4b9eee,"+138 flags")&0x200)!=0 && (Attribute(s, 0xc1, 0x5b674b) & 8) == 0)
        {
            s.Data = s.Data with { FieldEFC = Known<int>.Of(0) }; mark("ClearEFC");
            RequireNoCompanion(s, 0x5b6780);
        }
        return true;
    }
    internal static void NewInstallWalk(WalkState s,Action<string> mark)
    {
        if(Read(s.Data.Action140,0x5b69ab,"+140")==1) { s.Data=s.Data with {DispatchFlag158=Known<byte>.Of(1)};mark("RefreshAction1"); }
        else Install(s,1,mark);
    }
    internal static void NewStop(WalkState s,Action<string> mark)=>Stop(s,mark);
    private static void Stop(WalkState s, Action<string> mark)
    {
        if((Read(s.Data.Flags138,0x4b9eee,"+138 flags")&0x200)!=0)RequireNoCompanion(s, 0x5b62a3);
        s.Data = s.Data with { Counter18B0 = Known<int>.Of(0), Idle18C4 = Known<int>.Of(0) };
        mark("StopCounters"); Install(s, 0, mark);
    }
    private static void Install(WalkState s, int action, Action<string> mark)
    {
        s.Data = s.Data with { Action140=Known<int>.Of(action), Callback148=Known<ulong>.Of(action==0 ? IdleCallback : WalkCallback), Callback150=Known<long>.Of(0) };
        mark("InstallActionPair");
        if ((Attribute(s, 0xc2, 0x5ab115) & 1) != 0) Fail(0x5ab162, "A C2 attribute setter unsupported after action/pair write");
        s.Data = s.Data with { DispatchFlag158=Known<byte>.Of(1) }; mark("ActionInstalled");
    }
    private static void ClearMode(WalkState s, Action<string> mark)
    {
        short field = Read(s.Data.Field14CC, 0x5b6666, "+14cc signed field");
        int flags = Read(s.Data.Flags1448, 0x4d48e2, "+1448 mode flags");
        if (field <= 100 && (flags & 0x100) != 0) Fail(0x5a9398, "Mounted mode helper outside finite on-foot domain");
        if (Attribute(s, 0x182, 0x5a942a) != 0) Fail(0x5a9433, "NEW finite refusal: A182 recalculation domain unsupported before helper write");
        s.Data = s.Data with { Flags1448=Known<int>.Of(flags & ~0x2000000) }; mark("ClearMode2000000");
        if ((flags & 0x100) != 0) Fail(0x5b66df, "Mounted speed branch unsupported after mode clear");
    }
    private static PlayerRelation ReadPlayer(WalkState s, uint pc)
    {
        int owner = Read(s.Data.OwnerIndex, pc, "+13c owner index");
        var player = Read(s.Data.Player, pc, "Matching player lookup");
        if (owner <= 0 || player.OwnerIndex != owner) Fail(pc, "Missing valid matching owner/player lookup");
        return player;
    }
    private static void RequireNoCompanion(WalkState s, uint pc)
    {
        if (ReadPlayer(s, pc).Companion5B2C != 0xff) Fail(pc, "Companion propagation outside finite explicit-ff domain");
    }
    private static void CheckPair(WalkState s)
    {
        int action = Read(s.Data.Action140, 0x5aaa6f, "+140");
        ulong expected = action == 0 ? IdleCallback : WalkCallback;
        if (action is not (0 or 1) || Read(s.Data.Callback148,0x5aaa73,"+148 callback") != expected || Read(s.Data.Callback150,0x5aaa7b,"+150 adjustment") != 0)
            Fail(0x5aaa73,"Unsupported or mismatched member-function callback pair");
    }
    private static int Attribute(WalkState s, int index, uint pc)
    {
        if (!s.Data.Attributes.TryGetValue(index, out int value)) Fail(pc, $"Unknown attribute A[{index:x}]", UnsupportedKind.MissingKnownValue);
        return value;
    }
    private static T Read<T>(Known<T> value, uint pc, string field)
    {
        if (!value.IsKnown) Fail(pc, "Unknown " + field, UnsupportedKind.MissingKnownValue);
        return value.Value;
    }
    [System.Diagnostics.CodeAnalysis.DoesNotReturn]
    private static void Fail(uint pc, string reason, UnsupportedKind kind = UnsupportedKind.Profile) => throw new FiniteBoundaryException(pc, reason, kind);
    private sealed class FiniteBoundaryException(uint pc, string reason, UnsupportedKind kind) : Exception(reason)
    { public uint PC { get; } = pc; public UnsupportedKind Kind { get; } = kind; }
}
