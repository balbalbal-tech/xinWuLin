using System.Text.Json.Serialization;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Sole canonical gas owner is AdventurePlayers[id].CombatResources. Absence in
// old/ordinary profiles means Unknown, never a backfilled source default.
internal sealed class StoredActiveResources
{
    [JsonRequired] public string Policy{get;set;}=ActiveSkillService.Policy;
    [JsonRequired] public int Gas{get;set;}
    [JsonRequired] public int MaxGas{get;set;}
    [JsonRequired] public int GasReductionSlot10e{get;set;}
}
internal sealed class StoredActiveSkillWorld
{
    [JsonRequired] public string Policy{get;set;}=ActiveSkillService.Policy;
    [JsonRequired] public uint RandomSeed{get;set;}
    [JsonRequired] public long Revision{get;set;}=1;
}
internal sealed class StoredActiveTarget
{
    [JsonRequired] public long Id{get;set;}
    [JsonRequired] public int Generation{get;set;}=1;
    [JsonRequired] public long Revision{get;set;}=1;
    [JsonRequired] public int ModelResource{get;set;}=10001;
    [JsonRequired] public int Hp{get;set;}=120;
    [JsonRequired] public int MaxHp{get;set;}=120;
    [JsonRequired] public string Lifecycle{get;set;}="alive";
    [JsonRequired] public AdventurePosition Position{get;set;}
    [JsonRequired] public List<StoredFetterApplication> Fetters{get;set;}=[];
    [JsonRequired] public int FetterCount{get;set;}
    [JsonRequired] public int StateFlags{get;set;}
    [JsonRequired] public long FetterDeadlineMs{get;set;}
}
internal sealed record StoredFetterApplication(
    [property:JsonRequired]string CastId,[property:JsonRequired]long DeadlineMs);
internal sealed class StoredActiveCast
{
    [JsonRequired] public string CastId{get;set;}="";
    [JsonRequired] public ActiveSkillCastRequest Intent{get;set;}=null!;
    [JsonRequired] public string IntentSha256{get;set;}="";
    [JsonRequired] public long AcceptedMs{get;set;}
    [JsonRequired] public long ImpactAtMs{get;set;}
    [JsonRequired] public AdventurePosition CasterPosition{get;set;}
    [JsonRequired] public string Status{get;set;}="pending";
    [JsonRequired] public int GasBefore{get;set;}
    [JsonRequired] public int GasAfter{get;set;}
    [JsonRequired] public uint SeedBefore{get;set;}
    [JsonRequired] public uint SeedAfter{get;set;}
    [JsonRequired] public int? HitRate{get;set;}
    [JsonRequired] public int? HitDraw{get;set;}
    [JsonRequired] public int? FactorProbability{get;set;}
    [JsonRequired] public int? FactorDraw{get;set;}
    [JsonRequired] public int? FetterDraw{get;set;}
    [JsonRequired] public ActiveDamageTrace? DamageTrace{get;set;}
    [JsonRequired] public List<ActiveSkillEvent> Events{get;set;}=[];
}
internal sealed class StoredActiveSkillOwner
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public StoredOrdinaryDummyRenewals? DummyRenewals {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public StoredOrdinaryGasRecoveries? GasRecoveries {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryCombat.Ordinary35UpgradeReference? Ordinary35Upgrade {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryCombat.Ordinary36UpgradeReference? Ordinary36Upgrade {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryCombat.StoredSecondCombatLesson? SecondLesson {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryCombat.StoredOrdinaryCombatLesson? OrdinaryTraining {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public StoredOrdinaryEarlyGasRecovery? EarlyGasRecovery {get;set;}
    public StoredLuohanWhole? Whole {get;set;}
    [JsonRequired] public uint CharacterId{get;set;}
    [JsonRequired] public int Generation{get;set;}
    [JsonRequired] public string Policy{get;set;}=ActiveSkillService.Policy;
    [JsonRequired] public string Provenance{get;set;}=ActiveSkillService.Provenance;
    [JsonRequired] public long Revision{get;set;}=1;
    [JsonRequired] public Dictionary<int,CombatLearnedSkill> Learned{get;set;}=[];
    [JsonRequired] public int InitialGas{get;set;}=10;
    [JsonRequired] public StoredActiveTarget Target{get;set;}=new();
    [JsonRequired] public long LastCastSequence{get;set;}
    [JsonRequired] public long LastEventId{get;set;}
    [JsonRequired] public long CooldownUntilMs{get;set;}
    [JsonRequired] public string PendingCastId{get;set;}="";
    [JsonRequired] public List<StoredActiveCast> Casts{get;set;}=[];
    [JsonRequired] public List<ActiveSkillEvent> Events{get;set;}=[];
}
