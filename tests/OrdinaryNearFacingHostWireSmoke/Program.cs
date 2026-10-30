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
  var candidates=new List<(MonsterRow Target,double X,double Z,double FleeX,double FleeZ,double Length)>();
  double EntryDistance(MonsterRow target){var entry=catalog.Entry(target.MapId);return (entry.X-target.X)*(entry.X-target.X)+(entry.Z-target.Z)*(entry.Z-target.Z);}
  foreach(var target in registry.Monsters.Values.OrderBy(EntryDistance))
  {
   if(catalog.RequirePlayable(target.MapId).ExperimentalNavigation is not null||!NewConfiguredOrdinaryReactionSource.Eligible(target))continue;
   var entry=catalog.Entry(target.MapId);double dx=entry.X-target.X,dz=entry.Z-target.Z,d=Math.Sqrt(dx*dx+dz*dz);if(d<.01||d>91.3)continue;
   double x=target.X+dx/d*1.3,z=target.Z+dz/d*1.3,fx=target.X+dx/d*5.3,fz=target.Z+dz/d*5.3;
   if(!catalog.ContainsSegment(target.MapId,target.X,target.Z,fx,fz))continue;
   var route=catalog.FindAuthoritativePath(target.MapId,entry.X,entry.Z,x,z);if(route is null)continue;
   double length=0,px=entry.X,pz=entry.Z;foreach(var p in route){length+=Math.Sqrt((p.X-px)*(p.X-px)+(p.Z-pz)*(p.Z-pz));px=p.X;pz=p.Z;}
   if(length<=90){candidates.Add((target,x,z,fx,fz,length));break;}
  }
  Check(candidates.Count>0,"real native direct-chase candidate");var chosen=candidates.MinBy(x=>x.Length);var monster=chosen.Target;
  Console.WriteLine($"CANDIDATE map={monster.MapId} entity={monster.EntityId} source=({monster.X},{monster.Z}) approach=({chosen.X},{chosen.Z}) flee=({chosen.FleeX},{chosen.FleeZ}) path={chosen.Length}");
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
   await wire.Until(()=>wire.PoseRevision>poseBefore&&!wire.Poses[monster.EntityId].Moving,cancel.Token);
   var facingBefore=wire.Poses[monster.EntityId];long revisionBefore=wire.PoseRevision;
   double dx=chosen.X-facingBefore.X,dz=chosen.Z-facingBefore.Z,d=Math.Sqrt(dx*dx+dz*dz);
   double sideX=facingBefore.X-dz/d*.8,sideZ=facingBefore.Z+dx/d*.8;
   Check(catalog.ContainsSegment(monster.MapId,chosen.X,chosen.Z,sideX,sideZ),"real native near-facing orbit segment");
   await wire.Move(sideX,sideZ,cancel.Token);
   double expected=Math.Atan2(sideX-facingBefore.X,sideZ-facingBefore.Z)*180/Math.PI;
   await wire.Until(()=>wire.PoseRevision>revisionBefore&&Math.Abs(wire.Poses[monster.EntityId].Heading-expected)<.01,cancel.Token);
   var facingAfter=wire.Poses[monster.EntityId];
   Check(facingAfter.X==facingBefore.X&&facingAfter.Y==facingBefore.Y&&facingAfter.Z==facingBefore.Z&&!facingAfter.Moving,"near turn changes heading only without target sliding");
   Check(Math.Abs(facingAfter.Heading-facingBefore.Heading)>45,"near turn follows actual owner to new side");
   Check(wire.Health[monster.EntityId].Hp==75&&wire.Health[monster.EntityId].Generation==1,"near turn does not damage heal or replace target");
   var root=save.Aggregate.Read();var target=root.Combat!.Targets.Single(t=>t.Identity.EntityId==monster.EntityId);var durable=save.Aggregate.ReadOrdinaryPose(root,target);
   Check(durable.Heading==facingAfter.Heading&&durable.X==facingAfter.X&&durable.Z==facingAfter.Z&&!durable.Moving,"wire heading agrees with same-root durable pose");
   Console.WriteLine($"NEAR_FACING beforePose={revisionBefore} afterPose={wire.PoseRevision} beforeHeading={facingBefore.Heading} afterHeading={facingAfter.Heading} expected={expected} root={root.StoreRevision}");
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
      foreach(var r in f.Rows){if(!f.Full&&Poses.TryGetValue(r.EntityId,out var previous)){double dx=r.X-previous.X,dz=r.Z-previous.Z;MaxStep=Math.Max(MaxStep,Math.Sqrt(dx*dx+dz*dz));}Poses[r.EntityId]=r;}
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
