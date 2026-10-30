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
   await wire.Move(chosen.FleeX,chosen.FleeZ,cancel.Token);
   await wire.Until(()=>wire.PoseRevision>poseBefore&&wire.Poses[monster.EntityId].Moving,cancel.Token);
   Check(wire.Poses[monster.EntityId].X!=monster.X||wire.Poses[monster.EntityId].Z!=monster.Z,"ordinary target moved away from immutable source");
   Check(wire.Deltas>0&&wire.MaxStep<=.400001,"live delta no step exceeds 2m/s tick");
   // Drain until at least one strike: validates current dynamic position, not the now-distant source.
   await wire.Until(()=>wire.Life!.Hp<100,cancel.Token);
   var pose=wire.Poses[monster.EntityId];var owner=wire.Position!;
   Check((owner.X-monster.X)*(owner.X-monster.X)+(owner.Z-monster.Z)*(owner.Z-monster.Z)>2.25,"owner outside old source attack range");
   Check(wire.Life!.Hp==75&&wire.LastDamage?.Damage==25,"retaliation used moved pose exactly once");
   Check((owner.X-pose.X)*(owner.X-pose.X)+(owner.Z-pose.Z)*(owner.Z-pose.Z)<=2.25+.001,"current authoritative pose in retaliation range");
   await wire.Attack(2,monster.EntityId,poseBefore,cancel.Token);
   Check(wire.Results[2].Code=="Rejected:runtime_pose","stale published pose cannot hit");
   await wire.Until(()=>!wire.Poses[monster.EntityId].Moving,cancel.Token);
   pose=wire.Poses[monster.EntityId];
   double distance=Math.Sqrt((owner.X-pose.X)*(owner.X-pose.X)+(owner.Z-pose.Z)*(owner.Z-pose.Z));
   Check(Math.Abs(distance-1.2)<.01,"direct chase stops at 1.2m");
   await wire.Attack(3,monster.EntityId,wire.PoseRevision,cancel.Token);
   Check(wire.Results[3].Code=="Committed","player can hit current moved pose outside source range");
   await wire.Until(()=>wire.Health.TryGetValue(monster.EntityId,out var target50)&&target50.Hp==50&&wire.PoseCombatRevision==wire.CombatRevision,cancel.Token);
   long oldEpoch=wire.Position.MapEpoch;int hp=wire.Life.Hp;long generation=wire.Health[monster.EntityId].Generation;
   wire.Dispose();wire=null;await Task.Delay(150,cancel.Token);hp=save.Aggregate.Read().PlayerLife!.Hp;
   wire=await Wire.Connect(port,token,catalog,population,npcs,save.Policy.Sha256,cancel.Token);
   Check(wire.Position!.MapEpoch>oldEpoch&&wire.PoseRevision==1,"reconnect new epoch resets pose revision");
   Check(wire.Poses[monster.EntityId].X==monster.X&&wire.Poses[monster.EntityId].Z==monster.Z&&!wire.Poses[monster.EntityId].Moving,"reconnect resets source idle no offline pursuit");
   Check(wire.Health.TryGetValue(monster.EntityId,out var target50)&&target50.Hp==50&&wire.Health[monster.EntityId].Generation==generation,"reconnect does not heal monster or invent generation");
   Check(wire.Life!.Hp==hp,"reconnect preserves player HP");
   // Independent live follow-on: death, dead-action rejection, and explicit revival.
   await wire.Move(chosen.X,chosen.Z,cancel.Token);
   await Task.Delay(800,cancel.Token); // Authoritative 750ms combat cooldown pauses offline; reconnect must not bypass it.
   await wire.Attack(1,monster.EntityId,wire.PoseRevision,cancel.Token);
   Check(wire.Results[1].Code=="Committed","post-reconnect current pose attack arms retaliation");
   await wire.Until(()=>wire.Life!.Hp==25,cancel.Token);
   await wire.Move(chosen.FleeX,chosen.FleeZ,cancel.Token);
   await wire.Until(()=>wire.Poses[monster.EntityId].Moving,cancel.Token);
   Check(wire.Life!.Hp==25,"owner retreats alive at HP25 before lethal pursuit");
   await wire.Until(()=>wire.Life!.Hp==0,cancel.Token);
   Check(wire.Poses[monster.EntityId].Moving,"last authoritative pose before lethal life frame was moving");
   Console.WriteLine($"LETHAL_MOVING pose={wire.PoseRevision} world={wire.PoseWorldRevision} target=({wire.Poses[monster.EntityId].X},{wire.Poses[monster.EntityId].Z}) owner=({wire.Position!.X},{wire.Position.Z})");
   Check(wire.Life!.Phase=="Dead"&&wire.Life.DeathNonce.Length==64,"actual retaliation reaches durable player death");
   var deadRoot=save.Aggregate.Read();var deadTarget=deadRoot.Combat!.Targets.Single(t=>t.Identity.EntityId==monster.EntityId);
   var frozen=save.Aggregate.ReadOrdinaryPose(deadRoot,deadTarget);
   Check(!frozen.Moving&&deadTarget.Hp==25,"dead owner derived idle does not heal target");
   await wire.RejectedMove(chosen.FleeX,chosen.FleeZ,cancel.Token);
   Check(wire.Rejections.Last()=="ordinary_player_dead_actions_disabled","actual dead move request rejected");
   await Task.Delay(250,cancel.Token);var still=save.Aggregate.Read();var stillPose=save.Aggregate.ReadOrdinaryPose(still,still.Combat!.Targets.Single(t=>t.Identity.EntityId==monster.EntityId));
   Check(stillPose==frozen,"dead chase remains frozen without pose mutation");
   long deadEpoch=wire.Position!.MapEpoch,deadLife=wire.Life.LifeSequence;
   await wire.Revive(cancel.Token);
   Check(wire.Position!.MapEpoch==deadEpoch+1&&wire.PoseRevision==1&&wire.Life!.LifeSequence==deadLife+1&&wire.Life.Hp==100,"explicit revive advances epoch and life exactly once");
   Check(wire.Health[monster.EntityId].Hp==25&&!wire.Poses[monster.EntityId].Moving&&wire.Poses[monster.EntityId].X==monster.X&&wire.Poses[monster.EntityId].Z==monster.Z,"revive resets source idle without monster heal");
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
