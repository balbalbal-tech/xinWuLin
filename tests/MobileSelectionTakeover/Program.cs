using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var audience=MobileBootstrapAudience.GodotCanonicalCreatureRepeatedAdmission;
MobileBootstrapLaunch.PrepareSaveDirectory(output,audience);
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
var clock=new TestClock();
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,maps,0,AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),MobileBootstrap:new(projection,Audience:audience)),clock);
using var a=new MobileBootstrapClient(true,()=>0,enableRepeatedPath:true,enableOrdinaryCreature:true);
using var b=new MobileBootstrapClient(true,()=>0,enableRepeatedPath:true,enableOrdinaryCreature:true);
int checks=0;void Check(bool v,string label){checks++;if(!v)throw new Exception(label);}
void Until(MobileBootstrapClient c,Func<bool> done,string label)
{long end=Environment.TickCount64+8000;while(true){c.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+c.Phase+":"+c.Failure);Thread.Yield();}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? reply=null;Until(c,()=>{while(c.ControlReplies.TryDequeue(out var x))if(x.RequestId==id)reply=(T)x.Value;return reply is not null;},"control"+op);return reply!;}
uint Create(MobileBootstrapClient c,string name)
{var r=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(r.Accepted&&r.Saved,"create");return r.CharacterId;}
void Ready(MobileBootstrapClient c)
{Until(c,()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"45");Until(c,()=>c.Phase==MobileBootstrapPhase.InMap&&c.Presentation.Hero is not null,"42+Hero82");}
try
{
 host.StartAsync().GetAwaiter().GetResult();Check(a.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"A connect");
 var auth=Call<AuthResult>(a,Op.AuthRegister,new AuthRequest{Username="r"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")});Check(auth.Success,"A auth");
 uint first=Create(a,"接管甲"),second=Create(a,"接管乙");
 Check(Call<ActionResult>(a,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=first}).Success,"A select");Ready(a);
 var old=host.CaptureMobilePlayerSender(first);
 Check(b.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"B connect");
 Check(Call<AuthResult>(b,Op.AuthResume,new ResumeRequest{Token=auth.Token}).Success,"same account exact ticket resume");
 Check(!Call<ActionResult>(b,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=second}).Success,"other character still blocked by capacity");
 Check(ReferenceEquals(old,host.CaptureMobilePlayerSender(first))&&!old.Retired,"failed capacity preserves old lease");
 Check(Call<ActionResult>(b,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=first}).Success,"same character takeover succeeds");Ready(b);
 var current=host.CaptureMobilePlayerSender(first);Check(old.Retired&&!ReferenceEquals(old,current)&&!current.Retired,"old lease retired before new ready lease");
 bool refused=false;try{host.SendMobilePlayerPacket(old,MobileWorldCodec.EncodeRemoveObject(ObjGuid.Create(24849,10)));}catch(InvalidOperationException){refused=true;}
 Check(refused,"old captured sender cannot target replacement");
 Until(a,()=>a.Phase==MobileBootstrapPhase.Failed,"old session replaced");Check(a.Failure=="mobile_session_replaced","old client exact replacement notice");
 a.Dispose();
 var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
 var gate=typeof(BusinessServer).GetField("_gate",flags)!.GetValue(host)!;
 var peers=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_peers",flags)!.GetValue(host)!;
 Until(b,()=>{lock(gate)return !peers.Contains(old.PeerId);},"old real Peer finally removed");
 clock.Advance(56);host.PollMobileBootstrapOnce();
 Check(ReferenceEquals(current,host.CaptureMobilePlayerSender(first))&&!current.Retired,"old teardown cannot retire new lease");
 int pong=b.ObservedOpcodes.Count(op=>op==Op.Pong);
 b.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();
 Until(b,()=>b.ObservedOpcodes.Count(op=>op==Op.Pong)>pong,"new real pong");
 Check(b.Phase==MobileBootstrapPhase.InMap,"new peer remains responsive");
}
finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Console.WriteLine($"PASS {checks}: actual two-peer same-ticket reconnect/takeover, capacity and captured lease fences.");
