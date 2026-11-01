using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
using XinWuLin.All31Combat;
using G=XinWuLin.GenericNewQuest;
// Persistence-unit fixture: synthetic trusted world/contact. NOT Main, NPC proximity, dialogue or actual travel coverage.
if(args.Length!=2)throw new ArgumentException("repo new-isolated-store-directory");
var config=Path.Combine(Path.GetFullPath(args[0]),"config/new-configured-world");var path=Path.GetFullPath(args[1]);if(Directory.Exists(path))throw new Exception("new directory required");
var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));
var deployment=NewDefaultGenericQuestStartup.LoadGuide1206(config,Path.Combine(config,"npc-readonly-source.v1.json.gz")).GuideBinding!.Deployment;
var creation=OrdinaryGenericFreshCreationPolicy.CreateNamed("携带测试",2);var checks=new List<string>();void Check(bool value,string name){if(!value)throw new Exception(name);checks.Add(name);}
string Id()=>Guid.NewGuid().ToString("N");string? savedEquipment=null,savedInventory=null;
void Carry(FreshCombatQuestStore s,string label)
{var a=s.Read();Check(JsonSerializer.Serialize(a.Equipment)==savedEquipment&&a.InventorySha256==savedInventory&&a.Inventory[FreshCombatQuestStore.TrainingWeaponItemKey]==1&&a.Equipment!.Equipped,label+" exact Equipment and owned inventory carried");}
WorldCombatCore? core=null;MapJournal? journal=null;AggregateLease? owner=null;TrustedCombatContext? context=null;
void Entry(FreshCombatQuestStore s,int map,bool rebind=false)
{
 core?.Dispose();journal?.Dispose();var b=s.Read();if(owner is null||rebind)owner=s.BindAuthenticatedOwner(b.CharacterId);
 var p=b.Position with{MapId=map,MapEpoch=b.Position.MapEpoch+1,Revision=b.Position.Revision+1};long connection=rebind||b.ConnectionGeneration==0?b.ConnectionGeneration+1:b.ConnectionGeneration;
 context=new(b.CharacterId,connection,p,b.PlayerLife!.Hp>0);var geometry=new Geometry();journal=s.PrepareMapEntry(owner,b,()=>context!,geometry);var scoped=CombatMapRegistry.ForMap(registry,(uint)map);
 core=b.Maps.ContainsKey((uint)map)?WorldCombatCore.RestoreCommitted(scoped,b.CharacterId,p.MapEpoch,journal,geometry):WorldCombatCore.CreateFresh(scoped,scoped.Monsters.Values.Select(x=>new RuntimeMonsterObservation(x,1,true)).ToArray(),p.MapEpoch,b.CharacterId,journal,geometry);
}
using(var s=FreshCombatQuestStore.CreateTrainingEquipmentGeneric(path,policy,new(25,1,1,74.416,0,79.4823),registry,deployment,creation))
{
 Entry(s,25);s.ClaimTrainingWeapon(owner!,s.Read(),Id());s.EquipTrainingWeapon(owner!,s.Read(),Id());savedEquipment=JsonSerializer.Serialize(s.Read().Equipment);savedInventory=s.Read().InventorySha256;
 var b=s.Read();var move=b.Position with{Revision=b.Position.Revision+1,X=b.Position.X+.1};s.UpdateWorld(owner!,b,move);context=context! with{Position=move};Carry(s,"trusted Move");
 Entry(s,1);Carry(s,"same-owner trusted map25-to1 entry");
 var world=new UnitWorld();world.Set(s.Read());s.AttachGeneric(owner!,s.Read(),world,world);Carry(s,"generic Genesis");
 var d=deployment.Get(1204);
 foreach(var action in new[]{G.ActionKind.Accept,G.ActionKind.Talk,G.ActionKind.Submit})
 {
  world.Set(s.Read());world.Contact=action==G.ActionKind.Accept?d.Publishers[0]:action==G.ActionKind.Talk?d.TalkTargets[0]:d.Verifiers[0];
  var cap=s.PrepareGeneric(owner!,s.Read(),1204,action,world.Contact);var result=s.ConfirmGeneric(owner!,s.Read(),cap);Check(result.Status=="Applied","generic core "+action+" legitimate source state transition");Carry(s,"generic "+action);
 }
 Check(s.Read().TotalExperience==70&&s.Read().GenericRoot!.Transaction.After.Rewards.Length==1,"one core-generated70 reward receipt no raw XP grant");
 var before=s.Read();var fence=new GuideWorldFence(before.Position,before.ConnectionGeneration,true);var upgrade=s.PrepareLevelUpgrade(owner!,before,fence);Carry(s,"manual Prepare");var after=s.ConfirmLevelUpgrade(owner!,before,upgrade,fence);
 Check(after.DerivedLevel==2&&after.TotalExperience==70&&after.SpentExperience==10&&after.AvailableExperience==60,"original level CAS consumes10 from70");Carry(s,"manual Confirm");
 var dead=s.DamageOrdinaryPlayer(owner!,after,after.PlayerLife!.LifeSequence,after.PlayerLife.HealthRevision,100);context=context! with{Alive=false};Check(dead.PlayerLife!.Hp==0,"trusted damage creates actual durable death");Carry(s,"player death");
 Entry(s,1,true);Carry(s,"legal dead entry new epoch");var stopped=s.Read();var revived=s.ReviveOrdinaryPlayer(owner!,stopped,stopped.PlayerLife!.LifeSequence,stopped.PlayerLife.HealthRevision,stopped.PlayerLife.DeathNonce!,stopped.Position);context=context! with{Alive=true};Check(revived.PlayerLife!.Hp==100&&revived.PlayerLife.LifeSequence==2,"unique original revive after dead entry");Carry(s,"revive");
 core!.Dispose();journal!.Dispose();core=null;journal=null;
}
using(var s=FreshCombatQuestStore.OpenTrainingEquipmentGeneric(path,policy,registry,deployment,creation))
{Carry(s,"complete-history reopen");Check(s.Read().DerivedLevel==2&&s.Read().TotalExperience==70&&s.Read().SpentExperience==10&&s.Read().PlayerLife!.Hp==100&&s.Read().PlayerLife!.LifeSequence==2,"full histories recover quest reward level spend and revive");s.VerifyHistoryBytes();Check(true,"all content-addressed history bytes verified");}
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,count=checks.Count,checks,scope="Store API unit test with synthetic trusted world/contact only; real core-generated receipts and real publication, NOT actual NPC/Main/dialogue/travel/combat"},new JsonSerializerOptions{WriteIndented=true}));
sealed class Geometry:IServerHitGeometry{public bool Admits(HitSegment _)=>true;}
sealed class UnitWorld:G.ITrustedWorld,G.IMonotonicClock
{
 G.WorldContext current=null!;public G.NpcIdentity Contact=null!;public long Milliseconds=>0;
 public void Set(CombatQuestSnapshot s)=>current=new(s.CharacterId,s.ConnectionGeneration,(uint)s.Position.MapId,s.Position.MapEpoch,s.Position.Revision,s.DerivedLevel,s.Quest.Genesis.CareerEnum,s.Quest.Genesis.Sect,0,0,s.PlayerLife!.Hp>0);
 public G.WorldContext Read()=>current;public bool IsContact(G.NpcIdentity npc)=>npc==Contact;
}
