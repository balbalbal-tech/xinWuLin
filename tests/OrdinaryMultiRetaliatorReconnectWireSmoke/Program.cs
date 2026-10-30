using Jianxia2.Client.Business;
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
  var entry=catalog.Entry(1);
  var eligible=registry.Monsters.Values.Where(m=>m.MapId==1&&NewConfiguredOrdinaryReactionSource.Eligible(m)).ToArray();
  var pairs=(from a in eligible from b in eligible where a.EntityId<b.EntityId
   let distance=Math.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Z-b.Z)*(a.Z-b.Z))
   where distance>.1&&distance<1.5 let x=(a.X+b.X)/2 let z=(a.Z+b.Z)/2
   orderby (x-entry.X)*(x-entry.X)+(z-entry.Z)*(z-entry.Z)
   select new{A=a,B=b,X=x,Z=z}).ToArray();
  MonsterRow? first=null,second=null;double approachX=0,approachZ=0,goalX=0,goalZ=0;
  foreach(var pair in pairs)
  {
   if(!catalog.ContainsSegment(1,pair.A.X,pair.A.Z,pair.X,pair.Z)||!catalog.ContainsSegment(1,pair.B.X,pair.B.Z,pair.X,pair.Z))continue;
   if(catalog.FindAuthoritativePath(1,entry.X,entry.Z,pair.X,pair.Z) is null)continue;
   for(int i=0;i<24;i++)
   {
    double angle=i*Math.PI/12,gx=pair.X+Math.Cos(angle)*3,gz=pair.Z+Math.Sin(angle)*3;
    if(!catalog.ContainsSegment(1,pair.X,pair.Z,gx,gz)||!catalog.ContainsSegment(1,pair.A.X,pair.A.Z,gx,gz)||!catalog.ContainsSegment(1,pair.B.X,pair.B.Z,gx,gz))continue;
    first=pair.A;second=pair.B;approachX=pair.X;approachZ=pair.Z;goalX=gx;goalZ=gz;break;
   }
   if(first is not null)break;
  }
  Check(first is not null&&second is not null,"two real eligible source rows with common legal approach and escape");
  var monster=first!;var sibling=second!;
  Console.WriteLine($"PAIR A={monster.EntityId} B={sibling.EntityId} approach=({approachX},{approachZ}) goal=({goalX},{goalZ})");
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
   wire.Tracks=[monster.EntityId,sibling.EntityId];wire.Nav=catalog;
   await wire.Move(approachX,approachZ,cancel.Token);
   await wire.Attack(1,monster.EntityId,wire.PoseRevision,cancel.Token);
   Check(wire.Results[1].Code=="Committed","first legitimate attack activates A");
   await wire.Until(()=>wire.Health.TryGetValue(monster.EntityId,out var a75)&&a75.Hp==75&&wire.PoseCombatRevision==wire.CombatRevision,cancel.Token);
   long ready=Environment.TickCount64+800;await wire.Until(()=>Environment.TickCount64>=ready,cancel.Token);
   await wire.Attack(2,sibling.EntityId,wire.PoseRevision,cancel.Token);
   Check(wire.Results[2].Code=="Committed","second legitimate cooldown attack activates B without removing A");
   await wire.Until(()=>wire.Health.TryGetValue(sibling.EntityId,out var b75)&&b75.Hp==75&&wire.PoseCombatRevision==wire.CombatRevision,cancel.Token);
   await wire.BeginMove(goalX,goalZ,cancel.Token);
   await wire.Until(()=>wire.MultiDeltas>0&&wire.Poses.TryGetValue(monster.EntityId,out var aMoving)&&aMoving.Moving&&wire.Poses.TryGetValue(sibling.EntityId,out var bMoving)&&bMoving.Moving,cancel.Token);
   long oldEpoch=wire.Position!.MapEpoch,oldPose=wire.PoseRevision;
   Check(wire.MultiDeltas>0,"both active moving targets accepted atomically before reconnect");
   var beforeA=wire.Poses[monster.EntityId];var beforeB=wire.Poses[sibling.EntityId];
   wire.Dispose();wire=null;await Task.Delay(150,cancel.Token);
   int ownerHp=save.Aggregate.Read().PlayerLife!.Hp;
   wire=await Wire.Connect(port,token,catalog,population,npcs,save.Policy.Sha256,cancel.Token);
   Check(wire.Position!.MapEpoch>oldEpoch&&wire.PoseRevision==1,"new connection gets new epoch and pose1");
   Check(wire.Poses[monster.EntityId].X==monster.X&&wire.Poses[monster.EntityId].Z==monster.Z&&!wire.Poses[monster.EntityId].Moving&&wire.Poses[sibling.EntityId].X==sibling.X&&wire.Poses[sibling.EntityId].Z==sibling.Z&&!wire.Poses[sibling.EntityId].Moving,"both old moving routes reset source idle");
   Check(wire.Health[monster.EntityId].Hp==75&&wire.Health[sibling.EntityId].Hp==75&&wire.Life!.Hp==ownerHp,"reentry heals neither targets nor owner");
   var entered=save.Aggregate.Read();await Task.Delay(1400,cancel.Token);var final=save.Aggregate.Read();
   Check(final.StoreRevision==entered.StoreRevision&&final.OrdinaryPoses!.PoseRevision==1,"seven chase ticks cannot resume either old cache or retaliation");
   File.WriteAllText(Path.Combine(fresh,"reconnect-wire-observations.json"),JsonSerializer.Serialize(new{monster.EntityId,Sibling=sibling.EntityId,OldEpoch=oldEpoch,OldPose=oldPose,BeforeA=beforeA,BeforeB=beforeB,NewEpoch=wire.Position.MapEpoch,OwnerHp=ownerHp,FinalRoot=final.StoreRevision},new JsonSerializerOptions{WriteIndented=true}));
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
  public uint[] Tracks=[];public HashSet<uint> Moved=new(),DamageSources=new();public int MultiDeltas;public bool AllSegments=true;
  public List<NewOrdinaryPlayerDamageProof> DamageEvents=new();public List<NewOrdinaryPlayerLifeMessage> DamageMessages=new();public List<NewOrdinaryMonsterPosePage> DeltaFrames=new();
  readonly NewOrdinaryMonsterPoseClientState reducer=new();NewOrdinaryMonsterPoseOwner? reducerOwner;
  public uint Track=0;public NewConfiguredWorldCatalog? Nav;public double HomeX=0,HomeZ=0;public NewOrdinaryMonsterPoseRow? Previous=null;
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
      if(reducerOwner is null){reducerOwner=new(this,1,1,f.CharacterId,f.ConnectionGeneration,f.MapId,f.RuntimeMapId,f.MapEpoch,f.InstanceId);reducer.Bind(reducerOwner,Health.Keys);}
      if(!reducer.ObserveHealth(reducerOwner,f.WorldRevision,f.CombatRevision,f.Checkpoint,Health.Values.ToArray()))throw new Exception("actual reducer health rejected");
      var accepted=reducer.Accept(reducerOwner,Position!.Revision,f,Environment.TickCount64);
      if(!f.Full){if(accepted is null)throw new Exception("actual reducer delta rejected");DeltaFrames.Add(f);if(f.Rows.Length>=2&&Tracks.All(id=>f.Rows.Any(r=>r.EntityId==id)))MultiDeltas++;}
      foreach(var r in f.Rows.Where(r=>Tracks.Contains(r.EntityId)))if(Poses.TryGetValue(r.EntityId,out var oldTracked))
      {double distance=Math.Sqrt((r.X-oldTracked.X)*(r.X-oldTracked.X)+(r.Z-oldTracked.Z)*(r.Z-oldTracked.Z));if(distance>1e-8){Moved.Add(r.EntityId);AllSegments&=Nav!.ContainsSegment(1,oldTracked.X,oldTracked.Z,r.X,r.Z);}}
      if(f.Full&&f.Page==0){Poses.Clear();fullPose=false;}
      if(!f.Full){if(f.BasePoseRevision!=PoseRevision)throw new Exception("delta gap");Deltas++;}
      foreach(var r in f.Rows){if(!f.Full&&Poses.TryGetValue(r.EntityId,out var previous)){double dx=r.X-previous.X,dz=r.Z-previous.Z;MaxStep=Math.Max(MaxStep,Math.Sqrt(dx*dx+dz*dz));}if(r.EntityId==Track&&Previous is{} old){double dx=r.X-old.X,dz=r.Z-old.Z;Trace.Add(new(r.X,r.Z,Math.Sqrt(dx*dx+dz*dz),Math.Sqrt((r.X-HomeX)*(r.X-HomeX)+(r.Z-HomeZ)*(r.Z-HomeZ)),Nav!.ContainsSegment(1,old.X,old.Z,r.X,r.Z),r.Moving));Previous=r;}Poses[r.EntityId]=r;}
      if(f.Page==f.Pages-1){fullPose=true;PoseRevision=f.PoseRevision;PoseWorldRevision=f.WorldRevision;PoseCombatRevision=f.CombatRevision;}break;
     case NewConfiguredAll31CombatProtocol.Result:var result=Read<NewConfiguredAll31AttackResult>(p);Results[result.RequestSequence]=result;Console.WriteLine($"ATTACK {result.RequestSequence} {result.Code}");break;
     case NewConfiguredOrdinaryPlayerLifeProtocol.State:
      var life=Read<NewOrdinaryPlayerLifeMessage>(p);NewConfiguredOrdinaryPlayerLifeProtocol.Validate(life);if(life.Damage is not null&&Life is{} oldLife&&(life.Previous!.Hp!=oldLife.Hp||life.Previous.HealthRevision!=oldLife.HealthRevision||life.State.HealthRevision!=oldLife.HealthRevision+1))throw new Exception("damage previous chain");Life=life.State;if(life.Damage is not null){DamageMessages.Add(life);LastDamage=life.Damage;DamageSources.Add(life.Damage.AttackerEntityId);DamageEvents.Add(life.Damage);Console.WriteLine($"DAMAGE source={life.Damage.AttackerEntityId} event={life.Damage.EventSequence} HP={life.State.Hp}");}break;
     case NewConfiguredWorldContract.Rejected:var rejected=Read<NewConfiguredWorldRejected>(p).Code;Rejections.Add(rejected);if(!expectRejected)throw new Exception("wire rejected:"+rejected);break;
    }
   }
  }
  public async Task BeginMove(double x,double z,CancellationToken ct)
  {var p=Position!;await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(p.MapEpoch,p.Revision,x,z),ct);}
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
