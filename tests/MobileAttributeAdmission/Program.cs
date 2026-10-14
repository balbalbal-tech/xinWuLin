using System.Collections;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using WirePacket=Jianxia2.MobileWorldProtocol.Packet;

if(args.Length<3)throw new ArgumentException("source maps fresh-output [--serve]");
string root=Path.GetFullPath(args[0]), output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
var passed=new List<string>();
void Check(bool value,string name){if(!value)throw new InvalidOperationException(name);passed.Add(name);Console.WriteLine("PASS "+name);}
void Reject(Action action,string name){bool failed=false;try{action();}catch(Exception e)when(e is InvalidOperationException or InvalidDataException or ArgumentException){failed=true;}Check(failed,name);}
void Until(Func<bool> condition,MobileBootstrapClient? client=null){long end=Environment.TickCount64+15000;while(true){client?.Pump();if(condition())return;if(Environment.TickCount64>end)throw new TimeoutException("fixture wait: "+client?.Failure);Thread.Sleep(1);}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned{string id=c.SendControl(op,request);T? result=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var q))if(q.RequestId==id)result=(T)q.Value;return result is not null;},c);return result!;}
object Field(object o,string name)=>o.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance)!.GetValue(o)!;
var guid=ObjGuid.Create(0x01020304,11);var creation=new object();var initial=new long[80];initial[3]=100;initial[4]=200;
var state=new MobileAttributeState(new(Guid.NewGuid(),1,7,guid,creation),ObjectPropertyType.Hero,initial);
var notifications=new List<uint>();state.PropertyChanged+=id=>{Check(id!=1003||state.ReadRaw(3)==0x12345678,"raw state written before1003");notifications.Add(id);};
byte[] golden=Convert.FromHexString("1e005500040302010b000000080000000000000000007856341200000000");
var update=AttributeCodec.Decode(new WirePacket(85,golden[4..]),ObjectPropertyType.Hero);state.Apply(update);
Check(state.ReadRaw(3)==0x12345678&&notifications.SequenceEqual(new uint[]{1003})&&ReferenceEquals(state.Scope.CreationIdentity,creation),"independent30B golden preserves creation and raw64");
Check(AttributeCodec.Encode(update).Payload.SequenceEqual(golden[4..]),"existing encoder agrees independent golden");
var generic=new MobileAttributeState(new(Guid.NewGuid(),1,1,guid,new object()),ObjectPropertyType.Hero,new long[80]);
var order=new List<uint>();generic.PropertyChanged+=id=>{order.Add(id);if(id==1001)throw new InvalidOperationException("notification fixture");};
Reject(()=>generic.Apply(AttributeCodec.CreateMasked(85,guid,ObjectPropertyType.Hero,new[]{new AttributeValue(1,ulong.MaxValue),new AttributeValue(2,7)})),"notification failure is explicit");
Check(generic.ReadRaw(1)==ulong.MaxValue&&generic.ReadRaw(2)==0&&order.SequenceEqual(new uint[]{1001}),"notification failure preserves write prefix without later write");
Reject(()=>state.Apply(AttributeCodec.CreateMasked(85,ObjGuid.Create(2,11),ObjectPropertyType.Hero,new[]{new AttributeValue(3,2)})),"raw overlay refuses otherGUID");
state.Retire();Reject(()=>state.ReadRaw(3),"retired raw overlay unreadable");
Reject(()=>new MobileBootstrapClient(enableOwnerHpAdmission:true),"HP fixture requires actual presentation schema");
Reject(()=>new MobileBootstrapClient(requireGodotPresentation:true,enableOwnerHpAdmission:true,enableRepeatedPath:true),"HP fixture never relaxes repeated-profile recreation policy");
string nav=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotStaticBootstrap);
var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,AdventureNavigationPath:nav,
    MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotStaticBootstrap,EnableOwnerHpAdmission:true));
var host=new BusinessServer(options);host.StartAsync().GetAwaiter().GetResult();
await using var tap=new WireTap(host.Port);
var gate=Field(host,"_gate");int Peers(){lock(gate)return ((IDictionary)Field(host,"_peers")).Count;}
// Test-only malformed/transition fixture injector uses real Host enqueue/writer.
// It is not a client opcode or the source-qualified HP producer.
void Inject(WirePacket packet){lock(gate){var peer=((IDictionary)Field(host,"_peers")).Values.Cast<object>().Single();typeof(BusinessServer).GetMethod("SendMobile",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,new[]{peer,packet});}}
(uint Id,AuthRequest Credentials) Enter(MobileBootstrapClient c)
{
 Check(c.ConnectAsync("127.0.0.1",tap.Port).GetAwaiter().GetResult(),"actual socket connected");
 var credentials=new AuthRequest{Username="hp"+Guid.NewGuid().ToString("N")[..14],Password=Guid.NewGuid().ToString("N")};
 Check(Call<AuthResult>(c,Op.AuthRegister,credentials).Success,"actual auth registration");
 var created=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="同步测试"+Guid.NewGuid().ToString("N")[..6],AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"actual server creation fixture account");
 Select(c,created.CharacterId);return(created.CharacterId,credentials);
}
void Select(MobileBootstrapClient c,uint id)
{
 Check(Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"actual character selection");
 Until(()=>c.Phase==MobileBootstrapPhase.Loading,c);Check(c.CompleteMapLoad(c.ScopeEpoch),"actual45 ready");
 Until(()=>c.Presentation.Hero is not null&&c.Objects.Count==2,c);Check(c.ObservedOpcodes.Contains((ushort)42)&&c.ObservedOpcodes.Contains((ushort)82),"actual42 then82 admitted");
}
// The serve branch remains server-only; a local owned file asks for the explicit
// fixture opportunity, never a packet from the game client.
if(args.Contains("--serve"))
{
 Console.WriteLine("HP同步测试数据 / fixture; no combat or saved HP mutation");
 File.WriteAllText(Path.Combine(output,"ready.json"),JsonSerializer.Serialize(new{port=host.Port,schema="owner-hp-fixture-qa-v1"}));
 int seq=1;
 while(!File.Exists(Path.Combine(output,"stop")))
 {
  string command=Path.Combine(output,$"command-{seq}.json");
  if(!File.Exists(command)){Thread.Sleep(10);continue;}
  using var doc=JsonDocument.Parse(File.ReadAllText(command));uint id=doc.RootElement.GetProperty("characterId").GetUInt32();
  var result=host.RunOwnerHpAdmissionFixture(host.CaptureOwnerHpAdmission(id),75);
  File.WriteAllText(Path.Combine(output,$"result-{seq}.json"),JsonSerializer.Serialize(result));seq++;
 }
 host.DisposeAsync().AsTask().GetAwaiter().GetResult();return;
}
using(var c=new MobileBootstrapClient(requireGodotPresentation:true,enableOwnerHpAdmission:true))
{
 var identity=Enter(c);var hero=c.Presentation.Hero!;var before=c.CreateCount;var loaded=c.LoadCount;var attr=c.HeroAttributes!;
 var changes=new List<uint>();attr.PropertyChanged+=id=>{Check(attr.ReadRaw(3)==75,"socket write precedes1003");changes.Add(id);};
 var result=host.RunOwnerHpAdmissionFixture(host.CaptureOwnerHpAdmission(identity.Id),75);
 Until(()=>attr.AppliedMessages==1,c);
 Check(c.Presentation.CurrentHp==75,"presentation HP reads applied overlay");
 Check(ReferenceEquals(hero,c.Presentation.Hero)&&ReferenceEquals(hero,attr.Scope.CreationIdentity)&&c.CreateCount==before&&c.LoadCount==loaded,"actual85 updates HP without creation or map reload");
 Check(changes.SequenceEqual(new uint[]{1003})&&c.ObservedOpcodes.Contains((ushort)85),"actual HP-only85 notification");
 Check(result.Slot==2&&result.PendingCount==0&&result.CacheHp==75&&result.NativePacket!.SequenceEqual(Convert.FromHexString("3410000000443322111200000013004b00")),"actual RunOnce slot1to2 native17B golden and normal clear");
 var frame=tap.Frames.Single(x=>x.Opcode==85);byte[] expected=Convert.FromHexString("1e0055000000000000000000080000000000000000004b00000000000000");
 System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(expected.AsSpan(4),c.HeroGuid.Raw);
 Check(frame.AttributeFrameHex==Convert.ToHexString(expected).ToLowerInvariant(),"actual Host85 frame equals independent30B golden");
 var sequence=tap.Frames;Check(sequence.First(x=>x.Direction=="client_to_host"&&x.Opcode==45).Sequence<sequence.First(x=>x.Opcode==42).Sequence&&sequence.First(x=>x.Opcode==42).Sequence<sequence.First(x=>x.Opcode==82).Sequence&&sequence.First(x=>x.Opcode==82).Sequence<frame.Sequence,"actual45 then42 then82 then85 wire ordering");
 File.WriteAllText(Path.Combine(output,"actual-checker-result.json"),JsonSerializer.Serialize(result));
 var equal=host.RunOwnerHpAdmissionFixture(host.CaptureOwnerHpAdmission(identity.Id),100);Check(equal.NativePacket is null&&equal.Slot==2&&equal.PendingCount==0,"equal fixture HP emits no native or85 packet");
 // Explicit ordered83/82 test, preserving existing movement profile restrictions.
 var original=c.Objects[c.HeroGuid];Inject(MobileWorldCodec.EncodeRemoveObject(c.HeroGuid));Until(()=>c.Presentation.Hero is null,c);
 Check(!attr.Active&&c.HeroAttributes is null&&c.Presentation.CurrentHp is null,"actual83 retires overlay");
 Inject(MobileWorldCodec.EncodeCreateObject(original,c.HeroGuid));Until(()=>c.Presentation.Hero is not null,c);
 Check(!ReferenceEquals(hero,c.Presentation.Hero)&&c.Presentation.CurrentHp==c.Presentation.Hero!.Hp&&c.HeroAttributes!.AppliedMessages==0,"sameGUID82 fresh identity initial HP");
 var stale=host.CaptureOwnerHpAdmission(identity.Id);var old=c.HeroAttributes!;
 Check(Call<ActionResult>(c,Op.CharacterLeave,new EmptyRequest()).Success,"actual leave");Until(()=>c.Phase==MobileBootstrapPhase.Authenticated,c);
 Check(!old.Active&&c.HeroAttributes is null&&c.Presentation.CurrentHp is null,"leave43 retires overlay");
 Reject(()=>host.RunOwnerHpAdmissionFixture(stale,66),"stale producer envelope cannot enqueue after leave");
 Select(c,identity.Id);Check(c.HeroAttributes!.AppliedMessages==0,"reselection begins without prior HP overlay");
 old=c.HeroAttributes;c.Disconnect();Check(!old!.Active&&c.HeroAttributes is null,"disconnect retires overlay");Until(()=>Peers()==0);
}
using(var c=new MobileBootstrapClient(requireGodotPresentation:true,enableOwnerHpAdmission:true))
{
 var identity=Enter(c);var old=c.HeroAttributes!;var held=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
 host.BeforeOutboundWriteForTest=(op,ct)=>{if(op==85){held.TrySetResult();return release.Task.WaitAsync(ct);}return Task.CompletedTask;};
 host.RunOwnerHpAdmissionFixture(host.CaptureOwnerHpAdmission(identity.Id),75);held.Task.WaitAsync(TimeSpan.FromSeconds(8)).GetAwaiter().GetResult();
 c.SendControl(Op.CharacterLeave,new EmptyRequest());Check(c.Phase==MobileBootstrapPhase.Leaving&&!old.Active,"local leave retires before queued85 arrives");
 release.TrySetResult();Until(()=>c.Phase==MobileBootstrapPhase.Authenticated,c);Check(c.HeroAttributes is null&&c.Presentation.Hero is null&&old.AppliedMessages==0,"queued known85 while Leaving never revives old scope");
 host.BeforeOutboundWriteForTest=null;c.Disconnect();Until(()=>Peers()==0);
}
foreach(string malformed in new[]{"other-guid","other-field","two-fields","high-bit","empty-mask","trailing","truncated","removed-hero"})
using(var c=new MobileBootstrapClient(requireGodotPresentation:true,enableOwnerHpAdmission:true))
{
 Enter(c);var old=c.HeroAttributes!;int notificationsBefore=0;old.PropertyChanged+=_=>notificationsBefore++;
 var body=AttributeCodec.Encode(AttributeCodec.CreateMasked(85,c.HeroGuid,ObjectPropertyType.Hero,new[]{new AttributeValue(3,75)})).Payload;
 if(malformed=="other-guid")body[0]^=1;
 if(malformed=="other-field")body[8]=16;
 if(malformed=="two-fields")body=AttributeCodec.Encode(AttributeCodec.CreateMasked(85,c.HeroGuid,ObjectPropertyType.Hero,new[]{new AttributeValue(3,75),new AttributeValue(4,200)})).Payload;
 if(malformed=="high-bit")System.Buffers.Binary.BinaryPrimitives.WriteUInt64LittleEndian(body.AsSpan(18),0x80000000);
 if(malformed=="empty-mask")body=AttributeCodec.Encode(AttributeCodec.CreateMasked(85,c.HeroGuid,ObjectPropertyType.Hero,Array.Empty<AttributeValue>())).Payload;
 if(malformed=="trailing")body=body.Concat(new byte[]{0}).ToArray();
 if(malformed=="truncated")body=body[..^1];
 if(malformed=="removed-hero"){Inject(MobileWorldCodec.EncodeRemoveObject(c.HeroGuid));Until(()=>c.Presentation.Hero is null,c);}
 Inject(new(85,body));Until(()=>c.Phase==MobileBootstrapPhase.Failed||old.AppliedMessages!=0,c);
 Check(!old.Active&&old.AppliedMessages==0&&notificationsBefore==0&&c.Presentation.Hero is null,"strict HP85 admission rejects "+malformed+" before writes");
 c.Disconnect();Until(()=>Peers()==0);
}
foreach(string action in new[]{"disconnect","leave","sameGUID-recreate"})
using(var c=new MobileBootstrapClient(requireGodotPresentation:true,enableOwnerHpAdmission:true))
{
 var identity=Enter(c);var old=c.HeroAttributes!;var oldHero=c.Presentation.Hero!;var original=c.Objects[c.HeroGuid];bool notified=false;
 old.PropertyChanged+=id=>
 {
  Check(old.ReadRaw(3)==75,"callback "+action+" sees committed write");notified=true;
  if(action=="disconnect")c.Disconnect();
  else if(action=="leave")c.SendControl(Op.CharacterLeave,new EmptyRequest());
  else
  {
   // Explicit reentrant callback unit boundary, not a new production send path.
   var handle=typeof(MobileBootstrapClient).GetMethod("HandleWorld",BindingFlags.Instance|BindingFlags.NonPublic)!;
   handle.Invoke(c,new object[]{MobileWorldCodec.EncodeRemoveObject(c.HeroGuid)});
   handle.Invoke(c,new object[]{MobileWorldCodec.EncodeCreateObject(original,c.HeroGuid)});
  }
 };
 host.RunOwnerHpAdmissionFixture(host.CaptureOwnerHpAdmission(identity.Id),75);Until(()=>notified,c);
 Check(!old.Active&&!ReferenceEquals(c.HeroAttributes,old)&&!ReferenceEquals(c.Presentation.Hero,oldHero),"callback "+action+" cannot republish retired creation");
 if(action=="sameGUID-recreate")Check(c.Presentation.Hero is not null&&c.Presentation.CurrentHp==c.Presentation.Hero.Hp&&c.HeroAttributes!.AppliedMessages==0,"callback new sameGUID creation retains its initial HP");
 else Check(c.Presentation.Hero is null&&!c.Presentation.Entered,"callback retired scope stays empty");
 if(action=="leave")Until(()=>c.Phase==MobileBootstrapPhase.Authenticated,c);
 c.Disconnect();Until(()=>Peers()==0);
}
using(var c=new MobileBootstrapClient(requireGodotPresentation:true))
{
 Check(c.ConnectAsync("127.0.0.1",tap.Port).GetAwaiter().GetResult(),"ordinary client socket connect");
 c.SendControl(Op.AuthRegister,new AuthRequest{Username="hp"+Guid.NewGuid().ToString("N")[..14],Password=Guid.NewGuid().ToString("N")});
 Until(()=>c.Phase==MobileBootstrapPhase.Failed,c);Check(c.Failure=="mobile_runtime_profile_mismatch","ordinary client rejects fixture server at authentication");c.Disconnect();Until(()=>Peers()==0);
}
using(var listener=new TcpListener(IPAddress.Loopback,0))
{
 listener.Start();using var c=new MobileBootstrapClient();var accept=listener.AcceptTcpClientAsync();
 Check(c.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port).GetAwaiter().GetResult(),"forbidden85 socket fixture connected");using var peer=accept.GetAwaiter().GetResult();
 FrameCodec.WriteAsync(peer.GetStream(),85,golden[4..]).GetAwaiter().GetResult();Until(()=>c.Phase==MobileBootstrapPhase.Failed,c);
 Check(c.HeroAttributes is null,"ordinary parser rejects85 through actual socket");listener.Stop();
}
host.DisposeAsync().AsTask().GetAwaiter().GetResult();
File.WriteAllText(Path.Combine(output,"wire-trace.json"),JsonSerializer.Serialize(tap.Frames,new JsonSerializerOptions{WriteIndented=true}));
var report=new{status="PASS",checks=passed.Count,passed,scope="Explicit fixture checker -> real Host socket -> mobile85 -> existing presentation overlay. No real Player cadence, combat, persistence mutation, or wire epoch inference."};
File.WriteAllText(Path.Combine(output,"report.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine(JsonSerializer.Serialize(report));
