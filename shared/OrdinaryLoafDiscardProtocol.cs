using System.Text.Json.Serialization;
namespace Jianxia2.Shared;
// NEW recipe-1 surplus disposal only after verified completion 282. Not bandage disposal.
public static class OrdinaryLoafDiscardOp
{ public const ushort Read=2524,Discard=2525,Check=2526,Reply=2527; }
public static class OrdinaryLoafDiscardContract
{ public const int Version=1,MaximumReceipts=128,BagCells=64,RequestBytes=8192,ReplyBytes=32768; }
public sealed record OrdinaryLoafDiscardCommand(
 [property:JsonRequired]int Generation,
 [property:JsonRequired]long ExpectedPlayerRevision,
 [property:JsonRequired]long ExpectedActorRevision,
 [property:JsonRequired]int ExpectedDiscardRevision,
 [property:JsonRequired]long InstanceId,
 [property:JsonRequired]int ItemGeneration,
 [property:JsonRequired]int BagCell);
public sealed record OrdinaryLoafDiscardIntent
{
 [JsonRequired]public string AdmissionToken{get;init;}="";
 [JsonRequired]public string MovementSession{get;init;}="";
 [JsonRequired]public long PositionRevision{get;init;}
 [JsonRequired]public int GsMap{get;init;}
 [JsonRequired]public OrdinaryLoafDiscardCommand Command{get;init;}=null!;
}
public sealed record OrdinaryLoafDiscardReadRequest:Versioned
{
 [JsonRequired]public int Generation{get;init;}
 [JsonRequired]public string MovementSession{get;init;}="";
}
public sealed record OrdinaryLoafDiscardRequest:Versioned
{ [JsonRequired]public OrdinaryLoafDiscardIntent Intent{get;init;}=null!; }
// RequestId is this independent query. OriginalRequestId/Intent never become a new mutation.
public sealed record OrdinaryLoafDiscardCheckRequest:Versioned
{
 [JsonRequired]public string OriginalRequestId{get;init;}="";
 [JsonRequired]public OrdinaryLoafDiscardIntent Intent{get;init;}=null!;
}
public sealed record OrdinaryLoafDiscardItem([property:JsonRequired]long InstanceId,[property:JsonRequired]int Generation,[property:JsonRequired]int BagCell);
public sealed record OrdinaryLoafDiscardState
{
 [JsonRequired]public uint CharacterId{get;init;}
 [JsonRequired]public int Generation{get;init;}
 [JsonRequired]public long ActorRevision{get;init;}
 [JsonRequired]public long PlayerRevision{get;init;}
 [JsonRequired]public long PositionRevision{get;init;}
 [JsonRequired]public int GsMap{get;init;}
 [JsonRequired]public string MovementSession{get;init;}="";
 [JsonRequired]public string AdmissionToken{get;init;}="";
 [JsonRequired]public bool Saved{get;init;}
 [JsonRequired]public bool Completed282{get;init;}
 [JsonRequired]public bool CanDiscard{get;init;}
 [JsonRequired]public int DiscardRevision{get;init;}
 [JsonRequired]public string Code{get;init;}="";
 [JsonRequired]public IReadOnlyList<OrdinaryLoafDiscardItem> Items{get;init;}=[];
}
// The echoed admission/session are request correlation, not cold authentication of a live lease.
public sealed record OrdinaryLoafDiscardAcknowledgement
{
 [JsonRequired]public string OriginalRequestId{get;init;}="";
 [JsonRequired]public OrdinaryLoafDiscardIntent Intent{get;init;}=null!;
 [JsonRequired]public int DiscardRevision{get;init;}
 [JsonRequired]public long PlayerRevision{get;init;}
 [JsonRequired]public long ActorRevision{get;init;}
}
public sealed record OrdinaryLoafDiscardReply:Versioned
{
 [JsonRequired]public ushort RequestOpcode{get;init;}
 [JsonRequired]public bool Accepted{get;init;}
 [JsonRequired]public bool Saved{get;init;}
 [JsonRequired]public bool WasReplay{get;init;}
 [JsonRequired]public string Outcome{get;init;}="unknown";
 [JsonRequired]public string Code{get;init;}="";
 public OrdinaryLoafDiscardState? State{get;init;}
 public OrdinaryLoafDiscardAcknowledgement? Acknowledgement{get;init;}
}
