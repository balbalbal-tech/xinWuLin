using System.Collections;
using System.Net.Sockets;
using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet = Jianxia2.Shared.Packet;

if(args.Length is not (3 or 4))throw new ArgumentException("repository maps-package fresh-output-directory [--writer-fault]");
bool faultOnly=args.Length==4&&args[3]=="--writer-fault";
if(args.Length==4&&!faultOnly)throw new ArgumentException("unknown mode");
string root=Path.GetFullPath(args[0]), maps=Path.GetFullPath(args[1]), output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh_output_required"); Directory.CreateDirectory(output);
var projection=JsonSerializer.Deserialize<MobileBootstrapProjection>(File.ReadAllText(Path.Combine(root,"tests/MobileBootstrapHost/projection/test-projection.json")),new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
var passed=new List<string>();
void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);passed.Add(label);}
if(!faultOnly)
foreach(string kind in new[]{"hero82","creature82","remove83"})
foreach(bool afterCheck in new[]{false,true})
foreach(bool logout in new[]{false,true})
{
 string label=kind+"_"+(afterCheck?"after_check":"before_check")+"_"+(logout?"logout":"leave");
 string save=Path.Combine(output,label);var clock=new TestClock();
 var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,
  AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),MobileBootstrap:new(projection));
 await using var host=new BusinessServer(options,clock);await host.StartAsync();
 using var wire=await Wire.Open(host.Port); uint character=await wire.RegisterCreate();
 await wire.Select(character); var initial=MobileWorldCodec.DecodeLoadMap(ToMobile(await wire.Until(44)));
 if(kind!="hero82") {await wire.Ready();Check((await wire.Until(82)).Opcode==82,label+"_initial_hero_materialized");}
 if(kind=="remove83") {await Discover(host,clock);_ = await wire.Until(82);}
 using var observer=kind=="remove83"?await Wire.Open(host.Port):null;
 if(observer is not null)
 {
  uint other=await observer.RegisterCreate();await observer.Select(other);_ = await observer.Until(44);await observer.Ready();_ = await observer.Until(82);
  await Discover(host,clock);_ = await observer.Until(82);
 }
 var blocked=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
 var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
 int once=0;ushort target=(ushort)(kind=="remove83"?83:82);
 Func<ushort,CancellationToken,Task> hook=async(op,ct)=>{if(op==target){if(Interlocked.Increment(ref once)==(observer is null?1:2))blocked.TrySetResult();await release.Task.WaitAsync(ct);}};
 if(afterCheck)host.AfterOutboundCheckForTest=hook;else host.BeforeOutboundWriteForTest=hook;
 try
 {
  long oldEpoch=Epoch(host,character);
  if(kind=="hero82")await wire.Send(45,[]);
  else if(kind=="creature82")await Discover(host,clock);
  else host.RetireMobileBootstrapObject();
  await blocked.Task.WaitAsync(TimeSpan.FromSeconds(10));
  Check(true,label+"_old_frame_paused_before_actual_write_start");
  await wire.Control(logout?Op.Logout:Op.CharacterLeave,new EmptyRequest());
  if(logout)await wire.Control(Op.AuthLogin,new AuthRequest{Username=wire.Username,Password=wire.Password});
  await wire.Control(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character});
  await Wait(()=>Epoch(host,character)>oldEpoch);
  Check(true,label+"_replacement_selection_committed_while_writer_paused");
  wire.Seen.Clear();release.TrySetResult();
  var replacement=MobileWorldCodec.DecodeLoadMap(ToMobile(await wire.Until(44)));
  if(observer is not null)Check((await observer.Until(83)).Opcode==83,label+"_other_recipient_remove_preserved");
  Check(!wire.Seen.Any(p=>p.Opcode==target),label+"_retired_frame_never_on_wire_before_new44");
  Check(replacement.HeroGuid==initial.HeroGuid&&replacement.InstanceGuid==initial.InstanceGuid,label+"_same_guid_and_instance_reused");
  await wire.Ready();var hero=await wire.Until(82);
  Check(MobileWorldCodec.DecodeCreateObject(ToMobile(hero),replacement.HeroGuid).Guid==replacement.HeroGuid,label+"_new_hero82_unaffected");
  Check(!wire.Seen.Any(p=>p.Opcode==83),label+"_no_old_remove_after_new_hero");
 }
 finally {release.TrySetResult();host.BeforeOutboundWriteForTest=null;host.AfterOutboundCheckForTest=null;}
 await host.DisposeAsync();if(Directory.Exists(save))Directory.Delete(save,true);
}
if(faultOnly)
{
 string save=Path.Combine(output,"writer-fault-save");var clock=new TestClock();
 var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,
  AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),MobileBootstrap:new(projection));
 await using var host=new BusinessServer(options,clock);await host.StartAsync();
 using var wire=await Wire.Open(host.Port);uint character=await wire.RegisterCreate();
 await wire.Select(character);_ = await wire.Until(44);await wire.Ready();_ = await wire.Until(82);
 Check(host.MobileBootstrapDiagnostics.Receivers==1,"writer_fault_receiver_live_before_failure");
 var injected=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
 host.BeforeOutboundWriteForTest=(op,ct)=>
 {
  if(op==82){injected.TrySetResult();throw new IOException("test_injected_npc82_writer_failure");}
  return Task.CompletedTask;
 };
 await Discover(host,clock);await injected.Task.WaitAsync(TimeSpan.FromSeconds(10));
 // No additional client request, EOF or caller Dispose triggers this cleanup.
 // The writer failure itself must close the peer and unblock its reader.
 try {await Wait(()=>host.MobileBootstrapDiagnostics.Receivers==0&&Epoch(host,character)==-1);}
 catch(OperationCanceledException){throw new InvalidOperationException("writer_fault_must_retire_receiver_without_new_client_input");}
 Check(true,"writer_fault_must_retire_receiver_without_new_client_input");
 Check(host.MobileBootstrapDiagnostics.Receivers==0,"writer_fault_receiver_unlinked");
 Check(Epoch(host,character)==-1,"writer_fault_selection_removed");
 host.BeforeOutboundWriteForTest=null;await host.DisposeAsync();if(Directory.Exists(save))Directory.Delete(save,true);
}
var result=new{status="PASS",tests=passed.Count,passed,kind="REAL_HOST_TCP_SELECTION_RETIREMENT",boundaries=new[]{"No cross-map interface added","No live position-sample producer claimed","No identification of already in-flight empty45","Before/after optimistic-check test barriers, actual writer and selection authority"}};
File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine(JsonSerializer.Serialize(result));

static Jianxia2.MobileWorldProtocol.Packet ToMobile(Packet p)=>new(p.Opcode,p.Payload);
static async Task Wait(Func<bool> predicate){using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(10));while(!predicate())await Task.Delay(1,timeout.Token);}
static Task Discover(BusinessServer host,TestClock clock){for(int i=0;i<5;i++){clock.Advance(56);host.PollMobileBootstrapOnce();}return Task.CompletedTask;}
static long Epoch(BusinessServer host,uint id)
{
 // Observe the host's actual committed selection under its own gate. This does
 // not bypass publication or enqueue packets; it only schedules the test.
 const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
 object gate=typeof(BusinessServer).GetField("_gate",flags)!.GetValue(host)!;
 lock(gate)
 {
  var peers=(IDictionary)typeof(BusinessServer).GetField("_peers",flags)!.GetValue(host)!;
  foreach(object p in peers.Values)
   if(p.GetType().GetField("Character",flags)!.GetValue(p) is uint c&&c==id)
    return (long)p.GetType().GetField("WholeSelectionEpoch",flags)!.GetValue(p)!;
  return -1;
 }
}
sealed class Wire:IDisposable
{
 readonly TcpClient client=new();readonly CancellationTokenSource deadline=new(TimeSpan.FromSeconds(30));
 internal readonly List<Packet> Seen=[];
 internal string Username="e"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N");
 internal static async Task<Wire> Open(int port){var w=new Wire();await w.client.ConnectAsync("127.0.0.1",port,w.deadline.Token);return w;}
 internal Task Send(ushort op,byte[] body)=>FrameCodec.WriteAsync(client.GetStream(),op,body,deadline.Token);
 internal Task Control<T>(ushort op,T body) where T:Versioned=>Send(op,WireJson.Encode(body with{RequestId=Guid.NewGuid().ToString("N")}));
 internal async Task<Packet> Until(ushort op){while(true){var p=await FrameCodec.ReadAsync(client.GetStream(),deadline.Token)??throw new IOException("peer_closed");Seen.Add(p);if(p.Opcode==op)return p;}}
 internal async Task<uint> RegisterCreate()
 {
  await Control(Op.AuthRegister,new AuthRequest{Username=Username,Password=Password});if(!(await Until(Op.AuthResult)).Json<AuthResult>().Success)throw new Exception("auth");
  await Control(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="出站"+Guid.NewGuid().ToString("N")[..6],AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=1});
  var r=(await Until(AdventureOp.CreateResult)).Json<AdventureCreateResult>();if(!r.Accepted||!r.Saved)throw new Exception("create:"+r.Code);return r.CharacterId;
 }
 internal async Task Select(uint id){await Control(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id});if(!(await Until(Op.Result)).Json<ActionResult>().Success)throw new Exception("select");}
 internal async Task Ready(){await Send(45,[]);_ = await Until(42);}
 public void Dispose(){client.Dispose();deadline.Dispose();}
}
sealed class TestClock:TimeProvider
{
 long ticks;public override long TimestampFrequency=>TimeSpan.TicksPerSecond;
 public override long GetTimestamp()=>Interlocked.Read(ref ticks);
 public override DateTimeOffset GetUtcNow()=>DateTimeOffset.UnixEpoch.AddTicks(GetTimestamp());
 internal void Advance(long ms)=>Interlocked.Add(ref ticks,ms*TimeSpan.TicksPerMillisecond);
}
