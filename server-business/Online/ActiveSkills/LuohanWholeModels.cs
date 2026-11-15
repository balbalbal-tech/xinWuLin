using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

// All values in this profile are declared QA inputs, never inferred NPC16 fields.
internal sealed record LuohanQaProfile
{
    public string Policy { get; init; } = LuohanWholePolicy.Id;
    public string ProbabilityRngContract { get; init; } = "source-u32-lcg-3877-29573-v1";
    public string SubRngContract { get; init; } = "retained-three-byte-sub-rng-v1";
    public string LevelPolicy { get; init; } = "new-root-frozen-child-current-level-v1";
    public int Attack { get; init; } = 100;
    public int Hit { get; init; } = 100;
    public int Dodge { get; init; } = 50;
    public int FixedDefense { get; init; } = 20;
    public int PercentDefense { get; init; } = 30;
    public int Penetration { get; init; } = 10;
    public int EffectiveLevelDifference { get; init; } = 0;
    public int GasPercent { get; init; } = 0;
    public int GasReduction { get; init; } = 0;
    public int SubAttribute9f { get; init; } = 0;
    public int SubAdd105 { get; init; } = 0;
    public int SubAddE3 { get; init; } = 0;
    public int SubRecordSigned16 { get; init; } = 0;
    public int SubByteBonus { get; init; } = 0;
    public bool Child178Available { get; init; } = true;
    public int FetterImmunity { get; init; } = 0;
    public int TargetMaxHp { get; init; } = 1000;
    public bool Admit177 { get; init; } = true;
    public bool Admit178 { get; init; } = true;
    public LuohanNewClock Clock { get; init; } = new();
}
// Source units remain separately visible in LuohanSourceRow. These milliseconds
// and cleanup decisions are explicitly NEW and versioned, not native time units.
internal sealed record LuohanNewClock
{
    public string Version { get; init; } = "new-luohan-clock-cleanup-v1";
    public int FirstImpactMs { get; init; } = 400;
    public int MainSpacingMs { get; init; } = 500;
    public int ChildOneMainMs { get; init; } = 900;
    public int ChildTwoMainMs { get; init; } = 1400;
    public int CooldownMs { get; init; } = 2000;
    public int FetterMs { get; init; } = 2000;
    public bool CancelOnMovement { get; init; } = true;
    public bool CancelOnLogout { get; init; } = true;
}
internal static class LuohanWholePolicy
{
    internal const string Id = "new-gs35-seven-whole-cast-v1";
    internal const string Provenance = "NEW seven-level whole-cast compatibility QA. Source21 parameters;35 schedules177 or replacing178. Explicit QA stats/modifiers and dedicated RNG streams; NEW configured clock, target admission, cleanup, save transaction and no awards. Unity11069 main chant only;177/178 original visuals unbound. Original fully completed skills=0.";
}
internal sealed class StoredLuohanWhole
{
    [JsonRequired] public LuohanQaProfile Profile { get; set; } = new();
    [JsonRequired] public uint InitialProbabilitySeed { get; set; }
    [JsonRequired] public uint ProbabilitySeed { get; set; }
    [JsonRequired] public uint InitialByteSeed { get; set; }
    [JsonRequired] public uint ByteSeed { get; set; }
    [JsonRequired] public bool TargetPresent { get; set; } = true;
    [JsonRequired] public bool ExternalTargetDeath { get; set; }
    [JsonRequired] public List<StoredLuohanCast> Casts { get; set; } = [];
    [JsonRequired] public List<LuohanTargetLifecycle> TargetLifecycle { get; set; } = [];
}
internal sealed class StoredLuohanCast
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public long PracticeAdmissionActorRevision {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public HeadgearFocus.HeadgearCombatSnapshot? HeadgearFocus { get; set; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingDefault)] public long RabbitAdmissionActorRevision { get; set; }
    [JsonRequired] public string CastId { get; set; } = "";
    [JsonRequired] public ActiveSkillCastRequest Intent { get; set; } = null!;
    [JsonRequired] public string IntentSha256 { get; set; } = "";
    [JsonRequired] public long AcceptedMs { get; set; }
    [JsonRequired] public AdventurePosition CasterPosition { get; set; }
    [JsonRequired] public int GasBefore { get; set; }
    [JsonRequired] public int GasAfter { get; set; }
    [JsonRequired] public int GasCost { get; set; }
    [JsonRequired] public string Status { get; set; } = "pending";
    [JsonRequired] public string TerminalReason { get; set; } = "";
    [JsonRequired] public long CompletedMs { get; set; }
    [JsonRequired] public List<StoredLuohanSlot> Slots { get; set; } = [];
    [JsonRequired] public List<ActiveSkillEvent> Events { get; set; } = [];
}
internal sealed class StoredLuohanSlot
{
    [JsonRequired] public int Slot { get; set; }
    [JsonRequired] public long DueMs { get; set; }
    [JsonRequired] public int RequestedSkill { get; set; }
    [JsonRequired] public int StageSkill { get; set; }
    [JsonRequired] public int DispatchLevel { get; set; }
    [JsonRequired] public LuohanSourceRow? Source { get; set; }
    [JsonRequired] public string Status { get; set; } = "pending";
    [JsonRequired] public long ResolvedMs { get; set; }
    [JsonRequired] public LuohanSubTrace? Sub { get; set; }
    [JsonRequired] public LuohanImpactTrace? Impact { get; set; }
}
internal sealed record LuohanSubTrace(uint SeedBefore,uint SeedAfter,int OrderDraw,int FirstDraw,int? SecondDraw,int Probability,int SelectedSkill,string Order,bool SelectedObjectAvailable);
internal sealed record LuohanImpactTrace(uint SeedBefore,uint SeedAfter,int? HitRate,int? HitDraw,
    int? FactorProbability,int? FactorDraw,int? FetterDraw,ActiveDamageTrace? Damage,string Outcome);

internal sealed record LuohanTargetLifecycle(string Reason,long ServerTimeMs,int HpBefore,int HpAfter,string PendingCastId);
