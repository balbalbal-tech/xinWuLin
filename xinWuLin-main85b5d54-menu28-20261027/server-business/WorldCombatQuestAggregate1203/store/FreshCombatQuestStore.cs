using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence.Durability;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.NewWorldCombat;

namespace XinWuLin.NewWorldGuide1203.Aggregate;

/// <summary>Fresh-only append-only aggregate store with an explicit OS durability contract. No old-save import.</summary>
public sealed partial class FreshCombatQuestStore : IGuideQuestAggregate
{
    public const string Profile="NEW-worlddb-quest1201-combat1202-guide1203-fresh-store-v2";
    public const string MarkerName="combat-quest.profile.json";
    public const int MaximumAggregateBytes=24*1024*1024;
    public const int MaximumCommitCount=4096;
    private const string ZeroHash="0000000000000000000000000000000000000000000000000000000000000000";
    private static readonly Regex CommitPattern=new(@"^commit-(\d{16})\.json$",RegexOptions.CultureInvariant);
    private static readonly Regex StatePattern=new(@"^state-[0-9a-f]{64}\.json$",RegexOptions.CultureInvariant);
    private static readonly Regex PendingPattern=new(@"^(pending|snapshot-pending)-[0-9a-f]{32}\.json$",RegexOptions.CultureInvariant);
    private static readonly JsonSerializerOptions Json=new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=64,Converters={new OrdinalInventoryConverter()}};
    private readonly object gate=new();
    private readonly string root;
    private readonly PinnedPolicy policy;
    private readonly FileStream lease;
    private readonly IQuestStoreFaultInjector? faults;
    private readonly Marker marker;
    private CombatQuestSnapshot current;
    private string commitHash;
    private byte[] currentBytes;
    private bool disposed;
    private AggregateLease? activeLease;
    private Quest1202SubmitAuthorization? submitAuthorization;
    private readonly TimeProvider submitClock;
    private readonly VerifiedMonsterRegistry registry;
    public bool IsFaulted{get;private set;}
    public string DurabilityContract=>marker.DurabilityContract;

    private FreshCombatQuestStore(string directory,PinnedPolicy policy,FileStream lease,Marker marker,
        CombatQuestSnapshot current,string commitHash,byte[] bytes,IQuestStoreFaultInjector? faults,VerifiedMonsterRegistry registry,TimeProvider? clock=null)
    {root=directory;this.policy=policy;this.lease=lease;this.marker=marker;this.current=current;this.commitHash=commitHash;currentBytes=bytes;this.faults=faults;this.registry=registry;submitClock=clock??TimeProvider.System;}

    public static FreshCombatQuestStore Create(string directory,PinnedPolicy policy,QuestWorldPosition position,VerifiedMonsterRegistry registry,TimeProvider? clock=null)
    {
        ArgumentNullException.ThrowIfNull(registry);ArgumentNullException.ThrowIfNull(policy);ValidatePosition(position);string root=CheckedRoot(directory);
        if(Directory.Exists(root)&&Directory.EnumerateFileSystemEntries(root).Any())throw new InvalidDataException("quest_store_fresh_empty_directory_required_no_migration");
        QuestStoreDurability.PrepareNewDirectory(root);SyncDirectory(Path.GetDirectoryName(root)!);
        var lease=AcquireLease(root);
        try
        {
            if(Directory.EnumerateFileSystemEntries(root).Any(p=>Path.GetFileName(p)!="combat-quest.lease"))throw new InvalidDataException("quest_store_creation_race");
            var quest=QuestModel.CreateFreshSeed(policy);string id=Guid.NewGuid().ToString("N");
            var inventory=ImmutableSortedDictionary.Create<string,int>(StringComparer.Ordinal);
            byte[] bytes=AggregateBytes(0,id,quest.Genesis.Name,position,inventory,quest,null,KillQuestProgress.Fresh,GuideQuestProgress.Fresh);
            string aggregateHash=Codec.Hash(bytes);var record=NewRecord(0,ZeroHash,aggregateHash,quest.CheckpointSha256,QuestModel.InventorySha256(inventory));
            byte[] commitBytes=Bytes(record);var marker=new Marker{SchemaVersion=2,Profile=Profile,DurabilityContract=QuestStoreDurability.ContractId,PolicySha256=policy.Sha256,Quest1202SourceSha256=Quest1202SourceSha256,Quest1203SourceSha256=Quest1203SourceSha256,Quest1203PolicyId=Quest1203PolicyId,CombatPolicySha256=CombatPolicySha256,RegistrySha256=VerifiedMonsterRegistry.FileSha256,CharacterId=id,GenesisCommitSha256=Codec.Hash(commitBytes)};
            WriteNew(root,MarkerName,Bytes(marker));WriteSnapshot(root,aggregateHash,bytes);PublishCommit(root,0,commitBytes,null);
            var snapshot=new CombatQuestSnapshot(0,aggregateHash,id,quest.Genesis.Name,position,inventory,quest,record.InventorySha256,null,KillQuestProgress.Fresh,GuideQuestProgress.Fresh);
            return new(root,policy,lease,marker,snapshot,marker.GenesisCommitSha256,bytes,null,registry,clock);
        }
        catch{lease.Dispose();throw;}
    }

    public static FreshCombatQuestStore Open(string directory,PinnedPolicy policy,VerifiedMonsterRegistry registry,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)
    {
        ArgumentNullException.ThrowIfNull(registry);ArgumentNullException.ThrowIfNull(policy);string root=CheckedRoot(directory);
        if(!Directory.Exists(root))throw new InvalidDataException("quest_store_missing_not_auto_created");
        ValidateDirectory(root);byte[] preliminary=ReadFile(root,MarkerName,4096);var preMarker=Parse<Marker>(preliminary);
        if(preMarker.SchemaVersion!=2||preMarker.Profile!=Profile||preMarker.DurabilityContract!=QuestStoreDurability.ContractId||preMarker.PolicySha256!=policy.Sha256||preMarker.Quest1202SourceSha256!=Quest1202SourceSha256||preMarker.Quest1203SourceSha256!=Quest1203SourceSha256||preMarker.Quest1203PolicyId!=Quest1203PolicyId||preMarker.CombatPolicySha256!=CombatPolicySha256||preMarker.RegistrySha256!=VerifiedMonsterRegistry.FileSha256||!Id(preMarker.CharacterId)||!Hash(preMarker.GenesisCommitSha256))throw new InvalidDataException("quest_store_profile_no_legacy_or_backend_import");
        var lease=AcquireLease(root);
        try
        {
            ValidateDirectory(root);byte[] markerBytes=ReadFile(root,MarkerName,4096);if(!preliminary.AsSpan().SequenceEqual(markerBytes))throw new InvalidDataException("quest_store_marker_changed");var marker=Parse<Marker>(markerBytes);
            if(marker.SchemaVersion!=2||marker.Profile!=Profile||marker.DurabilityContract!=QuestStoreDurability.ContractId||marker.PolicySha256!=policy.Sha256||marker.Quest1202SourceSha256!=Quest1202SourceSha256||marker.Quest1203SourceSha256!=Quest1203SourceSha256||marker.Quest1203PolicyId!=Quest1203PolicyId||marker.CombatPolicySha256!=CombatPolicySha256||marker.RegistrySha256!=VerifiedMonsterRegistry.FileSha256||!Id(marker.CharacterId)||!Hash(marker.GenesisCommitSha256))throw new InvalidDataException("quest_store_profile_no_legacy_or_backend_import");
            var files=Directory.EnumerateFiles(root).Select(Path.GetFileName).Where(n=>CommitPattern.IsMatch(n!)).Order(StringComparer.Ordinal).ToArray();
            if(files.Length is <1 or >MaximumCommitCount)throw new InvalidDataException("quest_store_incomplete_or_commit_budget");
            string previous=ZeroHash;CommitRecord? last=null;
            for(int i=0;i<files.Length;i++)
            {
                if(files[i]!=CommitName(i))throw new InvalidDataException("quest_store_commit_gap");
                byte[] raw=ReadFile(root,files[i]!,4096);var record=Parse<CommitRecord>(raw);string hash=Codec.Hash(raw);
                if(record.SchemaVersion!=2||record.Profile!=Profile||record.DurabilityContract!=marker.DurabilityContract||record.PolicySha256!=policy.Sha256||record.Sequence!=i||record.PreviousCommitSha256!=previous||!Hash(record.AggregateSha256)||record.AggregateFile!="state-"+record.AggregateSha256+".json"||!Hash(record.QuestCheckpointSha256)||!Hash(record.InventorySha256))throw new InvalidDataException("quest_store_commit_chain");
                if(i==0&&hash!=marker.GenesisCommitSha256)throw new InvalidDataException("quest_store_genesis_anchor");
                if(!File.Exists(Path.Combine(root,record.AggregateFile)))throw new InvalidDataException("quest_store_missing_historical_aggregate");
                previous=hash;last=record;
            }
            byte[] bytes=ReadFile(root,last!.AggregateFile,MaximumAggregateBytes);
            if(Codec.Hash(bytes)!=last.AggregateSha256)throw new InvalidDataException("quest_store_aggregate_hash");
            var snapshot=DecodeAggregate(bytes,marker,last,policy,registry);
            // A process may have died after rename but before its directory sync. Make the surviving
            // canonical publication synced under the selected contract before exposing recovery.
            // Windows explicitly promises process-crash recovery only; directory sync is a no-op.
            SyncDirectory(root);
            return new(root,policy,lease,marker,snapshot,previous,bytes,faults,registry,clock);
        }
        catch{lease.Dispose();throw;}
    }

    public CombatQuestSnapshot Read(){lock(gate){Ready();return current;}}
    public byte[] ReadCommittedBytes(){lock(gate){Ready();return currentBytes.ToArray();}}

    public CombatQuestSnapshot CommitQuest(CombatQuestSnapshot expected,ApplyResult proposal)
    {
        lock(gate)
        {
            Ready();CheckExpected(expected);
            if(proposal is null||!proposal.Success||proposal.ExpectedCheckpointSha256!=current.Quest.CheckpointSha256||proposal.ExpectedInventorySha256!=current.InventorySha256||proposal.Receipt is null)throw new QuestStoreConflictException("quest_store_proposal_precondition");
            if(proposal.WasReplay)
            {
                if(!QuestModel.Serialize(proposal.State).AsSpan().SequenceEqual(QuestModel.Serialize(current.Quest))||!current.Quest.Receipts.Any(r=>r.Sha256==proposal.Receipt.Sha256&&r.PayloadSha256==proposal.Receipt.PayloadSha256))throw new QuestStoreConflictException("quest_store_replay_not_existing_receipt");
                return current;
            }
            var ctx=proposal.Receipt.Context;
            if(ctx.MapId!=current.Position.MapId||ctx.Epoch!=current.Position.MapEpoch||ctx.PlayerPosition!=current.Position.Point||QuestModel.InventorySha256(ctx.Inventory)!=current.InventorySha256)throw new QuestStoreConflictException("quest_store_current_world_inventory_changed");
            var recomputed=QuestModel.Apply(policy,current.Quest,proposal.Receipt.Request,ctx);
            if(!recomputed.Success||recomputed.WasReplay!=proposal.WasReplay||!QuestModel.Serialize(recomputed.State).AsSpan().SequenceEqual(QuestModel.Serialize(proposal.State)))throw new QuestStoreConflictException("quest_store_untrusted_or_stale_proposal");
            return Commit(current.Position,current.Inventory,recomputed.State,current.Combat,current.KillQuest);
        }
    }

    /// <summary>Future trusted world adapter only; never a client position/inventory RPC. No XP or quest parameter.</summary>
    public CombatQuestSnapshot TrustedUpdateWorld(CombatQuestSnapshot expected,QuestWorldPosition position,ImmutableSortedDictionary<string,int> inventory)
    {
        lock(gate)
        {
            Ready();CheckExpected(expected);ValidatePosition(position);inventory=CheckedInventory(inventory);
            if(position.MapEpoch<current.Position.MapEpoch||position.Revision<current.Position.Revision||position.MapEpoch==current.Position.MapEpoch&&position.MapId!=current.Position.MapId||position.Revision==current.Position.Revision&&position!=current.Position)throw new QuestStoreConflictException("quest_store_world_revision");
            return Commit(position,inventory,current.Quest,current.Combat,current.KillQuest);
        }
    }

    public void VerifyHistoryBytes()
    {
        lock(gate)
        {
            Ready();for(long i=0;i<=current.StoreRevision;i++)
            {var record=Parse<CommitRecord>(ReadFile(root,CommitName(i),4096));if(Codec.Hash(ReadFile(root,record.AggregateFile,MaximumAggregateBytes))!=record.AggregateSha256)throw new InvalidDataException("quest_store_historical_aggregate_hash");}
        }
    }

    private CombatQuestSnapshot Commit(QuestWorldPosition position,ImmutableSortedDictionary<string,int> inventory,QuestState quest,CombatSnapshot? combat,KillQuestProgress killQuest,GuideQuestProgress? guideQuest=null)
    {
        guideQuest??=current.GuideQuest;
        long next=checked(current.StoreRevision+1);if(next>=MaximumCommitCount)throw new InvalidDataException("quest_store_commit_budget_requires_new_reviewed_profile_not_pruning");
        byte[] bytes=AggregateBytes(next,current.CharacterId,current.Name,position,inventory,quest,combat,killQuest,guideQuest);string aggregateHash=Codec.Hash(bytes),inventoryHash=QuestModel.InventorySha256(inventory);
        var record=NewRecord(next,commitHash,aggregateHash,quest.CheckpointSha256,inventoryHash);byte[] commitBytes=Bytes(record);
        // Verify every proposed complete aggregate can be decoded before any write becomes authoritative.
        var nextState=DecodeAggregate(bytes,marker,record,policy,registry);
        try
        {
            WriteSnapshot(root,aggregateHash,bytes,faults);faults?.Hit(QuestStoreFaultPoint.AfterSnapshotDurable);
            PublishCommit(root,next,commitBytes,faults);
            current=nextState;currentBytes=bytes;commitHash=Codec.Hash(commitBytes);submitAuthorization=null;guideAuthorization=null;return current;
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException or InvalidOperationException)
        {IsFaulted=true;throw new QuestStoreFaultedException("quest_store_commit_outcome_unknown_reopen_required_no_success_ack",e);}
    }
    private void CheckExpected(CombatQuestSnapshot expected)
    {if(expected is null||expected.CharacterId!=current.CharacterId||expected.StoreRevision!=current.StoreRevision||expected.AggregateSha256!=current.AggregateSha256)throw new QuestStoreConflictException("quest_store_compare_and_swap_conflict");}
    private void Ready(){ObjectDisposedException.ThrowIf(disposed,this);if(IsFaulted)throw new QuestStoreFaultedException("quest_store_fault_latched_dispose_and_reopen");}
    public void Dispose(){lock(gate){if(disposed)return;disposed=true;lease.Dispose();}}

    private static byte[] AggregateBytes(long revision,string id,string name,QuestWorldPosition position,ImmutableSortedDictionary<string,int> inventory,QuestState quest,CombatSnapshot? combat,KillQuestProgress killQuest,GuideQuestProgress guideQuest)
    {
        using var model=JsonDocument.Parse(QuestModel.Serialize(quest));
        byte[] bytes=Bytes(new Aggregate{SchemaVersion=2,Profile=Profile,DurabilityContract=QuestStoreDurability.ContractId,PolicySha256=PinnedPolicy.RequiredSha256,StoreRevision=revision,CharacterId=id,Name=name,Position=position,Inventory=inventory,QuestSnapshot=model.RootElement.Clone(),Combat=combat,KillQuest=killQuest,GuideQuest=guideQuest,RegistrySha256=VerifiedMonsterRegistry.FileSha256});
        if(bytes.Length>MaximumAggregateBytes)throw new InvalidDataException("quest_store_aggregate_budget");return bytes;
    }
    private static CombatQuestSnapshot DecodeAggregate(byte[] bytes,Marker marker,CommitRecord record,PinnedPolicy policy,VerifiedMonsterRegistry registry)
    {
        var a=Parse<Aggregate>(bytes);if(a.SchemaVersion!=2||a.Profile!=Profile||a.DurabilityContract!=marker.DurabilityContract||a.PolicySha256!=policy.Sha256||a.StoreRevision!=record.Sequence||a.CharacterId!=marker.CharacterId||a.RegistrySha256!=VerifiedMonsterRegistry.FileSha256)throw new InvalidDataException("quest_store_aggregate_profile");
        ValidatePosition(a.Position);var inventory=CheckedInventory(a.Inventory);
        if(QuestModel.InventorySha256(inventory)!=record.InventorySha256)throw new InvalidDataException("quest_store_inventory_identity");
        var state=QuestModel.Restore(policy,System.Text.Encoding.UTF8.GetBytes(a.QuestSnapshot.GetRawText()),record.QuestCheckpointSha256);
        // The model exposes custom fixtures for tests; this store never admits them as a live profile
        // or as a covert legacy XP/level/inventory import, even with internally consistent hashes.
        var g=state.Genesis;
        if(g.Name!="新侠客"||g.Level!=1||g.CareerEnum!=1||g.Sect!=0||g.InitialExperience!=0||g.Inventory.Count!=0)throw new InvalidDataException("quest_store_fresh_genesis_seed_required_no_import");
        if(a.Name!=state.Genesis.Name)throw new InvalidDataException("quest_store_name_not_single_authority");
        ValidateCombatState(a.Combat,registry,a.CharacterId,a.Position);ValidateKillQuest(a.KillQuest,a.Combat,state,a.StoreRevision,policy);
        ValidateGuideQuest(a.GuideQuest,a.KillQuest,a.StoreRevision);
        return new(a.StoreRevision,Codec.Hash(bytes),a.CharacterId,a.Name,a.Position,inventory,state,record.InventorySha256,a.Combat,a.KillQuest,a.GuideQuest);
    }
    private static ImmutableSortedDictionary<string,int> CheckedInventory(ImmutableSortedDictionary<string,int> value)
    {
        if(value is null||value.Count>4096||value.Any(p=>string.IsNullOrWhiteSpace(p.Key)||p.Key.Length>128||p.Key.Any(char.IsControl)||!ValidUtf16(p.Key)||p.Value<=0))throw new InvalidDataException("quest_store_inventory_shape");
        return value.ToImmutableSortedDictionary(StringComparer.Ordinal);
    }
    private static bool ValidUtf16(string s){for(int i=0;i<s.Length;i++){if(char.IsHighSurrogate(s[i])){if(++i>=s.Length||!char.IsLowSurrogate(s[i]))return false;}else if(char.IsLowSurrogate(s[i]))return false;}return true;}
    private static void ValidatePosition(QuestWorldPosition p)
    {if(p is null||p.MapId<=0||p.MapEpoch<=0||p.Revision<0||!p.Point.IsFinite)throw new InvalidDataException("quest_store_position_shape");}
    private static CommitRecord NewRecord(long sequence,string previous,string aggregate,string checkpoint,string inventory)=>new(){SchemaVersion=2,Profile=Profile,DurabilityContract=QuestStoreDurability.ContractId,PolicySha256=PinnedPolicy.RequiredSha256,Sequence=sequence,PreviousCommitSha256=previous,AggregateFile="state-"+aggregate+".json",AggregateSha256=aggregate,QuestCheckpointSha256=checkpoint,InventorySha256=inventory};
    private static string CommitName(long sequence)=>"commit-"+sequence.ToString("D16",System.Globalization.CultureInfo.InvariantCulture)+".json";
    private static bool Hash(string value)=>value is not null&&value.Length==64&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static bool Id(string value)=>value is not null&&value.Length==32&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');

    private static void WriteSnapshot(string root,string hash,byte[] bytes,IQuestStoreFaultInjector? faults=null)
    {
        string name="state-"+hash+".json",path=Path.Combine(root,name);
        if(File.Exists(path)){if(!ReadFile(root,name,MaximumAggregateBytes).AsSpan().SequenceEqual(bytes))throw new InvalidDataException("quest_store_existing_snapshot_mismatch");return;}
        string pending="snapshot-pending-"+Guid.NewGuid().ToString("N")+".json";
        WriteNew(root,pending,bytes,()=>faults?.Hit(QuestStoreFaultPoint.AfterSnapshotHalfWritten));
        QuestStoreDurability.MoveNoReplace(Path.Combine(root,pending),path);SyncDirectory(root);
    }
    private static void PublishCommit(string root,long sequence,byte[] bytes,IQuestStoreFaultInjector? faults)
    {
        string pending="pending-"+Guid.NewGuid().ToString("N")+".json";WriteNew(root,pending,bytes,()=>faults?.Hit(QuestStoreFaultPoint.AfterPendingCommitHalfWritten));
        faults?.Hit(QuestStoreFaultPoint.AfterPendingCommitDurable);faults?.Hit(QuestStoreFaultPoint.BeforeCommitPublish);
        QuestStoreDurability.MoveNoReplace(Path.Combine(root,pending),Path.Combine(root,CommitName(sequence)));
        faults?.Hit(QuestStoreFaultPoint.AfterCommitPublish);SyncDirectory(root);faults?.Hit(QuestStoreFaultPoint.AfterCommitDirectorySync);
    }
    private static void WriteNew(string root,string name,byte[] bytes,Action? afterHalf=null)
    {
        using(var f=QuestStoreDurability.OpenFile(Path.Combine(root,name),FileMode.CreateNew,FileAccess.Write,FileShare.None,FileOptions.WriteThrough))
        {int half=bytes.Length/2;f.Write(bytes.AsSpan(0,half));afterHalf?.Invoke();f.Write(bytes.AsSpan(half));f.Flush(true);}SyncDirectory(root);
    }
    private static FileStream AcquireLease(string root)
    {var path=Path.Combine(root,"combat-quest.lease");if(File.Exists(path))NoLink(path);return QuestStoreDurability.OpenFile(path,FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);}
    private static string CheckedRoot(string directory)
    {
        if(!Path.IsPathFullyQualified(directory))throw new InvalidDataException("quest_store_absolute_path_required");string root=Path.GetFullPath(directory);
        if(root==Path.GetPathRoot(root))throw new InvalidDataException("quest_store_filesystem_root_forbidden");
        QuestStoreDurability.EnsureSupportedRoot(root);
        for(string? p=root;p is not null;p=Path.GetDirectoryName(p))if(File.Exists(p)||Directory.Exists(p))NoLink(p);return root;
    }
    private static void NoLink(string path){if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("quest_store_symlink_forbidden");}
    private static void ValidateDirectory(string root)
    {
        int count=0;foreach(string p in Directory.EnumerateFileSystemEntries(root))
        {if(++count>MaximumCommitCount*4+8)throw new InvalidDataException("quest_store_directory_budget");NoLink(p);string n=Path.GetFileName(p);if(Directory.Exists(p)||!(n==MarkerName||n=="combat-quest.lease"||CommitPattern.IsMatch(n)||StatePattern.IsMatch(n)||PendingPattern.IsMatch(n)))throw new InvalidDataException("quest_store_foreign_file_no_old_save_import");}
    }
    private static byte[] ReadFile(string root,string name,int limit)
    {
        if(name!=Path.GetFileName(name))throw new InvalidDataException("quest_store_path_escape");string p=Path.Combine(root,name);NoLink(p);
        using var f=new FileStream(p,FileMode.Open,FileAccess.Read,FileShare.Read);if(f.Length is <1||f.Length>limit)throw new InvalidDataException("quest_store_file_budget");byte[] bytes=new byte[(int)f.Length];f.ReadExactly(bytes);if(f.ReadByte()!=-1)throw new InvalidDataException("quest_store_file_changed");return bytes;
    }
    private static byte[] Bytes<T>(T value)=>JsonSerializer.SerializeToUtf8Bytes(value,Json);
    private static T Parse<T>(byte[] bytes)
    {using var d=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=64});Unique(d.RootElement);return JsonSerializer.Deserialize<T>(bytes,Json)??throw new InvalidDataException("quest_store_null_json");}
    private static void Unique(JsonElement e)
    {if(e.ValueKind==JsonValueKind.Object){var keys=new HashSet<string>(StringComparer.Ordinal);foreach(var p in e.EnumerateObject()){if(!keys.Add(p.Name))throw new InvalidDataException("quest_store_duplicate_json");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())Unique(v);}
    private static void SyncDirectory(string path)=>QuestStoreDurability.SyncDirectory(path);
    // JSON must preserve the exact same ordinal item-key identity used by the model and host.
    // Culture-sensitive default ImmutableSortedDictionary deserialization can merge distinct UTF16 keys.
    private sealed class OrdinalInventoryConverter:JsonConverter<ImmutableSortedDictionary<string,int>>
    {
        public override ImmutableSortedDictionary<string,int> Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)
        {
            if(reader.TokenType!=JsonTokenType.StartObject)throw new JsonException("quest_store_inventory_object_required");
            var values=ImmutableSortedDictionary.CreateBuilder<string,int>(StringComparer.Ordinal);
            while(reader.Read()&&reader.TokenType!=JsonTokenType.EndObject)
            {
                if(reader.TokenType!=JsonTokenType.PropertyName)throw new JsonException("quest_store_inventory_key_required");
                string key=reader.GetString()!;
                if(!reader.Read()||reader.TokenType!=JsonTokenType.Number||!reader.TryGetInt32(out int quantity))throw new JsonException("quest_store_inventory_integer_required");
                if(values.Count>=4096||values.ContainsKey(key))throw new JsonException("quest_store_inventory_duplicate_or_budget");
                values.Add(key,quantity);
            }
            if(reader.TokenType!=JsonTokenType.EndObject)throw new JsonException("quest_store_inventory_unclosed");
            return values.ToImmutable();
        }
        public override void Write(Utf8JsonWriter writer,ImmutableSortedDictionary<string,int> value,JsonSerializerOptions options)
        {
            writer.WriteStartObject();foreach(var item in value.OrderBy(p=>p.Key,StringComparer.Ordinal))writer.WriteNumber(item.Key,item.Value);writer.WriteEndObject();
        }
    }
    private sealed record Marker
    {public required int SchemaVersion{get;init;}public required string Profile{get;init;}public required string DurabilityContract{get;init;}public required string PolicySha256{get;init;}public required string CharacterId{get;init;}public required string GenesisCommitSha256{get;init;}public required string Quest1202SourceSha256{get;init;}public required string Quest1203SourceSha256{get;init;}public required string Quest1203PolicyId{get;init;}public required string CombatPolicySha256{get;init;}public required string RegistrySha256{get;init;}}
    private sealed record CommitRecord
    {public required int SchemaVersion{get;init;}public required string Profile{get;init;}public required string DurabilityContract{get;init;}public required string PolicySha256{get;init;}public required long Sequence{get;init;}public required string PreviousCommitSha256{get;init;}public required string AggregateFile{get;init;}public required string AggregateSha256{get;init;}public required string QuestCheckpointSha256{get;init;}public required string InventorySha256{get;init;}}
    private sealed record Aggregate
    {public required int SchemaVersion{get;init;}public required string Profile{get;init;}public required string DurabilityContract{get;init;}public required string PolicySha256{get;init;}public required long StoreRevision{get;init;}public required string CharacterId{get;init;}public required string Name{get;init;}public required QuestWorldPosition Position{get;init;}public required ImmutableSortedDictionary<string,int> Inventory{get;init;}public required JsonElement QuestSnapshot{get;init;}public required CombatSnapshot? Combat{get;init;}public required KillQuestProgress KillQuest{get;init;}public required GuideQuestProgress GuideQuest{get;init;}public required string RegistrySha256{get;init;}}
}
