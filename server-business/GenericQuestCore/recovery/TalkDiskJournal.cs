using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using XinWuLin.GenericNewQuest;
using XinWuLin.NewQuest1201.Persistence.Durability;
namespace XinWuLin.GenericQuestTalkRecovery;

public enum PublicationFault { BeforePublish,AfterPublishBeforeDirectorySync,AfterDirectorySyncBeforeAck }

// Independent, bounded candidate store. Not a schema5 sidecar, and not a second
// live-player XP writer. Only this journal's derived test Aggregate.TotalEarned exists.
public sealed class TalkDiskJournal:IRecoverableQuestJournal,IDisposable
{
    public const string Profile="ISOLATED-NEW-generic-talk-journal-v1";
    public const int MaxCommits=128,MaxRecordBytes=256*1024;
    public const long MaxStoreBytes=4*1024*1024;
    static readonly Regex CommitNamePattern=new("^commit-[0-9]{6}\\.json$",RegexOptions.CultureInvariant);
    static readonly Regex PendingPattern=new("^pending-[0-9a-f]{32}\\.tmp$",RegexOptions.CultureInvariant);
    static readonly JsonSerializerOptions Json=new(){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=32};
    const string Zero="0000000000000000000000000000000000000000000000000000000000000000";
    readonly object gate=new();readonly string root;readonly Deployment deployment;readonly FileStream lease;readonly Marker marker;
    readonly HashSet<string> transactions=new(StringComparer.Ordinal);
    Aggregate? current;string previousRecord=Zero;int count;bool disposed,busy;
    public bool IsFaulted{get;private set;}
    public Action<PublicationFault>? FaultInjector {private get;set;}
    sealed record Marker(int Version,string Profile,string Policy,string DeploymentSha256,string CharacterId,string Durability);
    sealed record Entry(int Version,string PreviousRecordSha256,QuestTransaction Transaction);
    TalkDiskJournal(string root,Deployment d,FileStream lease,Marker marker){this.root=root;deployment=d;this.lease=lease;this.marker=marker;}

    public static TalkDiskJournal Create(string directory,Deployment d,string characterId)
    {
        RecoveryRules.RequireTalkDeployment(d);string root=Path.GetFullPath(directory);QuestStoreDurability.EnsureSupportedRoot(root);
        if(string.IsNullOrWhiteSpace(characterId)||characterId.Length>128)throw new InvalidDataException("journal_character");
        if(Directory.Exists(root)&&Directory.EnumerateFileSystemEntries(root).Any())throw new InvalidDataException("journal_fresh_empty_required");
        QuestStoreDurability.PrepareNewDirectory(root);QuestStoreDurability.SyncDirectory(Path.GetDirectoryName(root)!);
        var lease=Lease(root);
        try
        {
            if(Directory.EnumerateFileSystemEntries(root).Any(p=>Path.GetFileName(p)!="owner.lease"))throw new InvalidDataException("journal_creation_race");
            var marker=new Marker(1,Profile,Policy.Version,d.Sha256,characterId,QuestStoreDurability.ContractId);byte[] bytes=Bytes(marker);
            WriteNew(Path.Combine(root,"marker.json"),bytes);QuestStoreDurability.SyncDirectory(root);
            return new(root,d,lease,marker);
        }
        catch{lease.Dispose();throw;}
    }
    public static TalkDiskJournal Open(string directory,Deployment d,string characterId)
    {
        RecoveryRules.RequireTalkDeployment(d);string root=Path.GetFullPath(directory);QuestStoreDurability.EnsureSupportedRoot(root);
        if(!Directory.Exists(root))throw new InvalidDataException("journal_missing_not_created");
        var lease=Lease(root);
        try
        {
            DirectoryBudget(root);var marker=Read<Marker>(Path.Combine(root,"marker.json"),4096);
            if(marker!=new Marker(1,Profile,Policy.Version,d.Sha256,characterId,QuestStoreDurability.ContractId))throw new InvalidDataException("journal_policy_source_or_owner_changed");
            var journal=new TalkDiskJournal(root,d,lease,marker);
            var files=Directory.EnumerateFiles(root).Select(Path.GetFileName).Where(n=>CommitNamePattern.IsMatch(n!)).Order(StringComparer.Ordinal).ToArray();
            if(files.Length is <1 or >MaxCommits)throw new InvalidDataException("journal_incomplete_or_commit_budget");
            for(int i=0;i<files.Length;i++)
            {
                if(files[i]!=CommitName(i))throw new InvalidDataException("journal_commit_gap");
                string path=Path.Combine(root,files[i]!);var entry=Read<Entry>(path,MaxRecordBytes);
                if(entry.Version!=1||entry.PreviousRecordSha256!=journal.previousRecord||entry.Transaction.After.CharacterId!=characterId||!journal.transactions.Add(entry.Transaction.TransactionId))throw new InvalidDataException("journal_chain_or_transaction_identity");
                RecoveryRules.Transition(d,journal.current,entry.Transaction);
                journal.current=entry.Transaction.After;journal.previousRecord=Policy.Hash(entry);journal.count++;
            }
            return journal;
        }
        catch{lease.Dispose();throw;}
    }
    public Aggregate ReadRecovered(string deploymentSha256)
    {lock(gate){Check();if(busy)throw new InvalidOperationException("journal_reentrant");if(deploymentSha256!=deployment.Sha256||current is null)throw new InvalidDataException("journal_recovery_scope");return current;}}
    public JournalAck Commit(QuestTransaction tx)
    {
        lock(gate)
        {
            Check();if(busy)throw new InvalidOperationException("journal_reentrant");busy=true;
            try
            {
                if(tx is null||tx.After.CharacterId!=marker.CharacterId)throw new InvalidDataException("journal_transaction_owner");
                if(current is null?tx.BeforeRevision!=-1:tx.BeforeRevision!=current.Revision||tx.BeforeSha256!=Policy.Hash(current))return new(CommitStatus.Rejected,"","");
                if(transactions.Contains(tx.TransactionId))return new(CommitStatus.Rejected,"","");
                RecoveryRules.Transition(deployment,current,tx);
                if(count>=MaxCommits)throw new InvalidDataException("journal_commit_budget");
                var entry=new Entry(1,previousRecord,tx);byte[] bytes=Bytes(entry);
                if(bytes.Length>MaxRecordBytes||DirectoryBudget(root)+bytes.Length>MaxStoreBytes)throw new InvalidDataException("journal_byte_budget");
                // From first byte write onward any failure is outcome-unknown; never return
                // success before publication + directory sync. Orphan pending files stay bounded.
                try
                {
                    string pending=Path.Combine(root,"pending-"+Guid.NewGuid().ToString("N")+".tmp");WriteNew(pending,bytes);
                    FaultInjector?.Invoke(PublicationFault.BeforePublish);
                    QuestStoreDurability.MoveNoReplace(pending,Path.Combine(root,CommitName(count)));
                    FaultInjector?.Invoke(PublicationFault.AfterPublishBeforeDirectorySync);
                    QuestStoreDurability.SyncDirectory(root);
                    FaultInjector?.Invoke(PublicationFault.AfterDirectorySyncBeforeAck);
                    current=tx.After;previousRecord=Policy.Hash(entry);count++;transactions.Add(tx.TransactionId);
                    return new(CommitStatus.Applied,tx.TransactionSha256,tx.AfterSha256);
                }
                catch{IsFaulted=true;return new(CommitStatus.OutcomeUnknown,"","");}
            }
            finally{busy=false;}
        }
    }
    void Check(){if(disposed)throw new ObjectDisposedException(nameof(TalkDiskJournal));if(IsFaulted)throw new InvalidOperationException("journal_outcome_unknown_requires_reopen");}
    public void Dispose(){lock(gate){if(disposed)return;if(busy)throw new InvalidOperationException("journal_reentrant_dispose");disposed=true;lease.Dispose();}}
    static string CommitName(int i)=>$"commit-{i:D6}.json";
    static FileStream Lease(string root)=>QuestStoreDurability.OpenFile(Path.Combine(root,"owner.lease"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
    static byte[] Bytes<T>(T value)=>JsonSerializer.SerializeToUtf8Bytes(value,Json);
    static T Read<T>(string path,int max)
    {
        using var f=QuestStoreDurability.OpenFile(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        long size=f.Length;if(size<=0||size>max)throw new InvalidDataException("journal_file_budget");byte[] data=new byte[checked((int)size)];f.ReadExactly(data);if(f.ReadByte()!=-1)throw new InvalidDataException("journal_file_grew");
        var parsed=JsonSerializer.Deserialize<T>(data,Json)??throw new InvalidDataException("journal_null");
        // Only our exact canonical serializer output is admitted: rejects duplicate/unknown
        // keys, missing/defaulted fields and edited computed TotalEarned without coercion.
        if(!data.AsSpan().SequenceEqual(Bytes(parsed)))throw new InvalidDataException("journal_noncanonical");return parsed;
    }
    static void WriteNew(string path,byte[] bytes)
    {using var f=QuestStoreDurability.OpenFile(path,FileMode.CreateNew,FileAccess.Write,FileShare.None,FileOptions.WriteThrough);f.Write(bytes);f.Flush(flushToDisk:true);}
    static long DirectoryBudget(string root)
    {
        long size=0;int entries=0,pending=0;
        foreach(string p in Directory.EnumerateFileSystemEntries(root))
        {
            if(++entries>MaxCommits+10)throw new InvalidDataException("journal_entry_budget");var a=File.GetAttributes(p);
            if((a&(FileAttributes.Directory|FileAttributes.ReparsePoint))!=0)throw new InvalidDataException("journal_regular_file_only");
            string name=Path.GetFileName(p);bool isPending=PendingPattern.IsMatch(name);
            if(name is not("marker.json" or "owner.lease")&&!CommitNamePattern.IsMatch(name)&&!isPending)throw new InvalidDataException("journal_unknown_file");
            if(isPending&&++pending>8)throw new InvalidDataException("journal_orphan_budget");long length=new FileInfo(p).Length;
            if(length>MaxRecordBytes)throw new InvalidDataException("journal_file_budget");size=checked(size+length);if(size>MaxStoreBytes)throw new InvalidDataException("journal_store_budget");
        }
        return size;
    }
}
