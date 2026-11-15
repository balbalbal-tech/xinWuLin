using System.Text.Json.Serialization;
namespace Jianxia2.Shared;
// NEW opt-in single-encounter lethal training. No client-supplied capability grants authority.
public static class OrdinaryLethalTrainingOp
{ public const ushort Read=2510,Begin=2511,Pause=2512,Resume=2513,End=2514,Revive=2515,Check=2516,Reply=2517,Changed=2518; }
public static class OrdinaryLethalTrainingContract
{
 public const int Version=1,RequestBytes=8192,ReplyBytes=16384,MaximumHits=20,MaximumEncounters=1;
 public const string Policy="new-ordinary-lethal-training-v1";
}
// Read remains available to an authenticated current dead owner; Target only proposes a new Begin.
public sealed record OrdinaryLethalTrainingReadRequest:Versioned
{
 [JsonRequired]public PracticeTargetRef? Target{get;init;}
 [JsonRequired]public int Generation{get;init;}
 [JsonRequired]public string MovementSession{get;init;}="";
 [JsonRequired]public string EncounterId{get;init;}="";
}
public sealed record OrdinaryLethalTrainingCommand
{
 [JsonRequired]public int Generation{get;init;}
 [JsonRequired]public string MovementSession{get;init;}="";
 [JsonRequired]public long PlayerBefore{get;init;}
 [JsonRequired]public long ActorBefore{get;init;}
 [JsonRequired]public long PositionRevision{get;init;}
 [JsonRequired]public string EncounterId{get;init;}="";
 [JsonRequired]public int LifeSequence{get;init;}
 [JsonRequired]public string DeathId{get;init;}="";
 [JsonRequired]public PracticeTargetRef? Target{get;init;}
}
public sealed record OrdinaryLethalTrainingMutationRequest:Versioned
{
 [JsonRequired]public string AdmissionToken{get;init;}="";
 [JsonRequired]public OrdinaryLethalTrainingCommand Command{get;init;}=null!;
}
public sealed record OrdinaryLethalTrainingControlRequest:Versioned
{
 [JsonRequired]public int Generation{get;init;}
 [JsonRequired]public string MovementSession{get;init;}="";
 [JsonRequired]public string EncounterId{get;init;}="";
 [JsonRequired]public int LifeSequence{get;init;}
 [JsonRequired]public long ControlSequence{get;init;}
 [JsonRequired]public long PlayerBefore{get;init;}
 [JsonRequired]public long ActorBefore{get;init;}
 [JsonRequired]public long PositionRevision{get;init;}
}
// Check does not require current alive status or current mutation cuts.
// Query RequestId is new; the original mutation nonce/op/token/command are immutable.
public sealed record OrdinaryLethalTrainingCheckRequest:Versioned
{
 [JsonRequired]public string OriginalRequestId{get;init;}="";
 [JsonRequired]public ushort OriginalOp{get;init;}
 [JsonRequired]public string AdmissionToken{get;init;}="";
 [JsonRequired]public OrdinaryLethalTrainingCommand Command{get;init;}=null!;
}
public sealed record OrdinaryLethalTrainingState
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
 [JsonRequired]public string EncounterId{get;init;}="";
 [JsonRequired]public int LifeSequence{get;init;}
 [JsonRequired]public string DeathId{get;init;}="";
 [JsonRequired]public string ActiveEncounterId{get;init;}="";
 [JsonRequired]public PracticeTargetRef? Target{get;init;}
 [JsonRequired]public string Status{get;init;}="";
 [JsonRequired]public int HitCount{get;init;}
 [JsonRequired]public int PlayerHp{get;init;}
 [JsonRequired]public int PlayerMaxHp{get;init;}
 [JsonRequired]public long ControlHighWater{get;init;}
 [JsonRequired]public bool CanBegin{get;init;}
 [JsonRequired]public bool CanPause{get;init;}
 [JsonRequired]public bool CanResume{get;init;}
 [JsonRequired]public bool CanEnd{get;init;}
 [JsonRequired]public bool CanRevive{get;init;}
 [JsonRequired]public bool CanReconcile{get;init;}
 [JsonRequired]public string Code{get;init;}="";
}
public sealed record OrdinaryLethalTrainingAcknowledgement
{
 [JsonRequired]public string OriginalRequestId{get;init;}="";
 [JsonRequired]public ushort OriginalOp{get;init;}
 [JsonRequired]public string AdmissionToken{get;init;}="";
 [JsonRequired]public OrdinaryLethalTrainingCommand Command{get;init;}=null!;
 [JsonRequired]public string EncounterId{get;init;}="";
}
public sealed record OrdinaryLethalTrainingReply:Versioned
{
 [JsonRequired]public OrdinaryLethalTrainingAcknowledgement? Acknowledgement{get;init;}
 [JsonRequired]public ushort RequestOp{get;init;}
 [JsonRequired]public bool Accepted{get;init;}
 [JsonRequired]public bool Saved{get;init;}
 [JsonRequired]public bool WasReplay{get;init;}
 [JsonRequired]public string Outcome{get;init;}="";
 [JsonRequired]public string OriginalRequestId{get;init;}="";
 [JsonRequired]public long ControlSequence{get;init;}
 [JsonRequired]public string RequestedEncounterId{get;init;}="";
 [JsonRequired]public bool RequestedEncounterStopped{get;init;}
 [JsonRequired]public string Code{get;init;}="";
 [JsonRequired]public OrdinaryLethalTrainingState? State{get;init;}
}
// Unsolicited accepted projection, never clears a mutation/control unknown.
// A committed Revive ACK alone does not authorize movement: wait for matching authoritative state/world cuts.
public sealed record OrdinaryLethalTrainingChanged:Versioned
{
 [JsonRequired]public OrdinaryLethalTrainingState State{get;init;}=null!;
}
