using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.FactionTravel;

namespace Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;

// Internal, serialized Host component. The owning Host must hold its gameplay
// gate and supply its real selected-peer predicates. The isolated fixture uses
// explicit identity stand-ins; this class does not create a public v3 mode.
internal sealed class Capacity1228HostCoordinator
{
    private sealed record Binding(CombatTestCaller Caller,string AuthenticationSession,string MovementSession);
    private sealed record Completed(string SourceSha,PassiveState State,Passive1228HostCanonical Canonical);
    private readonly BusinessStore store;
    private readonly AdventureMovementService movement;
    private readonly CombatTestCombatService combat;
    private readonly AdventureMapCatalog maps;
    private readonly Capacity1228HostColdBridge cold;
    private readonly TimeProvider time;
    private readonly Func<bool> noSelectedOwners;
    private readonly Func<CombatTestCaller,string,bool> authorized;
    private readonly Func<IReadOnlyList<CombatTestCaller>> selectedOwners;
    private readonly OnlineState live;
    private readonly string worldId;
    private StoredCapacity1228HostWorld expectedWorld;
    private readonly Dictionary<uint,Binding> bindings=[];
    private readonly Dictionary<uint,Capacity1228HostVerifiedOwner> verified=[];
    private readonly Dictionary<uint,Completed> completed=[];
    private Binding? bindingPending;
    private Capacity1228HostSourceCapture.Clock? clock;
    private uint[] participants=[];
    private bool executing;
    internal string Phase{get;private set;}="Recovering";
    internal long? PendingFrame{get;private set;}
    internal long AcceptedFrame{get;private set;}
    internal bool Faulted{get;private set;}
    internal string LastFailure{get;private set;}="";

    internal Capacity1228HostCoordinator(BusinessStore store,AdventureMovementService movement,
        CombatTestCombatService combat,AdventureMapCatalog maps,TimeProvider time,
        Func<bool> noSelectedOwners,Func<CombatTestCaller,string,bool> authorized,Func<IReadOnlyList<CombatTestCaller>> selectedOwners)
    {
        this.store=store;this.movement=movement;this.combat=combat;this.maps=maps;this.time=time;
        this.noSelectedOwners=noSelectedOwners??throw new ArgumentNullException(nameof(noSelectedOwners));
        this.authorized=authorized??throw new ArgumentNullException(nameof(authorized));
        this.selectedOwners=selectedOwners??throw new ArgumentNullException(nameof(selectedOwners));
        cold=new(combat,maps);live=store.State;
        expectedWorld=live.Capacity1228World??throw new InvalidOperationException("capacity_coordinator_v3_required");
        worldId=expectedWorld.WorldId;AcceptedFrame=expectedWorld.AcceptedFrame;
        Need(movement.CapacityCoordinatorStartupEmpty(live),"startup_movement_not_fresh");
        Need(noSelectedOwners()&&selectedOwners().Count==0,"startup_selected_owners_present");
        store.ClaimCapacityCoordinator(this);
        _=ReadSaved();
        Need(movement.CapacityCoordinatorStartupEmpty(live)&&noSelectedOwners()&&selectedOwners().Count==0,"startup_ownership_changed");
        completed.EnsureCapacity(32);bindings.EnsureCapacity(32);verified.EnsureCapacity(32);
    }

    // All restart facts are part of ONE private proposal. No world frame or
    // clock event is manufactured to fill an owner's unfinished prior history.
    internal void Recover()
    {
        Enter("Recovering");
        try
        {
            CheckStartup();var raw=ReadSaved();var actual=cold.Validate(live);
            var next=Clone(live);long frame=expectedWorld.AcceptedFrame;
            long commit=checked(expectedWorld.CommitRevision+1);string commitId=Guid.NewGuid().ToString("N");int changed=0;
            foreach(var (id,current) in actual.OrderBy(x=>x.Key))
            {
                if(!current.Current.Context.Online)continue;
                var after=Offline(current.Current);
                if(current.Closed is null)
                    AppendLifecycle(next,id,current.Current,after,PassiveBoundaryKind.Disconnect,"restart",frame,commit,commitId);
                else
                {
                    var prior=current.Closed;
                    var fact=new ClosedSessionFact(Guid.NewGuid().ToString("N"),commit,frame,prior.Sealed,prior.Phase,
                        ClosedSessionKind.Disconnect,after,prior.Current);
                    SetSession(next.Capacity1228World!.Owners[id],fact);
                }
                changed++;
            }
            if(changed!=0)
            {
                next.Capacity1228World!.CommitRevision=commit;
                RequireFit(raw,next,null);
                _=cold.Validate(next);
                Commit(next,CheckStartup,()=>{});
            }
            // Starting again with an all-offline actual file appends nothing.
            _=ReadSaved();RefreshVerified();
            Need(verified.Values.All(x=>!x.Current.Context.Online),"restart_all_owners_offline");
            AcceptedFrame=expectedWorld.AcceptedFrame;Phase="Binding";LastFailure="";
        }
        catch(Exception e){ObserveFailure(e);throw;}
        finally{executing=false;}
    }

    // The original Movement.Bind has already established this selected owner.
    // A definite persistence failure retains this exact binding as the only
    // retryable one; it cannot enter Running or be silently replaced.
    internal void Bind(CombatTestCaller caller,string authenticationSession)
    {
        Enter("Binding");
        try
        {
            Need(!bindings.ContainsKey(caller.CharacterId),"binding_already_saved");
            var actual=Capacity1228HostSourceCapture.SelectedCanonical(live,caller,authenticationSession,movement);
            var proposed=new Binding(caller,authenticationSession,actual.Movement.Session);
            CheckAllRegisteredBindings(proposed);
            Need(bindingPending is null||bindingPending==proposed,"binding_failed_session_changed");
            bindingPending=proposed;
            var raw=ReadSaved();var owners=cold.Validate(live);
            Need(owners.TryGetValue(caller.CharacterId,out var before)&&!before.Current.Context.Online,"binding_saved_offline_owner_required");
            Need(actual.Context==(before.Current.Context with{Online=true})&&
                !actual.Movement.Moving&&actual.Movement.Sequence==0&&actual.Movement.Session!=before.Current.Movement.Session&&
                actual.Movement==(before.Current.Movement with{Session=actual.Movement.Session,Sequence=0}),"binding_original_reconnect_projection");
            var next=Clone(live);long commit=checked(expectedWorld.CommitRevision+1),frame=expectedWorld.AcceptedFrame;
            if(before.Closed is null)
                AppendLifecycle(next,caller.CharacterId,before.Current,actual,PassiveBoundaryKind.Reconnect,"reconnect",frame,commit,Guid.NewGuid().ToString("N"));
            else
            {
                var fact=Capacity1228HostSourceCapture.Reconnect(store,expectedWorld.Owners[caller.CharacterId],before.Closed,
                    caller,authenticationSession,movement,frame);
                SetSession(next.Capacity1228World!.Owners[caller.CharacterId],fact);
            }
            next.Capacity1228World!.CommitRevision=commit;
            RequireFit(raw,next,null);_=cold.Validate(next);
            Commit(next,()=>
            {
                CheckAllRegisteredBindings(proposed);
                Need(Capacity1228HostSourceCapture.SelectedCanonical(live,caller,authenticationSession,movement)==actual,"binding_canonical_changed");
            },()=>{});
            bindings.Add(caller.CharacterId,proposed);bindingPending=null;RefreshVerified();LastFailure="";
        }
        catch(Exception e){ObserveFailure(e);throw;}
        finally{executing=false;}
    }

    internal void Start()
    {
        Enter("Binding");
        try
        {
            Need(bindingPending is null,"binding_unsaved_blocks_running");_=ReadSaved();RefreshVerified();
            foreach(var pair in verified)
            {
                if(!pair.Value.Current.Context.Online)continue;
                Need(bindings.TryGetValue(pair.Key,out var binding),"online_owner_has_no_runtime_binding");CheckBinding(binding);
                Need(Capacity1228HostSourceCapture.SelectedCanonical(live,binding.Caller,binding.AuthenticationSession,movement)==pair.Value.Current,
                    "running_actual_source_binding");
            }
            CheckAllRegisteredBindings();
            clock=new(time,store);AcceptedFrame=expectedWorld.AcceptedFrame;Phase="Running";LastFailure="";
        }
        catch(Exception e){ObserveFailure(e);throw;}
        finally{executing=false;}
    }

    internal int Pump()
    {
        Enter("Running");
        try
        {
            CheckRuntime();
            return Capacity1228HostSourceCapture.ObserveClock(store,clock!,admitted=>
            {
                CheckRuntime();long frame=admitted.Frontier;
                if(PendingFrame is null)
                {
                    Need(frame==checked(AcceptedFrame+1),"core_frame_order");
                    participants=verified.Where(x=>x.Value.Closed is null&&!x.Value.Open.Retired&&x.Value.Current.Context.Online&&
                        SelectedPassive1228.NextTickFrame(x.Value.Open)<=frame).Select(x=>x.Key).Order().ToArray();
                    completed.Clear();PendingFrame=frame;
                }
                else Need(PendingFrame==frame,"pending_actual_frame_changed");
                try
                {
                    foreach(uint id in participants)
                    {
                        CheckRuntime();var currentSaved=ReadSaved();var all=cold.Validate(live);var before=all[id];
                        CheckBinding(bindings[id]);
                        if(completed.TryGetValue(id,out var prior))
                        {
                            Need(SourceDigest(expectedWorld.Owners[id])==prior.SourceSha&&before.Open==prior.State&&before.Current==prior.Canonical&&
                                Capacity1228HostSourceCapture.SelectedCanonical(live,bindings[id].Caller,bindings[id].AuthenticationSession,movement)==prior.Canonical,
                                "completed_owner_changed_before_retry");
                            continue;
                        }
                        Need(before.Closed is null&&!before.Open.Retired&&before.Current.Context.Online&&SelectedPassive1228.NextTickFrame(before.Open)==frame,
                            "clock_exact_next_due_no_catchup");
                        var binding=bindings[id];
                        Need(Capacity1228HostSourceCapture.SelectedCanonical(live,binding.Caller,binding.AuthenticationSession,movement)==before.Current,
                            "clock_actual_selected_canonical");
                        var token=Capacity1228HostSourceCapture.CurrentClockOwner(store,admitted);
                        var proposal=SelectedPassive1228.Tick(before.Open,before.Open.Context.Owner,before.Open.Context.MapEpoch,frame);
                        Need(!proposal.Replay&&proposal.Entry is not null,"clock_new_original_tick");
                        var next=Clone(live);var after=before.Current with{Context=proposal.State.Context};
                        next.Gameplay.Actors[id].Revision=after.Context.ActorRevision;
                        next.AdventurePlayers[id].Revision=after.Context.PlayerRevision;next.AdventurePlayers[id].Hp=after.Context.Hp;
                        Capacity1228HostSourceCapture.CaptureAcceptedClock(live,next,id,token,before.Open,after);
                        Capacity1228HostSourceCapture.RebuildOpenProjection(next,id,combat,maps);
                        RequireFit(currentSaved,next,null);_=cold.Validate(next);
                        var complete=new Completed(SourceDigest(next.Capacity1228World!.Owners[id]),proposal.State,after);
                        var position=live.AdventurePlayers[id].Position;
                        Commit(next,()=>CheckAllRegisteredBindings(),()=>
                        {
                            if(after.Context.Hp!=before.Current.Context.Hp)
                                Need(movement.ObserveHpRevision(id,binding.Caller.PeerId,binding.Caller.Generation,before.Current.Context.PlayerRevision,
                                    after.Context.PlayerRevision,position,before.Current.Context.Hp,after.Context.Hp),"saved_hp_movement_handoff");
                        });
                        completed.Add(id,complete);verified[id]=new(proposal.State,null,after);
                    }
                    CheckRuntime();
                    AcceptedFrame=frame;PendingFrame=null;completed.Clear();participants=[];LastFailure="";return true;
                }
                catch(Exception e)when(e is IOException or UnauthorizedAccessException or InvalidOperationException or InvalidDataException or JsonException or OverflowException)
                {
                    ObserveFailure(e);
                    // The clock retains this exact real frame on false. A
                    // definite pre-replace failure can retry remaining owners;
                    // unknown replacement latches Faulted and never retries.
                    return false;
                }
            });
        }
        catch(Exception e){ObserveFailure(e);throw;}
        finally{executing=false;}
    }

    private void AppendLifecycle(OnlineState next,uint id,Passive1228HostCanonical before,Passive1228HostCanonical after,
        PassiveBoundaryKind kind,string reason,long frame,long commit,string commitId)
    {
        var old=expectedWorld.Owners[id];Need(old.Source.Close is null,"lifecycle_open_owner");
        var raw=StoredCapacity1228HostModel.ReadSource(old.Source.Prefix);
        Need(raw.Input is null&&StoredCapacity1228HostModel.Last(raw.Ledger)==before,"lifecycle_held_prefix");
        var life=new Passive1228LifecycleSource(kind,before.AuthenticationSession,after.AuthenticationSession,before.Movement.Session,after.Movement.Session,reason);
        var row=new Passive1228HostSourceRecord(raw.Ledger.Records.Count+1L,commit,frame,commitId,Guid.NewGuid().ToString("N"),
            Passive1228HostSourceKind.Lifecycle,before,after,null,null,null,life,null,null);
        var appended=Passive1228HostSourceLedger.Append(raw.Ledger,[row]);
        var owner=next.Capacity1228World!.Owners[id];owner.Source=owner.Source with{Prefix=StoredCapacity1228HostModel.EncodeSource(appended,null)};
        next.Capacity1228World.CommitRevision=commit;
        Capacity1228HostSourceCapture.RebuildOpenProjection(next,id,combat,maps);
    }
    private static void SetSession(StoredCapacity1228HostOwner owner,ClosedSessionFact fact)
    {
        owner.Source=owner.Source with{LatestSession=fact};owner.Window=owner.Window with{LatestSession=fact};owner.Journal=owner.Journal with{LatestSession=fact};
    }
    private static Passive1228HostCanonical Offline(Passive1228HostCanonical before)=>before with
    {Context=before.Context with{Online=false},Movement=before.Movement with{Moving=false,DestinationX=before.Movement.X,DestinationZ=before.Movement.Z}};
    private static OnlineState Clone(OnlineState state)=>JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json),BusinessStore.Json)!;
    private static string SourceDigest(StoredCapacity1228HostOwner owner)=>CapacityMeasuredTicket.Digest(Passive1228StoredWorld.CompactRawTokens(owner.Source.Prefix));
    private void RequireFit(byte[] savedBytes,OnlineState candidate,uint? owner)
    {
        var saved=Capacity1228HostMeasured.Capture(savedBytes);
        var proposed=Capacity1228HostMeasured.Capture(Capacity1228HostSnapshotCodec.EncodeExact(candidate,true),candidate:true);
        var decision=Capacity1228HostMeasured.Evaluate(saved,proposed,savedBytes,owner);
        Need(decision.Kind==CapacityDecisionKind.Fit,"all_owner_reserved_budget_not_fit_"+decision.Reasons);
    }
    private byte[] ReadSaved()
    {
        CheckIdentity();long epoch=store.CapacityWriteAttemptEpoch;string before=PreparedWholeTransition.Fingerprint(live);
        var bytes=store.ReadCapacity1228SavedBuffer();CheckIdentity();
        Need(epoch==store.CapacityWriteAttemptEpoch&&before==PreparedWholeTransition.Fingerprint(live),"saved_read_changed");return bytes;
    }
    private void RefreshVerified()
    {
        var all=cold.Validate(live);verified.Clear();foreach(var pair in all)verified.Add(pair.Key,pair.Value);
    }
    private void CheckIdentity()
    {
        Need(store.OwnsCapacityCoordinator(this)&&ReferenceEquals(store.State,live)&&ReferenceEquals(live.Capacity1228World,expectedWorld)&&
            expectedWorld.WorldId==worldId&&!Faulted&&!store.CapacityWriteEpochExhausted&&!store.CapacityWriteInProgress&&
            !store.WholeTransitionUnpublished&&!store.SecondLessonUnpublished&&!store.HasPreparedWholeHold&&store.PendingWantedMapEntry is null,"saved_owner_identity");
    }
    private void CheckStartup()
    {
        // May run after replacement before publication, when the original Store
        // deliberately has its own unpublished bit set. Do not self-reject that
        // window; original pre-entry checks and the Store latch remain intact.
        Need(store.OwnsCapacityCoordinator(this)&&ReferenceEquals(store.State,live)&&ReferenceEquals(live.Capacity1228World,expectedWorld)&&
            movement.CapacityCoordinatorStartupEmpty(live)&&noSelectedOwners()&&selectedOwners().Count==0,"startup_runtime_ownership_changed");
    }
    private void CheckBinding(Binding binding)
    {
        Need(authorized(binding.Caller,binding.AuthenticationSession)&&movement.IsSaved&&store.State.Characters.TryGetValue(binding.Caller.CharacterId,out var character)&&
            character.Account==binding.Caller.Account,"selected_owner_changed");
        var state=movement.State(binding.Caller.CharacterId,binding.Caller.PeerId);
        Need(state is not null&&state.Saved&&state.CharacterGeneration==binding.Caller.Generation&&state.Session==binding.MovementSession,
            "selected_movement_changed");
    }
    private void CheckMembership(IEnumerable<Binding> expected)
    {
        var wanted=expected.OrderBy(x=>x.Caller.CharacterId).ToArray();
        Need(wanted.Length<=32&&wanted.Select(x=>x.Caller.CharacterId).Distinct().Count()==wanted.Length,"runtime_binding_set_shape");
        var actualSelected=selectedOwners();
        Need(actualSelected is not null&&actualSelected.Count<=32,"runtime_selected_set_budget");
        var selected=actualSelected.OrderBy(x=>x.CharacterId).ToArray();
        var bound=movement.CapacityCoordinatorBindings(live);
        Need(selected.Length==wanted.Length&&bound.Count==wanted.Length,"runtime_membership_count");
        for(int i=0;i<wanted.Length;i++)
        {
            var b=wanted[i];var m=bound[i];
            Need(selected[i]==b.Caller&&m.CharacterId==b.Caller.CharacterId&&m.Owner==b.Caller.PeerId&&
                m.Generation==b.Caller.Generation&&m.Session==b.MovementSession,"runtime_membership_exact");
        }
    }
    private void CheckAllRegisteredBindings(Binding? additional=null)
    {
        foreach(var binding in bindings.Values)CheckBinding(binding);
        if(additional is not null)CheckBinding(additional);
        CheckMembership(additional is null?bindings.Values:bindings.Values.Append(additional));
        // No external authorization/registry callback follows this canonical
        // pass. In particular a same-session Stop/sequence change is detected,
        // including an already Saved participant of a pending frame.
        foreach(var (id,binding) in bindings)
            Need(verified.TryGetValue(id,out var expected)&&
                Capacity1228HostSourceCapture.SelectedCanonical(live,binding.Caller,binding.AuthenticationSession,movement)==expected.Current,
                "registered_actual_canonical_changed");
    }
    private void CheckRuntime()
    {
        CheckIdentity();Need(bindingPending is null&&clock is not null,"runtime_not_ready");
        Need(expectedWorld.Owners.Count==verified.Count&&expectedWorld.Owners.Keys.All(verified.ContainsKey),"runtime_owner_set_changed");
        CheckAllRegisteredBindings();
    }
    private void Commit(OnlineState next,Action contextFence,Action afterPublish)
    {
        CheckIdentity();var held=live;var world=expectedWorld;string before=PreparedWholeTransition.Fingerprint(held);int published=0;
        void Fence()
        {
            Need(ReferenceEquals(store.State,held)&&ReferenceEquals(held.Capacity1228World,world),"commit_held_reference_changed");
            contextFence();
            Need(ReferenceEquals(store.State,held)&&ReferenceEquals(held.Capacity1228World,world)&&PreparedWholeTransition.Fingerprint(held)==before,
                "commit_context_changed");
        }
        store.CommitCombatTest(next,()=>
        {
            Need(++published==1,"commit_double_publication");
            foreach(uint id in next.Capacity1228World!.Owners.Keys)
            {
                held.Gameplay.Actors[id].Revision=next.Gameplay.Actors[id].Revision;
                held.AdventurePlayers[id].Revision=next.AdventurePlayers[id].Revision;
                held.AdventurePlayers[id].Hp=next.AdventurePlayers[id].Hp;
            }
            held.Capacity1228World=next.Capacity1228World;expectedWorld=next.Capacity1228World;
            afterPublish();
            Need(PreparedWholeTransition.Fingerprint(held)==PreparedWholeTransition.Fingerprint(next),"commit_exact_live_projection");
        },Fence);
        Need(published==1,"commit_missing_publication");
    }
    private void Enter(string phase)
    {
        Need(!executing&&!Faulted&&Phase==phase,"phase_or_reentry");CheckIdentity();executing=true;
    }
    private void ObserveFailure(Exception e)
    {
        LastFailure=e.Message;
        Faulted|=store.WholeTransitionUnpublished||store.SecondLessonUnpublished||store.CapacityWriteEpochExhausted||
            !ReferenceEquals(store.State,live)||!ReferenceEquals(live.Capacity1228World,expectedWorld);
    }
    private static void Need([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(false)]bool value,string code)
    {if(!value)throw new InvalidOperationException("capacity_coordinator_"+code);}
}
