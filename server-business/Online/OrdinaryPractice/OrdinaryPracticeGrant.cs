using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryPractice;

// NEW explicit one-time grant. Never a kill reward, source quest reward or cash reset.
internal sealed record StoredPracticeGrant(
    [property:JsonRequired]int Version,
    [property:JsonRequired]string PolicyId,
    [property:JsonRequired]uint CharacterId,
    [property:JsonRequired]int CharacterGeneration,
    [property:JsonRequired]string CreationSha256,
    [property:JsonRequired]string RequestId,
    [property:JsonRequired]string RequestSha256,
    [property:JsonRequired]string Session,
    [property:JsonRequired]string MovementSession,
    [property:JsonRequired]long ExpectedPlayerRevision,
    [property:JsonRequired]long ExpectedActorRevision,
    [property:JsonRequired]long ExpectedCombatRevision,
    [property:JsonRequired]long AcceptedUnixMs,
    [property:JsonRequired]int RoundGeneration,
    [property:JsonRequired]string RoundSha256,
    [property:JsonRequired]string Upgrade35Sha256,
    [property:JsonRequired]long CashBefore,
    [property:JsonRequired]long CashAfter);

internal static class OrdinaryPracticeGrantPolicy
{
    internal const string Id="new-one-time-advanced-practice-grant-v1";
    internal const long Amount=1000;
    internal static string Code(OnlineState state,StoredAdventurePlayer p,long now)
    {
        if(p.OrdinaryPractice?.Grant is not null)return "practice_grant_claimed";
        if(!ActiveSkills.ActiveSkillService.PracticeSkillOwner(state,p.CharacterId))return "practice_grant_skill_owner_required";
        var a=state.Gameplay.Actors[p.CharacterId];var s=state.ActiveSkills[p.CharacterId];
        string busy=OrdinaryPracticePolicy.BusyCode(p);if(busy.Length>0)return busy;
        if(s.PendingCastId.Length!=0||s.Whole is null||s.Whole.Casts.Any(c=>c.Status!="completed"))return "active_cast_pending";
        if(p.NoviceHunting is not{} original||original.Rabbits.Count!=10||original.Rabbits.Any(x=>x.Hp!=0)||!original.Completions.ContainsKey(279))return "practice_grant_original_required";
        var round=OrdinaryPracticePolicy.Last(p);
        if(round is not{SkillTimeline:not null,CompletedUnixMs:>0}||OrdinaryPracticePolicy.Health(p).Any(x=>x!=0))return "practice_grant_completed_v2_required";
        if(round.SkillTimeline.PendingCastId.Length!=0||round.SkillTimeline.Facets.Values.Any(f=>f.Fetters.Count!=0))return "active_cast_pending";
        if(p.Hp<=0||p.Position.Map!=100||a.Travel is not{FightState:0})return "practice_grant_location";
        if(now<SecondCombatLessonPolicy.LatestRecordedTime(p,s))return "ordinary_practice_clock";
        if(a.Economy?.Cash is not{} cash||cash<0||cash>long.MaxValue-Amount)return "practice_grant_cash_capacity";
        return "";
    }
    internal static void Stage(OnlineState next,uint id,string requestId,NoviceHuntingAttackRequest command,string movement,long now)
    {
        var p=next.AdventurePlayers[id];var a=next.Gameplay.Actors[id];var s=next.ActiveSkills[id];
        if(Code(next,p,now)!=""||!OrdinaryPracticePolicy.RequestValid(requestId)||command.Version!=1||command.TargetId!=0||
            command.ExpectedRevision!=p.Revision||command.TargetGeneration!=OrdinaryPracticePolicy.Last(p)!.Generation||
            !OrdinaryPracticePolicy.Hex(command.Session,64)||!OrdinaryPracticePolicy.Hex(movement,32))throw new InvalidDataException("practice_grant_admission");
        var round=OrdinaryPracticePolicy.Last(p)!;
        p.OrdinaryPractice!.Grant=new(1,Id,id,p.CharacterGeneration,p.PolicySha256,requestId,
            OrdinaryPracticePolicy.CommandHash(command.Session,command.ExpectedRevision,0,command.TargetGeneration),command.Session,movement,
            p.Revision,a.Revision,s.Revision,now,round.Generation,OrdinaryPracticePolicy.Hash(round),
            OrdinaryPracticePolicy.Hash(p.Ordinary35Upgrade!),a.Economy!.Cash!.Value,checked(a.Economy.Cash.Value+Amount));
        a.Economy.Cash=p.OrdinaryPractice.Grant.CashAfter;
    }
    internal static void Validate(OnlineState state,StoredAdventurePlayer p)
    {
        if(p.OrdinaryPractice?.Grant is not{} g)return;
        var a=state.Gameplay.Actors[p.CharacterId];var owner=state.ActiveSkills[p.CharacterId];var history=p.OrdinaryPractice;
        var round=history.Rounds.SingleOrDefault(x=>x.Generation==g.RoundGeneration);
        bool valid=g.Version==1&&g.PolicyId==Id&&g.CharacterId==p.CharacterId&&g.CharacterGeneration==p.CharacterGeneration&&g.CreationSha256==p.PolicySha256&&
            g.ExpectedPlayerRevision>0&&g.ExpectedPlayerRevision<p.Revision&&g.ExpectedActorRevision>0&&g.ExpectedActorRevision<a.Revision&&
            g.ExpectedCombatRevision>0&&g.ExpectedCombatRevision<=owner.Revision&&g.AcceptedUnixMs>=p.CreatedUtc.ToUnixTimeMilliseconds()&&
            g.AcceptedUnixMs<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()&&g.CashBefore>=0&&g.CashBefore<=long.MaxValue-Amount&&g.CashAfter==g.CashBefore+Amount&&
            p.Ordinary35Upgrade is{} u&&g.ExpectedPlayerRevision>u.ExpectedPlayerRevision&&g.ExpectedActorRevision>u.ExpectedActorRevision&&g.ExpectedCombatRevision>u.ExpectedCombatRevision&&
            g.Upgrade35Sha256==OrdinaryPracticePolicy.Hash(u)&&round is{SkillTimeline:not null,CompletedUnixMs:>0}&&round.CompletedUnixMs<=g.AcceptedUnixMs&&
            g.RoundSha256==OrdinaryPracticePolicy.Hash(round)&&
            history.Rounds.Where(x=>x.Generation>g.RoundGeneration).All(x=>x.ExpectedPlayerRevision>g.ExpectedPlayerRevision&&x.ExpectedActorRevision>g.ExpectedActorRevision&&x.StartedUnixMs>=g.AcceptedUnixMs)&&
            history.Rounds.All(x=>x.RequestId!=g.RequestId&&x.Hits.All(h=>h.RequestId!=g.RequestId)&&(x.SkillTimeline?.Impacts.All(h=>h.RequestId!=g.RequestId)??true))&&
            round.SkillTimeline.Impacts.All(x=>x.ExpectedPlayerRevision<g.ExpectedPlayerRevision&&x.ExpectedActorRevision<g.ExpectedActorRevision)&&
            OrdinaryPracticePolicy.RequestValid(g.RequestId)&&OrdinaryPracticePolicy.Hex(g.Session,64)&&OrdinaryPracticePolicy.Hex(g.MovementSession,32)&&
            g.RequestSha256==OrdinaryPracticePolicy.CommandHash(g.Session,g.ExpectedPlayerRevision,0,g.RoundGeneration);
        if(!valid)throw new InvalidDataException("practice_grant_receipt");
        RequireCombatCut(p,owner,g);
        OrdinaryPracticeGrantClock.RequireDistinct(p,a,owner,g);

    }
    private static void RequireCombatCut(StoredAdventurePlayer p,ActiveSkills.StoredActiveSkillOwner owner,StoredPracticeGrant g)
    {
        void Need(bool ok){if(!ok)throw new InvalidDataException("practice_grant_combat_cut");}
        foreach(var cast in owner.Whole!.Casts)
        {
            // The claim does not increment active revision. Player revision disambiguates
            // a subsequent cast accepted at the same active cut, including the same millisecond.
            bool before=cast.Intent.PositionRevision<g.ExpectedPlayerRevision;
            Need(cast.Intent.PositionRevision!=g.ExpectedPlayerRevision);
            if(before)
            {
                var completed=cast.Events.SingleOrDefault(e=>e.Kind=="Completed");
                Need(cast.Status=="completed"&&completed is not null&&completed.Revision<=g.ExpectedCombatRevision&&
                    completed.ServerTimeMs<=g.AcceptedUnixMs&&(completed.PlayerRevision==0||completed.PlayerRevision<=g.ExpectedPlayerRevision));
            }
            else Need(cast.Intent.ExpectedRevision>=g.ExpectedCombatRevision&&cast.AcceptedMs>=g.AcceptedUnixMs);
            foreach(var e in cast.Events)
            {
                if(e.Revision<=g.ExpectedCombatRevision)Need(e.ServerTimeMs<=g.AcceptedUnixMs&&(e.PlayerRevision==0||e.PlayerRevision<=g.ExpectedPlayerRevision));
                else Need(e.ServerTimeMs>=g.AcceptedUnixMs&&(e.PlayerRevision==0||e.PlayerRevision>g.ExpectedPlayerRevision+1));
            }
        }
        foreach(var impact in p.OrdinaryPractice!.Rounds.SelectMany(r=>r.SkillTimeline?.Impacts??[]))
        {
            long cut=impact.SkillSource?.CombatRevisionBefore??impact.BasicSource!.CombatRevisionBefore;
            Need(impact.ExpectedPlayerRevision!=g.ExpectedPlayerRevision&&impact.ExpectedActorRevision!=g.ExpectedActorRevision);
            if(impact.ExpectedPlayerRevision<g.ExpectedPlayerRevision)
                Need(cut<=g.ExpectedCombatRevision&&impact.ExpectedActorRevision<g.ExpectedActorRevision&&impact.UnixMs<=g.AcceptedUnixMs);
            else Need(cut>=g.ExpectedCombatRevision&&impact.ExpectedActorRevision>g.ExpectedActorRevision&&impact.UnixMs>=g.AcceptedUnixMs);
        }
        if(p.Ordinary36Upgrade is{} upgrade36)
        {
            bool before=upgrade36.ExpectedPlayerRevision<g.ExpectedPlayerRevision;
            Need(upgrade36.ExpectedPlayerRevision!=g.ExpectedPlayerRevision&&upgrade36.ExpectedActorRevision!=g.ExpectedActorRevision);
            Need(before?upgrade36.ExpectedCombatRevision<g.ExpectedCombatRevision&&upgrade36.ExpectedActorRevision<g.ExpectedActorRevision&&upgrade36.AcceptedUnixMs<=g.AcceptedUnixMs:
                upgrade36.ExpectedCombatRevision>=g.ExpectedCombatRevision&&upgrade36.ExpectedActorRevision>g.ExpectedActorRevision&&upgrade36.AcceptedUnixMs>=g.AcceptedUnixMs);
        }
        foreach(var r in OrdinaryDummyRenewalPolicy.Receipts(owner))
        {
            bool before=r.Intent.ExpectedPlayerRevision<g.ExpectedPlayerRevision;
            Need(r.Intent.ExpectedPlayerRevision!=g.ExpectedPlayerRevision&&r.Intent.ExpectedActorRevision!=g.ExpectedActorRevision);
            Need(before?r.Intent.ExpectedCombatRevision<g.ExpectedCombatRevision&&r.Intent.ExpectedActorRevision<g.ExpectedActorRevision&&r.AcceptedUnixMs<=g.AcceptedUnixMs:
                r.Intent.ExpectedCombatRevision>=g.ExpectedCombatRevision&&r.Intent.ExpectedActorRevision>g.ExpectedActorRevision&&r.AcceptedUnixMs>=g.AcceptedUnixMs);
        }
        foreach(var r in OrdinaryGasRecoveryPolicy.Receipts(owner.GasRecoveries))
        {
            bool before=r.Intent.ExpectedPlayerRevision<g.ExpectedPlayerRevision;
            Need(r.Intent.ExpectedPlayerRevision!=g.ExpectedPlayerRevision&&r.Intent.ExpectedActorRevision!=g.ExpectedActorRevision);
            Need(before?r.Intent.ExpectedCombatRevision<g.ExpectedCombatRevision&&r.Intent.ExpectedActorRevision<g.ExpectedActorRevision&&r.AcceptedUnixMs<=g.AcceptedUnixMs:
                r.Intent.ExpectedCombatRevision>=g.ExpectedCombatRevision&&r.Intent.ExpectedActorRevision>g.ExpectedActorRevision&&r.AcceptedUnixMs>=g.AcceptedUnixMs);
        }
        if(owner.EarlyGasRecovery is{} early)
            Need(early.Intent.ExpectedPlayerRevision<g.ExpectedPlayerRevision&&early.Intent.ExpectedActorRevision<g.ExpectedActorRevision&&
                early.Intent.ExpectedCombatRevision<g.ExpectedCombatRevision&&early.AcceptedUnixMs<=g.AcceptedUnixMs);
    }
    internal static void RequirePrefix(StoredAdventurePlayer current,StoredAdventurePlayer previous,long actorCut,long time)
    {
        var old=previous.OrdinaryPractice?.Grant;var now=current.OrdinaryPractice?.Grant;
        if(old is not null){if(now!=old)throw new InvalidDataException("practice_grant_prefix");}
        else if(now is not null&&(now.ExpectedPlayerRevision<=previous.Revision||now.ExpectedActorRevision<=actorCut||now.AcceptedUnixMs<time))
            throw new InvalidDataException("practice_grant_prefix_cut");
    }
}
