namespace Jianxia2.BusinessHost.OrdinaryPractice;

// Pure finite life/revision/time replay. Whole-owner identity, command hashes,
// navigation and the other XP producers are additionally checked by the policy.
internal static class OrdinaryPracticeRoundRules
{
    internal static int[] Replay(IReadOnlyList<StoredPracticeRound> rounds,long playerCut,long actorCut,long createdUnixMs,long maximumPlayerRevision,long maximumActorRevision)
    {
        if(rounds.Count is <1 or >OrdinaryPracticeContract.MaxRounds||playerCut<1||actorCut<1||createdUnixMs<0)
            throw new InvalidDataException("ordinary_practice_round_domain");
        long player=playerCut,actor=actorCut,time=createdUnixMs,lastHit=0,completed=0;int generation=1;int[] hp=[];
        HashSet<string> requests=new(StringComparer.Ordinal);
        foreach(var round in rounds)
        {
            if(round is null||round.Generation!=++generation||round.ExpectedPlayerRevision<player||round.ExpectedActorRevision<actor||
                round.ExpectedPlayerRevision>=maximumPlayerRevision||round.ExpectedActorRevision>=maximumActorRevision||
                round.StartedUnixMs<time||generation>2&&(completed==0||round.StartedUnixMs<checked(completed+OrdinaryPracticeContract.RoundWaitMs))||
                round.Hits is null||round.Hits.Count>OrdinaryPracticeContract.HitsPerRound||!requests.Add(round.RequestId))
                throw new InvalidDataException("ordinary_practice_round_order");
            player=checked(round.ExpectedPlayerRevision+1);actor=checked(round.ExpectedActorRevision+1);time=round.StartedUnixMs;
            hp=Enumerable.Repeat(OrdinaryPracticeContract.Hp,OrdinaryPracticeContract.Targets).ToArray();
            foreach(var hit in round.Hits)
            {
                if(hit is null||hit.Generation!=generation||hit.LocalId is <1 or >OrdinaryPracticeContract.Targets||
                    hit.ExpectedPlayerRevision<player||hit.ExpectedActorRevision<actor||hit.ExpectedPlayerRevision>=maximumPlayerRevision||hit.ExpectedActorRevision>=maximumActorRevision||
                    hit.UnixMs<time||lastHit>0&&hit.UnixMs<checked(lastHit+OrdinaryPracticeContract.CooldownMs)||
                    hp[hit.LocalId-1]<=0||hit.HpBefore!=hp[hit.LocalId-1]||hit.HpAfter!=hit.HpBefore-OrdinaryPracticeContract.Damage||!requests.Add(hit.RequestId))
                    throw new InvalidDataException("ordinary_practice_hit_order");
                hp[hit.LocalId-1]=hit.HpAfter;player=checked(hit.ExpectedPlayerRevision+1);actor=checked(hit.ExpectedActorRevision+1);time=lastHit=hit.UnixMs;
            }
            completed=hp.All(x=>x==0)?time:0;
            if(round.CompletedUnixMs!=completed)throw new InvalidDataException("ordinary_practice_completion");
        }
        return hp;
    }
}
