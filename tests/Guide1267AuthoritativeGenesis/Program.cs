using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
int checks=0;void Check(string name,bool ok){if(!ok)throw new Exception(name);Console.WriteLine($"PASS {++checks} {name}");}
void Reject(string name,Action action){try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or IOException){Check(name,true);return;}throw new Exception("accepted "+name);}
string stage=Path.GetFullPath(args[0]),fresh=Path.GetFullPath(args[1]);Check("entire isolated fixture absent",!Directory.Exists(fresh));Directory.CreateDirectory(fresh);
string config=Path.Combine(stage,"config/new-configured-world");var startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(stage,"config/configured-world/maps.NEW168-170.v1.json"),Path.Combine(stage,"client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
var factory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup);
var creation=factory.CreatePolicy("任务根验证",3);string world=Path.Combine(fresh,"actual-world");factory.Create(world,creation);
using var session=(NewOrdinaryCharacterWorldRootFactory.Session)factory.Open(world,creation);var actual=session.WorldSave.Aggregate;var before=actual.Read();
Check("official factory level1 map25 with no quests or XP",before.DerivedLevel==1&&before.Position.MapId==25&&before.TotalExperience==0&&before.GenericRoot is null&&actual.IsTrainingDamageProfile);
var binding=NewGuide1267SourceBinding.Compile(File.ReadAllBytes(Path.Combine(stage,"config/reviewed-task-candidates/guide1267-1269-admission.v1.json")),File.ReadAllBytes(Path.Combine(config,"npc-readonly-source.v1.json.gz")));
string directory=Path.Combine(fresh,"independent-genesis");G.QuestTransaction transaction;
Reject("unauthenticated world cannot attach",()=>{using var denied=NewGuide1267GenesisStore.Create(directory,binding,session.WorldSave);});
Check("unauthenticated refusal creates no journal",!Directory.Exists(directory));
Check("actual fresh credential authorizes concrete world",session.WorldSave.Authorize(File.ReadAllText(Path.Combine(world,NewConfiguredManualLevelWorldSave.TokenFile)).Trim()));
using(var journal=NewGuide1267GenesisStore.Create(directory,binding,session.WorldSave))
{
 var core=new G.QuestEngine(binding.Deployment,journal,journal,journal,journal);transaction=journal.Published??throw new Exception("actual Core did not publish");
 Check("real Core Genesis durably acknowledged",core.ReadAcknowledged().Revision==0&&transaction.Kind=="Genesis"&&transaction.After==core.ReadAcknowledged());
 Check("world context uses actual character level map and pose revision",core.ReadAcknowledged().World.CharacterId==before.CharacterId&&core.ReadAcknowledged().World.Level==before.DerivedLevel&&core.ReadAcknowledged().World.MapId==before.Position.MapId&&core.ReadAcknowledged().World.PoseRevision==before.Position.Revision&&core.ReadAcknowledged().World.Connection==session.WorldSave.ConnectionGeneration);
 Check("no task or reward seeded",core.ReadAcknowledged().Quests.IsEmpty&&core.ReadAcknowledged().Rewards.IsEmpty&&core.ReadAcknowledged().GuideVisits.IsEmpty&&core.ReadAcknowledged().TotalEarned==0);
 Reject("level3 requirement not bypassed",()=>core.Prepare(1267,G.ActionKind.Accept,binding.Require(1267).Publisher.Identity));
 Reject("guide position authority remains unavailable",()=>journal.ReadCurrent());
 Check("no contact authority invented",!journal.IsContact(binding.Require(1267).Publisher.Identity));
 Check("duplicate Genesis rejected",journal.Commit(transaction).Status==G.CommitStatus.Rejected);
 Reject("exclusive journal lease",()=>NewGuide1267GenesisStore.ReadCold(directory,binding,session.WorldSave));
}
for(int pass=0;pass<2;pass++){var cold=NewGuide1267GenesisStore.ReadCold(directory,binding,session.WorldSave);Check("cold independent Genesis replay "+pass,G.Policy.Hash(cold)==G.Policy.Hash(transaction));}
Check("source world root position level XP remain byte-identical",G.Policy.Hash(actual.Read())==G.Policy.Hash(before));
G.QuestTransaction Rehash(G.QuestTransaction t){t=t with{BeforeSha256=G.Policy.Hash(t.After with{Revision=-1}),AfterSha256=G.Policy.Hash(t.After),TransactionSha256=""};return t with{TransactionSha256=G.Policy.Hash(t)};}
Reject("rehashed Resume is not Genesis",()=>G.GuideOnly1267GenesisRecovery.Transaction(binding.Deployment,Rehash(transaction with{Kind="RootResume"}),transaction.After.World));
Reject("rehashed injected active quest refused",()=>G.GuideOnly1267GenesisRecovery.Transaction(binding.Deployment,Rehash(transaction with{After=transaction.After with{Quests=[new(1267,binding.Require(1267).Quest.SourceSha256,G.QuestPhase.Active,0,new string('a',32),0)]}}),transaction.After.World));
Reject("rehashed injected reward refused",()=>G.GuideOnly1267GenesisRecovery.Transaction(binding.Deployment,Rehash(transaction with{After=transaction.After with{Rewards=[new(1267,new string('a',32),binding.Require(1267).Quest.SourceSha256,650,new string('b',64))]}}),transaction.After.World));
Reject("foreign authoritative world refused",()=>G.GuideOnly1267GenesisRecovery.Transaction(binding.Deployment,transaction,transaction.After.World with{Level=3}));
Reject("old composite recovery still rejects independent chain",()=>G.ReviewedGuideDeployment.Require(binding.Deployment));
Check("all source-gated failures leave live world untouched",G.Policy.Hash(actual.Read())==G.Policy.Hash(before));
Console.WriteLine($"PASS TOTAL {checks} ACTUAL_FACTORY_WORLD_REAL_CORE_GENESIS_COLD_DISK_NO_POSITION_OR_XP_MUTATION");
