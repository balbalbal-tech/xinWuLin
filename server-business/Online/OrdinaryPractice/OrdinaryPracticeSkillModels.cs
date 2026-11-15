using System.Text.Json.Serialization;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.OrdinaryPractice;

// Draft V2 values: attached only by an explicit V2 Begin after full admission.
// Original StoredPracticeRound.Hits and its v1 replay contract remain unchanged.
internal sealed class StoredPracticeSkillTimeline
{
    [JsonRequired] public int Version { get; set; } = 2;
    [JsonRequired] public string PolicyId { get; set; } = "new-ordinary-skill-practice-round-v2";
    [JsonRequired] public List<StoredPracticeImpact> Impacts { get; set; } = [];
    [JsonRequired] public string PendingCastId { get; set; } = "";
    [JsonRequired] public int PendingImpactCommands { get; set; }
    [JsonRequired] public Dictionary<int,StoredPracticeSkillFacet> Facets { get; set; } = [];
}

// A source link is resolved against the real immutable Whole cast/slot during
// full-root validation. It is not a substitute for source/RNG recomputation.
internal sealed record PracticeImpactSource(
    [property:JsonRequired] long CastSequence,
    [property:JsonRequired] string CastId,
    [property:JsonRequired] int Slot,
    [property:JsonRequired] long CombatRevisionBefore);

internal sealed record PracticeBasicSource(
    [property:JsonRequired] string SessionToken,
    [property:JsonRequired] string MovementSession,
    [property:JsonRequired] long PositionXQ16,
    [property:JsonRequired] long PositionYQ16,
    [property:JsonRequired] long CombatRevisionBefore);

internal sealed record StoredPracticeImpact(
    [property:JsonRequired] PracticeTargetRef Target,
    [property:JsonRequired] string RequestId,
    [property:JsonRequired] string RequestSha256,
    [property:JsonRequired] long ExpectedPlayerRevision,
    [property:JsonRequired] long ExpectedActorRevision,
    [property:JsonRequired] long TargetRevisionBefore,
    [property:JsonRequired] long UnixMs,
    [property:JsonRequired] int HpBefore,
    [property:JsonRequired] int HpAfter,
    [property:JsonRequired] long ExperienceBefore,
    [property:JsonRequired] long ExperienceAfter,
    [property:JsonRequired] PracticeImpactSource? SkillSource,
    [property:JsonRequired] PracticeBasicSource? BasicSource);

// HP is deliberately absent: the single canonical timeline owns damage.
internal sealed class StoredPracticeSkillFacet
{
    [JsonRequired] public long Revision { get; set; } = 1;
    [JsonRequired] public int FetterCount { get; set; }
    [JsonRequired] public int StateFlags { get; set; }
    [JsonRequired] public long FetterDeadlineMs { get; set; }
    [JsonRequired] public List<Jianxia2.BusinessHost.ActiveSkills.StoredFetterApplication> Fetters { get; set; } = [];
}
