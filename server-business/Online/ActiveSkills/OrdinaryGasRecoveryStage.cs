using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;
// Host binds live identity, saved/stopped movement, proposals and exact replay.
// This stage prepares a receipt only inside its detached-root atomic transaction.
internal static class OrdinaryGasRecoveryStage
{
    internal static string Code(OnlineState state,uint id,StoredOrdinaryGasRecoveries? history,long now)
    {
        if(!OrdinaryGasRecoveryPolicy.OwnerDomain(state,id))return "gas_post35_owner_required";
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];var s=state.ActiveSkills[id];
        if(p.Hp<=0||a.Travel is not{FightState:0}||s.Whole is not{} w||
            p.CombatResources is not{MaxGas:10} resource||!OrdinaryCombatTrainingPolicy.IsResourceShapeValid(resource))return "gas_owner_unavailable";
        if(!w.TargetPresent||w.ExternalTargetDeath||w.TargetLifecycle.Count!=0)return "gas_target_unavailable";
        if(resource.Gas!=0)return "gas_not_empty";
        if(s.LastCastSequence>=32||OrdinaryGasRecoveryPolicy.Receipts(history).Count>=OrdinaryGasRecoveryPolicy.MaximumRecoveries)return "gas_recovery_capacity";
        if(s.LastCastSequence<1||s.PendingCastId.Length!=0||w.Casts.Any(c=>c.Status!="completed")||
            s.Target.Fetters.Count!=0||s.Target.FetterCount!=0||
            p.NoviceHunting?.Combat?.Targets.Values.Any(t=>t.FetterCount!=0)==true)return "active_cast_pending";
        string busy=OrdinaryPractice.OrdinaryPracticePolicy.BusyCode(p);if(busy.Length>0)return busy;
        if(p.Position.Map!=s.Target.Position.Map||AdventureNavigation.Distance(AdventureNavigation.Project(p.Position),AdventureNavigation.Project(s.Target.Position))>3)return "gas_training_location_required";
        long completed=w.Casts.Select(c=>c.CompletedMs).DefaultIfEmpty(-1).Max();
        if(completed<0||now<completed||now-completed<OrdinaryGasRecoveryPolicy.WaitMs||now<s.CooldownUntilMs||
            now<SecondCombatLessonPolicy.LatestRecordedTime(p,s)||now<OrdinaryGasRecoveryPolicy.LatestTime(history))return "gas_wait";
        long reserved=OrdinaryStorage.OrdinaryStoragePolicy.ReservedRevisions(p);
        if(p.Revision>AdventureInitialPolicy.MaximumRevision-reserved-1||a.Revision>long.MaxValue-reserved-1||s.Revision>=1000000||state.ActiveSkillWorld!.Revision>=1000000000)return "gas_revision_capacity";
        return "";
    }
    // Produces a receipt for a detached-root transaction. Caller must atomically attach it and
    // change only Gas and player/actor/active/world revisions; validate the full root before save.
    internal static StoredOrdinaryGasRecovery PrepareReceipt(OnlineState next,uint id,StoredOrdinaryGasRecoveries? history,OrdinaryGasRecoveryRequest q,long now)
    {
        string code=Code(next,id,history,now);if(code.Length>0)throw new InvalidDataException(code);
        var p=next.AdventurePlayers[id];var a=next.Gameplay.Actors[id];var s=next.ActiveSkills[id];
        if(q.Version!=1||!OrdinaryGrowth.OrdinaryGrowthPolicy.RequestValid(q.RequestId)||q.Generation!=s.Generation||
            q.ExpectedActorRevision!=a.Revision||q.ExpectedPlayerRevision!=p.Revision||q.PositionRevision!=p.Revision||
            q.ExpectedCombatRevision!=s.Revision||q.CastSequenceCut!=s.LastCastSequence||
            q.TargetId!=s.Target.Id||q.TargetGeneration!=s.Target.Generation||q.TargetRevision!=s.Target.Revision||
            q.MovementSession is not{Length:32}||!q.MovementSession.All(char.IsAsciiHexDigit)||
            OrdinaryGasRecoveryPolicy.Receipts(history).Any(r=>r.RequestId==q.RequestId))throw new InvalidDataException("gas_request_stale");
        return new(){RequestId=q.RequestId,RequestSha256=OrdinaryGasRecoveryPolicy.Hash(q with{RequestId=""}),Intent=q with{RequestId=""},
            CharacterId=id,CharacterGeneration=s.Generation,CreationSha256=p.PolicySha256,AcceptedUnixMs=now,Position=p.Position,WorldRevisionBefore=next.ActiveSkillWorld!.Revision,GasBefore=0,GasAfter=p.CombatResources!.MaxGas};
    }
}
