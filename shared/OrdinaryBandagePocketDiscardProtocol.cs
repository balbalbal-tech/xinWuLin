using System.Text.Json.Serialization;
namespace Jianxia2.Shared;
// NEW portable disposal. This session grants no warehouse or equipment authority.
public static class OrdinaryBandagePocketDiscardOp
{ public const ushort Open=2473,Discard=2474,Check=2475,Reply=2476; }
public sealed record OrdinaryBandagePocketDiscardRequest:Versioned
{
 [JsonRequired]public string Session{get;init;}="";
 [JsonRequired]public string MovementSession{get;init;}="";
 [JsonRequired]public long PositionRevision{get;init;}
 [JsonRequired]public OrdinaryBandageDiscardCommand Command{get;init;}=null!;
}
// RequestId identifies this read; OriginalRequestId is the immutable mutation nonce.
public sealed record OrdinaryBandagePocketDiscardCheck:Versioned
{
 [JsonRequired]public string OriginalRequestId{get;init;}="";
 [JsonRequired]public OrdinaryBandageDiscardCommand Command{get;init;}=null!;
}
public sealed record OrdinaryBandagePocketDiscardItem([property:JsonRequired]long InstanceId,[property:JsonRequired]int Generation,[property:JsonRequired]int BagCell,[property:JsonRequired]string Name);
public sealed record OrdinaryBandagePocketDiscardState
{
 [JsonRequired]public uint CharacterId{get;init;}
 [JsonRequired]public int Generation{get;init;}
 [JsonRequired]public long ActorRevision{get;init;}
 [JsonRequired]public long PlayerRevision{get;init;}
 [JsonRequired]public long PositionRevision{get;init;}
 [JsonRequired]public int GsMap{get;init;}
 [JsonRequired]public string MovementSession{get;init;}="";
 [JsonRequired]public string Session{get;init;}="";
 [JsonRequired]public bool Saved{get;init;}
 [JsonRequired]public bool CanDiscard{get;init;}
 [JsonRequired]public string Code{get;init;}="";
 [JsonRequired]public int DiscardRevision{get;init;}
 [JsonRequired]public IReadOnlyList<OrdinaryBandagePocketDiscardItem> Items{get;init;}=[];
}
public sealed record OrdinaryBandagePocketDiscardReply:Versioned
{
 [JsonRequired]public ushort RequestOpcode{get;init;}
 [JsonRequired]public bool Accepted{get;init;}
 [JsonRequired]public bool Saved{get;init;}
 [JsonRequired]public bool WasReplay{get;init;}
 [JsonRequired]public string Outcome{get;init;}="unknown";
 [JsonRequired]public string Code{get;init;}="";
 public OrdinaryBandageDiscardAck? Acknowledgement{get;init;}
 public OrdinaryBandagePocketDiscardState? State{get;init;}
}
