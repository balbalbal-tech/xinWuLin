using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.OrdinaryGrowth;
namespace Jianxia2.BusinessHost.ActiveSkills;
// Pure history seams. Full owner/source validation and root callers are required before activation.
internal static partial class OrdinaryEarlyGasRecoveryPolicy
{
    internal static string Hash<T>(T value)=>OrdinaryGasRecoveryPolicy.Hash(value);
    internal static long LatestTime(StoredOrdinaryEarlyGasRecovery? r)=>r?.AcceptedUnixMs??0;
    internal static void ValidateShape(OnlineState state,uint id,StoredOrdinaryEarlyGasRecovery? r)
    {
        if(r is null)return;
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];var s=state.ActiveSkills[id];
        Require(Ordinary35UpgradePolicy.OwnerDomain(state,id)&&s.OrdinaryTraining is not null&&s.Whole is not null&&
            OrdinaryCombatTrainingPolicy.IsProfileValid(s.Whole.Profile),"owner");
        var first=s.OrdinaryTraining;var q=r.Intent;
        Require(r.Version==1&&r.PolicyId==Id&&q is not null&&OrdinaryGrowthPolicy.RequestValid(r.RequestId)&&
            r.RequestSha256==Hash(q)&&r.CharacterId==id&&r.CharacterGeneration==s.Generation&&
            r.CreationSha256==p.PolicySha256&&q.Generation==s.Generation&&
            q.ExpectedActorRevision>first.ExpectedActorRevision&&q.ExpectedActorRevision<a.Revision&&
            q.ExpectedPlayerRevision>first.ExpectedPlayerRevision&&q.ExpectedPlayerRevision<p.Revision&&
            q.ExpectedCombatRevision>=1&&q.ExpectedCombatRevision<s.Revision&&
            q.PositionRevision==q.ExpectedPlayerRevision&&q.MovementSession is{Length:32}&&q.MovementSession.All(char.IsAsciiHexDigit)&&
            q.CastSequenceCut is >0 and <32&&q.CastSequenceCut<=s.LastCastSequence&&
            r.WorldRevisionBefore>0&&r.WorldRevisionBefore<state.ActiveSkillWorld!.Revision&&
            r.GasBefore==0&&r.GasAfter==10&&r.AcceptedUnixMs>=first.LearnedUnixMs&&
            r.AcceptedUnixMs<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()&&r.RequestId!=first.RequestId,"receipt");
        Require(AdventureInitialPolicy.PositionDomain(r.Position)&&r.Position.Map==100&&r.Position.Map==s.Target.Position.Map&&
            AdventureNavigation.Distance(AdventureNavigation.Project(r.Position),AdventureNavigation.Project(s.Target.Position))<=3&&
            q.TargetId==s.Target.Id&&q.TargetGeneration==1&&q.TargetRevision>0&&
            q.TargetRevision==OrdinaryDummyRenewalPolicy.TargetRevisionAt(s,p,q.ExpectedCombatRevision),"target_position");
        Require(s.Whole.TargetLifecycle.All(x=>x.ServerTimeMs>r.AcceptedUnixMs),"prior_target_retirement");
        if(s.SecondLesson is{} second)
            Require(r.RequestId!=second.Receipt.RequestId&&Ordered(r,second.PrefixActor.Revision,second.PrefixPlayer.Revision,
                second.PrefixOwner.Revision,second.Receipt.LearnedUnixMs),"second_lesson_order");
        if(p.Ordinary35Upgrade is{} upgrade)
            Require(r.RequestId!=upgrade.RequestId&&q.ExpectedActorRevision<upgrade.ExpectedActorRevision&&
                q.ExpectedPlayerRevision<upgrade.ExpectedPlayerRevision&&q.ExpectedCombatRevision<upgrade.ExpectedCombatRevision&&
                r.AcceptedUnixMs<=upgrade.AcceptedUnixMs,"before_level_two");
        else Require(s.Ordinary35Upgrade is null&&s.Learned.GetValueOrDefault(35) is{BaseLevel:1,EffectiveLevel:1},"level_one");
        foreach(var later in OrdinaryGasRecoveryPolicy.Receipts(s.GasRecoveries))
            Require(r.RequestId!=later.RequestId&&q.CastSequenceCut<later.Intent.CastSequenceCut&&
                q.ExpectedActorRevision<later.Intent.ExpectedActorRevision&&q.ExpectedPlayerRevision<later.Intent.ExpectedPlayerRevision&&
                q.ExpectedCombatRevision<later.Intent.ExpectedCombatRevision&&r.WorldRevisionBefore<later.WorldRevisionBefore&&
                r.AcceptedUnixMs<=later.AcceptedUnixMs,"later_credit_order");
        foreach(var reset in OrdinaryDummyRenewalPolicy.Receipts(s))
            Require(r.RequestId!=reset.RequestId&&q.ExpectedActorRevision<reset.Intent.ExpectedActorRevision&&
                q.ExpectedPlayerRevision<reset.Intent.ExpectedPlayerRevision&&q.ExpectedCombatRevision<reset.Intent.ExpectedCombatRevision&&
                r.AcceptedUnixMs<=reset.AcceptedUnixMs,"later_renewal_order");
        var prior=s.Whole.Casts.Take(checked((int)q.CastSequenceCut)).ToArray();
        Require(prior.Length==q.CastSequenceCut&&prior.All(c=>c.Status=="completed"&&c.CompletedMs<=r.AcceptedUnixMs&&
            c.Intent.ExpectedRevision<q.ExpectedCombatRevision&&c.Intent.PositionRevision<q.ExpectedPlayerRevision&&
            c.Events.All(e=>e.Revision<=q.ExpectedCombatRevision&&e.ServerTimeMs<=r.AcceptedUnixMs)),"completed_cast_cut");
        foreach(var cast in s.Whole.Casts.Skip(checked((int)q.CastSequenceCut)))
            Require(cast.AcceptedMs>=r.AcceptedUnixMs&&cast.Intent.ExpectedRevision>q.ExpectedCombatRevision&&
                cast.Intent.PositionRevision>q.ExpectedPlayerRevision,"next_cast_cut");
    }
    internal static bool RetainsPrefix(StoredOrdinaryEarlyGasRecovery? now,StoredOrdinaryEarlyGasRecovery? old,
        long actorCut,long playerCut,long activeCut,long unixMs)
    {
        if(old is not null)return now is not null&&Hash(now)==Hash(old);
        return now is null||now.Intent.ExpectedActorRevision>actorCut&&now.Intent.ExpectedPlayerRevision>playerCut&&
            now.Intent.ExpectedCombatRevision>activeCut&&now.AcceptedUnixMs>=unixMs;
    }
}
