using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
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
// Inject at the real Store temp-file-before-replace boundary: no live allocation or receipt may leak.
f.Service.Open(f.Caller);var activate=f.Request(CombatTestSourcePrimaryPolicy.Action,nonce++);
var beforeActivation=JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);var beforeDisk=System.IO.File.ReadAllBytes(f.File);
var originalAdmission=f.Service.SourcePrimaryAdmission;f.Service.SourcePrimaryAdmission=null;
var unavailable=f.Service.Command(f.Caller,activate);f.Service.SourcePrimaryAdmission=originalAdmission;
var wrongRules=new CombatTestCombatService(QaEnvironment.Catalog,f.Rules with{ManaCost=2});f.Service.SourcePrimaryAdmission=()=>wrongRules.SourcePrimaryRulesCode;
var rulesDenied=f.Service.Command(f.Caller,activate);f.Service.SourcePrimaryAdmission=originalAdmission;
if(unavailable.Accepted||unavailable.Code!="combat_test_source_executor_unavailable"||rulesDenied.Accepted||rulesDenied.Code!="combat_test_source_rules_domain")throw new Exception("unknown executor/rules activation gate");
f.Authenticated=false;var authDenied=f.Service.Command(f.Caller,activate);f.Authenticated=true;
f.Contact=false;var contactDenied=f.Service.Command(f.Caller,activate);f.Contact=true;
if(authDenied.Accepted||contactDenied.Accepted||JsonSerializer.Serialize(f.Store.State,BusinessStore.Json)!=beforeActivation)throw new Exception("activation auth/contact gate");
f.Store.BeforeReplace=()=>throw new IOException("test definite pre-replace fault");
var failed=f.Service.Command(f.Caller,activate);f.Store.BeforeReplace=null;
if(failed.Accepted||JsonSerializer.Serialize(f.Store.State,BusinessStore.Json)!=beforeActivation||!System.IO.File.ReadAllBytes(f.File).SequenceEqual(beforeDisk))throw new Exception("activation rollback");
var activated=f.Service.Command(f.Caller,activate);if(!activated.Accepted||!activated.Saved)throw new Exception("activation "+activated.Code);
var activatedState=JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);var activationReplay=f.Service.Command(f.Caller,activate);
if(!activationReplay.Accepted||!activationReplay.WasReplay||JsonSerializer.Serialize(f.Store.State,BusinessStore.Json)!=activatedState)throw new Exception("activation replay");
Console.WriteLine("ACTIVATION rollback/pass replay/pass");
if(f.Store.State.Gameplay.Actors[1].Potential!=0)throw new Exception("potential not allocated");Need(ConfiguredCombatTestItemCatalog.Action);Need("grant-appearance-weapons");Need("grant-equipment");
foreach(int skill in new[]{35,36,38,39,41,46,2376})
{
 var v=f.Service.ViewSkills(f.Caller)!.Single(s=>s.SkillId==skill);Console.WriteLine("SKILL "+JsonSerializer.Serialize(v));
}
var wireViews=f.Service.ViewSkills(f.Caller)!.Where(v=>new[]{35,36,38,39,41,46,2376}.Contains(v.SkillId)).ToArray();
var decoded=CombatTestSkillSyncCodec.Decode(CombatTestSkillSyncCodec.Encode(wireViews),wireViews.Length);
if(decoded.Count(v=>v.ExecutionKind==CombatTestSourcePrimaryPolicy.ExecutionKind)!=6||decoded.Single(v=>v.SkillId==2376).ExecutionKind!="test-proxy-single-impact")throw new Exception("wire capabilities");
if(!Jianxia2.Client.Business.CombatTestEnvelope.IsTownAction(CombatTestSourcePrimaryPolicy.Action)||Jianxia2.Client.Business.CombatTestEnvelope.IsTownAction("enable-source-primary-v2"))throw new Exception("client action consumer");
Console.WriteLine("CLIENT action/cap7 actual consumers pass; graphical/network not tested");
var clientRows=wireViews.Select(x=>Jianxia2.Client.Business.CombatTestSkillBook.FromSnapshot(x,"source weapon mask")).ToArray();
var book=new Jianxia2.Client.Business.CombatTestSkillBook();
if(!book.Observe(new(1,1,1,"test-session",true,0,clientRows)))throw new Exception("actual book observe");
int gateSequence=1;
foreach(var skill in new[]{35,36,38,39,41,46})
{
 if(!book.UpdateGates(1,gateSequence++,clientRows.Select(x=>new Jianxia2.Client.Business.CombatTestSkillGate(x.SkillId,true,"")).ToArray(),0,true)||!book.Select(skill,1)||!book.Bind(0)||!book.Gate(skill,1,0).CanCast||!book.TryCast(0,0,out var binding)||binding!.SkillId!=skill)throw new Exception("actual shortcut gate "+skill);
 if(!Jianxia2.Client.Business.CombatTestDefaultAttack.TryChoose(clientRows,book.Bindings,skill==46?8:0,out var choice,out _)||choice!.SkillId!=skill)throw new Exception("actual click fallback changed selected source skill "+skill);
}
var wrongSource=wireViews.Single(x=>x.SkillId==2376) with{ExecutionKind=CombatTestSourcePrimaryPolicy.ExecutionKind};
if(Jianxia2.Client.Business.CombatTestSkillBook.FromSnapshot(wrongSource,"").Supported||Jianxia2.Client.Business.CombatTestSkillBook.FromSnapshot(wireViews.Single(x=>x.SkillId==35) with{Level=2},"").Supported)throw new Exception("actual client unknown source/level gate");
Console.WriteLine("CLIENT actual production converter + nine-slot gate + click default selection PASS six; 2376 source-kind and L2 rejected");

var inventory=f.Store.State.AdventurePlayers[1].Inventory;
foreach(var i in inventory.Items.Values.Where(i=>i.Genre==0&&i.Detail is 0 or 8))Console.WriteLine("WEAPON "+JsonSerializer.Serialize(new{i.InstanceId,i.Generation,i.Detail,i.Particular,i.Name}));
var glove=inventory.Items.Values.First(i=>i.Genre==0&&i.Detail==0);
if(!Command("equip",q=>q with{ItemInstanceId=glove.InstanceId,ItemGeneration=glove.Generation,EquipmentSlot=2}).Accepted)throw new Exception("equip");
if(!Command("travel-out",q=>q with{TargetMap=CombatTestMapProfile.GsMap}).Accepted)throw new Exception("travel");
foreach(int skill in new[]{35,36,38,39,41,46,2376})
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
 var visualBefore=f.Service.View(f.Caller)!;
 var visualSkills=f.Service.ViewSkills(f.Caller)!.Select(x=>new CombatTestLearnedExecutionSkill(x.SkillId,x.Level,Math.Max(1,x.Level),x.Executable,x.Type==3,x.ExecutionKind,x.WeaponRequirement,x.SourceClientSkillId??0)).ToArray();
 var visualContext=CombatTestLearnedExecutionContext.Capture(visualBefore,"visual-session",visualSkills,skill);
 var visualRequest=f.Request("cast-skill",nonce++) with{RequestId=Guid.NewGuid().ToString("N"),MovementSession="visual-session",SkillId=skill,SkillLevel=1,CombatEpoch=combat.Epoch,TargetId=target.EntityId,TargetGeneration=target.Generation,ExpectedTargetRevision=target.Revision};
 var result=f.Service.Command(f.Caller,visualRequest);f.Clock.Advance(2000);
 var visualReply=new CombatTestReply{RequestId=visualRequest.RequestId,RequestOpcode=CombatTestOp.Command,Accepted=result.Accepted,Saved=result.Saved,WasReplay=result.WasReplay,State=f.Service.View(f.Caller)};
 VisualChecks.Check(visualBefore,visualReply,visualRequest,visualContext,visualSkills);
 if(!result.Accepted||!result.Saved)throw new Exception("cast failed "+skill+" "+result.Code);
 var last=f.Store.State.CombatTestWorld!.Players[1].Combat!.Resolutions.Last();
 if((last.SourcePrimary is not null)!=(skill!=2376))throw new Exception("execution identity "+skill);
 var beforeReplay=JsonSerializer.Serialize(f.Store.State,BusinessStore.Json);var replay=f.Service.Command(f.Caller,last.Intent);
 if(!replay.Accepted||!replay.WasReplay||JsonSerializer.Serialize(f.Store.State,BusinessStore.Json)!=beforeReplay)throw new Exception("cast replay "+skill);
 if(last.SourcePrimary is{} accepted)Console.WriteLine("SOURCE_TRACE "+JsonSerializer.Serialize(new{skill,accepted}));
}
VisualChecks.Clocks();
Console.WriteLine("FINAL "+JsonSerializer.Serialize(new{Level=f.Store.State.Gameplay.Actors[1].Level,Learned=f.Store.State.CombatTestWorld!.Players[1].Learned.Count,Events=f.Store.State.CombatTestWorld.Players[1].Combat!.Events}));
BusinessStore.Validate(f.Store.State);
f.Store.Dispose();using(var cold=QaEnvironment.OpenStore(args[1],true)){BusinessStore.Validate(cold.State);Console.WriteLine("COLD_PASS actor="+cold.State.Gameplay.Actors[1].Level+" learned="+cold.State.CombatTestWorld!.Players[1].Learned.Count+" casts="+cold.State.CombatTestWorld.Players[1].Combat!.Resolutions.Count(x=>x.Intent.Action=="cast-skill"));}
