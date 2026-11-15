using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.OrdinaryGrowth;
namespace Jianxia2.BusinessHost.ActiveSkills;
internal static class OrdinaryGasRecoveryPolicy
{
    internal const string Id="new-ordinary-post35-training-gas-recovery-v1";
    internal const int MaximumRecoveries=3,WaitMs=10000;
    internal static IReadOnlyList<StoredOrdinaryGasRecovery> Receipts(StoredOrdinaryGasRecoveries? h)=>h?.Receipts??[];
    internal static string Hash<T>(T value)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value,BusinessStore.Json))).ToLowerInvariant();
    private static void Require([DoesNotReturnIf(false)] bool ok,string code)
    {if(!ok)throw new InvalidDataException("ordinary_gas_"+code);}
    internal static long LatestTime(StoredOrdinaryGasRecoveries? h)=>Receipts(h).LastOrDefault()?.AcceptedUnixMs??0;
    // Full root validation must precede this policy. This does not substitute for validating 35's receipt.
    internal static bool OwnerDomain(OnlineState state,uint id)=>
        Ordinary35UpgradePolicy.OwnerDomain(state,id)&&state.ActiveSkills.TryGetValue(id,out var s)&&
        state.AdventurePlayers.TryGetValue(id,out var p)&&s.SecondLesson is not null&&
        s.Ordinary35Upgrade is not null&&p.Ordinary35Upgrade is not null&&
        s.Learned.GetValueOrDefault(35) is {BaseLevel:2,EffectiveLevel:2}&&
        s.Learned.GetValueOrDefault(36) is not null&&p.NoviceHunting is{} n&&
        n.Rabbits.Count==10&&n.Rabbits.All(r=>r.Hp==0);
    internal static void ValidateShape(OnlineState state,uint id,StoredOrdinaryGasRecoveries? h)
    {
        if(h is null)return;
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];var s=state.ActiveSkills[id];
        Require(OwnerDomain(state,id)&&h.Version==1&&h.PolicyId==Id&&h.Receipts is{Count:>0 and <=MaximumRecoveries}&&s.Whole is not null,"schema");
        var ids=new HashSet<string>(StringComparer.Ordinal);long cut=0,actor=0,player=0,active=0,world=0,time=0;
        foreach(var r in h.Receipts)
        {
            var q=r.Intent;
            Require(q is not null&&q.Version==1&&q.RequestId==""&&OrdinaryGrowthPolicy.RequestValid(r.RequestId)&&ids.Add(r.RequestId)&&
                r.RequestSha256==Hash(q)&&r.CharacterId==id&&r.CharacterGeneration==s.Generation&&r.CreationSha256==p.PolicySha256&&
                q.Generation==s.Generation&&p.NoviceHunting!.Rabbits.All(x=>x.DeathRevision>0&&x.DeathRevision<=q.ExpectedPlayerRevision)&&q.CastSequenceCut>cut&&q.CastSequenceCut<=s.LastCastSequence&&q.CastSequenceCut<32&&
                q.ExpectedActorRevision>p.Ordinary35Upgrade!.ExpectedActorRevision&&q.ExpectedPlayerRevision>p.Ordinary35Upgrade.ExpectedPlayerRevision&&
                q.ExpectedCombatRevision>s.Ordinary35Upgrade!.ExpectedCombatRevision&&
                q.ExpectedActorRevision>actor&&q.ExpectedActorRevision<a.Revision&&q.ExpectedPlayerRevision>player&&q.ExpectedPlayerRevision<p.Revision&&
                q.ExpectedCombatRevision>active&&q.ExpectedCombatRevision<s.Revision&&r.WorldRevisionBefore>world&&r.WorldRevisionBefore<state.ActiveSkillWorld!.Revision&&
                q.PositionRevision==q.ExpectedPlayerRevision&&q.MovementSession is{Length:32}&&q.MovementSession.All(char.IsAsciiHexDigit)&&
                q.TargetId==s.Target.Id&&q.TargetGeneration>0&&q.TargetRevision>0&&q.TargetRevision<=s.Target.Revision&&q.TargetRevision==OrdinaryDummyRenewalPolicy.TargetRevisionAt(s,p,q.ExpectedCombatRevision)&&
                r.GasBefore==0&&r.GasAfter==OrdinaryCombatTrainingPolicy.MaxGas&&
                r.AcceptedUnixMs>=time&&r.AcceptedUnixMs>=p.Ordinary35Upgrade.AcceptedUnixMs&&r.AcceptedUnixMs<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()&&
                AdventureInitialPolicy.PositionDomain(r.Position)&&r.Position.Map==s.Target.Position.Map&&
                AdventureNavigation.Distance(AdventureNavigation.Project(r.Position),AdventureNavigation.Project(s.Target.Position))<=3,"receipt");
            Require(s.Whole!.TargetLifecycle.All(x=>x.ServerTimeMs>r.AcceptedUnixMs),"no_prior_external_target_transition");
            Require(RenewalOrderValid(s,r),"renewal_order");
            var prior=s.Whole!.Casts.Take(checked((int)q.CastSequenceCut)).ToArray();
            Require(prior.Length==q.CastSequenceCut&&prior.All(c=>c.Status=="completed"&&c.CompletedMs<=r.AcceptedUnixMs&&
                c.Intent.ExpectedRevision<q.ExpectedCombatRevision&&c.Intent.PositionRevision<q.ExpectedPlayerRevision&&
                c.Events.All(e=>e.Revision<=q.ExpectedCombatRevision&&e.ServerTimeMs<=r.AcceptedUnixMs)),"completed_cut");
            foreach(var next in s.Whole.Casts.Skip(checked((int)q.CastSequenceCut)))
                Require(next.AcceptedMs>=r.AcceptedUnixMs&&next.Intent.ExpectedRevision>q.ExpectedCombatRevision&&next.Intent.PositionRevision>q.ExpectedPlayerRevision,"next_cast_fence");
            cut=q.CastSequenceCut;actor=q.ExpectedActorRevision;player=q.ExpectedPlayerRevision;active=q.ExpectedCombatRevision;world=r.WorldRevisionBefore;time=r.AcceptedUnixMs;
        }
    }
    // CastSequenceCut alone cannot order two operations after the same completed cast.
    // Compare their actual before-revisions; both operations advance actor/player/active once.
    // This assumes the full root also validates every renewal receipt independently.
    internal static bool RenewalOrderValid(StoredActiveSkillOwner s,StoredOrdinaryGasRecovery recovery)
    {
        var q=recovery.Intent;int generation=1;
        foreach(var reset in OrdinaryDummyRenewalPolicy.Receipts(s))
        {
            var d=reset.Intent;
            if(d.ExpectedCombatRevision==q.ExpectedCombatRevision)return false;
            if(d.ExpectedCombatRevision<q.ExpectedCombatRevision)
            {
                if(d.ExpectedActorRevision>=q.ExpectedActorRevision||d.ExpectedPlayerRevision>=q.ExpectedPlayerRevision||
                    d.CastSequenceCut>q.CastSequenceCut||reset.AcceptedUnixMs>recovery.AcceptedUnixMs||
                    d.TargetRevision>=q.TargetRevision)return false;
                generation++;
            }
            else if(d.ExpectedActorRevision<=q.ExpectedActorRevision||d.ExpectedPlayerRevision<=q.ExpectedPlayerRevision||
                d.CastSequenceCut<q.CastSequenceCut||reset.AcceptedUnixMs<recovery.AcceptedUnixMs||
                d.TargetRevision<q.TargetRevision)return false;
        }
        return q.TargetGeneration==generation;
    }
    // Invoke from the actual full cast replay after the terminal cast at this cut.
    // Balance is calculated by that replay, not accepted from a receipt or current player field.
    internal static void Advance(StoredOrdinaryGasRecoveries? h,long completedSequence,long lastCompletedMs,ref int gas)
    {
        foreach(var r in Receipts(h).Where(r=>r.Intent.CastSequenceCut==completedSequence))
        {
            Require(gas==0&&r.GasBefore==gas&&r.GasAfter==10&&lastCompletedMs>=0&&
                lastCompletedMs<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-WaitMs&&r.AcceptedUnixMs>=lastCompletedMs+WaitMs,"zero_balance_before_credit");
            gas=r.GasAfter;
        }
    }
    internal static bool RetainsPrefix(StoredOrdinaryGasRecoveries? now,StoredOrdinaryGasRecoveries? old,
        long actorCut,long playerCut,long activeCut,long unixMs)
    {
        var n=Receipts(now);var o=Receipts(old);
        return n.Count>=o.Count&&n.Take(o.Count).Select(Hash).SequenceEqual(o.Select(Hash))&&
            n.Skip(o.Count).All(r=>r.Intent.ExpectedActorRevision>actorCut&&r.Intent.ExpectedPlayerRevision>playerCut&&
                r.Intent.ExpectedCombatRevision>activeCut&&r.AcceptedUnixMs>=unixMs);
    }
}
