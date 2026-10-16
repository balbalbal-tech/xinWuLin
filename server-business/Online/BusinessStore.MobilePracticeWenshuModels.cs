using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
namespace Jianxia2.BusinessHost;

// NEW finite collision-owner exchange types. These are not additional wire fields.
internal sealed record MobileWenshuOrigin([property:JsonRequired] uint MapId,[property:JsonRequired] int Region,
 [property:JsonRequired] int NativeX,[property:JsonRequired] int NativeY);
internal sealed record MobileWenshuMissileKey(
 [property:JsonRequired] int StageOrdinal,[property:JsonRequired] int MissileOrdinal,
 [property:JsonRequired] long AllocationGeneration);
internal sealed record MobileWenshuAllocation(
 [property:JsonRequired] MobileWenshuMissileKey Key,[property:JsonRequired] int Prototype,
 [property:JsonRequired] long DelayFrames,[property:JsonRequired] long LifeFrames);
internal sealed record MobileWenshuCell(
 [property:JsonRequired] int X,[property:JsonRequired] int Y,
 [property:JsonRequired] IReadOnlyList<MobilePracticeTargetStamp> Candidates);
internal sealed record MobileWenshuCellImpact(
 [property:JsonRequired] int X,[property:JsonRequired] int Y,
 [property:JsonRequired] IReadOnlyList<MobilePracticeTargetStamp> Candidates,
 [property:JsonRequired] uint SelectionSeedBefore,[property:JsonRequired] uint SelectionSeedAfter,
 [property:JsonRequired] uint SelectionDraw,[property:JsonRequired] int SelectedIndex,
 [property:JsonRequired] MobilePracticeImpactReceipt Impact);
internal sealed record MobileWenshuEvent(
 [property:JsonRequired] long Sequence,[property:JsonRequired] string Kind,
 [property:JsonRequired] long Frame,[property:JsonRequired] long AcceptedMs,
 [property:JsonRequired] long MetricRevisionBefore,[property:JsonRequired] long MetricRevisionAfter)
{
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? StageOrdinal {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? StageSkill {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public LuohanSubTrace? DispatchSub {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<MobileWenshuAllocation>? Allocations {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobileWenshuMissileKey? Missile {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<MobileWenshuCellImpact>? Cells {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? Reason {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobileWenshuOrigin? Origin {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobilePracticeTargetStamp? DispatchTarget {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<MobileWenshuCell>? DirectCells {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<MobileWenshuCell>? AreaCells {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public uint? SelectionSeedBefore {get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public uint? SelectionSeedAfter {get;init;}
}
internal sealed record MobileWenshuLedger(
 [property:JsonRequired] string Policy,[property:JsonRequired] IReadOnlyList<MobileWenshuEvent> Events);
internal sealed record MobilePracticeWenshuLearningReceipt(
 [property:JsonRequired] string Policy,[property:JsonRequired] uint CharacterId,
 [property:JsonRequired] int CharacterGeneration,[property:JsonRequired] int ActualLevel,
 [property:JsonRequired] int SkillId,[property:JsonRequired] int SkillLevel,
 [property:JsonRequired] string OperationId,[property:JsonRequired] long LearnedMs,
 [property:JsonRequired] MobilePracticeSupplyContact Contact,
 [property:JsonRequired] uint SelectionSeed,[property:JsonRequired] string SourceSha256,
 [property:JsonRequired] string ProfileSha256,[property:JsonRequired] StoredMobilePracticeSkill Prefix,
 [property:JsonRequired] string PrefixSha256);
