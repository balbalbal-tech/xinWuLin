using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinWuLin.NewCombatArena;
using XinWuLin.NewCombatJournal;

namespace XinWuLin.NewCombatProcess;

public enum Operation { Create, Open, Read, Attack }
public enum ReplyKind { Rejected, Unavailable, Unknown, Created, Opened, Read, Committed, Replay }
public sealed record Request(int Version,Guid RequestId,Operation Operation,Guid ScenarioId,
    int FirstLevel=0,int SecondLevel=0,uint InitialSeed=0,int AttackerSlot=0,
    long ExpectedArenaRevision=0,long ExpectedAttackerRevision=0,long ExpectedTargetRevision=0);
public sealed record Reply(int Version,Guid RequestId,Operation Operation,Guid ScenarioId,ReplyKind Kind,string Code,
    JournalDefinition? Definition=null,ArenaSnapshot? Snapshot=null,AttackReceipt? Receipt=null)
{
    public bool Terminal => Kind is not (ReplyKind.Unavailable or ReplyKind.Unknown);
}

public static class Protocol
{
    public const int Version=1,MaximumRequestBytes=4096,MaximumReplyBytes=32768;
    private static readonly UTF8Encoding Utf8=new(false,true);
    private static readonly JsonSerializerOptions Options=new(){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,
        NumberHandling=JsonNumberHandling.Strict,PropertyNameCaseInsensitive=false,MaxDepth=32};
    public static byte[] Encode<T>(T value)=>JsonSerializer.SerializeToUtf8Bytes(value,Options);
    public static T Decode<T>(byte[] bytes,int maximum) where T:class
    {
        if(bytes.Length<1||bytes.Length>maximum)throw new InvalidDataException("protocol_size");
        _=Utf8.GetString(bytes);
        using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=32});
        void Unique(JsonElement x)
        {
            if(x.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.Ordinal);foreach(var p in x.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("duplicate_property");Unique(p.Value);}}
            else if(x.ValueKind==JsonValueKind.Array)foreach(var y in x.EnumerateArray())Unique(y);
        }
        Unique(doc.RootElement);
        T value=JsonSerializer.Deserialize<T>(bytes,Options)??throw new InvalidDataException("null_record");
        if(!Encode(value).AsSpan().SequenceEqual(bytes))throw new InvalidDataException("noncanonical_record");
        return value;
    }
    public static async Task<byte[]?> ReadLine(Stream input,int maximum,CancellationToken cancellation=default)
    {
        byte[] bytes=new byte[maximum+1],one=new byte[1];int count=0;
        while(true)
        {
            int n=await input.ReadAsync(one,cancellation);
            if(n==0){if(count==0)return null;throw new InvalidDataException("truncated_line");}
            if(one[0]==10)return bytes.AsSpan(0,count).ToArray();
            if(count==maximum)throw new InvalidDataException("oversized_line");
            bytes[count++]=one[0];
        }
    }
    public static async Task WriteLine<T>(Stream output,T value,int maximum,CancellationToken cancellation=default)
    {
        byte[] bytes=Encode(value);if(bytes.Length>maximum)throw new InvalidDataException("oversized_output");
        await output.WriteAsync(bytes,cancellation);await output.WriteAsync(new byte[]{10},cancellation);await output.FlushAsync(cancellation);
    }
    public static bool ShapeValid(Request r)
    {
        if(r is null||r.Version!=Version||r.RequestId==Guid.Empty||r.ScenarioId==Guid.Empty||!Enum.IsDefined(r.Operation))return false;
        if(r.Operation==Operation.Create)return r.RequestId==r.ScenarioId&&r.FirstLevel is >=1 and <=20&&r.SecondLevel is >=1 and <=20&&
            r.AttackerSlot==0&&r.ExpectedArenaRevision==0&&r.ExpectedAttackerRevision==0&&r.ExpectedTargetRevision==0;
        if(r.FirstLevel!=0||r.SecondLevel!=0||r.InitialSeed!=0)return false;
        if(r.Operation==Operation.Attack)return r.AttackerSlot is 0 or 1&&r.ExpectedArenaRevision>=0&&r.ExpectedAttackerRevision>=0&&r.ExpectedTargetRevision>=0;
        return r.AttackerSlot==0&&r.ExpectedArenaRevision==0&&r.ExpectedAttackerRevision==0&&r.ExpectedTargetRevision==0;
    }
    public static bool ReplyMatches(Request request,Reply reply)
    {
        if(request is null||reply is null||reply.Version!=Version||reply.RequestId!=request.RequestId||reply.Operation!=request.Operation||
            reply.ScenarioId!=request.ScenarioId||!Enum.IsDefined(reply.Kind)||reply.Code is not {Length:>0 and <=160})return false;
        bool success=reply.Kind is ReplyKind.Created or ReplyKind.Opened or ReplyKind.Read or ReplyKind.Committed or ReplyKind.Replay;
        if(reply.Kind==ReplyKind.Created&&request.Operation!=Operation.Create||reply.Kind==ReplyKind.Opened&&request.Operation!=Operation.Open||
            reply.Kind==ReplyKind.Read&&request.Operation!=Operation.Read||reply.Kind==ReplyKind.Committed&&request.Operation!=Operation.Attack||
            reply.Kind==ReplyKind.Replay&&request.Operation is not (Operation.Create or Operation.Attack))return false;
        if(success&&(reply.Definition is null||reply.Snapshot is null))return false;
        if(reply.Definition is { } d&&d.ScenarioId!=request.ScenarioId)return false;
        if(reply.Snapshot is { } s&&(s.ScenarioId!=request.ScenarioId||s.Actors.IsDefault||s.Actors.Length!=2||s.Revision<0||
            s.Actors.Any(a=>a is null||a.CurrentHp<0||a.MaximumHp<1||a.CurrentHp>a.MaximumHp||a.Revision<0)))return false;
        if(success&&request.Operation==Operation.Attack&&reply.Receipt is null)return false;
        if(reply.Receipt is { } r&&(request.Operation!=Operation.Attack||r.Command is null||r.Arithmetic is null||
            r.Command.CommandId!=request.RequestId||r.Command.ScenarioId!=request.ScenarioId||r.Command.ExpectedArenaRevision!=request.ExpectedArenaRevision||
            r.Command.ExpectedAttackerRevision!=request.ExpectedAttackerRevision||r.Command.ExpectedTargetRevision!=request.ExpectedTargetRevision))return false;
        return true;
    }
}
