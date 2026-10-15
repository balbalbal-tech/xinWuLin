using System.Reflection;
using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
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
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:navigation,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true)),clock);
var clients=new List<MobileBootstrapClient>();int checks=0;
void Check(bool value,string name){if(!value)throw new Exception("ASSERT:"+name);checks++;}
void Step(){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();Thread.Yield();}
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(!done()){Step();if(Environment.TickCount64>end)throw new TimeoutException(label+":"+string.Join(";",clients.Select(c=>$"{c.Phase}/{c.Failure}")));}}
MobileBootstrapClient NewClient(){var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,monotonicMilliseconds:()=>0);clients.Add(c);return c;}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Fence(MobileBootstrapClient c){int n=c.ObservedOpcodes.Count(x=>x==Op.Pong);c.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>c.ObservedOpcodes.Count(x=>x==Op.Pong)>n,"healthy pong");}
uint Admit(MobileBootstrapClient c,string name)
{
 Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect "+name);
 Check(Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username="p"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")}).Success,"auth "+name);
 var made=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(made.Accepted&&made.Saved,"create "+name);
 Check(Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=made.CharacterId}).Success,"select "+name);Ready(c);return made.CharacterId;
}
void Ready(MobileBootstrapClient c){Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"42/Hero56");c.RepeatedPath!.SetNavigation(NavigationMesh.Load(c.Presentation.Map!.InstanceGuid.MapId==8?west:navigation));Fence(c);}
var handles=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
var roots=new Dictionary<uint,object>();var epochs=new Dictionary<uint,uint>();uint epoch=0;
host.BeforeMobilePlayerPublishForTest=(r,h)=>{uint id=uint.Parse(h.Input.CharacterId);var runtime=r.Inspect(h);if(roots.TryGetValue(id,out var old))Check(ReferenceEquals(old,runtime.RootLifetime),"healthy root retained across portal");roots[id]=runtime.RootLifetime;handles[id]=(r,h);epochs[id]=++epoch;};
var originalError=Console.Error;var diagnostics=new StringWriter();Console.SetError(TextWriter.Synchronized(diagnostics));
try
{
 host.StartAsync().GetAwaiter().GetResult();var first=NewClient();uint firstId=Admit(first,"FirstPeer");var last=NewClient();uint lastId=Admit(last,"LastPeer");
 Until(()=>first.RemotePlayerScope!.Registry.Count==1&&last.RemotePlayerScope!.Registry.Count==1,"mutual players");
 var order=new List<uint>();host.BeforeMobileMetricHeartbeatForTest=id=>order.Add(id);
 Step();Check(order.Count==2&&order.Distinct().Count()==2,"actual two-player heartbeat visit order captured");
 uint victim=order[^1];var survivor=victim==firstId?last:first;
 var oldScopes=clients.Select(c=>(Ordinary:c.OrdinaryScope!,Remote:c.RemotePlayerScope!)).ToArray();
 var oldState=survivor.RepeatedPath!;
 var nav=NavigationMesh.Load(navigation);var start=oldState.Motion.Position;
 var destination=nav.Closest(new(start.X+3,0,start.Z));
 Check(survivor.RequestRepeatedPath(new(destination.X,0,destination.Z)),"real facade walk admitted before fault");
 var oldOperation=oldState.ActiveOperation!;Check(oldOperation is not null&&oldState.Motion.Moving,"old prediction active");
 Fence(survivor);Check(oldState.Motion.Moving&&ReferenceEquals(oldOperation,oldState.ActiveOperation),"prediction still active at fault boundary");order.Clear();
 int injected=0;host.BeforeMobileMetricHeartbeatForTest=id=>{order.Add(id);if(id==victim){injected++;var actualRoot=(Recovered_NpcFreshConstruction)roots[id];
 typeof(Recovered_NpcFreshConstruction).GetMethod("WriteCurrent",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(actualRoot,new object[]{0xd2,new Recovered_NpcCurrentByte(0xd2,false,null,null,null)});
 Check(!actualRoot.CopyCurrentRange(0xd2,1)[0].IsKnown,"actual held d2 field unknown");}};
 Step();host.BeforeMobileMetricHeartbeatForTest=null;
 Check(injected==1&&order.Count==2&&order[^1]==victim,"unknown fault injected in actual last visited player");
 Check(host.UnpublishedRecoveryRequired,"global cold-recovery latch set");
 Check(host.MobileAdmissionDiagnostics.LastFailure?.Contains("Unknown held field +d2")==true,"actual source heartbeat Unknown read reached fatal catch");
 // No new walk, stop or keepalive is sent after the fault. EOF alone must retire both facades.
 Until(()=>clients.All(c=>c.Phase==MobileBootstrapPhase.Disconnected),"both clients observe EOF without new input");
 Until(()=>host.MobilePlayerLinkCount==0,"all player connections retired");
 Check(handles.Values.All(h=>!h.Registry.IsLive(h.Handle)),"both runtime handles revoked");
 Check(oldScopes.All(s=>!s.Ordinary.Registry.Active&&!s.Remote.Registry.Active),"old ordinary and remote registries retired");
 Check(oldState.IsRetired&&oldState.ActiveOperation is null&&!oldState.Motion.Moving,"existing prediction retired by EOF");
 var retired=oldState.Motion;oldState.Advance(oldOperation!,.125);
 Check(oldState.Motion==retired&&!oldState.TryComplete(oldOperation!)&&oldState.DrainActions().Count==0,"obsolete prediction callbacks cannot move or emit");
 foreach(var c in clients)
 {
  Check(c.RepeatedPath is null&&c.OnePath is null&&c.TransitionMotion is null,"facade movement references cleared");
  Check(c.Presentation.Map is null&&c.Presentation.Hero is null&&c.Presentation.Npcs.Count==0,"presentation emptied");
  Check(c.OrdinaryScope is null&&c.RemotePlayerScope is null&&c.HeroAttributes is null,"ordinary remote and hero scopes retired");
  Check(!c.RequestRepeatedPath(new(destination.X,0,destination.Z))&&!c.RequestRepeatedStop(),"disconnected facade refuses movement");
 }
 Check(host.UnpublishedRecoveryRequired,"cold-recovery latch remains sticky");
 // One new TCP peer after actual fatal recovery. Business controls must refuse
 // before authentication or persistence, and native Ready cannot create a scope.
 string save=Path.Combine(output,"business-world.json");
 byte[] durableBefore=File.ReadAllBytes(save);
 using var fresh=new TcpClient();fresh.Connect("127.0.0.1",host.Port);
 using var stream=fresh.GetStream();
 ActionResult Rejected(ushort op,Versioned request)
 {
  request=request with {RequestId=Guid.NewGuid().ToString("N")};
  FrameCodec.WriteAsync(stream,op,JsonSerializer.SerializeToUtf8Bytes(request,request.GetType(),WireJson.Options)).GetAwaiter().GetResult();
  var read=FrameCodec.ReadAsync(stream);
  Until(()=>read.IsCompleted,"fresh cold-recovery response "+op);
  var packet=read.GetAwaiter().GetResult();
  Check(packet is not null&&packet.Opcode==Op.Result,"fresh request has diagnostic Result only "+op);
  var result=packet!.Json<ActionResult>();
  Check(result.RequestId==request.RequestId&&result.RequestOpcode==op&&!result.Success&&result.Error=="business_cold_reload_required","fresh request cold reload refusal "+op);
  return result;
 }
 Rejected(Op.AuthRegister,new AuthRequest{Username="cold"+Guid.NewGuid().ToString("N")[..12],Password="not-used"});
 Rejected(Op.AuthLogin,new AuthRequest{Username="does-not-exist",Password="not-used"});
 Rejected(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="NeverCreated",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Rejected(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=firstId});
 Check(durableBefore.SequenceEqual(File.ReadAllBytes(save)),"fresh register login create select leave persisted business bytes unchanged");
 Check(host.MobilePlayerLinkCount==0,"fresh refused requests create no Player connection");
 var ready=MobileWorldCodec.EncodeLoadMapFinish();
 FrameCodec.WriteAsync(stream,ready.Opcode,ready.Payload).GetAwaiter().GetResult();
 var eof=FrameCodec.ReadAsync(stream);Until(()=>eof.IsCompleted,"fresh unselected Ready closes");
 Check(eof.GetAwaiter().GetResult() is null,"fresh Ready has EOF and no successful map publication");
 Check(host.UnpublishedRecoveryRequired&&host.MobilePlayerLinkCount==0,"cold reload remains required after fresh connection");

}
finally
{
 host.BeforeMobileMetricHeartbeatForTest=null;
 foreach(var c in clients)c.Dispose();
 try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 catch(InvalidOperationException error)when(host.UnpublishedRecoveryRequired&&error.Message=="ordinary_unpublished_snapshot_shutdown")
 {Console.WriteLine("EXPECTED cold-recovery shutdown refuses unpublished snapshot save");}
 finally{Console.SetError(originalError);Console.Error.Write(diagnostics.ToString());}
}
Console.WriteLine($"PASS {checks} global-fatal and cold-recovery entry actual TCP assertions");
