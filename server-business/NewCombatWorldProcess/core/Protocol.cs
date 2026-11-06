using System.Text.Json;
using System.Text.Json.Serialization;
using XinWuLin.NewCombatWorldAggregate;
using XinWuLin.NewCombatWorldJournal;

namespace XinWuLin.NewCombatWorldProcess;
public enum WorldAction { Read=1,Attack=2,Left=3,Right=4,Forward=5,Back=6,Respawn=7 }
public sealed record WorldRequest(string Protocol,Guid RequestId,WorldAction Action,Guid WorldId,uint MapId,long MapEpoch,Guid TargetId,
    long WorldRevision,long OwnerCombatRevision,long OwnerMovementRevision,long TargetGeneration,long TargetCombatRevision,long TargetPoseRevision);
public enum WorldReplyKind { Snapshot,Committed,Replay,VerifiedRejected,Unavailable,Pending }
public sealed record WorldReply(string Protocol,Guid RequestId,WorldReplyKind Kind,string Code,WorldSnapshot? Current,WorldCommitReceipt? Receipt);
public static class WorldWire
{
    public const string Protocol="NEW-world-local-pipe-v1";
    public const int MaximumRequestBytes=4096,MaximumReplyBytes=65536;
    private static readonly JsonSerializerOptions Options=new(){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=32};
    public static byte[] Encode<T>(T value)=>JsonSerializer.SerializeToUtf8Bytes(value,Options);
    public static T Decode<T>(byte[] bytes,int maximum)where T:class
    {
        if(bytes.Length<1||bytes.Length>maximum)throw new JsonException("wire_size");
        using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=32});
        void Unique(JsonElement e)
        {if(e.ValueKind==JsonValueKind.Object){var keys=new HashSet<string>(StringComparer.Ordinal);foreach(var p in e.EnumerateObject()){if(!keys.Add(p.Name))throw new JsonException("duplicate_key");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var c in e.EnumerateArray())Unique(c);}
        Unique(doc.RootElement);T value=JsonSerializer.Deserialize<T>(bytes,Options)??throw new JsonException("null_wire");
        if(!Encode(value).AsSpan().SequenceEqual(bytes))throw new JsonException("noncanonical_wire");return value;
    }
    public static WorldRequest Request(WorldSnapshot s,WorldAction action,Guid? id=null)=>new(Protocol,id??Guid.NewGuid(),action,s.WorldId,s.MapId,s.MapEpoch,s.Target.Id,
        s.Revision,s.Owner.CombatRevision,s.OwnerMovementRevision,s.TargetGeneration,s.Target.CombatRevision,s.TargetPoseRevision);
}
