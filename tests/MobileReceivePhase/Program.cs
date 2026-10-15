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
var clients=new List<MobileBootstrapClient>();System.Net.Sockets.TcpClient? shutdownPeer=null;int checks=0;
void Check(bool value,string name){if(!value)throw new Exception("ASSERT:"+name);checks++;}
MobileBootstrapClient NewClient(){var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableTwoPlayerCrossMap:true,monotonicMilliseconds:()=>0);clients.Add(c);return c;}
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+string.Join(";",clients.Select(c=>$"{c.Phase}/{c.Failure}")));Thread.Yield();}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Fence(MobileBootstrapClient c){int n=c.ObservedOpcodes.Count(x=>x==Op.Pong);c.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>c.ObservedOpcodes.Count(x=>x==Op.Pong)>n,"pong");}
AuthResult Register(MobileBootstrapClient c){Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect");var a=Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username="p"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")});Check(a.Success,"auth");return a;}
uint Create(MobileBootstrapClient c,string name){var r=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(r.Accepted&&r.Saved,"create "+r.Code);return r.CharacterId;}
void Ready(MobileBootstrapClient c){Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"42/Hero56");c.RepeatedPath!.SetNavigation(NavigationMesh.Load(c.Presentation.Map!.InstanceGuid.MapId==8?west:navigation));Fence(c);}
bool Select(MobileBootstrapClient c,uint id)=>Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success;
object[] Members()
{
 var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
 var gate=typeof(BusinessServer).GetField("_gate",flags)!.GetValue(host)!;
 lock(gate)
 {
  var chains=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_mobileRegionPlayers",flags)!.GetValue(host)!;
  var result=new List<object>();
  foreach(var chain in chains.Values)
  {
   var members=(System.Collections.IDictionary)chain!.GetType().GetField("members",flags)!.GetValue(chain)!;
   foreach(System.Collections.DictionaryEntry pair in members)
   {Check(ReferenceEquals(chain.GetType().GetMethod("Resolve",flags)!.Invoke(chain,new[]{pair.Key}),pair.Value),"exact live node resolves");result.Add(pair.Value!);}
  }
  return result.ToArray();
 }
}
long stageSamples=0;
var coreField=typeof(BusinessServer).GetField("_mobileCore",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!;
host.BeforeMobilePlayerSampleValidationForTest=()=>
{
 var core=(Jianxia2.Server.GS.Lifecycle.KCoreServerShell)coreField.GetValue(host)!;
 var stepping=(bool)core.GetType().GetField("_stepping",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(core)!;
 if(!stepping || core.Frame<1)throw new Exception("actual sample outside accepted Core stage");
 stageSamples++;
};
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
 host.StartAsync().GetAwaiter().GetResult();
 var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
 var gate=typeof(BusinessServer).GetField("_gate",flags)!.GetValue(host)!;
 int Pending(){lock(gate){var q=typeof(BusinessServer).GetField("_mobileReceivePending",flags)!.GetValue(host)!;return (int)q.GetType().GetProperty("Count")!.GetValue(q)!;}}
 void WaitOnly(Func<bool> done,string name){long end=Environment.TickCount64+5000;while(!done()){if(Environment.TickCount64>end)throw new TimeoutException(name);Thread.Yield();}}
 // The actual Core gate accepts initial 0==0. Advance it once, then keep
 // the same clock so the next poll rejects its frame but still drains input.
 host.PollMobileBootstrapOnce();
 long initialFrame=((Jianxia2.Server.GS.Lifecycle.KCoreServerShell)coreField.GetValue(host)!).Frame;
 byte[] ping=MobileWorldCodec.EncodePing().Payload;
 using(var raw=new System.Net.Sockets.TcpClient())
 {
  raw.Connect("127.0.0.1",host.Port);
  FrameCodec.WriteAsync(raw.GetStream(),3,ping).GetAwaiter().GetResult();
  WaitOnly(()=>Pending()==1,"pending ping");
  Check(!raw.GetStream().DataAvailable,"no inline dispatch before outer poll");
  host.PollMobileBootstrapOnce();
  using var deadline=new CancellationTokenSource(5000);
  Check(FrameCodec.ReadAsync(raw.GetStream(),deadline.Token).GetAwaiter().GetResult()!.Opcode==4,"rejected Core frame still dispatches pong");
  Check(((Jianxia2.Server.GS.Lifecycle.KCoreServerShell)coreField.GetValue(host)!).Frame==initialFrame,"receive does not fabricate accepted frame");
 }
 using(var raw=new System.Net.Sockets.TcpClient())
 {
  raw.Connect("127.0.0.1",host.Port);FrameCodec.WriteAsync(raw.GetStream(),3,ping).GetAwaiter().GetResult();
  WaitOnly(()=>Pending()==1,"pending cancellation");
  lock(gate)
  {
   var q=typeof(BusinessServer).GetField("_mobileReceivePending",flags)!.GetValue(host)!;
   var node=q.GetType().GetProperty("First")!.GetValue(q)!;
   var item=node.GetType().GetProperty("Value")!.GetValue(node)!;
   var peer=item.GetType().GetField("Peer",flags)!.GetValue(item)!;
   peer.GetType().GetMethod("Close",flags)!.Invoke(peer,null);
  }
  WaitOnly(()=>Pending()==0,"cancel removes pending without timer");
  using var deadline=new CancellationTokenSource(5000);
  Check(FrameCodec.ReadAsync(raw.GetStream(),deadline.Token).GetAwaiter().GetResult() is null,"close completes waiting reader");
 }
 using(var raw=new System.Net.Sockets.TcpClient())
 {
  raw.Connect("127.0.0.1",host.Port);FrameCodec.WriteAsync(raw.GetStream(),3,ping).GetAwaiter().GetResult();
  WaitOnly(()=>Pending()==1,"pending fault");
  int faults=0;host.BeforeHandle=_=>{faults++;throw new IOException("receive_fixture");};
  host.PollMobileBootstrapOnce();host.BeforeHandle=null;
  using var deadline=new CancellationTokenSource(5000);
  Check(FrameCodec.ReadAsync(raw.GetStream(),deadline.Token).GetAwaiter().GetResult() is null,"handler IO failure observed by own Run");
  Check(faults==1&&Pending()==0,"fault consumed once without shared-loop failure");
 }
 var a=NewClient();Register(a);uint ia=Create(a,"跨图甲");var b=NewClient();Register(b);uint ib=Create(b,"跨图乙");
 Check(Select(a,ia),"A select");Ready(a);Check(Select(b,ib),"B select");Ready(b);
 var initialMembers=Members();Check(initialMembers.Length==2,"two ready memberships");
 var ga=ObjGuid.Create(ia,11);var gb=ObjGuid.Create(ib,11);
 Until(()=>a.RemotePlayerScope!.Registry.Count==1&&b.RemotePlayerScope!.Registry.Count==1,"mutual initial82");
 var oldAatB=b.RemotePlayerScope!.Registry.FindController(ga)!;var oldB=handles[ib];
 Travel(a,ia);Until(()=>b.RemotePlayerScope.Registry.Count==0,"old observer83");Check(!oldAatB.Alive,"old remote creation retired");
 Check(Members().Length==1,"transfer before45 only stationary Player linked");
 Ready(a);Check(Members().Length==2,"Ready target adds independent chain node");
 Check(initialMembers.Count(m=>Members().Any(n=>ReferenceEquals(n,m)))==1,"old source node not reused across transfer");
 Check(a.RemotePlayerScope!.Registry.Count==0,"split maps no remote82");Check(oldB.Registry.IsLive(oldB.Handle),"stationary other map root preserved");
 Step();Fence(b);Check(b.Phase==MobileBootstrapPhase.InMap,"old map remains connected after heartbeat");

Check(stageSamples>0,"real TCP samples executed inside Core MainLoop");
 var completedCore=(Jianxia2.Server.GS.Lifecycle.KCoreServerShell)coreField.GetValue(host)!;
 Check(!(bool)completedCore.GetType().GetField("_stepping",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(completedCore)!,"Core returns before portal/test continuation");
 shutdownPeer=new();shutdownPeer.Connect("127.0.0.1",host.Port);
 FrameCodec.WriteAsync(shutdownPeer.GetStream(),3,ping).GetAwaiter().GetResult();
 WaitOnly(()=>Pending()==1,"shutdown pending packet");
 Check(Pending()==1,"real pending request at Host disposal");

}
finally{foreach(var c in clients)c.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();shutdownPeer?.Dispose();}
 var finalQueue=typeof(BusinessServer).GetField("_mobileReceivePending",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(host)!;
 Check((int)finalQueue.GetType().GetProperty("Count")!.GetValue(finalQueue)! == 0,"Host disposal joins reader and clears pending");
 Console.WriteLine($"PASS {checks} mobile receive phase and cross-map checks");
