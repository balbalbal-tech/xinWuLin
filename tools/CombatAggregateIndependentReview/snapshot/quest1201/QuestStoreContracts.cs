using System.Collections.Immutable;
using XinWuLin.NewQuest1201;

namespace XinWuLin.NewQuest1201.Persistence;

public sealed record QuestWorldPosition(int MapId,long MapEpoch,long Revision,double X,double Y,double Z)
{
    public Position Point => new(X,Y,Z);
}

public sealed record QuestStoreSnapshot(long StoreRevision,string AggregateSha256,string CharacterId,string Name,
    QuestWorldPosition Position,ImmutableSortedDictionary<string,int> Inventory,QuestState Quest,string InventorySha256);

/// <summary>Trusted server boundary. Never deserialize an implementation or Snapshot from a client.</summary>
public interface IQuestStateStore
{
    QuestStoreSnapshot Read();
    QuestStoreSnapshot CommitQuest(QuestStoreSnapshot expected,ApplyResult proposal);
}

public sealed class QuestStoreConflictException(string reason):InvalidOperationException(reason);
public sealed class QuestStoreFaultedException(string reason,Exception? inner=null):IOException(reason,inner);

public enum QuestStoreFaultPoint { AfterSnapshotHalfWritten,AfterSnapshotDurable,AfterPendingCommitHalfWritten,AfterPendingCommitDurable,BeforeCommitPublish,AfterCommitPublish,AfterCommitDirectorySync }
/// <summary>Test-only fault/crash injection. Production passes null.</summary>
public interface IQuestStoreFaultInjector { void Hit(QuestStoreFaultPoint point); }
