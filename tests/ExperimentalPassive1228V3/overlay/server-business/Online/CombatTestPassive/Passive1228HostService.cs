using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.CombatTestPassive;

// Single-gate, same-snapshot v2 coordinator. No client HP, wall-clock replay or
// callback-success boolean is accepted as the source of a passive transition.
internal sealed class Passive1228HostService
{
    private readonly BusinessStore store;
    private readonly CombatTestCombatService combat;
    private readonly AdventureMapCatalog maps;
    private readonly Func<OnlineState,uint,Passive1228HostCanonical> capture;
    private readonly Func<CombatTestCaller,bool,string?> authorize;
    private readonly Func<CombatTestCaller,string?> contact;
    private readonly Func<CombatTestCaller,CombatTestState?> menu;
    private readonly Func<bool> otherSaved;
    private bool executing;
    internal bool Faulted {get;private set;}
    internal Passive1228HostService(BusinessStore store,CombatTestCombatService combat,AdventureMapCatalog maps,
        Func<OnlineState,uint,Passive1228HostCanonical> capture,Func<CombatTestCaller,bool,string?> authorize,
        Func<CombatTestCaller,string?> contact,Func<CombatTestCaller,CombatTestState?> menu,Func<bool> otherSaved)
    {
        this.store=store;this.combat=combat;this.maps=maps;this.capture=capture;this.authorize=authorize;
        this.contact=contact;this.menu=menu;this.otherSaved=otherSaved;
        Need(store.State.Passive1228World is not null,"explicit_v2_required");
        // Cold load performs original full combat replay and independent source
        // window completeness before this service can accept input.
        Validate(store.State);store.ValidatePassive1228Extra=Validate;
    }
    internal bool IsSaved=>!Faulted&&!store.WholeTransitionUnpublished&&otherSaved();
    internal void Validate(OnlineState state)
    {
        Passive1228StoredWorld.ValidateEnvelope(state);
        if(state.Passive1228World is null)return;
        foreach(var owner in state.Passive1228World.Owners.Values)
        {
            var source=new Passive1228HostIndependentSource(store,state,combat,maps);
            var authority=new Passive1228WindowReplayAuthority(owner.Window,source,Passive1228SourceView.Candidate);
            _=CombatTestPassive1228Journal.Replay(owner.Journal,authority);
        }
    }
    private PassiveState ReadState(OnlineState state,StoredPassive1228Owner owner)=>CombatTestPassive1228Journal.Replay(owner.Journal,
        new Passive1228WindowReplayAuthority(owner.Window,new Passive1228HostIndependentSource(store,state,combat,maps),Passive1228SourceView.Candidate));
    private Passive1228PumpReplayCache? pumpReadCache;
    internal IDisposable BeginPumpReadScope()
    {
        Need(pumpReadCache is null&&!executing&&!Faulted&&!store.WholeTransitionUnpublished&&otherSaved(),"pump_read_scope_entry");
        var cache=new Passive1228PumpReplayCache();pumpReadCache=cache;
        return new PumpReadLease(this,cache);
    }
    private sealed class PumpReadLease(Passive1228HostService service,Passive1228PumpReplayCache cache):IDisposable
    {
        public void Dispose()
        {
            if(ReferenceEquals(service.pumpReadCache,cache))service.pumpReadCache=null;
            cache.Dispose();
        }
    }
    private PassiveState ReadPumpState(OnlineState state,StoredPassive1228Owner owner)
    {
        var cache=pumpReadCache;
        if(cache is null)return ReadState(state,owner);
        Passive1228PumpReadStamp Current()
        {
            // The scope only accepts the current live Saved owner. It never
            // authorizes candidates, permissions, unpublished or pending state.
            if(!ReferenceEquals(state,store.State)||state.Passive1228World is not{} world||
                !world.Owners.TryGetValue(owner.CharacterId,out var actual)||!ReferenceEquals(actual,owner)||
                !state.Gameplay.Actors.TryGetValue(owner.CharacterId,out var actor)||
                !state.AdventurePlayers.TryGetValue(owner.CharacterId,out var player)||
                state.CombatTestWorld is not{} combatWorld||!combatWorld.Players.TryGetValue(owner.CharacterId,out var combatRow))
                throw new InvalidOperationException("passive1228_pump_saved_owner_changed");
            return new(state,world,owner,owner.Source,owner.Window,owner.Journal,actor,player,combatRow,
                PreparedWholeTransition.Fingerprint(state),Faulted,store.WholeTransitionUnpublished,otherSaved());
        }
        return cache.Read(owner.CharacterId,Current,()=>ReadState(state,owner));
    }
    internal CombatTestPassive1228State? View(CombatTestCaller caller)
    {
        if(authorize(caller,false) is not null)return null;
        if(!store.State.CombatTestWorld!.Players.ContainsKey(caller.CharacterId))
        {
            // Fresh authenticated v2 owners have no combat row until the first
            // original NPC command. This observational capability response must
            // not create a row or require that first mutation to have happened.
            var player=store.State.AdventurePlayers[caller.CharacterId];
            var actor=store.State.Gameplay.Actors[caller.CharacterId];
            return new(){CharacterId=caller.CharacterId,Generation=caller.Generation,
                Selected=false,Retired=false,Active=false,Saved=IsSaved,Code="not_prepared",
                Sequence=0,AcceptedFrame=store.State.Passive1228World!.AcceptedFrame,
                Hp=player.Hp,MaxHp=player.MaxHp,EquippedWeaponType=CombatTestItems.CombatTestItemPolicy.EquippedStats(player).WeaponType,
                ActorRevision=actor.Revision,PlayerRevision=player.Revision,CombatReceiptCount=0};
        }
        var c=capture(store.State,caller.CharacterId).Context;
        var owner=store.State.Passive1228World!.Owners.GetValueOrDefault(caller.CharacterId);
        var s=owner is null?null:ReadState(store.State,owner);
        var last=owner?.Journal.Entries.LastOrDefault(x=>x.Tick is{ActualHeal:>0});
        return new(){CharacterId=caller.CharacterId,Generation=caller.Generation,Selected=s?.Selected??false,
            Retired=s?.Retired??false,Active=s is not null&&SelectedPassive1228.ActiveReason(s)=="",Saved=IsSaved,
            Code=s is null?"not_selected":SelectedPassive1228.ActiveReason(s),Sequence=s?.Sequence??0,
            AcceptedFrame=s?.LastFrame??store.State.Passive1228World!.AcceptedFrame,LastTickFrame=s?.LastTickFrame??-1,
            Hp=c.Hp,MaxHp=c.MaxHp,EquippedWeaponType=c.WeaponType,ActorRevision=c.ActorRevision,PlayerRevision=c.PlayerRevision,
            CombatReceiptCount=c.CombatReceiptCount,LastActualHealFrame=last?.Frame??-1,LastActualHeal=last?.Tick?.ActualHeal??0};
    }
    internal CombatTestResult Select(CombatTestCaller caller,CombatTestPassive1228SelectRequest request,long frame)
    {
        if(executing||!IsSaved)return new(false,false,"passive1228_save_pending");
        if(request.Version!=1||request.ExpectedWorldPolicy!=CombatTestPassive1228Contract.WorldPolicy||
            request.Generation!=caller.Generation||request.NpcKey!=CombatTestContract.NpcKey||
            request.SkillId!=1228||request.SkillLevel!=1)return new(false,true,"passive1228_request_invalid");
        string? denied=authorize(caller,true)??contact(caller);if(denied is not null)return new(false,true,denied);
        var held=store.State;var current=capture(held,caller.CharacterId);
        if(current.Context.WeaponType!=12||current.Movement.Moving||request.MovementSession!=current.Movement.Session)
            return new(false,true,"passive1228_saved_flute_and_stopped_movement_required");
        var selected=new PassiveSelection(request.OperationId,request.SkillId,request.SkillLevel,request.ExpectedPassiveSequence,
            request.ExpectedActorRevision,request.ExpectedPlayerRevision,request.ExpectedCombatReceiptCount);
        var existing=held.Passive1228World!.Owners.GetValueOrDefault(caller.CharacterId);
        if(existing is not null)
        {
            var old=ReadState(held,existing);
            if(FindSelection(old,request.OperationId))
            {
                try{var replay=SelectedPassive1228.Select(old,old.Context.Owner,old.Context.MapEpoch,selected,frame);return new(true,IsSaved,"",replay.Replay);}
                catch(PassivePolicyFailure e){return new(false,true,e.Code);}
            }
        }
        var visible=menu(caller);
        if(visible is null||visible.MenuToken.Length==0||visible.MenuToken!=request.MenuToken||
            visible.ActorRevision!=current.Context.ActorRevision||visible.PlayerRevision!=current.Context.PlayerRevision)
            return new(false,true,"passive1228_menu_stale");
        executing=true;int published=0;
        try
        {
            var next=Clone(held);var world=next.Passive1228World!;
            if(existing is null)
            {
                Need(frame>=world.AcceptedFrame,"selection_frame_rewind");
                var raw=new StoredPassive1228HostSourceLedger(Passive1228HostSourceLedger.SchemaVersion,
                    CombatTestPassive1228Journal.WorldPolicy,SelectedPassive1228.PolicyId,CombatTestPassive1228Journal.CatalogSha256,
                    Guid.NewGuid().ToString("N"),world.CommitRevision,frame,current,Clone(held).AdventurePlayers[caller.CharacterId].Inventory,[]);
                world.Owners.Add(caller.CharacterId,new(){CharacterId=caller.CharacterId,Generation=caller.Generation,Source=raw,
                    Journal=CombatTestPassive1228Journal.CreateFresh(current.Context,frame),
                    Window=new(Passive1228AuthorityWindow.SchemaVersion,CombatTestPassive1228Journal.WorldPolicy,SelectedPassive1228.PolicyId,
                        SelectedPassive1228.SourceLuaSha256,CombatTestPassive1228Journal.CatalogSha256,raw.WindowId,
                        new(world.CommitRevision,frame,0,current.Context,current),new(world.CommitRevision,frame,0,current.Context,current),[])});
            }
            var owner=world.Owners[caller.CharacterId];var before=existing is null?SelectedPassive1228.Begin(current.Context,frame):ReadState(held,existing);
            Need(before.Context==current.Context,"selection_owner_context");
            var proposal=SelectedPassive1228.Select(before,before.Context.Owner,before.Context.MapEpoch,selected,frame);
            Need(!proposal.Replay,"unexpected_selection_replay");ApplyHpAndRevisions(next,caller.CharacterId,proposal.State.Context);
            var after=capture(next,caller.CharacterId);
            var npcPosition=AdventureMapCatalog.Project(held.AdventurePlayers[caller.CharacterId].Position);
            Need(npcPosition.X==current.Movement.X&&npcPosition.Y==0&&npcPosition.Z==current.Movement.Z,"selection_original_position");
            var proof=new Passive1228NpcSource(request.OperationId,Passive1228HostSourceLedger.Digest(request),
                Passive1228HostSourceLedger.Digest(request.MenuToken),request.NpcKey,selected,npcPosition,
                current.Movement.Session,true,true,false);
            AddSource(next,owner,frame,request.OperationId,Passive1228HostSourceKind.NpcSelection,current,after,npc:proof);
            RebuildProjection(next,owner);
            Commit(held,next,caller.CharacterId,()=>authorize(caller,true) is null&&contact(caller) is null,ref published);
            return new(true,true,"");
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException or InvalidOperationException or InvalidDataException or OverflowException or JsonException)
        {Faulted|=published!=0||store.WholeTransitionUnpublished;return new(false,!Faulted&&e is not(IOException or UnauthorizedAccessException),Faulted?"passive1228_recovery_required":"passive1228_selection_not_committed");}
        finally{executing=false;}
    }
    // Called only for a frame actually admitted by CombatSharedFrames, while the
    // Host owns its gameplay gate. A definite failed write leaves live HP/source
    // untouched; the caller retains this exact accepted frame for a later retry.
    internal bool AcceptClock(uint id,int epoch,int frame,Func<bool> currentOwner)
    {
        if(executing||!IsSaved)return false;
        var held=store.State;var owner=held.Passive1228World!.Owners.GetValueOrDefault(id);
        if(owner is null)return true;
        var old=ReadPumpState(held,owner);
        if(old.Retired||old.Sequence>=SelectedPassive1228.NormalEntryLimit||!old.Context.Online||frame<SelectedPassive1228.NextTickFrame(old))return true;
        if(!currentOwner())return false;
        executing=true;int published=0;
        try
        {
            var before=capture(held,id);Need(before.Context==old.Context,"clock_live_context");
            var next=Clone(held);var selected=next.Passive1228World!.Owners[id];var projected=old;
            while(SelectedPassive1228.NextTickFrame(projected)<=frame)
                projected=SelectedPassive1228.Tick(projected,projected.Context.Owner,projected.Context.MapEpoch,SelectedPassive1228.NextTickFrame(projected)).State;
            ApplyHpAndRevisions(next,id,projected.Context);
            AddSource(next,selected,frame,Guid.NewGuid().ToString("N"),Passive1228HostSourceKind.AcceptedClock,
                before,capture(next,id),clock:new(epoch,checked(frame-epoch)));
            RebuildProjection(next,selected);
            Commit(held,next,id,currentOwner,ref published);return true;
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException or InvalidOperationException or InvalidDataException or OverflowException or JsonException)
        {Faulted|=published!=0||store.WholeTransitionUnpublished;return false;}
        finally{executing=false;}
    }
    internal bool NeedsCapacityStop(uint id)
    {
        var owner=store.State.Passive1228World!.Owners.GetValueOrDefault(id);if(owner is null)return false;
        var s=ReadPumpState(store.State,owner);return !s.Retired&&s.Sequence==SelectedPassive1228.NormalEntryLimit-1;
    }
    internal bool ReservedReturn(uint id)
    {
        var owner=store.State.Passive1228World!.Owners.GetValueOrDefault(id);if(owner is null)return false;
        var state=ReadState(store.State,owner);return state.Context.Map==105&&(state.Retired||state.Sequence>=SelectedPassive1228.NormalEntryLimit);
    }
    internal bool ObserveLifecycle(uint id,PassiveBoundaryKind kind,Passive1228HostCanonical after,long frame,string reason,Func<bool> fence)
    {
        if(executing||Faulted||store.WholeTransitionUnpublished)return false;
        var held=store.State;var existing=held.Passive1228World!.Owners.GetValueOrDefault(id);if(existing is null)return true;
        var old=ReadState(held,existing);var before=existing.Source.Records.Count==0?existing.Source.Initial:existing.Source.Records[^1].After;
        executing=true;int published=0;
        try
        {
            Need(kind is PassiveBoundaryKind.Disconnect or PassiveBoundaryKind.Reconnect or PassiveBoundaryKind.Retire,"lifecycle_kind");
            _=SelectedPassive1228.ObserveBoundary(old,old.Context.Owner,old.Context.MapEpoch,new(kind,old.Context,after.Context),frame);
            var next=Clone(held);var owner=next.Passive1228World!.Owners[id];
            ApplyHpAndRevisions(next,id,after.Context);
            AddSource(next,owner,frame,Guid.NewGuid().ToString("N"),Passive1228HostSourceKind.Lifecycle,before,after,
                lifecycle:new(kind,before.AuthenticationSession,after.AuthenticationSession,before.Movement.Session,after.Movement.Session,reason));
            RebuildProjection(next,owner);Commit(held,next,id,fence,ref published);return true;
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException or InvalidOperationException or InvalidDataException or OverflowException or JsonException)
        {Faulted|=published!=0||store.WholeTransitionUnpublished;return false;}
        finally{executing=false;}
    }
    internal string? BeforeOrdinaryCommand(uint id,string action,long frame)
    {
        var owner=store.State.Passive1228World!.Owners.GetValueOrDefault(id);if(owner is null)return null;
        var state=ReadState(store.State,owner);
        if(action is not("cast-skill" or "travel-out" or "travel-return" or "equip" or "unequip"))return "passive1228_command_source_not_implemented";
        if(state.Retired&&action!="travel-return")return "passive1228_retired";
        if(state.Sequence>=SelectedPassive1228.NormalEntryLimit&&action!="travel-return")return "passive1228_journal_capacity";
        if(!(action=="travel-return"&&state.Sequence>=SelectedPassive1228.NormalEntryLimit)&&!state.Retired&&state.Context.Online&&frame>=SelectedPassive1228.NextTickFrame(state))return "passive1228_clock_checkpoint_required";
        return null;
    }
    // Runs after the original Apply and receipt append, before either Store
    // validation or replacement. It changes only the private full proposal.
    internal void StageOrdinaryCommand(OnlineState held,OnlineState next,uint id,CombatTestActionRequest request,
        long frame,Passive1228HostCanonical after)
    {
        if(held.Passive1228World!.Owners.TryGetValue(id,out var existing)!=true)return;
        var old=ReadState(held,existing);var owner=next.Passive1228World!.Owners[id];var before=capture(held,id);
        Need(before.Context==old.Context||old.Retired&&request.Action=="travel-return","command_live_before");
        var test=next.CombatTestWorld!.Players[id];var receipt=test.Receipts[^1];
        Need(receipt.OperationId==request.OperationId&&receipt.Action==request.Action,"actual_new_receipt_required");
        var resolution=test.Combat?.Resolutions.SingleOrDefault(x=>x.Intent.OperationId==request.OperationId);
        bool item=request.Action is "equip" or "unequip";
        Need(!item||request.EquipmentSlot==2,"only_weapon_transition_supported");
        Need(item?resolution is null:resolution is not null,"actual_original_resolution_required");
        var proof=new Passive1228CommandSource(request.OperationId,request.Action,test.Receipts.Count,
            Passive1228HostSourceLedger.Digest(receipt),resolution is null?null:Passive1228HostSourceLedger.Digest(resolution),
            item?Passive1228HostSourceLedger.Digest(new{Before=held.AdventurePlayers[id].Inventory,After=next.AdventurePlayers[id].Inventory}):null,
            request with{RequestId="",MenuToken="",MovementSession=""});
        AddSource(next,owner,frame,request.OperationId,Passive1228HostSourceKind.CombatCommand,before,after,command:proof);
        RebuildProjection(next,owner);
    }
    internal Action PrepareMovement(Passive1228MovementBatch batch,long frame,
        Func<OnlineState,uint,AdventureMovementState,Passive1228HostCanonical> captureRoute,Func<bool> ownership)
    {
        Need(!executing&&!Faulted&&!store.WholeTransitionUnpublished&&otherSaved(),"movement_prepare_saved");
        batch.Validate();var held=store.State;var next=Clone(held);batch.ApplyCandidate(next);
        var world=next.Passive1228World!;long revision=checked(world.CommitRevision+1);string commit=Guid.NewGuid().ToString("N");
        HashSet<uint> owners=[];
        void Append(uint id,AdventureMovementState before,AdventureMovementState after,Passive1228HostSourceKind kind,
            Passive1228MovementAdmissionSource? admission,Passive1228MovementSource? movement,Passive1228CapacityStopSource? capacity=null)
        {
            if(!world.Owners.TryGetValue(id,out var owner))return;
            Need(owners.Add(id),"duplicate_owner_movement_batch");var old=ReadState(held,held.Passive1228World!.Owners[id]);
            // A previous owner may already have committed the current clock
            // frame while another owner failed. Safety-stop that owner's actual
            // committed frame, rather than backdating to the global cursor.
            long rowFrame=capacity is null?frame:Math.Max(frame,held.Passive1228World!.Owners[id].Window.Final.AcceptedFrame);
            Need(!old.Retired&&old.Sequence<SelectedPassive1228.NormalEntryLimit&&rowFrame<SelectedPassive1228.NextTickFrame(old),"movement_passive_boundary_closed");
            var first=captureRoute(held,id,before);var last=captureRoute(next,id,after);
            Need(first.Context==old.Context,"movement_saved_owner_before");
            var row=new Passive1228HostSourceRecord(owner.Source.Records.Count+1,revision,rowFrame,commit,Guid.NewGuid().ToString("N"),
                kind,first,last,null,null,movement,null,null,admission,capacity);
            owner.Source=Passive1228HostSourceLedger.Append(owner.Source,[row]);
            world.AcceptedFrame=Math.Max(world.AcceptedFrame,rowFrame);
        }
        foreach(var q in batch.Admissions)Append(q.CharacterId,q.Before.State,q.After.State,Passive1228HostSourceKind.MovementAdmission,q.Source,null);
        foreach(var q in batch.Checkpoints)Append(q.CharacterId,q.Before.State,q.After.State,q.BeforePosition==q.AfterPosition?Passive1228HostSourceKind.MovementRouteCompletion:Passive1228HostSourceKind.MovementCheckpoint,null,q.Source);
        foreach(var q in batch.CapacityStops)Append(q.CharacterId,q.Before.State,q.After.State,Passive1228HostSourceKind.CapacityStop,null,null,q.Source);
        if(owners.Count>0){world.CommitRevision=revision;world.AcceptedFrame=Math.Max(world.AcceptedFrame,frame);}
        foreach(uint id in owners)RebuildProjection(next,world.Owners[id]);
        Validate(next);string prior=PreparedWholeTransition.Fingerprint(held);int published=0;
        void Fence()
        {
            Need(!Faulted&&ownership()&&ReferenceEquals(held,store.State)&&
                PreparedWholeTransition.Fingerprint(held)==prior,"movement_commit_fence");batch.Validate();
        }
        void Publish()
        {
            if(++published!=1)throw new InvalidOperationException("passive1228_duplicate_movement_publication");
            batch.Publish();held.Passive1228World=next.Passive1228World;
        }
        // Retained retries deliberately do not consult movement.IsSaved: the
        // movement owner marks its immutable pending proposal unsaved meanwhile.
        return ()=>
        {
            Need(!executing&&!Faulted&&!store.WholeTransitionUnpublished&&published==0,"movement_commit_reentry");executing=true;
            try{Fence();store.CommitCombatTest(next,Publish,Fence);Need(published==1,"movement_publication_missing");}
            catch{Faulted|=published!=0||store.WholeTransitionUnpublished;throw;}
            finally{executing=false;}
        };
    }
    private static bool FindSelection(PassiveState state,string operation)
    {for(var s=state.SelectionReceipts;s is not null;s=s.Previous)if(s.OperationId==operation)return true;return false;}
    private void RebuildProjection(OnlineState next,StoredPassive1228Owner owner)
    {
        var cursor=combat.Validate(next,owner.CharacterId)??throw new InvalidDataException("passive1228_projection_missing");
        var p=cursor.ReadVerifiedProjection();owner.Window=p.Window;
        var fresh=CombatTestPassive1228Journal.CreateFresh(owner.Source.Initial.Context,owner.Source.InitialAcceptedFrame);
        var initial=SelectedPassive1228.Begin(fresh.InitialContext,fresh.InitialAcceptedFrame);
        var source=new Passive1228HostIndependentSource(store,next,combat,maps);
        owner.Journal=Passive1228HostJournalBatch.Prepare(fresh,initial,p.Proposals,
            new Passive1228WindowReplayAuthority(owner.Window,source,Passive1228SourceView.Candidate)).Journal;
    }
    private static void AddSource(OnlineState next,StoredPassive1228Owner owner,long frame,string sourceId,Passive1228HostSourceKind kind,
        Passive1228HostCanonical before,Passive1228HostCanonical after,Passive1228NpcSource? npc=null,Passive1228CommandSource? command=null,
        Passive1228ClockSource? clock=null,Passive1228LifecycleSource? lifecycle=null)
    {
        var world=next.Passive1228World!;long revision=checked(world.CommitRevision+1);
        var row=new Passive1228HostSourceRecord(owner.Source.Records.Count+1,revision,frame,Guid.NewGuid().ToString("N"),sourceId,
            kind,before,after,npc,command,null,lifecycle,clock,null);
        owner.Source=Passive1228HostSourceLedger.Append(owner.Source,[row]);world.CommitRevision=revision;world.AcceptedFrame=Math.Max(world.AcceptedFrame,frame);
    }
    private void Commit(OnlineState held,OnlineState next,uint id,Func<bool> ownership,ref int published)
    {
        // A local mutable box allows the preallocated publication closure while
        // returning its actual count to the caller even on ambiguous failure.
        int count=0;string before=PreparedWholeTransition.Fingerprint(held);
        var p=held.AdventurePlayers[id];var a=held.Gameplay.Actors[id];var np=next.AdventurePlayers[id];var na=next.Gameplay.Actors[id];
        void Fence(){if(!ownership()||PreparedWholeTransition.Fingerprint(held)!=before)throw new InvalidOperationException("passive1228_context_changed");}
        void Publish(){if(++count!=1)throw new InvalidOperationException("passive1228_duplicate_publication");p.Hp=np.Hp;p.Revision=np.Revision;a.Revision=na.Revision;held.Passive1228World=next.Passive1228World;}
        try{Validate(next);Fence();store.CommitCombatTest(next,Publish,Fence);Need(count==1,"publication_missing");}
        finally{published=count;}
    }
    private static OnlineState Clone(OnlineState s)=>JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(s,BusinessStore.Json),BusinessStore.Json)!;
    private static void ApplyHpAndRevisions(OnlineState next,uint id,PassiveContext c)
    {next.AdventurePlayers[id].Hp=c.Hp;next.AdventurePlayers[id].Revision=c.PlayerRevision;next.Gameplay.Actors[id].Revision=c.ActorRevision;}
    private static void Need([DoesNotReturnIf(false)]bool valid,string code){if(!valid)throw new InvalidDataException("passive1228_host_"+code);}
}
