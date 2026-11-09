using System.Diagnostics;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Authority;
using G=XinWuLin.GenericNewQuest;
int checks=0;void Check(string n,bool b){if(!b)throw new Exception(n);Console.WriteLine($"PASS {++checks} {n}");}
void Reject(string n,Action a){try{a();}catch(Exception e)when(e is InvalidOperationException or InvalidDataException or IOException){Check(n,true);return;}throw new Exception("accepted "+n);}
string stage=Path.GetFullPath(args[0]),fresh=Path.GetFullPath(args[1]);Check("fresh fixture",!Directory.Exists(fresh));Directory.CreateDirectory(fresh);
string config=Path.Combine(stage,"config/new-configured-world");var startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(stage,"config/configured-world/maps.NEW168-170.v1.json"),Path.Combine(stage,"client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
var factory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup);
var creation=factory.CreatePolicy("任务接取验证",3);string world=Path.Combine(fresh,"actual-world");factory.Create(world,creation);
using var owner=(NewOrdinaryCharacterWorldRootFactory.Session)factory.Open(world,creation);var save=owner.WorldSave;Check("own real fixture authorization",save.Authorize(File.ReadAllText(Path.Combine(world,NewConfiguredManualLevelWorldSave.TokenFile)).Trim()));
var initial=save.Aggregate.Read();
var historical=save.Aggregate.ReadCommittedHistoricalRoot(save.OwnerLease!,initial,initial.StoreRevision,initial.AggregateSha256);
Check("exact committed current root decoded",G.Policy.Hash(historical)==G.Policy.Hash(initial));
Reject("negative revision",()=>save.Aggregate.ReadCommittedHistoricalRoot(save.OwnerLease!,initial,-1,initial.AggregateSha256));
Reject("future revision",()=>save.Aggregate.ReadCommittedHistoricalRoot(save.OwnerLease!,initial,initial.StoreRevision+1,initial.AggregateSha256));
Reject("wrong root",()=>save.Aggregate.ReadCommittedHistoricalRoot(save.OwnerLease!,initial,initial.StoreRevision,new string('a',64)));
Reject("noncanonical hash",()=>save.Aggregate.ReadCommittedHistoricalRoot(save.OwnerLease!,initial,0,"bad"));
object gate=new();var current=save.Position with{MapEpoch=save.Position.MapEpoch+1,Revision=save.Position.Revision+1};
using(var combat=new NewConfiguredManualLevelCombatSession(gate,save,catalog,population,()=>current,current))
{
 var latest=save.Aggregate.Read();Check("real entry publishes new source root",latest.StoreRevision>initial.StoreRevision);
 Reject("stale expected fence",()=>save.Aggregate.ReadCommittedHistoricalRoot(save.OwnerLease!,initial,0,initial.AggregateSha256));
 var old=save.Aggregate.ReadCommittedHistoricalRoot(save.OwnerLease!,latest,initial.StoreRevision,initial.AggregateSha256);
 Check("historical root remains exact across real map entry",G.Policy.Hash(old)==G.Policy.Hash(initial));
 Check("read cannot change current source",G.Policy.Hash(save.Aggregate.Read())==G.Policy.Hash(latest));
 var commitPath=Path.Combine(world,"aggregate",$"commit-{latest.StoreRevision:D16}.json");var originalCommit=File.ReadAllBytes(commitPath);
 try{File.WriteAllBytes(commitPath,originalCommit.Concat(new byte[]{32}).ToArray());Reject("altered live tip cannot authenticate historical root",()=>save.Aggregate.ReadCommittedHistoricalRoot(save.OwnerLease!,latest,initial.StoreRevision,initial.AggregateSha256));}finally{File.WriteAllBytes(commitPath,originalCommit);}
 var payloadPath=Path.Combine(world,"aggregate","state-"+initial.AggregateSha256+".json");var originalPayload=File.ReadAllBytes(payloadPath);
 try{File.WriteAllBytes(payloadPath,originalPayload.Concat(new byte[]{32}).ToArray());Reject("altered historical payload rejected",()=>save.Aggregate.ReadCommittedHistoricalRoot(save.OwnerLease!,latest,initial.StoreRevision,initial.AggregateSha256));}finally{File.WriteAllBytes(payloadPath,originalPayload);}
 Check("restored isolated negative fixture still authenticates",G.Policy.Hash(save.Aggregate.ReadCommittedHistoricalRoot(save.OwnerLease!,latest,initial.StoreRevision,initial.AggregateSha256))==G.Policy.Hash(initial));

 Reject("foreign owner",()=>save.Aggregate.ReadCommittedHistoricalRoot(null!,latest,0,initial.AggregateSha256));
}
owner.Dispose();
using(var reopened=(NewOrdinaryCharacterWorldRootFactory.Session)factory.Open(world,creation))
{
 var cold=reopened.WorldSave;Check("cold real authorization",cold.Authorize(File.ReadAllText(Path.Combine(world,NewConfiguredManualLevelWorldSave.TokenFile)).Trim()));
 var now=cold.Aggregate.Read();var old=cold.Aggregate.ReadCommittedHistoricalRoot(cold.OwnerLease!,now,initial.StoreRevision,initial.AggregateSha256);
 Check("cold original policy decoder recovers exact historical root",G.Policy.Hash(old)==G.Policy.Hash(initial));
 Check("cold historical reading grants no XP",cold.Aggregate.Read().TotalExperience==0);
}
Console.WriteLine($"PASS {checks} checks; no task reward, TCP, movement spoof, or old-save migration");
