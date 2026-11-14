using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

public static class OrdinaryQuest293Op
{
    public const ushort Create=2480,CreateResult=2481,Read=2482,Commit=2483,Reply=2484,State=2485;
}

// NEW finite successor transaction. These DTOs do not enable a feature, grant
// contact authority, or convert an existing character to a new creation policy.
public sealed record OrdinaryQuest293Identity(
    [property:JsonRequired] string Policy,
    [property:JsonRequired] int Version,
    [property:JsonRequired] string SourceSha256);
public sealed record OrdinaryQuest293Command(
    [property:JsonRequired] string RequestId,
    [property:JsonRequired] uint CharacterId,
    [property:JsonRequired] int Generation,
    [property:JsonRequired] long ActorRevision,
    [property:JsonRequired] long PlayerRevision,
    [property:JsonRequired] OrdinaryQuest293Identity Identity,
    [property:JsonRequired] string Completion283Sha256,
    [property:JsonRequired] string? AcceptanceSha256);
public enum OrdinaryQuest293Action { Accept = 1, Finish = 2 }
public enum OrdinaryQuest293Outcome { NotCommitted = 1, OutcomeUnknown = 2, Committed = 3 }
// Dedicated creation envelope/opcode, never the legacy Create envelope. A
// server lacking this feature must reject rather than ignore a new option.
public sealed record OrdinaryQuest293CreateRequest : Versioned
{
    [JsonRequired] public string CreationId {get;init;}="";
    [JsonRequired] public string Name {get;init;}="";
    [JsonRequired] public uint AppearanceId {get;init;}
    [JsonRequired] public string Gender {get;init;}="";
    [JsonRequired] public string PolicyId {get;init;}="";
    [JsonRequired] public int PolicyVersion {get;init;}
    [JsonRequired] public OrdinaryQuest293Identity Identity {get;init;}=null!;
}
public sealed record OrdinaryQuest293CreateResult : Versioned
{
    [JsonRequired] public string CreationId {get;init;}="";
    [JsonRequired] public bool Accepted {get;init;}
    [JsonRequired] public bool Saved {get;init;}
    [JsonRequired] public string Code {get;init;}="";
    [JsonRequired] public uint CharacterId {get;init;}
    [JsonRequired] public OrdinaryQuest293Identity? CreatedIdentity {get;init;}
    [JsonRequired] public IReadOnlyList<CharacterSummary> Characters {get;init;}=[];
}
public sealed record OrdinaryQuest293WireCommand : Versioned
{
    [JsonRequired] public OrdinaryQuest293Action Action {get;init;}
    [JsonRequired] public OrdinaryQuest293Command Command {get;init;}=null!;
}
public sealed record OrdinaryQuest293WireReply : Versioned
{
    [JsonRequired] public OrdinaryQuest293Reply Reply {get;init;}=null!;
}
public sealed record OrdinaryQuest293ReadRequest : Versioned;
public sealed record OrdinaryQuest293State : Versioned
{
    [JsonRequired] public uint CharacterId {get;init;}
    [JsonRequired] public int Generation {get;init;}
    [JsonRequired] public long ActorRevision {get;init;}
    [JsonRequired] public long PlayerRevision {get;init;}
    [JsonRequired] public OrdinaryQuest293Identity? Identity {get;init;}
    [JsonRequired] public string? Completion283Sha256 {get;init;}
    [JsonRequired] public string? AcceptanceSha256 {get;init;}
    [JsonRequired] public string? CompletionSha256 {get;init;}
    [JsonRequired] public string Code {get;init;}="";
    [JsonRequired] public bool Saved {get;init;}
}
public sealed record OrdinaryQuest293Reply(
    [property:JsonRequired] OrdinaryQuest293Command Request,
    [property:JsonRequired] OrdinaryQuest293Action Action,
    [property:JsonRequired] OrdinaryQuest293Outcome Outcome,
    [property:JsonRequired] string Code,
    [property:JsonRequired] string? ReceiptSha256,
    [property:JsonRequired] long ActorRevision,
    [property:JsonRequired] long PlayerRevision);
