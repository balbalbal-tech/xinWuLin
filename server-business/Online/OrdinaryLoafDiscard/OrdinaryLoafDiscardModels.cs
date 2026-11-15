using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryLoafDiscard;
// NEW recipe-1 disposal ledger retained by OnlineState; receipts preserve original request intent and consumed-item evidence.
internal sealed class StoredLoafDiscards
{
 [JsonRequired] public int Version {get;set;}=1;
 [JsonRequired] public string PolicyId {get;set;}=OrdinaryLoafDiscardPlan.Policy;
 [JsonRequired] public List<LoafDiscardReceipt> Receipts {get;set;}=[];
}
internal sealed record LoafDiscardReceipt(
 [property:JsonRequired]string RequestId,
 [property:JsonRequired]OrdinaryLoafDiscardIntent Intent,
 [property:JsonRequired]StoredAdventureItem Consumed,
 [property:JsonRequired]string CraftRequestId,
 [property:JsonRequired]long Completion282PlayerRevision,
 [property:JsonRequired]string Completion282Sha256,
 [property:JsonRequired]long AcceptedUnixMs)
{
 // The persisted intent is the original request correlation, not evidence of a still-live lease.
 [JsonIgnore] public OrdinaryLoafDiscardCommand Command => Intent.Command;
}
