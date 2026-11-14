using System.Collections.Immutable;
using System.Text.Json;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.All31ManualLevel.Persistence;

static class Program
{
 static void A(bool ok,string message){if(!ok)throw new Exception(message);}
 static void Reject(Action action,string message){try{action();}catch(InvalidDataException){return;}catch(OverflowException){return;}throw new Exception("not rejected: "+message);}
 static CombatMutation Sign(CombatMutation m)=>m with{AfterCheckpoint=NewCombatPolicy.Hash(m.After),MutationSha256=NewCombatPolicy.Hash(m with{AfterCheckpoint=NewCombatPolicy.Hash(m.After),MutationSha256=""})};
 static void Main(string[] args)
 {
  var row=JsonSerializer.Deserialize<MonsterRow>(File.ReadAllText(args[0]),new JsonSerializerOptions{PropertyNameCaseInsensitive=true})!;
  A(OrdinaryKillExperienceSource.Eligible(row),"actual fixed map1 enemy admitted");
  foreach(var r in new[]{row with{EntityId=999},row with{MapId=3},row with{PrototypeId=1184},row with{SourceJoinCombat=false},row with{SourceUndead=true},row with{SourceLossless=true},row with{SourceActivity=true},row with{Placeholder=true},row with{SourceClientInvisible=true},row with{BinaryPrototypeRowSha256=new string('0',64)}})
   A(!OrdinaryKillExperienceSource.Eligible(r),"finite NEW source gate");
  string owner=new('a',32),instance=new('b',32),tx=new('c',32);
  var target=new TargetState(row,1,4,25,null);
  var before=new CombatSnapshot(NewCombatPolicy.Id,instance,1,1000001,3,3,owner,new string('1',64),new string('2',64),0,[target]);
  var after=before with{Revision=4,LastAcceptedAttackAtMilliseconds=750,Targets=[target with{Hp=0,Revision=5,DiedAtMilliseconds=750}]};
  var mutation=Sign(new("Damage",tx,NewCombatPolicy.Hash(before),3,"",after,row.EntityId,25,owner,$"{instance}:{row.EntityId}:1",750,""));
  var e=OrdinaryKillExperienceProjection.FromValidatedMutation(owner,2,4,true,8,1,3,before,mutation);
  var empty=OrdinaryKillExperiencePartition.Fresh;var candidate=OrdinaryKillExperience.Prepare(empty,e);
  OrdinaryKillExperience.ValidateTransition(empty,candidate,owner,8,9,e);
  A(empty.TotalEarned==0&&candidate.TotalEarned==25,"only candidate differs; no commit is simulated");
  var restored=JsonSerializer.Deserialize<OrdinaryKillExperiencePartition>(JsonSerializer.Serialize(candidate))!;
  OrdinaryKillExperience.Validate(restored,owner,9);A(restored.Receipts.SequenceEqual(candidate.Receipts)&&restored.TotalEarned==25,"receipt serialization round trip");
  A(!JsonSerializer.Serialize(candidate).Contains("TotalEarned"),"derived earned not imported");
  Reject(()=>OrdinaryKillExperienceProjection.FromValidatedMutation(owner,2,4,true,8,1,3,before,Sign(mutation with{Damage=50})),"raw overkill is not actual damage");
  Reject(()=>OrdinaryKillExperienceProjection.FromValidatedMutation(owner,2,4,false,8,1,3,before,mutation),"dead owner");
  Reject(()=>OrdinaryKillExperienceProjection.FromValidatedMutation(owner,2,4,true,8,1,4,before,mutation),"wrong epoch");
  var rebound=OrdinaryKillExperienceProjection.FromValidatedMutation(owner,3,5,true,9,1,3,before,mutation);
  Reject(()=>OrdinaryKillExperience.Prepare(candidate,rebound),"same monster life after owner revive or reconnect");
  OrdinaryKillExperience.ValidateTransition(candidate,candidate,owner,9,10,null);
  Reject(()=>OrdinaryKillExperience.ValidateTransition(empty,candidate,owner,8,9,null),"no reward-only mutation");
  long questEarned=1840,spent=1000;A(checked(questEarned+candidate.TotalEarned-spent)==865,"additive earned-minus-spent arithmetic only, no level action");
  Console.WriteLine("PASS actual combat DTO pure projection + finite source gate + candidate replay/JSON. No Store/Main/Auth or durability operation executed.");
 }
}
