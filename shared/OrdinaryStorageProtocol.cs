using System.Text.Json.Serialization;
namespace Jianxia2.Shared;
// NEXT-stage NEW protocol, not recovered GS packet IDs.
public static class OrdinaryStorageOp { public const ushort Open=2420, Transfer=2421, Reply=2422; }
public sealed record OrdinaryStorageRequest : Versioned
{
    [JsonRequired] public string Session {get;init;}="";
    [JsonRequired] public int Generation {get;init;}
    [JsonRequired] public long ExpectedActorRevision {get;init;}
    [JsonRequired] public long ExpectedPlayerRevision {get;init;}
    [JsonRequired] public long InstanceId {get;init;}
    [JsonRequired] public int ItemGeneration {get;init;}
    [JsonRequired] public int Quantity {get;init;}
    [JsonRequired] public bool Deposit {get;init;}
}
public sealed record OrdinaryStorageItem(long InstanceId,int Generation,string Name,int Slot,int Weight)
{
    [JsonRequired] public int Genre {get;init;}
    [JsonRequired] public int Detail {get;init;}
    [JsonRequired] public int Particular {get;init;}
    [JsonRequired] public int Quantity {get;init;}
    [JsonRequired] public string SourceCatalogSha256 {get;init;}="";
}
public sealed record OrdinaryStorageState(uint CharacterId,int Generation,long ActorRevision,long PlayerRevision,string PolicyId,string Session,int Capacity,bool Unlocked,IReadOnlyList<OrdinaryStorageItem> Stored,IReadOnlyList<OrdinaryStorageItem> Depositable)
{
    // NEW arrangement history counter; absent in older replies means no arrangements.
    public int BagEmptyMoveRevision {get;init;}
    public IReadOnlyList<int> BagEmptyMoveEligibleCells {get;init;}=[];
    public int BandageDiscardRevision {get;init;}
    public IReadOnlyList<long> BandageDiscardEligibleInstances {get;init;}=[];
    public long BagMoveRevision {get;init;}
    public bool BagMoveEnabled {get;init;}
    public IReadOnlyList<long> BagMoveEligibleInstances {get;init;}=[];
    [JsonRequired] public IReadOnlyList<OrdinaryStorageItem> BagItems {get;init;}=[];
}
public sealed record OrdinaryStorageReply : Versioned
{
    public ushort RequestOpcode {get;init;}
    public bool Accepted {get;init;}
    public bool Saved {get;init;}
    public bool WasReplay {get;init;}
    public string Code {get;init;}="";
    public OrdinaryStorageState? State {get;init;}
}
