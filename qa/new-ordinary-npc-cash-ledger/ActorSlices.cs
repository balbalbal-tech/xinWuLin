using System.Text.Json.Serialization;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessScripts
{
public sealed record LifeSkill(int Id,int Level,int Maximum,int LearningFlag);
public sealed class NpcEconomy
{
    public long? Cash {get;set;}
    public long? ForgetTask1941 {get;set;}
    public List<long>? Skill3Recipes {get;set;}
}
public sealed record LearningActorSeed(long Id,int Generation,int Level,int Map,IReadOnlyList<LifeSkill> Skills,int X=1607,int Y=2970,NpcEconomy? Economy=null,ActorTravelState? Travel=null);
public sealed class LearningActor
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NpcCashHistory? CashHistory {get;set;}
    [JsonRequired] public long Id {get;set;}
    [JsonRequired] public int Generation {get;set;}
    [JsonRequired] public int Level {get;set;}
    // Optional actual potential authority. Legacy saves retain Unknown.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? Potential {get;set;}
    [JsonRequired] public int Map {get;set;}
    [JsonRequired] public int X {get;set;}
    [JsonRequired] public int Y {get;set;}
    [JsonRequired] public long Revision {get;set;}=1;
    [JsonRequired] public Dictionary<int,LifeSkill> Skills {get;set;}=[];
    // Absent in older saves means Unknown, never an implicit zero wallet/task.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NpcEconomy? Economy {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ActorTravelState? Travel {get;set;}
}
public sealed class ActorTravelState
{
    [JsonRequired] public int FightState {get;set;}
    [JsonRequired] public long? PartyId {get;set;}
    [JsonRequired] public string InteractionDomain {get;set;}="";
}
}
namespace Baseline
{
public sealed class LearningActor
{
    [JsonRequired] public long Id {get;set;}
    [JsonRequired] public int Generation {get;set;}
    [JsonRequired] public int Level {get;set;}
    // Optional actual potential authority. Legacy saves retain Unknown.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? Potential {get;set;}
    [JsonRequired] public int Map {get;set;}
    [JsonRequired] public int X {get;set;}
    [JsonRequired] public int Y {get;set;}
    [JsonRequired] public long Revision {get;set;}=1;
    [JsonRequired] public Dictionary<int,LifeSkill> Skills {get;set;}=[];
    // Absent in older saves means Unknown, never an implicit zero wallet/task.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public NpcEconomy? Economy {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ActorTravelState? Travel {get;set;}
}
}
