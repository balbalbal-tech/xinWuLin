using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
int checks=0;void Check(string name,bool ok){if(!ok)throw new Exception(name);Console.WriteLine($"PASS {++checks} {name}");}
void Reject(string name,Action action){try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or IOException or ArgumentException){Check(name,true);return;}throw new Exception("accepted "+name);}
string stage=Path.GetFullPath(args[0]),fresh=Path.GetFullPath(args[1]);Check("fresh isolated fixture",!Directory.Exists(fresh));Directory.CreateDirectory(fresh);
string config=Path.Combine(stage,"config/new-configured-world");var startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(stage,"config/configured-world/maps.NEW168-170.v1.json"),Path.Combine(stage,"client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
var factory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup);
var creation=factory.CreatePolicy("任务入场验证",3);string world=Path.Combine(fresh,"actual-world");factory.Create(world,creation);
using var session=(NewOrdinaryCharacterWorldRootFactory.Session)factory.Open(world,creation);var save=session.WorldSave;var birth=save.Aggregate.Read();
Check("normal birth map25 level1 XP0",birth.Position.MapId==25&&birth.DerivedLevel==1&&birth.TotalExperience==0&&birth.GenericRoot is null);
Check("real fresh world credential authorizes",save.Authorize(File.ReadAllText(Path.Combine(world,NewConfiguredManualLevelWorldSave.TokenFile)).Trim()));
var binding=NewGuide1267SourceBinding.Compile(File.ReadAllBytes(Path.Combine(stage,"config/reviewed-task-candidates/guide1267-1269-admission.v1.json")),File.ReadAllBytes(Path.Combine(config,"npc-readonly-source.v1.json.gz")));
var position=save.Position with{MapEpoch=save.Position.MapEpoch+1,Revision=save.Position.Revision+1};object gate=new();
Reject("no concrete map session cannot create entered root",()=>{using var rejected=NewGuide1267GenesisStore.CreateEntered(Path.Combine(fresh,"missing-session"),binding,save,null!);});
Check("missing session refusal does not create root",!Directory.Exists(Path.Combine(fresh,"missing-session")));
using var combat=new NewConfiguredManualLevelCombatSession(gate,save,catalog,population,()=>position,position);
var entered=save.Aggregate.Read();
Check("real MapJournal commits authenticated connection epoch",entered.ConnectionGeneration==save.ConnectionGeneration&&entered.Position.MapEpoch==position.MapEpoch&&entered.Position.Revision==position.Revision&&entered.StoreRevision>birth.StoreRevision);
Check("birth coordinates not moved or fabricated",entered.Position.MapId==birth.Position.MapId&&entered.Position.X==birth.Position.X&&entered.Position.Y==birth.Position.Y&&entered.Position.Z==birth.Position.Z);
Check("actual source roster map checkpoint exists",entered.Maps.ContainsKey(25)&&combat.InstanceId.Length>0&&!combat.IsFaulted);
Check("actual map journal owns same authenticated source",save.Aggregate.IsCurrentMapOwner(save.OwnerLease!,combat.TalkFamilyOwnedJournal,entered.CharacterId,save.ConnectionGeneration,25,position.MapEpoch));
string directory=Path.Combine(fresh,"entered-genesis");G.QuestTransaction original;
using(var journal=NewGuide1267GenesisStore.CreateEntered(directory,binding,save,combat))
{
 var core=new G.QuestEngine(binding.Deployment,journal,journal,journal,journal);original=journal.Published!;
 Check("real Core Genesis uses committed entered context",core.ReadAcknowledged().World.Connection==entered.ConnectionGeneration&&core.ReadAcknowledged().World.Epoch==entered.Position.MapEpoch&&core.ReadAcknowledged().World.PoseRevision==entered.Position.Revision);
 Reject("source level3 requirement remains",()=>core.Prepare(1267,G.ActionKind.Accept,binding.Require(1267).Publisher.Identity));
 Reject("map entry alone does not grant guide position proof",()=>journal.ReadCurrent());
 Check("map entry does not create task XP",core.ReadAcknowledged().TotalEarned==0&&core.ReadAcknowledged().Quests.IsEmpty);
}
for(int i=0;i<2;i++)Check("cold entered-world Genesis replay "+i,G.Policy.Hash(NewGuide1267GenesisStore.ReadColdEntered(directory,binding,save,combat))==G.Policy.Hash(original));
Check("independent journal leaves entered source snapshot unchanged",G.Policy.Hash(save.Aggregate.Read())==G.Policy.Hash(entered));
combat.Dispose();
Reject("retired map owner cannot cold reattach",()=>NewGuide1267GenesisStore.ReadColdEntered(directory,binding,save,combat));
Reject("retired map owner cannot create new independent root",()=>{using var rejected=NewGuide1267GenesisStore.CreateEntered(Path.Combine(fresh,"retired"),binding,save,combat);});
Check("retirement refusal creates no root",!Directory.Exists(Path.Combine(fresh,"retired")));
Check("level position and experience still original",save.Aggregate.Read().DerivedLevel==1&&save.Aggregate.Read().TotalExperience==0&&save.Aggregate.Read().Position.X==birth.Position.X&&save.Aggregate.Read().Position.Z==birth.Position.Z);
Console.WriteLine($"PASS TOTAL {checks} ACTUAL_MAP_SESSION_ENTRY_AND_INDEPENDENT_GENESIS_NO_MOVE_XP_OR_TCP");
