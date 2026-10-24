using System.Text.Json.Serialization;
using GsFoundation.PlayerBaseAttributes;
using Jianxia2.BusinessHost.ActiveSkills;
namespace Jianxia2.BusinessHost.CombatTest;

// NEW persisted gameplay inputs, never a claim that absent native owner fields were zero.
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record CombatTestSourcePrimaryProfile(
    [property:JsonRequired] string PolicyId,[property:JsonRequired] string DefinitionSha256,
    [property:JsonRequired] string OperationId,[property:JsonRequired] int ReceiptCursor,
    [property:JsonRequired] int CharacterGeneration,[property:JsonRequired] long PotentialBefore,
    [property:JsonRequired] long PotentialSpent,[property:JsonRequired] long PotentialAfter,
    [property:JsonRequired] int[] Allocations,[property:JsonRequired] int[] NewBaseStats,
    [property:JsonRequired] int[] NewZeroAttackOwnerValues,
    [property:JsonRequired] string GrowthSourceSha256,[property:JsonRequired] string LearnedSha256);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record CombatTestSourcePrimarySnapshot(
    [property:JsonRequired] string DefinitionSha256,[property:JsonRequired] string ActivationOperationId,
    [property:JsonRequired] string WorldId,[property:JsonRequired] uint CharacterId,[property:JsonRequired] int CharacterGeneration,
    [property:JsonRequired] Jianxia2.BusinessHost.Adventure.AdventurePosition ActorPosition,
    [property:JsonRequired] int ActorLevel,[property:JsonRequired] int Route,
    [property:JsonRequired] string LearnedSha256,[property:JsonRequired] ProjectedFiveAttributes Attributes,
    [property:JsonRequired] int NewAccuracy,[property:JsonRequired] long WeaponInstanceId,
    [property:JsonRequired] int WeaponGeneration,[property:JsonRequired] string WeaponKey,
    [property:JsonRequired] string WeaponSourceSha256,[property:JsonRequired] int WeaponDetail,
    [property:JsonRequired] int PhysicalMin,[property:JsonRequired] int PhysicalMax,
    [property:JsonRequired] int MagicMin,[property:JsonRequired] int MagicMax,
    [property:JsonRequired] string TargetSourceKey,[property:JsonRequired] string TargetTemplate,
    [property:JsonRequired] int TargetLevel,[property:JsonRequired] int TargetMaxHp,[property:JsonRequired] int TargetHp,
    [property:JsonRequired] int TargetFixedInnerDefense);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed record CombatTestSourcePrimaryAccepted(
    [property:JsonRequired] CombatTestSourcePrimarySnapshot Snapshot,
    [property:JsonRequired] string IdentitySha256,[property:JsonRequired] uint ProbabilitySeed,
    [property:JsonRequired] uint ExternalSeed,[property:JsonRequired] Type1PrimaryKernelTrace Trace);
