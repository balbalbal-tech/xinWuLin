using System.Globalization;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class OrdinaryDummyRenewalEnvelope
{
    internal static bool Shape(JsonElement state)=>!state.TryGetProperty("dummyRenewals",out var value)||value.ValueKind==JsonValueKind.Array&&value.GetArrayLength() is >0 and <=31&&value.EnumerateArray().All(x=>AdventureEnvelope.Object(x,"generation","castSequenceCut","acceptedUnixMs","actorRevisionBefore","playerRevisionBefore","combatRevisionBefore"));
    internal static bool Valid(ActiveSkillState s)
    {
        if(s.DummyRenewals is null)return !ActiveSkillEnvelope.Ordinary(s)||s.Target is null||s.Target.Generation==1;
        if(!ActiveSkillEnvelope.Ordinary(s)||s.SkillLevel!=2||s.DummyRenewals.Count is <1 or >31||s.Target is not{} t||t.Generation!=s.DummyRenewals.Count+1)return false;
        long sequence=0,time=0,actor=0,player=0,combat=0;int generation=1;
        foreach(var r in s.DummyRenewals)
        {
            if(r is null||r.Generation!=++generation||r.CastSequenceCut<=sequence||r.CastSequenceCut>=s.NextCastSequence||r.CastSequenceCut>=32||
                r.AcceptedUnixMs<time||r.AcceptedUnixMs>s.ServerTimeMs||r.ActorRevisionBefore<=actor||r.PlayerRevisionBefore<=player||r.PlayerRevisionBefore>=s.PlayerRevision||
                r.CombatRevisionBefore<=combat||r.CombatRevisionBefore>=s.Revision)return false;
            sequence=r.CastSequenceCut;time=r.AcceptedUnixMs;actor=r.ActorRevisionBefore;player=r.PlayerRevisionBefore;combat=r.CombatRevisionBefore;
        }
        return true;
    }
    internal static bool EventMatches(ActiveSkillState s,ActiveSkillEvent e,ActiveSkillTarget target)
    {
        if(e.RabbitTarget is not null||s.DummyRenewals is null)return ActiveSkillEnvelope.SameTarget(e,target);
        int dash=e.CastId.LastIndexOf('-');
        if(dash<0||!long.TryParse(e.CastId.AsSpan(dash+1),NumberStyles.None,CultureInfo.InvariantCulture,out long sequence)||sequence<1||sequence>=s.NextCastSequence||
            e.CastId!=$"{e.RootSkillId}-{s.CharacterId}-{s.Generation}-{sequence}"||e.TargetId!=target.EntityId)return false;
        int generation=1+s.DummyRenewals.Count(r=>r.CastSequenceCut<sequence);
        return e.TargetGeneration==generation;
    }
    internal static bool Follows(ActiveSkillState current,ActiveSkillState previous)
    {
        var before=previous.DummyRenewals??[];var after=current.DummyRenewals??[];
        if(after.Count<before.Count||!after.Take(before.Count).SequenceEqual(before))return false;
        if(after.Count==before.Count)return current.Target?.Generation==previous.Target?.Generation&&(current.Target is null||current.Target.Hp<=previous.Target!.Hp);
        return current.Revision>previous.Revision&&current.PlayerRevision>previous.PlayerRevision&&current.PositionRevision>previous.PositionRevision&&
            after.Skip(before.Count).All(r=>r.CombatRevisionBefore>=previous.Revision&&r.PlayerRevisionBefore>=previous.PlayerRevision&&r.AcceptedUnixMs>=previous.ServerTimeMs)&&
            current.Target is{} t&&previous.Target is{} old&&t.Generation==old.Generation+after.Count-before.Count&&t.Revision>old.Revision;
    }
}
