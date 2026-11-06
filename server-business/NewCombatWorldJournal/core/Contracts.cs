using System.Runtime.CompilerServices;
using XinWuLin.NewCombatWorldAggregate;

[assembly: InternalsVisibleTo("Tests")]
namespace XinWuLin.NewCombatWorldJournal;

public enum WorldOperation { Attack=1,OwnerMovement=2,TargetPose=3,Respawn=4 }
// A server-owned operation, not a client wire message. Positions and time require a trusted producer.
public sealed record WorldCommand(Guid OperationId,Guid WorldId,uint MapId,long MapEpoch,WorldOperation Kind,long ExpectedWorldRevision,long ServerTime,
    long OwnerMovementRevision,long TargetGeneration,long TargetCombatRevision,long TargetPoseRevision,
    PlanePosition? Position,WorldAttackIntent? AttackIntent);
public sealed record WorldCommitReceipt(WorldCommand Command,string BeforeStateHash,WorldSnapshot After,WorldAttackReceipt? AttackReceipt);
public enum WorldStoreOutcome { Rejected,LockUnavailable,Committed,Replay,OutcomeUnknown }
public sealed record WorldStoreResult(WorldStoreOutcome Outcome,string Code,WorldCommitReceipt? Receipt,WorldSnapshot? Current)
{public bool Accepted=>Outcome is WorldStoreOutcome.Committed or WorldStoreOutcome.Replay;}
public sealed record WorldStoreOpen(bool Accepted,string Code,WorldJournal? Store,WorldSnapshot? Current);
public sealed record WorldStoreRead(bool Accepted,string Code,WorldSnapshot? Current,WorldCommitReceipt? Receipt);
public sealed record WorldRevisionRead(bool Accepted,string Code,WorldSnapshot? Requested,WorldSnapshot? Current);
internal sealed record Manifest(int Schema,string Format,string SourceFingerprint,WorldDefinition Definition,string InitialHash);
internal sealed record Payload(long Revision,string PreviousHash,WorldCommitReceipt Receipt);
internal sealed record Envelope(int Schema,string PayloadHash,Payload Payload);
internal sealed class StoreFailure(string code):Exception(code){public string Code{get;}=code;}
internal static class StoreTestHooks
{
    internal static Action<string>? AfterStageFlushed=null;
    internal static Action<string>? AfterPublished=null;
}
