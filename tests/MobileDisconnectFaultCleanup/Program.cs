using System.Collections;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=3)throw new ArgumentException("source maps fresh output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
Directory.CreateDirectory(output);
int checks=0;
void Check(bool b,string label){if(!b)throw new Exception(label);checks++;}
object Field(object o,string n)=>o.GetType().GetField(n,BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance)!.GetValue(o)!;
void Until(Func<bool> f,MobileBootstrapClient? c=null){long end=Environment.TickCount64+8000;while(true){c?.Pump();if(f())return;if(Environment.TickCount64>end)throw new TimeoutException("bounded cleanup:"+c?.Failure);Thread.Sleep(2);}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned q)where T:Versioned{string id=c.SendControl(op,q);T? a=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)a=(T)r.Value;return a is not null;},c);return a!;}
bool HasError(Exception e,string message)=>e.Message==message||(e is AggregateException a&&a.Flatten().InnerExceptions.Any(x=>HasError(x,message)))||(e.InnerException is{} i&&HasError(i,message));
string nav=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
foreach(string fault in new[]{"checkpoint","peer_cancel"})
{
 string save=Path.Combine(output,fault);MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission);
 var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,AdventureNavigationPath:nav,MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission));
 var host=new BusinessServer(options,new FrozenTime());
 host.StartAsync().GetAwaiter().GetResult();
 using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,monotonicMilliseconds:()=>0);
 var credentials=new AuthRequest{Username="f"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")};
 object gate=Field(host,"_gate");
 int Count(string name){lock(gate)return ((IDictionary)Field(host,name)).Count;}
 NewMobileRuntimeRegistry Registry()=>(NewMobileRuntimeRegistry)Field(host,"_mobileRegistry");
 void Connect(bool register){Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect");Check(Call<AuthResult>(client,register?Op.AuthRegister:Op.AuthLogin,credentials).Success,"auth");}
 Connect(true);
 var created=Call<AdventureCreateResult>(client,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="关闭故障",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"durable creation");uint id=created.CharacterId;
 void Select(){Check(Call<ActionResult>(client,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"select");Until(()=>client.Phase==MobileBootstrapPhase.Loading,client);Check(client.CompleteMapLoad(client.ScopeEpoch),"load");Until(()=>client.RepeatedPath is not null,client);client.RepeatedPath!.SetNavigation(MobileOnePathState.LoadNavigation(nav));Until(()=>client.RepeatedPath.CanClick,client);}
 Select();
 // Normal repeated disconnect has no save operation. Keep a throwing hook armed
 // to prove it is not silently retried, and do not label this a save-failure test.
 int saves=0;
 host.Store.BeforeReplace=()=>{Interlocked.Increment(ref saves);throw new IOException("disconnect_should_not_save");};
 var oldHandle=host.MobileAdmissionDiagnostics.Handle!;var oldState=client.RepeatedPath!;
 client.Disconnect();Until(()=>Count("_peers")==0&&Count("_selected")==0);
 Check(saves==0,"ordinary repeated disconnect performs no save");
 Check(oldState.IsRetired&&!Registry().IsLive(oldHandle),"ordinary disconnect retires exact runtime");
 host.Store.BeforeReplace=null;
 Connect(false);Select();
 var activeHandle=host.MobileAdmissionDiagnostics.Handle!;
 var activeState=client.RepeatedPath!;
 string disk=Path.Combine(save,"business-world.json");byte[] durable=File.ReadAllBytes(disk);
 Exception? shutdownFailure=null;
 if(fault=="checkpoint")
 {
  saves=0;host.Store.BeforeReplace=()=>{Interlocked.Increment(ref saves);throw new IOException("injected_shutdown_replace");};
  try{host.DisposeAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(8)).GetAwaiter().GetResult();}catch(Exception e){shutdownFailure=e;}
  Check(saves>0,"final checkpoint actually attempted replacement");
  Check(shutdownFailure is not null&&HasError(shutdownFailure,"shutdown_snapshot_failed"),"checkpoint failure is reported");
  Check(File.ReadAllBytes(disk).SequenceEqual(durable),"failed shutdown preserves durable bytes");
 }
 else
 {
  object peer;
  lock(gate){peer=((IDictionary)Field(host,"_peers")).Values.Cast<object>().Single();}
  var stop=(CancellationTokenSource)Field(peer,"Stop");
  using var registration=stop.Token.Register(()=>throw new InvalidOperationException("injected_peer_cancel_callback"));
  // Remote EOF invokes Run.finally -> CloseLoop; cancellation callback failure
  // must not skip socket disposal/peer removal or hide the original failure.
  var tcp=(TcpClient)Field(peer,"Client");tcp.Client.Shutdown(SocketShutdown.Both);
  Until(()=>Count("_peers")==0&&Count("_selected")==0);
  Until(()=>client.Phase==MobileBootstrapPhase.Disconnected,client);
  Check(activeState.IsRetired&&!Registry().IsLive(activeHandle),"throwing cancellation still retires runtime");
  Connect(false);Select();
  Check(client.RepeatedPath!.CanClick,"same host accepts fresh login after cancellation callback failure");
  client.Disconnect();Until(()=>Count("_peers")==0&&Count("_selected")==0);
  try{host.DisposeAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(8)).GetAwaiter().GetResult();}catch(Exception e){shutdownFailure=e;}
  Check(shutdownFailure is not null&&HasError(shutdownFailure,"injected_peer_cancel_callback"),"original cancellation callback exception retained");
 }
 Until(()=>client.Phase==MobileBootstrapPhase.Disconnected,client);
 Check(Count("_peers")==0&&Count("_selected")==0,"failed shutdown leaves no peers or character reservations");
 Check(activeState.IsRetired,"client retires previous state");
 // Reopening the same dedicated directory also proves exclusive save lock release.
 host=new BusinessServer(options,new FrozenTime());gate=Field(host,"_gate");host.StartAsync().GetAwaiter().GetResult();
 Connect(false);Select();
 Check(Count("_selected")==1&&host.MobileAdmissionDiagnostics.Live,"cold reopen has exactly one live selected runtime");
 Check(client.RepeatedPath!.CanClick,"cold reopen fresh movement owner");
 client.Disconnect();Until(()=>Count("_peers")==0&&Count("_selected")==0);
 host.DisposeAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(8)).GetAwaiter().GetResult();
 Check(true,"normal final disposal succeeds");
}
Console.WriteLine($"PASS {checks} actual Host TCP fault-cleanup checks; checkpoint and cancellation failure boundaries explicit; no production changes.");

// Freeze callback admission while testing cleanup, so the save hook cannot be
// consumed by an unrelated periodic canonical heartbeat. No source clock change.
internal sealed class FrozenTime:TimeProvider
{ public override long TimestampFrequency=>1000; public override long GetTimestamp()=>0; public override DateTimeOffset GetUtcNow()=>DateTimeOffset.UnixEpoch.AddDays(20000); }
