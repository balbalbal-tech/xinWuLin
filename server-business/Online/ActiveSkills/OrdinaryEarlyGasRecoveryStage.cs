using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;
// Detached-root stage only. Host supplies current identity, admission token and saved movement authority.
internal static class OrdinaryEarlyGasRecoveryStage
{
    internal static string Code(OnlineState state,uint id,long now)
    {
        if(!Ordinary35UpgradePolicy.OwnerDomain(state,id)||!state.ActiveSkills.TryGetValue(id,out var s)||
            !state.AdventurePlayers.TryGetValue(id,out var p)||s.OrdinaryTraining is null||s.Whole is not{} w||
            !OrdinaryCombatTrainingPolicy.IsProfileValid(w.Profile))return "early_gas_owner_required";
        var a=state.Gameplay.Actors[id];
        if(s.EarlyGasRecovery is not null)return "early_gas_already_used";
        if(s.Ordinary35Upgrade is not null||p.Ordinary35Upgrade is not null||
            s.Learned.GetValueOrDefault(35) is not{BaseLevel:1,EffectiveLevel:1})return "early_gas_level_one_required";
        if(p.Hp<=0||a.Travel is not{FightState:0}||!OrdinaryCombatTrainingPolicy.IsResourceShapeValid(p.CombatResources))return "early_gas_owner_unavailable";
        if(p.CombatResources!.Gas!=0)return "early_gas_not_empty";
        if(s.LastCastSequence>=32)return "early_gas_cast_capacity";
        if(s.LastCastSequence<1||s.PendingCastId.Length!=0||w.Casts.Any(c=>c.Status!="completed")||
            s.Target.Fetters.Count!=0||s.Target.FetterCount!=0||p.NoviceHunting?.Combat?.Targets.Values.Any(t=>t.FetterCount!=0)==true)return "active_cast_pending";
        string busy=OrdinaryPractice.OrdinaryPracticePolicy.BusyCode(p);if(busy.Length>0)return busy;
        if(!w.TargetPresent||w.ExternalTargetDeath||w.TargetLifecycle.Count!=0)return "early_gas_target_unavailable";
        if(p.Position.Map!=100||p.Position.Map!=s.Target.Position.Map||AdventureNavigation.Distance(
            AdventureNavigation.Project(p.Position),AdventureNavigation.Project(s.Target.Position))>3)return "early_gas_training_location_required";
        long completed=w.Casts.Select(c=>c.CompletedMs).DefaultIfEmpty(-1).Max();
        if(completed<0||now<completed||now-completed<OrdinaryEarlyGasRecoveryPolicy.WaitMs||now<s.CooldownUntilMs||
            now<SecondCombatLessonPolicy.LatestRecordedTime(p,s))return "early_gas_wait";
        long reserved=OrdinaryStorage.OrdinaryStoragePolicy.ReservedRevisions(p)+FactionTravel.FactionTravelPolicy.ReservedRevisions(p);
        if(p.Revision>AdventureInitialPolicy.MaximumRevision-reserved-1||a.Revision>long.MaxValue-reserved-1||
            s.Revision>=1000000||state.ActiveSkillWorld!.Revision>=1000000000)return "early_gas_revision_capacity";
        return "";
    }
    internal static StoredOrdinaryEarlyGasRecovery PrepareReceipt(OnlineState next,uint id,string requestId,OrdinaryEarlyGasCommand q,long now)
    {
        string code=Code(next,id,now);if(code.Length!=0)throw new InvalidDataException(code);
        var p=next.AdventurePlayers[id];var a=next.Gameplay.Actors[id];var s=next.ActiveSkills[id];
        if(!OrdinaryGrowth.OrdinaryGrowthPolicy.RequestValid(requestId)||q.Generation!=s.Generation||
            q.ExpectedActorRevision!=a.Revision||q.ExpectedPlayerRevision!=p.Revision||q.PositionRevision!=p.Revision||
            q.ExpectedCombatRevision!=s.Revision||q.CastSequenceCut!=s.LastCastSequence||q.TargetId!=s.Target.Id||
            q.TargetGeneration!=s.Target.Generation||q.TargetRevision!=s.Target.Revision||
            q.MovementSession is not{Length:32}||!q.MovementSession.All(char.IsAsciiHexDigit))throw new InvalidDataException("early_gas_request_stale");
        return new(){RequestId=requestId,RequestSha256=OrdinaryEarlyGasRecoveryPolicy.Hash(q),Intent=q,CharacterId=id,
            CharacterGeneration=s.Generation,CreationSha256=p.PolicySha256,AcceptedUnixMs=now,Position=p.Position,
            WorldRevisionBefore=next.ActiveSkillWorld!.Revision,GasBefore=0,GasAfter=10};
    }
}
