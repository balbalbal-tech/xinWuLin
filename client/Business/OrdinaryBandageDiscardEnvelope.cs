using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class OrdinaryBandageDiscardEnvelope
{
    internal static bool TryReply(Packet packet,out OrdinaryBandageDiscardReply reply)
    {
        reply=null!;
        try
        {
            if(packet.Opcode!=OrdinaryBandageDiscardOp.Reply)return false;
            using var doc=JsonDocument.Parse(packet.Payload);var root=doc.RootElement;
            if(!AdventureEnvelope.Object(root,"version","requestId","accepted","saved","wasReplay","outcome","code","acknowledgement","state"))return false;
            var state=root.GetProperty("state");if(state.ValueKind!=JsonValueKind.Null&&!OrdinaryStorageEnvelope.StateShape(state))return false;
            var ack=root.GetProperty("acknowledgement");
            if(ack.ValueKind!=JsonValueKind.Null&&(!AdventureEnvelope.Object(ack,"requestId","command","discardRevision")||
                !AdventureEnvelope.Object(ack.GetProperty("command"),"generation","expectedActorRevision","expectedPlayerRevision","expectedDiscardRevision","bagCell","instanceId","itemGeneration")))return false;
            var parsed=packet.Json<OrdinaryBandageDiscardReply>();
            if(parsed.Version!=1||parsed.RequestId is not{Length:32}||parsed.Code is not{Length:<=256}||
                parsed.Outcome is not ("committed" or "rejected" or "unknown")||parsed.Accepted!=(parsed.Outcome=="committed")||parsed.WasReplay&&!parsed.Accepted||parsed.Accepted!=(parsed.Acknowledgement is not null)||
                parsed.State is{} s&&!OrdinaryStorageEnvelope.Valid(s))return false;
            if(parsed.Acknowledgement is{} a&&(!OrdinaryBandageDiscardRules.Shape(a.Command)||a.RequestId!=parsed.RequestId||a.DiscardRevision!=a.Command.ExpectedDiscardRevision+1))return false;
            reply=parsed;return true;
        }
        catch(Exception e)when(e is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException){return false;}
    }
}
