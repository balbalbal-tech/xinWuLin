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
void RejectJson(Action action,string label){try{action();}catch(JsonException){checks++;return;}throw new Exception("expected strict JSON rejection: "+label);}
var original=Load(args[1],27);var store=new ReadOnlyAggregate(original);var gate=new object();bool active=true;
var p=new NewConfiguredWorldPosition(checked((uint)original.Position.MapId),NewConfiguredWorldContract.RuntimeMapId(checked((uint)original.Position.MapId)),original.Position.MapEpoch,original.Position.Revision,original.Position.X,original.Position.Z);
var owner=new NewRecordedQuestLogOwner(original.CharacterId,original.ConnectionGeneration,p.ClientMapId,p.MapEpoch,p.Revision,original.PlayerLife!.LifeSequence);
NewRecordedQuestLogSession Session()=>new(gate,store,deployment,original.CharacterId,original.ConnectionGeneration,()=>p,()=>active);
NewRecordedQuestLogRequest Request(long id=1)=>new(1,NewRecordedQuestLogProtocol.Mode,id,1,owner);
var session=Session();var request=Request();var reply=session.Read(request);
Check(reply.Accepted&&reply.Rows.Length==0&&reply.Scope!.StoreRevision==original.StoreRevision&&reply.Scope.AggregateSha256==original.AggregateSha256,"trusted empty readonly success");
Reject(()=>session.Read(request),"duplicate sequence");
foreach(var bad in new[]{owner with{CharacterId="synthetic-other"},owner with{ConnectionGeneration=owner.ConnectionGeneration+1},owner with{MapId=owner.MapId+1},owner with{MapEpoch=owner.MapEpoch+1},owner with{WorldRevision=owner.WorldRevision+1},owner with{LifeSequence=owner.LifeSequence+1}})
 Reject(()=>session.Read(Request(999) with{Owner=bad}),"wrong owner does not consume watermark");
Check(session.Read(Request(2)).Accepted,"wrong owner high request did not consume sequence");
active=false;Reject(()=>Session().Read(request),"inactive");active=true;
store.Faulted=true;Reject(()=>Session().Read(request),"faulted store");store.Faulted=false;
store.Snapshot=original with{PlayerLife=original.PlayerLife! with{Hp=0}};Reject(()=>Session().Read(request),"dead owner");
store.Snapshot=original with{PlayerLife=original.PlayerLife! with{LifeSequence=owner.LifeSequence+1}};Reject(()=>Session().Read(request),"new life retires old read");
store.Snapshot=original with{GenericRoot=null};var unknown=Session().Read(request);Check(!unknown.Accepted&&unknown.Code=="unsupported_or_unknown"&&unknown.Scope is null&&unknown.Rows.Length==0,"unknown root does not fabricate empty success");
store.Snapshot=original;store.ReadCount=0;store.OnRead=n=>n==2?original with{AggregateSha256=new string('0',64)}:original;
Reject(()=>Session().Read(request),"changed during read root");store.OnRead=null;
p=p with{Revision=p.Revision+1};Check(Session().Read(request).Accepted,"normal walking revision can observe old asof root without checkpoint");p=p with{MapEpoch=p.MapEpoch+1};Reject(()=>Session().Read(request),"new entry retires old read");p=p with{MapEpoch=p.MapEpoch-1};
Check(store.WriteCalls==0&&ReferenceEquals(store.Snapshot,original),"no Bind UpdateWorld Prepare Submit Cancel or Activate calls");
var encoded=NewRecordedQuestLogProtocol.EncodeRequest(request);var text=Encoding.UTF8.GetString(encoded);
RejectJson(()=>NewRecordedQuestLogProtocol.DecodeRequest(Encoding.UTF8.GetBytes(text[..^1]+",\"unexpected\":1}")),"unknown field rejected");
Reject(()=>NewRecordedQuestLogProtocol.EncodeReply(reply with{Scope=reply.Scope! with{Owner=owner with{LifeSequence=0}}}),"invalid reply life");
Reject(()=>NewRecordedQuestLogProtocol.EncodeReply(reply with{Scope=null}),"accepted missing scope");
Reject(()=>NewRecordedQuestLogProtocol.EncodeReply(reply with{Accepted=false}),"rejected reply must not contain trusted scope");
Reject(()=>NewRecordedQuestLogProtocol.EncodeReply(reply with{Rows=[new(1204,"Talk","Available",0,1,new string('a',64),false,"not allowed")]}),"Available forbidden");
Console.WriteLine("PASS recorded quest log session checks="+checks+"; readonly stub writeCalls="+store.WriteCalls+"; no Host/engine or persistent mutation");
sealed class ReadOnlyAggregate(CombatQuestSnapshot snapshot):ICombatQuestAggregate
{
 public CombatQuestSnapshot Snapshot=snapshot;public bool Faulted;public int WriteCalls,ReadCount;public Func<int,CombatQuestSnapshot>? OnRead;
 public bool IsFaulted=>Faulted;
 public CombatQuestSnapshot Read()=>OnRead?.Invoke(++ReadCount)??Snapshot;
 private Exception Write(){WriteCalls++;return new InvalidOperationException("unexpected_write");}
 public AggregateLease BindAuthenticatedOwner(string characterId)=>throw Write();
 public CombatQuestSnapshot UpdateWorld(AggregateLease lease,CombatQuestSnapshot expected,P.QuestWorldPosition position)=>throw Write();
 public MapJournal PrepareMapEntry(AggregateLease lease,CombatQuestSnapshot expected,Func<XinWuLin.All31ManualLevel.Persistence.TrustedCombatContext> context,XinWuLin.All31Combat.IServerHitGeometry geometry)=>throw Write();
 public Quest1202SubmitAuthorization PrepareQuest1202Submit(AggregateLease lease,CombatQuestSnapshot expected,TrustedQuest1202Activation contact)=>throw Write();
 public CombatQuestSnapshot SubmitQuest1202(AggregateLease lease,CombatQuestSnapshot expected,Quest1202SubmitAuthorization authorization)=>throw Write();
 public void CancelQuest1202Submit(AggregateLease lease)=>throw Write();
 public CombatQuestSnapshot ActivateQuest1202(AggregateLease lease,CombatQuestSnapshot expected,TrustedQuest1202Activation activation)=>throw Write();
 public void Dispose(){}
}
