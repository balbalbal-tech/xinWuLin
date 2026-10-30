using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;

static class Program
{
 static int checks;
 static void Check(bool v,string name){if(!v)throw new Exception(name);Console.WriteLine($"PASS {++checks} {name}");}
 static async Task<int> Main(string[] args)
 {
  string stage=Path.GetFullPath(args[0]),fresh=Path.GetFullPath(args[1]);
  string maps=args.Length>2?Path.GetFullPath(args[2]):Path.Combine(stage,"client/assets/maps");
  Check(!Directory.Exists(fresh),"fresh save only");
  var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(stage,"config/configured-world/maps.NEW168-170.v1.json"),maps,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
  var population=NewConfiguredPopulationCatalog.Load(Path.Combine(stage,"config/new-configured-world/population.packed.v1.json"),true);
  var npcs=NewConfiguredNpcSourceCatalog.Load(Path.Combine(stage,"config/new-configured-world/npc-readonly-source.v1.json.gz"));
  var registry=All31Registry.LoadFile(Path.Combine(stage,"config/new-configured-world/all31-monster-registry.v1.json"));
  Check(catalog.PlayableMaps.Count==31,"actual 31-map catalog no Field subset");
  var monster=registry.Monsters[100013155];
  double goalX=-40.242801666259766,goalZ=-16.936598000340762;
  Check(monster.MapId==1&&NewConfiguredOrdinaryReactionSource.Eligible(monster),"real map1 eligible source");
  Check(!catalog.ContainsSegment(1,monster.X,monster.Z,goalX,goalZ),"real obstacle blocks direct source-to-goal");
  var entry=catalog.Entry(1);(double X,double Z)? approach=null;
  for(int i=0;i<24;i++)
  {
   double a=i*Math.PI/12,x=monster.X+Math.Cos(a)*.8,z=monster.Z+Math.Sin(a)*.8;
   if(catalog.ContainsSegment(1,monster.X,monster.Z,x,z)&&catalog.FindAuthoritativePath(1,entry.X,entry.Z,x,z) is not null&&catalog.FindAuthoritativePath(1,x,z,goalX,goalZ) is not null){approach=(x,z);break;}
  }
  Check(approach.HasValue,"real approach and escape path exist");var chosen=approach!.Value;
  Console.WriteLine($"CANDIDATE map={monster.MapId} entity={monster.EntityId} source=({monster.X},{monster.Z}) approach=({chosen.X},{chosen.Z}) goal=({goalX},{goalZ})");
  var originals=population.AllEntities.Where(e=>e.IsPortal).Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1));
  var travel=new NewConfiguredWorldTravel(catalog,originals,true);
  using var save=new NewConfiguredManualLevelWorldSave(fresh,catalog,monster.MapId,Path.Combine(stage,"config/new-configured-world/quest1201-new-policy.v1.json"),Path.Combine(stage,"config/new-configured-world/all31-monster-registry.v1.json"),population.IdentitySha256,npcs.IdentitySha256);
  Check(save.Aggregate.Read().PlayerLife?.Hp==100,"new durable player HP100");
  using var cancel=new CancellationTokenSource(TimeSpan.FromSeconds(90));
  var reserve=new TcpListener(IPAddress.Loopback,0);reserve.Start();int port=((IPEndPoint)reserve.LocalEndpoint).Port;reserve.Stop();
  var host=NewConfiguredWorldHost.RunAsync(port,catalog,population,travel,save,cancel.Token,npcs,false,false);
  string token=File.ReadAllText(Path.Combine(fresh,NewConfiguredManualLevelWorldSave.TokenFile)).Trim();
  Wire? wire=null;
  try
  {
   wire=await Wire.Connect(port,token,catalog,population,npcs,save.Policy.Sha256,cancel.Token);
   Check(wire.Join!.OrdinaryPoseMode==NewConfiguredOrdinaryPoseProtocol.Mode&&wire.Join.FieldAiMode is null,"63057 negotiated ordinary not Field");
   Check(wire.PoseRevision==1&&wire.Poses.Count==wire.Health.Count,"full pose matches full health candidates");
   Check(wire.Poses[monster.EntityId].X==monster.X&&wire.Poses[monster.EntityId].Z==monster.Z,"first full source idle");
   await wire.Move(chosen.X,chosen.Z,cancel.Token);
   Check(wire.Position!.Revision>1&&wire.PoseWorldRevision==wire.Position.Revision,"move health and pose rebound same world revision");
   long poseBefore=wire.PoseRevision;await wire.Attack(1,monster.EntityId,poseBefore,cancel.Token);
   Check(wire.Results[1].Code=="Committed","actual wire attack committed using current pose");
   await wire.Until(()=>wire.Health.TryGetValue(monster.EntityId,out var target75)&&target75.Hp==75&&wire.PoseCombatRevision==wire.CombatRevision,cancel.Token);
   Check(monster.Respawn,"source permits natural respawn");
   for(long hit=2;hit<=3;hit++)
   {
    long readyAt=Environment.TickCount64+800;
    await wire.Until(()=>Environment.TickCount64>=readyAt,cancel.Token); // keep consuming authoritative pose while cooldown elapses
    await wire.Attack(hit,monster.EntityId,wire.PoseRevision,cancel.Token);
    Check(wire.Results[hit].Code=="Committed","legal cooldown pre-hit "+hit);
    int expected=100-(int)hit*25;
    await wire.Until(()=>wire.Health.TryGetValue(monster.EntityId,out var row)&&row.Hp==expected&&wire.PoseCombatRevision==wire.CombatRevision,cancel.Token);
   }
   Check(wire.Life!.Hp>0&&wire.Health[monster.EntityId].Hp==25,"real three hits leave live owner and target25");
   wire.Track=monster.EntityId;wire.Nav=catalog;wire.HomeX=monster.X;wire.HomeZ=monster.Z;wire.Previous=wire.Poses[monster.EntityId];
   await wire.Move(goalX,goalZ,cancel.Token);
   using var reach=CancellationTokenSource.CreateLinkedTokenSource(cancel.Token);reach.CancelAfter(TimeSpan.FromSeconds(20));
   await wire.Until(()=>wire.Poses.TryGetValue(monster.EntityId,out var pose)&&pose.Moving&&
    Math.Sqrt((pose.X-goalX)*(pose.X-goalX)+(pose.Z-goalZ)*(pose.Z-goalZ)) is >1.2 and <=1.5&&
    catalog.ContainsSegment(1,pose.X,pose.Z,goalX,goalZ),reach.Token);
   var livePose=wire.Poses[monster.EntityId];long lethalPose=wire.PoseRevision;
   Check(livePose.Moving,"fourth strike begins against actual moving route pose");
   Console.WriteLine($"MOVING_LETHAL_REQUEST pose={lethalPose} x={livePose.X} z={livePose.Z} hp={wire.Health[monster.EntityId].Hp}");
   await wire.Attack(4,monster.EntityId,lethalPose,cancel.Token);
   Check(wire.Results[4].Code=="Committed","fourth legitimate current-pose attack kills");
   await wire.Until(()=>wire.Health.TryGetValue(monster.EntityId,out var row)&&row.Hp==0&&wire.PoseCombatRevision==wire.CombatRevision,cancel.Token);
   Check(!wire.Poses[monster.EntityId].Moving&&wire.Health[monster.EntityId].Generation==1,"dead route target is idle same generation");
   var killed=wire.Poses[monster.EntityId];long deathObserved=Environment.TickCount64;
   await wire.Until(()=>wire.Health.TryGetValue(monster.EntityId,out var row)&&row.Generation==2&&row.Hp==100&&wire.Poses.TryGetValue(monster.EntityId,out var pose)&&pose.Generation==2&&wire.PoseCombatRevision==wire.CombatRevision,cancel.Token);
   long respawnWait=Environment.TickCount64-deathObserved;var freshPose=wire.Poses[monster.EntityId];
   Check(respawnWait>=29000,"natural thirty-second respawn was awaited not fast-forwarded");
   Check(freshPose.X==monster.X&&freshPose.Z==monster.Z&&!freshPose.Moving,"new generation respawns source idle");
   await Task.Delay(1400,cancel.Token);
   var root=save.Aggregate.Read();var target=root.Combat!.Targets.Single(t=>t.Identity.EntityId==monster.EntityId);var final=save.Aggregate.ReadOrdinaryPose(root,target);
   Check(target.Generation==2&&target.Hp==100&&final.X==monster.X&&final.Z==monster.Z&&!final.Moving,"seven ticks do not resume dead generation route");
   Console.WriteLine($"ROUTE_RESPAWN lethalPose={lethalPose} killedX={killed.X} killedZ={killed.Z} respawnWaitMs={respawnWait} root={root.StoreRevision}");
   Console.WriteLine($"PASS TOTAL {checks} REAL_HOST_WIRE");return 0;
  }
  finally{wire?.Dispose();cancel.Cancel();await host;}
 }
 sealed class Wire:IDisposable
 {
  readonly TcpClient client;readonly NetworkStream stream;
  public NewConfiguredWorldJoinResult? Join;public NewConfiguredWorldPosition? Position;public NewOrdinaryPlayerLifeState? Life;public NewOrdinaryPlayerDamageProof? LastDamage;
  public Dictionary<uint,NewConfiguredAll31HealthRow> Health=new();public Dictionary<uint,NewOrdinaryMonsterPoseRow> Poses=new();public Dictionary<long,NewConfiguredAll31AttackResult> Results=new();
  public long PoseRevision,PoseWorldRevision,PoseCombatRevision,CombatRevision;public int Deltas;public double MaxStep;
  public uint Track;public NewConfiguredWorldCatalog? Nav;public double HomeX,HomeZ;public NewOrdinaryMonsterPoseRow? Previous;
  public sealed record TraceRow(double X,double Z,double Step,double Leash,bool Segment,bool Moving);
  public List<TraceRow> Trace=new();
  bool fullPose,expectRejected;long healthEpoch;public List<string> Rejections=new();
  Wire(TcpClient c){client=c;stream=c.GetStream();}
  public static async Task<Wire> Connect(int port,string token,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,NewConfiguredNpcSourceCatalog npcs,string policy,CancellationToken ct)
  {
   var c=new TcpClient();c.NoDelay=true;await c.ConnectAsync(IPAddress.Loopback,port,ct);var w=new Wire(c);
   await FrameCodec.WriteJsonAsync(w.stream,NewConfiguredWorldContract.JoinRequest,new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"pose-smoke","pose-smoke",catalog.IdentitySha256,token,npcs.IdentitySha256,policy,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredManualLevelProtocol.Mode),ct);
   await w.Until(()=>w.Join?.Accepted==true&&w.Life is not null&&w.fullPose,ct);return w;
  }
  static T Read<T>(Packet p)=>JsonSerializer.Deserialize<T>(p.Payload,NewConfiguredWorldContract.Json)??throw new Exception("null frame");
  public async Task Until(Func<bool> done,CancellationToken ct)
  {
   while(!done())
   {
    var p=await FrameCodec.ReadAsync(stream,ct)??throw new Exception("host closed");
    switch(p.Opcode)
    {
     case NewConfiguredWorldContract.JoinResult:Join=Read<NewConfiguredWorldJoinResult>(p);if(!Join.Accepted)throw new Exception("join:"+Join.Code);Position=Join.Position;break;
     case NewConfiguredWorldContract.Roster:
      var roster=Read<NewConfiguredWorldRosterPage>(p);await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(roster.MapEpoch,roster.Page),ct);break;
     case NewConfiguredWorldContract.State:Position=Read<NewConfiguredWorldState>(p).Position;break;
     case NewConfiguredAll31CombatProtocol.HealthPage:
      var h=Read<NewConfiguredAll31HealthPage>(p);if(h.Page==0){Health.Clear();healthEpoch=h.MapEpoch;}if(h.MapEpoch!=healthEpoch)throw new Exception("mixed health");foreach(var r in h.Rows)Health[r.EntityId]=r;CombatRevision=h.CombatRevision;break;
     case NewConfiguredOrdinaryPoseProtocol.State:
      var f=Read<NewOrdinaryMonsterPosePage>(p);NewConfiguredOrdinaryPoseProtocol.Validate(f);
      if(f.Full&&f.Page==0){Poses.Clear();fullPose=false;}
      if(!f.Full){if(f.BasePoseRevision!=PoseRevision)throw new Exception("delta gap");Deltas++;}
      foreach(var r in f.Rows){if(!f.Full&&Poses.TryGetValue(r.EntityId,out var previous)){double dx=r.X-previous.X,dz=r.Z-previous.Z;MaxStep=Math.Max(MaxStep,Math.Sqrt(dx*dx+dz*dz));}if(r.EntityId==Track&&Previous is{} old){double dx=r.X-old.X,dz=r.Z-old.Z;Trace.Add(new(r.X,r.Z,Math.Sqrt(dx*dx+dz*dz),Math.Sqrt((r.X-HomeX)*(r.X-HomeX)+(r.Z-HomeZ)*(r.Z-HomeZ)),Nav!.ContainsSegment(1,old.X,old.Z,r.X,r.Z),r.Moving));Previous=r;}Poses[r.EntityId]=r;}
      if(f.Page==f.Pages-1){fullPose=true;PoseRevision=f.PoseRevision;PoseWorldRevision=f.WorldRevision;PoseCombatRevision=f.CombatRevision;}break;
     case NewConfiguredAll31CombatProtocol.Result:var result=Read<NewConfiguredAll31AttackResult>(p);Results[result.RequestSequence]=result;Console.WriteLine($"ATTACK {result.RequestSequence} {result.Code}");break;
     case NewConfiguredOrdinaryPlayerLifeProtocol.State:
      var life=Read<NewOrdinaryPlayerLifeMessage>(p);NewConfiguredOrdinaryPlayerLifeProtocol.Validate(life);Life=life.State;if(life.Damage is not null)LastDamage=life.Damage;break;
     case NewConfiguredWorldContract.Rejected:var rejected=Read<NewConfiguredWorldRejected>(p).Code;Rejections.Add(rejected);if(!expectRejected)throw new Exception("wire rejected:"+rejected);break;
    }
   }
  }
  public async Task Move(double x,double z,CancellationToken ct)
  {var p=Position!;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(p.MapEpoch,p.Revision,x,z),ct);await Until(()=>Position!.Revision>p.Revision&&Math.Abs(Position.X-x)<.01&&Math.Abs(Position.Z-z)<.01&&PoseWorldRevision==Position.Revision,ct);}
  public async Task Attack(long request,uint id,long poseRevision,CancellationToken ct)
  {var p=Position!;var target=Health[id];await FrameCodec.WriteJsonAsync(stream,NewConfiguredAll31CombatProtocol.Attack,new NewConfiguredAll31Attack(1,request,p.ClientMapId,p.MapEpoch,p.Revision,id,target.Generation,target.TargetRevision){RuntimePoseRevision=poseRevision},ct);await Until(()=>Results.ContainsKey(request),ct);}
  public async Task RejectedMove(double x,double z,CancellationToken ct)
  {var p=Position!;int before=Rejections.Count;expectRejected=true;try{await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(p.MapEpoch,p.Revision,x,z),ct);await Until(()=>Rejections.Count>before,ct);}finally{expectRejected=false;}}
  public async Task Revive(CancellationToken ct)
  {var before=Life!;await FrameCodec.WriteJsonAsync(stream,NewConfiguredOrdinaryPlayerLifeProtocol.Revive,new NewOrdinaryPlayerLifeRevive(1,NewConfiguredOrdinaryPlayerLifeProtocol.Mode,1,before.Scope,Position!.Revision,before.LifeSequence,before.HealthRevision,before.DeathNonce),ct);await Until(()=>Life!.LifeSequence>before.LifeSequence&&Life.Hp==100&&Position!.MapEpoch>before.Scope.MapEpoch,ct);}
  public void Dispose(){client.Dispose();}
 }
}
