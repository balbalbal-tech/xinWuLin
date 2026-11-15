using System.Text.Json.Serialization;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost.OrdinaryRetaliation;

// Candidate ledger is attached to the candidate StoredAdventurePlayer only.
// No dispatcher or live producer is installed.
// Future owner property MUST use JsonIgnore(WhenWritingNull), without an initializer.
internal sealed class StoredOrdinaryRetaliation
{
 [JsonRequired] public int Version {get;set;}=1;
 [JsonRequired] public string PolicyId {get;set;}="new-ordinary-practice-retaliation-v1";
 [JsonRequired] public List<StoredRetaliationSession> Sessions {get;set;}=[];
}
internal sealed class StoredRetaliationSession
{
 [JsonRequired] public RetaliationBirth Birth {get;set;}=null!;
 [JsonRequired] public List<RetaliationHit> Hits {get;set;}=[];
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public RetaliationClose? Close {get;set;}
}
internal sealed record RetaliationCut(
 [property:JsonRequired] long PlayerBefore,
 [property:JsonRequired] long ActorBefore,
 [property:JsonRequired] long UnixMs);
internal sealed record RetaliationBirth(
 [property:JsonRequired] string SessionId,
 [property:JsonRequired] string RequestId,
 [property:JsonRequired] string RequestSha256,
 [property:JsonRequired] PracticeTargetRef Target,
 [property:JsonRequired] RetaliationCut Cut,
 [property:JsonRequired] int HpAtAdmission);
internal sealed record RetaliationHit(
 [property:JsonRequired] int Ordinal,
 [property:JsonRequired] RetaliationCut Cut,
 [property:JsonRequired] long TargetRevision,
 [property:JsonRequired] long CombatRevisionBefore,
 [property:JsonRequired] AdventurePosition PlayerPosition,
 [property:JsonRequired] AdventurePosition TargetPosition,
 [property:JsonRequired] int HpBefore,
 [property:JsonRequired] int HpAfter,
 [property:JsonRequired] int Damage);
internal sealed record RetaliationClose(
 [property:JsonRequired] string RequestId,
 [property:JsonRequired] string RequestSha256,
 [property:JsonRequired] RetaliationCut Cut);
