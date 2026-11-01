using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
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
var npcSource=NewConfiguredNpcSourceCatalog.Load(npcFile);
var talk=new NewNpcQuest1207Observation(deployment);var guide=new NewNpcQuest1206Observation(deployment);
int cases=0;
foreach(uint id in new uint[]{1205,1206,1207,1208}){
 var d=deployment.Get(id);
 foreach(var phase in new[]{G.QuestPhase.Active,G.QuestPhase.Ready,G.QuestPhase.Completed}){
  var counts=phase==G.QuestPhase.Active?Enumerable.Range(0,d.TargetCount):new[]{d.TargetCount};
  foreach(int progress in counts){
   var synthetic=Change(realActive,a=>{
    var q=new G.QuestState(id,d.SourceSha256,phase,progress,new string('b',32),0);
    string receipt=G.Policy.Hash(new{Domain="NEW-generic-quest-reward",a.CharacterId,d.Id,q.InstanceId,d.SourceSha256,d.Experience,Deployment=a.DeploymentSha256});
    var visits=ImmutableArray<G.GuideVisitCompletion>.Empty;
    if(id==1206&&phase!=G.QuestPhase.Active){var t=d.Guide!;var v=new G.GuideVisitCompletion(id,q.InstanceId,d.SourceSha256,t,new G.GuideRootObservation(a.World,73,new string('a',64),t.X,t.Y,t.Z),"");v=v with{ReceiptId=G.Policy.Hash(new{Domain="NEW-guide-root-visit-v3-20261029",Deployment=a.DeploymentSha256,Completion=v})};visits=ImmutableArray.Create(v);}
    return a with{GuideVisits=visits,World=a.World with{Career=id is 1205 or 1206?2:3},Quests=ImmutableArray.Create(q),Rewards=phase==G.QuestPhase.Completed?ImmutableArray.Create(new G.RewardReceipt(id,q.InstanceId,d.SourceSha256,d.Experience,receipt)):ImmutableArray<G.RewardReceipt>.Empty};
   });
   foreach(var identity in d.Publishers.Concat(d.Verifiers).Distinct()){
    var npc=population.AllEntities.Single(e=>e.EntityId==identity.EntityId);var page=npcSource.Page(npc.EntityId,"",0);
    var menu=new NewConfiguredNpcReadResult(1,npcSource.IdentitySha256,1,4,72,1,npc.EntityId,npc.SourceId,npc.PrototypeId,1,"unit-only-menu-token",30,"NPC",npc.SourceRecordSha256,page.Kind,"",page.Title,page.Lines,page.Choices,0,page.Pages);
    var client=new NewNpcQuestStatusClientState();client.Join(true,NewNpcQuestStatusProtocol.Profile);var request=client.Begin(7,menu)!;
    var rows=new List<NewNpcQuestStatusRow>();bool service=false;
    for(int i=0;i<page.Pages;i++)foreach(var choice in npcSource.Page(npc.EntityId,"",i).Choices){
     if(choice.Kind=="Function"){service=true;continue;}var fields=choice.Key.Split(':');uint qid=uint.Parse(fields[1]);
     rows.Add(qid==id?(id==1207?talk.Observe(fields[2],synthetic,npc):id==1206?guide.Observe(fields[2],synthetic,npc):observation.Observe(id,fields[2],synthetic,npc)):NewNpcQuestStatusSession.Observe(qid,fields[2],synthetic));
    }
    if(service)rows.Add(new(0,"service","ServiceReadOnly","仅原来源服务资料"));
    var originals=rows.Where(x=>x.QuestId==id).ToArray();Check(originals.Length>=1&&originals.All(x=>x.Category==(phase==G.QuestPhase.Active?"Accepted":phase==G.QuestPhase.Ready?"AwaitingSubmit":"Completed")),"actual helper row category "+id+phase+progress);
    var reply=new NewNpcQuestStatusReply(1,NewNpcQuestStatusProtocol.Profile,request.RequestId,7,true,"observed-stored-phase-only",9,1,4,72,74,new string('a',64),npc.EntityId,npc.SourceId,npc.PrototypeId,1,npcSource.IdentitySha256,npc.SourceRecordSha256,rows.ToArray());
    byte[] bytes=FrameCodec.EncodeJson(NewNpcQuestStatusProtocol.Reply,reply);using var stream=new MemoryStream(bytes,false);var packet=await FrameCodec.ReadAsync(stream);Check(packet is not null&&packet.Opcode==63038&&stream.Position==bytes.Length,"production FrameCodec roundtrip");
    var decoded=packet!.Json<NewNpcQuestStatusReply>();Check(G.Policy.Hash(decoded)==G.Policy.Hash(reply),"actual helper full rows survive production WireJson");
    var world=new NewConfiguredWorldPosition(1,1000001,4,72,0,0);
    Check(client.Accept(decoded,7,9,world,menu,npcSource),"final Client accepts actual helper rows "+id+phase+progress);
    var model=new NewConfiguredNpcReadModel();model.Show(menu,statusReasons:string.Join("\n",decoded.DerivedRows.Select(x=>x.Reason)));
    foreach(var row in originals)Check(model.Body.Contains(row.Reason,StringComparison.Ordinal),"Body preserves exact helper Reason "+id+row.Role+phase+progress);
    Check(!model.Rows.Single(x=>x.Name=="NewNpcReadExecutionDisabled").Enabled&&decoded.DerivedRows.All(x=>!x.ExecutionEnabled),"no execution enabled");
    Check(!client.Accept(decoded,7,9,world,menu,npcSource),"duplicate reply rejected");cases++;
   }
  }
 }
}
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,cases,count=checks.Count,checks,classification="actual helper outputs through production FrameCodec/Packet.Json and final ClientState/BodyModel on synthetic in-memory states+actual source menus; NOT Host/Main gameplay, no fabricated runtime fixture, no store writes"},new JsonSerializerOptions{WriteIndented=true}));
