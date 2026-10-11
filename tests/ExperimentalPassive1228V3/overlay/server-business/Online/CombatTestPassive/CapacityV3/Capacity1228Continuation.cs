using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.CombatTestPassive;

namespace Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;

// Pure proposed storage-generation-3 policy. The authenticated Host provider is
// deliberately NOT implemented in this component. Synthetic providers test the
// contract only. Legacy pure policy is linked unchanged for open-window replay.
internal enum CapacityPhase { ClosedAwaitingReturn, ClosedInTown }
[Flags] internal enum CapacityCause { Count=1, JournalBytes=2, WindowBytes=4, SourceBytes=8, WholeBytes=16 }
internal enum ClosedSessionKind { Disconnect, Reconnect }
internal sealed record SealedIdentity(string SourceSha256,string WindowSha256,string JournalSha256);
internal sealed record CapacityTrigger(ushort Opcode,string RequestId,string OperationId,string PayloadSha256);
internal sealed record CapacityCloseFact(string SourceId,long CommitRevision,long AcceptedFrame,long SkippedDueThroughFrame,
    CapacityCause Cause,Passive1228HostCanonical Before,Passive1228HostCanonical After,
    long OpenSequence,bool SafetyStopped,int OriginalWaypointCount,string OriginalRouteSha256,CapacityTrigger? Trigger,long? StopAcceptedFrame=null);
internal sealed record ClosedSessionFact(string SourceId,long CommitRevision,long AcceptedFrame,SealedIdentity Sealed,
    CapacityPhase Phase,ClosedSessionKind Kind,Passive1228HostCanonical Current,Passive1228HostCanonical Prior);
internal sealed record CapacityReturnFact(string SourceId,long CommitRevision,long AcceptedFrame,SealedIdentity Sealed,
    string OperationId,string IntentSha256,long ReceiptIndex,Passive1228HostCanonical Before,
    Passive1228HostCanonical After,string IntentPayloadBase64,string ReceiptPayloadBase64,string ResolutionPayloadBase64);
internal sealed record CapacityClosedState(int StorageVersion,string PolicyId,PassiveOwner Owner,SealedIdentity Sealed,
    CapacityCloseFact Close,ClosedSessionFact? LatestSession,CapacityReturnFact? ReturnTail)
{
    [JsonIgnore] internal CapacityPhase Phase=>ReturnTail is not null||Close.After.Context.Map==100?CapacityPhase.ClosedInTown:CapacityPhase.ClosedAwaitingReturn;
    [JsonIgnore] internal long Sequence=>checked(Close.OpenSequence+(Close.SafetyStopped?1:0)+1+(ReturnTail is null?0:1));
    [JsonIgnore] internal bool Active=>false;
    [JsonIgnore] internal bool Selected=>false;
    [JsonIgnore] internal Passive1228HostCanonical PhaseBaseline=>ReturnTail?.After??Close.After;
    [JsonIgnore] internal Passive1228HostCanonical Current=>LatestSession?.Current??PhaseBaseline;
}
// An implementation must read the separate authentic Saved/candidate source and
// original ledger, not echo these supplied facts or deserialize them from Journal.
internal interface ICapacity1228IndependentFacts
{
    // CommitRevision is the complete Saved snapshot global commit, not an owner row commit.
    // AcceptedFrame is this owner's actual Saved source frame; TriggerFrontier is the actual pending admission.
    (PassiveState Open,Passive1228HostCanonical Canonical,SealedIdentity Sealed,long CommitRevision,long AcceptedFrame,long TriggerFrontier) ReadOpenBeforeClose(string sourceId);
    CapacityCloseFact ReadClose(string sourceId);
    ClosedSessionFact ReadSession(string sourceId);
    CapacityReturnFact ReadReturnAfterFullOriginalLedger(string sourceId);
}
internal static class Capacity1228Continuation
{
    internal const int StorageVersion=3,MaximumEntries=256,NormalEntryLimit=252;
    internal const string PolicyId="new-gs105-selected-passive1228-dual-capacity-v3";
    internal static CapacityClosedState Close(PassiveState open,Passive1228HostCanonical actual,
        SealedIdentity sealedIdentity,CapacityCloseFact supplied,ICapacity1228IndependentFacts independent)
    {
        ArgumentNullException.ThrowIfNull(independent);Identity(sealedIdentity);Canonical(actual);
        _=SelectedPassive1228.NextTickFrame(open); // full original Validate on every close, without a tick
        Need(open.PolicyId==SelectedPassive1228.PolicyId&&!open.Retired&&open.Selected&&
            open.Context==actual.Context&&open.Sequence is >=0 and <=NormalEntryLimit,"open_replay_anchor");
        var source=independent.ReadOpenBeforeClose(supplied.SourceId);
        Need(Same(source.Open,open)&&source.Canonical==actual&&source.Sealed==sealedIdentity&&
            source.CommitRevision>0&&source.CommitRevision<long.MaxValue-2&&source.AcceptedFrame>=open.LastFrame&&
            source.TriggerFrontier>=source.AcceptedFrame&&source.TriggerFrontier<int.MaxValue-180,"independent_open_anchor");
        var fact=independent.ReadClose(supplied.SourceId);Need(Same(fact,supplied),"independent_close");Fact(fact);
        Need(fact.Before==actual&&fact.OpenSequence==open.Sequence&&fact.CommitRevision==checked(source.CommitRevision+1)&&
            fact.AcceptedFrame==source.TriggerFrontier&&fact.SkippedDueThroughFrame==source.TriggerFrontier&&
            (fact.SafetyStopped?fact.StopAcceptedFrame==source.AcceptedFrame:fact.StopAcceptedFrame is null),"close_before");
        Need(fact.After.Context==actual.Context&&fact.After.AuthenticationSession==actual.AuthenticationSession,"close_no_business_effect");
        var m=actual.Movement;var after=fact.After.Movement;
        Need(after==(m with{Moving=false,DestinationX=m.X,DestinationZ=m.Z}),"close_stop_projection");
        Need(fact.SafetyStopped==m.Moving&&(!m.Moving||open.Sequence<NormalEntryLimit&&source.AcceptedFrame<SelectedPassive1228.NextTickFrame(open)),"stop_normal_budget");
        Need(fact.SafetyStopped?fact.OriginalWaypointCount is >0 and <=256&&Hex(fact.OriginalRouteSha256,64):
            fact.OriginalWaypointCount==0&&fact.OriginalRouteSha256=="","stop_source_shape");
        var result=new CapacityClosedState(StorageVersion,PolicyId,open.Context.Owner,sealedIdentity,fact,null,null);
        Validate(result);return result;
    }
    internal static CapacityClosedState ObserveSession(CapacityClosedState state,ClosedSessionFact supplied,
        ICapacity1228IndependentFacts independent)
    {
        Validate(state);ArgumentNullException.ThrowIfNull(independent);
        Need(supplied.Prior==state.Current,"session_live_prior");
        return ApplySession(state,supplied,independent);
    }
    private static CapacityClosedState ApplySession(CapacityClosedState state,ClosedSessionFact supplied,ICapacity1228IndependentFacts independent)
    {
        var fact=independent.ReadSession(supplied.SourceId);Need(Same(fact,supplied),"independent_session");
        Need(Hex(fact.SourceId,32)&&fact.Sealed==state.Sealed&&fact.Phase==state.Phase&&
            Enum.IsDefined(fact.Kind)&&fact.CommitRevision>LastCommit(state)&&fact.AcceptedFrame>=LastFrame(state),"session_anchor");
        var baseline=state.PhaseBaseline;var prior=fact.Prior;Canonical(fact.Current);Canonical(prior);
        Need(prior.Context==(baseline.Context with{Online=prior.Context.Online}),"session_prior_context");
        Need(!prior.Movement.Moving&&prior.Movement.X==baseline.Movement.X&&prior.Movement.Z==baseline.Movement.Z&&
            prior.Movement.DestinationX==prior.Movement.X&&prior.Movement.DestinationZ==prior.Movement.Z&&
            prior.Movement.Speed==baseline.Movement.Speed&&prior.Movement.SpeedEpoch==baseline.Movement.SpeedEpoch,"session_prior_position");
        Need(fact.Current.Context==(baseline.Context with{Online=fact.Kind==ClosedSessionKind.Reconnect}),"session_only_online");
        var m=fact.Current.Movement;var baseMove=baseline.Movement;
        Need(!m.Moving&&m.X==baseMove.X&&m.Z==baseMove.Z&&m.DestinationX==m.X&&m.DestinationZ==m.Z&&
            m.SpeedEpoch==baseMove.SpeedEpoch&&m.Speed==baseMove.Speed,"session_stopped_position");
        if(fact.Kind==ClosedSessionKind.Disconnect)
            Need(fact.Current.AuthenticationSession==prior.AuthenticationSession&&m.Session==prior.Movement.Session&&m.Sequence==prior.Movement.Sequence,"disconnect_actual_session");
        else
            // AuthResume can retain an independently authenticated valid ticket. Bind still creates a new movement session.
            Need(m.Session!=prior.Movement.Session&&m.Sequence==0,"reconnect_actual_bind");
        return state with{LatestSession=fact};
    }
    internal static CapacityClosedState Return(CapacityClosedState state,CapacityReturnFact supplied,
        ICapacity1228IndependentFacts independent,out bool replay)
    {
        Validate(state);ArgumentNullException.ThrowIfNull(independent);ReturnShape(supplied);
        if(state.ReturnTail is{} existing)
        {Need(existing.OperationId==supplied.OperationId&&Same(existing,supplied),"second_return");
            Need(Same(independent.ReadReturnAfterFullOriginalLedger(supplied.SourceId),existing),"replay_original_return_source");replay=true;return state;}
        return ApplyReturn(state,supplied,state.Current,independent,out replay);
    }
    private static CapacityClosedState ApplyReturn(CapacityClosedState state,CapacityReturnFact supplied,Passive1228HostCanonical prior,
        ICapacity1228IndependentFacts independent,out bool replay)
    {
        Need(state.Phase==CapacityPhase.ClosedAwaitingReturn&&prior.Context.Online,"return_phase");
        var fact=independent.ReadReturnAfterFullOriginalLedger(supplied.SourceId);Need(Same(fact,supplied),"independent_original_return");
        Need(fact.Sealed==state.Sealed&&fact.Before==prior&&fact.CommitRevision>LastCommit(state)&&
            fact.AcceptedFrame>=LastFrame(state),"return_anchor");
        var before=prior.Context;var after=fact.After.Context;
        Need(after.Owner==before.Owner&&after.Map==100&&before.Map==105&&after.MapEpoch!=before.MapEpoch&&
            after.Hp==after.MaxHp&&after.MaxHp==before.MaxHp&&after.Online&&
            after.ActorRevision==checked(before.ActorRevision+1)&&after.PlayerRevision==checked(before.PlayerRevision+1)&&
            after.CombatReceiptCount==checked(before.CombatReceiptCount+1)&&fact.ReceiptIndex==after.CombatReceiptCount&&
            (after with{Map=before.Map,MapEpoch=before.MapEpoch,Hp=before.Hp,ActorRevision=before.ActorRevision,
                PlayerRevision=before.PlayerRevision,CombatReceiptCount=before.CombatReceiptCount})==before,"return_original_fields");
        Need(fact.After.AuthenticationSession==fact.Before.AuthenticationSession&&!fact.After.Movement.Moving&&
            fact.After.Movement.DestinationX==fact.After.Movement.X&&fact.After.Movement.DestinationZ==fact.After.Movement.Z&&
            fact.After.Movement.Session!=fact.Before.Movement.Session&&fact.After.Movement.Sequence==0,"return_real_rebind");
        var result=state with{ReturnTail=fact,LatestSession=null};Validate(result);replay=false;return result;
    }
    internal static CapacityClosedState Replay(CapacityClosedState supplied,PassiveState open,
        Passive1228HostCanonical actualAtClose,ICapacity1228IndependentFacts independent)
    {
        Validate(supplied);var value=Close(open,actualAtClose,supplied.Sealed,supplied.Close,independent);
        // A return captures its actual input session itself. The provider must join
        // that Before to the authentic pre-return session fact. The fixed latest
        // slot only describes the CURRENT phase, not a fabricated session history.
        if(supplied.ReturnTail is{} tail)
        {
            var actual=independent.ReadReturnAfterFullOriginalLedger(tail.SourceId);
            Need(Same(actual,tail),"cold_return_source");
            Need(tail.Before.Context==(value.PhaseBaseline.Context with{Online=true}),"cold_return_baseline");
            // This temporary projection is local to the source-verified return. It
            // cannot be persisted as a made-up lifecycle event or reused elsewhere.
            value=ReturnFromVerifiedPrior(value,tail,independent);
        }
        if(supplied.LatestSession is{} session)value=ApplySession(value,session,independent);
        Need(Same(value,supplied),"cold_complete_projection");return value;
    }
    private static CapacityClosedState ReturnFromVerifiedPrior(CapacityClosedState state,CapacityReturnFact tail,ICapacity1228IndependentFacts independent)
    {
        Need(tail.Before.Context==(state.PhaseBaseline.Context with{Online=true}),"return_prior_context");
        var expected=state.PhaseBaseline.Movement;var actual=tail.Before.Movement;
        Need(!actual.Moving&&actual.X==expected.X&&actual.Z==expected.Z&&actual.DestinationX==actual.X&&actual.DestinationZ==actual.Z&&
            actual.Speed==expected.Speed&&actual.SpeedEpoch==expected.SpeedEpoch,"return_prior_position");
        // The provider supplies and validates the independent prior-session source
        // as part of ReadReturnAfterFullOriginalLedger. No arbitrary caller callback
        // is treated as proof here; complete Host implementation remains required.
        return ApplyReturn(state,tail,tail.Before,independent,out _);
    }
    internal static void Validate(CapacityClosedState state)
    {
        Need(state.StorageVersion==StorageVersion&&state.PolicyId==PolicyId,"storage_policy_version");Identity(state.Sealed);Fact(state.Close);
        Need(state.Owner==state.Close.Before.Context.Owner&&state.Sequence<=MaximumEntries&&state.Close.OpenSequence<=NormalEntryLimit,"closed_count_owner");
        Need(state.Close.After.Context==state.Close.Before.Context&&!state.Close.After.Movement.Moving,"closed_invariants");
        if(state.ReturnTail is{} tail){ReturnShape(tail);Need(state.Close.After.Context.Map==105&&tail.After.Context.Map==100,"town_origin");}
        if(state.LatestSession is{} session)Need(session.Phase==state.Phase&&session.Sealed==state.Sealed,"latest_phase");
    }
    internal static long LastCommit(CapacityClosedState s)=>s.LatestSession?.CommitRevision??s.ReturnTail?.CommitRevision??s.Close.CommitRevision;
    internal static long LastFrame(CapacityClosedState s)=>s.LatestSession?.AcceptedFrame??s.ReturnTail?.AcceptedFrame??s.Close.AcceptedFrame;
    internal static void Canonical(Passive1228HostCanonical c)
    {
        var p=c.Context;var m=c.Movement;
        Need(p.Owner.CharacterId>0&&p.Owner.Generation>0&&p.Map is 100 or 105&&Text(p.MapEpoch,64)&&p.Level==60&&p.Sect==0&&p.Route==0&&
            p.Learned1228==1&&p.PrerequisiteKnown&&p.WeaponType is >=-1 and <=14&&p.MaxHp==3000&&p.Hp is >=0 and <=3000&&
            p.ActorRevision>0&&p.ActorRevision<long.MaxValue-2&&p.PlayerRevision>0&&p.PlayerRevision<long.MaxValue-2&&
            p.CombatReceiptCount>=0&&p.CombatReceiptCount<long.MaxValue-2&&Text(c.AuthenticationSession,128),"canonical_context");
        Need(Text(m.Session,128)&&m.Sequence>=0&&m.Sequence<long.MaxValue-1&&m.SpeedEpoch>0&&m.Speed==4&&
            double.IsFinite(m.X)&&double.IsFinite(m.Z)&&double.IsFinite(m.DestinationX)&&double.IsFinite(m.DestinationZ),"canonical_movement");
    }
    private static void Fact(CapacityCloseFact f)
    {
        Need(Hex(f.SourceId,32)&&f.CommitRevision>0&&f.CommitRevision<long.MaxValue-2&&f.AcceptedFrame>=0&&
            f.SkippedDueThroughFrame>=f.AcceptedFrame&&f.SkippedDueThroughFrame<int.MaxValue-180&&
            f.OpenSequence is >=0 and <=NormalEntryLimit&&((int)f.Cause&~31)==0&&(int)f.Cause!=0,"close_fact_shape");
        Canonical(f.Before);Canonical(f.After);
        Need(f.SafetyStopped?f.StopAcceptedFrame is long stop&&stop>=0&&stop<=f.AcceptedFrame:f.StopAcceptedFrame is null,"stop_frame_shape");
        if(f.Trigger is{} t)Need(t.Opcode is 2011 or 2012 or 2702 or 2731&&t.RequestId is{Length:>0 and <=64}&&
            t.RequestId.All(char.IsAscii)&&(t.Opcode is 2011 or 2012?t.OperationId=="":Hex(t.OperationId,32))&&Hex(t.PayloadSha256,64),"trigger_shape");
    }
    private static void ReturnShape(CapacityReturnFact f)
    {
        Need(Hex(f.SourceId,32)&&Hex(f.OperationId,32)&&Hex(f.IntentSha256,64)&&f.CommitRevision>0&&f.CommitRevision<long.MaxValue-2&&
            f.AcceptedFrame>=0&&f.AcceptedFrame<int.MaxValue-180&&f.ReceiptIndex>0,"return_shape");Identity(f.Sealed);Canonical(f.Before);Canonical(f.After);
        using var intent=Payload(f.IntentPayloadBase64,1024);using var receipt=Payload(f.ReceiptPayloadBase64,1024);using var resolution=Payload(f.ResolutionPayloadBase64,4096);
        var i=intent.RootElement;var r=receipt.RootElement;var q=resolution.RootElement;
        Fields(i,"OperationId","Action","Generation","ExpectedActorRevision","ExpectedPlayerRevision","ExpectedTestRevision","MenuToken","MovementSession","ItemInstanceId","ItemGeneration","EquipmentSlot","TargetMap","SkillId","TargetId","TargetGeneration","ExpectedTargetRevision","SkillLevel","CombatEpoch","Version","RequestId");
        Fields(r,"OperationId","IntentSha256","Action","AcceptedUnixMs","ActorRevision","PlayerRevision","TestRevision");
        Fields(q,"Intent","UnixMs","Position","Equipment");
        Need(i.GetProperty("OperationId").GetString()==f.OperationId&&i.GetProperty("Action").GetString()=="travel-return"&&
            i.GetProperty("Generation").GetInt32()==f.Before.Context.Owner.Generation&&i.GetProperty("ExpectedActorRevision").GetInt64()==f.Before.Context.ActorRevision&&
            i.GetProperty("ExpectedPlayerRevision").GetInt64()==f.Before.Context.PlayerRevision&&i.GetProperty("ExpectedTestRevision").GetInt64()==f.Before.Context.CombatReceiptCount&&
            i.GetProperty("TargetMap").GetInt32()==100&&i.GetProperty("Version").GetInt32()==1,"return_raw_intent_join");
        foreach(string key in new[]{"MenuToken","MovementSession","CombatEpoch","RequestId"})Need(i.GetProperty(key).GetString()=="","return_normalized_intent");
        foreach(string key in new[]{"ItemInstanceId","ItemGeneration","EquipmentSlot","SkillId","TargetId","TargetGeneration","ExpectedTargetRevision","SkillLevel"})Need(i.GetProperty(key).GetInt64()==0,"return_no_other_intent");
        string digest=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(i,Capacity1228ByteBudget.Persisted))).ToLowerInvariant();
        Need(digest==f.IntentSha256&&r.GetProperty("IntentSha256").GetString()==digest&&r.GetProperty("OperationId").GetString()==f.OperationId&&
            r.GetProperty("Action").GetString()=="travel-return"&&r.GetProperty("ActorRevision").GetInt64()==f.After.Context.ActorRevision&&
            r.GetProperty("PlayerRevision").GetInt64()==f.After.Context.PlayerRevision&&r.GetProperty("TestRevision").GetInt64()==f.ReceiptIndex&&
            r.GetProperty("AcceptedUnixMs").GetInt64()>=0,"return_raw_receipt_join");
        Need(JsonSerializer.SerializeToUtf8Bytes(q.GetProperty("Intent")).AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(i))&&
            q.GetProperty("UnixMs").GetInt64()==r.GetProperty("AcceptedUnixMs").GetInt64()&&
            q.GetProperty("Position").GetProperty("Map").GetInt32()==105&&q.GetProperty("Equipment").ValueKind==JsonValueKind.Object,"return_raw_resolution_join");
        Fields(q.GetProperty("Position"),"Map","XQ16","YQ16");_=q.GetProperty("Position").GetProperty("XQ16").GetInt64();_=q.GetProperty("Position").GetProperty("YQ16").GetInt64();
    }
    private static JsonDocument Payload(string value,int maximum)
    {byte[] b;try{b=Convert.FromBase64String(value);}catch(FormatException){throw new InvalidDataException("capacity_v3_payload_base64");}
        Need(b.Length>0&&b.Length<=maximum&&Convert.ToBase64String(b)==value,"payload_budget");var d=JsonDocument.Parse(b);
        try{Capacity1228ByteBudget.Unique(d.RootElement);Need(d.RootElement.ValueKind==JsonValueKind.Object,"payload_object");return d;}catch{d.Dispose();throw;}}
    private static void Fields(JsonElement value,params string[] names)
    {Need(value.ValueKind==JsonValueKind.Object&&value.EnumerateObject().Select(x=>x.Name).SequenceEqual(names),"raw_field_shape");}
    internal static void Identity(SealedIdentity identity)=>Need(Hex(identity.SourceSha256,64)&&Hex(identity.WindowSha256,64)&&Hex(identity.JournalSha256,64),"sealed_identity");
    internal static bool Same<T>(T a,T b)=>JsonSerializer.SerializeToUtf8Bytes(a).AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(b));
    internal static bool Hex(string? x,int count)=>x is not null&&x.Length==count&&x.All(c=>char.IsAsciiDigit(c)||c is >= 'a' and <= 'f');
    private static bool Text(string? x,int max)=>x is not null&&!string.IsNullOrWhiteSpace(x)&&x.Length<=max;
    internal static void Need([DoesNotReturnIf(false)]bool okay,string code){if(!okay)throw new InvalidDataException("capacity_v3_"+code);}
}
