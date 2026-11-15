using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryPractice;

// Only the finite HP/order component. Full owner validation must additionally
// verify each source link, real request hash, range, XP producer tail and facets.
internal static class OrdinaryPracticeSkillRules
{
    internal static int[] Replay(StoredPracticeSkillTimeline timeline, PracticeTargetRef roundIdentity,
        long playerCut, long actorCut, long startedUnixMs, long currentPlayerRevision,
        long currentActorRevision, long experienceCap)
    {
        if(timeline.Version!=2||timeline.PolicyId!="new-ordinary-skill-practice-round-v2"||
            roundIdentity.RoundGeneration<2||roundIdentity.CharacterId==0||roundIdentity.CharacterGeneration<1||
            playerCut<1||actorCut<1||startedUnixMs<0||experienceCap<0)
            throw new InvalidDataException("practice_skill_domain");
        var hp=Enumerable.Repeat(50,10).ToArray();
        var targetRevision=new long[10];
        long player=playerCut,actor=actorCut,time=startedUnixMs,lastBasic=0;
        HashSet<string> basicRequests=new(StringComparer.Ordinal);
        HashSet<(string,int)> slots=[];
        foreach(var hit in timeline.Impacts)
        {
            int index=hit.Target.LocalId-1;
            if(index is <0 or >=10||(hit.Target with{LocalId=roundIdentity.LocalId})!=roundIdentity||
                hit.ExpectedPlayerRevision<player||hit.ExpectedPlayerRevision>=currentPlayerRevision||
                hit.ExpectedActorRevision<actor||hit.ExpectedActorRevision>=currentActorRevision||hit.UnixMs<time||
                hit.TargetRevisionBefore<1||hit.TargetRevisionBefore<targetRevision[index]||
                hp[index]<=0||hit.HpBefore!=hp[index]||hit.HpAfter<0||hit.HpAfter>hit.HpBefore||
                (hit.BasicSource is null)==(hit.SkillSource is null))
                throw new InvalidDataException("practice_skill_impact_order");
            if(hit.BasicSource is not null)
            {
                if(hit.BasicSource.CombatRevisionBefore<1||!basicRequests.Add(hit.RequestId)||lastBasic>0&&hit.UnixMs<checked(lastBasic+700)||
                    hit.HpAfter!=Math.Max(0,hit.HpBefore-10))
                    throw new InvalidDataException("practice_skill_basic");
                lastBasic=hit.UnixMs;
            }
            else
            {
                var source=hit.SkillSource!;
                if(source.CastSequence is <1 or >32||source.CastId.Length==0||source.Slot<0||
                    source.CombatRevisionBefore<1||!slots.Add((source.CastId,source.Slot)))
                    throw new InvalidDataException("practice_skill_slot");
            }
            if(hit.ExperienceBefore<0||hit.ExperienceBefore>experienceCap||
                hit.ExperienceAfter!=(hit.HpAfter==0?Math.Min(experienceCap,checked(hit.ExperienceBefore+100)):hit.ExperienceBefore))
                throw new InvalidDataException("practice_skill_award");
            hp[index]=hit.HpAfter;
            targetRevision[index]=checked(hit.TargetRevisionBefore+1);
            player=checked(hit.ExpectedPlayerRevision+1);actor=checked(hit.ExpectedActorRevision+1);time=hit.UnixMs;
        }
        return hp;
    }

    internal static int BasicCompletionCommands(IEnumerable<int> hp)
    {
        int result=0,count=0;
        foreach(int value in hp)
        {
            if(value is <0 or >50)throw new InvalidDataException("practice_skill_hp");
            result=checked(result+(value+9)/10);count++;
        }
        if(count!=10)throw new InvalidDataException("practice_skill_targets");
        return result;
    }
}
