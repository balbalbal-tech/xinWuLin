using System.Security.Cryptography;
using System.Text.Json.Serialization;
using System.Text;
using System.Globalization;
namespace Jianxia2.BusinessHost.OrdinaryCrafting;

// NEW deterministic rest proposal model; service supplies admitted observations. No endpoint or persistence here.
internal sealed record RestCommand([property: JsonRequired] string Id,[property: JsonRequired] string RestId,[property: JsonRequired] uint Character,[property: JsonRequired] int Generation,[property: JsonRequired] long ActorRevision,[property: JsonRequired] long PlayerRevision);
internal sealed record RestObservation(uint Character,int Generation,long ActorRevision,long PlayerRevision,int Stamina,
    string OwnerSession,string ExecutionEpoch,string Position,long UtcMs,long MonotonicMs,bool Alive,bool Stationary,bool NonCombat,bool NoPending);
internal sealed record RestRecord([property: JsonRequired] RestCommand Start,[property: JsonRequired] string StartHash,[property: JsonRequired] int StaminaAtStart,[property: JsonRequired] string OwnerSession,[property: JsonRequired] string ExecutionEpoch,[property: JsonRequired] string Position,
    [property: JsonRequired] long StartedUtcMs,[property: JsonRequired] long StartedMonotonicMs,[property: JsonRequired] string Status="pending",[property: JsonRequired] string Reason="",[property: JsonRequired] int Credit=0,[property: JsonRequired] int StaminaAtTerminal=0,
    [property: JsonRequired] long TerminalActorRevision=0,[property: JsonRequired] long TerminalPlayerRevision=0,[property: JsonRequired] long TerminalUtcMs=0,[property: JsonRequired] long TerminalMonotonicMs=0,[property: JsonRequired] RestCommand? Cancel=null,[property: JsonRequired] string CancelHash="");
internal sealed record RestPlan(bool Accepted,string Code,bool Replay,RestRecord? Record,long NextActorRevision,long NextPlayerRevision,int NextStamina);
internal static class OrdinaryRestModel
{
    internal const int Version=3,MaximumAttempts=64,MaximumStamina=100,Credit=20;
    internal const long DurationMs=10000;
    internal const string Policy="new-ordinary-crafting-explicit-rest10s-credit20-v3";
    internal static bool Id(string? id)=>id is {Length:32}&&id.All(c=>char.IsAsciiHexDigit(c)&&!char.IsAsciiLetterUpper(c));
    internal static string Hash(RestCommand c,string kind)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Create(CultureInfo.InvariantCulture,
        $"{Policy}|{kind}|{c.Id}|{c.RestId}|{c.Character}|{c.Generation}|{c.ActorRevision}|{c.PlayerRevision}")))).ToLowerInvariant();
    private static bool CommandValid(RestCommand c)=>Id(c.Id)&&Id(c.RestId)&&c.Character>0&&c.Generation>0&&c.ActorRevision>0&&c.PlayerRevision>0;
    private static bool ObservationValid(RestObservation o)=>o.Character>0&&o.Generation>0&&o.ActorRevision>0&&o.PlayerRevision>0&&
        o.Stamina is >=0 and <=MaximumStamina&&o.OwnerSession is {Length:>0 and <=128}&&Id(o.ExecutionEpoch)&&o.Position is {Length:>0 and <=256}&&
        o.UtcMs>=0&&o.UtcMs<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-DurationMs&&o.MonotonicMs>=0&&o.MonotonicMs<=long.MaxValue-DurationMs;
    private static bool SameCharacter(RestCommand c,RestObservation o)=>c.Character==o.Character&&c.Generation==o.Generation;
    private static bool SameRevision(RestCommand c,RestObservation o)=>c.ActorRevision==o.ActorRevision&&c.PlayerRevision==o.PlayerRevision;
    private static RestPlan Deny(string code,RestObservation o)=>new(false,code,false,null,o.ActorRevision,o.PlayerRevision,o.Stamina);
    private static RestPlan Replay(RestRecord r,RestObservation o)=>new(true,r.Reason,true,r,o.ActorRevision,o.PlayerRevision,o.Stamina);
    internal static RestPlan Start(int policyVersion,IReadOnlyList<RestRecord> history,RestCommand c,RestObservation o)
    {
        if(policyVersion!=Version)return Deny("rest_policy_unsupported",o);
        if(!CommandValid(c)||c.RestId!=c.Id||!ObservationValid(o)||!SameCharacter(c,o))return Deny("rest_identity",o);
        var prior=history.Where(r=>r.Start.Id==c.Id||r.Cancel?.Id==c.Id).ToArray();
        if(prior.Length>0)return prior.Length==1&&prior[0].Start.Id==c.Id&&prior[0].StartHash==Hash(c,"start")?Replay(prior[0],o):Deny("rest_id_conflict",o);
        string admission=StartAdmission(history,o,SameRevision(c,o));
        if(admission.Length!=0)return Deny(admission,o);
        return new(true,"",false,new(c,Hash(c,"start"),o.Stamina,o.OwnerSession,o.ExecutionEpoch,o.Position,o.UtcMs,o.MonotonicMs),o.ActorRevision+1,o.PlayerRevision+1,o.Stamina);
    }
    // Display and mutation share the exact new-attempt gates. This is not a reservation.
    internal static string PreviewStart(IReadOnlyList<RestRecord> history,RestObservation o)=>
        !ObservationValid(o)?"rest_identity":StartAdmission(history,o,true);
    private static string StartAdmission(IReadOnlyList<RestRecord> history,RestObservation o,bool sameRevision)
    {
        if(history.Count>=MaximumAttempts||history.Any(r=>r.Status=="pending"))return "rest_history_or_pending";
        if(history.Any(r=>r.Status!="pending"&&(o.ActorRevision<r.TerminalActorRevision||o.PlayerRevision<r.TerminalPlayerRevision)))return "rest_history_revision";
        if(history.Any(r=>r.Status!="pending"&&(o.UtcMs<r.TerminalUtcMs||r.ExecutionEpoch==o.ExecutionEpoch&&o.MonotonicMs<r.TerminalMonotonicMs)))return "rest_history_clock";
        if(!sameRevision||o.ActorRevision>long.MaxValue-2||o.PlayerRevision>long.MaxValue-2)return "rest_revision";
        if(o.Stamina>=MaximumStamina||!o.Alive||!o.Stationary||!o.NonCombat||!o.NoPending)return "rest_unavailable";
        return "";
    }
    // Caller must validate loaded history and run same-root admission before proposing.
    internal static RestPlan Advance(RestRecord r,RestObservation o)
    {
        if(!ObservationValid(o)||!SameCharacter(r.Start,o))return Deny("rest_identity",o);
        if(r.Status!="pending")return Replay(r,o);
        if(o.ActorRevision<r.Start.ActorRevision+1||o.PlayerRevision<r.Start.PlayerRevision+1)return Deny("rest_old_observation",o);
        string reason=o.ExecutionEpoch!=r.ExecutionEpoch||o.OwnerSession!=r.OwnerSession?"rest_owner_interrupted":
            o.UtcMs<r.StartedUtcMs||o.MonotonicMs<r.StartedMonotonicMs?"rest_clock_interrupted":
            o.Position!=r.Position||!o.Alive||!o.Stationary||!o.NonCombat||!o.NoPending?"rest_activity_interrupted":
            o.ActorRevision!=r.Start.ActorRevision+1||o.PlayerRevision!=r.Start.PlayerRevision+1||o.Stamina!=r.StaminaAtStart?"rest_revision_interrupted":"";
        if(reason.Length==0&&(o.UtcMs-r.StartedUtcMs<DurationMs||o.MonotonicMs-r.StartedMonotonicMs<DurationMs))return Deny("rest_not_due",o);
        return Terminal(r,o,reason,null);
    }
    internal static RestPlan Cancel(RestRecord r,RestCommand c,RestObservation o,IReadOnlyList<RestRecord> history)
    {
        if(!CommandValid(c)||!ObservationValid(o)||!SameCharacter(c,o)||!SameCharacter(r.Start,o)||c.RestId!=r.Start.Id)return Deny("rest_identity",o);
        var prior=history.Where(x=>x.Start.Id==c.Id||x.Cancel?.Id==c.Id).ToArray();
        if(prior.Length>0)return prior.Length==1&&prior[0].Start.Id==r.Start.Id&&prior[0].CancelHash==Hash(c,"cancel")?Replay(prior[0],o):Deny("rest_id_conflict",o);
        if(!history.Contains(r)||r.Status!="pending"||o.ActorRevision<r.Start.ActorRevision+1||o.PlayerRevision<r.Start.PlayerRevision+1||!SameRevision(c,o)||o.OwnerSession!=r.OwnerSession||o.ExecutionEpoch!=r.ExecutionEpoch)return Deny("rest_cancel_stale",o);
        return Terminal(r,o,"rest_cancelled",c);
    }
    private static RestPlan Terminal(RestRecord r,RestObservation o,string reason,RestCommand? cancel)
    {
        if(o.ActorRevision==long.MaxValue||o.PlayerRevision==long.MaxValue)return Deny("rest_revision_exhausted",o);
        int delta=reason.Length==0?Math.Min(Credit,MaximumStamina-o.Stamina):0;
        var next=r with{Status=reason.Length==0?"completed":"cancelled",Reason=reason,Credit=delta,StaminaAtTerminal=o.Stamina,
            TerminalActorRevision=o.ActorRevision+1,TerminalPlayerRevision=o.PlayerRevision+1,TerminalUtcMs=Math.Max(o.UtcMs,r.StartedUtcMs),TerminalMonotonicMs=Math.Max(o.MonotonicMs,r.StartedMonotonicMs),Cancel=cancel,CancelHash=cancel is null?"":Hash(cancel,"cancel")};
        return new(true,reason,false,next,o.ActorRevision+1,o.PlayerRevision+1,o.Stamina+delta);
    }
}
