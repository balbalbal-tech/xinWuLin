using System.Collections.Immutable;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;
using Q=XinWuLin.NewQuest1201;
using P=XinWuLin.NewQuest1201.Persistence;
if(args.Length!=4)throw new Exception("repo E1full E2full E5full");
var config=Path.Combine(args[0],"config/new-configured-world");var npcFile=Path.Combine(config,"npc-readonly-source.v1.json.gz");
var verified=NewDefaultGenericQuestStartup.LoadGuide1206(config,npcFile);var deployment=verified.GuideBinding!.Deployment;
var observation=new NewNpcQuest1207Observation(deployment);var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),semanticIdentity:true);
var publisher=population.AllEntities.Single(e=>e.EntityId==100013154);var verifier=population.AllEntities.Single(e=>e.EntityId==100013422);
var json=new JsonSerializerOptions{PropertyNameCaseInsensitive=true};var checks=new List<string>();
void Check(bool value,string name){if(!value)throw new Exception(name);checks.Add(name);}
CombatQuestSnapshot Load(string path,long expected)
{
 var commits=Directory.GetFiles(path,"commit-*.json",SearchOption.AllDirectories).Order(StringComparer.Ordinal).ToArray();var file=commits.Last();using var c=JsonDocument.Parse(File.ReadAllBytes(file));var doc=c.RootElement;
 Check(doc.GetProperty("sequence").GetInt64()==expected,"full fixture terminal "+expected);
 var bytes=File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(file)!,doc.GetProperty("aggregateFile").GetString()!));Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==doc.GetProperty("aggregateSha256").GetString(),"actual root hash "+expected);
 using var parsed=JsonDocument.Parse(bytes);var r=parsed.RootElement;
 var policy=Q.PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));
 var quest=Q.QuestModel.Restore(policy,Encoding.UTF8.GetBytes(r.GetProperty("questSnapshot").GetRawText()),doc.GetProperty("questCheckpointSha256").GetString()!);
 return new(r.GetProperty("storeRevision").GetInt64(),doc.GetProperty("aggregateSha256").GetString()!,r.GetProperty("characterId").GetString()!,r.GetProperty("name").GetString()!,r.GetProperty("position").Deserialize<P.QuestWorldPosition>(json)!,r.GetProperty("inventory").Deserialize<ImmutableSortedDictionary<string,int>>(json)!,quest,doc.GetProperty("inventorySha256").GetString()!,null,r.GetProperty("killQuest").Deserialize<KillQuestProgress>(json)!,r.GetProperty("guideQuest").Deserialize<GuideQuestProgress>(json)!,ImmutableSortedDictionary<uint,XinWuLin.All31Combat.CombatMutation>.Empty,r.GetProperty("connectionGeneration").GetInt64())
 {GenericRoot=r.GetProperty("genericRoot").Deserialize<GenericRootProgress>(json),LevelProgress=r.GetProperty("levelProgress").Deserialize<LevelProgress>(json)!};
}
var originalActive=Load(args[1],74);var originalComplete=Load(args[2],79);var originalSpent=Load(args[3],155);
CombatQuestSnapshot Change(CombatQuestSnapshot original,Func<G.Aggregate,G.Aggregate> change)=>original with{GenericRoot=original.GenericRoot! with{Transaction=original.GenericRoot!.Transaction with{After=change(original.GenericRoot.Transaction.After)}}};
CombatQuestSnapshot Quest(CombatQuestSnapshot original,Func<G.QuestState,G.QuestState> change)=>Change(original,a=>a with{Quests=a.Quests.Select(q=>q.QuestId==1207?change(q):q).ToImmutableArray()});
void Expect(string name,CombatQuestSnapshot s,string expected,NewConfiguredEntity? e=null,string role="publisher",NewNpcQuest1207Observation? reader=null)
{
 var row=(reader??observation).Observe(role,s,e??publisher);Check(row.Category==expected&&!row.ExecutionEnabled&&NewNpcQuestStatusProtocol.ValidRow(row),name);
}

var definition=deployment.Get(1207);
Check(definition.Primitive=="Talk"&&definition.TargetCount==1&&definition.Experience==70,"verified actual1207 Talk1 reward70 definition");
Check(definition.CareerMask==8&&deployment.Get(1204).CareerMask==4,"1207 career3 source mask differs from1204 career2");
Check(definition.SourceSha256!=deployment.Get(1204).SourceSha256,"same70 reward does not imply same quest source");
// In-memory copies only: no fabricated runtime fixture and no store write.
var active=Change(originalActive,a=>a with{World=a.World with{Career=3},Quests=a.Quests.Select(q=>q.QuestId==1204?q with{QuestId=1207,SourceSha256=definition.SourceSha256,InstanceId=new string('b',32)}:q).ToImmutableArray()});
var ready=Quest(active,q=>q with{Phase=G.QuestPhase.Ready,Progress=1});
var complete=Change(Quest(ready,q=>q with{Phase=G.QuestPhase.Completed}),a=>{
 var q=a.Quests.Single(x=>x.QuestId==1207);string receipt=G.Policy.Hash(new{Domain="NEW-generic-quest-reward",a.CharacterId,definition.Id,q.InstanceId,definition.SourceSha256,definition.Experience,Deployment=a.DeploymentSha256});
 return a with{Rewards=a.Rewards.Add(new G.RewardReceipt(1207,q.InstanceId,definition.SourceSha256,definition.Experience,receipt))};});
var spent=complete with{LevelProgress=originalSpent.LevelProgress};
string beforeInputs=G.Policy.Hash(new[]{active,ready,complete,spent});
foreach(var pair in new[]{(active,"Accepted"),(ready,"AwaitingSubmit"),(complete,"Completed"),(spent,"Completed")}){
 Expect("synthetic1207 publisher "+pair.Item2,pair.Item1,pair.Item2);Expect("synthetic1207 verifier "+pair.Item2,pair.Item1,pair.Item2,verifier,"verifier");}
Expect("realE1missing1207 UNKNOWN",originalActive,"UnsupportedOrUnknown");Expect("realE2missing1207 UNKNOWN",originalComplete,"UnsupportedOrUnknown");Expect("realE5missing1207 UNKNOWN",originalSpent,"UnsupportedOrUnknown");
var moreXp=Change(complete,a=>a with{Rewards=a.Rewards.Add(originalComplete.GenericRoot!.Transaction.After.Rewards.Single())});
Expect("unrelated1204 reward does not invalidate1207 completion",moreXp,"Completed");

Expect("missing partition",active with{GenericRoot=null},"UnsupportedOrUnknown");Expect("wrong root character",active with{CharacterId="unit-other"},"UnsupportedOrUnknown");
Expect("wrong deployment",Change(active,a=>a with{DeploymentSha256=new string('0',64)}),"UnsupportedOrUnknown");Expect("wrong after character",Change(active,a=>a with{CharacterId="unit-other"}),"UnsupportedOrUnknown");Expect("wrong world character",Change(active,a=>a with{World=a.World with{CharacterId="unit-other"}}),"UnsupportedOrUnknown");
Expect("missing quest",Change(active,a=>a with{Quests=a.Quests.Where(q=>q.QuestId!=1207).ToImmutableArray()}),"UnsupportedOrUnknown");
Expect("duplicate quest",Change(active,a=>a with{Quests=a.Quests.Add(a.Quests.Single(q=>q.QuestId==1207))}),"UnsupportedOrUnknown");
Expect("wrong source",Quest(active,q=>q with{SourceSha256=new string('0',64)}),"UnsupportedOrUnknown");Expect("bad instance",Quest(active,q=>q with{InstanceId=""}),"UnsupportedOrUnknown");Expect("negative death floor",Quest(active,q=>q with{AcceptedDeathFloor=-1}),"UnsupportedOrUnknown");
foreach(var phase in new[]{G.QuestPhase.Active,G.QuestPhase.Ready,G.QuestPhase.Completed,(G.QuestPhase)99})Expect("invalid phase/progress "+phase,Quest(active,q=>q with{Phase=phase,Progress=5}),"UnsupportedOrUnknown");
Expect("completed missing reward",Quest(active,q=>q with{Phase=G.QuestPhase.Completed,Progress=1}),"UnsupportedOrUnknown");
Expect("active with reward",Quest(complete,q=>q with{Phase=G.QuestPhase.Active,Progress=0}),"UnsupportedOrUnknown");Expect("ready with reward",Quest(complete,q=>q with{Phase=G.QuestPhase.Ready}),"UnsupportedOrUnknown");
foreach(var field in new[]{"quest","instance","source","experience","receipt"})Expect("bad reward "+field,Change(complete,a=>a with{Rewards=a.Rewards.Select(r=>r.QuestId!=1207?r:field switch{"quest"=>r with{QuestId=1205},"instance"=>r with{InstanceId=new string('a',32)},"source"=>r with{SourceSha256=new string('0',64)},"experience"=>r with{Experience=r.Experience+1},_=>r with{ReceiptId=new string('0',64)}}).ToImmutableArray()}),"UnsupportedOrUnknown");
Expect("duplicate reward",Change(complete,a=>a with{Rewards=a.Rewards.Add(a.Rewards.Single(r=>r.QuestId==1207))}),"UnsupportedOrUnknown");
Expect("wrong NPC role",complete,"UnsupportedOrUnknown",verifier);Expect("wrong NPC source",complete,"UnsupportedOrUnknown",publisher with{SourceRecordSha256=new string('0',64)});Expect("wrong NPC map",complete,"UnsupportedOrUnknown",publisher with{ClientMapId=25});Expect("wrong NPC spawn",complete,"UnsupportedOrUnknown",publisher with{SourceId=1});Expect("wrong NPC proto",complete,"UnsupportedOrUnknown",publisher with{PrototypeId=1});Expect("wrong NPC entity",complete,"UnsupportedOrUnknown",publisher with{EntityId=1});
var four=NewDefaultGenericQuestStartup.Load(config,npcFile).Binding.Deployment;Expect("different validated default deployment unknown",complete,"UnsupportedOrUnknown",reader:new(four));
Expect("same70 receipt belongs1204 not1207",Change(complete,a=>a with{Rewards=originalComplete.GenericRoot!.Transaction.After.Rewards}),"UnsupportedOrUnknown");
var unsupportedRole=observation.Observe("service",active,publisher);Check(unsupportedRole.Category=="UnsupportedOrUnknown"&&!unsupportedRole.ExecutionEnabled&&!NewNpcQuestStatusProtocol.ValidRow(unsupportedRole),"unsupported role stays unknown and cannot be admitted as a valid quest wire row");
Expect("default quests",Change(active,a=>a with{Quests=default}),"UnsupportedOrUnknown");
Expect("default rewards",Change(active,a=>a with{Rewards=default}),"UnsupportedOrUnknown");
Expect("oversized quest array",Change(active,a=>a with{Quests=Enumerable.Repeat(a.Quests.Single(),257).ToImmutableArray()}),"UnsupportedOrUnknown");
Expect("oversized reward array",Change(complete,a=>a with{Rewards=Enumerable.Repeat(a.Rewards.Single(),257).ToImmutableArray()}),"UnsupportedOrUnknown");
Expect("null quest entry",Change(active,a=>a with{Quests=a.Quests.Add(null!)}),"UnsupportedOrUnknown");
Expect("null reward entry",Change(active,a=>a with{Rewards=a.Rewards.Add(null!)}),"UnsupportedOrUnknown");
Expect("same instance different quest",Change(active,a=>a with{Quests=a.Quests.Add(a.Quests.Single() with{QuestId=1208})}),"UnsupportedOrUnknown");
// Existing1204 helper remains byte-identical; check its real-root projection too.
var old1204Type=typeof(NewConfiguredWorldHost).Assembly.GetType("Jianxia2.BusinessHost.ConfiguredWorld.NewNpcQuest1204Observation")!;
var old1204=Activator.CreateInstance(old1204Type,BindingFlags.Instance|BindingFlags.NonPublic,null,new object[]{deployment},null)!;
var old1204Observe=old1204Type.GetMethod("Observe",BindingFlags.Instance|BindingFlags.NonPublic)!;
var current1204=new NewNpcQuest1204Observation(deployment);
foreach(var s in new[]{originalActive,originalComplete,originalSpent}){
 var old=(NewNpcQuestStatusRow)old1204Observe.Invoke(old1204,new object[]{"publisher",s,publisher})!;
 Check(old==current1204.Observe("publisher",s,publisher),"actual1204 projection unchanged "+s.StoreRevision);
}
var originalObserve=typeof(NewConfiguredWorldHost).Assembly.GetType("Jianxia2.BusinessHost.ConfiguredWorld.NewNpcQuestStatusSession")!.GetMethod("Observe")!;
foreach(var s in new[]{originalActive,originalComplete,originalSpent})foreach(uint id in new uint[]{1201,1202,1203,1204,1205,1206,1207,1208})foreach(var role in new[]{"publisher","verifier"}){
 var old=(NewNpcQuestStatusRow)originalObserve.Invoke(null,new object[]{id,role,s})!;var now=NewNpcQuestStatusSession.Observe(id,role,s);Check(old==now,"unchanged legacy observation "+id+" "+role+" "+s.StoreRevision);
}
Check(beforeInputs==G.Policy.Hash(new[]{active,ready,complete,spent}),"projection input objects unchanged after all reads");
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,count=checks.Count,checks,classification="actual full1204 roots are baseline/regression only; all1207 Active/Ready/Completed positive and negative cases are synthetic in-memory units, not gameplay history; no Host/Client runtime claim, no store opened or mutated"},new JsonSerializerOptions{WriteIndented=true}));
