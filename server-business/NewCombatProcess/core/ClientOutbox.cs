using System.Security.Cryptography;

namespace XinWuLin.NewCombatProcess;

/// <summary>Append-only NEW intent/ack journal for one trusted local client. No cleanup or old-data import.</summary>
public sealed class ClientOutbox : IDisposable
{
    public const string DirectoryName="new-combat-client-outbox-v1";
    public const int MaximumRequests=1024,MaximumFileBytes=40000;
    private readonly string root;
    private readonly FileStream lease;
    private readonly string manifestHash;
    private int completed;
    private int stagingCount;
    private string previous;
    private HashSet<Guid> knownIds=new();
    private bool disposed;
    public Request? Pending { get; private set; }
    public Reply? LastReply { get; private set; }
    public string RootPath=>root;
    private sealed record Header(int Version,string Format,string Parent);
    private sealed record Intent(int Sequence,string PreviousAckHash,Request Request);
    private sealed record IntentEnvelope(string Hash,Intent Payload);
    private sealed record Ack(int Sequence,string RequestFileHash,Reply Reply);
    private sealed record AckEnvelope(string Hash,Ack Payload);
    private ClientOutbox(string path,FileStream locked,string hash){root=path;lease=locked;manifestHash=hash;previous=hash;}
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static void DirectoryPlain(string path)
    {for(DirectoryInfo? d=new(path);d is not null;d=d.Parent){var a=File.GetAttributes(d.FullName);if((a&FileAttributes.Directory)==0||(a&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("outbox_directory_attributes");}}
    private static void FilePlain(string path)
    {if((File.GetAttributes(path)&(FileAttributes.Directory|FileAttributes.ReparsePoint))!=0)throw new InvalidDataException("outbox_file_attributes");}
    private static byte[] ReadBounded(string path)
    {
        FilePlain(path);using var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        if(f.Length is <1 or >MaximumFileBytes)throw new InvalidDataException("outbox_file_size");
        byte[] bytes=new byte[(int)f.Length];f.ReadExactly(bytes);if(f.ReadByte()!=-1||f.Length!=bytes.Length)throw new InvalidDataException("outbox_changed");return bytes;
    }
    private static void Publish(string root,string filename,byte[] bytes)
    {
        if(bytes.Length>MaximumFileBytes)throw new InvalidDataException("outbox_write_size");
        string pending=Path.Combine(root,".pending-"+Guid.NewGuid().ToString("N")+".json");
        using(var f=new FileStream(pending,FileMode.CreateNew,FileAccess.Write,FileShare.None,4096,FileOptions.WriteThrough)){f.Write(bytes);f.Flush(true);}
        string final=Path.Combine(root,filename);File.Move(pending,final,false);
        if(!ReadBounded(final).AsSpan().SequenceEqual(bytes))throw new InvalidDataException("outbox_readback_mismatch");
    }
    public static ClientOutbox OpenOrCreate(string existingOwnedParent)
    {
        string parent=Path.TrimEndingDirectorySeparator(Path.GetFullPath(existingOwnedParent));DirectoryPlain(parent);
        string root=Path.Combine(parent,DirectoryName);
        if(!Path.Exists(root))
        {
            using var claim=new FileStream(Path.Combine(parent,".new-combat-client-create.lock"),FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None);
            if(Path.Exists(root))throw new InvalidDataException("outbox_destination_race");
            Directory.CreateDirectory(root);DirectoryPlain(root);
            if(Directory.EnumerateFileSystemEntries(root).Any())throw new InvalidDataException("outbox_new_directory_not_empty");
            using(var f=new FileStream(Path.Combine(root,"writer.lock"),FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None))f.Flush(true);
            Publish(root,"manifest.json",Protocol.Encode(new Header(1,DirectoryName,parent)));
        }
        DirectoryPlain(root);string lockPath=Path.Combine(root,"writer.lock");FilePlain(lockPath);
        if(new FileInfo(lockPath).Length!=0)throw new InvalidDataException("outbox_lock_format");
        var locked=new FileStream(lockPath,FileMode.Open,FileAccess.ReadWrite,FileShare.None);
        try
        {
            byte[] bytes=ReadBounded(Path.Combine(root,"manifest.json"));var h=Protocol.Decode<Header>(bytes,MaximumFileBytes);
            if(h.Version!=1||h.Format!=DirectoryName||h.Parent!=parent)throw new InvalidDataException("outbox_manifest_identity");
            var result=new ClientOutbox(root,locked,Hash(bytes));result.Recover();return result;
        }
        catch{locked.Dispose();throw;}
    }
    public void Recover()
    {
        ObjectDisposedException.ThrowIf(disposed,this);
        DirectoryPlain(root);
        if(Hash(ReadBounded(Path.Combine(root,"manifest.json")))!=manifestHash)throw new InvalidDataException("outbox_manifest_changed");
        var requests=new SortedDictionary<int,string>();var acknowledgments=new Dictionary<int,string>();int count=0,stages=0;
        foreach(string f in Directory.EnumerateFileSystemEntries(root))
        {
            if(++count>MaximumRequests*2+34)throw new InvalidDataException("outbox_entry_bound");FilePlain(f);string n=Path.GetFileName(f);
            if(n is "writer.lock" or "manifest.json")continue;
            if(n.Length==46&&n.StartsWith(".pending-",StringComparison.Ordinal)&&n.EndsWith(".json",StringComparison.Ordinal)&&Guid.TryParseExact(n.Substring(9,32),"N",out _))
            {if(++stages>32||new FileInfo(f).Length>MaximumFileBytes)throw new InvalidDataException("outbox_pending_bound");continue;}
            bool request=n.EndsWith(".request.json",StringComparison.Ordinal),ack=n.EndsWith(".reply.json",StringComparison.Ordinal);
            if((!request&&!ack)||n.Length!=(request?19:17)||!n.AsSpan(0,6).ToString().All(c=>c is >='0' and <='9')||
                !int.TryParse(n.AsSpan(0,6),out int sequence)||sequence<1||sequence>MaximumRequests)throw new InvalidDataException("outbox_unexpected_entry");
            if(request)requests.Add(sequence,f);else acknowledgments.Add(sequence,f);
        }
        int next=1;string prior=manifestHash;Request? pending=null;Reply? last=null;var ids=new HashSet<Guid>();
        foreach(var entry in requests)
        {
            if(entry.Key!=next||pending is not null)throw new InvalidDataException("outbox_gap_or_unresolved_prefix");
            byte[] bytes=ReadBounded(entry.Value);var e=Protocol.Decode<IntentEnvelope>(bytes,MaximumFileBytes);
            if(e.Payload is null||e.Hash!=Hash(Protocol.Encode(e.Payload))||e.Payload.Sequence!=next||e.Payload.PreviousAckHash!=prior||
                !Protocol.ShapeValid(e.Payload.Request)||!ids.Add(e.Payload.Request.RequestId))throw new InvalidDataException("outbox_invalid_intent");
            if(!acknowledgments.Remove(next,out string? ackPath)){pending=e.Payload.Request;continue;}
            byte[] ackBytes=ReadBounded(ackPath);var a=Protocol.Decode<AckEnvelope>(ackBytes,MaximumFileBytes);
            if(a.Payload is null||a.Hash!=Hash(Protocol.Encode(a.Payload))||a.Payload.Sequence!=next||a.Payload.RequestFileHash!=Hash(bytes)||
                !Protocol.ReplyMatches(e.Payload.Request,a.Payload.Reply)||!a.Payload.Reply.Terminal)throw new InvalidDataException("outbox_invalid_ack");
            prior=Hash(ackBytes);last=a.Payload.Reply;next++;
        }
        if(acknowledgments.Count!=0)throw new InvalidDataException("outbox_ack_without_request");
        completed=next-1;previous=prior;Pending=pending;LastReply=last;knownIds=ids;stagingCount=stages;
    }
    public void Prepare(Request request)
    {
        Recover();if(Pending is not null)throw new InvalidOperationException("outbox_unresolved_request");
        if(completed==MaximumRequests||stagingCount==32||!Protocol.ShapeValid(request)||knownIds.Contains(request.RequestId))throw new InvalidOperationException("outbox_request_rejected");
        var payload=new Intent(completed+1,previous,request);
        Publish(root,(completed+1).ToString("D6")+".request.json",Protocol.Encode(new IntentEnvelope(Hash(Protocol.Encode(payload)),payload)));
        Recover();if(Pending!=request)throw new InvalidDataException("outbox_prepare_unknown");
    }
    public void Acknowledge(Reply reply)
    {
        Recover();if(Pending is null||stagingCount==32||!Protocol.ReplyMatches(Pending,reply)||!reply.Terminal)throw new InvalidOperationException("outbox_ack_rejected");
        int n=completed+1;byte[] request=ReadBounded(Path.Combine(root,n.ToString("D6")+".request.json"));
        var payload=new Ack(n,Hash(request),reply);
        Publish(root,n.ToString("D6")+".reply.json",Protocol.Encode(new AckEnvelope(Hash(Protocol.Encode(payload)),payload)));
        Recover();if(Pending is not null)throw new InvalidDataException("outbox_ack_unknown");
    }
    public void Dispose(){disposed=true;lease.Dispose();}
}
