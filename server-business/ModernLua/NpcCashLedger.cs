using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.BusinessScripts;

// Optional producer ledger. It records ONLY this NPC's payments/refunds; other
// legitimate cash producers must be merged by a whole-owner consumer separately.
public sealed class NpcCashHistory
{
    [JsonRequired] public int Version{get;set;}=1;
    [JsonRequired] public string PolicyId{get;set;}=NpcCashLedger.Policy;
    [JsonRequired] public long ActorId{get;set;}
    [JsonRequired] public int Generation{get;set;}
    [JsonRequired] public long AnchorRevision{get;set;}
    [JsonRequired] public long AnchorCash{get;set;}
    [JsonRequired] public long FirstEventSequence{get;set;}
    [JsonRequired] public string AnchorSha256{get;set;}="";
    [JsonRequired] public List<NpcCashReceipt> Receipts{get;set;}=[];
}
public sealed record NpcCashChange(
    [property:JsonRequired] int Sequence,
    [property:JsonRequired] long ActorRevisionBefore,
    [property:JsonRequired] long ActorRevisionAfter,
    [property:JsonRequired] long CashBefore,
    [property:JsonRequired] long CashAfter,
    [property:JsonRequired] long Delta,
    [property:JsonRequired] long EventSequence,
    [property:JsonRequired] string Entry,
    [property:JsonRequired] string InvocationSha256,
    [property:JsonRequired] string SourceModuleSha256,
    [property:JsonRequired] string PreviousSha256);
public sealed record NpcCashReceipt(
    [property:JsonRequired] NpcCashChange Change,
    [property:JsonRequired] string Sha256);

internal static class NpcCashLedger
{
    internal const string Policy="new-opt-in-npc-cash-producer-ledger-v1";
    internal const string SourceModuleSha256="c3dc3bc5985602ad5e2a5924b2671293de3b2af9aaff8e4d6e4a6ea93c0a8af0";
    internal const int MaximumReceipts=4096,ReservedBytesPerEntry=4096;
    private static bool HashValid(string? s)=>s is{Length:64}&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    internal static string Hash(NpcCashChange change)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(change))).ToLowerInvariant();
    internal static NpcCashHistory Anchor(long actor,int generation,long revision,long cash,long firstEventSequence,string anchorSha256)
    {
        if(actor<1||generation<1||revision<1||cash<0||firstEventSequence<1||!HashValid(anchorSha256))throw new InvalidDataException("npc_cash_anchor");
        return new(){ActorId=actor,Generation=generation,AnchorRevision=revision,AnchorCash=cash,FirstEventSequence=firstEventSequence,AnchorSha256=anchorSha256};
    }
    internal static bool EntryChangesCash(string entry)=>entry is "update_max_skill_level_ensure" or "forget_now";
    internal static bool HasEntryRoom(NpcCashHistory history)=>history.Receipts.Count<=MaximumReceipts-2;
    // Preparation does not mutate either ledger or balance. The service publishes
    // this prepared receipt beside its existing cash/revision/event mutation.
    internal static NpcCashReceipt Prepare(NpcCashHistory h,long actor,int generation,long revision,long cash,long delta,long eventSequence,string entry,string invocationSha256)
    {
        Validate(h,actor,generation,revision);
        if(!HashValid(invocationSha256)||!EntryChangesCash(entry)||delta==0||eventSequence<h.FirstEventSequence||h.Receipts.Count>=MaximumReceipts||
            delta>0&&entry!="forget_now")throw new InvalidDataException("npc_cash_change_domain");
        long after=checked(cash+delta);if(cash<0||after<0)throw new InvalidDataException("npc_cash_balance_domain");
        var previous=h.Receipts.LastOrDefault();
        if(previous is not null&&(revision<previous.Change.ActorRevisionAfter||eventSequence<=previous.Change.EventSequence))throw new InvalidDataException("npc_cash_append_order");
        if(delta>0&&(previous is null||previous.Change.Entry!="forget_now"||previous.Change.InvocationSha256!=invocationSha256||
            previous.Change.Delta!=-delta||previous.Change.CashAfter!=cash||previous.Change.ActorRevisionAfter!=revision))
            throw new InvalidDataException("npc_cash_refund_pair");
        var change=new NpcCashChange(h.Receipts.Count+1,revision,checked(revision+1),cash,after,delta,eventSequence,entry,invocationSha256,SourceModuleSha256,previous?.Sha256??h.AnchorSha256);
        return new(change,Hash(change));
    }
    internal static void Validate(NpcCashHistory h,long actor,int generation,long actorRevision)
    {
        if(h.Version!=1||h.PolicyId!=Policy||h.ActorId!=actor||h.Generation!=generation||actor<1||generation<1||
            h.AnchorRevision<1||h.AnchorRevision>actorRevision||h.AnchorCash<0||h.FirstEventSequence<1||!HashValid(h.AnchorSha256)||h.Receipts is null||h.Receipts.Count>MaximumReceipts)
            throw new InvalidDataException("npc_cash_history_shape");
        long revision=h.AnchorRevision,eventSequence=h.FirstEventSequence-1;string previous=h.AnchorSha256;int sequence=0;NpcCashChange? prior=null;
        foreach(var r in h.Receipts)
        {
            if(r?.Change is not{} c||c.Sequence!=++sequence||c.ActorRevisionBefore<revision||c.ActorRevisionAfter!=checked(c.ActorRevisionBefore+1)||
                c.ActorRevisionAfter>actorRevision||c.CashBefore<0||c.CashAfter<0||c.Delta==0||c.CashAfter!=checked(c.CashBefore+c.Delta)||
                c.EventSequence<=eventSequence||!EntryChangesCash(c.Entry)||c.Delta>0&&c.Entry!="forget_now"||
                !HashValid(c.InvocationSha256)||c.SourceModuleSha256!=SourceModuleSha256||c.PreviousSha256!=previous||!HashValid(r.Sha256)||r.Sha256!=Hash(c))
                throw new InvalidDataException("npc_cash_receipt");
            if(c.Delta>0&&(prior is null||prior.Entry!="forget_now"||prior.InvocationSha256!=c.InvocationSha256||
                prior.Delta!=-c.Delta||prior.CashAfter!=c.CashBefore||prior.ActorRevisionAfter!=c.ActorRevisionBefore))
                throw new InvalidDataException("npc_cash_refund_pair");
            revision=c.ActorRevisionAfter;eventSequence=c.EventSequence;previous=r.Sha256;prior=c;
        }
        // No assertion that adjacent receipts touch balances: task rewards and
        // other authorized producers can intervene. This is not a total wallet.
    }
}
