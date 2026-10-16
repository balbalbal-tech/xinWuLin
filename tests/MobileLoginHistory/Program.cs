using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using System.Reflection;
using System.Text.Json;
if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission);
var clock=new TestClock();clock.Advance(1_790_000_000_000);
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:navigation,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission)),clock);
var clients=new List<MobileBootstrapClient>();int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject<T>(Action f,string label)where T:Exception{bool rejected=false;try{f();}catch(T){rejected=true;}Check(rejected,label);}
MobileBootstrapClient Client(){var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true);clients.Add(c);Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect");return c;}
void Until(Func<bool> done){long end=Environment.TickCount64+10000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(string.Join(";",clients.Select(c=>$"{c.Phase}:{c.Failure}")));Thread.Sleep(1);}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned{string requestId=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==requestId)value=(T)r.Value;return value!=null;});return value!;}
void Ready(MobileBootstrapClient c){Until(()=>c.Phase==MobileBootstrapPhase.Loading);Check(c.CompleteMapLoad(c.ScopeEpoch),"load complete");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath!=null);}
bool Select(MobileBootstrapClient c,uint id)=>Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success;
BusinessStore store=(BusinessStore)typeof(BusinessServer).GetField("_store",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(host)!;
string user="hist"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");

try
{
 host.StartAsync().GetAwaiter().GetResult();var a=Client();var auth=Call<AuthResult>(a,Op.AuthRegister,new AuthRequest{Username=user,Password=password});Check(auth.Success,"register");
 var created=Call<AdventureCreateResult>(a,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="历史甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"create actual character");uint id=created.CharacterId;
 Check(store.State.MobileLoginHistories==null,"fresh/absent history is Unknown");
 Check(Select(a,id),"first real selection");Ready(a);var first=store.State.MobileLoginHistories![id];var lease=host.CaptureMobilePlayerSender(id);
 Reject<NotSupportedException>(()=>host.ReadMobileLastLoginTime(lease),"first owner previous Unknown rejects");
 Check(first.CurrentLoginUnixSeconds>0,"first real current persisted");
 using(var saved=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(output,"business-world.json"))))Check(saved.RootElement.TryGetProperty("mobileLoginHistories",out _)||saved.RootElement.TryGetProperty("MobileLoginHistories",out _),"history in actual same durable snapshot");
 a.Dispose();clients.Remove(a);clock.Advance(5000);var b=Client();Check(Call<AuthResult>(b,Op.AuthResume,new ResumeRequest{Token=auth.Token}).Success,"same ticket resume");Check(Select(b,id),"resume selection");Ready(b);
 Check(store.State.MobileLoginHistories[id]==first,"resume does not advance history");Reject<NotSupportedException>(()=>host.ReadMobileLastLoginTime(host.CaptureMobilePlayerSender(id)),"same-ticket Unknown preserved");
 b.Dispose();clients.Remove(b);clock.Advance(5000);var c=Client();Check(Call<AuthResult>(c,Op.AuthLogin,new AuthRequest{Username=user,Password=password}).Success,"new ticket login");Check(Select(c,id),"second ticket selection");Ready(c);
 Check(host.ReadMobileLastLoginTime(host.CaptureMobilePlayerSender(id))==first.CurrentLoginUnixSeconds,"actual Player310 reads prior persisted current");var second=store.State.MobileLoginHistories[id];Check(second.CurrentLoginUnixSeconds>first.CurrentLoginUnixSeconds,"new ticket current advanced");
 Reject<InvalidOperationException>(()=>host.ReadMobileLastLoginTime(lease),"old lease retired");
 c.Dispose();clients.Remove(c);var d=Client();Check(Call<AuthResult>(d,Op.AuthLogin,new AuthRequest{Username=user,Password=password}).Success,"prepare fault login");host.BeforeMobilePlayerPublishForTest=(_,_)=>throw new InvalidOperationException("test_prepare_boundary");
 Check(!Select(d,id),"prepare failure refused");Check(store.State.MobileLoginHistories[id]==second,"prepare failure did not advance");Check(!d.ObservedOpcodes.Contains((ushort)44),"prepare failure sent no map object");
 d.Dispose();clients.Remove(d);host.BeforeMobilePlayerPublishForTest=null;var e=Client();Check(Call<AuthResult>(e,Op.AuthLogin,new AuthRequest{Username=user,Password=password}).Success,"save fault login");
 store.BeforeReplace=()=>throw new IOException("test_history_save_failure");Check(!Select(e,id),"history save failure refused");store.BeforeReplace=null;
 Check(store.State.MobileLoginHistories[id]==second,"save failure did not advance live history");Check(!e.ObservedOpcodes.Contains((ushort)44),"save failure sent no map object");
 Reject<InvalidOperationException>(()=>store.PrepareMobileLoginHistory(id,second.CharacterGeneration,(long)int.MaxValue+1),"Unix seconds outside I32 explicitly refused");
 Reject<InvalidOperationException>(()=>store.PrepareMobileLoginHistory(id,second.CharacterGeneration+1,second.CurrentLoginUnixSeconds),"wrong generation refused");
 e.Dispose();clients.Remove(e);host.DisposeAsync().AsTask().GetAwaiter().GetResult();
 host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:navigation,MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission)),clock);
 store=(BusinessStore)typeof(BusinessServer).GetField("_store",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(host)!;
 Check(store.State.MobileLoginHistories![id]==second,"restart reads exact durable prior history");
 host.StartAsync().GetAwaiter().GetResult();var f=Client();Check(Call<AuthResult>(f,Op.AuthLogin,new AuthRequest{Username=user,Password=password}).Success,"login after actual reload");Check(Select(f,id),"select after reload");Ready(f);
 Check(host.ReadMobileLastLoginTime(host.CaptureMobilePlayerSender(id))==second.CurrentLoginUnixSeconds,"getter consumes actual disk-loaded historical current");
 Console.WriteLine($"MOBILE_LOGIN_HISTORY_PASS checks={checks}");
}
finally{store.BeforeReplace=null;foreach(var c in clients)c.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
