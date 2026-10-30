using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using XinWuLin.All31ManualLevel.Persistence;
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
  var startup=NewDefaultGenericQuestStartup.Load(Path.Combine(stage,"config/new-configured-world"),Path.Combine(stage,"config/new-configured-world/npc-readonly-source.v1.json.gz"));var npcs=startup.NpcSource;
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
  using var save=new NewConfiguredManualLevelWorldSave(fresh,catalog,monster.MapId,Path.Combine(stage,"config/new-configured-world/quest1201-new-policy.v1.json"),Path.Combine(stage,"config/new-configured-world/all31-monster-registry.v1.json"),population.IdentitySha256,npcs.IdentitySha256,startup,OrdinaryGenericFreshCreationPolicy.Create(1));
  Check(save.Aggregate.Read().PlayerLife?.Hp==100,"new durable player HP100");
  using var cancel=new CancellationTokenSource(TimeSpan.FromSeconds(170));
  var reserve=new TcpListener(IPAddress.Loopback,0);reserve.Start();int port=((IPEndPoint)reserve.LocalEndpoint).Port;reserve.Stop();
  var host=NewConfiguredWorldHost.RunAsync(port,catalog,population,travel,save,cancel.Token,npcs,false,false);
  string token=File.ReadAllText(Path.Combine(fresh,NewConfiguredManualLevelWorldSave.TokenFile)).Trim();
  Wire? wire=null;
  try
  {
   wire=await Wire.Connect(port,token,catalog,population,npcs,save.Policy.Sha256,startup.Identity,cancel.Token);
   Check(wire.Join!.OrdinaryPoseMode==NewConfiguredOrdinaryPoseProtocol.Mode&&wire.Join.FieldAiMode is null,"63057 negotiated ordinary not Field");
   Check(wire.PoseRevision==1&&wire.Poses.Count==wire.Health.Count,"full pose matches full health candidates");
   Check(wire.Poses[monster.EntityId].X==monster.X&&wire.Poses[monster.EntityId].Z==monster.Z,"first full source idle");
   await wire.Move(chosen.X,chosen.Z,cancel.Token);
   Check(wire.Position!.Revision>1&&wire.PoseWorldRevision==wire.Position.Revision,"move health and pose rebound same world revision");
   long poseBefore=wire.PoseRevision;await wire.Attack(1,monster.EntityId,poseBefore,cancel.Token);
   Check(wire.Results[1].Code=="Committed","actual wire attack committed using current pose");
   await wire.Until(()=>wire.Health.TryGetValue(monster.EntityId,out var target75)&&target75.Hp==75&&wire.PoseCombatRevision==wire.CombatRevision,cancel.Token);
   wire.Track=monster.EntityId;wire.Nav=catalog;wire.HomeX=monster.X;wire.HomeZ=monster.Z;wire.Previous=wire.Poses[monster.EntityId];
   await wire.Move(goalX,goalZ,cancel.Token);
   using var reach=CancellationTokenSource.CreateLinkedTokenSource(cancel.Token);reach.CancelAfter(TimeSpan.FromSeconds(20));
   await wire.Until(()=>wire.Poses.TryGetValue(monster.EntityId,out var pose)&&wire.PoseRevision>poseBefore&&!pose.Moving&&
    Math.Sqrt((pose.X-goalX)*(pose.X-goalX)+(pose.Z-goalZ)*(pose.Z-goalZ))<=1.20001&&catalog.ContainsSegment(1,pose.X,pose.Z,goalX,goalZ),reach.Token);
   var final=wire.Poses[monster.EntityId];
   Console.WriteLine("DETOUR_TRACE "+JsonSerializer.Serialize(wire.Trace));
   Check(!catalog.ContainsSegment(1,monster.X,monster.Z,final.X,final.Z),"source-to-final direct line remains blocked");
   double endX=final.X-monster.X,endZ=final.Z-monster.Z;
   Check(wire.Trace.Any(t=>Math.Abs((t.X-monster.X)*endZ-(t.Z-monster.Z)*endX)>.001),"actual trace has non-collinear obstacle corner");
   Check(wire.Trace.All(t=>t.Step<=.400001&&t.Segment&&t.Leash<=12.000001),"every wire step navigable bounded and leashed");
   Check(final.Y==monster.Y,"native source height retained");
   Check(Math.Abs(Math.Sqrt((final.X-goalX)*(final.X-goalX)+(final.Z-goalZ)*(final.Z-goalZ))-1.2)<.001,"visible stop is exact1.2m");
   Check(wire.Health[monster.EntityId].Hp==75&&wire.Health[monster.EntityId].Generation==1,"detour no heal or generation change");
   Check(wire.Life!.Hp>0,"real owner remains alive no immunity");
   var root=save.Aggregate.Read();var target=root.Combat!.Targets.Single(t=>t.Identity.EntityId==monster.EntityId);var durable=save.Aggregate.ReadOrdinaryPose(root,target);
   Check(durable.X==final.X&&durable.Z==final.Z&&durable.Heading==final.Heading,"wire detour endpoint matches durable root");
   Console.WriteLine("DETOUR_TRACE "+JsonSerializer.Serialize(wire.Trace));
   // Genuine owner death/ACKed revival, then monster death and existing 30-second respawn.
   await wire.Until(()=>wire.Life!.Hp==0,cancel.Token);Check(save.Aggregate.Read().PlayerLife!.Hp==0,"real owner death persisted");
   await wire.Revive(cancel.Token);Check(wire.Life!.LifeSequence==2&&wire.Life.Hp==100,"actual revive entry and life2");
   wire.Track=0; // Do not interpret the full new-entry baseline as a contiguous step.
   await wire.Move(chosen.X,chosen.Z,cancel.Token);
   for(long request=2;request<=4;request++)
   {
    long due=Environment.TickCount64+800;await wire.Until(()=>Environment.TickCount64>=due,cancel.Token);
    await wire.Until(()=>wire.Health.TryGetValue(monster.EntityId,out var t)&&wire.PoseCombatRevision==wire.CombatRevision&&wire.PoseWorldRevision==wire.Position!.Revision,cancel.Token);
    int beforeHp=wire.Health[monster.EntityId].Hp;await wire.Attack(request,monster.EntityId,wire.PoseRevision,cancel.Token);Check(wire.Results[request].Code=="Committed","real cooldown/runtime-pose follow-up hit");
    await wire.Until(()=>wire.Health.TryGetValue(monster.EntityId,out var t)&&t.Hp==beforeHp-25&&wire.PoseCombatRevision==wire.CombatRevision,cancel.Token);
   }
   Check(wire.Health[monster.EntityId].Hp==0&&wire.Poses[monster.EntityId].Moving==false,"actual monster death health/full pose idle");
   long deadAt=Environment.TickCount64;await wire.Until(()=>wire.Health.TryGetValue(monster.EntityId,out var t)&&t.Generation==2&&t.Hp==100&&wire.Poses.TryGetValue(monster.EntityId,out var p)&&p.Generation==2&&wire.FullPoseReady&&wire.PoseCombatRevision==wire.CombatRevision,cancel.Token);
   Check(Environment.TickCount64-deadAt>=29000,"existing configured natural respawn waited not fake clock");
   Check(wire.Life!.Hp>0&&wire.Health[monster.EntityId].Generation==2&&!wire.Poses[monster.EntityId].Moving,"generation2 full source baseline with owner alive");
   wire.Export(Path.Combine(fresh,"pose-packet-trace.redacted.json"),monster.EntityId);
   Check(wire.Packets.Count>0&&wire.Packets.Any(x=>x.Opcode==NewConfiguredOrdinaryPoseProtocol.State),"actual ordered packet corpus captured without auth requests");
   Console.WriteLine($"PASS TOTAL {checks} REAL_MONSTER_POSE_PACKET_TRACE");return 0;
  }
  finally{wire?.Export(Path.Combine(fresh,"pose-packet-trace.redacted.json"),monster.EntityId);wire?.Dispose();cancel.Cancel();try{await host;}catch(OperationCanceledException){}}
 }
 sealed class Wire:IDisposable
 {
  readonly TcpClient client;readonly NetworkStream stream;Task<Packet?>? pendingRead;NewConfiguredWorldCatalog catalog=null!;long ordinal;readonly long began=Environment.TickCount64;
  public sealed record CapturedPacket(long Ordinal,long RelativeMilliseconds,ushort Opcode,JsonElement Payload);
  public readonly List<CapturedPacket> Packets=[];
  void Capture(Packet packet)
  {
   ordinal++;
   if(packet.Opcode is not(NewConfiguredWorldContract.State or NewConfiguredAll31CombatProtocol.HealthPage or NewConfiguredOrdinaryPoseProtocol.State or NewConfiguredOrdinaryPlayerLifeProtocol.State or NewConfiguredAll31CombatProtocol.Result))return;
   var node=JsonNode.Parse(packet.Payload.AsSpan())!;Redact(node);
   using var doc=JsonDocument.Parse(node.ToJsonString());Packets.Add(new(ordinal,Environment.TickCount64-began,packet.Opcode,doc.RootElement.Clone()));
  }
  static void Redact(JsonNode? node)
  {
   if(node is JsonObject obj)foreach(var item in obj.ToArray())
   {if(item.Key.Equals("deathNonce",StringComparison.OrdinalIgnoreCase)&&item.Value is JsonValue v&&v.TryGetValue<string>(out var value)&&value.Length>0)obj[item.Key]=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("qa-trace-redacted-death-nonce:"+value))).ToLowerInvariant();else Redact(item.Value);}
   else if(node is JsonArray a)foreach(var item in a)Redact(item);
  }
  public void Export(string path,uint target)=>File.WriteAllText(path,JsonSerializer.Serialize(new{Scope="Actual TCP server pose/health/life trace; synthetic QA owner only; no Join/requests/tokens; death nonce irreversibly hashed",Target=target,Packets},new JsonSerializerOptions{WriteIndented=true}));
  public NewConfiguredWorldJoinResult? Join;public NewConfiguredWorldPosition? Position;public NewOrdinaryPlayerLifeState? Life;public NewOrdinaryPlayerDamageProof? LastDamage;
  public Dictionary<uint,NewConfiguredAll31HealthRow> Health=new();public Dictionary<uint,NewOrdinaryMonsterPoseRow> Poses=new();public Dictionary<long,NewConfiguredAll31AttackResult> Results=new();
  public long PoseRevision,PoseWorldRevision,PoseCombatRevision,CombatRevision;public int Deltas;public double MaxStep;
  public uint Track;public NewConfiguredWorldCatalog? Nav;public double HomeX,HomeZ;public NewOrdinaryMonsterPoseRow? Previous;
  public sealed record TraceRow(double X,double Z,double Step,double Leash,bool Segment,bool Moving);
  public List<TraceRow> Trace=new();
  public bool FullPoseReady=>fullPose;
  bool fullPose,expectRejected;long healthEpoch;public List<string> Rejections=new();
  Wire(TcpClient c){client=c;stream=c.GetStream();}
  public static async Task<Wire> Connect(int port,string token,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,NewConfiguredNpcSourceCatalog npcs,string policy,string fullBinding,CancellationToken ct)
  {
   var c=new TcpClient();c.NoDelay=true;await c.ConnectAsync(IPAddress.Loopback,port,ct);var w=new Wire(c);w.catalog=catalog;
   await FrameCodec.WriteJsonAsync(w.stream,NewConfiguredWorldContract.JoinRequest,new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"pose-smoke","pose-smoke",catalog.IdentitySha256,token,npcs.IdentitySha256,policy,NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredManualLevelProtocol.Mode){DefaultGenericBindingIdentity=fullBinding},ct);
   await w.Until(()=>w.Join?.Accepted==true&&w.Life is not null&&w.fullPose,ct);return w;
  }
  static T Read<T>(Packet p)=>JsonSerializer.Deserialize<T>(p.Payload,NewConfiguredWorldContract.Json)??throw new Exception("null frame");
  public async Task Until(Func<bool> done,CancellationToken ct)
  {
   while(!done())
   {
    ct.ThrowIfCancellationRequested();pendingRead??=FrameCodec.ReadAsync(stream,ct);if(await Task.WhenAny(pendingRead,Task.Delay(25,ct))!=pendingRead)continue;var p=await pendingRead??throw new Exception("host closed");pendingRead=null;Capture(p);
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
  {var p=Position!;var route=catalog.FindAuthoritativePath(p.ClientMapId,p.X,p.Z,x,z)??throw new Exception("native path missing");var goal=route[^1];await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(p.MapEpoch,p.Revision,x,z),ct);await Until(()=>Position!.Revision>p.Revision&&Position.X==goal.X&&Position.Z==goal.Z&&PoseWorldRevision==Position.Revision,ct);}
  public async Task Attack(long request,uint id,long poseRevision,CancellationToken ct)
  {var p=Position!;var target=Health[id];await FrameCodec.WriteJsonAsync(stream,NewConfiguredAll31CombatProtocol.Attack,new NewConfiguredAll31Attack(1,request,p.ClientMapId,p.MapEpoch,p.Revision,id,target.Generation,target.TargetRevision){RuntimePoseRevision=poseRevision},ct);await Until(()=>Results.ContainsKey(request),ct);}
  public async Task RejectedMove(double x,double z,CancellationToken ct)
  {var p=Position!;int before=Rejections.Count;expectRejected=true;try{await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(p.MapEpoch,p.Revision,x,z),ct);await Until(()=>Rejections.Count>before,ct);}finally{expectRejected=false;}}
  public async Task Revive(CancellationToken ct)
  {var before=Life!;await FrameCodec.WriteJsonAsync(stream,NewConfiguredOrdinaryPlayerLifeProtocol.Revive,new NewOrdinaryPlayerLifeRevive(1,NewConfiguredOrdinaryPlayerLifeProtocol.Mode,1,before.Scope,Position!.Revision,before.LifeSequence,before.HealthRevision,before.DeathNonce),ct);await Until(()=>Life!.LifeSequence>before.LifeSequence&&Life.Hp==100&&Position!.MapEpoch>before.Scope.MapEpoch&&fullPose&&PoseWorldRevision==Position.Revision,ct);}
  public void Dispose(){client.Dispose();}
 }
}
