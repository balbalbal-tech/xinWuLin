using System.Text.Json.Serialization;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost.OrdinaryLethalTraining;
// NEW one-encounter ledger in the isolated root-validation/service candidate.
// No Host dispatch or default-mode registration is installed.
internal sealed class StoredLethalTraining
{
 [JsonRequired] public int Version {get;set;}=1;
 [JsonRequired] public string Policy {get;set;}="new-ordinary-lethal-training-v1";
 [JsonRequired] public LethalTrainingBirth Birth {get;set;}=null!;
 [JsonRequired] public List<LethalTrainingHit> Hits {get;set;}=[];
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public LethalTrainingEnd? End {get;set;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public LethalTrainingRevive? Revive {get;set;}
}
internal sealed record LethalTrainingCut([property:JsonRequired] long PlayerBefore,[property:JsonRequired] long ActorBefore,[property:JsonRequired] long UnixMs);
internal sealed record LethalTrainingBirth([property:JsonRequired] string EncounterId,[property:JsonRequired] string RequestId,[property:JsonRequired] string RequestSha256,
 [property:JsonRequired] string EnrollmentSha256,[property:JsonRequired] PracticeTargetRef Target,[property:JsonRequired] int LifeBefore,[property:JsonRequired] int HpBefore,[property:JsonRequired] LethalTrainingCut Cut);
internal sealed record LethalTrainingHit([property:JsonRequired] int Ordinal,[property:JsonRequired] int LifeSequence,[property:JsonRequired] LethalTrainingCut Cut,
 [property:JsonRequired] long CombatRevisionBefore,[property:JsonRequired] long TargetRevision,[property:JsonRequired] AdventurePosition PlayerPosition,[property:JsonRequired] AdventurePosition TargetPosition,
 [property:JsonRequired] int HpBefore,[property:JsonRequired] int HpAfter,[property:JsonRequired] int Damage,[property:JsonRequired] string DeathId);
internal sealed record LethalTrainingEnd([property:JsonRequired] string RequestId,[property:JsonRequired] string RequestSha256,[property:JsonRequired] int LifeSequence,[property:JsonRequired] int HpAtEnd,[property:JsonRequired] LethalTrainingCut Cut);
internal sealed record LethalTrainingRevive([property:JsonRequired] string RequestId,[property:JsonRequired] string RequestSha256,[property:JsonRequired] string DeathId,
 [property:JsonRequired] int LifeBefore,[property:JsonRequired] int LifeAfter,[property:JsonRequired] int HpBefore,[property:JsonRequired] int HpAfter,[property:JsonRequired] LethalTrainingCut Cut);
