using System.Globalization;
using System.Text.Json;
using XinWuLin.NewCombatArena;

namespace XinWuLin.NewCombatJournal;

/// <summary>
/// NEW append-only, cooperative local-filesystem journal for synthetic arenas.
/// File data is flushed and published by same-directory, no-overwrite move. Process restart is
/// supported; directory-entry fsync/power-loss guarantees and hostile-filesystem safety are not.
/// </summary>
public sealed class JournalStore
{
    public const string Format = "NEW-combat-journal-v1";
    public const string DirectoryPrefix = "new-combat-journal-v1-";
    public const int Schema = 1, MaximumManifestBytes = 4096, MaximumCommitBytes = 32768, MaximumPendingFiles = 32;
    public static string SourceFingerprint => DependencyIdentity.Fingerprint;
    private readonly string root, manifestHash;
    private readonly Manifest manifest;
    public string StorePath => root;
    public JournalDefinition Definition => manifest.Definition;
    private JournalStore(string path, Manifest value, string hash) { root=path;manifest=value;manifestHash=hash; }
    private sealed record Recovery(TestArena Arena, string LastFileHash, int PendingCount, AttackReceipt? RequestedReceipt);

    public static JournalOpenResult CreateNew(string existingParent, JournalDefinition definition)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(definition);
            TestArena arena=BuildArena(definition);
            string parent=Path.TrimEndingDirectorySeparator(Path.GetFullPath(existingParent));
            RequireDirectory(parent);
            string path=Path.Combine(parent,DirectoryPrefix+definition.ScenarioId.ToString("N"));
            if(Path.Exists(path))return new(false,"destination_exists",null,null);
            // A retained create-new claim serializes cooperative creators. Never overwrite/reuse it.
            using var claim=new FileStream(Path.Combine(parent,".create-"+definition.ScenarioId.ToString("N")+".lock"),
                FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None);
            if(Path.Exists(path))return new(false,"destination_exists",null,null);
            Directory.CreateDirectory(path);
            RequireDirectory(path);
            if(Directory.EnumerateFileSystemEntries(path).Any())throw new JournalFailure("new_directory_not_empty");
            using(var writer=new FileStream(Path.Combine(path,"writer.lock"),FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None))writer.Flush(true);
            var m=new Manifest(Schema,Format,SourceFingerprint,definition,JournalCodec.ValueHash(arena.ReadSnapshot()));
            byte[] bytes=JournalCodec.Encode(m);
            if(bytes.Length>MaximumManifestBytes)throw new JournalFailure("manifest_too_large");
            string stage=PendingPath(path);WriteNew(stage,bytes);
            File.Move(stage,Path.Combine(path,"manifest.json"),false);
            var store=new JournalStore(path,m,JournalCodec.Hash(bytes));
            return new(true,"created_new_journal_process_restart_scope",store,arena.ReadSnapshot());
        }
        catch(Exception e) when(Handled(e)){return new(false,Code(e,"create_failed"),null,null);}
    }

    public static JournalOpenResult OpenExisting(string path)
    {
        try
        {
            string full=RequireStoreDirectory(path);
            using var locked=AcquireWriter(full);
            byte[] bytes=ReadBounded(Path.Combine(full,"manifest.json"),MaximumManifestBytes);
            Manifest m=JournalCodec.DecodeCanonical<Manifest>(bytes);
            ValidateManifest(full,m);
            var store=new JournalStore(full,m,JournalCodec.Hash(bytes));
            var restored=store.Recover();
            return new(true,"opened_validated_new_journal",store,restored.Arena.ReadSnapshot());
        }
        catch(Exception e) when(Handled(e)){return new(false,Code(e,"open_failed"),null,null);}
    }

    public JournalReadResult Read()
    {
        try{using var locked=AcquireWriter(root);return new(true,"read_validated_prefix",Recover().Arena.ReadSnapshot());}
        catch(Exception e) when(Handled(e)){return new(false,Code(e,"read_failed"),null);}
    }

    // Verified historical lookup, with the current snapshot from the same recovered prefix.
    // Absence is only a fact about this NEW journal; it is not authority to act or import data.
    public JournalReceiptReadResult ReadReceipt(Guid commandId)
    {
        if(commandId==Guid.Empty)return new(false,"command_id_required",null,null);
        try
        {
            using var locked=AcquireWriter(root);Recovery current=Recover(commandId);
            AttackReceipt? receipt=current.RequestedReceipt;
            return new(true,receipt is null?"verified_receipt_absent":"verified_historical_receipt",receipt,current.Arena.ReadSnapshot());
        }
        catch(Exception e) when(Handled(e)){return new(false,Code(e,"receipt_read_failed"),null,null);}
    }

    public JournalAttackResult Attack(AttackCommand? command)
    {
        bool publicationAttempted=false;
        try
        {
            using var locked=AcquireWriter(root);
            Recovery current=Recover();ArenaSnapshot before=current.Arena.ReadSnapshot();
            AttackResult proposed=current.Arena.Attack(command);
            if(!proposed.Accepted)return new(JournalOutcome.Rejected,proposed.Code,null,null);
            if(proposed.Replay)return new(JournalOutcome.Replay,"persisted_idempotent_replay",proposed.Receipt,before);
            if(current.PendingCount>=MaximumPendingFiles)return new(JournalOutcome.Rejected,"pending_capacity_reached",null,null);
            ArenaSnapshot after=current.Arena.ReadSnapshot();
            var payload=new Payload(after.Revision,current.LastFileHash,JournalCodec.ValueHash(before),command!,proposed.Receipt!,after);
            byte[] bytes=JournalCodec.Encode(new Envelope(Schema,JournalCodec.ValueHash(payload),payload));
            if(bytes.Length>MaximumCommitBytes)return new(JournalOutcome.Rejected,"commit_too_large",null,null);
            string stage=PendingPath(root),final=Path.Combine(root,after.Revision.ToString("D20",CultureInfo.InvariantCulture)+".json");
            WriteNew(stage,bytes);
            JournalTestHooks.AfterStageFlushed?.Invoke(root);
            publicationAttempted=true;
            File.Move(stage,final,false);
            JournalTestHooks.AfterPublished?.Invoke(root);
            if(!ReadBounded(final,MaximumCommitBytes).AsSpan().SequenceEqual(bytes))throw new JournalFailure("published_readback_mismatch");
            return new(JournalOutcome.Committed,"committed_process_restart_scope",proposed.Receipt,after);
        }
        catch(Exception e) when(Handled(e))
        {
            if(publicationAttempted)return new(JournalOutcome.OutcomeUnknown,"publication_outcome_requires_recovery",null,null);
            return new(e is JournalFailure{Code:"writer_lock_unavailable"}?JournalOutcome.LockUnavailable:JournalOutcome.Rejected,
                Code(e,"attack_not_committed"),null,null);
        }
    }

    private Recovery Recover(Guid? requestedCommand=null)
    {
        RequireStoreDirectory(root);
        byte[] currentManifest=ReadBounded(Path.Combine(root,"manifest.json"),MaximumManifestBytes);
        if(JournalCodec.Hash(currentManifest)!=manifestHash)throw new JournalFailure("manifest_changed");
        TestArena arena=BuildArena(manifest.Definition);
        if(JournalCodec.ValueHash(arena.ReadSnapshot())!=manifest.InitialStateHash)throw new JournalFailure("initial_state_mismatch");
        var commits=new SortedDictionary<long,string>();int pending=0,entries=0;
        foreach(string file in Directory.EnumerateFileSystemEntries(root))
        {
            if(++entries>manifest.Definition.ReceiptLimit+MaximumPendingFiles+2)throw new JournalFailure("entry_limit_exceeded");
            RequireRegular(file);string name=Path.GetFileName(file);
            if(name is "manifest.json" or "writer.lock")continue;
            if(IsPending(name))
            {
                if(new FileInfo(file).Length>MaximumCommitBytes||++pending>MaximumPendingFiles)throw new JournalFailure("pending_limit_exceeded");
                continue; // Never parse, repair, promote or delete an incomplete/unpublished staging file.
            }
            if(name.Length!=25||!name.EndsWith(".json",StringComparison.Ordinal)||
                !name.AsSpan(0,20).ToString().All(c=>c is >= '0' and <= '9')||
                !long.TryParse(name.AsSpan(0,20),NumberStyles.None,CultureInfo.InvariantCulture,out long revision)||
                revision<1||revision>manifest.Definition.ReceiptLimit)throw new JournalFailure("unexpected_journal_entry");
            commits.Add(revision,file);
        }
        string previous=manifestHash;long expected=1;AttackReceipt? requestedReceipt=null;
        foreach(var entry in commits)
        {
            if(entry.Key!=expected)throw new JournalFailure("journal_revision_gap");
            byte[] raw=ReadBounded(entry.Value,MaximumCommitBytes);
            Envelope envelope=JournalCodec.DecodeCanonical<Envelope>(raw);
            if(envelope.Schema!=Schema||envelope.Payload is null||envelope.PayloadHash!=JournalCodec.ValueHash(envelope.Payload))
                throw new JournalFailure("payload_hash_or_schema_mismatch");
            Payload p=envelope.Payload;ArenaSnapshot before=arena.ReadSnapshot();
            if(p.Revision!=expected||p.PreviousFileHash!=previous||p.BeforeStateHash!=JournalCodec.ValueHash(before))
                throw new JournalFailure("journal_parent_or_state_mismatch");
            AttackResult replay=arena.Attack(p.Command);
            if(!replay.Accepted||replay.Replay||replay.Receipt is null)throw new JournalFailure("journal_command_not_new_or_valid");
            if(!JournalCodec.Encode(replay.Receipt).AsSpan().SequenceEqual(JournalCodec.Encode(p.Receipt))||
                !JournalCodec.Encode(arena.ReadSnapshot()).AsSpan().SequenceEqual(JournalCodec.Encode(p.After)))
                throw new JournalFailure("journal_replay_result_mismatch");
            if(requestedCommand==p.Command.CommandId)requestedReceipt=replay.Receipt;
            previous=JournalCodec.Hash(raw);expected++;
        }
        return new(arena,previous,pending,requestedReceipt);
    }

    private static TestArena BuildArena(JournalDefinition d)
    {
        if(d is null)throw new JournalFailure("definition_required");
        ArenaCreation result=TestArena.CreateNewTestArena(d.ScenarioId,d.FirstId,d.FirstLevel,d.SecondId,d.SecondLevel,d.InitialSeed,d.ReceiptLimit);
        if(!result.Accepted||result.Arena is null)throw new JournalFailure("definition_outside_NEW_domain");
        return result.Arena;
    }
    private static void ValidateManifest(string path,Manifest m)
    {
        if(m is null||m.Schema!=Schema||m.Format!=Format||m.DependencyFingerprint!=SourceFingerprint||m.Definition is null)
            throw new JournalFailure("unsupported_profile_schema_or_sources");
        if(Path.GetFileName(path)!=DirectoryPrefix+m.Definition.ScenarioId.ToString("N"))throw new JournalFailure("directory_identity_mismatch");
        if(JournalCodec.ValueHash(BuildArena(m.Definition).ReadSnapshot())!=m.InitialStateHash)throw new JournalFailure("initial_state_mismatch");
    }
    private static string RequireStoreDirectory(string path)
    {
        string full=Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));string name=Path.GetFileName(full);
        if(!name.StartsWith(DirectoryPrefix,StringComparison.Ordinal)||name.Length!=DirectoryPrefix.Length+32||
            !Guid.TryParseExact(name[DirectoryPrefix.Length..],"N",out _))throw new JournalFailure("not_a_new_journal_path");
        RequireDirectory(full);return full;
    }
    private static void RequireDirectory(string path)
    {
        for(DirectoryInfo? d=new(path);d is not null;d=d.Parent)
        {
            FileAttributes a=File.GetAttributes(d.FullName);
            if((a&FileAttributes.ReparsePoint)!=0||(a&FileAttributes.Directory)==0)throw new JournalFailure("directory_not_plain_or_symlink");
        }
    }
    private static void RequireRegular(string path)
    {
        FileAttributes a=File.GetAttributes(path);
        if((a&(FileAttributes.ReparsePoint|FileAttributes.Directory))!=0)throw new JournalFailure("entry_not_plain_file");
    }
    private static FileStream AcquireWriter(string path)
    {
        RequireStoreDirectory(path);string file=Path.Combine(path,"writer.lock");RequireRegular(file);
        if(new FileInfo(file).Length!=0)throw new JournalFailure("writer_lock_format");
        try{return new(file,FileMode.Open,FileAccess.ReadWrite,FileShare.None);}
        catch(IOException){throw new JournalFailure("writer_lock_unavailable");}
    }
    private static byte[] ReadBounded(string path,int maximum)
    {
        RequireRegular(path);
        using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        if(stream.Length<1||stream.Length>maximum)throw new JournalFailure("record_size_outside_bound");
        byte[] bytes=new byte[(int)stream.Length];stream.ReadExactly(bytes);
        if(stream.ReadByte()!=-1||stream.Length!=bytes.Length)throw new JournalFailure("record_changed_while_reading");
        return bytes;
    }
    private static string PendingPath(string path)=>Path.Combine(path,".pending-"+Guid.NewGuid().ToString("N")+".json");
    private static bool IsPending(string name)=>name.Length==46&&name.StartsWith(".pending-",StringComparison.Ordinal)&&
        name.EndsWith(".json",StringComparison.Ordinal)&&Guid.TryParseExact(name.Substring(9,32),"N",out _);
    private static void WriteNew(string path,byte[] bytes)
    {
        using var stream=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None,4096,FileOptions.WriteThrough);
        stream.Write(bytes);stream.Flush(true);
    }
    private static bool Handled(Exception e)=>e is JournalFailure or IOException or UnauthorizedAccessException or JsonException or ArgumentException or NotSupportedException;
    private static string Code(Exception e,string fallback)=>e is JournalFailure f?f.Code:fallback+":"+e.GetType().Name;
}
