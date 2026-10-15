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
var boundFrames=new Dictionary<uint,uint>();
host.BeforeMobilePlayerPublishForTest=(r,h)=>
{
 uint id=uint.Parse(h.Input.CharacterId);handles[id]=(r,h);var p=r.InspectPlayerBacking(h);
 Check(r.ReadPlayer64(h,p.PlayerAddress+0x87130)==p.PlayerAddress,"actual save owner is same Player backing");
 uint frame=r.ReadPlayer32(h,p.PlayerAddress+0x87128);boundFrames[id]=frame;
 Check(frame==host.MobileBootstrapDiagnostics.Accepted,"binding sampled actual current Core frame");
 Check(r.ReadPlayer64(h,p.PlayerAddress+0x5cf0+0x1a0)==p.PlayerAddress,"checker owner remains separate same-player member");
};
try
{
 using(var unbound=new NewMobileRuntimeRegistry(MetricNavigation.Load(navigation),NewMobileAdmissionMode.MetricRepeatedV1))
 {
  var point=new MetricPoint(MetricProjection.AnchorX,MetricProjection.AnchorZ);MetricProjection.TryBusinessMirror(point,out var mirror);
  var h=unbound.PrepareMetric(new("bare","9",1,"none",1,100,100,mirror.XQ16,mirror.YQ16),point,new(1,0),1,new(100,100,100,100,100,100));
  var p=unbound.InspectPlayerBacking(h);
  Check(unbound.ReadPlayer32(h,p.PlayerAddress+0x87128)==0&&unbound.ReadPlayer64(h,p.PlayerAddress+0x87130)==0,"default constructor initializes exactly timer0/owner0 without provider");
  bool unknown=false;try{_=unbound.ReadPlayer32(h,p.PlayerAddress+0x8712c);}catch(InvalidOperationException){unknown=true;}Check(unknown,"four-byte member padding stays unknown");
 }
 bool failFrame=true;
 using(var retry=new NewMobileRuntimeRegistry(MetricNavigation.Load(navigation),NewMobileAdmissionMode.MetricRepeatedV1,readSaveOwnerFrame:()=>failFrame?throw new IOException("frame-provider-failure"):17u))
 {
  var point=new MetricPoint(MetricProjection.AnchorX,MetricProjection.AnchorZ);MetricProjection.TryBusinessMirror(point,out var mirror);
  NewMobileRuntimeHandle PrepareRetry()=>retry.PrepareMetric(new("retry","9",1,"none",1,100,100,mirror.XQ16,mirror.YQ16),point,new(1,0),1,new(100,100,100,100,100,100));
  bool refused=false;try{_=PrepareRetry();}catch(IOException e)when(e.Message=="frame-provider-failure"){refused=true;}Check(refused,"fresh frame provider failure propagates unchanged");
  failFrame=false;var h=PrepareRetry();var p=retry.InspectPlayerBacking(h);
  Check(retry.Inspect(h).RootSlot==1&&retry.ReadPlayer32(h,p.PlayerAddress+0x87128)==17,"failed unpublished preparation leaves slot reusable with fresh binding");
 }
 host.StartAsync().GetAwaiter().GetResult();var a=NewClient();Register(a);uint idA=Create(a,"保存甲");Check(Select(a,idA),"A select");Ready(a);
 for(int i=0;i<4;i++){clock.Advance(56);host.PollMobileBootstrapOnce();}
 var b=NewClient();Register(b);uint idB=Create(b,"保存乙");Check(Select(b,idB),"B select");Ready(b);
 Check(boundFrames[idB]>=4&&boundFrames[idB]>boundFrames[idA],"later real admission binds fresh nonzero frame");
 var ha=handles[idA];var hb=handles[idB];var pa=ha.Registry.InspectPlayerBacking(ha.Handle);var pb=hb.Registry.InspectPlayerBacking(hb.Handle);
 Check(pa.PlayerAddress!=pb.PlayerAddress,"different accounts have independent save-owner storage");
 Check(Call<ActionResult>(a,Op.CharacterLeave,new EmptyRequest()).Success,"A leaves");
 bool retired=false;try{_=ha.Registry.ReadPlayer64(ha.Handle,pa.PlayerAddress+0x87130);}catch(InvalidOperationException){retired=true;}Check(retired,"retired save owner unreadable");
 Check(hb.Registry.ReadPlayer64(hb.Handle,pb.PlayerAddress+0x87130)==pb.PlayerAddress,"other owner survives retirement");
 Check(Select(a,idA),"A reselect");Ready(a);var replacement=handles[idA];var next=replacement.Registry.InspectPlayerBacking(replacement.Handle);
 Check(next.PlayerAddress!=pa.PlayerAddress,"reused slot has new owner address and initialization");
}
finally{foreach(var c in clients)c.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Console.WriteLine($"PASS {checks} actual save-owner initialization and two-account frame binding checks");
