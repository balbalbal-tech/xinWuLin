using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.CombatSkills;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;

// One admission token can exist only inside the real core's callback (or the
// current Saved request frontier). It is never serialized as a trusted boolean.
internal static class Capacity1228HostSourceCapture
{
    internal sealed class Clock
    {
        private readonly CombatSharedFrames core;private readonly int epoch;private readonly BusinessStore owner;
        private readonly string worldId;private int? pending;private Boundary? active;private bool pumping;
        internal Clock(TimeProvider time,BusinessStore store)
        {
            Need(!store.CapacityWriteEpochExhausted&&!store.CapacityWriteInProgress&&!store.WholeTransitionUnpublished&&store.State.Capacity1228World is not null,"clock_saved_epoch");
            _=store.ReadCapacity1228SavedBuffer();
            owner=store;worldId=store.State.Capacity1228World.WorldId;
            epoch=checked((int)store.State.Capacity1228World.AcceptedFrame);
            // AcceptedFrame is the highest actually Saved owner frontier, not a
            // claim that every online owner completed it. A fresh clock must not
            // silently skip another open owner's earlier pending due frame.
            foreach(var entry in store.State.Capacity1228World.Owners.Values)
            {
                if(entry.Source.Close is not null)continue;
                var source=StoredCapacity1228HostModel.ReadSource(entry.Source.Prefix).Ledger;
                if(!StoredCapacity1228HostModel.Last(source).Context.Online)continue;
                Need((source.Records.LastOrDefault()?.AcceptedFrame??source.InitialAcceptedFrame)==epoch,"clock_incomplete_owner_frontier");
            }
            core=new(time,epoch);
        }
        internal bool Owns(Boundary boundary)=>ReferenceEquals(active,boundary)&&pumping;
        internal int Pump(BusinessStore store,Func<Boundary,bool> consume)
        {
            Need(!pumping&&ReferenceEquals(owner,store)&&store.State.Capacity1228World?.WorldId==worldId,"clock_store_identity");
            pumping=true;int consumed=0;
            bool Invoke(int frame)
            {
                pending=frame;var boundary=new Boundary(store,frame,epoch,checked(frame-epoch),null,null,null,null,this);active=boundary;
                try
                {
                    CheckLight(store,boundary);
                    if(!consume(boundary))return false;
                    pending=null;consumed++;return true;
                }
                finally{boundary.Live=false;active=null;}
            }
            try
            {
                // The original core already advanced the failed frame. Retain it
                // here and retry that EXACT admission before asking for a new one.
                // A throw also leaves pending intact; no wall-time reconstruction.
                if(pending is int held&&!Invoke(held))return consumed;
                _=core.PumpAtEntryTime(Invoke);return consumed;
            }
            finally{pumping=false;}
        }
    }
    internal sealed class Boundary
    {
        internal readonly BusinessStore Store;internal readonly string WorldId;internal readonly OnlineState Held;
        internal readonly long WriteAttemptEpoch;internal readonly StoredCapacity1228HostWorld? HeldWorld;internal readonly long Frontier;
        internal string? HeldSha{get;private set;}internal int SavedReadAttempts{get;private set;}internal int LiveFingerprintChecks{get;private set;}
        internal readonly int? Epoch,Core;internal readonly ushort? Opcode;internal readonly uint? RequestOwner;
        private readonly byte[]? payload;private readonly string? payloadSha;private readonly Boundary? parent;private readonly Clock? clock;
        internal bool Live=true;
        internal Boundary(BusinessStore store,long frontier,int? epoch,int? core,ushort? opcode,byte[]? raw,uint? requestOwner,Boundary? parent,Clock? clock)
        {
            Store=store;Held=store.State;HeldWorld=Held.Capacity1228World;WorldId=HeldWorld?.WorldId??"";WriteAttemptEpoch=store.CapacityWriteAttemptEpoch;
            Frontier=frontier;Epoch=epoch;Core=core;Opcode=opcode;payload=raw?.ToArray();
            payloadSha=payload is null?null:CapacityMeasuredTicket.Digest(payload);RequestOwner=requestOwner;this.parent=parent;this.clock=clock;
        }
        internal void LockVerifiedFingerprint(string value){Need(HeldSha is null,"capture_fingerprint_once");HeldSha=value;}
        internal void CountSavedRead()=>SavedReadAttempts=checked(SavedReadAttempts+1);
        internal void CountLiveFingerprint()=>LiveFingerprintChecks=checked(LiveFingerprintChecks+1);
        internal byte[]? CopyPayload()=>payload?.ToArray();
        internal bool Valid=>Live&&(parent?.Valid??(Opcode is null?clock?.Owns(this)==true:true))&&
            (payload is null?payloadSha is null:CapacityMeasuredTicket.Digest(payload)==payloadSha);
    }
    // Only the owning clock constructs epoch/core pairs. The bridge does not
    // accept an unrelated caller scalar as the origin of an existing clock.
    internal static int ObserveClock(BusinessStore store,Clock clock,Func<Boundary,bool> consume)=>clock.Pump(store,consume);
    // A prior owner may already have committed this frame. Bind a new capture to
    // that real Saved snapshot while retaining the SAME active clock admission.
    internal static Boundary CurrentClockOwner(BusinessStore store,Boundary admitted)
    {
        Need(admitted.Valid&&admitted.Opcode is null&&ReferenceEquals(store,admitted.Store)&&
            store.State.Capacity1228World?.WorldId==admitted.WorldId&&!store.WholeTransitionUnpublished,"current_clock_owner");
        // Deliberately use the parent only for the still-active core admission:
        // its old write epoch may precede a legitimate other-owner commit. The
        // child must independently prove the new complete Saved snapshot.
        var child=new Boundary(store,admitted.Frontier,admitted.Epoch,admitted.Core,null,null,null,admitted,null);
        try{CheckHeld(store,child);return child;}
        catch{child.Live=false;throw;}
    }
    internal static T ObserveRequest<T>(BusinessStore store,uint id,ushort opcode,ReadOnlySpan<byte> exactPayload,Func<Boundary,T> consume)
    {
        var held=store.State;var world=held.Capacity1228World??throw new InvalidDataException("capacity_v3_world_required");
        var owner=world.Owners[id];var source=StoredCapacity1228HostModel.ReadSource(owner.Source.Prefix).Ledger;
        var current=StoredCapacity1228HostModel.Last(source);
        _=ReadTrigger(opcode,exactPayload,current.Context.Owner,current);
        long ownerFrame=source.Records.LastOrDefault()?.AcceptedFrame??source.InitialAcceptedFrame;
        // A request cannot assert a not-yet-admitted future frame. A pending clock
        // uses ObserveClock's actual token instead of this Saved request path.
        var boundary=new Boundary(store,Math.Max(world.AcceptedFrame,ownerFrame),null,null,opcode,exactPayload.ToArray(),id,null,null);
        try{CheckHeld(store,boundary);return consume(boundary);}finally{boundary.Live=false;}
    }
    internal static Capacity1228CloseInput CloseInput(BusinessStore store,uint id,Boundary boundary)
    {
        CheckHeld(store,boundary);Need(boundary.Opcode is null,"original_request_admission_hook_not_installed");Need(boundary.RequestOwner is null||boundary.RequestOwner==id,"request_owner_binding");var world=boundary.Held.Capacity1228World!;var owner=world.Owners[id];
        var source=StoredCapacity1228HostModel.ReadSource(owner.Source.Prefix);
        Need(source.Input is null&&owner.Source.Close is null,"close_once");
        var actualSaved=store.ReadCapacity1228SavedBuffer();
        var input=new Capacity1228CloseInput(1,CapacityMeasuredTicket.Digest(actualSaved),world.CommitRevision,
            source.Ledger.Records.LastOrDefault()?.AcceptedFrame??source.Ledger.InitialAcceptedFrame,boundary.Frontier,
            boundary.Opcode is null?"accepted-clock":"accepted-request",boundary.Epoch,boundary.Core,boundary.Opcode,
            boundary.CopyPayload() is byte[] raw?Convert.ToBase64String(raw):null);
        StoredCapacity1228HostModel.ValidateCloseInput(input,source.Ledger);CheckHeld(store,boundary);return input;
    }
    private static CapacityCloseFact CloseFact(BusinessStore store,uint id,Boundary boundary,CapacityCause cause,AdventureRouteSnapshot actualRoute)
    {
        var input=CloseInput(store,id,boundary);var owner=store.State.Capacity1228World!.Owners[id];
        var source=StoredCapacity1228HostModel.ReadSource(owner.Source.Prefix).Ledger;var before=StoredCapacity1228HostModel.Last(source);
        var journal=CombatTestPassive1228Journal.ReadBounded(Passive1228StoredWorld.CompactRawTokens(owner.Journal.Prefix));
        Need(actualRoute.AuthorityMatches&&actualRoute.State.Saved&&actualRoute.State.CharacterId==id&&actualRoute.State.CharacterGeneration==owner.Generation&&
            actualRoute.State.Session==before.Movement.Session&&actualRoute.State.LastSequence==before.Movement.Sequence&&
            actualRoute.State.Position.X==before.Movement.X&&actualRoute.State.Position.Y==0&&actualRoute.State.Position.Z==before.Movement.Z&&
            actualRoute.State.Moving==before.Movement.Moving&&actualRoute.RemainingWaypoints.Count<=256&&
            actualRoute.State.Moving==(actualRoute.RemainingWaypoints.Count>0),"close_actual_route");
        var after=before with{Movement=before.Movement with{Moving=false,DestinationX=before.Movement.X,DestinationZ=before.Movement.Z}};
        var trigger=boundary.Opcode is ushort opcode?ReadTrigger(opcode,boundary.CopyPayload()!,before.Context.Owner,before):null;
        var fact=new CapacityCloseFact(Guid.NewGuid().ToString("N"),checked(input.SavedGlobalCommit+1),input.TriggerFrontier,input.TriggerFrontier,cause,
            before,after,journal.Entries.Count,before.Movement.Moving,actualRoute.RemainingWaypoints.Count,
            before.Movement.Moving?Passive1228HostSourceLedger.Digest(actualRoute.RemainingWaypoints):"",trigger,before.Movement.Moving?input.SavedOwnerFrame:null);
        CheckHeld(store,boundary);return fact;
    }
    internal static void RebuildOpenProjection(OnlineState privateCandidate,uint id,CombatTestCombatService combat,AdventureMapCatalog maps)
    {
        var owner=privateCandidate.Capacity1228World!.Owners[id];
        var cursor=new Capacity1228HostHpCursor(privateCandidate,id,maps,materializeOpen:true);
        Need(ReferenceEquals(combat.ValidateWithHpCursor(privateCandidate,id,cursor),cursor),"materialize_original_cursor");
        cursor.CombatValidationCompleted();var actual=cursor.ReadOpenProjection();
        var source=StoredCapacity1228HostModel.ReadSource(owner.Source.Prefix).Ledger;
        var journal=CombatTestPassive1228Journal.CreateFresh(source.Initial.Context,source.InitialAcceptedFrame) with
        {Entries=actual.Proposals.Where(p=>p.Entry is not null).Select(p=>p.Entry!).ToList(),FinalStateSha256=SelectedPassive1228.Digest(actual.State)};
        owner.Journal=new(3,Capacity1228Continuation.PolicyId,JsonSerializer.SerializeToElement(journal),null,null,null);
        owner.Window=new(2,Capacity1228Continuation.PolicyId,JsonSerializer.SerializeToElement(actual.Window),null,null,null);
        // A second cold pass will compare these projections with independently
        // replayed source. This method neither writes nor labels anything Saved.
    }
    internal static StoredCapacity1228HostOwner SelectionCandidate(BusinessStore store,OnlineState privateCandidate,CombatTestCaller caller,string authenticatedTokenHash,
        AdventureMovementService movement,AdventureMapCatalog maps,CombatTestService originalNpc,PassiveSelection selection)
    {
        var held=store.State;var world=held.Capacity1228World??throw new InvalidDataException("capacity_v3_world_required");
        Need(!store.WholeTransitionUnpublished&&!world.Owners.ContainsKey(caller.CharacterId),"selection_saved_new_owner");
        string heldSha=PreparedWholeTransition.Fingerprint(held);
        Need(!ReferenceEquals(held,privateCandidate)&&!ReferenceEquals(held.Gameplay.Actors[caller.CharacterId],privateCandidate.Gameplay.Actors[caller.CharacterId])&&
            !ReferenceEquals(held.AdventurePlayers[caller.CharacterId],privateCandidate.AdventurePlayers[caller.CharacterId])&&
            heldSha==PreparedWholeTransition.Fingerprint(privateCandidate),"selection_exact_private_candidate");
        var actual=SelectedCanonical(held,caller,authenticatedTokenHash,movement);var menu=originalNpc.View(caller);
        var point=AdventureMapCatalog.Project(held.AdventurePlayers[caller.CharacterId].Position);
        Need(menu is not null&&menu.MenuToken.Length>0&&menu.ActorRevision==actual.Context.ActorRevision&&menu.PlayerRevision==actual.Context.PlayerRevision&&
            !actual.Movement.Moving&&movement.IsFullyStopped(caller.CharacterId,caller.PeerId)&&actual.Context.Map==100&&
            AdventureNavigation.Distance(point,new(76,0,79))<=AdventureNavigation.InteractionRadius&&
            AdventureNavigation.TryQuantize(point.X,point.Z,out var from)&&AdventureNavigation.TryQuantize(76,79,out var to)&&maps.ContainsSegment(from,to),"selection_original_npc_contact");
        long frame=world.AcceptedFrame;var begun=SelectedPassive1228.Begin(actual.Context,frame);var selected=SelectedPassive1228.Select(begun,actual.Context.Owner,actual.Context.MapEpoch,selection,frame);
        var expected=actual.Context with{ActorRevision=checked(actual.Context.ActorRevision+1),PlayerRevision=checked(actual.Context.PlayerRevision+1)};
        Need(!selected.Replay&&selected.Entry is not null&&selected.State.Selected&&selected.State.Sequence==1&&selected.State.Context==expected,"selection_original_policy");
        var after=actual with{Context=selected.State.Context};
        var inventory=JsonSerializer.Deserialize<StoredAdventureInventory>(JsonSerializer.SerializeToUtf8Bytes(held.AdventurePlayers[caller.CharacterId].Inventory,BusinessStore.Json),BusinessStore.Json)!;
        var raw=new StoredPassive1228HostSourceLedger(Passive1228HostSourceLedger.SchemaVersion,CombatTestPassive1228Journal.WorldPolicy,
            SelectedPassive1228.PolicyId,CombatTestPassive1228Journal.CatalogSha256,Guid.NewGuid().ToString("N"),world.CommitRevision,frame,actual,inventory,[]);
        var proof=new Passive1228NpcSource(selection.OperationId,Passive1228HostSourceLedger.Digest(selection),
            Passive1228HostSourceLedger.Digest(menu.MenuToken),CombatTestContract.NpcKey,selection,point,actual.Movement.Session,true,true,false);
        var row=new Passive1228HostSourceRecord(1,checked(world.CommitRevision+1),frame,Guid.NewGuid().ToString("N"),selection.OperationId,
            Passive1228HostSourceKind.NpcSelection,actual,after,proof,null,null,null,null,null);
        raw=raw with{Records=[row]};
        var initial=CombatTestPassive1228Journal.CreateFresh(actual.Context,frame);
        var empty=new StoredPassive1228AuthorityWindow(Passive1228AuthorityWindow.SchemaVersion,CombatTestPassive1228Journal.WorldPolicy,
            SelectedPassive1228.PolicyId,SelectedPassive1228.SourceLuaSha256,CombatTestPassive1228Journal.CatalogSha256,raw.WindowId,
            new(world.CommitRevision,frame,0,actual.Context,actual),new(world.CommitRevision,frame,0,actual.Context,actual),[]);
        var captured=new StoredCapacity1228HostOwner{CharacterId=caller.CharacterId,Generation=caller.Generation,
            Source=new(2,Capacity1228Continuation.PolicyId,StoredCapacity1228HostModel.EncodeSource(raw,null),null,null,null),
            Window=new(2,Capacity1228Continuation.PolicyId,JsonSerializer.SerializeToElement(empty),null,null,null),
            Journal=new(3,Capacity1228Continuation.PolicyId,JsonSerializer.SerializeToElement(initial),null,null,null)};
        Need(ReferenceEquals(store.State,held)&&!store.WholeTransitionUnpublished&&PreparedWholeTransition.Fingerprint(held)==heldSha&&
            PreparedWholeTransition.Fingerprint(privateCandidate)==heldSha,"selection_capture_saved_fence");
        // Select is a real revision mutation. Apply precisely its immutable result
        // to the private whole proposal; HP/test receipts/movement stay unchanged.
        privateCandidate.Gameplay.Actors[caller.CharacterId].Revision=selected.State.Context.ActorRevision;
        privateCandidate.AdventurePlayers[caller.CharacterId].Revision=selected.State.Context.PlayerRevision;
        return captured;
    }
    internal static void CaptureExecutedCommand(OnlineState actualHeld,OnlineState privateCandidate,uint id,
        CombatTestActionRequest originalRequest,Passive1228HostCanonical actualAfter,long acceptedFrame)
    {
        Need(!ReferenceEquals(actualHeld,privateCandidate)&&acceptedFrame==actualHeld.Capacity1228World?.AcceptedFrame,"command_private_candidate");
        var oldOwner=actualHeld.Capacity1228World!.Owners[id];var owner=privateCandidate.Capacity1228World!.Owners[id];
        var original=StoredCapacity1228HostModel.ReadSource(oldOwner.Source.Prefix);
        Need(original.Input is null&&oldOwner.Source.Close is null&&owner.Source.Close is null,"command_open_prefix");
        var before=StoredCapacity1228HostModel.Last(original.Ledger);var test=privateCandidate.CombatTestWorld!.Players[id];
        var receipt=test.Receipts.Last();var normalized=originalRequest with{RequestId="",MenuToken="",MovementSession=""};
        Need(test.Receipts.Count==actualHeld.CombatTestWorld!.Players[id].Receipts.Count+1&&
            receipt.OperationId==normalized.OperationId&&receipt.Action==normalized.Action&&
            receipt.IntentSha256==AdventureInitialPolicy.Digest(JsonSerializer.Serialize(normalized,BusinessStore.Json))&&
            normalized.ExpectedActorRevision==before.Context.ActorRevision&&normalized.ExpectedPlayerRevision==before.Context.PlayerRevision&&
            normalized.ExpectedTestRevision==before.Context.CombatReceiptCount,"command_actual_receipt");
        var resolution=test.Combat?.Resolutions.SingleOrDefault(x=>x.Intent.OperationId==receipt.OperationId);
        string? inventory=normalized.Action is "equip" or "unequip"?Passive1228HostSourceLedger.Digest(new
            {Before=actualHeld.AdventurePlayers[id].Inventory,After=privateCandidate.AdventurePlayers[id].Inventory}):null;
        var proof=new Passive1228CommandSource(receipt.OperationId,receipt.Action,test.Receipts.Count,
            Passive1228HostSourceLedger.Digest(receipt),resolution is null?null:Passive1228HostSourceLedger.Digest(resolution),inventory,normalized);
        AppendSource(actualHeld,privateCandidate,id,acceptedFrame,Passive1228HostSourceKind.CombatCommand,before,actualAfter,proof,null);
    }
    internal static void CaptureAcceptedClock(OnlineState actualHeld,OnlineState privateCandidate,uint id,Boundary admitted,
        PassiveState fullyReplayedOpen,Passive1228HostCanonical actualAfter)
    {
        CheckHeld(admitted.Store,admitted);
        Need(admitted.Valid&&admitted.Opcode is null&&ReferenceEquals(actualHeld,admitted.Held)&&
            admitted.Epoch is not null&&admitted.Core is not null,"clock_actual_admission");
        Need(actualHeld.Capacity1228World!.Owners[id].Source.Close is null&&privateCandidate.Capacity1228World!.Owners[id].Source.Close is null,"clock_closed_window");
        var before=StoredCapacity1228HostModel.Last(StoredCapacity1228HostModel.ReadSource(actualHeld.Capacity1228World.Owners[id].Source.Prefix).Ledger);
        Need(fullyReplayedOpen.Context==before.Context,"clock_original_open");
        Need(SelectedPassive1228.NextTickFrame(fullyReplayedOpen)<=admitted.Frontier,"clock_due_source_required");
        var state=fullyReplayedOpen;
        while(SelectedPassive1228.NextTickFrame(state)<=admitted.Frontier)
            state=SelectedPassive1228.Tick(state,state.Context.Owner,state.Context.MapEpoch,SelectedPassive1228.NextTickFrame(state)).State;
        Need(actualAfter==(before with{Context=state.Context}),"clock_actual_hp_only");
        AppendSource(actualHeld,privateCandidate,id,admitted.Frontier,Passive1228HostSourceKind.AcceptedClock,before,actualAfter,null,new(admitted.Epoch.Value,admitted.Core.Value));
    }
    private static void AppendSource(OnlineState held,OnlineState next,uint id,long frame,Passive1228HostSourceKind kind,
        Passive1228HostCanonical before,Passive1228HostCanonical after,Passive1228CommandSource? command,Passive1228ClockSource? clock)
    {
        var owner=next.Capacity1228World!.Owners[id];Need(owner.Source.Close is null&&held.Capacity1228World!.Owners[id].Source.Close is null,"append_closed_window");var source=StoredCapacity1228HostModel.ReadSource(held.Capacity1228World!.Owners[id].Source.Prefix).Ledger;
        Need(before==StoredCapacity1228HostModel.Last(source)&&before.Context.Owner==after.Context.Owner&&before.Context.Owner==new PassiveOwner(id,owner.Generation),"append_actual_owner");
        long commit=checked(held.Capacity1228World.CommitRevision+1);
        var record=new Passive1228HostSourceRecord(source.Records.Count+1L,commit,frame,Guid.NewGuid().ToString("N"),command?.OperationId??Guid.NewGuid().ToString("N"),kind,
            before,after,null,command,null,null,clock,null);
        source=source with{Records=[..source.Records,record]};
        owner.Source=owner.Source with{Prefix=StoredCapacity1228HostModel.EncodeSource(source,null)};
        next.Capacity1228World.CommitRevision=commit;next.Capacity1228World.AcceptedFrame=Math.Max(next.Capacity1228World.AcceptedFrame,frame);
    }
    internal static void CaptureMovementBatch(OnlineState held,OnlineState next,Passive1228MovementBatch batch,long acceptedFrame)
    {
        Need(!ReferenceEquals(held,next)&&batch.CapacityStops.Count==0&&acceptedFrame==held.Capacity1228World?.AcceptedFrame,"movement_batch_open_only");batch.Validate();
        long commit=checked(held.Capacity1228World!.CommitRevision+1);string commitId=Guid.NewGuid().ToString("N");HashSet<uint> consumed=[];
        void Add(uint id,AdventureMovementState actualBefore,AdventureMovementState actualAfter,Passive1228HostSourceKind kind,
            Passive1228MovementAdmissionSource? admission,Passive1228MovementSource? movement)
        {
            Need(consumed.Add(id),"movement_batch_owner_once");var owner=next.Capacity1228World!.Owners[id];
            Need(owner.Source.Close is null&&held.Capacity1228World.Owners[id].Source.Close is null,"movement_closed_window");
            var raw=StoredCapacity1228HostModel.ReadSource(held.Capacity1228World.Owners[id].Source.Prefix).Ledger;
            var before=StoredCapacity1228HostModel.Last(raw);var recomputedBefore=CandidateCanonical(held,id,before.AuthenticationSession,actualBefore);
            Need(before==recomputedBefore,"movement_actual_before");var after=CandidateCanonical(next,id,before.AuthenticationSession,actualAfter);
            var row=new Passive1228HostSourceRecord(raw.Records.Count+1L,commit,acceptedFrame,commitId,Guid.NewGuid().ToString("N"),kind,
                before,after,null,null,movement,null,null,admission);
            raw=raw with{Records=[..raw.Records,row]};owner.Source=owner.Source with{Prefix=StoredCapacity1228HostModel.EncodeSource(raw,null)};
        }
        foreach(var q in batch.Admissions)Add(q.CharacterId,q.Before.State,q.After.State,Passive1228HostSourceKind.MovementAdmission,q.Source,null);
        foreach(var q in batch.Checkpoints)Add(q.CharacterId,q.Before.State,q.After.State,
            q.BeforePosition==q.AfterPosition?Passive1228HostSourceKind.MovementRouteCompletion:Passive1228HostSourceKind.MovementCheckpoint,null,q.Source);
        Need(consumed.Count>0,"movement_nonempty");next.Capacity1228World!.CommitRevision=commit;
        next.Capacity1228World.AcceptedFrame=Math.Max(next.Capacity1228World.AcceptedFrame,acceptedFrame);batch.Validate();
    }
    internal static Passive1228HostCanonical CandidateCanonical(OnlineState actualCandidate,uint id,string retainedAuthenticationSession,AdventureMovementState actualPrepared)
    {
        var p=actualCandidate.AdventurePlayers[id];var a=actualCandidate.Gameplay.Actors[id];var test=actualCandidate.CombatTestWorld!.Players[id];
        var point=AdventureMapCatalog.Project(p.Position);
        Need(actualPrepared.CharacterId==id&&actualPrepared.CharacterGeneration==p.CharacterGeneration&&actualPrepared.PositionRevision==p.Revision&&
            actualPrepared.Position==point&&actualPrepared.GsMap==p.Position.Map,"candidate_actual_movement_binding");
        var context=new PassiveContext(new(id,p.CharacterGeneration),Passive1228HostIndependentSource.MapEpoch(actualCandidate,id),p.Position.Map,
            a.Level,p.Sect,p.Route,test.Learned.GetValueOrDefault(1228),test.Learned.GetValueOrDefault(1223)>=1||test.Learned.GetValueOrDefault(1224)>=1,
            CombatTestItemPolicy.EquippedStats(p).WeaponType,p.Hp,p.MaxHp,a.Revision,p.Revision,test.Receipts.Count,true);
        var value=new Passive1228HostCanonical(context,retainedAuthenticationSession,new(actualPrepared.Session,actualPrepared.LastSequence,
            actualPrepared.Moving,point.X,point.Z,actualPrepared.Destination.X,actualPrepared.Destination.Z,1,actualPrepared.Speed));
        Capacity1228Continuation.Canonical(value);return value;
    }
    internal static void CaptureClockClose(BusinessStore store,OnlineState privateCandidate,uint id,Boundary admitted,
        OnlineState rejectedActualCandidate,AdventureRouteSnapshot actualBefore)
    {
        Need(!ReferenceEquals(store.State,privateCandidate)&&!ReferenceEquals(store.State,rejectedActualCandidate),"close_private_candidate");
        var savedBytes=store.ReadCapacity1228SavedBuffer();
        var rejectedBytes=Capacity1228HostSnapshotCodec.EncodeExact(rejectedActualCandidate,privateCandidate:true);
        var saved=Capacity1228HostMeasured.Capture(savedBytes);var candidate=Capacity1228HostMeasured.Capture(rejectedBytes,candidate:true);
        var decision=Capacity1228HostMeasured.Evaluate(saved,candidate,savedBytes,id);
        Need(decision.Kind==CapacityDecisionKind.CloseCurrent&&decision.Reasons!=0,"actual_candidate_requires_close");
        var input=CloseInput(store,id,admitted) with{RejectedCandidateSha256=CapacityMeasuredTicket.Digest(rejectedBytes),RejectedCandidateBytes=rejectedBytes.Length};
        var fact=CloseFact(store,id,admitted,decision.Reasons,actualBefore);
        var owner=privateCandidate.Capacity1228World!.Owners[id];var raw=StoredCapacity1228HostModel.ReadSource(owner.Source.Prefix).Ledger;
        owner.Source=owner.Source with{Prefix=StoredCapacity1228HostModel.EncodeSource(raw,input),Close=fact};
        owner.Window=owner.Window with{Close=fact};owner.Journal=owner.Journal with{Close=fact};
        _=Capacity1228ByteBudget.ComputeSeal(owner.Journal,owner.Source,owner.Window);
        privateCandidate.Capacity1228World.CommitRevision=checked(store.State.Capacity1228World!.CommitRevision+1);
        privateCandidate.Capacity1228World.AcceptedFrame=Math.Max(privateCandidate.Capacity1228World.AcceptedFrame,admitted.Frontier);
        CheckHeld(store,admitted);
    }
    internal static CapacityReturnFact CaptureExecutedReturn(OnlineState actualHeld,OnlineState privateCandidate,uint id,
        CapacityClosedState before,Passive1228HostCanonical actualAfter,long acceptedFrame)
    {
        RequireHeldClosed(actualHeld,id,before);Need(acceptedFrame==actualHeld.Capacity1228World!.AcceptedFrame,"return_saved_frame");
        Need(before.ReturnTail is null&&before.Phase==CapacityPhase.ClosedAwaitingReturn&&!ReferenceEquals(actualHeld,privateCandidate),"return_private_once");
        var test=privateCandidate.CombatTestWorld!.Players[id];var priorTest=actualHeld.CombatTestWorld!.Players[id];
        Need(test.Receipts.Count==priorTest.Receipts.Count+1,"return_receipt_once");var receipt=test.Receipts[^1];
        var resolution=test.Combat!.Resolutions.Single(x=>x.Intent.OperationId==receipt.OperationId);
        Need(receipt.Action=="travel-return"&&resolution.Intent.Action=="travel-return"&&
            resolution.Intent.ExpectedActorRevision==before.Current.Context.ActorRevision&&resolution.Intent.ExpectedPlayerRevision==before.Current.Context.PlayerRevision&&
            resolution.Intent.ExpectedTestRevision==priorTest.Revision,"return_original_cas");
        return new(Guid.NewGuid().ToString("N"),checked(actualHeld.Capacity1228World!.CommitRevision+1),acceptedFrame,before.Sealed,
            receipt.OperationId,receipt.IntentSha256,test.Receipts.Count,before.Current,actualAfter,
            Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(resolution.Intent,BusinessStore.Json)),
            Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(receipt,BusinessStore.Json)),
            Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(resolution,BusinessStore.Json)));
    }
    // This is called with the original authenticated selected caller. Account,
    // generation and live Movement.Bind ownership are independently joined here;
    // this helper does not pretend a cold token string proves past authentication.
    internal static Passive1228HostCanonical SelectedCanonical(OnlineState state,CombatTestCaller caller,string authenticatedTokenHash,
        AdventureMovementService movement)
    {
        Need(caller.PeerId>0&&state.Characters.TryGetValue(caller.CharacterId,out var character)&&character.Account==caller.Account&&
            authenticatedTokenHash.Length is >0 and <=128,"selected_original_owner");
        var p=state.AdventurePlayers[caller.CharacterId];var a=state.Gameplay.Actors[caller.CharacterId];var test=state.CombatTestWorld!.Players[caller.CharacterId];
        var route=movement.ReadRoute(caller.CharacterId,caller.PeerId)??throw new InvalidDataException("capacity_v3_actual_bound_owner_missing");
        Need(movement.IsSaved&&route.AuthorityMatches&&route.State.Saved&&caller.Generation==p.CharacterGeneration&&a.Generation==p.CharacterGeneration,"selected_actual_bind");
        var point=AdventureMapCatalog.Project(p.Position);var m=route.State;
        Need(m.Position==point&&m.PositionRevision==p.Revision,"selected_original_position");
        var context=new PassiveContext(new(caller.CharacterId,p.CharacterGeneration),Passive1228HostIndependentSource.MapEpoch(state,caller.CharacterId),
            p.Position.Map,a.Level,p.Sect,p.Route,test.Learned.GetValueOrDefault(1228),test.Learned.GetValueOrDefault(1223)>=1||test.Learned.GetValueOrDefault(1224)>=1,
            CombatTestItemPolicy.EquippedStats(p).WeaponType,p.Hp,p.MaxHp,a.Revision,p.Revision,test.Receipts.Count,true);
        var result=new Passive1228HostCanonical(context,authenticatedTokenHash,new(m.Session,m.LastSequence,m.Moving,point.X,point.Z,m.Destination.X,m.Destination.Z,1,m.Speed));
        Capacity1228Continuation.Canonical(result);return result;
    }
    internal static ClosedSessionFact Reconnect(BusinessStore store,StoredCapacity1228HostOwner owner,CapacityClosedState prior,
        CombatTestCaller caller,string authenticatedTokenHash,AdventureMovementService movement,long acceptedFrame)
    {
        var held=store.State;RequireHeldClosed(held,caller.CharacterId,prior);Need(acceptedFrame==held.Capacity1228World!.AcceptedFrame,"session_saved_frame");Need(!store.WholeTransitionUnpublished&&ReferenceEquals(held.Capacity1228World!.Owners[caller.CharacterId],owner),"session_held");
        string fingerprint=PreparedWholeTransition.Fingerprint(held);
        var current=SelectedCanonical(held,caller,authenticatedTokenHash,movement);
        Need(!current.Movement.Moving&&current.Movement.Session!=prior.Current.Movement.Session&&current.Movement.Sequence==0&&
            current.Context==(prior.PhaseBaseline.Context with{Online=true}),"session_actual_rebind");
        var value=new ClosedSessionFact(Guid.NewGuid().ToString("N"),checked(held.Capacity1228World.CommitRevision+1),acceptedFrame,
            prior.Sealed,prior.Phase,ClosedSessionKind.Reconnect,current,prior.Current);
        Need(ReferenceEquals(held,store.State)&&fingerprint==PreparedWholeTransition.Fingerprint(held)&&!store.WholeTransitionUnpublished,"session_capture_changed");return value;
    }
    internal static ClosedSessionFact Disconnect(BusinessStore store,StoredCapacity1228HostOwner owner,CapacityClosedState prior,
        CombatTestCaller caller,AdventureMovementService movement,long acceptedFrame)
    {
        var held=store.State;RequireHeldClosed(held,caller.CharacterId,prior);Need(acceptedFrame==held.Capacity1228World!.AcceptedFrame,"session_saved_frame");Need(!store.WholeTransitionUnpublished&&ReferenceEquals(held.Capacity1228World!.Owners[caller.CharacterId],owner)&&
            movement.IsSaved&&movement.IsFullyStopped(caller.CharacterId,caller.PeerId)&&owner.Generation==caller.Generation&&
            held.Characters[caller.CharacterId].Account==caller.Account,"disconnect_actual_owner");
        var actual=movement.State(caller.CharacterId,caller.PeerId)??throw new InvalidDataException("capacity_v3_disconnect_bind");
        Need(actual.Session==prior.Current.Movement.Session&&actual.LastSequence==prior.Current.Movement.Sequence&&
            actual.Position.X==prior.Current.Movement.X&&actual.Position.Z==prior.Current.Movement.Z,"disconnect_actual_session");
        return new(Guid.NewGuid().ToString("N"),checked(held.Capacity1228World.CommitRevision+1),acceptedFrame,prior.Sealed,prior.Phase,
            ClosedSessionKind.Disconnect,prior.Current with{Context=prior.Current.Context with{Online=false}},prior.Current);
    }
    private static void RequireHeldClosed(OnlineState held,uint id,CapacityClosedState supplied)
    {
        var owner=held.Capacity1228World?.Owners.GetValueOrDefault(id)??throw new InvalidDataException("capacity_v3_closed_owner_missing");
        Need(owner.Source.Close is not null,"closed_saved_fact_required");
        var seal=Capacity1228ByteBudget.ComputeSeal(owner.Journal,owner.Source,owner.Window);
        var stored=new CapacityClosedState(Capacity1228Continuation.StorageVersion,Capacity1228Continuation.PolicyId,
            new(id,owner.Generation),seal,owner.Source.Close,owner.Source.LatestSession,owner.Source.ReturnTail);
        Capacity1228Continuation.Validate(stored);
        Need(Capacity1228Continuation.Same(stored,supplied),"closed_actual_held_prior");
    }
    internal static CapacityTrigger ReadTrigger(ushort opcode,ReadOnlySpan<byte> raw,PassiveOwner owner,Passive1228HostCanonical before)
    {
        Need(raw.Length is >0 and <=StoredCapacity1228HostModel.MaximumWirePayload,"trigger_original_frame_budget");
        using var doc=JsonDocument.Parse(raw.ToArray(),new(){MaxDepth=16});UniqueWire(doc.RootElement);
        Need(doc.RootElement.GetProperty("version").GetInt32()==1&&doc.RootElement.GetProperty("requestId").ValueKind==JsonValueKind.String,"trigger_exact_envelope");
        var strict=new JsonSerializerOptions(WireJson.Options){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict};
        Versioned request=opcode switch
        {
            2011=>JsonSerializer.Deserialize<AdventureMoveRequest>(raw,strict)!,2012=>JsonSerializer.Deserialize<AdventureStopRequest>(raw,strict)!,
            2702=>JsonSerializer.Deserialize<CombatTestActionRequest>(raw,strict)!,2731=>JsonSerializer.Deserialize<CombatTestPassive1228SelectRequest>(raw,strict)!,
            _=>throw new InvalidDataException("capacity_v3_trigger_opcode")
        };
        Need(request is not null&&request.Version==1&&request.RequestId.Length is >0 and <=64&&request.RequestId.All(c=>char.IsAsciiLetterOrDigit(c)||c is '_' or '-' or '.'),"trigger_original_request");
        string operation="";
        if(request is AdventureMovementCommand move)
            Need(move.CharacterId==owner.CharacterId&&move.CharacterGeneration==owner.Generation&&move.Session==before.Movement.Session&&
                move.Sequence>before.Movement.Sequence&&move.Sequence<long.MaxValue,"trigger_movement_owner");
        else if(request is CombatTestActionRequest command)
        {operation=command.OperationId;Need(command.Generation==owner.Generation&&command.ExpectedActorRevision==before.Context.ActorRevision&&
            command.ExpectedPlayerRevision==before.Context.PlayerRevision&&command.ExpectedTestRevision==before.Context.CombatReceiptCount&&command.MovementSession==before.Movement.Session,"trigger_combat_cas");}
        else if(request is CombatTestPassive1228SelectRequest select)
        {operation=select.OperationId;Need(select.Generation==owner.Generation&&select.ExpectedActorRevision==before.Context.ActorRevision&&
            select.ExpectedPlayerRevision==before.Context.PlayerRevision&&select.ExpectedCombatReceiptCount==before.Context.CombatReceiptCount&&select.MovementSession==before.Movement.Session,"trigger_selection_cas");}
        Need(opcode is 2011 or 2012?operation=="":Capacity1228Continuation.Hex(operation,32),"trigger_operation");
        return new(opcode,request.RequestId,operation,CapacityMeasuredTicket.Digest(raw));
    }
    private static void UniqueWire(JsonElement element)
    {
        if(element.ValueKind==JsonValueKind.Object){HashSet<string> names=new(StringComparer.OrdinalIgnoreCase);foreach(var p in element.EnumerateObject())
            {Need(names.Add(p.Name),"trigger_duplicate_key");UniqueWire(p.Value);}}
        else if(element.ValueKind==JsonValueKind.Array)foreach(var x in element.EnumerateArray())UniqueWire(x);
    }
    private static void CheckIdentity(BusinessStore store,Boundary boundary)=>Need(boundary.Valid&&ReferenceEquals(store,boundary.Store)&&
        !store.CapacityWriteEpochExhausted&&!store.CapacityWriteInProgress&&store.CapacityWriteAttemptEpoch==boundary.WriteAttemptEpoch&&
        store.State.Capacity1228World?.WorldId==boundary.WorldId&&ReferenceEquals(store.State,boundary.Held)&&
        ReferenceEquals(store.State.Capacity1228World,boundary.HeldWorld)&&boundary.HeldWorld is not null&&
        !store.WholeTransitionUnpublished&&!store.SecondLessonUnpublished&&!store.HasPreparedWholeHold&&store.PendingWantedMapEntry is null,"capture_saved_fence");
    private static void CheckLight(BusinessStore store,Boundary boundary)
    {
        CheckIdentity(store,boundary);
        Need(store.HasUnpublishedDurableSnapshot?.Invoke()!=true&&store.HasIncompleteSourceSlice?.Invoke()!=true,"capture_saved_fence");
        CheckIdentity(store,boundary);
    }
    // A cheap no-source frame proves only active admission. The first actual
    // capture locks a before-image, proves disk/live equality with the original
    // strict reader, then rechecks that SAME image after all guard callbacks.
    // No callback runs after the final fingerprint; identity is checked again.
    internal static void CheckHeld(BusinessStore store,Boundary boundary)
    {
        CheckLight(store,boundary);
        if(boundary.HeldSha is null)
        {
            boundary.CountLiveFingerprint();
            var before=PreparedWholeTransition.Fingerprint(store.State);
            boundary.CountSavedRead();
            _=store.ReadCapacity1228SavedBuffer();
            CheckLight(store,boundary);
            boundary.CountLiveFingerprint();
            Need(PreparedWholeTransition.Fingerprint(store.State)==before,"capture_saved_fence");
            CheckIdentity(store,boundary);
            boundary.LockVerifiedFingerprint(before);
        }
        else
        {
            boundary.CountLiveFingerprint();
            Need(PreparedWholeTransition.Fingerprint(store.State)==boundary.HeldSha,"capture_saved_fence");
            CheckIdentity(store,boundary);
        }
    }
    private static void Need([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(false)]bool okay,string code)=>Capacity1228Continuation.Need(okay,"host_capture_"+code);
}
