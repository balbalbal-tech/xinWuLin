using System.Text.Json.Serialization;
namespace Jianxia2.Shared;
// NEW one lifetime recovery before upgrading skill 35. Not rest, regeneration or a cast-budget reset.
public static class OrdinaryEarlyGasOp
{ public const ushort Read=2520,Recover=2521,Check=2522,Reply=2523; }
public static class OrdinaryEarlyGasContract
{
    public const int Version=1,RequestBytes=8192,ReplyBytes=16384;
    public const string Policy="new-ordinary-early-gas-v1";
}
public sealed record OrdinaryEarlyGasReadRequest:Versioned
{
    [JsonRequired]public int Generation{get;init;}
    [JsonRequired]public string MovementSession{get;init;}="";
}
public sealed record OrdinaryEarlyGasCommand
{
    [JsonRequired]public int Generation{get;init;}
    [JsonRequired]public string MovementSession{get;init;}="";
    [JsonRequired]public long PositionRevision{get;init;}
    [JsonRequired]public long ExpectedActorRevision{get;init;}
    [JsonRequired]public long ExpectedPlayerRevision{get;init;}
    [JsonRequired]public long ExpectedCombatRevision{get;init;}
    [JsonRequired]public long CastSequenceCut{get;init;}
    [JsonRequired]public long TargetId{get;init;}
    [JsonRequired]public int TargetGeneration{get;init;}
    [JsonRequired]public long TargetRevision{get;init;}
}
public sealed record OrdinaryEarlyGasRecoverRequest:Versioned
{
    [JsonRequired]public string AdmissionToken{get;init;}="";
    [JsonRequired]public OrdinaryEarlyGasCommand Command{get;init;}=null!;
}
// A separate query nonce; never retry the mutation. Check remains available after upgrading 35.
public sealed record OrdinaryEarlyGasCheckRequest:Versioned
{
    [JsonRequired]public string OriginalRequestId{get;init;}="";
    [JsonRequired]public string AdmissionToken{get;init;}="";
    [JsonRequired]public OrdinaryEarlyGasCommand Command{get;init;}=null!;
}
public sealed record OrdinaryEarlyGasState
{
    [JsonRequired]public int Version{get;init;}
    [JsonRequired]public string PolicyId{get;init;}="";
    [JsonRequired]public uint CharacterId{get;init;}
    [JsonRequired]public int Generation{get;init;}
    [JsonRequired]public string MovementSession{get;init;}="";
    [JsonRequired]public int GsMap{get;init;}
    [JsonRequired]public long PlayerRevision{get;init;}
    [JsonRequired]public long ActorRevision{get;init;}
    [JsonRequired]public long CombatRevision{get;init;}
    [JsonRequired]public long PositionRevision{get;init;}
    [JsonRequired]public bool Saved{get;init;}
    [JsonRequired]public int Gas{get;init;}
    [JsonRequired]public int MaxGas{get;init;}
    [JsonRequired]public bool Used{get;init;}
    [JsonRequired]public bool CanRecover{get;init;}
    [JsonRequired]public string Code{get;init;}="";
    [JsonRequired]public string AdmissionToken{get;init;}="";
    [JsonRequired]public OrdinaryEarlyGasCommand? Command{get;init;}
}
// Token/session echo associates the reply with this caller's intent; it is not a cold-root certificate.
public sealed record OrdinaryEarlyGasAcknowledgement
{
    [JsonRequired]public string OriginalRequestId{get;init;}="";
    [JsonRequired]public ushort OriginalOp{get;init;}
    [JsonRequired]public string AdmissionToken{get;init;}="";
    [JsonRequired]public OrdinaryEarlyGasCommand Command{get;init;}=null!;
}
public sealed record OrdinaryEarlyGasReply:Versioned
{
    [JsonRequired]public ushort RequestOp{get;init;}
    [JsonRequired]public bool Accepted{get;init;}
    [JsonRequired]public bool Saved{get;init;}
    [JsonRequired]public bool WasReplay{get;init;}
    // read / committed / not_committed / rejected. Absence is conclusive only after server token retirement.
    [JsonRequired]public string Outcome{get;init;}="";
    [JsonRequired]public string Code{get;init;}="";
    [JsonRequired]public OrdinaryEarlyGasState? State{get;init;}
    [JsonRequired]public OrdinaryEarlyGasAcknowledgement? Acknowledgement{get;init;}
}

// One immutable server-authenticated historical credit, not current eligibility.
public sealed record OrdinaryEarlyGasRecoveryView(OrdinaryEarlyGasCommand Command,long AcceptedUnixMs,int GasBefore,int GasAfter);
