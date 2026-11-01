using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;
using Q=XinWuLin.NewQuest1201;
using P=XinWuLin.NewQuest1201.Persistence;
if(args.Length!=2)throw new Exception("repo complete-schema14-empty-terminal");
var config=Path.Combine(args[0],"config/new-configured-world");
var deployment=NewDefaultGenericQuestStartup.LoadGuide1206(config,Path.Combine(config,"npc-readonly-source.v1.json.gz")).GuideBinding!.Deployment;
var json=new JsonSerializerOptions{PropertyNameCaseInsensitive=true};int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;}
void Reject(Action action,string label){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception("not rejected: "+label);}
CombatQuestSnapshot Load(string path,long expected)
{
 var commits=Directory.GetFiles(path,"commit-*.json",SearchOption.AllDirectories).Order(StringComparer.Ordinal).ToArray();var file=commits.Last();using var c=JsonDocument.Parse(File.ReadAllBytes(file));var doc=c.RootElement;
 Check(doc.GetProperty("sequence").GetInt64()==expected,"full fixture terminal "+expected);
 var bytes=File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(file)!,doc.GetProperty("aggregateFile").GetString()!));Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==doc.GetProperty("aggregateSha256").GetString(),"actual root hash "+expected);
 using var parsed=JsonDocument.Parse(bytes);var r=parsed.RootElement;
 var policy=Q.PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));
 var quest=Q.QuestModel.Restore(policy,Encoding.UTF8.GetBytes(r.GetProperty("questSnapshot").GetRawText()),doc.GetProperty("questCheckpointSha256").GetString()!);
 return new(r.GetProperty("storeRevision").GetInt64(),doc.GetProperty("aggregateSha256").GetString()!,r.GetProperty("characterId").GetString()!,r.GetProperty("name").GetString()!,r.GetProperty("position").Deserialize<P.QuestWorldPosition>(json)!,r.GetProperty("inventory").Deserialize<ImmutableSortedDictionary<string,int>>(json)!,quest,doc.GetProperty("inventorySha256").GetString()!,null,r.GetProperty("killQuest").Deserialize<KillQuestProgress>(json)!,r.GetProperty("guideQuest").Deserialize<GuideQuestProgress>(json)!,ImmutableSortedDictionary<uint,XinWuLin.All31Combat.CombatMutation>.Empty,r.GetProperty("connectionGeneration").GetInt64())
 {GenericRoot=r.GetProperty("genericRoot").Deserialize<GenericRootProgress>(json),LevelProgress=r.GetProperty("levelProgress").Deserialize<LevelProgress>(json)!,PlayerLife=r.GetProperty("playerLife").Deserialize<OrdinaryPlayerLife>(json)!};
}
var empty=Load(args[1],27);var unchanged=G.Policy.Hash(empty);
CombatQuestSnapshot Change(CombatQuestSnapshot s,Func<G.Aggregate,G.Aggregate> f)=>s with{GenericRoot=s.GenericRoot! with{Transaction=s.GenericRoot!.Transaction with{After=f(s.GenericRoot.Transaction.After)}}};
Check(NewRecordedQuestLogProjection.Read(empty,deployment).Length==0,"actual initialized empty returns zero, no Available");
Reject(()=>NewRecordedQuestLogProjection.Read(empty with{GenericRoot=null},deployment),"missing partition not fabricated empty");
foreach(var invalid in new Func<G.Aggregate,G.Aggregate>[] {a=>a with{Quests=default},a=>a with{Rewards=default},a=>a with{Deaths=default},a=>a with{GuideVisits=default},a=>a with{DeploymentSha256=new string('0',64)},a=>a with{CharacterId="synthetic-other"}})
 Reject(()=>NewRecordedQuestLogProjection.Read(Change(empty,invalid),deployment),"invalid root batch");
CombatQuestSnapshot Phase(uint id,G.QuestPhase phase)
{
 var d=deployment.Get(id);var q=new G.QuestState(id,d.SourceSha256,phase,phase==G.QuestPhase.Active?0:d.TargetCount,new string((char)('a'+id-1204),32),0);
 return Change(empty,a=>{
  a=a with{Quests=ImmutableArray.Create(q)};
  if(id==1206&&phase!=G.QuestPhase.Active){var t=d.Guide!;var v=new G.GuideVisitCompletion(id,q.InstanceId,d.SourceSha256,t,new G.GuideRootObservation(a.World with{MapId=t.MapId,Epoch=1,PoseRevision=1},1,new string('a',64),t.X,t.Y,t.Z),"");v=v with{ReceiptId=G.Policy.Hash(new{Domain="NEW-guide-root-visit-v3-20261029",Deployment=a.DeploymentSha256,Completion=v})};a=a with{GuideVisits=ImmutableArray.Create(v)};}
  if(phase==G.QuestPhase.Completed){string receipt=G.Policy.Hash(new{Domain="NEW-generic-quest-reward",a.CharacterId,d.Id,q.InstanceId,d.SourceSha256,d.Experience,Deployment=a.DeploymentSha256});a=a with{Rewards=ImmutableArray.Create(new G.RewardReceipt(id,q.InstanceId,d.SourceSha256,d.Experience,receipt))};}return a;
 });
}
foreach(uint id in deployment.QuestIds)
{
 foreach(var phase in new[]{G.QuestPhase.Active,G.QuestPhase.Ready,G.QuestPhase.Completed})
 {
  var s=Phase(id,phase);var row=NewRecordedQuestLogProjection.Read(s,deployment).Single();string expected=phase switch{G.QuestPhase.Active=>"Accepted",G.QuestPhase.Ready=>"AwaitingSubmit",_=>"Completed"};
  Check(row.QuestId==id&&row.Category==expected&&!row.ExecutionEnabled&&row.RewardReceiptVerified==(phase==G.QuestPhase.Completed),"synthetic projection "+id+phase);
 }
 var active=Phase(id,G.QuestPhase.Active);var completed=Phase(id,G.QuestPhase.Completed);
 foreach(var bad in new Func<G.Aggregate,G.Aggregate>[] {
  a=>a with{Quests=a.Quests.Add(a.Quests[0])},
  a=>a with{Quests=ImmutableArray.Create(a.Quests[0] with{SourceSha256=new string('0',64)})},
  a=>a with{Quests=ImmutableArray.Create(a.Quests[0] with{InstanceId="bad"})},
  a=>a with{Quests=ImmutableArray.Create(a.Quests[0] with{Progress=99})},
  a=>a with{Quests=ImmutableArray.Create(a.Quests[0] with{AcceptedDeathFloor=-1})}})
  Reject(()=>NewRecordedQuestLogProjection.Read(Change(active,bad),deployment),"bad quest batch "+id);
 foreach(var bad in new Func<G.Aggregate,G.Aggregate>[] {
  a=>a with{Rewards=ImmutableArray<G.RewardReceipt>.Empty},a=>a with{Rewards=a.Rewards.Add(a.Rewards[0])},
  a=>a with{Rewards=ImmutableArray.Create(a.Rewards[0] with{ReceiptId=new string('0',64)})},
  a=>a with{Rewards=ImmutableArray.Create(a.Rewards[0] with{InstanceId=new string('f',32)})},
  a=>a with{Rewards=ImmutableArray.Create(a.Rewards[0] with{QuestId=1209})}})
  Reject(()=>NewRecordedQuestLogProjection.Read(Change(completed,bad),deployment),"wrong receipt batch "+id);
}
var talk=Phase(1204,G.QuestPhase.Completed);
// Total/spent XP is not the completion predicate. Level partition is outside this pure projection.
Check(NewRecordedQuestLogProjection.Read(talk with{LevelProgress=new LevelProgress(2,ImmutableArray.Create(new LevelUpgradeReceipt("synthetic-operation",talk.CharacterId,1,2,70,70,0,1,new string('a',64),new string('a',64),new string('a',64),"synthetic-unpersisted",new GuideWorldFence(talk.Position,talk.ConnectionGeneration,true),new string('a',64))))},deployment).Single().Category=="Completed","spent experience preserves completed");
Reject(()=>NewRecordedQuestLogProjection.Read(Change(Phase(1204,G.QuestPhase.Active),a=>a with{Quests=ImmutableArray.Create(a.Quests[0] with{QuestId=1209})}),deployment),"unsupported record rejects batch");
Reject(()=>NewRecordedQuestLogProjection.Read(Change(empty,a=>a with{Rewards=talk.GenericRoot!.Transaction.After.Rewards}),deployment),"orphan reward not empty");
var guide=Phase(1206,G.QuestPhase.Ready);Reject(()=>NewRecordedQuestLogProjection.Read(Change(guide,a=>a with{GuideVisits=ImmutableArray<G.GuideVisitCompletion>.Empty}),deployment),"missing guide fact");
Reject(()=>NewRecordedQuestLogProjection.Read(Change(guide,a=>a with{GuideVisits=ImmutableArray.Create(a.GuideVisits[0] with{ReceiptId=new string('0',64)})}),deployment),"wrong guide receipt");
Check(NewRecordedQuestLogProjection.Read(guide,deployment).Single().Category=="AwaitingSubmit","historical guide epoch not current owner eligibility");
foreach(uint id in new uint[]{1204,1205})
 Reject(()=>NewRecordedQuestLogProjection.Read(Change(Phase(id,G.QuestPhase.Active),a=>a with{GuideVisits=ImmutableArray.Create(guide.GenericRoot!.Transaction.After.GuideVisits[0] with{QuestId=id,InstanceId=a.Quests[0].InstanceId})}),deployment),"non-guide quest visit rejects whole batch");

// Cross-check original NPC wrappers: same stored facts, actual source identity, unchanged old protocol shape.
var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),semanticIdentity:true);
foreach(uint id in deployment.QuestIds)
 foreach(var phase in new[]{G.QuestPhase.Active,G.QuestPhase.Ready,G.QuestPhase.Completed})
 {
  var s=Phase(id,phase);var identity=deployment.Get(id).Publishers[0];var npc=population.AllEntities.Single(e=>e.EntityId==identity.EntityId);
  var row=id switch{1204=>new NewNpcQuest1204Observation(deployment).Observe("publisher",s,npc),1207=>new NewNpcQuest1207Observation(deployment).Observe("publisher",s,npc),1206=>new NewNpcQuest1206Observation(deployment).Observe("publisher",s,npc),_=>new NewNpcQuestKillObservation(deployment).Observe(id,"publisher",s,npc)};
  Check(row.Category==NewRecordedQuestLogProjection.Read(s,deployment).Single().Category&&!row.ExecutionEnabled,"unchanged NPC observer "+id+phase);
 }
var owner=new NewRecordedQuestLogOwner("synthetic-character",1,3,1,1,1);var request=new NewRecordedQuestLogRequest(1,NewRecordedQuestLogProtocol.Mode,1,1,owner);
Check(NewRecordedQuestLogProtocol.DecodeRequest(NewRecordedQuestLogProtocol.EncodeRequest(request))==request,"request roundtrip");
foreach(var invalid in new[]{request with{RequestId=0},request with{ViewGeneration=0},request with{Owner=owner with{LifeSequence=0}},request with{Mode="old-mode"}})Reject(()=>NewRecordedQuestLogProtocol.EncodeRequest(invalid),"invalid request");
var reply=new NewRecordedQuestLogReply(1,NewRecordedQuestLogProtocol.Mode,1,1,true,"observed-recorded-quests",new(owner,27,new string('a',64),deployment.Sha256),NewRecordedQuestLogProjection.Read(talk,deployment));
Check(NewRecordedQuestLogProtocol.DecodeReply(NewRecordedQuestLogProtocol.EncodeReply(reply)).Rows.Single()==reply.Rows.Single(),"reply roundtrip");
Reject(()=>NewRecordedQuestLogProtocol.EncodeReply(reply with{ExecutionEnabled=true}),"execution forbidden");
Reject(()=>NewRecordedQuestLogProtocol.EncodeReply(reply with{Rows=[reply.Rows[0],reply.Rows[0]]}),"duplicate output rows");
Reject(()=>NewRecordedQuestLogProtocol.DecodeRequest(Encoding.UTF8.GetBytes("{\"version\":1,\"version\":1}")),"duplicate wire field");
Reject(()=>NewRecordedQuestLogProtocol.DecodeRequest(new byte[4097]),"wire budget");
Check(!NewRecordedQuestLogProtocol.SameEntry(owner,owner with{LifeSequence=2}),"life is owner fence");
Check(G.Policy.Hash(empty)==unchanged,"input immutable, no root writes");
Console.WriteLine("PASS recorded quest log pure checks="+checks+"; synthetic phase copies only, actual schema14 empty read, no Store/Host mutation");
