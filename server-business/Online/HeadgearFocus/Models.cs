using System.Text.Json.Serialization;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.HeadgearFocus;

internal sealed record HeadgearBirthManifest([property:JsonRequired] OrdinaryHeadgearFocusIntent Intent,
    [property:JsonRequired] string Account,[property:JsonRequired] string NonceSha256,
    [property:JsonRequired] string RequestSha256,[property:JsonRequired] uint CharacterId,
    [property:JsonRequired] int Generation,[property:JsonRequired] string CreationPolicy,
    [property:JsonRequired] string CreationSha256,[property:JsonRequired] DateTimeOffset CreatedUtc);
internal sealed record HeadgearLocationReceipt([property:JsonRequired] int Sequence,
    [property:JsonRequired] OrdinaryHeadgearFocusCommand Command,[property:JsonRequired] string RequestSha256,
    [property:JsonRequired] long ActorRevisionAfter,[property:JsonRequired] long PlayerRevisionAfter,
    [property:JsonRequired] int BagCell,[property:JsonRequired] long UnixMs,[property:JsonRequired] string ReceiptSha256);
internal sealed class StoredHeadgearFocus
{
    [JsonRequired] public string BirthSha256 {get;set;}="";
    [JsonRequired] public List<HeadgearLocationReceipt> Receipts {get;set;}=[];
}
// Frozen at admission. Later equipment changes never rewrite an earlier damage decision.
internal sealed record HeadgearCombatSnapshot([property:JsonRequired] string BirthSha256,
    [property:JsonRequired] long ActorRevision,[property:JsonRequired] long PlayerRevision,
    [property:JsonRequired] long InstanceId,[property:JsonRequired] int InstanceGeneration,
    [property:JsonRequired] int LocationSequence,[property:JsonRequired] string? LocationReceiptSha256,
    [property:JsonRequired] bool Equipped);
