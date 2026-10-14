using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Server.GS.WalkStep;
using static Assertions;
if(args.Length!=3)throw new ArgumentException("root maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);if(Directory.Exists(output))throw new IOException("fresh_output_required");Directory.CreateDirectory(output);
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),Path.Combine(output,"save"),args[1],0,AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotSingleHeroMetricAdmission));
var clock=new TestClock();await using var host=new BusinessServer(options,clock);using var wire=new Wire();await host.StartAsync();await wire.Connect(host);Check((await wire.Authenticate()).Success,"actual TCP authentication");var created=await wire.Create("关闭屏障");Check(created.Accepted&&(await wire.Select(created.CharacterId)).Success,"actual created selected lifetime");await wire.Ready();var lease=host.CaptureMobilePlayerSender(created.CharacterId);var registry=(NewMobileRuntimeRegistry)Read(host,"_mobileRegistry")!;object gate=Read(host,"_gate")!;
var observations=new List<object>();
void Observe(string phase)
{
 if(!Monitor.IsEntered(gate))throw new InvalidOperationException("diagnostic gate required");
 observations.Add(new{phase,clientConnected=wire.Connection.Connected,clientReason=wire.Connection.CloseReason,stopCancelled=((CancellationTokenSource)Read(lease.Peer,"Stop")!).IsCancellationRequested,
  peerPresent=((System.Collections.IDictionary)Read(host,"_peers")!).Contains(lease.PeerId),exactScopeHeld=ReferenceEquals(Read(lease.Peer,"MobileWorld"),lease.Selection),runtimeLive=registry.IsLive(lease.Runtime),leaseRetired=lease.Retired,
  exactLinkHeld=ReferenceEquals(((MobilePlayerSenderLease?[])Read(host,"_mobilePlayerLinks")!)[lease.Link],lease)});
}
bool closedWhileGateHeld;
lock(gate)
{
 Observe("ready-before-close");
 // Invoke the actual production signal-only Close method. No direct Stop cancel,
 // synthetic disconnection, runtime mutation, fake Peer or fake finally event.
 lease.Peer.GetType().GetMethod("Close",BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(lease.Peer,null);
 closedWhileGateHeld=SpinWait.SpinUntil(()=>!wire.Connection.Connected,TimeSpan.FromSeconds(2));
 Observe(closedWhileGateHeld?"real-client-closed-finally-gate-blocked":"window-not-observed-before-deadline");
 if(closedWhileGateHeld)
 {
  Check(((CancellationTokenSource)Read(lease.Peer,"Stop")!).IsCancellationRequested,"actual CloseLoop set Stop before socket close");
  Check(registry.IsLive(lease.Runtime)&&!lease.Retired&&ReferenceEquals(Read(lease.Peer,"MobileWorld"),lease.Selection),"client closed while actual server Unselect gate stage remains blocked");
  clock.Advance(56);host.PollMobileBootstrapOnce();Observe("after-original-single-poll-under-same-gate");
  Check(registry.IsLive(lease.Runtime)&&!lease.Retired,"one original Poll is not a retirement completion barrier");
 }
}
// This is an actual-condition wait after releasing the mutex, not a fixed delay.
await wire.Until(()=>!registry.IsLive(lease.Runtime)&&host.MobilePlayerLinkCount==0);
lock(gate)
{
 Observe("actual-unselect-and-peer-removal-completed");
 Check(lease.Retired&&Read(lease.Peer,"MobileWorld") is null&&!((System.Collections.IDictionary)Read(host,"_peers")!).Contains(lease.PeerId),"server finally gate stage actually completed");
}
await host.DisposeAsync();string status=closedWhileGateHeld?"PROVED":"INCONCLUSIVE";
var result=new{status,assertions=Count,claim=closedWhileGateHeld?"Connected=false is not a server-retirement completion barrier; no claim about the prior single failure cause":"Window not observed within bounded deadline; no barrier conclusion",observations};
File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine(JsonSerializer.Serialize(result));
