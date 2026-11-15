using System.Text.Json.Serialization;
namespace Jianxia2.Shared;
// NEW explicit disposal at the ordinary storage keeper. No refund or reward.
public static class OrdinaryBandageDiscardOp { public const ushort Discard=2425, Reply=2426; }
public sealed record OrdinaryBandageDiscardCommand(
 [property:JsonRequired]int Generation,[property:JsonRequired]long ExpectedActorRevision,
 [property:JsonRequired]long ExpectedPlayerRevision,[property:JsonRequired]int ExpectedDiscardRevision,
 [property:JsonRequired]int BagCell,[property:JsonRequired]long InstanceId,[property:JsonRequired]int ItemGeneration);
public sealed record OrdinaryBandageDiscardRequest : Versioned
{
 [JsonRequired] public string Session {get;init;}="";
 [JsonRequired] public OrdinaryBandageDiscardCommand Command {get;init;}=null!;
}
public sealed record OrdinaryBandageDiscardAck([property:JsonRequired]string RequestId,
 [property:JsonRequired]OrdinaryBandageDiscardCommand Command,[property:JsonRequired]int DiscardRevision);
public sealed record OrdinaryBandageDiscardReply : Versioned
{
 [JsonRequired] public bool Accepted {get;init;}
 [JsonRequired] public bool Saved {get;init;}
 [JsonRequired] public bool WasReplay {get;init;}
 [JsonRequired] public string Outcome {get;init;}="unknown";
 [JsonRequired] public string Code {get;init;}="";
 public OrdinaryBandageDiscardAck? Acknowledgement {get;init;}
 public OrdinaryStorageState? State {get;init;}
}
public static class OrdinaryBandageDiscardRules
{
 public const int MaximumReceipts=64;
 public static bool Shape(OrdinaryBandageDiscardCommand? q)=>q is not null&&q.Generation>0&&q.ExpectedActorRevision>0&&q.ExpectedPlayerRevision>0&&
 q.ExpectedDiscardRevision is >=0 and <MaximumReceipts&&q.BagCell is >=0 and <64&&q.InstanceId>0&&q.ItemGeneration==1;
}
