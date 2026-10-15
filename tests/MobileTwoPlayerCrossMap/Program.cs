using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using Jianxia2.MobileMetric;
if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotTwoPlayerCrossMapAdmission);
var clock=new TestClock();
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:navigation,
    MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotTwoPlayerCrossMapAdmission,MobileNavigationPath:west)),clock);
var clients=new List<MobileBootstrapClient>();int checks=0;
void Check(bool value,string name){if(!value)throw new Exception("ASSERT:"+name);checks++;}
MobileBootstrapClient NewClient(){var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableTwoPlayerCrossMap:true,monotonicMilliseconds:()=>0);clients.Add(c);return c;}
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){foreach(var c in clients)c.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+string.Join(";",clients.Select(c=>$"{c.Phase}/{c.Failure}")));Thread.Yield();}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Fence(MobileBootstrapClient c){int n=c.ObservedOpcodes.Count(x=>x==Op.Pong);c.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>c.ObservedOpcodes.Count(x=>x==Op.Pong)>n,"pong");}
AuthResult Register(MobileBootstrapClient c){Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect");var a=Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username="p"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")});Check(a.Success,"auth");return a;}
uint Create(MobileBootstrapClient c,string name){var r=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(r.Accepted&&r.Saved,"create "+r.Code);return r.CharacterId;}
void Ready(MobileBootstrapClient c){Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"42/Hero56");c.RepeatedPath!.SetNavigation(NavigationMesh.Load(c.Presentation.Map!.InstanceGuid.MapId==8?west:navigation));Fence(c);}
bool Select(MobileBootstrapClient c,uint id)=>Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success;
var handles=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
uint epoch=0;var epochs=new Dictionary<uint,uint>();
host.BeforeMobilePlayerPublishForTest=(r,h)=>{uint id=uint.Parse(h.Input.CharacterId);handles[id]=(r,h);epochs[id]=++epoch;};

void Step(){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();}
void SendPoint(MobileBootstrapClient c,uint id,Vector3f point)
{
 var h=handles[id];var state=h.Registry.CaptureMetric(h.Handle);var p=state.State.Position;
 var packet=MobileWorldCodec.EncodeWalkRequest(new(epochs[id],new((float)p.X,0,(float)p.Z),new(0,0,1),point,0,0,Array.Empty<Vector3f>()));
 c.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(packet.Opcode,packet.Payload)).GetAwaiter().GetResult();Fence(c);
}
void Travel(MobileBootstrapClient c,uint id)
{
 uint from=c.Presentation.Map!.InstanceGuid.MapId;var portal=MobileWalkPortal.ForMap(from);var nav=NavigationMesh.Load(from==8?west:navigation);
 var h=handles[id];var p=h.Registry.CaptureMetric(h.Handle).State.Position;
 var route=nav.FindPath(new((float)p.X,0,(float)p.Z),nav.Closest(new((float)portal.X,0,(float)portal.Z)))??throw new Exception("route missing");
 foreach(var point in route)
 {
  if(!h.Registry.IsLive(h.Handle))break;SendPoint(c,id,new(point.X,0,point.Z));
  for(int i=0;i<2000;i++){Step();if(!h.Registry.IsLive(h.Handle))break;var current=h.Registry.CaptureMetric(h.Handle).State.Position;if(MetricPoint.Distance(current,new(point.X,point.Z))<.001)break;if(i==1999)throw new TimeoutException("route step");}
 }
 Until(()=>c.Phase==MobileBootstrapPhase.Loading,"portal44");Check(!h.Registry.IsLive(h.Handle),"old map runtime retired");Check(c.Presentation.Map!.InstanceGuid.MapId==portal.TargetMapId,"target map exact");
}
try
{
 host.StartAsync().GetAwaiter().GetResult();var a=NewClient();Register(a);uint ia=Create(a,"跨图甲");var b=NewClient();Register(b);uint ib=Create(b,"跨图乙");
 Check(Select(a,ia),"A select");Ready(a);Check(Select(b,ib),"B select");Ready(b);
 var ga=ObjGuid.Create(ia,11);var gb=ObjGuid.Create(ib,11);
 Until(()=>a.RemotePlayerScope!.Registry.Count==1&&b.RemotePlayerScope!.Registry.Count==1,"mutual initial82");
 var oldAatB=b.RemotePlayerScope!.Registry.FindController(ga)!;var oldB=handles[ib];
 Travel(a,ia);Until(()=>b.RemotePlayerScope.Registry.Count==0,"old observer83");Check(!oldAatB.Alive,"old remote creation retired");
 Ready(a);Check(a.RemotePlayerScope!.Registry.Count==0,"split maps no remote82");Check(oldB.Registry.IsLive(oldB.Handle),"stationary other map root preserved");
 Step();Fence(b);Check(b.Phase==MobileBootstrapPhase.InMap,"old map remains connected after heartbeat");
 Travel(b,ib);Ready(b);Until(()=>a.RemotePlayerScope!.Registry.Count==1&&b.RemotePlayerScope!.Registry.Count==1,"reunite8");
 Check(ReferenceEquals(handles[ia].Registry,handles[ib].Registry),"same target registry");Check(!ReferenceEquals(handles[ia].Registry,oldB.Registry),"different map registry");
 var atB=b.RemotePlayerScope.Registry.FindController(ga)!;Check(!ReferenceEquals(atB,oldAatB),"new remote creation on reunion");
 Travel(a,ia);Ready(a);Until(()=>b.RemotePlayerScope.Registry.Count==0,"split return83");Travel(b,ib);Ready(b);
 Until(()=>a.RemotePlayerScope!.Registry.Count==1&&b.RemotePlayerScope!.Registry.Count==1,"reunite25");
 Check(host.MobilePlayerLinkCount==2,"two exact leases after roundtrip");
 var pairA=handles[ia];var pairB=handles[ib];var portal=MobileWalkPortal.ForMap(25);var nav=NavigationMesh.Load(navigation);
 var start=pairA.Registry.CaptureMetric(pairA.Handle).State.Position;
 Check(start==pairB.Registry.CaptureMetric(pairB.Handle).State.Position,"same arrival before simultaneous route");
 var route=nav.FindPath(new((float)start.X,0,(float)start.Z),nav.Closest(new((float)portal.X,0,(float)portal.Z)))!;
 bool bothOneFrame=false;
 foreach(var point in route)
 {
  if(!pairA.Registry.IsLive(pairA.Handle))break;SendPoint(a,ia,new(point.X,0,point.Z));SendPoint(b,ib,new(point.X,0,point.Z));
  for(int i=0;i<2000;i++)
  {
   uint before=epoch;Step();if(epoch-before==2)bothOneFrame=true;
   if(!pairA.Registry.IsLive(pairA.Handle)||!pairB.Registry.IsLive(pairB.Handle))break;
   if(MetricPoint.Distance(pairA.Registry.CaptureMetric(pairA.Handle).State.Position,new(point.X,point.Z))<.001&&MetricPoint.Distance(pairB.Registry.CaptureMetric(pairB.Handle).State.Position,new(point.X,point.Z))<.001)break;
   if(i==1999)throw new TimeoutException("simultaneous route");
  }
 }
 Until(()=>a.Phase==MobileBootstrapPhase.Loading&&b.Phase==MobileBootstrapPhase.Loading,"both portal44");
 Check(bothOneFrame,"both portal transactions processed in one accepted frame");Ready(a);Ready(b);
 Until(()=>a.RemotePlayerScope!.Registry.Count==1&&b.RemotePlayerScope!.Registry.Count==1,"simultaneous reunion8");
 Check(host.MobilePlayerLinkCount==2,"simultaneous transfer preserves two leases");

}
finally{foreach(var c in clients)c.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Console.WriteLine($"PASS {checks} two-player crossmap actual TCP checks");
