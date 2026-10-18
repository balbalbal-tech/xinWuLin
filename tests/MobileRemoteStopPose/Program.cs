using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
// Actual production facade/router, registry, projection and codecs; synthetic receipts.
// Reflection installs admitted scopes; this is not a Host battle or GUI test.
int checks = 0;
void Check(bool yes, string label) { if (!yes) throw new Exception("FAIL " + label); checks++; Console.WriteLine("PASS " + label); }
void Field(MobileBootstrapClient c, string n, object? v) => typeof(MobileBootstrapClient).GetField(n, BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(c,v);
object? Call(MobileBootstrapClient c, string n, params object[] args)
{
    try { return typeof(MobileBootstrapClient).GetMethod(n, BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(c,args); }
    catch (TargetInvocationException e) when (e.InnerException is not null) { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw(); throw; }
}
long clock=0;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,monotonicMilliseconds:()=>clock,
 enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,
 enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableRemoteCombatPreview:true);
var auth=(AuthRequest)Call(client,"PrepareRemoteCombatPreviewAuthentication",Op.AuthLogin,new AuthRequest())!;
var resume=(ResumeRequest)Call(client,"PrepareRemoteCombatPreviewAuthentication",Op.AuthResume,new ResumeRequest())!;
Check(auth.RemoteCombatPreview&&resume.RemoteCombatPreview&&!auth.CombatLuohanTiming,"auth and resume request preview without observer timing");
using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();var accept=listener.AcceptTcpClientAsync();
Check(await client.Connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"transport connected");
using var peer=await accept;
var hero=ObjGuid.Create(42,11);var caster=ObjGuid.Create(43,11);var npc=ObjGuid.Create(28732,10);var map=InstGuid.Create(1,8,1);
var ordinary=new New_OrdinaryRenderScope(hero,map,2,OrdinaryAdmissionPolicy.CanonicalCreatureV1,crossMapEntries:true,allowCombatNpc:true);
var remote=new New_OrdinaryRenderScope(hero,map,1,OrdinaryAdmissionPolicy.RemotePlayerV1,true,allowCrossMapRemote:true,allowEquipment:true);
MobilePacket CreateNpc()
{
 var d=MobileOrdinaryDefinitions.ForMap(8,true,includeCombatNpc:true).Single(x=>x.SpawnId==npc.Uid);
 var body=new CreatureCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=map,Position=new(d.X,d.Y,d.Z),Direction=new(-1,0,0),ModelId=d.ModelId,LifeTimeMilliseconds=-1},Unit=new(){CharPrototypeId=d.PrototypeId},Creature=new(){SpawnId=npc.Uid,NameOverride=d.Name}};
 body.Values32[4]=1;body.Values64[3]=body.Values64[4]=144;return MobileWorldCodec.EncodeCreateObject(new(npc,body),hero);
}
MobilePacket CreateRemote()
{
 var body=new PlayerCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=map,Direction=new(0,0,1)},Unit=new(){CharPrototypeId=900},Player=new(){Name="observer caster",CreateConfigId=1011}};
 body.Player.VisibleEquipment.Add(new ItemInSlot{Slot=10,Item=new ItemProp{TypeId=1006,Count=1}});
 body.Values32[4]=1;body.Values32[9]=BitConverter.SingleToInt32Bits(2);body.Values64[3]=body.Values64[4]=100;
 return MobileWorldCodec.EncodeCreateObject(new(caster,body),hero);
}
ordinary.Receive(CreateNpc());remote.Receive(CreateRemote());
Field(client,"<Phase>k__BackingField",MobileBootstrapPhase.InMap);Field(client,"<EnteredMap>k__BackingField",new PlayerEnterMap(hero,map,default,new(0,0,1)));
Field(client,"<OrdinaryScope>k__BackingField",ordinary);Field(client,"<RemotePlayerScope>k__BackingField",remote);
var ownerType=typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!;
Field(client,"_worldOwner",Activator.CreateInstance(ownerType,client.InstanceId,0L,0L,hero));
Field(client,"_starter261Accepted",true);Field(client,"_combatPracticeAccepted",true);
var lesson=client.CombatPractice;var hp=ordinary.Registry.FindController(npc)!.Snapshot().Body.Values64[3];
void World(MobilePacket p)=>Call(client,"HandleWorld",p);
MobileSpellStage Stage(uint serial=1,ulong instance=77,uint duration=0)=>new(caster,default,new(0,0,1),instance,11069,1,npc,default,serial,0,duration,0,1);
void Emit(ushort op,uint serial=1,ulong instance=77)=>World(MobileWorldCodec.EncodeSpellStage(op,Stage(serial,instance,op switch{194=>166,195=>300,_=>0})));
MobileSpellStop Stop(uint serial=1,ulong instance=77,bool cancel=false)=>new(caster,default,new(0,0,1),instance,11069,1,npc,default,serial,0,cancel,cancel?1:0);
Field(client,"_remoteCombatPreviewAccepted",true);
var remoteEntry=remote.Registry.FindController(caster)!;
Vector3f Pos()=>remote.Project(remoteEntry).Position;
Vector3f Net()=>remoteEntry.Snapshot().Body.Locatable.Position;
void Begin(uint serial,ulong instance){Emit(193,serial,instance);Emit(194,serial,instance);Emit(195,serial,instance);}
void Terminal(uint serial,ulong instance,Vector3f position,Vector3f direction,bool cancel=false)=>
 World(MobileWorldCodec.EncodeSpellStop(Stop(serial,instance,cancel) with{Position=position,Direction=direction}));
void Motion(ushort op,Vector3f pos,Vector3f dir,Vector3f destination=default)
{
 var w=new PacketWriter();w.Guid(caster);w.U32(1);w.Vec3(pos);w.Vec3(dir);
 if(op==47){w.Vec3(destination);w.F32(0);w.U32(0);w.U32(1);w.Vec3(destination);}
 remote.ReceiveRemoteMotion(new(op,w.ToArray()));
}
Begin(1,77);
Motion(49,new(10,0,0),new(0,0,1));
Check(remoteEntry.StopCorrectionActive,"actual49 has a pending smooth correction before197");
var terminalPosition=new Vector3f(3,7,4);var terminalDirection=new Vector3f(-2,5,0);
Terminal(1,77,terminalPosition,terminalDirection);
if(args.Contains("--baseline"))
{
 Check(client.RemoteCombatContextCount==0&&client.RemoteCombatEvents[^1].Position!=terminalPosition&&
  Pos()!=new Vector3f(3,0,4)&&remoteEntry.StopCorrectionActive,"BASELINE REPRODUCED:197 ends root but drops final pose and leaves old Smooth active");
 Console.WriteLine($"BASELINEPASS {checks}; actual production consumer, synthetic receipts");return;
}
Check(client.RemoteCombatEvents[^1].Position==terminalPosition&&client.RemoteCombatEvents[^1].Direction==terminalDirection,"197 receipt preserves raw terminal vectors, not193 start vectors");
Check(Pos()==new Vector3f(3,0,4)&&remote.Project(remoteEntry).HeadingDegrees==-90,"render pose uses terminal values with original PositionReal/DirectionReal Y flattening");
Check(Net()==default&&remoteEntry.Snapshot().Body.Locatable.Direction==new Vector3f(0,0,1),"197 does not write Locatable network transform");
Check(!remoteEntry.StopCorrectionActive,"197 aborts previous Smooth Stop mode");
remote.AdvanceStopCorrections(.2f);
Check(Pos()==new Vector3f(3,0,4)&&Net()==default,"aborted smooth step cannot overwrite terminal pose");
Check(remote.Project(remoteEntry).VisibleEquipment!.Single().Item.TypeId==1006,"terminal pose retains actual equipped spear");
Check(client.CombatPractice==lesson&&client.CombatPracticeEvents.Count==0&&ordinary.Registry.FindController(npc)!.Snapshot().Body.Values64[3]==hp,"private combat and target HP untouched");
var originalPosition=Pos();Terminal(1,77,new(99,0,99),new(1,0,0));
Check(Pos()==originalPosition,"duplicate197 cannot move completed root");
Begin(2,78);Terminal(1,77,new(99,0,99),new(1,0,0));
Check(Pos()==originalPosition&&client.RemoteCombatContextCount==1,"old197 cannot move a newer current root");
Terminal(2,78,new(5,0,6),new(1,0,0),true);
Check(Pos()==new Vector3f(5,0,6)&&client.RemoteCombatEvents[^1].IsCanceled,"actual cancellation197 also applies its final pose");
// A retained PathMove is distinct from SmoothMove's speed correction. Abort
// must remove only the correction multiplier, not the path/turn/cursor itself.
Motion(47,new(8,0,0),new(1,0,0),new(10,0,0));Begin(3,79);
var pathBefore=(PlayerCreateBody)remoteEntry.Snapshot().Body;
Terminal(3,79,new(30,0,30),new(-1,0,0));
var pathAfter=(PlayerCreateBody)remoteEntry.Snapshot().Body;
Check(pathAfter.Player.HasPlayerNavPath&&pathAfter.Player.PlayerNavPath.Points.SequenceEqual(pathBefore.Player.PlayerNavPath.Points)&&
 pathAfter.Player.PlayerNavPath.MovePathIndex==pathBefore.Player.PlayerNavPath.MovePathIndex,"197 preserves original PathMove points and cursor");
Check(Pos()==new Vector3f(30,0,30)&&Net()==default,"real terminal pose remains separate from the retained path origin");
remote.AdvanceStopCorrections(.25f);
Check(Math.Abs(Net().X-.5f)<.00001f&&Net().Z==0&&Pos()==Net(),"next actual path frame resumes net motion at speed2 without old1.5 Sync multiplier");
// An independent turn likewise survives;197 is not49 and is not a path reset.
var tw=new PacketWriter();tw.Guid(caster);tw.Vec3(Net());tw.Vec3(new(1,0,0));tw.Vec3(new(0,0,-1));remote.ReceiveTurn(new(219,tw.ToArray()));
Begin(4,80);Terminal(4,80,new(7,0,8),new(-1,0,0));
Check(remoteEntry.Snapshot().Body.Unit.Move.IsTurning&&remoteEntry.Snapshot().Body.Unit.Move.TargetDirection==new Vector3f(0,0,-1),"197 does not erase independent turn target");
// Full82 is a reset; the old197 must not revive either its pose or old correction.
Call(client,"ObserveRemoteCombatLifecycle",CreateRemote());remote.Receive(CreateRemote());remoteEntry=remote.Registry.FindController(caster)!;
Check(Pos()==default,"full82 clears old terminal presentation overlay");
Terminal(4,80,new(99,0,99),new(1,0,0));Check(Pos()==default,"old197 after full82 reset is ignored");
Begin(5,81);ordinary.ApplyDead(npc,true);Terminal(5,81,new(9,0,10),new(0,0,-1));
Check(Pos()==new Vector3f(9,0,10)&&!client.RemoteCombatEvents[^1].IsCanceled,"same-creation target death still permits current normal197");
ordinary.ApplyDead(npc,false);
Begin(6,82);var deadRoot=client.RemoteCombatEvents[^1];remote.Registry.ApplyDead(caster,true);remote.Registry.ApplyDead(caster,false);
Terminal(6,82,new(99,0,99),new(1,0,0));Check(Pos()==new Vector3f(9,0,10)&&!client.CurrentRemoteCombatEvent(deadRoot),"same-Pump caster death/revive does not grant old197");
var removal=new PacketWriter();removal.Guid(caster);World(new(83,removal.ToArray()));Call(client,"ObserveRemoteCombatLifecycle",CreateRemote());remote.Receive(CreateRemote());
remoteEntry=remote.Registry.FindController(caster)!;Terminal(6,82,new(99,0,99),new(1,0,0));Check(Pos()==default,"83/new82 creation cannot inherit old terminal pose");
Begin(7,83);Terminal(7,83,new(2,0,3),new(1,0,0));
remote.ApplyRelocate(caster,new(11,0,12),new(0,0,1));Check(Pos()==new Vector3f(11,0,12)&&Net()==Pos(),"later actual64 relocation takes presentation ownership");
Begin(8,84);Terminal(8,84,new(4,0,5),new(1,0,0));Motion(49,new(6,0,7),new(0,0,-1));remote.AdvanceStopCorrections(.3f);
Check(Pos()==new Vector3f(6,0,7)&&Pos()==Net(),"later actual49 correction takes presentation ownership");
// The existing weapon-aware idle selector is correct; this task does not alter it.
foreach(var pair in new[]{(1006u,"q_stand2_m1"),(1008u,"g_stand2_m1"),(1001u,"d_stand2_m1"),(0u,"k_stand2_m1")})
 Check(Jianxia2.Client.World.SourceEquippedLocomotion.Select(1,Jianxia2.Client.World.SourceEquippedLocomotion.ThirdClass(pair.Item1),false).SourceClip==pair.Item2,"existing exact idle mapping "+pair.Item1);
Call(client,"RetireMapScope");Check(!client.CanUseRemoteCombatPreview&&client.RemoteCombatContextCount==0,"scope retirement still clears remote root");
Console.WriteLine($"FINALPASS {checks} remote197 terminal-pose production checks; synthetic receipts, no GUI");
