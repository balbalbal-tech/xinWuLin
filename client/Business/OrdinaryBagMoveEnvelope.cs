using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class OrdinaryBagMoveEnvelope
{
    internal static bool TryReply(Packet packet,out OrdinaryBagMoveReply reply)
    {
        reply=null!;
        try
        {
            if(packet.Opcode!=OrdinaryBagMoveOp.Reply)return false;
            using var doc=JsonDocument.Parse(packet.Payload);var root=doc.RootElement;
            if(!AdventureEnvelope.Object(root,"version","requestId","accepted","saved","wasReplay","outcome","code","acknowledgement","state"))return false;
            var state=root.GetProperty("state");if(state.ValueKind!=JsonValueKind.Null&&!OrdinaryStorageEnvelope.StateShape(state))return false;
            var ack=root.GetProperty("acknowledgement");
            if(ack.ValueKind!=JsonValueKind.Null&&(!AdventureEnvelope.Object(ack,"requestId","command","moveRevision")||
                !AdventureEnvelope.Object(ack.GetProperty("command"),"generation","expectedActorRevision","expectedPlayerRevision","expectedMoveRevision","sourceCell","targetCell","sourceInstance","sourceGeneration","targetInstance","targetGeneration")))return false;
            var parsed=packet.Json<OrdinaryBagMoveReply>();
            if(parsed.Version!=1||parsed.RequestId is not{Length:32}||parsed.Code is not{Length:<=256}||
                parsed.Outcome is not ("committed" or "rejected" or "unknown")||parsed.Accepted!=(parsed.Outcome=="committed")||parsed.WasReplay&&!parsed.Accepted||parsed.Accepted!=(parsed.Acknowledgement is not null)||
                parsed.State is{} s&&!OrdinaryStorageEnvelope.Valid(s))return false;
            if(parsed.Acknowledgement is{} a&&(!OrdinaryBagMoveRules.Shape(a.Command)||a.RequestId!=parsed.RequestId||a.MoveRevision!=a.Command.ExpectedMoveRevision+1))return false;
            reply=parsed;return true;
        }
        catch(Exception e)when(e is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException){return false;}
    }
}
