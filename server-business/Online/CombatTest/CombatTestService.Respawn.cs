using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
namespace Jianxia2.BusinessHost.CombatTest;

internal sealed partial class CombatTestService
{
    // Server-only entry. No new client action exists. The owning Host gate
    // serializes this entry with commands and their immediate snapshot replies.
    // A legacy saved test-map population is atomically upgraded once, only after
    // authenticated scene readiness; cold reading itself never rewrites a save.
    internal CombatTestResult TickRespawns(CombatTestCaller caller,CombatTestCombatService combat,Func<bool> sceneReady)
    {
        if(executing)return Reject("combat_test_reentry");
        if(Faulted||store.WholeTransitionUnpublished)return Reject("combat_test_recovery_required",false);
        if(!Owned(caller,out var heldPlayer,out var heldActor,out string code))return Reject(code);
        if(!IsSaved||!otherSaved())return Reject("combat_test_save_pending",false);
        if(!sceneReady())return Reject("combat_test_map_loading");
        var state=store.State;var world=state.CombatTestWorld!;
        if(!world.Players.TryGetValue(caller.CharacterId,out var heldTest))return Reject("combat_test_respawn_not_due");
        long now=Now;
        bool upgrade=CombatTestCombatService.HasPopulationUpgrade(state,caller.CharacterId);
        bool respawn=CombatTestCombatService.HasDueRespawn(state,caller.CharacterId,now);
        if(!upgrade&&!respawn&&!combat.HasDueApproach(state,caller.CharacterId,now))return Reject("combat_test_respawn_not_due");
        executing=true;int published=0;string? before=null;
        try
        {
            before=PreparedWholeTransition.Fingerprint(state);
            BusinessStore.Validate(state);store.ValidateCombatTestExtra?.Invoke(state);
            if(PreparedWholeTransition.Fingerprint(state)!=before)throw new InvalidOperationException("combat_test_respawn_preimage_changed");
            var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json),BusinessStore.Json)!;
            code=upgrade?combat.PreparePopulationUpgrade(next,caller.CharacterId,now):respawn?combat.PrepareRespawn(next,caller.CharacterId,now):combat.PrepareApproach(next,caller.CharacterId,now);if(code.Length!=0)return Reject(code);
            var t=next.CombatTestWorld!.Players[caller.CharacterId];string candidate=PreparedWholeTransition.Fingerprint(next);
            BusinessStore.Validate(next);store.ValidateCombatTestExtra?.Invoke(next);
            if(PreparedWholeTransition.Fingerprint(next)!=candidate)throw new InvalidOperationException("combat_test_respawn_candidate_changed");
            if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(state))||!OnlineSnapshotCapacity.CanAdmitActor(next,0))
                return Reject("combat_test_snapshot_capacity");
            void Fence()
            {
                if(!sceneReady()||(!store.WholeTransitionUnpublished&&!otherSaved())||authorize(caller,false) is not null||
                    !ReferenceEquals(store.State,state)||!ReferenceEquals(state.CombatTestWorld,world)||
                    !ReferenceEquals(world.Players.GetValueOrDefault(caller.CharacterId),heldTest)||
                    !ReferenceEquals(state.AdventurePlayers.GetValueOrDefault(caller.CharacterId),heldPlayer)||
                    !ReferenceEquals(state.Gameplay.Actors.GetValueOrDefault(caller.CharacterId),heldActor)||
                    PreparedWholeTransition.Fingerprint(state)!=before||PreparedWholeTransition.Fingerprint(next)!=candidate)
                    throw new InvalidOperationException("combat_test_respawn_commit_fence");
            }
            Fence();store.CommitCombatTest(next,()=>
            {
                if(++published!=1)throw new InvalidOperationException("combat_test_respawn_double_publish");
                world.Players[caller.CharacterId]=t;
            },Fence);
            if(published!=1||PreparedWholeTransition.Fingerprint(store.State)!=candidate)
                throw new InvalidOperationException("combat_test_respawn_publication_mismatch");
            return new(true,true,"");
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException or OverflowException or JsonException)
        {
            bool drift=false;
            try{drift=before is not null&&PreparedWholeTransition.Fingerprint(state)!=before;}catch{drift=true;}
            Faulted|=published!=0||store.WholeTransitionUnpublished||drift;
            if(Faulted)store.LatchWholeTransitionRecoveryRequired();
            return Reject(Faulted?"combat_test_recovery_required":e is IOException or UnauthorizedAccessException?"combat_test_save_failed":"combat_test_respawn_admission_failed",false);
        }
        finally{executing=false;}
    }
}
