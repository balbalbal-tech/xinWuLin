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
var observation=new NewNpcQuestKillObservation(deployment);var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),semanticIdentity:true);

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
var realActive=Load(args[1],74);var realComplete=Load(args[2],79);var realSpent=Load(args[3],155);
CombatQuestSnapshot Change(CombatQuestSnapshot s,Func<G.Aggregate,G.Aggregate> f)=>s with{GenericRoot=s.GenericRoot! with{Transaction=s.GenericRoot.Transaction with{After=f(s.GenericRoot.Transaction.After)}}};
foreach(uint id in new uint[]{1205,1208}){
 var d=deployment.Get(id);uint other=id==1205?1208u:1205u;
 var npc=population.AllEntities.Single(e=>e.EntityId==d.Publishers.Single().EntityId);
 Check(d.Primitive=="Kill"&&d.TargetCount==3&&d.Experience==200&&d.CareerMask==(id==1205?4:8),"verified source definition "+id);
 void Expect(string label,CombatQuestSnapshot s,string category,NewConfiguredEntity? entity=null,string role="publisher"){
  // Fingerprint raw immutable fields only, never Aggregate.TotalEarned or snapshot
  // derived getters. Default/null sentinels are represented only in this diagnostic
  // fingerprint; the original malformed input is passed unchanged to Observe.
  string Fingerprint(CombatQuestSnapshot v){var a=v.GenericRoot?.Transaction.After;return G.Policy.Hash(new{v.CharacterId,v.StoreRevision,v.AggregateSha256,After=a is null?null:new{a.CharacterId,a.DeploymentSha256,a.Revision,a.World,questsDefault=a.Quests.IsDefault,Quests=a.Quests.IsDefault?null:a.Quests.ToArray(),rewardsDefault=a.Rewards.IsDefault,Rewards=a.Rewards.IsDefault?null:a.Rewards.ToArray()}});}
  var rootBefore=s.GenericRoot;string before=Fingerprint(s);
  var r=observation.Observe(id,role,s,entity??npc);
  bool unchanged=ReferenceEquals(rootBefore,s.GenericRoot)&&before==Fingerprint(s);
  Check(r.QuestId==id&&r.Category==category&&!r.ExecutionEnabled&&NewNpcQuestStatusProtocol.ValidRow(r)&&unchanged,id+" "+label);
 }
 CombatQuestSnapshot State(G.QuestPhase phase,int progress,bool reward=false)=>Change(realActive,a=>{
  var q=new G.QuestState(id,d.SourceSha256,phase,progress,new string(id==1205?'b':'c',32),0);
  string receipt=G.Policy.Hash(new{Domain="NEW-generic-quest-reward",a.CharacterId,d.Id,q.InstanceId,d.SourceSha256,d.Experience,Deployment=a.DeploymentSha256});
  return a with{World=a.World with{Career=id==1205?2:3},Quests=ImmutableArray.Create(q),Rewards=reward?ImmutableArray.Create(new G.RewardReceipt(id,q.InstanceId,d.SourceSha256,d.Experience,receipt)):ImmutableArray<G.RewardReceipt>.Empty};
 });
 // Synthetic projection-only data. These are NOT histories validated by RootRecovery;
 // no fake deaths are introduced and no assertion claims actual kill gameplay.
 foreach(int n in new[]{0,1,2})foreach(string role in new[]{"publisher","verifier"})Expect("synthetic Active"+n+role,State(G.QuestPhase.Active,n),"Accepted",role:role);
 var ready=State(G.QuestPhase.Ready,3);var complete=State(G.QuestPhase.Completed,3,true);
 foreach(string role in new[]{"publisher","verifier"}){Expect("synthetic Ready "+role,ready,"AwaitingSubmit",role:role);Expect("synthetic Completed "+role,complete,"Completed",role:role);}
 foreach(var s in new[]{realActive,realComplete,realSpent})Expect("actual old full root missing kill quest",s,"UnsupportedOrUnknown");
 foreach(var p in new[]{G.QuestPhase.Active,G.QuestPhase.Ready,G.QuestPhase.Completed,(G.QuestPhase)99})foreach(int n in new[]{-1,0,1,2,3,4}){
  bool valid=p==G.QuestPhase.Active?n>=0&&n<3:(p is G.QuestPhase.Ready or G.QuestPhase.Completed)&&n==3;
  Expect("phase/progress "+p+"/"+n,State(p,n,p==G.QuestPhase.Completed),valid?(p==G.QuestPhase.Active?"Accepted":p==G.QuestPhase.Ready?"AwaitingSubmit":"Completed"):"UnsupportedOrUnknown");
 }
 Expect("missing partition",complete with{GenericRoot=null},"UnsupportedOrUnknown");Expect("wrong owner",complete with{CharacterId="unit-other"},"UnsupportedOrUnknown");
 Expect("wrong deployment",Change(complete,a=>a with{DeploymentSha256=new string('0',64)}),"UnsupportedOrUnknown");Expect("wrong world owner",Change(complete,a=>a with{World=a.World with{CharacterId="unit-other"}}),"UnsupportedOrUnknown");
 Expect("wrong NPC source",complete,"UnsupportedOrUnknown",npc with{SourceRecordSha256=new string('0',64)});Expect("other quest NPC",complete,"UnsupportedOrUnknown",population.AllEntities.Single(e=>e.EntityId==deployment.Get(other).Publishers.Single().EntityId));
 Expect("wrong map",complete,"UnsupportedOrUnknown",npc with{ClientMapId=25});Expect("wrong spawn",complete,"UnsupportedOrUnknown",npc with{SourceId=1});Expect("wrong proto",complete,"UnsupportedOrUnknown",npc with{PrototypeId=1});Expect("wrong entity",complete,"UnsupportedOrUnknown",npc with{EntityId=1});
 foreach(string f in new[]{"source","instance","floor"})Expect("quest "+f,Change(complete,a=>a with{Quests=a.Quests.Select(q=>f=="source"?q with{SourceSha256=new string('0',64)}:f=="instance"?q with{InstanceId=""}:q with{AcceptedDeathFloor=-1}).ToImmutableArray()}),"UnsupportedOrUnknown");
 foreach(string f in new[]{"quest","instance","source","experience","receipt"})Expect("receipt "+f,Change(complete,a=>a with{Rewards=a.Rewards.Select(r=>f switch{"quest"=>r with{QuestId=other},"instance"=>r with{InstanceId=new string('a',32)},"source"=>r with{SourceSha256=new string('0',64)},"experience"=>r with{Experience=201},_=>r with{ReceiptId=new string('0',64)}}).ToImmutableArray()}),"UnsupportedOrUnknown");
 Expect("completed missing receipt",Change(complete,a=>a with{Rewards=ImmutableArray<G.RewardReceipt>.Empty}),"UnsupportedOrUnknown");
 foreach(var phase in new[]{G.QuestPhase.Active,G.QuestPhase.Ready})Expect("premature receipt "+phase,Change(complete,a=>a with{Quests=a.Quests.Select(q=>q with{Phase=phase,Progress=phase==G.QuestPhase.Active?1:3}).ToImmutableArray()}),"UnsupportedOrUnknown");
 Expect("duplicate quest",Change(complete,a=>a with{Quests=a.Quests.Add(a.Quests.Single())}),"UnsupportedOrUnknown");Expect("duplicate receipt",Change(complete,a=>a with{Rewards=a.Rewards.Add(a.Rewards.Single())}),"UnsupportedOrUnknown");
 Expect("default quests",Change(complete,a=>a with{Quests=default}),"UnsupportedOrUnknown");Expect("default rewards",Change(complete,a=>a with{Rewards=default}),"UnsupportedOrUnknown");
 Expect("null quest",Change(complete,a=>a with{Quests=a.Quests.Add(null!)}),"UnsupportedOrUnknown");Expect("null reward",Change(complete,a=>a with{Rewards=a.Rewards.Add(null!)}),"UnsupportedOrUnknown");
 Expect("duplicate instance other quest",Change(complete,a=>a with{Quests=a.Quests.Add(a.Quests.Single() with{QuestId=other})}),"UnsupportedOrUnknown");
 Expect("unrelated70 does not invalidate200 receipt",Change(complete,a=>a with{Rewards=a.Rewards.Add(realComplete.GenericRoot!.Transaction.After.Rewards.Single())}),"Completed");
 Expect("spent balance not reward proof",complete with{LevelProgress=realSpent.LevelProgress},"Completed");
 foreach(uint unsupported in new uint[]{0,1204,1206,1207,9999})Check(observation.Observe(unsupported,"publisher",complete,npc).Category=="UnsupportedOrUnknown","explicit kill IDs only "+unsupported);
}
var originalObserve=typeof(NewConfiguredWorldHost).Assembly.GetType("Jianxia2.BusinessHost.ConfiguredWorld.NewNpcQuestStatusSession")!.GetMethod("Observe")!;
foreach(var s in new[]{realActive,realComplete,realSpent})foreach(uint id in new uint[]{1201,1202,1203,1204,1205,1206,1207,1208})foreach(string role in new[]{"publisher","verifier"})Check((NewNpcQuestStatusRow)originalObserve.Invoke(null,new object[]{id,role,s})! == NewNpcQuestStatusSession.Observe(id,role,s),"unchanged legacy fallback "+id+role+s.StoreRevision);
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,count=checks.Count,checks,classification="actual full1204 roots baseline only; all1205/1208 positive and negative states synthetic projection units, NOT validated kill history or actual gameplay; trusts Host immutable recovered snapshot, never opens store or reads death history"},new JsonSerializerOptions{WriteIndented=true}));
