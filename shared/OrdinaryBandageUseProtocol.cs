using System.Text.Json.Serialization;
namespace Jianxia2.Shared;
// NEW immediate healing, not the original per8f medicine effect.
public static class OrdinaryBandageUseOp
{ public const ushort Read=2461,Use=2462,Check=2463,Reply=2464; }
public static class OrdinaryBandageUseContract
{ public const int Version=1,MaximumReceipts=128,Healing=20; public const string Policy="new-crafted-bandage-instant20-v1"; }
public sealed record OrdinaryBandageUseCommand(
 int Generation,string MovementSession,long ExpectedActorRevision,long ExpectedPlayerRevision,
 long PositionRevision,int ExpectedUseRevision,long InstanceId,int ItemGeneration,int BagCell,int HpBefore,int MaxHp);
public sealed record OrdinaryBandageUseRequest:Versioned
{ [JsonRequired] public OrdinaryBandageUseCommand Command{get;init;}=null!; }
public sealed record OrdinaryBandageUseItem(long InstanceId,int Generation,int BagCell,string Name);
public sealed record OrdinaryBandageUseState
{
 [JsonRequired] public uint CharacterId{get;init;}
 [JsonRequired] public int Generation{get;init;}
 [JsonRequired] public long ActorRevision{get;init;}
 [JsonRequired] public long PlayerRevision{get;init;}
 [JsonRequired] public long PositionRevision{get;init;}
 [JsonRequired] public string MovementSession{get;init;}="";
 [JsonRequired] public string Policy{get;init;}=OrdinaryBandageUseContract.Policy;
 [JsonRequired] public int Version{get;init;}=OrdinaryBandageUseContract.Version;
 [JsonRequired] public bool Saved{get;init;}
 [JsonRequired] public bool CanUse{get;init;}
 [JsonRequired] public string Code{get;init;}="";
 [JsonRequired] public int Hp{get;init;}
 [JsonRequired] public int MaxHp{get;init;}
 [JsonRequired] public int UseRevision{get;init;}
 [JsonRequired] public IReadOnlyList<OrdinaryBandageUseItem> Items{get;init;}=[];
}
public sealed record OrdinaryBandageUseAck(string RequestId,OrdinaryBandageUseCommand Command,int UseRevision,int HpAfter,int Restored);
public sealed record OrdinaryBandageUseReply:Versioned
{
 public ushort RequestOpcode{get;init;}
 public bool Accepted{get;init;}
 public bool Saved{get;init;}
 public bool WasReplay{get;init;}
 public string Outcome{get;init;}="unknown";
 public string Code{get;init;}="";
 public OrdinaryBandageUseAck? Ack{get;init;}
 public OrdinaryBandageUseState? State{get;init;}
}
