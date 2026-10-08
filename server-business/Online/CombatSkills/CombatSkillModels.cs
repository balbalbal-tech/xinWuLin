using System.Text.Json.Serialization;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Server.GS.PassiveAdmission1228;
using Jianxia2.Server.GS.PassiveRegeneration1228;
namespace Jianxia2.BusinessHost.CombatSkills;

// Trusted in-lock completion of one HP-only revision. This is not a client
// supplied position or a general permission to adopt unrelated revisions.
internal readonly record struct CombatHpRevision(uint CharacterId,int Generation,
    long BeforeRevision,long AfterRevision,AdventurePosition Position,int BeforeHp,int AfterHp);

internal sealed class StoredCombatSkillWorld
{
    [JsonRequired] public string Policy{get;set;}=CombatSkillService.WorldPolicy;
    [JsonRequired] public int SharedFrame{get;set;}
    [JsonRequired] public uint GlobalRandomSeed{get;set;}
    [JsonRequired] public string RandomOrigin{get;set;}="isolated-qa-explicit-seed";
    [JsonRequired] public long Revision{get;set;}=1;
}
internal sealed class StoredCombatSkills
{
    [JsonRequired] public uint CharacterId{get;set;}
    [JsonRequired] public int Generation{get;set;}
    [JsonRequired] public long Revision{get;set;}=1;
    [JsonRequired] public string Profile{get;set;}=CombatSkillService.QaProfile;
    [JsonRequired] public string Provenance{get;set;}=CombatSkillService.QaProvenance;
    [JsonRequired] public string ContactAuthority{get;set;}=CombatSkillService.QaContact;
    // Independent of LearningActor.Skills, which remains the life-skill registry.
    [JsonRequired] public Dictionary<int,CombatLearnedSkill> Learned{get;set;}=[];
    [JsonRequired] public OwnerCheckpoint Owner{get;set;}=null!;
    [JsonRequired] public NativeSelfProfile Native{get;set;}=null!;
    [JsonRequired] public Known<int> CantRestoreLife{get;set;}=null!;
    [JsonRequired] public Known<int> Slot188{get;set;}=null!;
    [JsonRequired] public Known<int> Slot189{get;set;}=null!;
    [JsonRequired] public Known<bool> DeadFlag80{get;set;}=null!;
    [JsonRequired] public Known<bool> DeathQueueResolved{get;set;}=null!;
    [JsonRequired] public Known<bool> EarlierHeartbeatResolved{get;set;}=null!;
    [JsonRequired] public int LastConsumedFrame{get;set;}
    [JsonRequired] public int LastHealFrame{get;set;}
    [JsonRequired] public int LastHealBefore{get;set;}
    [JsonRequired] public int LastHealAfter{get;set;}
    [JsonRequired] public int TriggerIteratorResets{get;set;}
    [JsonRequired] public int LastSourceUniqueId{get;set;}
    [JsonRequired] public int CallbackPlayerIndex{get;set;}
    [JsonRequired] public string CallbackScriptIdentity{get;set;}="";
    [JsonRequired] public List<string> LastOperationOrder{get;set;}=[];
}
