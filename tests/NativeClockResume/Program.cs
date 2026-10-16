using Jianxia2.BusinessScripts;
using System.Text;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;


if(args.Length is <3 or >4)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
var clock=new TestClock();
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:navigation,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true)),clock);
var clients=new List<MobileBootstrapClient>();int checks=0;long clientMs=2001;bool baseline=args.Length==4&&args[3]=="baseline";
void Check(bool value,string name){if(!value)throw new Exception("ASSERT:"+name);checks++;}
MobileBootstrapClient NewClient(){var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>clientMs);clients.Add(c);return c;}
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label);Thread.Yield();}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}

var held=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
try
{
 host.StartAsync().GetAwaiter().GetResult();
 var original=NewClient();Check(original.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"original connect");
 var auth=Call<AuthResult>(original,Op.AuthRegister,new AuthRequest{Username="c"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")});Check(auth.Success,"actual ticket registration");
 Until(()=>!original.NativeClock.Pending,"original clock drained");
 host.BeforeOutboundWriteForTest=(op,ct)=>{if(op!=4)return Task.CompletedTask;held.TrySetResult();return release.Task.WaitAsync(ct);};
 var resumed=NewClient();Check(resumed.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"replacement connects and sends native3");
 Until(()=>held.Task.IsCompleted,"pre-authentication native4 held at real writer");
 Check(resumed.NativeClock.Pending&&resumed.NativeClock.PongCount==0,"replacement pending before auth");
 string id=resumed.SendControl(Op.AuthResume,new ResumeRequest{Token=auth.Token});
 // The old peer replacement notification proves the successful Resume handler
 // advanced its retirement prefix while the new peer writer remains blocked.
 Until(()=>original.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected,"actual old owner replaced");
 release.TrySetResult();host.BeforeOutboundWriteForTest=null;
 AuthResult? accepted=null;
 Until(()=>{while(resumed.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)accepted=(AuthResult)r.Value;return accepted is not null;},"resume response behind held4");
 Check(accepted!.Success,"resume succeeded");
 if(baseline)
 {
  Check(resumed.NativeClock.Pending&&resumed.NativeClock.PongCount==0,"REPRO auth epoch discarded connection-only pong");
  clientMs+=1001;resumed.Pump();Check(resumed.NativeClock.SentCount==1,"REPRO pending prevents subsequent native ping");
  Console.WriteLine($"BASELINEPASS {checks}");return;
 }
 Check(!resumed.NativeClock.Pending&&resumed.NativeClock.PongCount==1,"pre-auth connection-only pong survives successful resume");
 clientMs+=1001;Until(()=>resumed.NativeClock.PongCount==2,"subsequent source-period native exchange");
 Check(resumed.NativeClock.SentCount==2,"native clock continues after resume");
 Check(original.NativeClock.PongCount==0&&!original.NativeClock.Active,"retired facade cannot retain old clock ownership");
 Console.WriteLine($"FINALPASS {checks}");
}
finally{release.TrySetResult();foreach(var c in clients)c.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
