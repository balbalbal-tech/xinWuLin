using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using Jianxia2.MobileAttributeProtocol;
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
host.BeforeMobilePlayerPublishForTest=(r,h)=>handles[uint.Parse(h.Input.CharacterId)]=(r,h);

int ObserveRemote85(MobileBootstrapClient c,ObjGuid remote)
{
 c.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();
 long end=Environment.TickCount64+8000;
 while(!c.Connection.Incoming.Any(p=>p.Opcode==Op.Pong)){if(Environment.TickCount64>end)throw new TimeoutException("raw fence");Thread.Yield();}
 int n=0;
 foreach(var p in c.Connection.Incoming.ToArray())if(p.Opcode==85&&new PacketReader(p.Payload).Guid()==remote)
 {
  var decoded=AttributeCodec.Decode(new Jianxia2.MobileWorldProtocol.Packet(85,p.Payload),ObjectPropertyType.Player);
  Check(decoded.Values.Count==2&&decoded.Values[0].Index==3&&decoded.Values[0].RawBits==60&&decoded.Values[1].Index==4&&decoded.Values[1].RawBits==100,"actual wire85 is normalized ratio");n++;
 }
 c.Pump();return n;
}
try
{
 host.StartAsync().GetAwaiter().GetResult();var a=NewClient();Register(a);uint ia=Create(a,"比例甲");
 Check(Select(a,ia),"initial select");Ready(a);var h=handles[ia];var saved=h.Registry.CaptureMetric(h.Handle);
 Check(Call<ActionResult>(a,Op.CharacterLeave,new EmptyRequest()).Success,"leave before stored fixture");
 // Test-only persisted resource fixture via existing real save transaction. No live root or network injection.
 host.Store.SaveMobileMetric(ia,saved with {Resources=saved.Resources with {Hp=73,MaxHp=120}});
 Check(Select(a,ia),"restore actual root");Ready(a);
 var hero=(HeroCreateBody)a.Objects[a.HeroGuid].Body;Check(hero.Values64[3]==73&&hero.Values64[4]==120,"own Hero stays absolute");
 var b=NewClient();Register(b);uint ib=Create(b,"比例乙");Check(Select(b,ib),"observer select");Ready(b);
 var guid=ObjGuid.Create(ia,11);Until(()=>b.RemotePlayerScope!.Registry.FindController(guid) is not null,"remote82");
 var entry=b.RemotePlayerScope!.Registry.FindController(guid)!;var body=entry.Snapshot().Body;
 Check(body.Values64[3]==60&&body.Values64[4]==100,"remote82 uses same source percent");
 var actual=handles[ia].Registry.CaptureMetric(handles[ia].Handle).Resources;Check(actual.Hp==73&&actual.MaxHp==120,"canonical root remains absolute");
 int updates=0;
 for(int frame=0;frame<14;frame++){clock.Advance(56);host.PollMobileBootstrapOnce();updates+=ObserveRemote85(b,guid);a.Pump();}
 Check(updates>=2,"unchanged source opportunities still send ratio85");
 Check(ReferenceEquals(entry,b.RemotePlayerScope.Registry.FindController(guid))&&entry.Alive,"85 preserves remote creation");
 Check(entry.Snapshot().Body.Values64[3]==60&&entry.Snapshot().Body.Values64[4]==100,"consumer stores ratio unchanged");
 Check(a.Phase==MobileBootstrapPhase.InMap&&b.Phase==MobileBootstrapPhase.InMap,"both connections remain live");
}
finally{foreach(var c in clients)c.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Console.WriteLine($"PASS {checks} actual two-player ratio82/85 checks");
