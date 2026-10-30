using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
static class Program
{
 static int checks;static void Check(string n,bool b){if(!b)throw new Exception(n);Console.WriteLine($"PASS {++checks} {n}");}
 static async Task Main(string[] args)
 {
  string stage=Path.GetFullPath(args[0]),fresh=Path.GetFullPath(args[1]),maps=Path.GetFullPath(args[2]);Check("fresh roots only",!Directory.Exists(fresh));
  string config=Path.Combine(stage,"config/new-configured-world");var startup=NewDefaultGenericQuestStartup.Load(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
  var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(stage,"config/configured-world/maps.NEW168-170.v1.json"),maps,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
  var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);var npcs=startup.NpcSource;
  var portals=population.AllEntities.Where(e=>e.IsPortal).Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1));
  var travel=new NewConfiguredWorldTravel(catalog,portals,true);var q=startup.Binding.Get(1204);
  using var save=new NewConfiguredManualLevelWorldSave(fresh,catalog,1,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,npcs.IdentitySha256,startup,OrdinaryGenericFreshCreationPolicy.Create(1));
  using var cancel=new CancellationTokenSource(TimeSpan.FromSeconds(150));var ct=cancel.Token;var reserve=new TcpListener(IPAddress.Loopback,0);reserve.Start();int port=((IPEndPoint)reserve.LocalEndpoint).Port;reserve.Stop();
  var host=NewConfiguredWorldHost.RunAsync(port,catalog,population,travel,save,ct,npcs,false,false);string token=File.ReadAllText(Path.Combine(fresh,NewConfiguredManualLevelWorldSave.TokenFile)).Trim();
  try
  {
   using(var old=await Wire.Connect(port,token,catalog,npcs,save.Policy.Sha256,startup.Binding.Identity,startup.Identity,ct))
   {
    Check("old request and response omit optional motion field",!old.SentMotionField&&!old.HasMotionField&&old.Join!.OrdinaryMotionMode is null);
    var entry=catalog.Entry(1);await old.Move(entry.X-1,entry.Z,ct);await old.Manual(NewManualLevelOperation.Read,ct);
    Check("old client actual native movement sends zero motion frames",old.Motion.Count==0);
   }
   using(var w=await Wire.Connect(port,token,catalog,npcs,save.Policy.Sha256,startup.Binding.Identity,startup.Identity,ct,motion:true))
   {
    Check("explicit same-version optional mode exact echo",w.SentMotionField&&w.HasMotionField&&w.Join!.OrdinaryMotionMode==NewConfiguredOrdinaryMotionTransport.Mode);
    Check("no invented route at completed roster entry",w.Motion.Count==0);
    await w.BeginMove(w.Position!.X,w.Position.Z,ct);await w.Until(()=>w.Motion.Last().Phase==NewConfiguredMotionPhase.Arrived,ct);Check("same-position native Move closes with actual terminal",w.Motion.Last().CommandSequence==1);
    var entry=catalog.Entry(1);await w.Move(entry.X,entry.Z,ct);await w.Until(()=>w.Motion.LastOrDefault()?.Phase==NewConfiguredMotionPhase.Arrived,ct);
    var arrived=w.Motion.Last();Check("real final corner committed before Arrived",save.Position.X==arrived.X&&save.Position.Z==arrived.Z&&save.Position.Revision==arrived.WorldRevision);
    Check("terminal matches already received raw position",w.TerminalsMatched);
    await w.BeginMove(q.Publisher.X,q.Publisher.Z,ct);long first=w.Motion.Last().CommandSequence;
    await w.Manual(NewManualLevelOperation.Read,ct);Check("read-only manual request does not cancel route",w.Motion.Last().Phase==NewConfiguredMotionPhase.Active);
    await w.BeginMove(q.Verifier.X,q.Verifier.Z,ct);Check("replacement route increments command",w.Motion.Last().CommandSequence==first+1);
    await w.Manual(NewManualLevelOperation.Open,ct);await w.Until(()=>w.Motion.Last().Phase==NewConfiguredMotionPhase.Cancelled,ct);
    Check("admitted contact stops live movement with Cancelled not Arrived",w.Motion.Last().CommandSequence==first+1);
    await w.Move(entry.X,entry.Z,ct);await w.Until(()=>w.Motion.Last().Phase==NewConfiguredMotionPhase.Arrived,ct);long seq=w.Motion.Last().MotionSequence,cmd=w.Motion.Last().CommandSequence;
    await w.BeginMove(q.Publisher.X,q.Publisher.Z,ct);cmd=w.Motion.Last().CommandSequence;await w.Travel(25,ct);int prior=w.Motion.Count;var e25=catalog.Entry(25);await w.Move(e25.X+1,e25.Z,ct);await w.Until(()=>w.Motion.Count>prior&&w.Motion.Last().Phase==NewConfiguredMotionPhase.Arrived,ct);
    Check("native new entry keeps connection sequences monotonic",w.Motion.Last().MotionSequence>seq&&w.Motion.Last().CommandSequence==cmd+1&&w.Motion.Last().Owner.MapId==25);
    Check("all frames exact authenticated owner and monotonically increasing",w.Motion.Zip(w.Motion.Skip(1),(a,b)=>b.MotionSequence>a.MotionSequence&&b.CommandSequence>=a.CommandSequence).All(x=>x)&&w.Motion.All(m=>m.Owner.ConnectionGeneration==w.Join!.OrdinaryPlayerLifeConnectionGeneration));
    await w.Move(e25.X,e25.Z,ct);await w.Travel(1,ct);
    double sx=-38.242801666259766,sz=-20.400699615478516,gx=-40.242801666259766,gz=-16.936598000340762;
    await w.Move(sx,sz,ct);await w.Until(()=>w.Motion.Last().Phase==NewConfiguredMotionPhase.Arrived,ct);int beforeRoute=w.Motion.Count;
    Check("real blocked direct segment requires native corners",!catalog.ContainsSegment(1,sx,sz,gx,gz));await w.Move(gx,gz,ct);await w.Until(()=>w.Motion.Last().Phase==NewConfiguredMotionPhase.Arrived,ct);
    var corners=catalog.FindAuthoritativePath(1,sx,sz,gx,gz)!;var actual=w.Motion.Skip(beforeRoute).ToArray();
    Check("actual TCP active trajectory visits every native corner",corners.All(c=>actual.Any(m=>m.Phase==NewConfiguredMotionPhase.Active&&m.X==c.X&&m.Z==c.Z)));
    var monster=population.AllEntities.Single(e=>e.EntityId==100013186);await w.Move(monster.X,monster.Z,ct);await w.AttackOnce(monster.EntityId,ct);await w.Until(()=>w.Life!.Hp==25,ct);
    Check("natural three retaliation hits before moving death",save.Aggregate.Read().PlayerLife!.Hp==25);
    double deathX=0,deathZ=0;bool found=false;foreach(var delta in new[]{(1.4,0d),(-1.4,0d),(0d,1.4),(0d,-1.4)})if(catalog.ContainsSegment(1,w.Position!.X,w.Position.Z,w.Position.X+delta.Item1,w.Position.Z+delta.Item2)){deathX=w.Position.X+delta.Item1;deathZ=w.Position.Z+delta.Item2;found=true;break;}
    Check("real native short live route near retaliator exists",found);
    await w.Until(()=>Environment.TickCount64>=w.LastDamageAt+NewConfiguredOrdinaryRetaliationPolicy.Current.CooldownMilliseconds-100,ct);
    await w.BeginMove(deathX,deathZ,ct);await w.Until(()=>w.Motion.Last().Phase==NewConfiguredMotionPhase.Died,ct);
    Check("actual lethal retaliation sends life dead before motion Died",w.DiedAfterLife&&w.Life!.Hp==0&&save.Aggregate.Read().PlayerLife!.Hp==0);
    long diedSeq=w.Motion.Last().MotionSequence,diedCommand=w.Motion.Last().CommandSequence,diedEpoch=w.Position!.MapEpoch;
    await w.ReviveAtEntry(ct);var revivedEntry=catalog.Entry(1);await w.Move(revivedEntry.X-1,revivedEntry.Z,ct);await w.Until(()=>w.Motion.Last().Phase==NewConfiguredMotionPhase.Arrived,ct);
    Check("real revive fullACK creates new owner but preserves counters",w.Position!.MapEpoch>diedEpoch&&w.Life!.LifeSequence==2&&w.Motion.Last().MotionSequence>diedSeq&&w.Motion.Last().CommandSequence==diedCommand+1);
    await w.Move(revivedEntry.X,revivedEntry.Z,ct);await w.BeginMove(q.Publisher.X,q.Publisher.Z,ct);await w.Travel(168,ct);int roadBefore=w.Motion.Count;var road=catalog.Entry(168);var roadGoal=catalog.FindAuthoritativePath(168,road.X,road.Z,road.X+.1,road.Z)??throw new Exception("real road candidate missing");await w.Move(roadGoal[^1].X,roadGoal[^1].Z,ct);await w.Manual(NewManualLevelOperation.Read,ct);
    Check("non-native road retains old motion presentation and sends zero new frames",w.Motion.Count==roadBefore&&!catalog.NavigationStatus(168).OriginalNativeNavigation);
    Check("all TCP terminals pair with preceding authoritative State",w.TerminalsMatched);
   }
  }
  finally{cancel.Cancel();try{await host;}catch(OperationCanceledException){}}
  Console.WriteLine($"PASS TOTAL {checks} ACTUAL_ORDINARY_MOTION_TCP");
 }
 sealed class Wire:IDisposable
 {
  public readonly List<NewConfiguredMotionLifecycle> Motion=[];public bool HasMotionField,SentMotionField,TerminalsMatched=true,DiedAfterLife=true;public long LastDamageAt;
  Task<Packet?>? pendingRead;long nextAttackAt;NewConfiguredWorldCatalog nav=null!;long reviveSequence;long attackSequence,poseRevision,poseCombat,combatRevision;readonly Dictionary<uint,NewConfiguredAll31HealthRow> health=[];readonly Dictionary<long,NewConfiguredAll31AttackResult> attacks=[];readonly Dictionary<long,NewKillTaskReply> kills=[];
  readonly TcpClient client;readonly NetworkStream stream;readonly string binding;long sequence,manualSequence;readonly Dictionary<long,NewManualLevelReply> manualReplies=[];long poseWorld=-1;bool fullPose;public bool HasDefaultBindingField;public NewConfiguredWorldJoinResult? Join;public NewConfiguredWorldPosition? Position;public NewOrdinaryPlayerLifeState? Life;readonly Dictionary<uint,NewConfiguredEntityState> entities=[];readonly Dictionary<long,NewTalkFamilyReply> replies=[];
  Wire(TcpClient c,string b){client=c;stream=c.GetStream();binding=b;}
  public static async Task<Wire> Connect(int port,string token,NewConfiguredWorldCatalog catalog,NewConfiguredNpcSourceCatalog npc,string policy,string binding,string normalIdentity,CancellationToken ct,bool negotiate=true,bool motion=false)
  {
   var client=new TcpClient(){NoDelay=true};await client.ConnectAsync(IPAddress.Loopback,port,ct);var w=new Wire(client,binding);w.nav=catalog;
   var request=new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"normal-quest","normal-quest",catalog.IdentitySha256,token,npc.IdentitySha256,policy,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredManualLevelProtocol.Mode){DefaultGenericBindingIdentity=negotiate?normalIdentity:null,OrdinaryMotionMode=motion?NewConfiguredOrdinaryMotionTransport.Mode:null};
   using(var json=JsonDocument.Parse(JsonSerializer.SerializeToUtf8Bytes(request,NewConfiguredWorldContract.Json)))w.SentMotionField=json.RootElement.TryGetProperty("ordinaryMotionMode",out _);
   await FrameCodec.WriteJsonAsync(w.stream,NewConfiguredWorldContract.JoinRequest,request,ct);
   await w.Until(()=>w.Join?.Accepted==true&&w.Life is not null&&w.fullPose,ct);return w;
  }
  static T Read<T>(Packet p)=>JsonSerializer.Deserialize<T>(p.Payload,NewConfiguredWorldContract.Json)??throw new Exception("empty");
  public async Task Until(Func<bool> done,CancellationToken ct)
  {
   while(!done())
   {
    ct.ThrowIfCancellationRequested();pendingRead??=FrameCodec.ReadAsync(stream,ct);if(await Task.WhenAny(pendingRead,Task.Delay(25,ct))!=pendingRead)continue;var p=await pendingRead??throw new Exception("closed");pendingRead=null;switch(p.Opcode)
    {
     case NewConfiguredWorldContract.JoinResult:using(var doc=JsonDocument.Parse(p.Payload)){HasDefaultBindingField=doc.RootElement.TryGetProperty("defaultGenericBindingIdentity",out _);HasMotionField=doc.RootElement.TryGetProperty("ordinaryMotionMode",out _);}Join=Read<NewConfiguredWorldJoinResult>(p);if(!Join.Accepted)throw new Exception(Join.Code);Position=Join.Position;break;
     case NewConfiguredWorldContract.Roster:var r=Read<NewConfiguredWorldRosterPage>(p);if(r.Page==0)entities.Clear();foreach(var e in r.Entities)entities[e.Entity.EntityId]=e;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(r.MapEpoch,r.Page),ct);break;
     case NewConfiguredOrdinaryMotionTransport.Frame:var motion=NewConfiguredOrdinaryMotionTransport.Decode(p.Payload);Motion.Add(motion);if(motion.Phase==NewConfiguredMotionPhase.Died)DiedAfterLife&=Life?.Hp==0;Console.WriteLine("MOTION "+JsonSerializer.Serialize(motion));if(motion.Phase!=NewConfiguredMotionPhase.Active)TerminalsMatched&=Position is not null&&Position.ClientMapId==motion.Owner.MapId&&Position.MapEpoch==motion.Owner.MapEpoch&&Position.Revision==motion.WorldRevision&&Position.X==motion.X&&Position.Z==motion.Z;break;
     case NewConfiguredWorldContract.State:Position=Read<NewConfiguredWorldState>(p).Position;break;
     case NewConfiguredOrdinaryPoseProtocol.State:var pose=Read<NewOrdinaryMonsterPosePage>(p);if(pose.Page==pose.Pages-1){poseWorld=pose.WorldRevision;poseRevision=pose.PoseRevision;poseCombat=pose.CombatRevision;fullPose=true;}break;
     case NewConfiguredAll31CombatProtocol.HealthPage:var hp=Read<NewConfiguredAll31HealthPage>(p);if(hp.Page==0)health.Clear();foreach(var h in hp.Rows)health[h.EntityId]=h;combatRevision=hp.CombatRevision;break;
     case NewConfiguredAll31CombatProtocol.Result:var ar=Read<NewConfiguredAll31AttackResult>(p);attacks[ar.RequestSequence]=ar;Console.WriteLine($"ATTACK {ar.RequestSequence} {ar.Code}");break;
     case NewConfiguredKillTaskTransport.Reply:var kr=NewConfiguredKillTask.DecodeReply(p.Payload);kills[kr.RequestId]=kr;Console.WriteLine($"KILL {kr.RequestId} {kr.Status} {kr.Code}");break;
     case NewConfiguredOrdinaryPlayerLifeProtocol.State:var lifeMessage=Read<NewOrdinaryPlayerLifeMessage>(p);Life=lifeMessage.State;if(lifeMessage.Code=="Damaged")LastDamageAt=Environment.TickCount64;break;
     case NewConfiguredManualLevelProtocol.State:
     case NewConfiguredManualLevelProtocol.Reply:var manual=Read<NewManualLevelReply>(p);manualReplies[manual.RequestId]=manual;Console.WriteLine($"MANUAL {manual.RequestId} {manual.Accepted} {manual.Code}");break;
     case NewConfiguredTalkFamily.Reply:var reply=NewConfiguredTalkFamily.DecodeReply(p.Payload);replies[reply.RequestId]=reply;Console.WriteLine($"QUEST {reply.RequestId} {reply.Status} {reply.Code}");break;
     case NewConfiguredWorldContract.Rejected:throw new Exception("host reject:"+Read<NewConfiguredWorldRejected>(p).Code);
    }
   }
  }
  public async Task ReviveAtEntry(CancellationToken ct){var before=Life!;Check("natural death before real revive",before.Hp==0);fullPose=false;await FrameCodec.WriteJsonAsync(stream,NewConfiguredOrdinaryPlayerLifeProtocol.Revive,new NewOrdinaryPlayerLifeRevive(1,NewConfiguredOrdinaryPlayerLifeProtocol.Mode,++reviveSequence,before.Scope,Position!.Revision,before.LifeSequence,before.HealthRevision,before.DeathNonce),ct);await Until(()=>Life!.LifeSequence>before.LifeSequence&&Life.Hp==100&&Position!.MapEpoch>before.Scope.MapEpoch&&fullPose&&poseWorld==Position.Revision,ct);Check("actual revive entry complete and alive",Life!.Hp==100);}
  public async Task AttackOnce(uint id,CancellationToken ct){await Until(()=>health.ContainsKey(id)&&poseWorld==Position!.Revision&&poseCombat==combatRevision,ct);var t=health[id];var p=Position!;long seq=++attackSequence;await FrameCodec.WriteJsonAsync(stream,NewConfiguredAll31CombatProtocol.Attack,new NewConfiguredAll31Attack(1,seq,p.ClientMapId,p.MapEpoch,p.Revision,id,t.Generation,t.TargetRevision){RuntimePoseRevision=poseRevision},ct);await Until(()=>attacks.ContainsKey(seq),ct);Check("one legitimate actual runtime-pose attack activates retaliator",attacks[seq].Code=="Committed");}
  public async Task BeginMove(double x,double z,CancellationToken ct){var p=Position!;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(p.MapEpoch,p.Revision,x,z),ct);await Until(()=>Position!.Revision>p.Revision&&Motion.LastOrDefault() is{} m&&m.WorldRevision==Position.Revision&&m.Phase==NewConfiguredMotionPhase.Active,ct);}
  public async Task Move(double x,double z,CancellationToken ct){var p=Position!;var route=nav.FindAuthoritativePath(p.ClientMapId,p.X,p.Z,x,z)??throw new Exception("fixture native path missing");var goal=route[^1];if(p.X==goal.X&&p.Z==goal.Z)return;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(p.MapEpoch,p.Revision,x,z),ct);await Until(()=>Position!.Revision>p.Revision&&Position.X==goal.X&&Position.Z==goal.Z&&poseWorld==Position.Revision,ct);}
  public async Task<NewManualLevelReply> Manual(NewManualLevelOperation operation,CancellationToken ct,Guid capability=default){var p=Position!;long id=++manualSequence;await FrameCodec.WriteJsonAsync(stream,NewConfiguredManualLevelProtocol.Action,new NewManualLevelRequest(1,id,p.ClientMapId,p.MapEpoch,p.Revision,operation,capability),ct);await Until(()=>manualReplies.ContainsKey(id),ct);return manualReplies[id];}
  public async Task Travel(uint target,CancellationToken ct){var p=Position!;fullPose=false;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(p.MapEpoch,p.Revision,$"NEW-guide:{p.ClientMapId}:{target}"),ct);await Until(()=>Position!.ClientMapId==target&&Position.MapEpoch>p.MapEpoch&&fullPose&&Life!.Scope.MapEpoch==Position.MapEpoch,ct);}
  async Task<NewTalkFamilyReply> Send(NewTalkFamilyRequest request,CancellationToken ct){replies.Remove(request.RequestId);await FrameCodec.WriteJsonAsync(stream,NewConfiguredTalkFamily.Request,request,ct);await Until(()=>replies.ContainsKey(request.RequestId),ct);return replies[request.RequestId];}
  public Task<NewTalkFamilyReply> Inspect(NewTalkFamilyNpc n,CancellationToken ct){var p=Position!;var id=n.Identity;var e=entities[(uint)id.EntityId];return Send(new(1,NewConfiguredTalkFamily.Mode,binding,1204,++sequence,NewTalkFamilyOperation.Inspect,new(1204,Life!.Scope.CharacterId,Life.Scope.ConnectionGeneration,p.ClientMapId,p.MapEpoch,p.Revision,(uint)id.EntityId,id.SpawnId,id.PrototypeId,e.Generation,id.SourceSha256,-1,"")),ct);}
  public Task<NewTalkFamilyReply> Execute(NewTalkFamilyReply reply,CancellationToken ct)=>Send(new(1,NewConfiguredTalkFamily.Mode,binding,1204,++sequence,NewTalkFamilyOperation.Execute,reply.Scope!,reply.Capability!.Action,reply.Capability.Token),ct);
  public Task<NewTalkFamilyReply> Acknowledge(NewTalkFamilyReply reply,CancellationToken ct){var p=reply.Page!;return Send(new(1,NewConfiguredTalkFamily.Mode,binding,1204,++sequence,NewTalkFamilyOperation.Acknowledge,reply.Scope!,"Talk",DeliveryId:p.DeliveryId,ConditionIndex:p.ConditionIndex,GroupId:p.GroupId,DialogueId:p.DialogueId,PageIndex:p.Index,CompletionNonce:p.CompletionNonce),ct);}
  async Task<NewKillTaskReply> SendKill(NewKillTaskRequest r,CancellationToken ct){await FrameCodec.WriteJsonAsync(stream,NewConfiguredKillTaskTransport.Request,r,ct);await Until(()=>kills.ContainsKey(r.RequestId),ct);return kills[r.RequestId];}
  public Task<NewKillTaskReply> InspectKill(NewKillTaskNpc n,string identity,CancellationToken ct){var p=Position!;var id=n.Identity;var e=entities[(uint)id.EntityId];return SendKill(new(1,NewConfiguredKillTask.Mode,identity,1205,++sequence,NewKillTaskOperation.Inspect,new(1205,Life!.Scope.CharacterId,Life.Scope.ConnectionGeneration,p.ClientMapId,p.MapEpoch,p.Revision,(uint)id.EntityId,id.SpawnId,id.PrototypeId,e.Generation,id.SourceSha256,-1,"")),ct);}
  public Task<NewKillTaskReply> ExecuteKill(NewKillTaskReply r,string identity,CancellationToken ct)=>SendKill(new(1,NewConfiguredKillTask.Mode,identity,1205,++sequence,NewKillTaskOperation.Execute,r.Scope!,r.Capability!.Action,r.Capability.Token),ct);
  public async Task InvalidTalkInspectsPreserveKill(NewKillTaskReply valid,NewTalkFamilyNpc n,CancellationToken ct){var p=Position!;var id=n.Identity;var row=entities[(uint)id.EntityId];var scope=new NewTalkFamilyScope(1204,Life!.Scope.CharacterId,Life.Scope.ConnectionGeneration,p.ClientMapId,p.MapEpoch,p.Revision,(uint)id.EntityId,id.SpawnId,id.PrototypeId,row.Generation,id.SourceSha256,valid.Scope!.RootRevision,valid.Scope.RootSha256);var cases=new[]{scope with{QuestId=999999},scope with{RootRevision=scope.RootRevision-1},scope with{SpawnId=scope.SpawnId+1},scope with{Generation=scope.Generation+1}};foreach(var wrong in cases){var r=await Send(new(1,NewConfiguredTalkFamily.Mode,binding,wrong.QuestId,++sequence,NewTalkFamilyOperation.Inspect,wrong),ct);Check("invalid same-owner Talk Inspect rejected while Kill cap held",r.Status=="Rejected");}var replay=await Send(new(1,NewConfiguredTalkFamily.Mode,binding,1204,1,NewTalkFamilyOperation.Inspect,scope),ct);Check("replayed Talk Inspect rejected while Kill cap held",replay.Status=="Rejected");}
  async Task Revive(double x,double z,CancellationToken ct){var before=Life!;Check("natural death before real revive",before.Hp==0);fullPose=false;await FrameCodec.WriteJsonAsync(stream,NewConfiguredOrdinaryPlayerLifeProtocol.Revive,new NewOrdinaryPlayerLifeRevive(1,NewConfiguredOrdinaryPlayerLifeProtocol.Mode,++reviveSequence,before.Scope,Position!.Revision,before.LifeSequence,before.HealthRevision,before.DeathNonce),ct);await Until(()=>Life!.LifeSequence>before.LifeSequence&&Life.Hp==100&&Position!.MapEpoch>before.Scope.MapEpoch&&fullPose&&poseWorld==Position.Revision,ct);Check("actual revive entry complete and alive",Life!.Hp==100);await Move(x,z,ct);}
  public async Task Kill(uint id,double x,double z,CancellationToken ct){while(true){await Until(()=>Life!.Hp==0||Environment.TickCount64>=nextAttackAt,ct);if(Life!.Hp==0)await Revive(x,z,ct);await Until(()=>health.ContainsKey(id)&&poseWorld==Position!.Revision&&poseCombat==combatRevision,ct);var target=health[id];if(target.Hp==0)return;var p=Position!;long request=++attackSequence;await FrameCodec.WriteJsonAsync(stream,NewConfiguredAll31CombatProtocol.Attack,new NewConfiguredAll31Attack(1,request,p.ClientMapId,p.MapEpoch,p.Revision,id,target.Generation,target.TargetRevision){RuntimePoseRevision=poseRevision},ct);await Until(()=>attacks.ContainsKey(request),ct);Check("actual attack committed",attacks[request].Code=="Committed");nextAttackAt=Environment.TickCount64+800;await Until(()=>health.TryGetValue(id,out var row)&&row.Hp==target.Hp-25&&poseCombat==combatRevision,ct);if(health[id].Hp==0)return;}}
  public void Dispose()=>client.Dispose();
 }
}
