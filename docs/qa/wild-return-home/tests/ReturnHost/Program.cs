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
 static double Distance(double x,double z,double tx,double tz)=>Math.Sqrt((x-tx)*(x-tx)+(z-tz)*(z-tz));
 static async Task Main(string[] args)
 {
 string stage=Path.GetFullPath(args[0]),dir=Path.GetFullPath(args[1]),maps=Path.GetFullPath(args[2]),mode=args[3];Check("fresh real root",!Directory.Exists(dir));Check("bounded branch",mode is "other" or "same" or "scope" or "returnSame" or "reconnect");
 string config=Path.Combine(stage,"config/new-configured-world");var startup=NewDefaultGenericQuestStartup.LoadGuide1206(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
 var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(stage,"config/configured-world/maps.NEW168-170.v1.json"),maps,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);var npcs=startup.NpcSource;
 var portals=population.AllEntities.Where(e=>e.IsPortal).Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1));var travel=new NewConfiguredWorldTravel(catalog,portals,true);
 using var save=new NewConfiguredManualLevelWorldSave(dir,catalog,3,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,npcs.IdentitySha256,startup,OrdinaryGenericFreshCreationPolicy.CreateNamed("ReturnPilot",2),NewConfiguredOrdinaryProximityPolicy.Pilot);
 using var cancel=new CancellationTokenSource(TimeSpan.FromSeconds(120));var reserve=new TcpListener(IPAddress.Loopback,0);reserve.Start();int port=((IPEndPoint)reserve.LocalEndpoint).Port;reserve.Stop();var host=NewConfiguredWorldHost.RunAsync(port,catalog,population,travel,save,cancel.Token,npcs,false,false);
 try{
 string token=File.ReadAllText(Path.Combine(dir,NewConfiguredManualLevelWorldSave.TokenFile)).Trim();
 using var initial=await Wire.Connect(port,token,catalog,npcs,save.Policy.Sha256,startup.Binding.Identity,startup.Identity,cancel.Token);var wire=initial;
 var entry=catalog.Entry(3);var a=population.AllEntities.Single(e=>e.EntityId==100013634);var b=population.AllEntities.Single(e=>e.EntityId==100046250);
 double dx=entry.X-a.X,dz=entry.Z-a.Z,len=Math.Sqrt(dx*dx+dz*dz);var approach=(X:a.X+5*dx/len,Z:a.Z+5*dz/len);
 await wire.Move(approach.X,approach.Z,cancel.Token);await wire.Until(()=>wire.Ready&&wire.Life!.Hp<100,cancel.Token);
 Check("zero player attack genuine automatic first damage",wire.AttackCount==0&&wire.Life!.Hp==75&&wire.MonsterHp(a.EntityId)==100);
 if(mode=="same")
 {
  var pose=wire.CapturePose(a.EntityId);await wire.Move(pose.X,pose.Z,cancel.Token);
  await wire.Until(()=>wire.Ready&&wire.Poses.TryGetValue(a.EntityId,out var contact)&&!contact.Moving,cancel.Token);await wire.Idle(250,cancel.Token);await wire.AttackOnce(a.EntityId,cancel.Token);
  await wire.Move(entry.X,entry.Z,cancel.Token);await wire.Idle(2500,cancel.Token);await wire.Until(()=>wire.Ready,cancel.Token);var stopped=wire.CapturePose(a.EntityId);
  Check("manual positive hit disarms return without healing",wire.MonsterHp(a.EntityId)==75&&!stopped.Moving&&Distance(stopped.X,stopped.Z,a.X,a.Z)>.01);
  int hp=wire.Life!.Hp;await wire.Idle(800,cancel.Token);await wire.Until(()=>wire.Ready,cancel.Token);Check("manual leash remains stationary and no extra damage",wire.CapturePose(a.EntityId)==stopped&&wire.Life!.Hp==hp);
 }
 else
 {
  Check("original B beyond A leash and not pilot",b.PrototypeId==1181&&Distance(b.X,b.Z,a.X,a.Z)>12);
  if(mode=="returnSame")await wire.Move(a.X+12.05*dx/len,a.Z+12.05*dz/len,cancel.Token);else await wire.Move(b.X,b.Z,cancel.Token);var at=wire.CapturePose(a.EntityId);double before=Distance(at.X,at.Z,a.X,a.Z);
  await wire.Until(()=>wire.Ready&&wire.Poses.TryGetValue(a.EntityId,out var pose)&&pose.Moving&&Distance(pose.X,pose.Z,a.X,a.Z)<before-.01,cancel.Token);
  var returning=wire.CapturePose(a.EntityId);Check("A genuinely returning while player outside12",Distance(wire.Position!.X,wire.Position.Z,a.X,a.Z)>12&&Distance(returning.X,returning.Z,a.X,a.Z)>.1);
  if(mode=="other")
  {
   await wire.AttackOnce(b.EntityId,cancel.Token);await wire.Until(()=>wire.Ready&&wire.Poses.TryGetValue(a.EntityId,out var stoppedPose)&&!stoppedPose.Moving,cancel.Token);var stopped=wire.CapturePose(a.EntityId);
   Check("hit B flushes bounded terminal stop for A",Distance(stopped.X,stopped.Z,a.X,a.Z)>.0001&&wire.MonsterHp(a.EntityId)==100&&wire.MonsterHp(b.EntityId)==75);
   await wire.Idle(1600,cancel.Token);await wire.Until(()=>wire.Ready,cancel.Token);Check("cancelled A no permanent Moving or continued return",wire.CapturePose(a.EntityId)==stopped&&wire.LifeMessages.Any(m=>m.Damage?.AttackerEntityId==b.EntityId));
  }
  else if(mode=="returnSame")
  {
   double d=Distance(returning.X,returning.Z,a.X,a.Z);double ownerHome=Distance(wire.Position!.X,wire.Position.Z,a.X,a.Z);
   double intercept=2*d-ownerHome+.2;Check("real return intercept exists before home",intercept>.3&&intercept<d);
   await wire.Move(a.X+(returning.X-a.X)*intercept/d,a.Z+(returning.Z-a.Z)*intercept/d,cancel.Token);
   var beforeHit=wire.CapturePose(a.EntityId);Check("same-target hit is sampled during real return not after home",beforeHit.Moving&&Distance(beforeHit.X,beforeHit.Z,a.X,a.Z)>.0001&&Distance(wire.Position!.X,wire.Position.Z,beforeHit.X,beforeHit.Z)<=1.5);
   await wire.AttackOnce(a.EntityId,cancel.Token);await wire.Until(()=>wire.Ready&&wire.LifeMessages.Any(m=>m.Damage?.AttackerEntityId==a.EntityId&&m.State.Hp<75),cancel.Token);
   Check("return target becomes new manual retaliation without heal",wire.MonsterHp(a.EntityId)==75&&Distance(wire.CapturePose(a.EntityId).X,wire.CapturePose(a.EntityId).Z,a.X,a.Z)>.0001);
  }
  else if(mode=="reconnect")
  {
   long oldConnection=wire.Life!.Scope.ConnectionGeneration;wire.Dispose();
   using var resumed=await Wire.Connect(port,token,catalog,npcs,save.Policy.Sha256,startup.Binding.Identity,startup.Identity,cancel.Token);await resumed.Idle(1000,cancel.Token);
   var cold=resumed.CapturePose(a.EntityId);Check("direct disconnect while returning retires old intent; existing Resume source reset",resumed.Life!.Scope.ConnectionGeneration>oldConnection&&Distance(cold.X,cold.Z,a.X,a.Z)<=.0001&&!cold.Moving&&resumed.MonsterHp(a.EntityId)==100);
  }
  else
  {
   long epoch=wire.Position!.MapEpoch;await wire.Travel(25,cancel.Token);await wire.Travel(3,cancel.Token);await wire.Idle(1000,cancel.Token);await wire.Until(()=>wire.Ready,cancel.Token);
   var reset=wire.CapturePose(a.EntityId);Check("actual epoch retirement no old return writes; existing Resume source pose",wire.Position!.MapEpoch>epoch&&Distance(reset.X,reset.Z,a.X,a.Z)<=.0001&&!reset.Moving&&wire.MonsterHp(a.EntityId)==100);
   wire.Dispose();using var resumed=await Wire.Connect(port,token,catalog,npcs,save.Policy.Sha256,startup.Binding.Identity,startup.Identity,cancel.Token);await resumed.Idle(1000,cancel.Token);await resumed.Until(()=>resumed.Ready,cancel.Token);
   var cold=resumed.CapturePose(a.EntityId);Check("same character reconnect does not restore return intent",Distance(cold.X,cold.Z,a.X,a.Z)<=.0001&&!cold.Moving&&resumed.MonsterHp(a.EntityId)==100);
  }
 }
 var root=save.Aggregate.Read();Check("no XP tasks rewards created by return",root.TotalExperience==0&&root.GenericRoot!.Transaction.After.Quests.Length==0&&root.GenericRoot.Transaction.After.GuideVisits.Length==0);
 }finally{cancel.Cancel();try{await host;}catch(OperationCanceledException){}}
 Console.WriteLine($"PASS TOTAL {checks} ACTUAL_HOST_RETURN_{mode.ToUpperInvariant()}_NOT_MAIN");
 }
 sealed class Wire:IDisposable
 {
  readonly TcpClient client;readonly NetworkStream stream;readonly NewConfiguredWorldCatalog nav;
  Task<Packet?>? pending;long attackSequence,poseRevision,poseWorld=-1,poseCombat,combatRevision;bool poseReady,healthReady;
  Dictionary<uint,NewOrdinaryMonsterPoseRow> poseBuild=[];Dictionary<uint,NewConfiguredAll31HealthRow> healthBuild=[];
  NewOrdinaryMonsterPosePage? poseHeader,poseCompleted;NewConfiguredAll31HealthPage? healthHeader,healthCompleted;int expectedPosePage,expectedHealthPage;
  Dictionary<uint,NewConfiguredAll31HealthRow> health=[];readonly Dictionary<long,NewConfiguredAll31AttackResult> attacks=[];
  public Dictionary<uint,NewOrdinaryMonsterPoseRow> Poses{get;private set;}=[];
  public readonly List<NewOrdinaryPlayerLifeMessage> LifeMessages=[];public int AttackCount;
  public NewConfiguredWorldPosition? Position;public NewOrdinaryPlayerLifeState? Life;public NewConfiguredWorldJoinResult? Join;
  public bool Ready=>poseReady&&healthReady&&Position is not null&&Life is not null&&poseCompleted is not null&&healthCompleted is not null&&poseWorld==Position.Revision&&poseCombat==combatRevision&&
   poseCompleted.MapId==Position.ClientMapId&&poseCompleted.RuntimeMapId==Position.RuntimeMapId&&poseCompleted.MapEpoch==Position.MapEpoch&&poseCompleted.InstanceId==Life.Scope.InstanceId&&poseCompleted.CharacterId==Life.Scope.CharacterId&&poseCompleted.ConnectionGeneration==Life.Scope.ConnectionGeneration&&Life.Scope.MapEpoch==Position.MapEpoch&&
   healthCompleted.MapId==Position.ClientMapId&&healthCompleted.RuntimeMapId==Position.RuntimeMapId&&healthCompleted.MapEpoch==Position.MapEpoch&&healthCompleted.WorldRevision==Position.Revision&&healthCompleted.CombatInstanceId==poseCompleted.InstanceId;
  Wire(TcpClient client,NewConfiguredWorldCatalog nav){this.client=client;stream=client.GetStream();this.nav=nav;}
  public static async Task<Wire> Connect(int port,string token,NewConfiguredWorldCatalog catalog,NewConfiguredNpcSourceCatalog npc,string policy,string binding,string normalIdentity,CancellationToken ct)
  {
   var tcp=new TcpClient(){NoDelay=true};await tcp.ConnectAsync(IPAddress.Loopback,port,ct);var w=new Wire(tcp,catalog);
   await FrameCodec.WriteJsonAsync(w.stream,NewConfiguredWorldContract.JoinRequest,new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"normal-quest","normal-quest",catalog.IdentitySha256,token,npc.IdentitySha256,policy,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredManualLevelProtocol.Mode){DefaultGenericBindingIdentity=normalIdentity},ct);
   await w.Until(()=>w.Join?.Accepted==true&&w.Life is not null&&w.Ready,ct);return w;
  }
  static T Read<T>(Packet p)=>JsonSerializer.Deserialize<T>(p.Payload,NewConfiguredWorldContract.Json)??throw new Exception("empty");
  public async Task Until(Func<bool> done,CancellationToken ct)
  {
   while(!done())
   {
    ct.ThrowIfCancellationRequested();pending??=FrameCodec.ReadAsync(stream,ct);if(await Task.WhenAny(pending,Task.Delay(25,ct))!=pending)continue;var p=await pending??throw new Exception("closed");pending=null;
    switch(p.Opcode)
    {
     case NewConfiguredWorldContract.JoinResult:Join=Read<NewConfiguredWorldJoinResult>(p);if(!Join.Accepted)throw new Exception(Join.Code);Position=Join.Position;break;
     case NewConfiguredWorldContract.Roster:var roster=Read<NewConfiguredWorldRosterPage>(p);await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(roster.MapEpoch,roster.Page),ct);break;
     case NewConfiguredWorldContract.State:Position=Read<NewConfiguredWorldState>(p).Position;break;
     case NewConfiguredOrdinaryPoseProtocol.State:
      var pose=Read<NewOrdinaryMonsterPosePage>(p);NewConfiguredOrdinaryPoseProtocol.Validate(pose);var normalizedPose=pose with{Page=0,Rows=Array.Empty<NewOrdinaryMonsterPoseRow>()};
      if(pose.Page==0){poseReady=false;poseBuild=pose.Full?[]:new(Poses);poseHeader=normalizedPose;expectedPosePage=0;}
      if(poseHeader!=normalizedPose||pose.Page!=expectedPosePage++)throw new Exception("QA inconsistent pose page group");
      foreach(var row in pose.Rows)poseBuild[row.EntityId]=row;
      if(pose.Page==pose.Pages-1){if(poseBuild.Count!=pose.Total)throw new Exception("QA incomplete pose snapshot");Poses=poseBuild;poseCompleted=poseHeader;poseWorld=pose.WorldRevision;poseRevision=pose.PoseRevision;poseCombat=pose.CombatRevision;poseReady=true;}break;
     case NewConfiguredAll31CombatProtocol.HealthPage:
      var hp=Read<NewConfiguredAll31HealthPage>(p);var normalizedHealth=hp with{Page=0,Rows=Array.Empty<NewConfiguredAll31HealthRow>()};
      if(hp.Page==0){healthReady=false;healthBuild=[];healthHeader=normalizedHealth;expectedHealthPage=0;}
      if(healthHeader!=normalizedHealth||hp.Page!=expectedHealthPage++)throw new Exception("QA inconsistent health page group");
      foreach(var row in hp.Rows)healthBuild[row.EntityId]=row;
      if(hp.Page==hp.Pages-1){if(healthBuild.Count!=hp.TotalRows)throw new Exception("QA incomplete health snapshot");health=healthBuild;healthCompleted=healthHeader;combatRevision=hp.CombatRevision;healthReady=true;}break;
     case NewConfiguredAll31CombatProtocol.Result:var ar=Read<NewConfiguredAll31AttackResult>(p);attacks[ar.RequestSequence]=ar;Console.WriteLine($"ATTACK {ar.RequestSequence} {ar.Code}");break;
     case NewConfiguredOrdinaryPlayerLifeProtocol.State:var life=Read<NewOrdinaryPlayerLifeMessage>(p);LifeMessages.Add(life);Life=life.State;break;
     case NewConfiguredWorldContract.Rejected:throw new Exception("Host rejected:"+Read<NewConfiguredWorldRejected>(p).Code);
    }
   }
  }
  public NewOrdinaryMonsterPoseRow CapturePose(uint id)=>Ready&&Poses.TryGetValue(id,out var p)?p:throw new Exception("QA complete pose snapshot required");
  public int MonsterHp(uint id)=>Ready&&health.TryGetValue(id,out var h)?h.Hp:throw new Exception("QA complete health snapshot required");
  public Task Idle(int ms,CancellationToken ct){long until=Environment.TickCount64+ms;return Until(()=>Environment.TickCount64>=until&&Ready,ct);}
  public async Task AttackOnce(uint id,CancellationToken ct)
  {
   await Until(()=>Ready&&health.ContainsKey(id),ct);var h=health[id];var p=Position!;long request=++attackSequence;AttackCount++;
   await FrameCodec.WriteJsonAsync(stream,NewConfiguredAll31CombatProtocol.Attack,new NewConfiguredAll31Attack(1,request,p.ClientMapId,p.MapEpoch,p.Revision,id,h.Generation,h.TargetRevision){RuntimePoseRevision=poseRevision},ct);
   await Until(()=>attacks.ContainsKey(request),ct);Check("actual nonlethal player Attack committed",attacks[request].Code=="Committed");
   await Until(()=>Ready&&health.TryGetValue(id,out var next)&&next.Generation==h.Generation&&next.TargetRevision>h.TargetRevision&&next.Hp==h.Hp-25,ct);
  }
  public async Task Move(double x,double z,CancellationToken ct)
  {
   await Until(()=>Ready,ct);var p=Position!;var path=nav.FindAuthoritativePath(p.ClientMapId,p.X,p.Z,x,z)??throw new Exception("fixture native path missing");var goal=path[^1];if(p.X==goal.X&&p.Z==goal.Z)return;
   await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(p.MapEpoch,p.Revision,x,z),ct);
   await Until(()=>Ready&&Position!.Revision>p.Revision&&Position.X==goal.X&&Position.Z==goal.Z,ct);
  }
  public async Task Travel(uint map,CancellationToken ct)
  {
   await Until(()=>Ready,ct);var p=Position!;poseReady=false;
   await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.TravelRequest,new NewConfiguredWorldTravelRequest(p.MapEpoch,p.Revision,$"NEW-guide:{p.ClientMapId}:{map}"),ct);
   await Until(()=>Ready&&Position!.ClientMapId==map&&Position.MapEpoch>p.MapEpoch&&Life!.Scope.MapEpoch==Position.MapEpoch,ct);
  }
  public void Dispose()=>client.Dispose();
 }
}
