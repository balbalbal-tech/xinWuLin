using System.Text.Json.Serialization;
namespace Jianxia2.Shared;
// NEW opt-in nonlethal retaliation. No client-supplied capability grants authority.
public static class OrdinaryRetaliationOp
{ public const ushort Read=2500,Start=2501,Pause=2502,Resume=2503,Close=2504,Check=2505,Reply=2506,Changed=2507; }
public static class OrdinaryRetaliationContract
{
 public const int Version=1,RequestBytes=8192,ReplyBytes=16384,MaximumHits=16,MaximumSessions=4;
 public const string Policy="new-ordinary-practice-retaliation-v1";
}
public sealed record OrdinaryRetaliationReadRequest:Versioned
{
 [JsonRequired]public PracticeTargetRef? Target{get;init;}
 [JsonRequired]public int Generation{get;init;}
 [JsonRequired]public string MovementSession{get;init;}="";
 [JsonRequired]public string SessionId{get;init;}="";
}
public sealed record OrdinaryRetaliationCommand
{
 [JsonRequired]public int Generation{get;init;}
 [JsonRequired]public string MovementSession{get;init;}="";
 [JsonRequired]public long PlayerBefore{get;init;}
 [JsonRequired]public long ActorBefore{get;init;}
 [JsonRequired]public long PositionRevision{get;init;}
 [JsonRequired]public string SessionId{get;init;}="";
 [JsonRequired]public PracticeTargetRef? Target{get;init;}
}
public sealed record OrdinaryRetaliationMutationRequest:Versioned
{
 [JsonRequired]public string AdmissionToken{get;init;}="";
 [JsonRequired]public OrdinaryRetaliationCommand Command{get;init;}=null!;
}
public sealed record OrdinaryRetaliationControlRequest:Versioned
{
 [JsonRequired]public int Generation{get;init;}
 [JsonRequired]public string MovementSession{get;init;}="";
 [JsonRequired]public string SessionId{get;init;}="";
 [JsonRequired]public long ControlSequence{get;init;}
 [JsonRequired]public long PlayerBefore{get;init;}
 [JsonRequired]public long ActorBefore{get;init;}
 [JsonRequired]public long PositionRevision{get;init;}
}
// Query RequestId is new; the original mutation nonce/op/token/command are immutable.
public sealed record OrdinaryRetaliationCheckRequest:Versioned
{
 [JsonRequired]public string OriginalRequestId{get;init;}="";
 [JsonRequired]public ushort OriginalOp{get;init;}
 [JsonRequired]public string AdmissionToken{get;init;}="";
 [JsonRequired]public OrdinaryRetaliationCommand Command{get;init;}=null!;
}
public sealed record OrdinaryRetaliationState
{
 [JsonRequired]public int Version{get;init;}
 [JsonRequired]public string PolicyId{get;init;}="";
 [JsonRequired]public uint CharacterId{get;init;}
 [JsonRequired]public int Generation{get;init;}
 [JsonRequired]public long PlayerRevision{get;init;}
 [JsonRequired]public long ActorRevision{get;init;}
 [JsonRequired]public long PositionRevision{get;init;}
 [JsonRequired]public string MovementSession{get;init;}="";
 [JsonRequired]public int GsMap{get;init;}
 [JsonRequired]public bool Saved{get;init;}
 [JsonRequired]public string AdmissionToken{get;init;}="";
 [JsonRequired]public string SessionId{get;init;}="";
 [JsonRequired]public string ActiveSessionId{get;init;}="";
 [JsonRequired]public PracticeTargetRef? Target{get;init;}
 [JsonRequired]public string Status{get;init;}="";
 [JsonRequired]public int HitCount{get;init;}
 [JsonRequired] public OrdinaryLethalHealthProjection? LethalHealth{get;init;}
 [JsonRequired]public int PlayerHp{get;init;}
 [JsonRequired]public int PlayerMaxHp{get;init;}
 [JsonRequired]public long ControlHighWater{get;init;}
 [JsonRequired]public bool CanStart{get;init;}
 [JsonRequired]public bool CanPause{get;init;}
 [JsonRequired]public bool CanResume{get;init;}
 [JsonRequired]public bool CanClose{get;init;}
 [JsonRequired]public bool CanReconcile{get;init;}
 [JsonRequired]public string Code{get;init;}="";
}
public sealed record OrdinaryRetaliationAcknowledgement
{
 [JsonRequired]public string OriginalRequestId{get;init;}="";
 [JsonRequired]public ushort OriginalOp{get;init;}
 [JsonRequired]public string AdmissionToken{get;init;}="";
 [JsonRequired]public OrdinaryRetaliationCommand Command{get;init;}=null!;
 [JsonRequired]public string SessionId{get;init;}="";
}
public sealed record OrdinaryRetaliationReply:Versioned
{
 [JsonRequired]public OrdinaryRetaliationAcknowledgement? Acknowledgement{get;init;}
 [JsonRequired]public ushort RequestOp{get;init;}
 [JsonRequired]public bool Accepted{get;init;}
 [JsonRequired]public bool Saved{get;init;}
 [JsonRequired]public bool WasReplay{get;init;}
 [JsonRequired]public string Outcome{get;init;}="";
 [JsonRequired]public string OriginalRequestId{get;init;}="";
 [JsonRequired]public long ControlSequence{get;init;}
 [JsonRequired]public string RequestedSessionId{get;init;}="";
 [JsonRequired]public bool RequestedSessionStopped{get;init;}
 [JsonRequired]public string Code{get;init;}="";
 [JsonRequired]public OrdinaryRetaliationState? State{get;init;}
}
// Unsolicited accepted projection, never an acknowledgement of a client mutation.
public sealed record OrdinaryRetaliationChanged:Versioned
{
 [JsonRequired]public OrdinaryRetaliationState State{get;init;}=null!;
}
