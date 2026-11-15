using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// Explicit NEW gameplay. Original cap metadata (slot0, 12/4) is not a combat formula.
public static class OrdinaryHeadgearFocusOp
{
    public const ushort Read=2490,Change=2491,Reply=2492,State=2493,Create=2494,CreateResult=2495;
}
public sealed record OrdinaryHeadgearFocusIdentity([property:JsonRequired] string Policy,
    [property:JsonRequired] int Version,[property:JsonRequired] string DefinitionSha256);
// Exactly two finite sets. No generic list, partial grants, Rest, or old-player adoption.
public sealed record OrdinaryHeadgearFocusIntent([property:JsonRequired] OrdinaryHeadgearFocusIdentity Headgear,
    [property:JsonRequired] OrdinaryQuest293Identity? Quest293);
public static class OrdinaryHeadgearFocusDefinitions
{
    public const string Policy="NEW-headgear-focus-v1";
    public const string DefinitionSha256="a15695ac2d3c9947d709e257ab1f7dbd62b7d2d65dd23dcb61d87f652b20785e";
    public const int EquipmentLocation=16, AttackInputBonus=5, SourceInnerDefenseMetadata=4, MaximumReceipts=64;
    public static bool Known(OrdinaryHeadgearFocusIdentity? x)=>x is{Version:1}&&x.Policy==Policy&&x.DefinitionSha256==DefinitionSha256;
    public static bool Known(OrdinaryHeadgearFocusIntent? x)=>x is not null&&Known(x.Headgear)&&
        (x.Quest293 is null||x.Quest293 is{Version:1,Policy:"NEW-ordinary-quest293-fresh-v1",SourceSha256:"aa351240ca6bd6f9cc00736fd1c07a4e6e93533869933512bb44046a5d794ea0"});
}
public enum OrdinaryHeadgearFocusOutcome { NotCommitted=1,OutcomeUnknown=2,Committed=3 }
public sealed record OrdinaryHeadgearFocusCommand([property:JsonRequired] string OperationId,
    [property:JsonRequired] uint CharacterId,[property:JsonRequired] int Generation,
    [property:JsonRequired] long ActorRevision,[property:JsonRequired] long PlayerRevision,
    [property:JsonRequired] long InstanceId,[property:JsonRequired] int InstanceGeneration,
    [property:JsonRequired] bool Equip,[property:JsonRequired] OrdinaryHeadgearFocusIdentity Identity);
public sealed record OrdinaryHeadgearFocusView([property:JsonRequired] uint CharacterId,
    [property:JsonRequired] int Generation,[property:JsonRequired] long ActorRevision,[property:JsonRequired] long PlayerRevision,
    [property:JsonRequired] OrdinaryHeadgearFocusIdentity? Identity,[property:JsonRequired] long InstanceId,
    [property:JsonRequired] int InstanceGeneration,[property:JsonRequired] bool Equipped,
    [property:JsonRequired] string? LastOperationId,[property:JsonRequired] string? LastReceiptSha256,
    [property:JsonRequired] bool Saved,[property:JsonRequired] string Code);
// Acknowledged exact operation is independent of the current view's most recent operation.
public sealed record OrdinaryHeadgearFocusReply([property:JsonRequired] OrdinaryHeadgearFocusCommand Request,
    [property:JsonRequired] OrdinaryHeadgearFocusOutcome Outcome,[property:JsonRequired] string Code,
    [property:JsonRequired] string? AcknowledgedReceiptSha256,[property:JsonRequired] OrdinaryHeadgearFocusView State);
public sealed record OrdinaryHeadgearFocusReadRequest : Versioned;
public sealed record OrdinaryHeadgearFocusChangeRequest : Versioned
{ [JsonRequired] public OrdinaryHeadgearFocusCommand Command {get;init;}=null!; }
public sealed record OrdinaryHeadgearFocusWireReply : Versioned
{ [JsonRequired] public OrdinaryHeadgearFocusReply Reply {get;init;}=null!; }
public sealed record OrdinaryHeadgearFocusWireState : Versioned
{ [JsonRequired] public OrdinaryHeadgearFocusView State {get;init;}=null!; }
public sealed record OrdinaryHeadgearFocusCreateRequest : Versioned
{
    [JsonRequired] public string CreationId {get;init;}="";
    [JsonRequired] public string Name {get;init;}="";
    [JsonRequired] public uint AppearanceId {get;init;}
    [JsonRequired] public string Gender {get;init;}="";
    [JsonRequired] public string PolicyId {get;init;}="";
    [JsonRequired] public int PolicyVersion {get;init;}
    [JsonRequired] public OrdinaryHeadgearFocusIntent Intent {get;init;}=null!;
}
public sealed record OrdinaryHeadgearFocusCreateResult : Versioned
{
    [JsonRequired] public string CreationId {get;init;}="";
    [JsonRequired] public bool Accepted {get;init;}
    [JsonRequired] public bool Saved {get;init;}
    [JsonRequired] public string Code {get;init;}="";
    [JsonRequired] public uint CharacterId {get;init;}
    [JsonRequired] public OrdinaryHeadgearFocusIntent? CreatedIntent {get;init;}
    [JsonRequired] public IReadOnlyList<CharacterSummary> Characters {get;init;}=[];
}
