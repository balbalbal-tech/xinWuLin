using Jianxia2.BusinessHost;
using Jianxia2.MobileMetric;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using Recovered.GS.Configuration;
using System.Reflection;
if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotTwoPlayerRepeatedAdmission);
var clock=new TestClock();
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:navigation,
    MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotTwoPlayerRepeatedAdmission)),clock);
var clients=new List<MobileBootstrapClient>();int checks=0;
void Check(bool value,string name){if(!value)throw new Exception("ASSERT:"+name);checks++;}
MobileBootstrapClient NewClient(){var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableTwoPlayer:true,monotonicMilliseconds:()=>0);clients.Add(c);return c;}
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+string.Join(";",clients.Select(c=>$"{c.Phase}/{c.Failure}")));Thread.Yield();}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Fence(MobileBootstrapClient c){int n=c.ObservedOpcodes.Count(x=>x==Op.Pong);c.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>c.ObservedOpcodes.Count(x=>x==Op.Pong)>n,"pong");}
AuthResult Register(MobileBootstrapClient c){Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect");var a=Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username="p"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")});Check(a.Success,"auth");return a;}
uint Create(MobileBootstrapClient c,string name){var r=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(r.Accepted&&r.Saved,"create "+r.Code);return r.CharacterId;}
void Ready(MobileBootstrapClient c){Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"42/Hero56");c.RepeatedPath!.SetNavigation(NavigationMesh.Load(navigation));Fence(c);}
bool Select(MobileBootstrapClient c,uint id)=>Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success;
// Codec direction and finite-domain checks share the actual Host input module.
void Reject(Action action,string label){bool rejected=false;try{action();}catch(ProtocolException){rejected=true;}Check(rejected,label);}
var encoded=MobileWorldCodec.EncodePlayerTurnRequest(new(0xfedcba98,-450));
Check(encoded.Payload.Length==8&&MobileWorldCodec.DecodePlayerTurnRequest(encoded)==new PlayerTurnRequest(0xfedcba98,-450),"request51 exact8/rawU32/yaw");
Reject(()=>MobileWorldCodec.DecodePlayerTurnRequest(new(51,encoded.Payload[..7])),"short51");
Reject(()=>MobileWorldCodec.DecodePlayerTurnRequest(new(51,encoded.Payload.Concat(new byte[]{0}).ToArray())),"trailing51");
foreach(float angle in new[]{float.NaN,float.PositiveInfinity,float.NegativeInfinity})Reject(()=>MobileWorldCodec.EncodePlayerTurnRequest(new(1,angle)),"finite51");
Reject(()=>MobileWorldCodec.DecodePlayerTurnRequest(MobileWorldCodec.EncodePlayerTurn(new(ObjGuid.Create(1,11),0,90))),"server51 not request51");
var handles=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();var epochs=new Dictionary<uint,uint>();uint epoch=0;
host.BeforeMobilePlayerPublishForTest=(r,h)=>{uint id=uint.Parse(h.Input.CharacterId);handles[id]=(r,h);epochs[id]=++epoch;};
void SendTurn(MobileBootstrapClient c,uint speed,float yaw){var p=MobileWorldCodec.EncodePlayerTurnRequest(new(speed,yaw));c.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(p.Opcode,p.Payload)).GetAwaiter().GetResult();}
try
{
 host.StartAsync().GetAwaiter().GetResult();var a=NewClient();Register(a);uint idA=Create(a,"转向甲");Check(Select(a,idA),"selectA");Ready(a);
 var b=NewClient();Register(b);uint idB=Create(b,"转向乙");Check(Select(b,idB),"selectB");Ready(b);
 Until(()=>a.RemotePlayerScope!.Registry.Count==1&&b.RemotePlayerScope!.Registry.Count==1,"known players");
 var pair=handles[idA];var before=pair.Registry.CaptureMetric(pair.Handle);var remote=b.RemotePlayerScope!.Registry.FindController(ObjGuid.Create(idA,11))!;var creation=remote.CreationIdentity;
 float yaw=(float)(Math.Atan2(before.State.Facing.X,before.State.Facing.Z)*180/Math.PI+90);
 int count=b.ObservedOpcodes.Count(x=>x==51);SendTurn(a,epochs[idA],yaw);Fence(a);Until(()=>b.ObservedOpcodes.Count(x=>x==51)==count+1,"actual remote51");
 var after=pair.Registry.CaptureMetric(pair.Handle);
 Check(after.State.Position==before.State.Position&&!after.State.Moving&&pair.Registry.InspectMetricQueue(pair.Handle).PendingCount==0,"turn never moves or queues");
 var store=(BusinessStore)typeof(BusinessServer).GetField("_store",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
 Check(MobileMetricStorePolicy.Facing(store.State.MobileMetricRecords[idA])==after.State.Facing,"saved canonical facing before remote publication");
 Check(Math.Abs(after.State.Facing.X-Math.Sin(yaw*Math.PI/180))<1e-6&&Math.Abs(after.State.Facing.Z-Math.Cos(yaw*Math.PI/180))<1e-6,"canonical yaw facing");
 Check(ReferenceEquals(creation,remote.CreationIdentity)&&!remote.PathMoving,"existing remote creation/path preserved");
 Check(Math.Abs(Math.IEEERemainder(b.RemotePlayerScope.Project(remote).HeadingDegrees!.Value-yaw,360))<.001,"actual remote receiver projection");
 count=b.ObservedOpcodes.Count(x=>x==51);SendTurn(a,epochs[idA],yaw+360);Fence(a);Fence(b);Check(b.ObservedOpcodes.Count(x=>x==51)==count,"unchanged direction sends nothing");
 var stable=pair.Registry.CaptureMetric(pair.Handle);var bad=pair.Registry.TurnIdlePlayer(pair.Handle,epochs[idA]+100,yaw+20);Check(!bad.Accepted&&pair.Registry.CaptureMetric(pair.Handle)==stable,"wrong epoch no mutation");
 var nav=MetricNavigation.Load(navigation,MobileMapDefinition.Resolve(25,true));var position=stable.State.Position;var target=new[]{new MetricPoint(position.X+1,position.Z),new MetricPoint(position.X-1,position.Z)}.First(p=>nav.ContainsSegment(position,p));
 Check(pair.Registry.EnqueueMetricWalk(pair.Handle,epochs[idA],target).Accepted,"walk pending for refusal");
 var pending=pair.Registry.InspectMetricQueue(pair.Handle);var refused=pair.Registry.TurnIdlePlayer(pair.Handle,epochs[idA],yaw+45);Check(!refused.Accepted&&pair.Registry.InspectMetricQueue(pair.Handle)==pending,"pending walk not swallowed by turn");
 SendTurn(a,epochs[idA]+100,yaw);Until(()=>!pair.Registry.IsLive(pair.Handle),"stale speed retires only sender");Fence(b);Check(b.Phase==MobileBootstrapPhase.InMap,"other Player survives rejected51");
 var c=NewClient();Register(c);uint idC=Create(c,"转向丙");Check(Select(c,idC),"selectC");Ready(c);
 Until(()=>c.RemotePlayerScope!.Registry.FindController(ObjGuid.Create(idB,11)) is not null,"third knows second");
 string snapshotPath=Path.Combine(output,"business-world.json"),backup=snapshotPath+".turn-preserved";
 byte[] preserved=[];int reached=0;string stack="";int beforeFault51=c.ObservedOpcodes.Count(x=>x==51);
 var savedBeforeFault=host.Store.State.MobileMetricRecords[idB];
 host.BeforeHandle=packet=>{if(packet.Opcode!=51)return;host.BeforeHandle=null;savedBeforeFault=host.Store.State.MobileMetricRecords[idB];host.Store.BeforeReplace=()=>{
  host.Store.BeforeReplace=null;reached++;stack=Environment.StackTrace;preserved=File.ReadAllBytes(snapshotPath);
  File.Move(snapshotPath,backup);Directory.CreateDirectory(snapshotPath);
 };};
 SendTurn(b,epochs[idB],45);
 Until(()=>host.UnpublishedRecoveryRequired,"turn save IOException global latch");
 Check(reached==1&&stack.Contains("SaveMobileMetric")&&Directory.Exists(snapshotPath)&&File.ReadAllBytes(backup).SequenceEqual(preserved),"actual turn durable replacement fails preserving old bytes");
 Check(host.Store.State.MobileMetricRecords[idB]==savedBeforeFault,"failed turn does not publish saved record");
 Directory.Delete(snapshotPath);File.Move(backup,snapshotPath);
 Until(()=>b.Phase==MobileBootstrapPhase.Disconnected&&c.Phase==MobileBootstrapPhase.Disconnected,"turn fault EOF closes both live peers");
 Check(c.ObservedOpcodes.Count(x=>x==51)==beforeFault51,"failed turn publishes no remote51");
 Console.WriteLine($"BODY COMPLETE {checks} assertions");

}
finally
{
 host.BeforeHandle=null;host.Store.BeforeReplace=null;
 foreach(var c in clients)c.Dispose();
 try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 catch(InvalidOperationException error)when(host.UnpublishedRecoveryRequired&&error.Message=="ordinary_unpublished_snapshot_shutdown")
 {Console.WriteLine("EXPECTED cold-recovery shutdown refuses unpublished snapshot save");}
}
Console.WriteLine($"PASS {checks} turn51 codec and actual two-peer TCP checks");
