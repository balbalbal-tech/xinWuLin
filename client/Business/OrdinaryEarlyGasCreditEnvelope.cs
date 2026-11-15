using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class OrdinaryEarlyGasCreditEnvelope
{
    internal static bool CommandShape(JsonElement c)=>AdventureEnvelope.Object(c,"generation","movementSession","positionRevision","expectedActorRevision","expectedPlayerRevision","expectedCombatRevision","castSequenceCut","targetId","targetGeneration","targetRevision");
    internal static bool Shape(JsonElement state)=>!state.TryGetProperty("earlyGasRecovery",out var v)||
        AdventureEnvelope.Object(v,"command","acceptedUnixMs","gasBefore","gasAfter")&&CommandShape(v.GetProperty("command"));
    internal static bool CommandValid(OrdinaryEarlyGasCommand? c)=>c is not null&&c.Generation>0&&
        !string.IsNullOrEmpty(c.MovementSession)&&c.MovementSession.Length<=64&&!c.MovementSession.Any(char.IsControl)&&
        c.PositionRevision==c.ExpectedPlayerRevision&&c.ExpectedPlayerRevision>0&&c.ExpectedActorRevision>0&&c.ExpectedCombatRevision>0&&
        c.CastSequenceCut is >0 and <32&&c.TargetId is >0 and <=uint.MaxValue&&c.TargetGeneration>0&&c.TargetRevision>0;
    internal static bool Valid(ActiveSkillState s)
    {
        if(s.EarlyGasRecovery is not {} r)return true;
        var c=r.Command;
        return ActiveSkillEnvelope.Ordinary(s)&&s.Enabled&&s.SkillLevel is >=1 and <=7&&CommandValid(c)&&c.Generation==s.Generation&&
            c.ExpectedPlayerRevision<s.PlayerRevision&&c.ExpectedCombatRevision<s.Revision&&c.CastSequenceCut<s.NextCastSequence&&
            r.AcceptedUnixMs>0&&r.AcceptedUnixMs<=s.ServerTimeMs&&r.GasBefore==0&&r.GasAfter==10;
    }
    internal static bool Follows(ActiveSkillState current,ActiveSkillState previous)
    {
        if(!Valid(current))return false;
        if(previous.EarlyGasRecovery is {} before)return current.EarlyGasRecovery==before;
        if(current.EarlyGasRecovery is not {} after)return true;
        return after.Command.ExpectedCombatRevision>=previous.Revision&&after.Command.ExpectedPlayerRevision>=previous.PlayerRevision&&
            after.AcceptedUnixMs>=previous.ServerTimeMs&&current.Revision>previous.Revision&&current.PlayerRevision>previous.PlayerRevision&&
            current.PositionRevision>previous.PositionRevision;
    }
}
