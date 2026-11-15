using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class OrdinaryGasRecoveryEnvelope
{
    internal static bool Shape(JsonElement state)=>!state.TryGetProperty("gasRecoveries",out var value)||value.ValueKind==JsonValueKind.Array&&value.GetArrayLength() is >0 and <=3&&value.EnumerateArray().All(x=>AdventureEnvelope.Object(x,"castSequenceCut","acceptedUnixMs","actorRevisionBefore","playerRevisionBefore","combatRevisionBefore","gasBefore","gasAfter"));
    internal static bool Valid(ActiveSkillState s)
    {
        if(s.GasRecoveries is null)return true;
        if(!ActiveSkillEnvelope.Ordinary(s)||s.SkillLevel!=2||s.GasRecoveries.Count is <1 or >3)return false;
        long cut=0,time=0,actor=0,player=0,active=0;
        foreach(var r in s.GasRecoveries)
        {
            if(r is null||r.CastSequenceCut<=cut||r.CastSequenceCut>=32||r.CastSequenceCut>=s.NextCastSequence||
                r.AcceptedUnixMs<time||r.AcceptedUnixMs>s.ServerTimeMs||r.GasBefore!=0||r.GasAfter!=10||
                r.ActorRevisionBefore<=actor||r.PlayerRevisionBefore<=player||r.PlayerRevisionBefore>=s.PlayerRevision||
                r.CombatRevisionBefore<=active||r.CombatRevisionBefore>=s.Revision)return false;
            cut=r.CastSequenceCut;time=r.AcceptedUnixMs;actor=r.ActorRevisionBefore;player=r.PlayerRevisionBefore;active=r.CombatRevisionBefore;
        }
        return true;
    }
    internal static bool Follows(ActiveSkillState current,ActiveSkillState previous)
    {
        if(!OrdinaryEarlyGasCreditEnvelope.Follows(current,previous))return false;
        var before=previous.GasRecoveries??[];var after=current.GasRecoveries??[];
        if(after.Count<before.Count||!after.Take(before.Count).SequenceEqual(before))return false;
        if(after.Skip(before.Count).Any(r=>r.CombatRevisionBefore<previous.Revision||r.PlayerRevisionBefore<previous.PlayerRevision||r.AcceptedUnixMs<previous.ServerTimeMs))return false;
        if(after.Count>before.Count&&(current.Revision<=previous.Revision||current.PlayerRevision<=previous.PlayerRevision||current.PositionRevision<=previous.PositionRevision))return false;
        if(!ActiveSkillEnvelope.Ordinary(current)||!ActiveSkillEnvelope.Ordinary(previous))return after.Count==0;
        // Ordinary training owns a fixed cost of one per accepted cast. Both independently authenticated finite credit families are composed here.
        long casts=current.NextCastSequence-previous.NextCastSequence;
        return casts>=0&&current.Gas==previous.Gas+10*(after.Count-before.Count)+10*(current.EarlyGasRecovery is not null&&previous.EarlyGasRecovery is null?1:0)-casts;
    }
}
