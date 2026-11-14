using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

public static class OrdinaryQuest294Op
{
    public const ushort Read=2486,Commit=2487,Reply=2488,State=2489;
}

// NEW finite successor transaction. These DTOs do not enable a feature, grant
// contact authority, or convert an existing character to a new creation policy.
public sealed record OrdinaryQuest294Command(
    [property:JsonRequired] string RequestId,
    [property:JsonRequired] uint CharacterId,
    [property:JsonRequired] int Generation,
    [property:JsonRequired] long ActorRevision,
    [property:JsonRequired] long PlayerRevision,
    [property:JsonRequired] OrdinaryQuest293Identity Identity,
    [property:JsonRequired] string Completion293Sha256,
    [property:JsonRequired] string? AcceptanceSha256);
public enum OrdinaryQuest294Action { Accept = 1, Finish = 2 }
public enum OrdinaryQuest294Outcome { NotCommitted = 1, OutcomeUnknown = 2, Committed = 3 }
public sealed record OrdinaryQuest294WireCommand : Versioned
{
    [JsonRequired] public OrdinaryQuest294Action Action {get;init;}
    [JsonRequired] public OrdinaryQuest294Command Command {get;init;}=null!;
}
public sealed record OrdinaryQuest294WireReply : Versioned
{
    [JsonRequired] public OrdinaryQuest294Reply Reply {get;init;}=null!;
}
public sealed record OrdinaryQuest294ReadRequest : Versioned;
public sealed record OrdinaryQuest294State : Versioned
{
    [JsonRequired] public uint CharacterId {get;init;}
    [JsonRequired] public int Generation {get;init;}
    [JsonRequired] public long ActorRevision {get;init;}
    [JsonRequired] public long PlayerRevision {get;init;}
    [JsonRequired] public OrdinaryQuest293Identity? Identity {get;init;}
    [JsonRequired] public string? Completion293Sha256 {get;init;}
    [JsonRequired] public string? AcceptanceSha256 {get;init;}
    [JsonRequired] public string? CompletionSha256 {get;init;}
    [JsonRequired] public string Code {get;init;}="";
    [JsonRequired] public bool Saved {get;init;}
}
public sealed record OrdinaryQuest294Reply(
    [property:JsonRequired] OrdinaryQuest294Command Request,
    [property:JsonRequired] OrdinaryQuest294Action Action,
    [property:JsonRequired] OrdinaryQuest294Outcome Outcome,
    [property:JsonRequired] string Code,
    [property:JsonRequired] string? ReceiptSha256,
    [property:JsonRequired] long ActorRevision,
    [property:JsonRequired] long PlayerRevision);
