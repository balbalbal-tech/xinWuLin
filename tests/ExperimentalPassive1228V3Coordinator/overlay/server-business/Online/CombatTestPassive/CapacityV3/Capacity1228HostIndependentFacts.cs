using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;

internal sealed record Capacity1228HostVerifiedOwner(PassiveState Open,CapacityClosedState? Closed,Passive1228HostCanonical Current);
// Constructed only after the ORIGINAL complete receipt replay. The source side
// is read independently from the stored Journal/Window projections. Token strings
// establish latest-session consistency, not an unavailable authentication history.
internal sealed class Capacity1228HostIndependentFacts:ICapacity1228IndependentFacts,IPassive1228IndependentSource
{
    private readonly OnlineState snapshot;private readonly uint id;private readonly StoredCapacity1228HostOwner owner;
    private readonly StoredPassive1228HostSourceLedger source;private readonly Capacity1228CloseInput? input;
    private readonly PassiveState open;private readonly StoredPassive1228AuthorityWindow projected;
    private readonly IReadOnlyList<PassiveProposal> proposals;private readonly AdventureMapCatalog maps;
    private readonly SealedIdentity? seal;private Capacity1228HostVerifiedOwner? result;
    internal Capacity1228HostIndependentFacts(OnlineState snapshot,uint id,StoredCapacity1228HostOwner owner,StoredPassive1228HostSourceLedger source,
        PassiveState open,StoredPassive1228AuthorityWindow projected,IReadOnlyList<PassiveProposal> proposals,AdventureMapCatalog maps)
    {
        this.snapshot=snapshot;this.id=id;this.owner=owner;this.source=source;this.open=open;this.projected=projected;this.proposals=proposals;this.maps=maps;
        input=StoredCapacity1228HostModel.ReadSource(owner.Source.Prefix).Input;
        if(owner.Source.Close is not null)seal=Capacity1228ByteBudget.VerifySealReferences(owner.Journal,owner.Source,owner.Window);
    }
    internal Capacity1228HostVerifiedOwner Result=>result??throw new InvalidOperationException("capacity_v3_projection_incomplete");
    internal void ValidateProjections()
    {
        Need(result is null,"projection_reused");
        var window=Passive1228AuthorityWindow.ReadBounded(Passive1228StoredWorld.CompactRawTokens(owner.Window.Prefix));
        var journal=CombatTestPassive1228Journal.ReadBounded(Passive1228StoredWorld.CompactRawTokens(owner.Journal.Prefix));
        Need(Capacity1228Continuation.Same(projected,window),"independent_window_projection");
        var replay=CombatTestPassive1228Journal.Replay(journal,new Passive1228WindowReplayAuthority(window,this,Passive1228SourceView.Candidate));
        Need(Capacity1228Continuation.Same(replay,open)&&Capacity1228Continuation.Same(journal.Entries,proposals.Where(p=>p.Entry is not null).Select(p=>p.Entry!).ToList()),"independent_journal_projection");
        ValidateNpcGeometry();ValidateLifecycleCanonicalJoins();CapacityClosedState? closed=null;var current=StoredCapacity1228HostModel.Last(source);
        if(owner.Source.Close is{} close)
        {
            Need(input is not null&&seal is not null,"close_source_required");
            closed=new(3,Capacity1228Continuation.PolicyId,new(id,owner.Generation),seal,close,owner.Source.LatestSession,owner.Source.ReturnTail);
            closed=Capacity1228Continuation.Replay(closed,open,current,this);current=closed.Current;
        }
        else Need(input is null&&owner.Source.ReturnTail is null&&owner.Source.LatestSession is null,"open_has_no_continuation");
        Passive1228HostIndependentSource.ValidateCanonicalSnapshot(snapshot,id,current,maps);
        result=new(open,closed,current);
    }
    public Passive1228IndependentSourceResult ReadWindow(Passive1228SourceWindowKey key,Passive1228SourceView view)
    {
        Need(view==Passive1228SourceView.Candidate&&Passive1228AuthorityWindow.Key(projected)==key,"original_window_identity");
        return new(view,projected,Passive1228HostSourceLedger.Digest(source));
    }
    public (PassiveState Open,Passive1228HostCanonical Canonical,SealedIdentity Sealed,long CommitRevision,long AcceptedFrame,long TriggerFrontier) ReadOpenBeforeClose(string sourceId)
    {
        Need(input is not null&&seal is not null&&owner.Source.Close?.SourceId==sourceId,"close_input_source");
        StoredCapacity1228HostModel.ValidateCloseInput(input,source);
        // SavedWholeSha256 cannot be recomputed without its historical buffer.
        // Its declared global commit is joined to this actual source close; owner
        // frame is independently reconstructed from the full original prefix.
        return(open,StoredCapacity1228HostModel.Last(source),seal,input.SavedGlobalCommit,input.SavedOwnerFrame,input.TriggerFrontier);
    }
    public CapacityCloseFact ReadClose(string sourceId)
    {
        var close=owner.Source.Close;Need(close is not null&&close.SourceId==sourceId&&input is not null,"close_source_id");
        Need(input.BoundaryKind=="accepted-clock","request_close_original_admission_not_integrated");
        Need(input.RejectedCandidateSha256 is not null&&input.RejectedCandidateBytes is not null,"captured_rejected_candidate_reference");
        var before=StoredCapacity1228HostModel.Last(source);var route=RemainingRoute();
        var trigger=input.TriggerOpcode is ushort opcode?Capacity1228HostSourceCapture.ReadTrigger(opcode,Convert.FromBase64String(input.TriggerPayloadBase64!),before.Context.Owner,before):null;
        var expected=close with{Before=before,After=before with{Movement=before.Movement with{Moving=false,DestinationX=before.Movement.X,DestinationZ=before.Movement.Z}},
            CommitRevision=checked(input.SavedGlobalCommit+1),AcceptedFrame=input.TriggerFrontier,SkippedDueThroughFrame=input.TriggerFrontier,OpenSequence=open.Sequence,
            SafetyStopped=before.Movement.Moving,OriginalWaypointCount=route.Count,OriginalRouteSha256=route.Count>0?Passive1228HostSourceLedger.Digest(route):"",
            StopAcceptedFrame=before.Movement.Moving?input.SavedOwnerFrame:null,Trigger=trigger};
        Need(Capacity1228Continuation.Same(close,expected)&&before.Movement.Moving==(route.Count>0),"independent_close_fields");return expected;
    }
    public ClosedSessionFact ReadSession(string sourceId)
    {
        var fact=owner.Source.LatestSession;Need(fact is not null&&fact.SourceId==sourceId&&seal==fact.Sealed&&
            fact.Prior.Context.Owner==new PassiveOwner(id,owner.Generation)&&fact.Current.Context.Owner==fact.Prior.Context.Owner,"session_source_identity");
        // Full invariant projection is checked by the pure continuation. This
        // slot is the actual typed lifecycle capture, not a reconstructed login.
        Capacity1228Continuation.Canonical(fact.Prior);Capacity1228Continuation.Canonical(fact.Current);return fact;
    }
    public CapacityReturnFact ReadReturnAfterFullOriginalLedger(string sourceId)
    {
        var tail=owner.Source.ReturnTail;Need(tail is not null&&tail.SourceId==sourceId&&tail.Sealed==seal,"return_source_identity");
        var test=snapshot.CombatTestWorld!.Players[id];Need(tail.ReceiptIndex==test.Receipts.Count&&tail.ReceiptIndex==open.Context.CombatReceiptCount+1,"return_source_ordinal");
        var receipt=test.Receipts[^1];var resolution=test.Combat!.Resolutions.Single(x=>x.Intent.OperationId==tail.OperationId);
        Need(receipt.OperationId==tail.OperationId&&receipt.Action=="travel-return"&&receipt.IntentSha256==tail.IntentSha256&&
            Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(receipt,BusinessStore.Json))==tail.ReceiptPayloadBase64&&
            Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(resolution.Intent,BusinessStore.Json))==tail.IntentPayloadBase64&&
            Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(resolution,BusinessStore.Json))==tail.ResolutionPayloadBase64,"return_actual_original_ledger");
        return tail;
    }
    private IReadOnlyList<Vec3> RemainingRoute()
    {
        // Original navigation calculations were already replayed by the prefix
        // cursor. Reconstruct only its retained queue, without new arithmetic.
        Queue<Vec3> queue=[];
        foreach(var row in source.Records)
        {
            if(row.MovementAdmission is{} admission){queue.Clear();foreach(var p in admission.PlannedWaypoints)queue.Enqueue(p);}
            else if(row.CapacityStop is not null)queue.Clear();
            else if(row.Movement is{} move)
            {
                foreach(var segment in move.Segments)if(segment.Reached)
                    {Need(queue.Count>0&&queue.Peek()==segment.Waypoint,"close_original_route_queue");queue.Dequeue();}
            }
            else if(row.Before.Context.Map!=row.After.Context.Map||row.Before.Movement.Session!=row.After.Movement.Session||
                row.Lifecycle is not null&&!row.After.Context.Online)queue.Clear();
        }
        return Array.AsReadOnly(queue.ToArray());
    }
    private void ValidateLifecycleCanonicalJoins()
    {
        foreach(var row in source.Records.Where(x=>x.Kind==Passive1228HostSourceKind.Lifecycle))
        {
            var life=row.Lifecycle!;var before=row.Before;var after=row.After;
            Need(life.PreviousAuthenticationSession==before.AuthenticationSession&&life.CurrentAuthenticationSession==after.AuthenticationSession&&
                life.PreviousMovementSession==before.Movement.Session&&life.CurrentMovementSession==after.Movement.Session,"lifecycle_session_join");
            if(life.Kind==PassiveBoundaryKind.Disconnect)
            {
                Need(life.Reason is "disconnect" or "logout" or "session-replaced" or "shutdown" or "restart", "disconnect_reason");
                Need(before.Context.Online&&after==(before with{Context=before.Context with{Online=false},
                    Movement=before.Movement with{Moving=false,DestinationX=before.Movement.X,DestinationZ=before.Movement.Z}}),"disconnect_exact_projection");
            }
            else if(life.Kind==PassiveBoundaryKind.Reconnect)
            {
                Need(life.Reason=="reconnect"&&!before.Context.Online&&after.Context==(before.Context with{Online=true}),"reconnect_exact_context");
                Need(!before.Movement.Moving&&!after.Movement.Moving&&after.Movement.Session!=before.Movement.Session&&after.Movement.Sequence==0&&
                    after.Movement==(before.Movement with{Session=after.Movement.Session,Sequence=0}),"reconnect_exact_binding");
            }
            // Retire remains governed by the original complete kernel and
            // source shape. This coordinator never produces that operation.
        }
    }
    private void ValidateNpcGeometry()
    {
        foreach(var row in source.Records.Where(x=>x.Kind==Passive1228HostSourceKind.NpcSelection))
        {
            var n=row.Npc!;var p=n.ActualPosition;
            Need(row.Before.Context.Map==100&&p.X==row.Before.Movement.X&&p.Y==0&&p.Z==row.Before.Movement.Z&&
                n.ActualMovementSession==row.Before.Movement.Session&&!row.Before.Movement.Moving&&
                AdventureNavigation.Distance(p,new(76,0,79))<=AdventureNavigation.InteractionRadius&&
                AdventureNavigation.TryQuantize(p.X,p.Z,out var from)&&AdventureNavigation.TryQuantize(76,79,out var to)&&maps.ContainsSegment(from,to),"npc_original_contact_geometry");
        }
    }
    private static void Need([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(false)]bool okay,string code)=>Capacity1228Continuation.Need(okay,"host_source_"+code);
}
