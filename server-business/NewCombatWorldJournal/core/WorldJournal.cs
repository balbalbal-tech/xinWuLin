using System.Globalization;
using System.Text.Json;
using XinWuLin.NewCombatWorldAggregate;

namespace XinWuLin.NewCombatWorldJournal;

/// <summary>Trusted local, cooperative, process-recovery journal for one synthetic NEW world.</summary>
public sealed class WorldJournal
{
    public const string Format="NEW-synthetic-world-journal-v1",DirectoryPrefix="new-world-journal-v1-";
    public const int Schema=1,MaximumManifestBytes=4096,MaximumRecordBytes=65536,MaximumPending=32;
    public static string SourceFingerprint=>DependencyIdentity.Fingerprint;
    private readonly string root,manifestHash;
    private readonly Manifest manifest;
    public string StorePath=>root;
    public WorldDefinition Definition=>manifest.Definition;
    private WorldJournal(string path,Manifest m,string hash){root=path;manifest=m;manifestHash=hash;}
    private sealed record Recovery(SyntheticWorld World,SyntheticWorld.OwnerHandle Handle,string LastHash,int Pending,
        Dictionary<Guid,WorldCommitReceipt> Receipts,WorldSnapshot? Requested);

    public static WorldStoreOpen CreateNew(string existingParent,WorldDefinition definition)
    {
        try
        {
            var fresh=Build(definition);string parent=Path.TrimEndingDirectorySeparator(Path.GetFullPath(existingParent));RequireDirectory(parent);
            string path=Path.Combine(parent,DirectoryPrefix+definition.WorldId.ToString("N"));if(Path.Exists(path))return new(false,"destination_exists",null,null);
            using var claim=new FileStream(Path.Combine(parent,".new-world-create-"+definition.WorldId.ToString("N")+".lock"),FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None);
            if(Path.Exists(path))return new(false,"destination_exists",null,null);Directory.CreateDirectory(path);RequireDirectory(path);
            if(Directory.EnumerateFileSystemEntries(path).Any())throw new StoreFailure("new_directory_not_empty");
            using(var writer=new FileStream(Path.Combine(path,"writer.lock"),FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None))writer.Flush(true);
            var m=new Manifest(Schema,Format,SourceFingerprint,definition,Codec.ValueHash(fresh.World.Read()));byte[] bytes=Codec.Encode(m);
            if(bytes.Length>MaximumManifestBytes)throw new StoreFailure("manifest_too_large");string stage=PendingPath(path);WriteNew(stage,bytes);File.Move(stage,Path.Combine(path,"manifest.json"),false);
            return new(true,"created_fresh_NEW_world",new(path,m,Codec.Hash(bytes)),fresh.World.Read());
        }
        catch(Exception e)when(Handled(e)){return new(false,Code(e,"create_failed"),null,null);}
    }
    public static WorldStoreOpen OpenExisting(string path)
    {
        try
        {
            string full=RequireStore(path);using var held=Acquire(full);byte[] raw=ReadBounded(Path.Combine(full,"manifest.json"),MaximumManifestBytes);
            var m=Codec.Decode<Manifest>(raw);ValidateManifest(full,m);var store=new WorldJournal(full,m,Codec.Hash(raw));var restored=store.Recover();
            return new(true,"opened_verified_full_world_prefix",store,restored.World.Read());
        }
        catch(Exception e)when(Handled(e)){return new(false,Code(e,"open_failed"),null,null);}
    }
    public WorldStoreRead Read(Guid? operationId=null)
    {
        if(operationId==Guid.Empty)return new(false,"operation_id_required",null,null);
        try
        {
            using var held=Acquire(root);var r=Recover();WorldCommitReceipt? receipt=null;
            if(operationId is Guid id)r.Receipts.TryGetValue(id,out receipt);
            return new(true,"verified_full_prefix",r.World.Read(),receipt);
        }
        catch(Exception e)when(Handled(e)){return new(false,Code(e,"read_failed"),null,null);}
    }
    // Historical state is returned only after the entire current prefix is verified.
    // It is correlation evidence inside this NEW store, not a current authorization capability.
    public WorldRevisionRead ReadRevision(long revision)
    {
        if(revision<0||revision>SyntheticWorld.MaximumMutations)return new(false,"revision_outside_domain",null,null);
        try{using var held=Acquire(root);var r=Recover(revision);return new(true,r.Requested is null?"verified_revision_absent":"verified_historical_revision",r.Requested,r.World.Read());}
        catch(Exception e)when(Handled(e)){return new(false,Code(e,"revision_read_failed"),null,null);}
    }
    // Caller must own the server-side clock/accepted movement and real authentication if integrated later.
    public WorldStoreResult ApplyTrusted(WorldCommand? command)
    {
        bool publicationAttempted=false;
        try
        {
            using var held=Acquire(root);var current=Recover();
            if(command is null||command.OperationId==Guid.Empty)return new(WorldStoreOutcome.Rejected,"operation_id_required",null,null);
            if(current.Receipts.TryGetValue(command.OperationId,out var historical))
                return historical.Command==command?new(WorldStoreOutcome.Replay,"historical_operation_no_mutation",historical,current.World.Read()):new(WorldStoreOutcome.Rejected,"operation_identity_conflict",null,null);
            WorldCommitReceipt? receipt=Execute(current.World,current.Handle,command);
            if(receipt is null)return new(WorldStoreOutcome.Rejected,"operation_rejected",null,null);
            if(current.Pending>=MaximumPending)return new(WorldStoreOutcome.Rejected,"pending_capacity",null,null);
            var payload=new Payload(receipt.After.Revision,current.LastHash,receipt);byte[] bytes=Codec.Encode(new Envelope(Schema,Codec.ValueHash(payload),payload));
            if(bytes.Length>MaximumRecordBytes)return new(WorldStoreOutcome.Rejected,"record_too_large",null,null);
            string stage=PendingPath(root),final=Path.Combine(root,Name(receipt.After.Revision));WriteNew(stage,bytes);StoreTestHooks.AfterStageFlushed?.Invoke(root);
            publicationAttempted=true;File.Move(stage,final,false);StoreTestHooks.AfterPublished?.Invoke(root);
            if(!ReadBounded(final,MaximumRecordBytes).AsSpan().SequenceEqual(bytes))throw new StoreFailure("published_readback_mismatch");
            return new(WorldStoreOutcome.Committed,"committed_NEW_world_process_recovery",receipt,receipt.After);
        }
        catch(Exception e)when(Handled(e))
        {
            if(publicationAttempted)return new(WorldStoreOutcome.OutcomeUnknown,"publication_requires_recovery",null,null);
            return new(e is StoreFailure{Code:"writer_lock_unavailable"}?WorldStoreOutcome.LockUnavailable:WorldStoreOutcome.Rejected,Code(e,"not_committed"),null,null);
        }
    }
    private Recovery Recover(long? requestedRevision=null)
    {
        RequireStore(root);byte[] current=ReadBounded(Path.Combine(root,"manifest.json"),MaximumManifestBytes);
        if(Codec.Hash(current)!=manifestHash)throw new StoreFailure("manifest_changed");var fresh=Build(manifest.Definition);
        if(Codec.ValueHash(fresh.World.Read())!=manifest.InitialHash)throw new StoreFailure("initial_state_mismatch");
        var commits=new SortedDictionary<long,string>();int pending=0,entries=0;
        foreach(string file in Directory.EnumerateFileSystemEntries(root))
        {
            if(++entries>SyntheticWorld.MaximumMutations+MaximumPending+2)throw new StoreFailure("entry_capacity");RequireFileAttributes(file);string name=Path.GetFileName(file);
            if(name is "manifest.json" or "writer.lock")continue;
            if(IsPending(name)){if(new FileInfo(file).Length>MaximumRecordBytes||++pending>MaximumPending)throw new StoreFailure("pending_capacity");continue;}
            if(name.Length!=25||!name.EndsWith(".json",StringComparison.Ordinal)||!name.AsSpan(0,20).ToString().All(c=>c is >= '0' and <= '9')||
                !long.TryParse(name.AsSpan(0,20),NumberStyles.None,CultureInfo.InvariantCulture,out long rev)||rev<1||rev>SyntheticWorld.MaximumMutations)
                throw new StoreFailure("unexpected_entry");commits.Add(rev,file);
        }
        string previous=manifestHash;long expected=1;var receipts=new Dictionary<Guid,WorldCommitReceipt>();WorldSnapshot? requested=requestedRevision==0?fresh.World.Read():null;
        foreach(var entry in commits)
        {
            if(entry.Key!=expected)throw new StoreFailure("revision_gap");byte[] bytes=ReadBounded(entry.Value,MaximumRecordBytes);var envelope=Codec.Decode<Envelope>(bytes);
            if(envelope.Schema!=Schema||envelope.Payload is null||envelope.PayloadHash!=Codec.ValueHash(envelope.Payload))throw new StoreFailure("schema_or_payload_hash");
            var p=envelope.Payload;if(p.Revision!=expected||p.PreviousHash!=previous||p.Receipt is null||p.Receipt.Command is null||receipts.ContainsKey(p.Receipt.Command.OperationId))throw new StoreFailure("parent_or_duplicate_operation");
            var replay=Execute(fresh.World,fresh.Handle,p.Receipt.Command);
            if(replay is null||!Codec.Encode(replay).AsSpan().SequenceEqual(Codec.Encode(p.Receipt))||replay.After.Revision!=expected)throw new StoreFailure("world_replay_mismatch");
            receipts.Add(replay.Command.OperationId,replay);if(requestedRevision==expected)requested=replay.After;previous=Codec.Hash(bytes);expected++;
        }
        return new(fresh.World,fresh.Handle,previous,pending,receipts,requested);
    }
    private static WorldCommitReceipt? Execute(SyntheticWorld world,SyntheticWorld.OwnerHandle handle,WorldCommand c)
    {
        var before=world.Read();if(c.OperationId==Guid.Empty||c.WorldId!=before.WorldId||c.MapId!=before.MapId||c.MapEpoch!=before.MapEpoch||c.ExpectedWorldRevision!=before.Revision)return null;
        WorldAttackReceipt? attack=null;bool accepted;
        switch(c.Kind)
        {
            case WorldOperation.Attack:
                if(c.Position is not null||c.OwnerMovementRevision!=0||c.TargetGeneration!=0||c.TargetCombatRevision!=0||c.TargetPoseRevision!=0||
                    c.AttackIntent is null||c.AttackIntent.RequestId!=c.OperationId||c.AttackIntent.ExpectedWorldRevision!=c.ExpectedWorldRevision)return null;
                var a=world.Attack(handle,c.AttackIntent,c.ServerTime);accepted=a.Accepted&&!a.Replay;attack=a.Receipt;break;
            case WorldOperation.OwnerMovement:
                if(c.AttackIntent is not null||c.Position is not PlanePosition ownerPose||c.TargetGeneration!=0||c.TargetCombatRevision!=0||c.TargetPoseRevision!=0)return null;
                accepted=world.ObserveOwnerMovement(handle,c.ExpectedWorldRevision,c.OwnerMovementRevision,ownerPose,c.ServerTime).Accepted;break;
            case WorldOperation.TargetPose:
                if(c.AttackIntent is not null||c.Position is not PlanePosition targetPose||c.OwnerMovementRevision!=0)return null;
                accepted=world.ObserveTargetPose(handle,c.ExpectedWorldRevision,c.TargetGeneration,c.TargetCombatRevision,c.TargetPoseRevision,targetPose,c.ServerTime).Accepted;break;
            case WorldOperation.Respawn:
                if(c.AttackIntent is not null||c.Position is not null||c.OwnerMovementRevision!=0||c.TargetCombatRevision!=0||c.TargetPoseRevision!=0)return null;
                accepted=world.RespawnTarget(handle,c.ExpectedWorldRevision,c.TargetGeneration,c.ServerTime).Accepted;break;
            default:return null;
        }
        return accepted?new(c,Codec.ValueHash(before),world.Read(),attack):null;
    }
    private static (SyntheticWorld World,SyntheticWorld.OwnerHandle Handle) Build(WorldDefinition definition)
    {
        var r=SyntheticWorld.CreateFresh(definition);if(!r.Accepted||r.World is null||r.Handle is null)throw new StoreFailure("definition_outside_NEW_domain");return(r.World,r.Handle);
    }
    private static void ValidateManifest(string path,Manifest m)
    {
        if(m is null||m.Schema!=Schema||m.Format!=Format||m.SourceFingerprint!=SourceFingerprint||m.Definition is null)throw new StoreFailure("unsupported_sources_or_schema");
        if(Path.GetFileName(path)!=DirectoryPrefix+m.Definition.WorldId.ToString("N")||Codec.ValueHash(Build(m.Definition).World.Read())!=m.InitialHash)throw new StoreFailure("manifest_identity_or_initial_state");
    }
    private static string RequireStore(string path)
    {
        string full=Path.TrimEndingDirectorySeparator(Path.GetFullPath(path)),name=Path.GetFileName(full);
        if(name.Length!=DirectoryPrefix.Length+32||!name.StartsWith(DirectoryPrefix,StringComparison.Ordinal)||!Guid.TryParseExact(name[DirectoryPrefix.Length..],"N",out _))throw new StoreFailure("not_NEW_world_path");RequireDirectory(full);return full;
    }
    private static void RequireDirectory(string path)
    {for(DirectoryInfo? d=new(path);d is not null;d=d.Parent){var a=File.GetAttributes(d.FullName);if((a&FileAttributes.ReparsePoint)!=0||(a&FileAttributes.Directory)==0)throw new StoreFailure("directory_attribute_rejected");}}
    // These attributes do not establish POSIX regular-file or hard-link/hostile-FS guarantees.
    private static void RequireFileAttributes(string path)
    {if((File.GetAttributes(path)&(FileAttributes.Directory|FileAttributes.ReparsePoint))!=0)throw new StoreFailure("file_attribute_rejected");}
    private static FileStream Acquire(string path)
    {
        RequireStore(path);string file=Path.Combine(path,"writer.lock");RequireFileAttributes(file);if(new FileInfo(file).Length!=0)throw new StoreFailure("lock_shape");
        try{return new(file,FileMode.Open,FileAccess.ReadWrite,FileShare.None);}catch(IOException){throw new StoreFailure("writer_lock_unavailable");}
    }
    private static byte[] ReadBounded(string path,int maximum)
    {
        RequireFileAttributes(path);using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        if(stream.Length<1||stream.Length>maximum)throw new StoreFailure("record_size");byte[] b=new byte[(int)stream.Length];stream.ReadExactly(b);
        if(stream.ReadByte()!=-1||stream.Length!=b.Length)throw new StoreFailure("record_changed");return b;
    }
    private static void WriteNew(string path,byte[] b){using var f=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None,4096,FileOptions.WriteThrough);f.Write(b);f.Flush(true);}
    private static string Name(long revision)=>revision.ToString("D20",CultureInfo.InvariantCulture)+".json";
    private static string PendingPath(string path)=>Path.Combine(path,".pending-"+Guid.NewGuid().ToString("N")+".json");
    private static bool IsPending(string name)=>name.Length==46&&name.StartsWith(".pending-",StringComparison.Ordinal)&&name.EndsWith(".json",StringComparison.Ordinal)&&Guid.TryParseExact(name.Substring(9,32),"N",out _);
    private static bool Handled(Exception e)=>e is StoreFailure or IOException or UnauthorizedAccessException or JsonException or ArgumentException or NotSupportedException;
    private static string Code(Exception e,string prefix)=>e is StoreFailure f?f.Code:prefix+":"+e.GetType().Name;
}
