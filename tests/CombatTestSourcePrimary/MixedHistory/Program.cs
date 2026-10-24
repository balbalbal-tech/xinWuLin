using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
if(args.Length!=2)throw new Exception("source-root fresh-save");
QaEnvironment.Initialize(args[0],Path.Combine(args[0],"server-business/Online/CombatTestItems/Resources"));
using var f=new Fixture(args[1],true);int nonce=1;
f.Service.DecorateSkill=(s,id,v)=>BusinessServer.DecorateCombatTestSkill(s,id,v,f.Rules);
CombatTestResult Command(string action,Func<CombatTestActionRequest,CombatTestActionRequest>? alter=null)
{
 if(CombatTestService.RequiresNpc(action)){var o=f.Service.Open(f.Caller);if(!o.Accepted)throw new Exception(o.Code);}
 var q=f.Request(action,nonce++);if(alter is not null)q=alter(q);var result=f.Service.Command(f.Caller,q);Console.WriteLine(JsonSerializer.Serialize(new{action,result}));f.Clock.Advance(2000);return result;
}
void Need(string a){if(!Command(a).Accepted)throw new Exception(a);}
Need("level-60");Need("learn-all-skills");
bool activated=false;
Need(ConfiguredCombatTestItemCatalog.Action);Need("grant-appearance-weapons");Need("grant-equipment");
foreach(int skill in new[]{35,36,38,39,41,46,2376})
{
 var v=f.Service.ViewSkills(f.Caller)!.Single(s=>s.SkillId==skill);Console.WriteLine("SKILL "+JsonSerializer.Serialize(v));
}
var inventory=f.Store.State.AdventurePlayers[1].Inventory;
foreach(var i in inventory.Items.Values.Where(i=>i.Genre==0&&i.Detail is 0 or 8))Console.WriteLine("WEAPON "+JsonSerializer.Serialize(new{i.InstanceId,i.Generation,i.Detail,i.Particular,i.Name}));
var glove=inventory.Items.Values.First(i=>i.Genre==0&&i.Detail==0);
if(!Command("equip",q=>q with{ItemInstanceId=glove.InstanceId,ItemGeneration=glove.Generation,EquipmentSlot=2}).Accepted)throw new Exception("equip");
if(!Command("travel-out",q=>q with{TargetMap=CombatTestMapProfile.GsMap}).Accepted)throw new Exception("travel");
foreach(int skill in new[]{35,35,36,38,39,41,46,2376})
{
 if(skill==46){var staff=inventory.Items.Values.First(i=>i.Genre==0&&i.Detail==8);Command("equip",q=>q with{ItemInstanceId=staff.InstanceId,ItemGeneration=staff.Generation,EquipmentSlot=2});}
 if(skill==2376)Command("equip",q=>q with{ItemInstanceId=glove.InstanceId,ItemGeneration=glove.Generation,EquipmentSlot=2});
 var player=f.Store.State.AdventurePlayers[1];var combat=f.Store.State.CombatTestWorld!.Players[1].Combat!;
 var target=combat.Monsters.Values.Where(m=>m.Hp>0).OrderBy(m=>AdventureNavigation.Distance(CombatTestMapProfile.Project(player.Position),CombatTestMapProfile.Project(m.Position))).First();
 using(var dummy=new MemoryStream())
 {
  var movement=new AdventureMovementService(f.Store.State,AdventureNavigation.Load(Path.Combine(args[0],"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz")),f.Store.Save,_=>null,f.Clock,QaEnvironment.Maps);
  var bound=movement.Bind(1,1);var dest=CombatTestMapProfile.Project(target.Position);
  var reply=movement.Move(1,1,new(){CharacterId=1,CharacterGeneration=1,Session=bound.Session,Sequence=bound.LastSequence+1,PolicyId=bound.PolicyId,PolicyVersion=bound.PolicyVersion,TargetX=dest.X,TargetZ=dest.Z});
  Console.WriteLine("MOVE "+JsonSerializer.Serialize(reply));
  for(int tick=0;tick<200&&movement.State(1,1)!.Moving;tick++){f.Clock.Advance(100);movement.Tick(new HashSet<uint>{1});}
  if(!movement.Checkpoint())throw new Exception("movement checkpoint");Console.WriteLine("MOVE_FINAL "+JsonSerializer.Serialize(movement.State(1,1)));
 }
 Console.WriteLine("CAST_INPUT "+JsonSerializer.Serialize(new{skill,ActorLevel=f.Store.State.Gameplay.Actors[1].Level,SkillLevel=1,Distance=AdventureNavigation.Distance(CombatTestMapProfile.Project(player.Position),CombatTestMapProfile.Project(target.Position)),target.EntityId,target.Hp}));
 var result=Command("cast-skill",q=>q with{SkillId=skill,SkillLevel=1,CombatEpoch=combat.Epoch,TargetId=target.EntityId,TargetGeneration=target.Generation,ExpectedTargetRevision=target.Revision});
 if(!result.Accepted||!result.Saved)throw new Exception("cast failed "+skill+" "+result.Code);
 var last=f.Store.State.CombatTestWorld!.Players[1].Combat!.Resolutions.Last();
 if((last.SourcePrimary is not null)!=(activated&&skill!=2376))throw new Exception("execution identity "+skill);
 var beforeReplay=JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);var replay=f.Service.Command(f.Caller,last.Intent);
 if(!replay.Accepted||!replay.WasReplay||JsonSerializer.Serialize(f.Store.State,BusinessStore.Json)!=beforeReplay)throw new Exception("cast replay "+skill);
 if(last.SourcePrimary is{} accepted)Console.WriteLine("SOURCE_TRACE "+JsonSerializer.Serialize(new{skill,accepted}));
 if(!activated)
 {
  if(!Command("travel-return",q=>q with{TargetMap=100}).Accepted)throw new Exception("return for activation");
  Directory.CreateDirectory(args[1]+"-legacy-control");System.IO.File.Copy(f.File,Path.Combine(args[1]+"-legacy-control","business-world.json"),true);
  Need(CombatTestSourcePrimaryPolicy.Action);activated=true;
  if(f.Store.State.Gameplay.Actors[1].Potential!=0)throw new Exception("mixed allocation");
  if(!Command("travel-out",q=>q with{TargetMap=105}).Accepted)throw new Exception("second departure");
  Console.WriteLine("MIXED proxy35 before activation retained; source phase begins");
 }

}
Console.WriteLine("FINAL "+JsonSerializer.Serialize(new{Level=f.Store.State.Gameplay.Actors[1].Level,Learned=f.Store.State.CombatTestWorld!.Players[1].Learned.Count,Events=f.Store.State.CombatTestWorld.Players[1].Combat!.Events}));
BusinessStore.Validate(f.Store.State);
f.Store.Dispose();using(var cold=QaEnvironment.OpenStore(args[1],true)){BusinessStore.Validate(cold.State);Console.WriteLine("COLD_PASS actor="+cold.State.Gameplay.Actors[1].Level+" learned="+cold.State.CombatTestWorld!.Players[1].Learned.Count+" casts="+cold.State.CombatTestWorld.Players[1].Combat!.Resolutions.Count(x=>x.Intent.Action=="cast-skill"));}
