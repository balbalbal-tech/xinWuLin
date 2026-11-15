using System.Diagnostics.CodeAnalysis;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterStory;
namespace Jianxia2.BusinessHost.OrdinaryPractice;
internal static partial class OrdinaryPracticePolicy
{
    internal sealed record PracticeDeath(long ExpectedPlayerRevision,long ExperienceBefore,long ExperienceAfter);
    internal static IEnumerable<PracticeDeath> Deaths(StoredAdventurePlayer p)=>
        (p.OrdinaryPractice?.Rounds??[]).SelectMany(r=>r.Hits.Where(h=>h.HpAfter==0).Select(h=>new PracticeDeath(h.ExpectedPlayerRevision,h.ExperienceBefore,h.ExperienceAfter))
            .Concat((r.SkillTimeline?.Impacts??[]).Where(h=>h.HpAfter==0).Select(h=>new PracticeDeath(h.ExpectedPlayerRevision,h.ExperienceBefore,h.ExperienceAfter))));
    internal static IEnumerable<long> Times(StoredAdventurePlayer p)=>
        (p.OrdinaryPractice?.Rounds??[]).SelectMany(r=>new[]{r.StartedUnixMs}.Concat(r.Hits.Select(h=>h.UnixMs)).Concat((r.SkillTimeline?.Impacts??[]).Select(h=>h.UnixMs))).Concat(p.OrdinaryPractice?.Grant is{} grant?new[]{grant.AcceptedUnixMs}:Array.Empty<long>());
    private static void Require([DoesNotReturnIf(false)] bool ok,string reason){if(!ok)throw new InvalidDataException("ordinary_practice_"+reason);}
    internal static void ValidateHistory(StoredAdventurePlayer p,long actorRevision)
    {
        if(p.OrdinaryPractice is not{} history)return;
        Require(history.Version==1&&history.PolicyId==OrdinaryPracticeContract.Id&&history.CharacterId==p.CharacterId&&history.CharacterGeneration==p.CharacterGeneration&&history.CreationSha256==p.PolicySha256,"identity");
        var old=history.PrefixPlayer;var actor=history.PrefixActor;
        Require(old is not null&&actor is not null&&old.OrdinaryPractice is null&&old.CharacterId==p.CharacterId&&old.CharacterGeneration==p.CharacterGeneration&&old.PolicySha256==p.PolicySha256&&actor.Id==p.CharacterId&&actor.Generation==p.CharacterGeneration,"finite_prefix");
        Require(Hash(old)==history.PrefixPlayerSha256&&Hash(actor)==history.PrefixActorSha256&&Hash(history.PrefixCombat)==history.PrefixCombatSha256,"prefix_hash");
        Require(old.NoviceHunting is{} n&&n.Completions.ContainsKey(279)&&n.Rabbits.Count==10&&n.Rabbits.All(r=>r.Hp==0),"original_complete");
        _=OrdinaryPracticeRoundRules.Replay(history.Rounds,old.Revision,actor.Revision,old.CreatedUtc.ToUnixTimeMilliseconds(),p.Revision,actorRevision);
        foreach(var round in history.Rounds)
        {
            Require(round.StartedUnixMs<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds(),"round_clock");
            Require(RequestValid(round.RequestId)&&Hex(round.SessionToken,64)&&Hex(round.MovementSession,32)&&round.RequestSha256==CommandHash(round.SessionToken,round.ExpectedPlayerRevision,0,round.Generation,round.SkillTimeline is null?1:2),"round_command");
            if(round.SkillTimeline is{} timeline)
            {
                Require(p.Ordinary35Upgrade is{} upgrade&&round.ExpectedPlayerRevision>upgrade.ExpectedPlayerRevision,"skill_round_upgrade_cut");
                foreach(var impact in timeline.Impacts)
                {
                    Require(impact.Target==OrdinaryPracticeSkillPolicy.Reference(p,round,impact.Target.LocalId),"skill_impact_reference");
                    Require(Quest283Transactions.Quest283SkillCompatibility.ExperienceFromPrefixAt(p,old,impact.ExpectedPlayerRevision)==impact.ExperienceBefore,"skill_experience_before");
                    if(impact.BasicSource is{} basic)
                    {
                        var point=NoviceHunting.NoviceContacts.RabbitPosition(impact.Target.LocalId);
                        Require(AdventureNavigation.Distance(AdventureNavigation.Project(new AdventurePosition(100,basic.PositionXQ16,basic.PositionYQ16)),AdventureNavigation.Project(point))<=1.5,"skill_basic_range");
                        Require(RequestValid(impact.RequestId)&&Hex(basic.SessionToken,64)&&Hex(basic.MovementSession,32)&&
                            impact.RequestSha256==CommandHash(basic.SessionToken,impact.ExpectedPlayerRevision,impact.Target.LocalId,round.Generation,2),"skill_basic_command");
                    }
                }
            }
            foreach(var h in round.Hits)
            {
                Require(h.UnixMs<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds(),"hit_clock");
                var point=NoviceHunting.NoviceContacts.RabbitPosition(h.LocalId);
                Require(AdventureNavigation.Distance(AdventureNavigation.Project(new AdventurePosition(100,h.PositionXQ16,h.PositionYQ16)),AdventureNavigation.Project(point))<=1.5,"hit_range");
                Require(RequestValid(h.RequestId)&&Hex(h.SessionToken,64)&&Hex(h.MovementSession,32)&&h.RequestSha256==CommandHash(h.SessionToken,h.ExpectedPlayerRevision,h.LocalId,h.Generation),"hit_command");
                Require(Quest283Transactions.Quest283SkillCompatibility.ExperienceFromPrefixAt(p,old,h.ExpectedPlayerRevision)==h.ExperienceBefore,"experience_before");
                Require(h.ExperienceBefore is >=0 and <=StarterStoryPolicy.ExperienceCap&&h.ExperienceAfter==(h.HpAfter==0?Math.Min(StarterStoryPolicy.ExperienceCap,checked(h.ExperienceBefore+OrdinaryPracticeContract.TrainingExperience)):h.ExperienceBefore),"experience_award");
            }
        }
    }
    internal static void RequireRetainedPrefix(StoredAdventurePlayer p,StoredAdventurePlayer old,long actorCut,long atTime)
    {
        OrdinaryPracticeGrantPolicy.RequirePrefix(p,old,actorCut,atTime);
        var before=old.OrdinaryPractice;var current=p.OrdinaryPractice;
        if(current is null){Require(before is null,"prefix_removed");return;}
        if(before is not null)
        {
            Require(current.Rounds.Count>=before.Rounds.Count,"prefix_round_count");
            var retained=Copy(current);retained.Rounds=Copy(before.Rounds);retained.Grant=before.Grant;
            Require(Hash(retained)==Hash(before),"prefix_owner");
        }
        for(int i=0;i<current.Rounds.Count;i++)
        {
            var r=current.Rounds[i];var b=before is not null&&i<before.Rounds.Count?before.Rounds[i]:null;
            if(b is null)Require(r.ExpectedPlayerRevision>old.Revision&&r.ExpectedActorRevision>actorCut&&r.StartedUnixMs>=atTime,"round_after_cut");
            else
            {
                Require(r.Hits.Count>=b.Hits.Count&&(b.CompletedUnixMs==0||r.CompletedUnixMs==b.CompletedUnixMs),"prefix_round");
                var retained=Copy(r);retained.Hits=Copy(b.Hits);retained.SkillTimeline=Copy(b.SkillTimeline);retained.CompletedUnixMs=b.CompletedUnixMs;
                Require(Hash(retained)==Hash(b),"prefix_start");
                for(int j=0;j<b.Hits.Count;j++)Require(r.Hits[j]==b.Hits[j],"prefix_hit");
            }
            if(r.SkillTimeline is{} currentSkills)
            {
                var oldSkills=b?.SkillTimeline;
                if(b is not null)Require(oldSkills is not null,"skill_mode_changed");
                int count=oldSkills?.Impacts.Count??0;
                Require(currentSkills.Impacts.Count>=count,"skill_prefix_length");
                for(int j=0;j<count;j++)Require(currentSkills.Impacts[j]==oldSkills!.Impacts[j],"skill_prefix_impact");
                foreach(var impact in currentSkills.Impacts.Skip(count))Require(impact.ExpectedPlayerRevision>old.Revision&&impact.ExpectedActorRevision>actorCut&&impact.UnixMs>=atTime,"skill_after_cut");
            }
            else Require(b?.SkillTimeline is null,"skill_prefix_removed");
            foreach(var hit in r.Hits.Skip(b?.Hits.Count??0))Require(hit.ExpectedPlayerRevision>old.Revision&&hit.ExpectedActorRevision>actorCut&&hit.UnixMs>=atTime,"hit_after_cut");
        }
    }
}
