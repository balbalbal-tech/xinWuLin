using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business;
using Jianxia2.Client.All31SourceMotionCandidate;
using XinWuLin.All31SourceMonsters;
using System.Security.Cryptography;
using System.Text;
int checks=0;void Check(bool v,string s){if(!v)throw new Exception(s);checks++;Console.WriteLine("PASS "+s);}
void Reject(Action f,string s){try{f();}catch(InvalidDataException){Check(true,s);return;}throw new Exception("expected rejection "+s);}
string Hash(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).ToLowerInvariant();
T Wire<T>(ushort opcode,T value){var bytes=FrameCodec.EncodeJson(opcode,value);using var stream=new MemoryStream(bytes);var packet=FrameCodec.ReadAsync(stream).GetAwaiter().GetResult()!;Check(packet.Opcode==opcode&&stream.Position==stream.Length,"actual frame consumed exact opcode");return System.Text.Json.JsonSerializer.Deserialize<T>(packet.Payload,NewConfiguredWorldContract.Json)??throw new InvalidDataException("production_main_decode_null");}
var registry=new NewAll31ClientMapRegistry(All31Registry.LoadFile(args[0]),3);const uint target=100013714;const string instance="11111111111111111111111111111111";
var scope=new NewAll31ClientScope(1,3,1000003,2,5,instance);var motionScope=new MotionScope(1,3,1000003,2,instance);
NewConfiguredAll31HealthSnapshot Snapshot(int hp,long revision)=>new(1,3,1000003,2,5,instance,revision,NewConfiguredAll31CombatProtocol.RegistrySha256,registry.SubsetSha256,Hash("checkpoint"+revision),registry.Candidates.Keys.Order().Select(id=>new NewConfiguredAll31HealthRow(id,1,$"{instance}:{id}:1",id==target?revision+1:1,id==target?hp:100,100)).ToArray());
NewConfiguredAll31HealthPage[] Pages(NewConfiguredAll31HealthSnapshot snapshot){int count=snapshot.Rows.Length,pages=Math.Max(1,(count+31)/32);string hash=NewConfiguredAll31CombatProtocol.Hash(snapshot);return Enumerable.Range(0,pages).Select(page=>new NewConfiguredAll31HealthPage(snapshot.Version,snapshot.MapId,snapshot.RuntimeMapId,snapshot.MapEpoch,snapshot.WorldRevision,snapshot.CombatInstanceId,snapshot.CombatRevision,snapshot.RegistrySha256,snapshot.MapSubsetSha256,snapshot.Checkpoint,hash,page,pages,count,snapshot.Rows.Skip(page*32).Take(32).ToArray())).ToArray();}
void Publish(NewAll31CombatClientState state,NewConfiguredAll31HealthSnapshot snapshot,bool badHash=false){var pages=Pages(snapshot);for(int i=0;i<pages.Length;i++){var page=Wire(NewConfiguredAll31CombatProtocol.HealthPage,badHash?pages[i] with{SnapshotSha256=Hash("wrong")}:pages[i]);bool done=state.AcceptHealth(scope,page);Check(done==(i==pages.Length-1),"only final complete page publishes");}}
NewAll31CombatClientState Bound(){var state=new NewAll31CombatClientState();state.Bind(scope,registry,registry.Candidates.Keys.Select(id=>new NewAll31InitialLife(id,1,true)));Publish(state,Snapshot(100,0));return state;}
foreach(var sequence in new[]{new[]{100,73,46,19,0},new[]{100,75,48,21,0},new[]{100,73,48,21,0},new[]{100,75,50,25,0}})
{
 var state=Bound();var motion=new All31MotionState();motion.Bind(motionScope,registry);
 for(int n=1;n<sequence.Length;n++)
 {
  var before=state.Published[target];var request=state.TryAttack(scope,target,5,true)!;Check(request is not null,"original TryAttack issues without client damage parameter");request=Wire(NewConfiguredAll31CombatProtocol.Attack,request);
  Check(motion.Issued(motionScope,request,before,state.PublishedRevision),"motion tracks actual issued request");var snapshot=Snapshot(sequence[n],n);
  var result=Wire(NewConfiguredAll31CombatProtocol.Result,new NewConfiguredAll31AttackResult(1,request.RequestSequence,3,2,5,"Committed",instance,n,snapshot.Checkpoint));
  Check(state.AcceptResult(scope,result)&&motion.AdmittedResult(motionScope,result),"original gameplay and motion accept committed result");Publish(state,snapshot);
  var admitted=snapshot with{Rows=state.Published.Values.OrderBy(x=>x.EntityId).ToArray()};var cue=motion.AdmittedSnapshot(motionScope,admitted);
  Check(state.Ready&&state.Published[target].Hp==sequence[n]&&cue is not null&&cue.ServerHp==sequence[n]&&cue.Death==(sequence[n]==0),"integerHP sequence and motion cue "+string.Join('/',sequence)+" step"+n);
 }
 Check(state.TryAttack(scope,target,5,true) is null,"dead life cannot attack again");
}
{
 var state=Bound();var bad=Snapshot(73,1);bad=bad with{Rows=bad.Rows.Select(r=>r.EntityId==target?r with{LifeId="wrong-life"}:r).ToArray()};Reject(()=>Publish(state,bad),"wrong life rejected before publication");
 state=Bound();Reject(()=>Publish(state,Snapshot(73,1),true),"wrong full hash rejected");
 state=Bound();Publish(state,Snapshot(73,1));Reject(()=>Publish(state,Snapshot(74,2)),"same life HP rise rejected");
 state=Bound();var retired=Pages(Snapshot(73,1))[0] with{MapEpoch=3};Check(!state.AcceptHealth(scope,Wire(NewConfiguredAll31CombatProtocol.HealthPage,retired))&&state.Published[target].Hp==100,"wrong epoch ignored without importing HP");
 state=Bound();bad=Snapshot(73,1);bad=bad with{Rows=bad.Rows.Select(r=>r.EntityId==target?r with{Generation=2,LifeId=$"{instance}:{target}:2",TargetRevision=1}:r).ToArray()};Reject(()=>Publish(state,bad),"generation advance without revision rejected");
 state=Bound();var q=state.TryAttack(scope,target,5,true)!;var res=Wire(NewConfiguredAll31CombatProtocol.Result,new NewConfiguredAll31AttackResult(1,q.RequestSequence,3,2,5,"Committed",instance,1,Hash("different receipt")));Check(state.AcceptResult(scope,res),"pending result can precede full health");Reject(()=>Publish(state,Snapshot(73,1)),"health checkpoint must match admitted result");
 state=Bound();q=state.TryAttack(scope,target,5,true)!;Reject(()=>state.AcceptResult(scope,Wire(NewConfiguredAll31CombatProtocol.Result,new NewConfiguredAll31AttackResult(1,q.RequestSequence,3,2,6,"Committed",instance,1,Hash("checkpoint1")))),"committed result wrong request world rejected");
}
Console.WriteLine("FINALPASS "+checks+" synthetic complete-map codec/client/motion bridge; not live Host/Main damage proof");
