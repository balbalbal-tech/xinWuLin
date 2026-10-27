using System.Text.Json;
using System.Reflection;
using System.Threading.Channels;
using System.Buffers.Binary;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
string root=Path.GetFullPath(args[0]),outDir=Path.GetFullPath(args[1]);Directory.CreateDirectory(outDir);
void Need(bool ok,string reason="assert"){if(!ok)throw new Exception(reason);}var checks=new List<object>();int failed=0;
string base170=Path.Combine(root,"experimental-road170-profile-integration-20261026");
var catalog=NewConfiguredWorldCatalog.Compile(File.ReadAllBytes(Path.Combine(base170,"overlay/config/configured-world/maps.NEW168-170.v1.json")),m=>File.ReadAllBytes(Path.Combine(root,"full-world-asset-materialization-20261026/client/assets/maps",m.ResourceName,"navigation.json.gz")),m=>File.ReadAllBytes(Path.Combine(base170,"overlay/client/assets/maps",m.ResourceName,NewConfiguredRoadProfileRegistry.Require(m.ClientMapId).ArtifactFile)),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest);
var population=NewConfiguredPopulationCatalog.Load(Path.Combine(root,"semantic-integration-20261025/src/config/new-configured-world/population.packed.v1.json"));var source=NewConfiguredNpcSourceCatalog.Load(Path.Combine(root,"population-task-acceptance-matrix-20261026/runtime-source-v1/npc-readonly-source.v1.json.gz"));
var policy=Path.Combine(root,"new-world-quest-execution-source-20261026/config/quest1201-new-policy.v1.json");var registry=Path.Combine(root,"new-world-authoritative-combat-core-20261026/config/monster1087-registry.v1.json");
foreach(var item in new[]{(NewConfiguredGuideOperation.Read,false),(NewConfiguredGuideOperation.Cancel,false),(NewConfiguredGuideOperation.Open,false),(NewConfiguredGuideOperation.Confirm,false),(NewConfiguredGuideOperation.Open,true)})
{
 var(operation,prime)=item;string name=operation.ToString()+(prime?"AcceptedWithGenuinePrerequisite":"");Task? serve=null;using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(15));
 try
 {
  string dir=Path.Combine(outDir,name);using var save=new NewConfiguredGuideWorldSave(dir,catalog,1,policy,registry,population.IdentitySha256,source.IdentitySha256);
  if(prime)Prime(save,dir);
  var pair=Duplex.Pair();using var server=pair.Item1;using var client=pair.Item2;
  var travel=new NewConfiguredWorldTravel(catalog,Array.Empty<NewConfiguredPortal>(),false);
  var method=typeof(NewConfiguredWorldHost).GetMethod("Serve",BindingFlags.Static|BindingFlags.NonPublic)!;
  serve=(Task)method.Invoke(null,new object?[]{server,catalog,population,travel,save,stop.Token,source})!;
  async Task Send(ushort opcode,object value){await FrameCodec.WriteJsonAsync(client,opcode,value,stop.Token);}
  async Task SendGuide(NewConfiguredGuide1203Request value){var body=NewConfiguredGuide1203Protocol.Encode(value);byte[] frame=new byte[body.Length+4];BinaryPrimitives.WriteUInt16LittleEndian(frame,(ushort)frame.Length);BinaryPrimitives.WriteUInt16LittleEndian(frame.AsSpan(2),63022);body.CopyTo(frame,4);await client.WriteAsync(frame,stop.Token);}
  T Parse<T>(Packet packet)=>JsonSerializer.Deserialize<T>(packet.Payload,NewConfiguredWorldContract.Json)!;
  var join=new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"local","新侠客",catalog.IdentitySha256,File.ReadAllText(Path.Combine(dir,NewConfiguredGuideWorldSave.TokenFile)).Trim(),source.IdentitySha256,save.Policy.Sha256,NewConfiguredCombatProtocol.Mode,NewConfiguredCombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId);
  await Send(63000,join);NewConfiguredWorldPosition? pos=null;
  while(true){var packet=await FrameCodec.ReadAsync(client,stop.Token)??throw new Exception("eof");if(packet.Opcode==63001)Need(Parse<NewConfiguredWorldJoinResult>(packet).Accepted,"join");if(packet.Opcode==63006){var page=Parse<NewConfiguredWorldRosterPage>(packet);await Send(63007,new NewConfiguredWorldRosterAck(page.MapEpoch,page.Page));}if(packet.Opcode==63003){pos=Parse<NewConfiguredWorldState>(packet).Position;break;}}
  var start=pos!;double tx=prime?start.X:60.81611633300781,tz=prime?start.Z-1.2:-39.87611389160156;Need(catalog.FindAuthoritativePath(1,start.X,start.Z,tx,tz) is not null,"native_route");
  await Send(63002,new NewConfiguredWorldMoveRequest(start.MapEpoch,start.Revision,tx,tz));
  while(true){var packet=await FrameCodec.ReadAsync(client,stop.Token)??throw new Exception("eof");if(packet.Opcode==63003){pos=Parse<NewConfiguredWorldState>(packet).Position;if(pos.Revision==start.Revision+1)break;}}
  var request=new NewConfiguredGuide1203Request(1,pos!.MapEpoch,pos.Revision,operation,NewConfiguredGuideAction.Accept,operation is NewConfiguredGuideOperation.Open or NewConfiguredGuideOperation.Confirm?100013420u:0,operation==NewConfiguredGuideOperation.Confirm?Guid.NewGuid():Guid.Empty);
  await SendGuide(request);NewConfiguredGuide1203Reply? reply=null;var observed=new List<NewConfiguredWorldPosition>();
  while(reply is null){var packet=await FrameCodec.ReadAsync(client,stop.Token)??throw new Exception("eof");if(packet.Opcode==63023)reply=Parse<NewConfiguredGuide1203Reply>(packet);}
  Need(reply.MapEpoch==pos.MapEpoch&&reply.WorldRevision==pos.Revision,"reply_scope");Need(reply.Receipt is null,"open_no_reward");if(!prime)Need(reply.Prompt is null,"distant_no_prompt");
  if(operation is NewConfiguredGuideOperation.Read or NewConfiguredGuideOperation.Cancel)Need(reply.Accepted,"control_accepted");
  else if(prime)Need(reply.Accepted&&reply.Prompt is not null&&reply.View!.TotalExperience==270,"actual_prereq_open");else Need(!reply.Accepted&&reply.Code=="source_or_range","contact_source_rejected");
  var until=DateTime.UtcNow.AddMilliseconds(750);Task<Packet?>? next=null;
  while(DateTime.UtcNow<until){next??=FrameCodec.ReadAsync(client,stop.Token);var done=await Task.WhenAny(next,Task.Delay(20));if(done!=next)continue;var packet=await next;next=null;if(packet is null)break;if(packet.Opcode==63003)observed.Add(Parse<NewConfiguredWorldState>(packet).Position);}
  Need(observed.Count>0,"post_reply_state");var last=observed[^1];double distance=Math.Sqrt(Math.Pow(last.X-tx,2)+Math.Pow(last.Z-tz,2));bool shouldContinue=operation is NewConfiguredGuideOperation.Read or NewConfiguredGuideOperation.Cancel;
  Need(shouldContinue?observed.Count>=2&&Math.Sqrt(Math.Pow(last.X-observed[0].X,2)+Math.Pow(last.Z-observed[0].Z,2))>0.5:distance>0.5,shouldContinue?"read_cancel_must_preserve_path distance="+distance+" states="+observed.Count+" poses="+JsonSerializer.Serialize(observed):"open_confirm_must_stop_path");
  Need(observed.All(p=>p.MapEpoch==pos.MapEpoch&&p.Revision==pos.Revision),"no_revision_change_by_control_or_ticks");
  if(!shouldContinue)Need(observed.All(p=>p.X==observed[0].X&&p.Z==observed[0].Z),"contact_frozen_pose");
  Need(save.Aggregate.Read().TotalExperience==(prime?270:0),"no_xp_mutation");
  if(prime){Need(save.Position.X==last.X&&save.Position.Z==last.Z&&reply.Prompt!.WorldRevision==last.Revision,"stopped_prompt_same_store_pose");await SendGuide(new(2,last.MapEpoch,last.Revision,NewConfiguredGuideOperation.Confirm,NewConfiguredGuideAction.Accept,100013420,reply.Prompt!.Token));NewConfiguredGuide1203Reply? committed=null;while(committed is null){next??=FrameCodec.ReadAsync(client,stop.Token);var packet=await next;next=null;if(packet?.Opcode==63023)committed=Parse<NewConfiguredGuide1203Reply>(packet);}Need(committed.Accepted&&committed.Code=="committed"&&committed.Receipt is{ExperienceDelta:0}&&committed.View!.Phase=="Active"&&committed.WorldRevision==last.Revision,"actual_loop_confirm_exact_scope");}
  stop.Cancel();try{await serve;}catch(OperationCanceledException){}if(next is not null)try{await next;}catch(OperationCanceledException){}
  Need(save.Position.X==last.X&&save.Position.Z==last.Z&&save.Position.Revision==last.Revision,"final_persisted_pose_exact");
  checks.Add(new{name,passed=true,states=observed.Count,distanceToGoal=distance,reply=reply.Code,storeRevision=save.Aggregate.Read().StoreRevision});
 }
 catch(Exception e){failed++;checks.Add(new{name,passed=false,error=e.GetType().Name+":"+e.Message});stop.Cancel();if(serve is not null)try{await serve;}catch{}}
}
Console.WriteLine(JsonSerializer.Serialize(new{passed=failed==0,checks,actualPrivateServe=true,inMemoryDuplexTransport=true,actualDisk=true,nativeRoute=true,listenersStarted=false,engineStarted=false,limits="In-memory framed transport, not TCP or engine; genuine prerequisite generated by trusted Host session APIs and Core, never seeded completion"},new JsonSerializerOptions{WriteIndented=true}));return failed==0?0:1;

void Prime(NewConfiguredGuideWorldSave save,string dir){Need(save.Authorize(File.ReadAllText(Path.Combine(dir,NewConfiguredGuideWorldSave.TokenFile)).Trim()));
var pos=save.Position;var clock=new Clock();using var roster=NewConfiguredPopulationSession.Create(population,1,pos.MapEpoch);var actors=roster.Snapshot();var publisher=actors.Entities.Single(e=>e.Entity.IsNpc&&e.Entity.SourceId==13154);var verifier=actors.Entities.Single(e=>e.Entity.IsNpc&&e.Entity.SourceId==13420);
var gate=new object();using var combat=new NewConfiguredGuideCombatSession(save,catalog,population,()=>pos,clock,serializedGate:gate);using var first=new NewConfiguredQuest1201Session(save,()=>pos,()=>actors,source,clock);long firstSeq=0;NewConfiguredQuest1201Result? view=null;
NewConfiguredQuest1201Request Q(NewConfiguredEntityState n,bool fence=false)=>new(1,++firstSeq,pos.MapEpoch,pos.Revision,1,n.Entity.EntityId,n.Entity.SourceId,n.Entity.PrototypeId,n.Generation,NewConfiguredQuest1201Protocol.PolicySha256,1201,fence?view!.Scope!.QuestRevision:-1,fence?view!.Scope!.CheckpointSha256:"");
void Move(NewConfiguredEntityState n){first.Invalidate();pos=pos with{X=n.Entity.X,Z=n.Entity.Z,Revision=pos.Revision+1};save.Commit(pos);}
NewConfiguredQuest1201Request Intent(NewConfiguredEntityState n,string action)=>Q(n,true) with{Action=action,Capability=view!.Snapshot!.Capability!.OpaqueToken};
Move(publisher);view=first.Handle(NewConfiguredQuest1201Protocol.Inspect,Q(publisher));Need(first.Handle(63012,Intent(publisher,"Accept")).Status=="Committed");Move(verifier);view=first.Handle(NewConfiguredQuest1201Protocol.Inspect,Q(verifier));var page=first.Handle(NewConfiguredQuest1201Protocol.BeginTalk,Intent(verifier,"BeginTalk"));Need(page.Page is not null);Need(first.Handle(63014,Q(verifier,true) with{DeliveryId=page.Page!.DeliveryId,CompletionNonce=page.Page.CompletionNonce}).Status=="Committed");view=first.Handle(NewConfiguredQuest1201Protocol.Inspect,Q(verifier));Need(first.Handle(63012,Intent(verifier,"Submit")).Status=="Committed");
var quest=new NewConfiguredGuideQuest1202Session(save,()=>pos,()=>actors,source);long seq=0;NewConfiguredQuest1202Action K(string action,string cap="")=>new(1,++seq,pos.MapEpoch,pos.Revision,verifier.Entity.EntityId,verifier.Generation,action,cap);NewConfiguredQuest1202Result Inspect()=>quest.Handle(K("Inspect"));
var accept1202=Inspect();Need(quest.Handle(K("Accept",accept1202.Capability)).Code=="Accepted");long attacks=0;var selected=save.Registry.Monsters.Values.Where(m=>catalog.ContainsSegment(1,m.X,m.Z,m.X,m.Z)).Take(3).ToArray();foreach(var monster in selected){quest.Invalidate();pos=pos with{X=monster.X,Z=monster.Z,Revision=pos.Revision+1};save.Commit(pos);for(int i=0;i<4;i++){var row=combat.Health().SelectMany(p=>p.Rows).Single(r=>r.EntityId==monster.EntityId);Need(combat.Attack(new(1,++attacks,pos.MapEpoch,pos.Revision,row.EntityId,row.Generation,row.TargetRevision)).Code=="Committed");clock.Advance(750);}}
Move(verifier);var submit1202=Inspect();Need(quest.Handle(K("Submit",submit1202.Capability)).Code=="Completed");Need(save.Aggregate.Read().TotalExperience==270);
}
sealed class Clock:TimeProvider{long t;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>t;public void Advance(long ms)=>t+=ms;}
sealed class Duplex:Stream
{
 readonly Channel<byte[]> input,output;byte[]? current;int offset;
 Duplex(Channel<byte[]> input,Channel<byte[]> output){this.input=input;this.output=output;}
 public static (Duplex,Duplex) Pair(){var a=Channel.CreateUnbounded<byte[]>();var b=Channel.CreateUnbounded<byte[]>();return(new(a,b),new(b,a));}
 public override async ValueTask<int> ReadAsync(Memory<byte> buffer,CancellationToken token=default){if(buffer.Length==0)return 0;if(current is null||offset==current.Length){current=await input.Reader.ReadAsync(token);offset=0;}int count=Math.Min(buffer.Length,current.Length-offset);current.AsMemory(offset,count).CopyTo(buffer);offset+=count;return count;}
 public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer,CancellationToken token=default)=>output.Writer.WriteAsync(buffer.ToArray(),token);
 public override bool CanRead=>true;public override bool CanWrite=>true;public override bool CanSeek=>false;public override long Length=>throw new NotSupportedException();public override long Position{get=>throw new NotSupportedException();set=>throw new NotSupportedException();}public override void Flush(){}public override int Read(byte[] b,int o,int c)=>ReadAsync(b.AsMemory(o,c)).AsTask().GetAwaiter().GetResult();public override void Write(byte[] b,int o,int c)=>WriteAsync(b.AsMemory(o,c)).AsTask().GetAwaiter().GetResult();public override long Seek(long o,SeekOrigin so)=>throw new NotSupportedException();public override void SetLength(long v)=>throw new NotSupportedException();
}
