using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW ordinary-root rest, not recovered GS opcodes or a native regeneration rule.
// Integration is default-off; these definitions alone grant no capability.
public static class OrdinaryRestOp
{
    public const ushort Start=2415,Cancel=2416,CreateCharacter=2417;
}
public sealed record OrdinaryRestStartRequest : OrdinaryCraftingCommand;
public sealed record OrdinaryRestCancelRequest : OrdinaryCraftingCommand
{
    [JsonRequired] public string RestRequestId {get;init;}="";
}
public sealed record OrdinaryRestIdentity([property:JsonRequired] string Id,
    [property:JsonRequired] int Version,[property:JsonRequired] string Sha256);
public sealed record OrdinaryRestPending([property:JsonRequired] string RequestId,
    [property:JsonRequired] long StartedUnixMs,[property:JsonRequired] long DueUnixMs);
public sealed record OrdinaryRestReceipt([property:JsonRequired] string RequestId,
    [property:JsonRequired] string Status,[property:JsonRequired] string Code,[property:JsonRequired] int Credit,
    [property:JsonRequired] long TerminalActorRevision,[property:JsonRequired] long TerminalPlayerRevision,
    [property:JsonRequired] string? CancelRequestId);
public sealed record OrdinaryRestState([property:JsonRequired] OrdinaryRestIdentity Creation,
    [property:JsonRequired] bool CanStart,[property:JsonRequired] string StartCode,
    [property:JsonRequired] bool CanCancel,[property:JsonRequired] string CancelCode,
    [property:JsonRequired] int RemainingAttempts,[property:JsonRequired] OrdinaryRestPending? Pending,
    [property:JsonRequired] OrdinaryRestReceipt? LastReceipt);

public static class OrdinaryRestDefinitions
{
    public const int PolicyVersion=3,DurationMs=10000,MaximumCredit=20,MaximumStamina=100,MaximumAttempts=64;
    public const string Policy="new-ordinary-crafting-explicit-rest10s-credit20-v3";
    public const string CreationId="new-ordinary-crafting-rest-fresh-creation-v1";
    public const int CreationVersion=1;
    // SHA256 of the published Stage A canonical source/creation manifest.
    public const string CreationSha256="507489f65a68e013540aa9ce750b10f40d29090c9c0488793940b8a9933281a2";
    public static OrdinaryRestIdentity Identity=>new(CreationId,CreationVersion,CreationSha256);
    public static bool Known(OrdinaryRestIdentity? identity)=>identity==Identity;
    private static bool Id(string? id)=>id is {Length:32}&&id.All(c=>char.IsAsciiHexDigit(c)&&!char.IsAsciiLetterUpper(c));
    private static bool Code(string? code)=>code is {Length:<=256};
    public static bool Known(OrdinaryRestState? state,long actorRevision,long playerRevision)
    {
        if(state is null||!Known(state.Creation)||actorRevision<1||playerRevision<1||
            state.RemainingAttempts is <0 or >MaximumAttempts||!Code(state.StartCode)||!Code(state.CancelCode))return false;
        var pending=state.Pending;var last=state.LastReceipt;
        if(state.RemainingAttempts<MaximumAttempts&&pending is null&&last is null)return false;
        if(pending is not null&&(!Id(pending.RequestId)||pending.StartedUnixMs<0||pending.DueUnixMs<pending.StartedUnixMs||
            pending.DueUnixMs-pending.StartedUnixMs!=DurationMs||state.RemainingAttempts>=MaximumAttempts))return false;
        if(last is not null&&(!Id(last.RequestId)||last.TerminalActorRevision<1||last.TerminalActorRevision>actorRevision||
            last.TerminalPlayerRevision<1||last.TerminalPlayerRevision>playerRevision||state.RemainingAttempts>=MaximumAttempts||
            last.RequestId==pending?.RequestId||
            !(last.Status=="completed"&&last.Code==""&&last.Credit is >0 and <=MaximumCredit&&last.CancelRequestId is null||
              last.Status=="cancelled"&&last.Credit==0&&
                (last.Code=="rest_cancelled"&&Id(last.CancelRequestId)&&last.CancelRequestId!=last.RequestId||
                 last.Code is ("rest_owner_interrupted" or "rest_clock_interrupted" or "rest_activity_interrupted" or "rest_revision_interrupted")&&last.CancelRequestId is null))))return false;
        if(state.CanStart?(pending is not null||state.RemainingAttempts==0||state.StartCode.Length!=0):state.StartCode.Length==0)return false;
        if(state.CanCancel?(pending is null||state.CancelCode.Length!=0):state.CancelCode.Length==0)return false;
        return true;
    }
    // Admission can change without a durable revision. Compare only persisted
    // projection fields when rejecting contradictory same-revision snapshots.
    public static bool SameDurableState(OrdinaryRestState? a,OrdinaryRestState? b)=>
        a is null?b is null:b is not null&&a.Creation==b.Creation&&a.RemainingAttempts==b.RemainingAttempts&&
            a.Pending==b.Pending&&a.LastReceipt==b.LastReceipt;
}
