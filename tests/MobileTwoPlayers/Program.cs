using Jianxia2.BusinessHost;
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
host.BeforeMobilePlayerPublishForTest=(r,h)=>handles[uint.Parse(h.Input.CharacterId)]=(r,h);
try
{
 host.StartAsync().GetAwaiter().GetResult();var a=NewClient();var authA=Register(a);
 uint unused=Create(a,"空位甲"),unused2=Create(a,"空位乙"),idA=Create(a,"互见甲");
 var b=NewClient();Register(b);Create(b,"空位丙");uint idB=Create(b,"互见乙");
 Check(idA>2&&idB>2&&idA!=idB,"character UIDs deliberately differ from actual slots1/2");
 Check(Select(a,idA),"A select");Ready(a);Check(a.RemotePlayerScope!.Registry.Count==0,"first has no fabricated peer");
 Check(Select(b,idB),"B select");Ready(b);
 var guidA=ObjGuid.Create(idA,11);var guidB=ObjGuid.Create(idB,11);
 Until(()=>a.RemotePlayerScope!.Registry.FindController(guidB) is not null&&b.RemotePlayerScope!.Registry.FindController(guidA) is not null,"mutual82");
 var atB=b.RemotePlayerScope!.Registry.FindController(guidA)!;var btA=a.RemotePlayerScope!.Registry.FindController(guidB)!;
 Check(b.RemotePlayerScope.Project(atB).Name=="互见甲"&&a.RemotePlayerScope.Project(btA).Name=="互见乙","real independent character names");
 Check(atB.Snapshot().Body is PlayerCreateBody and not HeroCreateBody&&btA.Snapshot().Body is PlayerCreateBody and not HeroCreateBody,"remote82 has no Hero tail");
 Check(a.HeroGuid==guidA&&b.HeroGuid==guidB,"each selected Hero remains distinct");
 var ha=handles[idA];var hb=handles[idB];
 Check(ReferenceEquals(ha.Registry,hb.Registry)&&ha.Registry.Inspect(ha.Handle).RootSlot==1&&hb.Registry.Inspect(hb.Handle).RootSlot==2,"real same registry slots1/2");
 Check(!ReferenceEquals(ha.Registry.Inspect(ha.Handle).RootLifetime,hb.Registry.Inspect(hb.Handle).RootLifetime),"independent real roots");
 Check(host.MobilePlayerLinkCount==2,"two exact player leases");
 var c=NewClient();Register(c);uint idC=Create(c,"互见丙");Check(!Select(c,idC),"third concurrent player refused");
 Check(ha.Registry.IsLive(ha.Handle)&&hb.Registry.IsLive(hb.Handle),"capacity refusal preserves both roots");
 var origin=ha.Registry.CaptureMetric(ha.Handle).State.Position;
 var target=new Vector3f((float)origin.X-2,0,(float)origin.Z);
 Check(a.RequestRepeatedPath(target),"actual player47 request");Fence(a);
 for(int i=0;i<6;i++)
 {clock.Advance(56);host.PollMobileBootstrapOnce();a.AdvanceRepeated(1d/18);a.RemotePlayerScope?.AdvanceStopCorrections(1f/18);b.RemotePlayerScope?.AdvanceStopCorrections(1f/18);Fence(b);}
 Check(a.RequestRepeatedStop(),"actual queued player stop request");Fence(a);
 for(int i=0;i<5;i++){clock.Advance(56);host.PollMobileBootstrapOnce();a.AdvanceRepeated(1d/18);b.RemotePlayerScope?.AdvanceStopCorrections(1f/18);Fence(b);}
 Until(()=>b.ObservedOpcodes.Contains((ushort)49),"remote49");
 Check(b.ObservedOpcodes.Contains((ushort)47)&&b.ObservedOpcodes.Contains((ushort)48),"real established47 and qualified48");
 Check(!a.ObservedOpcodes.Contains((ushort)47)&&!a.ObservedOpcodes.Contains((ushort)48)&&!a.ObservedOpcodes.Contains((ushort)49),"observer path does not overwrite Hero control");
 b.RemotePlayerScope!.AdvanceStopCorrections(1);
 var final=ha.Registry.CaptureMetric(ha.Handle).State.Position;var shown=b.RemotePlayerScope.Project(atB).Position;
 Check(Math.Abs(shown.X-final.X)<.001&&Math.Abs(shown.Z-final.Z)<.001,"remote stop reaches actual saved position");
 Check(hb.Registry.CaptureMetric(hb.Handle).State.Position!=final,"other runtime position unaffected");
 var d=NewClient();Check(d.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"replacement connect");
 Check(Call<AuthResult>(d,Op.AuthResume,new ResumeRequest{Token=authA.Token}).Success,"exact owner resume");
 Check(!Select(d,unused),"same account different character refused");
 var oldLease=host.CaptureMobilePlayerSender(idA);int old83=b.ObservedOpcodes.Count(op=>op==83);
 Check(Select(d,idA),"same-character takeover");Ready(d);
 Until(()=>b.RemotePlayerScope.Registry.FindController(guidA) is{} fresh&&!ReferenceEquals(fresh,atB),"old83 then replacement82");
 Check(!atB.Alive&&b.ObservedOpcodes.Count(op=>op==83)==old83+1,"old remote creation retired once before sameGUID replacement");
 Check(oldLease.Retired&&!ha.Registry.IsLive(ha.Handle)&&hb.Registry.IsLive(hb.Handle),"takeover revokes only old source root and lease");
 a.Dispose();Fence(b);Fence(d);Check(host.MobilePlayerLinkCount==2,"old peer teardown preserves replacement and other player");
 Check(Call<ActionResult>(d,Op.CharacterLeave,new EmptyRequest()).Success,"replacement leaves");
 Until(()=>b.RemotePlayerScope.Registry.Count==0,"remaining player gets83");
 Check(hb.Registry.IsLive(hb.Handle)&&host.MobilePlayerLinkCount==1,"leave preserves remaining exact lease");
 Check(Select(c,idC),"released slot admits different account");Ready(c);
 Until(()=>b.RemotePlayerScope.Registry.FindController(ObjGuid.Create(idC,11)) is not null,"new character82");
 Check(handles[idC].Registry.Inspect(handles[idC].Handle).RootSlot==1&&hb.Registry.IsLive(hb.Handle),"slot1 reuse does not invalidate slot2 generation");
 Check(b.Phase==MobileBootstrapPhase.InMap&&c.Phase==MobileBootstrapPhase.InMap,"both surviving clients remain live");
}
finally{foreach(var c in clients)c.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Console.WriteLine($"PASS {checks} actual two-account Player82/83/47/48/49 and lifetime checks");
