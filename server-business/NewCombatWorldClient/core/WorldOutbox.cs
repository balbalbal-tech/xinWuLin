using System.Security.Cryptography;
using XinWuLin.NewCombatWorldAggregate;
using XinWuLin.NewCombatWorldProcess;
using XinWuLin.NewCombatProfile;

namespace XinWuLin.NewCombatWorldClient;

// One serialized local client, one explicit world. Never opens an arena or actual-game outbox.
public sealed class WorldOutbox:IDisposable
{
    public const string Prefix="new-world-client-outbox-v1-";
    public const int MaximumRequests=1024,MaximumBytes=65536,MaximumPending=32;
    private readonly object gate=new();private readonly string root,headerHash;private readonly FileStream lease;
    private int completed,stages;private string previous;private bool disposed;private HashSet<Guid> known=new();
    private WorldRequest? pending;private WorldSnapshot? observed;private WorldReply? lastReply;
    public ClientWorldBinding Binding{get;}
    public string RootPath=>root;
    public WorldRequest? Pending{get{lock(gate)return pending;}}
    public WorldSnapshot? PendingObservation{get{lock(gate)return observed;}}
    public WorldReply? LastReply{get{lock(gate)return lastReply;}}
    private sealed record Header(int Version,string Format,string Parent,ClientWorldBinding Binding);
    private sealed record Intent(int Sequence,string PreviousAckHash,WorldSnapshot Observed,WorldRequest Request);
    private sealed record IntentEnvelope(string Hash,Intent Payload);
    private sealed record Ack(int Sequence,string RequestFileHash,WorldReply Reply);
    private sealed record AckEnvelope(string Hash,Ack Payload);
    private WorldOutbox(string path,FileStream held,string hash,ClientWorldBinding binding){root=path;lease=held;headerHash=hash;previous=hash;Binding=binding;}
    private static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    private static void DirectoryAttributes(string path)
    {for(DirectoryInfo? d=new(path);d is not null;d=d.Parent){var a=File.GetAttributes(d.FullName);if((a&FileAttributes.Directory)==0||(a&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("outbox_directory_attributes");}}
    private static void FileAttributesCheck(string path)
    {if((File.GetAttributes(path)&(FileAttributes.Directory|FileAttributes.ReparsePoint))!=0)throw new InvalidDataException("outbox_file_attributes");}
    private static byte[] ReadBounded(string path)
    {
        FileAttributesCheck(path);using var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);if(f.Length<1||f.Length>MaximumBytes)throw new InvalidDataException("outbox_size");
        byte[] b=new byte[(int)f.Length];f.ReadExactly(b);if(f.ReadByte()!=-1||f.Length!=b.Length)throw new InvalidDataException("outbox_file_changed");return b;
    }
    private static void Publish(string root,string name,byte[] bytes)
    {
        if(bytes.Length>MaximumBytes)throw new InvalidDataException("outbox_write_size");string stage=Path.Combine(root,".pending-"+Guid.NewGuid().ToString("N")+".json");
        using(var f=new FileStream(stage,FileMode.CreateNew,FileAccess.Write,FileShare.None,4096,FileOptions.WriteThrough)){f.Write(bytes);f.Flush(true);}
        string final=Path.Combine(root,name);File.Move(stage,final,false);if(!ReadBounded(final).AsSpan().SequenceEqual(bytes))throw new InvalidDataException("outbox_publish_unknown");
    }
    public static WorldOutbox OpenOrCreate(string ownedParent,WorldSnapshot verifiedLocalSnapshot)
    {
        ArgumentNullException.ThrowIfNull(verifiedLocalSnapshot);var binding=ClientWorldBinding.From(verifiedLocalSnapshot);
        if(binding.Policy!=SyntheticWorld.PolicyId||binding.Profile!=NewTestProfile.PolicyId||binding.WorldId==Guid.Empty||binding.MapId==0||binding.MapEpoch<1||binding.OwnerId==Guid.Empty||binding.TargetId==Guid.Empty||binding.OwnerId==binding.TargetId||binding.OwnerLevel is <1 or >20||binding.TargetLevel is <1 or >20)
            throw new ArgumentException("explicit_NEW_world_binding_required");
        string parent=Path.TrimEndingDirectorySeparator(Path.GetFullPath(ownedParent));DirectoryAttributes(parent);string root=Path.Combine(parent,Prefix+binding.WorldId.ToString("N"));
        if(!Path.Exists(root))
        {
            using var claim=new FileStream(Path.Combine(parent,".world-client-create-"+binding.WorldId.ToString("N")+".lock"),FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None);
            if(Path.Exists(root))throw new InvalidDataException("outbox_create_race");Directory.CreateDirectory(root);DirectoryAttributes(root);
            if(Directory.EnumerateFileSystemEntries(root).Any())throw new InvalidDataException("new_outbox_not_empty");
            using(var writer=new FileStream(Path.Combine(root,"writer.lock"),FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None))writer.Flush(true);
            Publish(root,"manifest.json",WorldWire.Encode(new Header(1,Prefix,parent,binding)));
        }
        DirectoryAttributes(root);string lockFile=Path.Combine(root,"writer.lock");FileAttributesCheck(lockFile);if(new FileInfo(lockFile).Length!=0)throw new InvalidDataException("outbox_lock_shape");
        var held=new FileStream(lockFile,FileMode.Open,FileAccess.ReadWrite,FileShare.None);
        try
        {
            byte[] raw=ReadBounded(Path.Combine(root,"manifest.json"));var h=WorldWire.Decode<Header>(raw,MaximumBytes);
            if(h.Version!=1||h.Format!=Prefix||h.Parent!=parent||h.Binding!=binding)throw new InvalidDataException("outbox_binding_mismatch");
            var result=new WorldOutbox(root,held,Hash(raw),binding);result.RecoverCore();return result;
        }
        catch{held.Dispose();throw;}
    }
    public void Recover(){lock(gate)RecoverCore();}
    private void RecoverCore()
    {
        ObjectDisposedException.ThrowIf(disposed,this);DirectoryAttributes(root);if(Hash(ReadBounded(Path.Combine(root,"manifest.json")))!=headerHash)throw new InvalidDataException("outbox_manifest_changed");
        var requests=new SortedDictionary<int,string>();var acks=new Dictionary<int,string>();int count=0,staging=0;
        foreach(string f in Directory.EnumerateFileSystemEntries(root))
        {
            if(++count>MaximumRequests*2+MaximumPending+2)throw new InvalidDataException("outbox_entry_limit");FileAttributesCheck(f);string n=Path.GetFileName(f);if(n is "writer.lock" or "manifest.json")continue;
            if(n.Length==46&&n.StartsWith(".pending-",StringComparison.Ordinal)&&n.EndsWith(".json",StringComparison.Ordinal)&&Guid.TryParseExact(n.Substring(9,32),"N",out _))
            {if(++staging>MaximumPending||new FileInfo(f).Length>MaximumBytes)throw new InvalidDataException("outbox_pending_limit");continue;}
            bool request=n.EndsWith(".request.json",StringComparison.Ordinal),ack=n.EndsWith(".reply.json",StringComparison.Ordinal);
            if((!request&&!ack)||n.Length!=(request?19:17)||!n.AsSpan(0,6).ToString().All(c=>c is >= '0' and <= '9')||!int.TryParse(n.AsSpan(0,6),out int sequence)||sequence<1||sequence>MaximumRequests)throw new InvalidDataException("outbox_entry_shape");
            if(request)requests.Add(sequence,f);else acks.Add(sequence,f);
        }
        int next=1;string prior=headerHash;WorldRequest? pendingRequest=null;WorldSnapshot? pendingObserved=null;WorldReply? reply=null;var ids=new HashSet<Guid>();
        foreach(var entry in requests)
        {
            if(entry.Key!=next||pendingRequest is not null)throw new InvalidDataException("outbox_gap_or_pending_prefix");byte[] bytes=ReadBounded(entry.Value);var envelope=WorldWire.Decode<IntentEnvelope>(bytes,MaximumBytes);
            if(envelope.Payload is not { } intent||envelope.Hash!=Hash(WorldWire.Encode(intent))||intent.Sequence!=next||intent.PreviousAckHash!=prior||intent.Observed is null||intent.Request is null||
                !ClientCorrelation.IntentValid(Binding,intent.Observed,intent.Request)||!ids.Add(intent.Request.RequestId))throw new InvalidDataException("outbox_invalid_request");
            if(!acks.Remove(next,out string? ackFile)){pendingRequest=intent.Request;pendingObserved=intent.Observed;continue;}
            byte[] ackBytes=ReadBounded(ackFile);var a=WorldWire.Decode<AckEnvelope>(ackBytes,MaximumBytes);
            if(a.Payload is not { } ack||a.Hash!=Hash(WorldWire.Encode(ack))||ack.Sequence!=next||ack.RequestFileHash!=Hash(bytes)||ack.Reply is null||
                !ClientCorrelation.ReplyMatches(Binding,intent.Observed,intent.Request,ack.Reply))throw new InvalidDataException("outbox_invalid_ack");
            prior=Hash(ackBytes);reply=ack.Reply;next++;
        }
        if(acks.Count!=0)throw new InvalidDataException("outbox_ack_without_request");
        completed=next-1;previous=prior;pending=pendingRequest;observed=pendingObserved;lastReply=reply;known=ids;stages=staging;
    }
    public void Prepare(WorldSnapshot snapshot,WorldRequest request)
    {
        lock(gate)
        {
            RecoverCore();if(pending is not null)throw new InvalidOperationException("unresolved_world_intent");
            if(completed==MaximumRequests||stages==MaximumPending||!ClientCorrelation.IntentValid(Binding,snapshot,request)||known.Contains(request.RequestId))throw new InvalidOperationException("outbox_prepare_refused");
            var payload=new Intent(completed+1,previous,snapshot,request);Publish(root,(completed+1).ToString("D6")+".request.json",WorldWire.Encode(new IntentEnvelope(Hash(WorldWire.Encode(payload)),payload)));
            RecoverCore();if(pending!=request||observed!=snapshot)throw new InvalidDataException("outbox_prepare_outcome_unknown");
        }
    }
    public void Acknowledge(WorldReply reply)
    {
        lock(gate)
        {
            RecoverCore();if(pending is null||observed is null||stages==MaximumPending||!ClientCorrelation.ReplyMatches(Binding,observed,pending,reply))throw new InvalidOperationException("outbox_ack_refused");
            int n=completed+1;byte[] bytes=ReadBounded(Path.Combine(root,n.ToString("D6")+".request.json"));var payload=new Ack(n,Hash(bytes),reply);
            Publish(root,n.ToString("D6")+".reply.json",WorldWire.Encode(new AckEnvelope(Hash(WorldWire.Encode(payload)),payload)));RecoverCore();if(pending is not null)throw new InvalidDataException("outbox_ack_outcome_unknown");
        }
    }
    public void Dispose(){lock(gate){if(disposed)return;disposed=true;lease.Dispose();}}
}
