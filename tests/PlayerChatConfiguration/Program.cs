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
try
{
 host.StartAsync().GetAwaiter().GetResult();var a=NewClient();Register(a);uint idA=Create(a,"任务甲");Check(Select(a,idA),"select");Ready(a);
 var admission=host.InspectMobilePlayerPreCheckerAdmission(idA);
 Check(!admission.ReadyForCoordinator,"incomplete Player remains disabled");
 Check(host.MobileChatConfiguration is {TaskValue:2012,IntervalFrames:1044},"actual Host original config");
 var config=host.MobileChatConfiguration!;
 Check(config.ReadField32(0)==2012&&config.ReadField32(4)==1044,"two actual fields");
 Check(!admission.Missing.Any(x=>x.StartsWith("task:2012:")),"fresh supported task0 read");
 var gate=typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
 lock(gate)
 {
  var tasks=host.Store.State.AdventurePlayers[idA].Tasks;
  bool present=tasks.TryGetValue(2012,out long prior);
  try
  {
   tasks[2012]=(long)int.MaxValue+1;
   Check(host.InspectMobilePlayerPreCheckerAdmission(idA).Missing.Any(x=>x=="task:2012:outside-signed32"),"real task provider observed, not const0");
   Check(tasks[2012]==(long)int.MaxValue+1,"admission does not mutate task");
   tasks[2012]=8;
   Check(!host.InspectMobilePlayerPreCheckerAdmission(idA).Missing.Any(x=>x.StartsWith("task:2012:")),"fresh restored value observed");
   Check(tasks[2012]==8,"no configured increment invoked");
  }
  finally{if(present)tasks[2012]=prior;else tasks.Remove(2012);}
 }
 Check(admission.Missing.Any(x=>x.StartsWith("provider:worldset-")),"original coordinator gate remains");
 Check(Call<ActionResult>(a,Op.CharacterLeave,new EmptyRequest()).Success,"leave");

}
finally{foreach(var c in clients)c.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Console.WriteLine($"PASS {checks} actual Host chat configuration and conditional-read checks");
