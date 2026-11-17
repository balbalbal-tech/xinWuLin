using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;
internal static class OrdinaryDummyRenewalPolicy
{
    internal const string Id="new-ordinary-dummy-renewal-v1";
    internal const int MaximumRenewals=31,WaitMs=5000;
    internal static IReadOnlyList<StoredOrdinaryDummyRenewal> Receipts(StoredActiveSkillOwner s)=>s.DummyRenewals?.Receipts??[];
    internal static string Hash<T>(T value)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value,BusinessStore.Json))).ToLowerInvariant();
    private static void Require([DoesNotReturnIf(false)] bool ok,string code)
    {if(!ok)throw new InvalidDataException("ordinary_dummy_"+code);}
    internal static int Count(StoredActiveSkillOwner s)=>Receipts(s).Count;
    internal static long LatestTime(StoredActiveSkillOwner s)=>Receipts(s).LastOrDefault()?.AcceptedUnixMs??0;
    internal static int GenerationAt(StoredActiveSkillOwner s,long sequence)=>1+Receipts(s).Count(r=>r.Intent.CastSequenceCut<sequence);
    // Count actual target-mutating tick revisions, not event count: one legacy tick may
    // produce multiple stage events, while mixed mode advances one transition at a time.
    internal static long TargetRevisionAt(StoredActiveSkillOwner s,StoredAdventurePlayer p,long combatCut)
    {
        long mixedAfter=p.NoviceHunting?.Combat?.PrefixOwner.LastCastSequence??long.MaxValue;
        long skillRoundCut=p.OrdinaryPractice?.Rounds.FirstOrDefault(r=>r.SkillTimeline is not null)?.ExpectedPlayerRevision??long.MaxValue;
        var mutations=s.Whole!.Casts.Where(c=>c.Intent.RabbitTarget is null&&c.Intent.PracticeTarget is null).SelectMany(c=>c.Events.Where(e=>
            e.Revision<=combatCut&&(e.Kind is "Damage" or "Miss" or "StageDispatched" or "StageRejected" or "FetterExpired"||
                c.Intent.CastSequence<=mixedAfter&&c.Intent.PositionRevision<skillRoundCut&&e.Kind=="Interrupted"&&e.TerminalReason is "target_changed" or "target_out_of_range"))).Select(e=>e.Revision).Distinct().LongCount();
        return 1+mutations+Receipts(s).Count(r=>r.Intent.ExpectedCombatRevision<combatCut);
    }
    internal static void ValidateShape(OnlineState state,uint id,StoredActiveSkillOwner s)
    {
        if(s.DummyRenewals is null)return;
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];var h=s.DummyRenewals;
        Require(s.OrdinaryTraining is not null&&s.SecondLesson is not null&&s.Ordinary35Upgrade is not null&&p.Ordinary35Upgrade is not null&&s.Whole is not null&&h.Version==1&&h.PolicyId==Id&&h.Receipts is{Count:>0 and <=MaximumRenewals},"schema");
        var ids=new HashSet<string>(StringComparer.Ordinal);long lastCut=0,lastTime=0,lastActor=0,lastPlayer=0,lastActive=0,lastTarget=0;int generation=1;
        foreach(var r in h.Receipts)
        {
            var q=r.Intent;
            Require(q is not null&&q.Version==1&&q.RequestId==""&&OrdinaryGrowthPolicy.RequestValid(r.RequestId)&&ids.Add(r.RequestId)&&
                r.RequestSha256==Hash(q)&&r.CharacterId==id&&r.CharacterGeneration==s.Generation&&r.CreationSha256==p.PolicySha256&&
                q.Generation==s.Generation&&q.TargetId==s.Target.Id&&q.TargetGeneration==generation++&&
                p.NoviceHunting is{Rabbits.Count:10}&&p.NoviceHunting.Rabbits.All(x=>x.Hp==0&&x.DeathRevision>0&&x.DeathRevision<=q.ExpectedPlayerRevision)&&
                q.CastSequenceCut>lastCut&&q.CastSequenceCut<=s.LastCastSequence&&q.CastSequenceCut<32&&
                q.ExpectedActorRevision>p.Ordinary35Upgrade!.ExpectedActorRevision&&q.ExpectedPlayerRevision>p.Ordinary35Upgrade.ExpectedPlayerRevision&&q.ExpectedCombatRevision>s.Ordinary35Upgrade!.ExpectedCombatRevision&&
                q.ExpectedActorRevision>lastActor&&q.ExpectedActorRevision<a.Revision&&
                q.ExpectedPlayerRevision>lastPlayer&&q.ExpectedPlayerRevision<p.Revision&&q.PositionRevision==q.ExpectedPlayerRevision&&
                q.ExpectedCombatRevision>lastActive&&q.ExpectedCombatRevision<s.Revision&&q.TargetRevision>lastTarget&&q.TargetRevision<s.Target.Revision&&q.TargetRevision==TargetRevisionAt(s,p,q.ExpectedCombatRevision)&&
                q.MovementSession is{Length:32}&&q.MovementSession.All(char.IsAsciiHexDigit)&&
                r.AcceptedUnixMs>=lastTime&&r.AcceptedUnixMs>=p.Ordinary35Upgrade!.AcceptedUnixMs&&r.AcceptedUnixMs>=p.CreatedUtc.ToUnixTimeMilliseconds()&&r.AcceptedUnixMs<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()&&
                AdventureInitialPolicy.PositionDomain(r.Position)&&r.Position.Map==s.Target.Position.Map&&
                AdventureNavigation.Distance(AdventureNavigation.Project(r.Position),AdventureNavigation.Project(s.Target.Position))<=3,"receipt");
            var prior=s.Whole!.Casts.Take(checked((int)q.CastSequenceCut)).ToArray();
            Require(prior.Length==q.CastSequenceCut&&prior.All(c=>c.Status=="completed"&&c.CompletedMs<=r.AcceptedUnixMs&&
                c.Intent.ExpectedRevision<q.ExpectedCombatRevision&&c.Intent.PositionRevision<q.ExpectedPlayerRevision&&
                c.Events.All(e=>e.Revision<=q.ExpectedCombatRevision)),"completed_cut");
            Require(s.Whole.TargetLifecycle.All(x=>x.ServerTimeMs>r.AcceptedUnixMs),"no_external_reset_source");
            foreach(var next in s.Whole.Casts.Skip(checked((int)q.CastSequenceCut)))
                Require(next.AcceptedMs>=r.AcceptedUnixMs&&next.Intent.ExpectedRevision>q.ExpectedCombatRevision&&next.Intent.PositionRevision>q.ExpectedPlayerRevision,"next_cast_fence");
            lastCut=q.CastSequenceCut;lastTime=r.AcceptedUnixMs;lastActor=q.ExpectedActorRevision;lastPlayer=q.ExpectedPlayerRevision;lastActive=q.ExpectedCombatRevision;lastTarget=q.TargetRevision;
        }
    }
    // Called from actual full damage replay, not from claimed receipt HP fields.
    internal static void Advance(StoredActiveSkillOwner s,long completedSequence,ref int generation,ref int hp,long deathTime)
    {
        foreach(var r in Receipts(s).Where(r=>r.Intent.CastSequenceCut==completedSequence))
        {
            Require(r.Intent.TargetGeneration==generation&&hp==0&&deathTime>=0&&deathTime<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-WaitMs&&r.AcceptedUnixMs>=deathTime+WaitMs,"death_before_renewal");
            generation++;hp=s.Whole!.Profile.TargetMaxHp;
        }
    }
    internal static bool RetainsTargetPrefix(StoredActiveSkillOwner current,StoredActiveSkillOwner before,long actorCut,long playerCut,long unixMs)
    {
        var now=Receipts(current);var old=Receipts(before);
        if(now.Count<old.Count||now.Take(old.Count).Select(x=>Hash(x)).SequenceEqual(old.Select(x=>Hash(x)))==false)return false;
        if(now.Skip(old.Count).Any(r=>r.Intent.ExpectedActorRevision<=actorCut||r.Intent.ExpectedPlayerRevision<=playerCut||
            r.Intent.ExpectedCombatRevision<=before.Revision||r.Intent.TargetRevision<before.Target.Revision||r.AcceptedUnixMs<unixMs))return false;
        return current.Target.Generation==before.Target.Generation+now.Count-old.Count&&
            (now.Count>old.Count||current.Target.Hp<=before.Target.Hp);
    }
}
