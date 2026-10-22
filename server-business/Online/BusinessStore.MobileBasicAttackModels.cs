using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
namespace Jianxia2.BusinessHost;

internal sealed record MobileBasicImpactReceipt(
 [property:JsonRequired]long Frame,[property:JsonRequired]long ResolvedMs,
 [property:JsonRequired]MobilePracticeTargetStamp TargetBefore,[property:JsonRequired]MobileWenshuOrigin TargetPoint,
 [property:JsonRequired]BasicAttackImpact Trace);
internal sealed record MobileBasicRootReceipt(
 [property:JsonRequired]long Sequence,[property:JsonRequired]string OperationId,
 [property:JsonRequired]long AcceptedMs,[property:JsonRequired]long OccupiedUntilMs,
 [property:JsonRequired]long DispatchFrame,[property:JsonRequired]MobileWenshuOrigin Origin,
 [property:JsonRequired]MobilePracticeTargetStamp Target,[property:JsonRequired]string Status)
{
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public string? IntentSha256 {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public long? ActivatedFrame {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public long? ActivatedMs {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public MobileBasicImpactReceipt? Impact {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public long? RetiredFrame {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public long? RetiredMs {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public long? CompletedMs {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public string? CancelReason {get;init;}
}
internal sealed record StoredMobileBasicAttack(
 [property:JsonRequired]string Policy,[property:JsonRequired]string SourceSha256,
 [property:JsonRequired]string ProfileSha256,[property:JsonRequired]int Generation,
 [property:JsonRequired]uint InitialProbabilitySeed,[property:JsonRequired]uint InitialAttackSeed,
 [property:JsonRequired]uint ProbabilitySeed,[property:JsonRequired]uint AttackSeed,
 [property:JsonRequired]IReadOnlyList<MobileBasicRootReceipt> Casts)
{
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public Jianxia2.Shared.MobileNpcHealthDomainV2? NpcHealthDomainV2 {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public Jianxia2.Shared.MobileNpcLifecycleDomainV1? NpcLifecycleDomain {get;init;}
}
