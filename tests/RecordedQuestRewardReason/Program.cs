using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;

string repo=Path.GetFullPath(Environment.GetEnvironmentVariable("TEST_REPO")??throw new Exception("TEST_REPO required"));
int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine($"PASS {++checks} {name}");}
string H(char c)=>new(c,64);
Check(typeof(NewRecordedQuestLogProjection).Assembly==Assembly.GetExecutingAssembly(),"actual changed projection is source compiled in this test");
var own=Assembly.GetExecutingAssembly().Location;
using(var pdb=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(Path.ChangeExtension(own,".pdb"))))
{
 var md=pdb.GetMetadataReader();using var pe=new PEReader(File.OpenRead(own));var entry=pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(entry);var id=md.DebugMetadataHeader!.Id;
 Check(cv.Guid==new Guid(id.AsSpan(0,16))&&cv.Age==1&&entry.Stamp==System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(id.AsSpan(16,4)),"actual PE binds complete portable PDB identity");
 var checksum=pe.ReadPdbChecksumDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.PdbChecksum));var normalized=File.ReadAllBytes(Path.ChangeExtension(own,".pdb"));normalized.AsSpan(md.DebugMetadataHeader.IdStartOffset,20).Clear();
 Check(checksum.AlgorithmName=="SHA256"&&checksum.Checksum.SequenceEqual(SHA256.HashData(normalized)),"actual PE binds normalized PDB checksum");
 foreach(var name in new[]{"Program.cs","New_RecordedQuestLogSession.cs","NewRecordedQuestJournalClientState.cs"})
 {
  var doc=md.Documents.Select(h=>md.GetDocument(h)).Single(d=>Path.GetFileName(md.GetString(d.Name))==name);
  Check(md.GetBlobBytes(doc.Hash).SequenceEqual(SHA256.HashData(File.ReadAllBytes(md.GetString(doc.Name)))),"actual PDB source "+name);
 }
}
string AssemblySha(Assembly assembly)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(assembly.Location))).ToLowerInvariant();
Check(AssemblySha(typeof(NewRecordedQuestLogRow).Assembly)=="61014fef0cbfcd498647a7eaa8278176c9602d2c997d9aaa04ab009ae23f26cf","actual pinned Shared codec loaded");
Check(AssemblySha(typeof(CombatQuestSnapshot).Assembly)=="77bf11fac28960feda1a6824692fc5547f997aadb7a02d8968c787f76e93fb97","actual pinned Store snapshot types loaded");
Check(AssemblySha(typeof(G.Policy).Assembly)=="fa41bb0296d8ae89567ec08bd7da9f67e2b606036ee074eb5a372947657d6a16","actual pinned Generic core loaded");
byte[] source=File.ReadAllBytes(Path.Combine(repo,"config/new-configured-world/ordinary-guide1206-1209-source-deployment.v2.json"));using var config=JsonDocument.Parse(source);
var deployment=G.Deployment.Load(source,G.Policy.HashText(Encoding.UTF8.GetString(source)),config.RootElement.GetProperty("registrySha256").GetString()!);
Check(deployment.QuestIds.SequenceEqual(new uint[]{1204,1205,1206,1207,1208,1209}),"actual six source definitions loaded");
const string character="recorded-reward-projection-fixture";
const string unchangedReason="NEW已记录任务事实；不表示当前NPC可操作，不授予接取、执行或提交权限。";
G.RewardReceipt Receipt(G.Aggregate state,G.QuestState quest,long amount)
{
 var d=deployment.Get(quest.QuestId);
 string hash=G.Policy.Hash(new{Domain="NEW-generic-quest-reward",state.CharacterId,d.Id,quest.InstanceId,d.SourceSha256,Experience=amount,Deployment=state.DeploymentSha256});
 return new(quest.QuestId,quest.InstanceId,d.SourceSha256,amount,hash);
}
G.Aggregate State(uint id,G.QuestPhase phase)
{
 var d=deployment.Get(id);var world=new G.WorldContext(character,1,d.Guide?.MapId??1,1,1,3,3,0,0,0,true);
 var q=new G.QuestState(id,d.SourceSha256,phase,phase==G.QuestPhase.Active?0:d.TargetCount,id.ToString("x32"),0);
 var state=new G.Aggregate(character,deployment.Sha256,1,world,[q],[],[]);
 if(d.Guide is{} guide&&phase!=G.QuestPhase.Active)
 {
  var at=new G.GuideRootObservation(world,1,H('c'),guide.X,guide.Y,guide.Z);
  var visit=new G.GuideVisitCompletion(id,q.InstanceId,d.SourceSha256,guide,at,"");
  visit=visit with{ReceiptId=G.Policy.Hash(new{Domain="NEW-guide-root-visit-v3-20261029",Deployment=deployment.Sha256,Completion=visit})};state=state with{GuideVisits=[visit]};
 }
 return phase==G.QuestPhase.Completed?state with{Rewards=[Receipt(state,q,d.Experience)]}:state;
}
// Projection-only synthetic record. Unread legacy Store partitions are deliberately
// not fabricated as recovered history. No Store is opened and no reward is issued.
CombatQuestSnapshot Snapshot(G.Aggregate state)=>new(1,H('a'),character,"projection-only fixture",null!,null!,null!,H('b'),null,null!,null!,null!,1)
{GenericRoot=new(1,H('b'),new G.QuestTransaction("fixture","Fixture",0,H('b'),state,G.Policy.Hash(state),H('d')))};
void Reject(G.Aggregate state,string name)
{
 try{_=NewRecordedQuestLogProjection.Read(Snapshot(state),deployment);throw new Exception("accepted malformed "+name);}
 catch(InvalidDataException error){Check(error.Message=="recorded_quest_log_unsupported_or_unknown",name);}
}
foreach(uint id in deployment.QuestIds)
{
 long xp=id is 1204 or 1207?70:id is 1205 or 1208?200:650;
 Check(deployment.Get(id).Experience==xp,$"source reward {id}={xp}");
 foreach(var phase in new[]{G.QuestPhase.Active,G.QuestPhase.Ready,G.QuestPhase.Completed})
 {
  var state=State(id,phase);string before=G.Policy.Hash(state);var snapshot=Snapshot(state);var rows=NewRecordedQuestLogProjection.Read(snapshot,deployment);var row=rows.Single();bool completed=phase==G.QuestPhase.Completed;
  Check(row.Category==(phase==G.QuestPhase.Active?"Accepted":phase==G.QuestPhase.Ready?"AwaitingSubmit":"Completed"),$"phase preserved {id}/{phase}");
  Check(row.RewardReceiptVerified==completed&&!row.ExecutionEnabled,$"receipt flag remains readonly {id}/{phase}");
  Check(row.Reason==(completed?unchangedReason+$" 本次已核奖励经验：{xp}。":unchangedReason),$"only verified completion exposes exact earned amount {id}/{phase}");
  Check(G.Policy.Hash(state)==before&&ReferenceEquals(snapshot.GenericRoot!.Transaction.After,state),$"projection leaves supplied facts unchanged {id}/{phase}");
  var transport=new object();var owner=new NewRecordedQuestLogOwner(character,1,state.World.MapId,1,1,1);var context=new NewRecordedQuestJournalContext(transport,1,1,owner);var client=new NewRecordedQuestJournalClientState();
  client.Activate(context,NewRecordedQuestLogProtocol.Mode,deployment.Sha256,deployment.QuestIds.Select(q=>new NewRecordedQuestJournalDefinition(q,"fixture source "+q,deployment.Get(q).SourceSha256)));
  var request=client.Read(context)??throw new Exception("explicit readonly request");var reply=new NewRecordedQuestLogReply(1,NewRecordedQuestLogProtocol.Mode,request.RequestId,request.ViewGeneration,true,"observed-recorded-quests",new(owner,1,H('a'),deployment.Sha256),rows);
  Check(NewRecordedQuestLogProtocol.ReplyShape(reply),$"unchanged wire shape accepts reason {id}/{phase}");
  Check(client.Receive(new(transport,1,1),context,true,NewRecordedQuestLogProtocol.EncodeReply(reply)),$"actual codec and client receive projected row {id}/{phase}");
  Check(client.Display(context)!.Rows.Single()==row,$"current journal display retains exact reason {id}/{phase}");
 }
 var done=State(id,G.QuestPhase.Completed);var receipt=done.Rewards.Single();var quest=done.Quests.Single();
 Reject(done with{Rewards=[receipt with{Experience=xp+1}]},$"wrong reward amount {id}");
 Reject(done with{Rewards=[Receipt(done,quest,xp+1)]},$"self-consistent but unconfigured reward amount {id}");
 Reject(done with{Rewards=[receipt with{ReceiptId=H('f')}]},$"forged receipt hash {id}");
 Reject(done with{Rewards=[receipt,receipt]},$"duplicate receipt {id}");
 Reject(done with{Rewards=[]},$"completed missing receipt {id}");
 Reject(done with{Rewards=[receipt with{InstanceId=new string('f',32)}]},$"foreign receipt instance {id}");
 Reject(done with{Rewards=[receipt with{QuestId=9999}]},$"foreign receipt quest {id}");
 Reject(done with{Quests=[quest with{Phase=G.QuestPhase.Active,Progress=0}]},$"unfinished state cannot claim paid receipt {id}");
 Reject(done with{World=done.World with{CharacterId="other"}},$"foreign world cannot expose reward {id}");
 if(id is 1206 or 1209)Reject(done with{GuideVisits=[done.GuideVisits.Single() with{ReceiptId=H('f')}]},$"invalid guide evidence cannot expose reward {id}");
}
Console.WriteLine($"PASS TOTAL {checks} RECORDED_REWARD_REASON_PROJECTION_AND_CLIENT");
