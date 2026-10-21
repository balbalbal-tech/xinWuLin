using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed record ChanyuanStoreTransition(uint Character,long BeforeMetricRevision,long AfterMetricRevision,
    int MpBefore,int MpAfter,ChanyuanStored Ledger,ChanyuanGrant? Grant,ChanyuanTick? Tick,bool Replay);

internal static class MobileChanyuanStorePolicy
{
    internal static void Validate(OnlineState state)
    {
        foreach(var(id,m) in state.MobileMetricRecords)
        {
            if(m.Chanyuan is not{} ledger)continue;
            MobileChanyuanLedger.Validate(ledger);
            if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||ledger.Character!=id||ledger.Generation!=m.CharacterGeneration||
                !state.AdventurePlayers.TryGetValue(id,out var p)||p.CharacterGeneration!=ledger.Generation||
                !state.Gameplay.Actors.ContainsKey(id)||m.Resources.Hp!=p.Hp)
                throw new InvalidDataException("chanyuan_persistent_owner");
            ChanyuanSnapshotProducer.ValidateHistorical(state,id,ledger.Grant.Binding);
            if(ledger.Grant.AtMs<p.CreatedUtc.ToUnixTimeMilliseconds()||ledger.Grant.MetricRevisionAfter>m.Revision)
                throw new InvalidDataException("chanyuan_persistent_grant_revision");
            long deaths=m.RootEnemyCombat?.Deaths.Count??0;
            if(ledger.Grant.Binding.DeathEpoch>deaths)throw new InvalidDataException("chanyuan_grant_death_epoch");
            foreach(var tick in ledger.Ticks)
            {
                ChanyuanSnapshotProducer.ValidateHistorical(state,id,tick.Binding);
                if(tick.MetricRevisionAfter>m.Revision||tick.Binding.DeathEpoch>deaths||
                    tick.Samples.Any(s=>s.Hp>p.MaxHp||s.MaxMp>1000000))
                    throw new InvalidDataException("chanyuan_persistent_tick_revision");
            }
        }
    }
    internal static ChanyuanStoreTransition StageGrant(OnlineState next,uint id,ChanyuanGrant grant)
    {
        var m=next.MobileMetricRecords[id];
        var ledger=MobileChanyuanLedger.Learn(m.Chanyuan,grant,out bool replay);
        if(replay)return new(id,m.Revision,m.Revision,m.Resources.Mp,m.Resources.Mp,ledger,ledger.Grant,null,true);
        RequireCurrent(next,id,m,grant.Binding,grant.MetricRevisionBefore);
        ChanyuanSnapshotProducer.ValidateHistorical(next,id,grant.Binding);
        var point=MobileMetricStorePolicy.Point(m);
        if(grant.PlayerX!=point.X||grant.PlayerZ!=point.Z)
            throw new InvalidOperationException("chanyuan_grant_actual_position");
        var t=new ChanyuanStoreTransition(id,m.Revision,grant.MetricRevisionAfter,m.Resources.Mp,m.Resources.Mp,ledger,grant,null,false);
        Publish(next,id,m,t);return t;
    }
    internal static ChanyuanStoreTransition StageTick(OnlineState next,uint id,ChanyuanTick tick)
    {
        var m=next.MobileMetricRecords[id];
        var ledger=MobileChanyuanLedger.Append(m.Chanyuan??throw new InvalidOperationException("chanyuan_not_learned"),tick,out bool replay);
        if(replay)return new(id,m.Revision,m.Revision,m.Resources.Mp,m.Resources.Mp,ledger,null,tick,true);
        RequireCurrent(next,id,m,tick.Binding,tick.MetricRevisionBefore);
        var sample=tick.Samples[^1];var position=MobileMetricStorePolicy.Point(m);var facing=MobileMetricStorePolicy.Facing(m);
        if(sample.Hp!=m.Resources.Hp||sample.Mp!=m.Resources.Mp||sample.MaxMp!=m.Resources.MaxMp||
            sample.X!=position.X||sample.Z!=position.Z||sample.FacingX!=facing.X||sample.FacingZ!=facing.Z)
            throw new InvalidOperationException("chanyuan_tick_actual_resources_position");
        var t=new ChanyuanStoreTransition(id,m.Revision,tick.MetricRevisionAfter,tick.MpBefore,tick.MpAfter,ledger,null,tick,false);
        Publish(next,id,m,t);return t;
    }
    private static void RequireCurrent(OnlineState state,uint id,StoredMobileMetric m,ChanyuanBinding binding,long revision)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||m.CharacterId!=id||m.CharacterGeneration!=binding.Generation||
            binding.Character!=id||m.Revision!=revision||m.Resources.Hp<=0||state.AdventurePlayers[id].Hp!=m.Resources.Hp||
            MobileMetricStorePolicy.MapOf(m).MobileMapId!=binding.Map||
            (m.RootEnemyCombat?.Deaths.Count??0)!=binding.DeathEpoch||
            MobileTumoEquipmentPolicy.View(state,id) is not{Approved:true,Type:MobileChanyuanContract.WeaponType})
            throw new InvalidOperationException("chanyuan_current_owner_required");
        ChanyuanSnapshotProducer.ValidateHistorical(state,id,binding);
        if(MobileTumoEquipmentPolicy.Find(state,id)!.Revision!=binding.EquipmentRevision)
            throw new InvalidOperationException("chanyuan_current_equipment_revision");
    }
    private static void Publish(OnlineState next,uint id,StoredMobileMetric m,ChanyuanStoreTransition t)
    {
        if(t.BeforeMetricRevision!=m.Revision||t.AfterMetricRevision!=checked(m.Revision+1)||t.MpBefore!=m.Resources.Mp)
            throw new InvalidDataException("chanyuan_transition_revision");
        next.AdventurePlayers[id].Revision=checked(next.AdventurePlayers[id].Revision+1);
        next.Gameplay.Actors[id].Revision=checked(next.Gameplay.Actors[id].Revision+1);
        next.MobileMetricRecords[id]=m with{Revision=t.AfterMetricRevision,Chanyuan=t.Ledger,Resources=m.Resources with{Mp=t.MpAfter}};
        Validate(next);
    }
    // Caller validates the entire private proposal first. False is only a known
    // exact protected-budget result, never a catch-all for corrupt state.
    internal static bool HasSnapshotRoom(OnlineState proposal)=>OnlineSnapshotCapacity.CanAdmit(proposal,0);
}

internal sealed partial class BusinessStore
{
    internal void CommitMobileChanyuanProposal(uint id,OnlineState proposal,ChanyuanStoreTransition t,
        Action validateRuntime,Action applyRuntime)
    {
        ArgumentNullException.ThrowIfNull(validateRuntime);ArgumentNullException.ThrowIfNull(applyRuntime);
        if(t.Replay||t.Character!=id||(t.Grant is null)==(t.Tick is null))
            throw new InvalidOperationException("chanyuan_proposal_no_commit_capability");
        if(!MobileTumoDemoEnabled||!MobileBladeRootCombatPolicy.WorldEnabled(State)||
            HasPreparedWholeHold||WholeTransitionUnpublished||WholeTransitionReplacementAttempted||
            !State.MobileMetricRecords.TryGetValue(id,out var old)||old.Revision!=t.BeforeMetricRevision||old.Resources.Mp!=t.MpBefore||
            !proposal.MobileMetricRecords.TryGetValue(id,out var staged)||staged.Revision!=t.AfterMetricRevision||
            staged.Resources.Mp!=t.MpAfter||staged.Chanyuan!=t.Ledger)
            throw new InvalidOperationException("chanyuan_commit_current_owner_required");
        Validate(proposal);
        // Check the entire delta, not just this player's MP or receipt.
        var expected=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(State,Json),Json)
            ??throw new InvalidDataException("chanyuan_expected_clone");
        if(t.Grant is not null)MobileChanyuanStorePolicy.StageGrant(expected,id,t.Grant);
        else MobileChanyuanStorePolicy.StageTick(expected,id,t.Tick!);
        if(PreparedWholeTransition.Fingerprint(expected)!=PreparedWholeTransition.Fingerprint(proposal))
            throw new InvalidDataException("chanyuan_unrelated_proposal_delta");
        if(!MobileChanyuanStorePolicy.HasSnapshotRoom(proposal))throw new InvalidOperationException("chanyuan_snapshot_capacity");
        string before=PreparedWholeTransition.Fingerprint(State);
        var player=State.AdventurePlayers[id];var actor=State.Gameplay.Actors[id];
        var nextPlayer=proposal.AdventurePlayers[id];long nextActorRevision=proposal.Gameplay.Actors[id].Revision;
        void ValidateOwner()
        {
            if(!ReferenceEquals(State.MobileMetricRecords[id],old)||!ReferenceEquals(State.AdventurePlayers[id],player)||
                !ReferenceEquals(State.Gameplay.Actors[id],actor))
                throw new InvalidOperationException("chanyuan_commit_owner_replaced");
            // No AllBusinessSaved reentry here: this transaction holds its own prepared marker.
            validateRuntime();
        }
        try
        {
            WritePreparedWholeTransition(proposal,before,ValidateOwner);
            applyRuntime();
            State.MobileMetricRecords[id]=staged;player.Revision=nextPlayer.Revision;actor.Revision=nextActorRevision;
            CompletePreparedWholePublication();
        }
        catch(Exception error)
        {
            if(WholeTransitionReplacementAttempted||WholeTransitionUnpublished)
            {LatchWholeTransitionRecoveryRequired();throw new InvalidOperationException("chanyuan_cold_reload_required",error);}
            CompletePreparedWholePublication();throw;
        }
    }
}
