using Jianxia2.BusinessScripts;
using Recovered.GS.Configuration;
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
string data=Path.Combine(root,"server-business/ModernLua/data/player-events"),own=Path.Combine(data,"equip-shop");
var sources=new New_FixedConstructionSources(Path.Combine(data,"autoexec-prefix"),data,Path.Combine(data,"autoexec-tail"),Path.Combine(data,"globalfunctions/globalfunctions.lua"));
using var globals=new New_FreshTaskGlobalValues();
using var ini=new New_VnChangeIniCache(Path.Combine(data,"ini"));
using var tabs=new New_GTaskTabFileCache(Path.Combine(data,"gtask"));
using var context=new New_InitializationWithoutPlayerContext();
byte[] Read(string path){try{return VerifiedEquipShopEntries.Read(own,path);}catch(NotSupportedException){return sources.Read(path);}}
using var vm=new New_FixedLuaModuleLoader(Read,globals);
vm.EnableVerifiedIni(ini);vm.EnableVerifiedTabFile(tabs);vm.EnableInitializationWithoutPlayer(context);
int module=vm.Load(VerifiedEquipShopEntries.ModulePath);
using var isolate=IsolatePreExportScope.CreateForFirstThreeModuleCompletion(data,()=>DateTimeOffset.UtcNow.ToUnixTimeSeconds());
isolate.ImportVerifiedGDebug();
using var phase3=new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),Path.Combine(output+"-isolate",Guid.NewGuid().ToString("N")),_=>{},(_,_,_)=>{},()=>DateTimeOffset.UtcNow.ToUnixTimeSeconds(),TimeZoneInfo.Local);
isolate.CompleteFirstThreeModules(phase3);
var originalReceipts=isolate.Inspect().Receipts.ToArray();
var originalStatistics=isolate.Inspect().Statistics;

var clients=new List<MobileBootstrapClient>();int checks=0;
void Check(bool value,string name){if(!value)throw new Exception("ASSERT:"+name);checks++;}
Check(isolate.CalculateSafeSetBit()==0,"set argc0");
Check(isolate.CalculateSafeSetBit(31,2)==0,"set argc2");
Check(isolate.CalculateSafeSetBit(0,1,1)==1,"set bit1");
Check(isolate.CalculateSafeSetBit(0,32,1)==int.MinValue,"set bit32 signed");
Check(isolate.CalculateSafeSetBit(-1,32,0)==int.MaxValue,"clear bit32");
Check(isolate.CalculateSafeSetBit(7,2,2)==5,"only converted one sets");
Check(isolate.CalculateSafeSetBit(0,2.9,1.9)==2,"truncate bit and value");
Check(isolate.CalculateSafeSetBit(4294967297,0,1)==1,"invalid bit retains low32");
Check(isolate.CalculateSafeSetBit(-1,33,0)==-1,"high invalid bit unchanged");
Check(isolate.CalculateSafeSetBit(double.NaN,1,1)==1,"invalid I64 low32 zero");
Check(isolate.CalculateSafeSetBit(3,1,double.PositiveInfinity)==2,"invalid set conversion clears");
Check(isolate.CalculateSafeSetBit(3,double.NaN,1)==3,"invalid bit conversion unchanged");
Check(isolate.CalculateSafeSetBit(0,31,1)==1073741824,"bit31");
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
 host.StartAsync().GetAwaiter().GetResult();var c=NewClient();Register(c);character=Create(c,"任务持久");Check(Select(c,character),"select");Ready(c);
 var lease=host.CaptureMobilePlayerSender(character);
 foreach(int bit in new[]{1,2,32})Check(host.ReadMobileIsolateBitTask(lease,isolate,bit)==0,"actual original bt_GetBitTask reads same-P fresh3123 bit "+bit);
 Reject(()=>host.ReadMobileIsolateBitTask(lease,isolate,0),"invalid bit rejects before original unsupported print branch");
 Check(host.ReadMobileIsolateBitTask(lease,isolate,2)==0,"actual target restores after refused invocation");
 Check(isolate.Inspect().Receipts.SequenceEqual(originalReceipts),"actual same-center target VM receipts retained");
 Check(isolate.Inspect().Statistics==originalStatistics,"read helper does not claim event Fire statistics");
 Check(host.ReadMobileLuaTeamSize(lease,vm,module)==0,"actual fresh same-P no-team source branch");
 var registry=lease.Registry;var runtime=lease.Runtime;ulong address=lease.PlayerAddress;
 Check(registry.ReadPlayer64(runtime,address+0x5f38)==0,"team ctor owner null");
 Check(registry.ReadPlayer32(runtime,address+0x5f28)==0&&registry.ReadPlayer32(runtime,address+0x5f40)==0,"team ctor exact scalar fields");
 Check(registry.ReadPlayer8(runtime,address+0x5f30)==0,"team ctor membership flag");
 Reject(()=>registry.ReadPlayer8(runtime,address+0x5f31),"team padding remains unknown");
 // Explicit unsupported-state injection into this test's real backing; never a fake team pool.
 var player=registry.InspectPlayerBacking(runtime).PlayerLifetime;
 var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
 void Raw(string method,int offset,object value)=>player.GetType().GetMethod(method,flags)!.Invoke(player,new[]{(object)offset,value});
 Raw("Put8",0x5f30,(byte)1);Raw("Put32",0x5f28,1u);
 try{Reject(()=>host.ReadMobileLuaTeamSize(lease,vm,module),"positive team requires actual team pool");}
 finally{Raw("Put8",0x5f30,(byte)0);Raw("Put32",0x5f28,0u);}
 Check(host.ReadMobileLuaTeamSize(lease,vm,module)==0,"failed team query restores VM scope");
 expectedTasks=new(host.Store.State.AdventurePlayers[character].Tasks);
 foreach(int key in new[]{825,826,2597,2598})
 {
  host.CommitMobileTaskOverride(lease,key,0,key+7);
  Check(host.Store.State.AdventurePlayers[character].Tasks[key]==key+7,"live authoritative override "+key);
  Check(host.ReadMobileLuaTask(lease,vm,module,key)==key+7,"actual positive Player Lua GetTask "+key);
 }
 Check(host.ReadMobileLuaTask(lease,vm,module,65535)==0,"fresh v1 missing key follows actual policy");
 Reject(()=>host.ReadMobileLuaTask(lease,vm,module,-1),"invalid key rejected");
 Check(expectedTasks.All(p=>host.Store.State.AdventurePlayers[character].Tasks[p.Key]==p.Value),"original legal keys unchanged");
 long revision=host.Store.State.AdventurePlayers[character].Revision;
 Reject(()=>host.CommitMobileTaskOverride(lease,825,0,9),"stale old value rejected");
 Reject(()=>host.CommitMobileTaskOverride(lease,2956,0,9),"nonallowlisted write rejected");
 Check(host.Store.State.AdventurePlayers[character].Revision==revision,"rejection writes nothing");
 Check(!host.InspectMobilePlayerPreCheckerAdmission(character).ReadyForCoordinator,"full setter/runner remains unavailable");
 Check(Call<ActionResult>(c,Op.CharacterLeave,new EmptyRequest()).Success,"leave");
 Reject(()=>host.CommitMobileTaskOverride(lease,825,832,9),"retired lease rejected");
 Reject(()=>host.ReadMobileLuaTask(lease,vm,module,825),"retired Lua lease rejected");
 Reject(()=>host.ReadMobileLuaTeamSize(lease,vm,module),"retired team scope rejected");
 Reject(()=>host.ReadMobileIsolateBitTask(lease,isolate,2),"retired Host cannot invoke original target");
 Check(Select(c,character),"reselect");Ready(c);
 var successor=host.CaptureMobilePlayerSender(character);
 Check(host.ReadMobileIsolateBitTask(successor,isolate,2)==0,"successor exact scope reads actual task");
 Check(host.ReadMobileLuaTeamSize(successor,vm,module)==0,"new actual wrapper fresh team state");
 Check(host.ReadMobileLuaTask(successor,vm,module,825)==832,"new actual lease reads durable value");
 Reject(()=>host.ReadMobileLuaTask(lease,vm,module,825),"old lease cannot read reused Player slot");
 isolate.Dispose();
 try{host.ReadMobileIsolateBitTask(successor,isolate,2);throw new Exception("retired Isolate target accepted");}catch(ObjectDisposedException){checks++;}
}
finally{foreach(var c in clients)c.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
// Open the actual durable file through the production Store constructor/validation.
using(var reopened=new BusinessStore(output))
{
 var p=reopened.State.AdventurePlayers[character];
 foreach(int key in new[]{825,826,2597,2598})Check(p.Tasks[key]==key+7,"production Store reopen "+key);
 Check(expectedTasks.All(t=>p.Tasks[t.Key]==t.Value),"reopened original keys unchanged");
 p.Tasks[999]=0;
 try{BusinessStore.Validate(reopened.State);throw new Exception("unknown extension accepted");}catch(InvalidDataException){checks++;}finally{p.Tasks.Remove(999);}
 p.TaskInitializationVersion=null;
 try{BusinessStore.Validate(reopened.State);throw new Exception("legacy accepted");}catch(InvalidDataException){checks++;}finally{p.TaskInitializationVersion=1;}
}
Console.WriteLine($"PASS {checks} actual Host/Isolate bit read and SafeSetBit checks");
