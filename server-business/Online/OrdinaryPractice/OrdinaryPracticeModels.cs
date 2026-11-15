using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.OrdinaryPractice;

// NEW finite repeat-training contract. Original quest rabbits and tail cards
// remain generation1; this history never rewrites or awards them again.
internal sealed class StoredOrdinaryPractice
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredPracticeGrant? Grant{get;set;}
    [JsonRequired]public int Version{get;set;}=OrdinaryPracticeContract.Version;
    [JsonRequired]public string PolicyId{get;set;}=OrdinaryPracticeContract.Id;
    [JsonRequired]public uint CharacterId{get;set;}
    [JsonRequired]public int CharacterGeneration{get;set;}
    [JsonRequired]public string CreationSha256{get;set;}="";
    // One finite pre-practice owner cut, not one recursively nested snapshot per round.
    [JsonRequired]public StoredAdventurePlayer PrefixPlayer{get;set;}=null!;
    [JsonRequired]public LearningActor PrefixActor{get;set;}=null!;
    [JsonRequired]public StoredActiveSkillOwner? PrefixCombat{get;set;}
    [JsonRequired]public string PrefixPlayerSha256{get;set;}="";
    [JsonRequired]public string PrefixActorSha256{get;set;}="";
    [JsonRequired]public string PrefixCombatSha256{get;set;}="";
    [JsonRequired]public List<StoredPracticeRound> Rounds{get;set;}=[];
}
