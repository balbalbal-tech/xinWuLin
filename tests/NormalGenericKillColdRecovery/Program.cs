using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;

// Run after the existing TCP fixture exits and disposes its Host/save. No creation,
// server startup, authentication-token access, repair, migration or mutation API.
if(args.Length!=3)throw new ArgumentException("repository, existing TCP career2 fixture directory, maps directory required");
string repository=Path.GetFullPath(args[0]),directory=Path.GetFullPath(args[1]),maps=Path.GetFullPath(args[2]);
if(!Directory.Exists(directory)||!File.Exists(Path.Combine(directory,NewConfiguredManualLevelWorldSave.Marker)))
 throw new InvalidOperationException("existing_completed_TCP_fixture_required_do_not_create");
string config=Path.Combine(repository,"config/new-configured-world");
var startup=NewDefaultGenericQuestStartup.Load(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(repository,"config/configured-world/maps.NEW168-170.v1.json"),maps,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
int checks=0;string? previousRoot=null,previousCharacter=null,previousReceipts=null;long previousRevision=-1;
void Check(bool value,string message){if(!value)throw new Exception("FAIL "+message);Console.WriteLine($"PASS {++checks} {message}");}
for(int pass=1;pass<=2;pass++)
{
 using var save=new NewConfiguredManualLevelWorldSave(directory,catalog,1,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,OrdinaryGenericFreshCreationPolicy.Create(2));
 var root=save.Aggregate.Read();var generic=root.GenericRoot?.Transaction.After??throw new Exception("persisted_generic_root_required");
 Check(!save.IsFaulted&&save.Aggregate.StorageSchemaVersion==12,$"cold open {pass}: existing schema12 validated, no migration");
 Check(root.Quest.Genesis.CareerEnum==2,$"cold open {pass}: original fresh Career2 retained");
 Check(generic.Quests.Length==2&&generic.Quests.Select(q=>q.QuestId).Order().SequenceEqual(new uint[]{1204,1205}),$"cold open {pass}: exact two completed source tasks retained");
 var talk=generic.Quests.Single(q=>q.QuestId==1204);var kill=generic.Quests.Single(q=>q.QuestId==1205);
 Check(talk.Phase==G.QuestPhase.Completed&&talk.Progress==1&&talk.SourceSha256==startup.Binding.Get(1204).Quest.SourceSha256,$"cold open {pass}: original Talk completion/source identity survives");
 Check(kill.Phase==G.QuestPhase.Completed&&kill.Progress==3&&kill.SourceSha256==startup.KillBinding.Get(1205).Quest.SourceSha256,$"cold open {pass}: three-kill completion/source identity survives");
 Check(generic.Deaths.Length==3&&generic.Deaths.Select(d=>d.DeathId).Distinct().Count()==3&&generic.Deaths.All(d=>d.QuestId==1205&&d.InstanceId==kill.InstanceId&&d.Evidence.ServerSequence>kill.AcceptedDeathFloor&&startup.KillBinding.Get(1205).Quest.KillTargets.Contains(d.Evidence.Identity)),$"cold open {pass}: three unique post-accept source deaths preserved");
 Check(generic.Rewards.Length==2&&generic.Rewards.Select(r=>r.ReceiptId).Distinct().Count()==2,$"cold open {pass}: exactly two unique reward receipts, no duplicate submit reward");
 Check(generic.Rewards.Single(r=>r.QuestId==1204) is{Experience:70} tr&&tr.InstanceId==talk.InstanceId&&tr.SourceSha256==talk.SourceSha256&&tr.ReceiptId.Length==64,$"cold open {pass}: exact original70 reward receipt retained");
 Check(generic.Rewards.Single(r=>r.QuestId==1205) is{Experience:200} kr&&kr.InstanceId==kill.InstanceId&&kr.SourceSha256==kill.SourceSha256&&kr.ReceiptId.Length==64,$"cold open {pass}: exact original200 reward receipt retained");
 Check(generic.TotalEarned==270&&root.TotalExperience==270,$"cold open {pass}: persisted earned/available270, no local reward synthesis");
 string receipts=string.Join(",",generic.Rewards.OrderBy(r=>r.QuestId).Select(r=>r.ReceiptId));
 if(previousRoot is not null)Check(root.AggregateSha256==previousRoot&&root.StoreRevision==previousRevision&&root.CharacterId==previousCharacter&&receipts==previousReceipts,"second independent open leaves root/revision/character/receipt identities unchanged");
 previousRoot=root.AggregateSha256;previousRevision=root.StoreRevision;previousCharacter=root.CharacterId;previousReceipts=receipts;
}
Console.WriteLine($"PASS TOTAL {checks} ACTUAL_NORMAL_KILL_COLD_RECOVERY; existing TCP fixture, real Store APIs, no Host startup/Main or crash-injection claim");
