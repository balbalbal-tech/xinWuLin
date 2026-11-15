using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

public static class OrdinaryQuest295Op
{
    public const ushort Read=2496,Commit=2497,Reply=2498,State=2499;
}

// NEW finite successor transaction. These DTOs do not enable a feature, grant
// contact authority, or convert an existing character to a new creation policy.
public sealed record OrdinaryQuest295Command(
    [property:JsonRequired] string RequestId,
    [property:JsonRequired] uint CharacterId,
    [property:JsonRequired] int Generation,
    [property:JsonRequired] long ActorRevision,
    [property:JsonRequired] long PlayerRevision,
    [property:JsonRequired] OrdinaryQuest293Identity Identity,
    [property:JsonRequired] string Completion294Sha256,
    [property:JsonRequired] string? AcceptanceSha256);
public enum OrdinaryQuest295Action { Accept = 1, Finish = 2 }
public enum OrdinaryQuest295Outcome { NotCommitted = 1, OutcomeUnknown = 2, Committed = 3 }
public sealed record OrdinaryQuest295WireCommand : Versioned
{
    [JsonRequired] public OrdinaryQuest295Action Action {get;init;}
    [JsonRequired] public OrdinaryQuest295Command Command {get;init;}=null!;
}
public sealed record OrdinaryQuest295WireReply : Versioned
{
    [JsonRequired] public OrdinaryQuest295Reply Reply {get;init;}=null!;
}
public sealed record OrdinaryQuest295ReadRequest : Versioned;
public sealed record OrdinaryQuest295State : Versioned
{
    [JsonRequired] public uint CharacterId {get;init;}
    [JsonRequired] public int Generation {get;init;}
    [JsonRequired] public long ActorRevision {get;init;}
    [JsonRequired] public long PlayerRevision {get;init;}
    [JsonRequired] public OrdinaryQuest293Identity? Identity {get;init;}
    [JsonRequired] public string? Completion294Sha256 {get;init;}
    [JsonRequired] public string? AcceptanceSha256 {get;init;}
    [JsonRequired] public string? CompletionSha256 {get;init;}
    [JsonRequired] public string Code {get;init;}="";
    [JsonRequired] public bool Saved {get;init;}
}
public sealed record OrdinaryQuest295Reply(
    [property:JsonRequired] OrdinaryQuest295Command Request,
    [property:JsonRequired] OrdinaryQuest295Action Action,
    [property:JsonRequired] OrdinaryQuest295Outcome Outcome,
    [property:JsonRequired] string Code,
    [property:JsonRequired] string? ReceiptSha256,
    [property:JsonRequired] long ActorRevision,
    [property:JsonRequired] long PlayerRevision);
