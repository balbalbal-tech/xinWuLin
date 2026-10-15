using Jianxia2.BusinessHost;
using Jianxia2.MobileMetric;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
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
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+string.Join(";",clients.Select(c=>$"{c.Phase}/{c.Failure}")));Thread.Yield();}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Fence(MobileBootstrapClient c){int n=c.ObservedOpcodes.Count(x=>x==Op.Pong);c.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>c.ObservedOpcodes.Count(x=>x==Op.Pong)>n,"pong");}
AuthResult Register(MobileBootstrapClient c){Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect");var a=Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username="p"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")});Check(a.Success,"auth");return a;}
uint Create(MobileBootstrapClient c,string name){var r=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(r.Accepted&&r.Saved,"create "+r.Code);return r.CharacterId;}
void Ready(MobileBootstrapClient c){Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"42/Hero56");c.RepeatedPath!.SetNavigation(NavigationMesh.Load(navigation));Fence(c);}
bool Select(MobileBootstrapClient c,uint id)=>Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success;

void Reject(Action action,string label){try{action();}catch(InvalidOperationException){checks++;return;}catch(ArgumentOutOfRangeException){checks++;return;}throw new Exception(label);}
uint character=0;var expectedTasks=new Dictionary<int,long>();
try
{
 host.StartAsync().GetAwaiter().GetResult();var c=NewClient();Register(c);character=Create(c,"聊天计数");Check(Select(c,character),"select");Ready(c);
 var lease=host.CaptureMobilePlayerSender(character);
 var initial=host.Store.State.AdventurePlayers[character];expectedTasks=new(initial.Tasks);long before=initial.Revision;
 host.RunMobileChatTaskLeaf(lease);
 Check(initial.Revision==before&&!initial.Tasks.ContainsKey(2012),"actual fresh0 returns without write");
 Check(host.MobileTaskConfiguration!.Recovered_GetAccessAt7ed03c(2012)==0,"actual configuration access0");
 Check(Call<ActionResult>(c,Op.CharacterLeave,new EmptyRequest()).Success,"leave before saved fixture");
 // Explicit saved-input fixture for a nonzero chat counter. This does not claim
 // a recovered gameplay producer of that initial value. Production Write and
 // validation serialize it; no task authority callback is replaced by true.
 var gate=typeof(BusinessServer).GetField("_gate",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(host)!;
 lock(gate)
 {
  initial.Tasks[2012]=int.MaxValue;initial.Revision++;
  BusinessStore.Validate(host.Store.State);
  typeof(BusinessStore).GetMethod("Write",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.Invoke(host.Store,new object?[]{host.Store.State,null,null});
 }
 Check(Select(c,character),"select actual saved counter");Ready(c);
 var current=host.CaptureMobilePlayerSender(character);
 lock(gate) Check(current.Registry.InspectPlayerCurrentTaskValue(current.Runtime,2012)==int.MaxValue,"same-P actual saved counter read");
 long revision=initial.Revision;
 host.RunMobileChatTaskLeaf(current);
 Check(initial.Tasks[2012]==int.MinValue&&initial.Revision==revision+1,"original low32 overflow plus durable revision");
 lock(gate) Check(current.Registry.ReadPlayer32(current.Runtime,current.PlayerAddress+0x68f8+2012*4)==0x80000000u,"same-P read observes committed Store");
 host.RunMobileChatTaskLeaf(current);
 Check(initial.Tasks[2012]==int.MinValue+1L,"negative nonzero increments");
 Check(expectedTasks.All(x=>initial.Tasks[x.Key]==x.Value),"original legal task values unchanged");
 Reject(()=>host.RunMobileChatTaskLeaf(lease),"old lease cannot write reused slot");
 Reject(()=>host.CommitMobileTaskOverride(current,2012,int.MinValue+1,1),"four-key override scope not widened");
 Check(!host.InspectMobilePlayerPreCheckerAdmission(character).ReadyForCoordinator,"full coordinator remains gated");
 Check(Call<ActionResult>(c,Op.CharacterLeave,new EmptyRequest()).Success,"leave current");
 Reject(()=>host.RunMobileChatTaskLeaf(current),"retired chat writer rejected");
 Check(Select(c,character),"reselect durable value");Ready(c);
 var next=host.CaptureMobilePlayerSender(character);
 lock(gate) Check(next.Registry.InspectPlayerCurrentTaskValue(next.Runtime,2012)==int.MinValue+1,"successor wrapper reads same durable owner");
}
finally{foreach(var c in clients)c.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
using(var reopened=new BusinessStore(output))
{
 var p=reopened.State.AdventurePlayers[character];
 Check(p.Tasks[2012]==int.MinValue+1L,"actual Store reopen counter");
 Check(expectedTasks.All(x=>p.Tasks[x.Key]==x.Value),"reopen original legal tasks unchanged");
 p.TaskInitializationVersion=null;
 try{BusinessStore.Validate(reopened.State);throw new Exception("legacy accepted");}catch(InvalidDataException){checks++;}finally{p.TaskInitializationVersion=1;}
 p.Tasks[999]=0;
 try{BusinessStore.Validate(reopened.State);throw new Exception("unknown key accepted");}catch(InvalidDataException){checks++;}finally{p.Tasks.Remove(999);}
}
Console.WriteLine($"PASS {checks} actual ChatCtrl source leaf / same-P durable task checks");
