using System.Runtime.ExceptionServices;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.WantedRecovery;
using Jianxia2.BusinessHost.PlayerGrowth;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private readonly WantedLifecycleService? _wantedLifecycle;
    private Task? _lifecycleTick;
    internal WantedLifecycleService? WantedLifecycle=>_wantedLifecycle;
    internal Action? BeforeLifecycleTick{get;set;}
    internal Action? AfterLifecycleTickBoundaryForTest{get;set;}
    internal async Task WaitForBackgroundExit()
    {
        Task[] tasks;lock(_gate){if(!_started)throw new InvalidOperationException("not_started");tasks=new[]{_accept,_lifecycleTick}.OfType<Task>().ToArray();}
        var completed=await Task.WhenAny(tasks);
        // A failing ticker cancels the accept loop before its own task becomes
        // faulted. Join cancellation-driven exits outside the gate so the accept
        // loop winning this race cannot hide the original background exception.
        if(_stop.IsCancellationRequested)await Task.WhenAll(tasks);
        else await completed;
    }
    private WantedLifecycleService RequireLifecycle()=>_wantedLifecycle??throw new InvalidOperationException("wanted_lifecycle_profile_not_enabled");
    private void LifecycleReply(Peer p,ushort opcode,string requestId,WantedLifecycleReply reply)=>
        Send(p,WantedLifecycleOp.Reply,reply with{RequestId=requestId,RequestOpcode=opcode,Saved=reply.Saved&&AllBusinessSaved});

    // NEW owning scheduler: wall-time deadlines continue offline and are checked once
    // per second. Source callback invocation and network actions share the same gate.
    private async Task LifecycleLoop()
    {
        using var timer=new PeriodicTimer(_wantedWorld is null&&_adventureMovement is null ? TimeSpan.FromSeconds(1) : TimeSpan.FromMilliseconds(100));
        try
        {
            while(await timer.WaitForNextTickAsync(_stop.Token))
            {
                ExceptionDispatchInfo? fault=null;
                lock(_gate)
                {
                    if(_disposed)break;
                    try
                    {
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        BeforeLifecycleTick?.Invoke();
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        foreach(var travelPeer in _peers.Values.Where(p=>p.TravelTerminal&&Now-p.TravelTerminalSince>=30000).ToArray())travelPeer.Close();
                        SweepAdventurePaths();
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        if(_starterStory?.Faulted==true)throw new InvalidOperationException("starter_commit_contract_failed");
                        if(_ordinaryCrafting?.Faulted==true)throw new InvalidOperationException("craft_commit_contract_failed");
                        if(_ordinaryGrowth?.Faulted==true)throw new InvalidOperationException("ordinary_growth_commit_contract_failed");
                        PruneOrdinaryGrowthRetries();
                        if(!RetryHostWholeProposals())continue;
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        PublishActiveSkillMutations();
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        if(_activeSkills is not null&&!_activeSkills.Checkpoint())continue;
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        if(_combatSkills?.Faulted==true)throw new InvalidOperationException("combat_incomplete_source_slice");
                        if(_combatSkills is not null&&!_combatSkills.Checkpoint())continue;
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        // Let the owning movement tick retain its dirty actor set
                        // until recovery is published; a separate pre-checkpoint
                        // would silently consume the Saved=false→true notification.
                        if(_adventureMovement?.HasPassive1228Pending==true)
                        {TickAdventure(AuthenticatedWorldOwners());if(!_adventureMovement.IsSaved)continue;}
                        if(!PumpPassive1228())continue;
                        TickAdventure(AuthenticatedWorldOwners());
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        PublishAdventurePaths();
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        if(_adventureMovement is not null&&!_adventureMovement.IsSaved)continue;
                        if((_wantedRecovery is not null||_playerGrowth is not null||_adventureMovement is not null)&&!RetryLegacySourceCheckpoints())continue;
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        if(_wantedWarrant is not null&&!_wantedWarrant.Checkpoint())continue;
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        if(_wantedRecovery is not null&&!_wantedRecovery.Checkpoint())continue;
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        if(_playerGrowth is not null&&!_playerGrowth.Checkpoint())continue;
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        TickOrdinaryCrafting();
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        if(_ordinaryCrafting?.Faulted==true)throw new InvalidOperationException("craft_commit_contract_failed");
                        TickOrdinaryGrowth();
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        if(_ordinaryGrowth?.Faulted==true)throw new InvalidOperationException("ordinary_growth_commit_contract_failed");
                        if(_ordinaryGrowth is not null&&!_ordinaryGrowth.IsSaved)continue;
                        var recovered=_wantedRecovery?.ResumePending()??[];
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        foreach(uint actor in recovered)PublishRecoveryChanged(actor);
                        foreach(uint actor in _playerGrowth?.ResumePending()??[])PublishGrowthResumeChanged(actor);
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        if((_wantedRecovery is not null||_playerGrowth is not null||_adventureMovement is not null)&&!AllBusinessSaved)continue;
                        // Earlier committed death precedes saved arrivals and
                        // later deadlines, including the first poll after restart.
                        var changed=(_wantedLifecycle?.DispatchPendingDeaths()??[]).ToHashSet();
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        changed.UnionWith(ReplayWantedMapEntries());
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        changed.UnionWith(_wantedLifecycle?.TickDue()??[]);
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        var onlineOwners=AuthenticatedWorldOwners();
                        TickActiveSkills();
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        if(_activeSkills is not null&&!_activeSkills.IsSaved)continue;
                        TickCombatSkills(onlineOwners);
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        if(_combatSkills is not null&&!_combatSkills.IsSaved)continue;
                        foreach(uint actor in _playerGrowth?.Tick(onlineOwners)??[])PublishGrowthChanged(actor);
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        if(_playerGrowth is not null&&!AllBusinessSaved)continue;
                        var combatChanged=_wantedWorld?.Tick(onlineOwners).ToHashSet() ?? [];
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        var deaths=_wantedLifecycle?.DispatchPendingDeaths()??[];
                        if(ObserveUnpublishedRecovery()){ObserveRecoveryTick();continue;}
                        changed.UnionWith(deaths);combatChanged.UnionWith(deaths);combatChanged.UnionWith(changed);
                        foreach(uint actor in changed)PublishLifecycleChanged(actor);
                        foreach(uint actor in combatChanged)PublishCombatChanged(actor);
                        PublishStaleWarrantSessions();
                        PublishOrdinaryGrowthRetryRecovery();
                    }
                    catch(Exception ex){fault=ExceptionDispatchInfo.Capture(ex);}
                    finally
                    {
                        // Also covers every early continue and source exception.
                        // A retained whole retry can fault and return false before
                        // the explicit post-operation check is reached.
                        ObserveUnpublishedRecovery();
                        AfterLifecycleTickBoundaryForTest?.Invoke();
                    }
                }
                // Keep exception unwinding and cancellation callbacks outside the mutex.
                fault?.Throw();
            }
        }
        catch(OperationCanceledException)when(_stop.IsCancellationRequested){}
        catch
        {
            Peer[] peers;lock(_gate)peers=_peers.Values.ToArray();
            foreach(var peer in peers)peer.Close();
            _stop.Cancel();_listener.Stop();
            throw; // observable on DisposeAsync; never silently stop expiry processing
        }
    }
    private void PublishLifecycleChanged(uint actor)
    {
        if(!_selected.TryGetValue(actor,out long owner)||!_peers.TryGetValue(owner,out var peer))return;
        // Unsolicited state is identity-bearing too: expired/revoked tickets get no data.
        if(peer.Account is null||!_tickets.TryGetValue(peer.TokenHash??"",out var ticket)||ticket.Account!=peer.Account||ticket.Expires<=Now)
        {Unselect(peer);peer.Account=null;peer.TokenHash=null;peer.ClearReplies();return;}
        var reply=RequireLifecycle().State(actor);
        Send(peer,WantedLifecycleOp.Changed,reply with{RequestId="",RequestOpcode=WantedLifecycleOp.Changed,Saved=reply.Saved&&AllBusinessSaved});
        State(peer,"");
        PublishWarrantChanged(actor);
        PublishRecoveryChanged(actor);
        PublishGrowthChanged(actor);
    }

    private HashSet<uint> ReplayWantedMapEntries()
    {
        HashSet<uint> changed=[];
        if(_wantedLifecycle is null||_store.State.WantedMapEntries.Count==0||!(_wantedWarrant?.IsSaved??true)||!(_playerGrowth?.IsSaved??true))return changed;
        // The movement service may have retained a failed position save. Commit
        // that exact state and receipt before invoking any arrival callback.
        if((!_npc.IsSaved||WantedMapEntryPersistence.HasResolved(_store.State))&&!_npc.Checkpoint())return changed;
        foreach(var receipt in _store.State.WantedMapEntries.Values.ToArray())
        {
            if(_wantedLifecycle.ObserveAuthoritativeMapEntry(receipt))changed.Add(receipt.CharacterId);
            if(!_wantedLifecycle.IsSaved)break;
        }
        return changed;
    }

    // Trusted server-only seam; no wire opcode reaches this method. An observation
    // is armed before movement but captured only after the held world actually
    // changes, inside the same save that persists actor.Map and its revision.
    internal LearningResult SetPositionFromServer(uint actorId,int map,int x,int y)
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);
            if(ObserveUnpublishedRecovery())return new(false,false,"business_cold_reload_required",null,null);
            if(!_store.State.Gameplay.Actors.TryGetValue(actorId,out var actor)||!_store.State.Characters.ContainsKey(actorId))
                throw new InvalidOperationException("unknown_or_unowned_actor");
            if(_store.State.AdventurePlayers.ContainsKey(actorId))return new(false,AllBusinessSaved,"adventure_position_authority_required",null,null);
            if(_wantedRecovery is not null&&!_wantedRecovery.Checkpoint())return new(false,false,"wanted_recovery_save_failed",null,null);
            if(WantedRecoveryService.IsIsolated(_store.State,actorId))return new(false,AllBusinessSaved,"wanted_recovery_in_progress",null,null);
            if(_playerGrowth is not null&&!_playerGrowth.Checkpoint())return new(false,false,"player_growth_save_failed",null,null);
            if(PlayerGrowthService.IsIsolated(_store.State,actorId))return new(false,AllBusinessSaved,"player_growth_in_progress",null,null);
            if(_store.PendingWantedMapEntry is not null)throw new InvalidOperationException("wanted_map_entry_movement_reentry");
            foreach(uint changed in ReplayWantedMapEntries())PublishLifecycleChanged(changed);
            string admission=WantedMapEntryPersistence.Prepare(_store.State,actorId,map,x,y,out var movement);
            if(admission.Length!=0)return new(false,AllBusinessSaved,admission,null,null);
            LearningResult moved;
            _store.PendingWantedMapEntry=movement;
            try{moved=_npc.SetPositionFromServer(new(actorId,actor.Generation),map,x,y);}
            finally
            {
                // BeforeSave can fail before BusinessStore sees the movement.
                // Preserve evidence in memory for the next real snapshot save.
                try{movement?.Capture(_store.State);}
                finally{_store.PendingWantedMapEntry=null;}
            }
            if(moved.ScriptSucceeded&&moved.Saved)
                foreach(uint changed in ReplayWantedMapEntries())PublishLifecycleChanged(changed);
            if(moved.ScriptSucceeded&&_wantedWorld is not null)PublishCombatChanged(actorId);
            return moved;
        }
    }
}
