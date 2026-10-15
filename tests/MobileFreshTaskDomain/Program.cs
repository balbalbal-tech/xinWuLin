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
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){foreach(var c in clients)c.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+string.Join(";",clients.Select(c=>$"{c.Phase}/{c.Failure}")));Thread.Yield();}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Fence(MobileBootstrapClient c){int n=c.ObservedOpcodes.Count(x=>x==Op.Pong);c.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>c.ObservedOpcodes.Count(x=>x==Op.Pong)>n,"pong");}
AuthResult Register(MobileBootstrapClient c){Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect");var a=Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username="p"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")});Check(a.Success,"auth");return a;}
uint Create(MobileBootstrapClient c,string name){var r=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(r.Accepted&&r.Saved,"create "+r.Code);return r.CharacterId;}
void Ready(MobileBootstrapClient c){Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"42/Hero56");c.RepeatedPath!.SetNavigation(NavigationMesh.Load(navigation));Fence(c);}
bool Select(MobileBootstrapClient c,uint id)=>Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success;
var handles=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
void Reject(Action action,string label){try{action();}catch(InvalidOperationException){checks++;return;}throw new Exception(label);}
host.BeforeMobilePlayerPublishForTest=(r,h)=>
{
 uint id=uint.Parse(h.Input.CharacterId);handles[id]=(r,h);var p=r.InspectPlayerBacking(h);ulong task=p.PlayerAddress+0x68f8;
 Check(r.ReadPlayer64(h,task+0x40808)==p.PlayerAddress,"same Player task owner");
 Check(r.ReadPlayer32(h,task+2956*4)==0,"actual explicitly stored key");
 var current=host.Store.State.AdventurePlayers[id];var original=current.Tasks;
 try
 {
  current.Tasks=new(original){[2956]=17};
  Check(r.ReadPlayer32(h,task+2956*4)==17,"fresh current dictionary not captured copy");
  current.Tasks.Remove(2956);Check(r.ReadPlayer32(h,task+2956*4)==0,"fresh zero domain does not reuse cached prior");

  current.Tasks=new(original);
  current.CharacterGeneration++;try{Reject(()=>r.ReadPlayer32(h,task+2956*4),"stale generation rejected");}finally{current.CharacterGeneration--;}
 }
 finally{current.Tasks=original;}
 foreach(int key in new[]{825,826,2597,2598,65535})Check(r.ReadPlayer32(h,task+(ulong)key*4)==0,"fresh source zero-domain key");

 Reject(()=>r.ReadPlayer16(h,task+0x40802),"source padding unknown");
};
try
{
 host.StartAsync().GetAwaiter().GetResult();var a=NewClient();Register(a);uint idA=Create(a,"任务甲");Check(Select(a,idA),"select");Ready(a);
 var admission=host.InspectMobilePlayerPreCheckerAdmission(idA);
 Check(host.Store.State.AdventurePlayers[idA].TaskInitializationVersion==1,"actual new creation has version");
 var persisted=File.ReadAllBytes(Path.Combine(output,"business-world.json"));
 var reopened=System.Text.Json.JsonSerializer.Deserialize<OnlineState>(persisted,BusinessStore.Json)!;
 Check(reopened.AdventurePlayers[idA].TaskInitializationVersion==1,"version survives serialization");
 reopened.AdventurePlayers[idA].TaskInitializationVersion=2;
 try{AdventureCreationService.Validate(reopened);throw new Exception("unknown version accepted");}catch(InvalidDataException){checks++;}

 Check(!admission.ReadyForCoordinator,"incomplete Player remains disabled");
 Check(!admission.Missing.Any(x=>x.StartsWith("task:")),"fresh zero-domain supplies actual task values");
 Check(!admission.Undetermined.Any(x=>x.StartsWith("task:826:")),"825 zero makes826 branch known");
 Check(admission.Missing.Any(x=>x.StartsWith("provider:global-save-event")),"unbound actual providers reported");
 var held=handles[idA];var p=held.Registry.InspectPlayerBacking(held.Handle);
 Reject(()=>held.Registry.ReadPlayer32(held.Handle,p.PlayerAddress+0x68f8+2956*4),"Host serialization gate mandatory");
 Check(Call<ActionResult>(a,Op.CharacterLeave,new EmptyRequest()).Success,"leave");
 Reject(()=>held.Registry.ReadPlayer32(held.Handle,p.PlayerAddress+0x68f8+2956*4),"retired provider rejected");
}
finally{foreach(var c in clients)c.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Console.WriteLine($"PASS {checks} actual fresh task policy and strict-read checks");
