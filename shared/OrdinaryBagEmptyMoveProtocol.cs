using System.Text.Json.Serialization;
namespace Jianxia2.Shared;
// NEW V2 witnessed vacancy, independent from the existing nonempty swap.
public static class OrdinaryBagEmptyMoveOp { public const ushort Move=2427, Reply=2428; }
public sealed record OrdinaryBagEmptyMoveCommand(
 [property:JsonRequired]int Generation,[property:JsonRequired]long ExpectedActorRevision,
 [property:JsonRequired]long ExpectedPlayerRevision,[property:JsonRequired]int ExpectedMoveRevision,
 [property:JsonRequired]int SourceCell,[property:JsonRequired]int TargetCell,
 [property:JsonRequired]long SourceInstance,[property:JsonRequired]int SourceGeneration);
public sealed record OrdinaryBagEmptyMoveRequest : Versioned
{
 [JsonRequired]public string Session {get;init;}="";
 [JsonRequired]public OrdinaryBagEmptyMoveCommand Command {get;init;}=null!;
}
public sealed record OrdinaryBagEmptyMoveAck([property:JsonRequired]string RequestId,
 [property:JsonRequired]OrdinaryBagEmptyMoveCommand Command,[property:JsonRequired]int MoveRevision);
public sealed record OrdinaryBagEmptyMoveReply : Versioned
{
 [JsonRequired]public bool Accepted {get;init;}
 [JsonRequired]public bool Saved {get;init;}
 [JsonRequired]public bool WasReplay {get;init;}
 [JsonRequired]public string Outcome {get;init;}="unknown";
 [JsonRequired]public string Code {get;init;}="";
 public OrdinaryBagEmptyMoveAck? Acknowledgement {get;init;}
 public OrdinaryStorageState? State {get;init;}
}
public static class OrdinaryBagEmptyMoveRules
{
 public const int MaximumReceipts=256;
 public static bool Shape(OrdinaryBagEmptyMoveCommand? q)=>q is not null&&q.Generation>0&&q.ExpectedActorRevision>0&&q.ExpectedPlayerRevision>0&&
 q.ExpectedMoveRevision is >=0 and <MaximumReceipts&&q.SourceCell is >=0 and <64&&q.TargetCell is >=0 and <64&&q.SourceCell!=q.TargetCell&&q.SourceInstance>0&&q.SourceGeneration==1;
}
