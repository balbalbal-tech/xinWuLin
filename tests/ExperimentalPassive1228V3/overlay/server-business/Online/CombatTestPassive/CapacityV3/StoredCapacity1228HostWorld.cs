using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;

internal sealed class StoredCapacity1228HostWorld
{
    [JsonRequired] public int SchemaVersion{get;set;}=3;
    [JsonRequired] public string PolicyId{get;set;}=CapacityMeasuredTicket.StoragePolicy;
    [JsonRequired] public string WorldId{get;set;}="";
    [JsonRequired] public long CreatedUnixMs{get;set;}
    [JsonRequired] public long CommitRevision{get;set;}=1;
    [JsonRequired] public long AcceptedFrame{get;set;}
    [JsonRequired] public Dictionary<uint,StoredCapacity1228HostOwner> Owners{get;set;}=[];
}
internal sealed class StoredCapacity1228HostOwner
{
    [JsonRequired] public uint CharacterId{get;set;}
    [JsonRequired] public int Generation{get;set;}
    [JsonRequired] public CapacitySegment Source{get;set;}=null!;
    [JsonRequired] public CapacitySegment Window{get;set;}=null!;
    [JsonRequired] public CapacitySegment Journal{get;set;}=null!;
}
// The complete pre-commit Saved snapshot and the owner-local frame are distinct
// anchors. Historical whole hashes are REFERENCES if the old buffer is absent.
// Raw payload uses the original FrameCodec bound, not a new 16 KiB restriction.
internal sealed record Capacity1228CloseInput(int SchemaVersion,string SavedWholeSha256,long SavedGlobalCommit,
    long SavedOwnerFrame,long TriggerFrontier,string BoundaryKind,int? SavedEpoch,int? AcceptedCoreFrame,
    ushort? TriggerOpcode,string? TriggerPayloadBase64,string? RejectedCandidateSha256=null,long? RejectedCandidateBytes=null);
internal static class StoredCapacity1228HostModel
{
    internal const int MaximumWirePayload=65531;
    internal static (StoredPassive1228HostSourceLedger Ledger,Capacity1228CloseInput? Input) ReadSource(JsonElement prefix)
    {
        Capacity1228ByteBudget.Unique(prefix);Capacity1228Continuation.Need(prefix.ValueKind==JsonValueKind.Object,"host_source_object");
        using var memory=new MemoryStream();Capacity1228CloseInput? input=null;
        using(var writer=new Utf8JsonWriter(memory))
        {
            writer.WriteStartObject();
            foreach(var p in prefix.EnumerateObject())
                if(p.Name=="CloseInput")
                {
                    Capacity1228Continuation.Need(p.Value.ValueKind!=JsonValueKind.Null,"close_input_null");
                    input=Capacity1228ByteBudget.ReadExact<Capacity1228CloseInput>(
                        Passive1228StoredWorld.CompactRawTokens(p.Value),Capacity1228ByteBudget.SourceLimit);
                }
                else p.WriteTo(writer);
            writer.WriteEndObject();
        }
        var ledger=Passive1228HostSourceLedger.ReadBounded(memory.ToArray());
        if(input is not null)ValidateCloseInput(input,ledger);
        return(ledger,input);
    }
    internal static JsonElement EncodeSource(StoredPassive1228HostSourceLedger ledger,Capacity1228CloseInput? input)
    {
        var exact=Passive1228HostSourceLedger.ReadBounded(Passive1228HostSourceLedger.Encode(ledger));
        if(input is not null)ValidateCloseInput(input,exact);
        using var original=JsonDocument.Parse(Passive1228HostSourceLedger.Encode(exact));
        using var memory=new MemoryStream();
        using(var writer=new Utf8JsonWriter(memory))
        {
            writer.WriteStartObject();foreach(var p in original.RootElement.EnumerateObject())p.WriteTo(writer);
            if(input is not null){writer.WritePropertyName("CloseInput");JsonSerializer.Serialize(writer,input,Capacity1228ByteBudget.Compact);}
            writer.WriteEndObject();
        }
        using var document=JsonDocument.Parse(memory.ToArray());return document.RootElement.Clone();
    }
    internal static void ValidateCloseInput(Capacity1228CloseInput input,StoredPassive1228HostSourceLedger source)
    {
        var last=source.Records.LastOrDefault();long frame=last?.AcceptedFrame??source.InitialAcceptedFrame;
        long commit=last?.CommitRevision??source.InitialCommitRevision;
        Capacity1228Continuation.Need(input.SchemaVersion==1&&Capacity1228Continuation.Hex(input.SavedWholeSha256,64)&&
            input.SavedGlobalCommit>=commit&&input.SavedGlobalCommit<long.MaxValue-2&&input.SavedOwnerFrame==frame&&
            input.TriggerFrontier>=frame&&input.TriggerFrontier<int.MaxValue-180,"close_input_saved_anchor");
        Capacity1228Continuation.Need(input.RejectedCandidateSha256 is null?input.RejectedCandidateBytes is null:
            Capacity1228Continuation.Hex(input.RejectedCandidateSha256,64)&&input.RejectedCandidateBytes is >0 and <=8*1024*1024,"close_input_candidate_reference");
        if(input.BoundaryKind=="accepted-clock")
            Capacity1228Continuation.Need(input.SavedEpoch is int epoch&&epoch>=0&&input.AcceptedCoreFrame is int core&&core>=0&&
                checked((long)epoch+core)==input.TriggerFrontier&&input.TriggerOpcode is null&&input.TriggerPayloadBase64 is null,"close_input_clock");
        else
        {
            Capacity1228Continuation.Need(input.BoundaryKind=="accepted-request"&&input.SavedEpoch is null&&input.AcceptedCoreFrame is null&&
                input.TriggerOpcode is 2011 or 2012 or 2702 or 2731&&input.TriggerPayloadBase64 is not null,"close_input_request");
            var bytes=Convert.FromBase64String(input.TriggerPayloadBase64);
            Capacity1228Continuation.Need(bytes.Length is >0 and <=MaximumWirePayload&&Convert.ToBase64String(bytes)==input.TriggerPayloadBase64,"close_input_request_budget");
            // Actual protocol decode/identity is performed by SourceCapture and by
            // the cold independent provider, using WireJson's original semantics.
        }
    }
    internal static Passive1228HostCanonical Last(StoredPassive1228HostSourceLedger source)=>source.Records.LastOrDefault()?.After??source.Initial;
}
