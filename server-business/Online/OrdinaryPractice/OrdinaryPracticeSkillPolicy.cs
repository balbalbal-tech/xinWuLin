using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryPractice;

// NEW life identity and HP access. This does not authorize a cast by itself.
internal static class OrdinaryPracticeSkillPolicy
{
    internal static PracticeTargetRef Reference(StoredAdventurePlayer player,StoredPracticeRound round,int localId)
    {
        if(round.SkillTimeline is null||round.Generation<2||localId is <1 or >10)
            throw new InvalidDataException("practice_skill_reference_domain");
        return new(player.CharacterId,player.CharacterGeneration,player.PolicySha256,
            round.Generation,round.RequestSha256,localId);
    }

    internal static StoredPracticeRound Resolve(StoredAdventurePlayer player,PracticeTargetRef reference)
    {
        var round=player.OrdinaryPractice?.Rounds.SingleOrDefault(r=>r.Generation==reference.RoundGeneration);
        if(round is null||round.SkillTimeline is null||reference!=Reference(player,round,reference.LocalId))
            throw new InvalidDataException("practice_skill_reference_stale");
        return round;
    }

    // Historical lookup deliberately uses the frozen reference, not Last(). A
    // caller asking for current admission must separately require Last()==round.
    internal static int HpBefore(StoredAdventurePlayer player,PracticeTargetRef reference,long playerRevision)
    {
        var round=Resolve(player,reference);
        if(playerRevision<=round.ExpectedPlayerRevision)
            throw new InvalidDataException("practice_skill_before_birth");
        int hp=50;
        foreach(var impact in round.SkillTimeline!.Impacts)
        {
            if(impact.ExpectedPlayerRevision>=playerRevision)break;
            if(impact.Target==reference)hp=impact.HpAfter;
        }
        return hp;
    }

    internal static int[] CurrentHealth(StoredPracticeRound round)
    {
        if(round.SkillTimeline is null)throw new InvalidDataException("practice_skill_missing_timeline");
        var hp=Enumerable.Repeat(50,10).ToArray();
        foreach(var hit in round.SkillTimeline.Impacts)
        {
            if(hit.Target.RoundGeneration!=round.Generation||hit.Target.LocalId is <1 or >10)
                throw new InvalidDataException("practice_skill_health_identity");
            hp[hit.Target.LocalId-1]=hit.HpAfter;
        }
        return hp;
    }
}
