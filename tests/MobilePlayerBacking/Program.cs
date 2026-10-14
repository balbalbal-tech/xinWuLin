using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.MobileRegionSampling;
using static Assertions;
if(args.Length!=3)throw new ArgumentException("root maps fresh-output");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh_output_required");Directory.CreateDirectory(output);
string navPath=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
var nav=MetricNavigation.Load(navPath);var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
void Reject(Action action,string name)
{bool rejected=false;try{action();}catch(Exception e)when(e is InvalidOperationException or ArgumentException or ObjectDisposedException){rejected=true;}Check(rejected,name);}
BusinessServerOptions Options(string name,MobileBootstrapAudience audience=MobileBootstrapAudience.GodotSingleHeroMetricAdmission)=>new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),Path.Combine(output,name),maps,0,AdventureNavigationPath:navPath,MobileBootstrap:new(projection,Audience:audience));
NewMobileRuntimeRegistry Registry(BusinessServer host)=>(NewMobileRuntimeRegistry)Read(host,"_mobileRegistry")!;
MobilePlayerSenderLease?[] Links(BusinessServer host)=>(MobilePlayerSenderLease?[])Read(host,"_mobilePlayerLinks")!;
object Gate(BusinessServer host)=>Read(host,"_gate")!;
void Set(object o,string name,object value)=>o.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(o,value);
NewMobileRuntimeHandle Prepare(NewMobileRuntimeRegistry reg,long epoch=1)
{
 var point=new MetricPoint(MetricProjection.AnchorX,MetricProjection.AnchorZ);Check(MetricProjection.TryBusinessMirror(point,out var mirror),"actual metric initial mirror");
 return reg.PrepareMetric(new("backing-test","1",1,"transport-long-not-source-link",epoch,100,100,mirror.XQ16,mirror.YQ16),point,new MetricFacing(1,0),1,new(100,100,100,100,100,100));
}
foreach(var mode in new[]{NewMobileAdmissionMode.MetricV1,NewMobileAdmissionMode.MetricRepeatedV1})
{
 using var reg=new NewMobileRuntimeRegistry(nav,mode);var h=Prepare(reg);var i=reg.InspectPlayerBacking(h);ulong p=i.PlayerAddress;
 Check(ReferenceEquals(i.PlayerLifetime,reg.Inspect(h).PlayerLifetime)&&ReferenceEquals(i.NpcLifetime,reg.Inspect(h).RootLifetime),"canonical storage belongs to existing Entry lifetimes");
 Check(i.RepresentedExtent==0x92e90&&i.KnownByteCount==48&&!i.ConnectionRegistered,"finite known mask never whole zero allocation");
 foreach(int offset in new[]{0xc,0x5f60,0x5fb8})Check(reg.ReadPlayer32(h,p+(ulong)offset)==1,"three actual pool index stores");
 Check(reg.ReadPlayer32(h,p+0x178)==1&&reg.ReadPlayer64(h,p+0x180)==i.NpcAddress&&i.NpcAddress==reg.Inspect(h).ManagedTopologyToken,"NPC index and registered root address");
 Check(reg.ReadPlayer8(h,p+0xc)==1&&reg.ReadPlayer16(h,p+0xc)==1,"canonical width alias");
 Set(i.PlayerLifetime,"legacyFlags8721C",2u);
 Check(reg.Inspect(h).PlayerFlags8721C==0&&reg.ReadPlayer32(h,p+0x8721c)==0,"Metric ignores injected Idle compatibility field and retains canonical value");
 Reject(()=>reg.ReadPlayer32(h,p+0x8731c),"Metric unknown never borrows Idle compatibility default");
 foreach(ulong offset in new ulong[]{0,0x2fc,0x5cf0,0x68f8,0x8731c,0x92978,0x92aa0,0x92e8c})Reject(()=>reg.ReadPlayer32(h,p+offset),"unknown source field refused "+offset.ToString("x"));
 Reject(()=>reg.ReadPlayer64(h,p+0x92e8c),"cross extent refused");Reject(()=>reg.ReadPlayer32(h,p-1),"below address refused");
 foreach(int badLink in new[]{int.MinValue,-1,1800,int.MaxValue})
 {
  Reject(()=>reg.BindPlayerConnection(h,new object(),badLink),"invalid signed link refused "+badLink);
  Check(!reg.InspectPlayerBacking(h).ConnectionRegistered,"invalid link leaves registration absent");
  Reject(()=>reg.ReadPlayer32(h,p+0x2fc),"invalid link leaves canonical field unreadable");
 }
 object registration=new();reg.BindPlayerConnection(h,registration,1799);Check(reg.ReadPlayer32(h,p+0x2fc)==1799,"upper valid link canonical");
 Reject(()=>reg.BindPlayerConnection(h,new object(),0),"duplicate binding refuses");Reject(()=>reg.UnbindPlayerConnection(h,new object()),"foreign unbind refuses");
 reg.Publish(h);Check(reg.IsPlayerConnectionCurrent(h,registration,1799),"published current registration");
 reg.UnbindPlayerConnection(h,registration);Reject(()=>reg.ReadPlayer32(h,p+0x2fc),"unbound link unknown again");reg.Retire(h);
 Reject(()=>reg.ReadPlayer32(h,p+0xc),"retired held handle read rejects");
 var next=Prepare(reg,2);var ni=reg.InspectPlayerBacking(next);Check(ni.PlayerAddress!=p&&!ReferenceEquals(ni.PlayerLifetime,i.PlayerLifetime)&&ni.SlotGeneration>i.SlotGeneration,"reuse new actual Player address generation");reg.Retire(next);
}
using(var idle=new NewMobileRuntimeRegistry())
{
 var h=idle.Prepare(new("a","1",1,"p",1,100,100,1607L*65536,3164L*65536));
 Check(idle.Inspect(h).PlayerSlot==0&&idle.Inspect(h).PlayerActive==1,"legacy idle finite projection unchanged");
 Set(idle.Inspect(h).PlayerLifetime,"legacyFlags8721C",2u);
 Check(idle.Inspect(h).PlayerFlags8721C==2,"Idle retains exact existing fault-injected flag observation");
 using(var metric=new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricV1))
 {
  var mh=Prepare(metric);var mi=metric.InspectPlayerBacking(mh);
  Check(metric.Inspect(mh).PlayerFlags8721C==0&&metric.ReadPlayer32(mh,mi.PlayerAddress+0x8721c)==0,"Idle field injection cannot affect independent actual Metric backing");
  Reject(()=>metric.ReadPlayer32(mh,mi.PlayerAddress+0x8731c),"Idle field injection cannot make Metric unknown bytes known");metric.Retire(mh);
 }
 Reject(()=>idle.InspectPlayerBacking(h),"idle raw interface refused");Reject(()=>idle.BindPlayerConnection(h,new object(),0),"idle registration refused");idle.Retire(h);
}
Group("canonical real registry backing and fail-closed unknowns");

foreach(var audience in new[]{MobileBootstrapAudience.GodotSingleHeroMetricAdmission,MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission})
{
 var clock=new TestClock();await using var host=new BusinessServer(Options(audience.ToString()),clock);using var wire=new Wire();
 await host.StartAsync();Set(host,"_nextPeer",(long)int.MaxValue+10);await wire.Connect(host);Check((await wire.Authenticate()).Success,"actual authenticated peer");
 var created=await wire.Create("身份接线");Check(created.Accepted&&created.Saved,"actual durable character");uint id=created.CharacterId;
 Check((await wire.Select(id)).Success,"actual selection registered");var reg=Registry(host);var h=host.MobileAdmissionDiagnostics.Handle!;var identity=reg.InspectPlayerBacking(h);
 Check(host.MobilePlayerLinkCount==1&&reg.ReadPlayer32(h,identity.PlayerAddress+0x2fc)==0,"first source link0 independent from long peer");
 Reject(()=>host.CaptureMobilePlayerSender(id),"sender before Ready refused");await wire.Ready();var old=host.CaptureMobilePlayerSender(id);
 Check(old.PeerId>int.MaxValue&&old.Link==0&&old.Runtime==h&&ReferenceEquals(old.PlayerLifetime,identity.PlayerLifetime),"long Peer mapped without truncation");
 var linked=((IEnumerable<SourceReceiver>)Read(Read(host,"_mobileSampler")!,"_receivers")!).Single();
 Check(linked.Link==old.Link&&linked.Link==0,"actual source receiver uses registered source link, not long Peer.Id");
 var scope=old.Selection;var hero=(ObjGuid)Read(scope,"Hero")!;uint epoch=(uint)Read(scope,"SpeedEpoch")!;var pos=(Vector3f)Read(scope,"Position")!;
 var packet=MobileWorldCodec.EncodeStopNotification(new(hero,epoch,pos,new(0,0,1)));
 // Real synchronous source sampling must route its small link back to this actual
 // large transport ID, through Ready and the existing actor ticket/writer path.
 for(int frame=0;frame<18;frame++){clock.Advance(56);host.PollMobileBootstrapOnce();}
 await wire.Until(()=>wire.Observed.Where(x=>x.Opcode==82).Any(x=>MobileWorldCodec.DecodeCreateObject(new(82,x.Payload),hero).Guid.TypeId==10));
 Check((bool)Read(scope,"CreatureKnown")!&&host.MobileAdmissionDiagnostics.LastFailure is null,"long Peer completes actual Ready/source-sample/socket creation");
 int before=wire.Observed.Count(x=>x.Opcode==49);host.SendMobilePlayerPacket(old,packet);await wire.Until(()=>wire.Observed.Count(x=>x.Opcode==49)>before);
 Reject(()=>host.SendMobilePlayerPacket(old,new(85,[])),"does not expand metric HP85 admission");
 Check((await wire.Leave()).Success&&host.MobilePlayerLinkCount==0&&old.Retired,"leave revokes lease before backing disposal");
 Reject(()=>host.SendMobilePlayerPacket(old,packet),"old sender after leave rejects");Reject(()=>reg.ReadPlayer32(h,identity.PlayerAddress+0x2fc),"old live read after leave rejects");
 Check((await wire.Select(id)).Success,"same peer reselect");await wire.Ready();var samePeer=host.CaptureMobilePlayerSender(id);
 Check(samePeer.Link==old.Link&&samePeer.PeerId==old.PeerId&&samePeer.RegistrationGeneration>old.RegistrationGeneration&&samePeer.SelectionEpoch!=old.SelectionEpoch,"same numeric slot gets new lease and selection");
 Reject(()=>host.SendMobilePlayerPacket(old,packet),"old sender never upgrades into same peer new selection");
 Check((await wire.Leave()).Success,"leave second");
 using var second=new Wire{Account=wire.Account};typeof(Wire).GetField("Password",BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(second,wire.Password);
 await second.Connect(host);Check((await second.Authenticate(false)).Success,"second actual Peer login");Check((await second.Select(id)).Success,"second Peer selection");await second.Ready();var newer=host.CaptureMobilePlayerSender(id);
 Check(newer.Link==old.Link&&newer.PeerId!=old.PeerId&&newer.RegistrationGeneration>samePeer.RegistrationGeneration,"slot reused by genuinely different Peer");
 Reject(()=>host.SendMobilePlayerPacket(old,packet),"old sender cannot reach new Peer");Reject(()=>host.SendMobilePlayerPacket(samePeer,packet),"prior same-peer sender cannot reach new Peer");
 Check((await second.Leave()).Success&&host.MobilePlayerLinkCount==0,"second Peer leave releases link");
 // Deliberate table fault injection tests exhaustion without creating1800 Player
 // objects or claiming1800 authenticated simultaneous selections. All entries use
 // an already retired real lease and are restored before normal admission resumes.
 lock(Gate(host)){Array.Fill(Links(host),newer);}
 Check(!(await wire.Select(id)).Success&&host.MobileAdmissionDiagnostics.LastFailure=="mobile_player_link_domain_exhausted","full1800 domain specifically refuses selection");
 Check(host.MobileAdmissionDiagnostics.Handle is null,"capacity refusal publishes no runtime");
 lock(Gate(host)){Array.Clear(Links(host));for(int i=0;i<1799;i++)Links(host)[i]=newer;}
 Check((await wire.Select(id)).Success,"last free domain entry admitted");await wire.Ready();var last=host.CaptureMobilePlayerSender(id);
 Check(last.Link==1799&&reg.ReadPlayer32(last.Runtime,last.PlayerAddress+0x2fc)==1799,"actual Host last slot registration");
 lock(Gate(host)){for(int i=0;i<1799;i++)Links(host)[i]=null;}
 Check((await wire.Leave()).Success&&host.MobilePlayerLinkCount==0,"last valid slot releases normally");
 // Actual Publish failure, not merely a throw before it: hook first publishes
 // this exact prepared handle, so the real subsequent Publish call must reject.
 NewMobileRuntimeHandle? failed=null;
 host.BeforeMobilePlayerPublishForTest=(r,x)=>{failed=x;r.Publish(x);};
 Check(!(await wire.Select(id)).Success&&host.MobilePlayerLinkCount==0,"registered then Publish failure releases lease");
 Check(failed is not null&&!reg.IsLive(failed),"failed published handle retired");host.BeforeMobilePlayerPublishForTest=null;
 bool reentryRejected=false;
 host.BeforeMobilePlayerPublishForTest=(r,x)=>
 {
  var lease=Links(host).Single(x=>x is not null)!;
  try{typeof(BusinessServer).GetMethod("BeginMobileSelection",BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(host,[lease.Peer,id]);}
  catch(TargetInvocationException e)when(e.InnerException is InvalidOperationException z&&z.Message=="mobile_player_preparation_reentry"){reentryRejected=true;}
 };
 Check((await wire.Select(id)).Success&&reentryRejected&&host.MobilePlayerLinkCount==1,"reentry rejects before second preparation");host.BeforeMobilePlayerPublishForTest=null;await wire.Ready();
 var live=host.CaptureMobilePlayerSender(id);Check(!live.Retired,"subsequent registration still live");
 string? priorFailure=host.MobileAdmissionDiagnostics.LastFailure;long priorHeartbeats=host.MobileAdmissionDiagnostics.Heartbeats;
 clock.Advance(56);host.PollMobileBootstrapOnce();Check(host.MobileAdmissionDiagnostics.Live&&host.MobileAdmissionDiagnostics.Heartbeats==priorHeartbeats+1&&host.MobileAdmissionDiagnostics.LastFailure==priorFailure&&host.MobilePlayerLinkCount==1,"real heartbeat retained, diagnostic history unchanged, backing shared");
 Check((await wire.Leave()).Success,"final leave");
 Check((await wire.Select(id)).Success,"shutdown live selection");await wire.Ready();var shutdown=host.CaptureMobilePlayerSender(id);
 lock(Gate(host))
 {
  var revoke=typeof(BusinessServer).GetMethod("RevokeMobilePlayerConnectionsForShutdown",BindingFlags.NonPublic|BindingFlags.Instance)!;
  revoke.Invoke(host,null);revoke.Invoke(host,null);
 }
 Check(host.MobilePlayerLinkCount==0&&shutdown.Retired&&reg.IsLive(shutdown.Runtime),"shutdown fallback revokes before unfinished Peer finally and registry disposal; idempotent");
 Reject(()=>host.SendMobilePlayerPacket(shutdown,packet),"shutdown fallback sender refuses before disposal");
 await host.DisposeAsync();Check(!reg.IsLive(shutdown.Runtime),"original disposal still completes after fallback");
}
Group("actual TCP Host registration reuse capacity and failed publication");

// Exercise the previously direct Metric failure-retirement path and preserve its
// durable-failure/close outcome while proving the source-link slot is reclaimed.
{
 var clock=new TestClock();var host=new BusinessServer(Options("save-failure"),clock);using var wire=new Wire();
 await host.StartAsync();await wire.Connect(host);Check((await wire.Authenticate()).Success,"failure case auth");var c=await wire.Create("失败退休");Check(c.Accepted,"failure case create");Check((await wire.Select(c.CharacterId)).Success,"failure case select");await wire.Ready();var lease=host.CaptureMobilePlayerSender(c.CharacterId);
 host.Store.BeforeReplace=()=>throw new IOException("backing lease durable failure");clock.Advance(56);host.PollMobileBootstrapOnce();host.Store.BeforeReplace=null;
 Check(host.MobilePlayerLinkCount==0&&lease.Retired&&!Registry(host).IsLive(lease.Runtime),"direct metric failure releases lease before registry retirement");
 Check(host.MobileAdmissionDiagnostics.LastFailure=="backing lease durable failure","prior failure remains visible");
 Reject(()=>host.CaptureMobilePlayerSender(c.CharacterId),"failed sender refused");
 try{await host.DisposeAsync();}catch(InvalidOperationException e)when(e.Message=="ordinary_unpublished_snapshot_shutdown"){Check(true,"existing failed-save shutdown contract retained");}
 Check(host.MobilePlayerLinkCount==0,"shutdown no remaining links");
}
Group("metric failure cleanup preserves existing visible failure");
// Actual production PeriodicTimer/MobileBootstrapLoop, no reflected sample call or
// explicit Poll. Cancellation runs off-gate while the real tick owns that gate,
// deterministically preventing Run's Unselect finally from winning the race.
foreach(var audience in new[]{MobileBootstrapAudience.GodotSingleHeroMetricAdmission,MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission})
{
 await using var host=new BusinessServer(Options("closing-tick-"+audience));using var closing=new Wire();
 await host.StartAsync();await closing.Connect(host);Check((await closing.Authenticate()).Success,"closing tick actual auth");var c=await closing.Create("关闭采样");Check(c.Accepted,"closing tick actual create");Check((await closing.Select(c.CharacterId)).Success,"closing tick actual select");
 var lease=Links(host).Single(x=>x is not null)!;var reg=Registry(host);var hero=(ObjGuid)Read(lease.Selection,"Hero")!;
 var packet=MobileWorldCodec.EncodeStopNotification(new(hero,(uint)Read(lease.Selection,"SpeedEpoch")!,(Vector3f)Read(lease.Selection,"Position")!,new(0,0,1)));
 int sampleHookCalls=0;var cancellationTasks=new List<Task>();Exception? scenarioFailure=null;
 void CancelOffGate(object peer)
 {
  var stop=(CancellationTokenSource)Read(peer,"Stop")!;cancellationTasks.Add(Task.Run(()=>stop.Cancel()));
  Check(SpinWait.SpinUntil(()=>stop.IsCancellationRequested,TimeSpan.FromSeconds(2)),"off-gate cancellation reaches Stop flag while actual Host gate held");
 }
 try
 {
 host.BeforeMobilePlayerSampleValidationForTest=()=>
 {
  Check(Monitor.IsEntered(Gate(host)),"actual tick owns selection gate at sample validation");
  Check(!(bool)Read(lease.Selection,"CreatureKnown")!&&(bool)Read(lease.Selection,"Ready")!,"closing sample reaches unknown creature after actual Ready");
  Check(!lease.Retired&&reg.IsPlayerConnectionCurrent(lease.Runtime,lease,lease.Link),"closing sample has exact live current registration");
  host.BeforeMobilePlayerSampleValidationForTest=null;CancelOffGate(lease.Peer);
  Check(((CancellationTokenSource)Read(lease.Peer,"Stop")!).IsCancellationRequested&&!lease.Retired&&reg.IsLive(lease.Runtime),"Stop observed while server Unselect finally blocked by actual tick gate");
  Reject(()=>host.SendMobilePlayerPacket(lease,packet),"stopped exact owner sender rejects without enqueue");
  Interlocked.Increment(ref sampleHookCalls);
 };
 await closing.Connection.SendPacketAsync(new(45,[]));
 await closing.Until(()=>Volatile.Read(ref sampleHookCalls)==1&&!reg.IsLive(lease.Runtime)&&host.MobilePlayerLinkCount==0);
 await Task.WhenAll(cancellationTasks).WaitAsync(TimeSpan.FromSeconds(2));
 var sampledLoop=(Task)Read(host,"_mobileLoop")!;long retirementFrame=host.MobileBootstrapDiagnostics.Accepted;
 await closing.Until(()=>sampledLoop.IsCompleted||host.MobileBootstrapDiagnostics.Accepted>retirementFrame);
 bool serverStopped=((CancellationTokenSource)Read(host,"_stop")!).IsCancellationRequested;
 if(serverStopped)Console.WriteLine("FAIL_TARGET:ordinary stopped sample cannot cancel Host");
 Check(!serverStopped,"ordinary stopped sample cannot cancel Host");
 lock(Gate(host))Check(lease.Retired&&Read(lease.Peer,"MobileWorld") is null&&!((System.Collections.IDictionary)Read(host,"_peers")!).Contains(lease.PeerId),"actual server Unselect and peer-removal gate stage completed");
 Check(!(bool)Read(lease.Selection,"CreatureKnown")!&&sampleHookCalls==1,"closing sample skipped discovery exactly once");
 using var survivor=new Wire();await survivor.Connect(host);Check((await survivor.Authenticate()).Success,"another real Peer remains accepted after closing sample");var next=await survivor.Create("继续采样");Check(next.Accepted&&(await survivor.Select(next.CharacterId)).Success,"another Peer selection continues");await survivor.Ready();var live=host.CaptureMobilePlayerSender(next.CharacterId);var nextHero=(ObjGuid)Read(live.Selection,"Hero")!;
 await survivor.Until(()=>survivor.Observed.Where(x=>x.Opcode==82).Any(x=>MobileWorldCodec.DecodeCreateObject(new(82,x.Payload),nextHero).Guid.TypeId==10));
 Check((bool)Read(live.Selection,"CreatureKnown")!,"another Peer receives real periodic source creature TCP");long ticks=host.MobileBootstrapDiagnostics.Accepted;await survivor.Until(()=>host.MobileBootstrapDiagnostics.Accepted>ticks);
 Check(!((Task)Read(host,"_mobileLoop")!).IsFaulted,"actual production periodic loop continues");
 // Try only suppresses the precise closing outcome, never identity corruption.
 lock(Gate(host))
 {
  Check(!((CancellationTokenSource)Read(live.Peer,"Stop")!).IsCancellationRequested,"identity corruption control has nonstopped Peer");
  Links(host)[live.Link]=null;bool invariantThrew=false;
  try{typeof(BusinessServer).GetMethod("TryValidateMobilePlayerSender",BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(host,[live,null,true]);}
  catch(TargetInvocationException error)when(error.InnerException is InvalidOperationException){invariantThrew=true;}
  finally{Links(host)[live.Link]=live;}
  Check(invariantThrew,"nonStop registration invariant still throws rather than false");
 }
 Check((await survivor.Leave()).Success,"survivor leaves before Ready closing window");Check((await survivor.Select(next.CharacterId)).Success,"new actual selection for Ready closing window");var pending=Links(host).Single(x=>x is not null)!;int readyHookCalls=0;
 host.BeforeHandle=inbound=>
 {
  if(inbound.Opcode!=45)return;host.BeforeHandle=null;
  Check(Monitor.IsEntered(Gate(host))&&!(bool)Read(pending.Selection,"Ready")!,"actual Ready dispatch gate before readiness");CancelOffGate(pending.Peer);
  Check(!pending.Retired&&reg.IsLive(pending.Runtime),"Ready cancellation before Unselect gate stage");Interlocked.Increment(ref readyHookCalls);
 };
 await survivor.Connection.SendPacketAsync(new(45,[]));await survivor.Until(()=>Volatile.Read(ref readyHookCalls)==1&&!reg.IsLive(pending.Runtime)&&host.MobilePlayerLinkCount==0);
 await Task.WhenAll(cancellationTasks).WaitAsync(TimeSpan.FromSeconds(2));
 Check(!(bool)Read(pending.Selection,"Ready")!&&(int)Read(pending.Selection,"ReceiverIndex")! ==0,"closing Ready handled without receiver attachment");
 Check(!((CancellationTokenSource)Read(host,"_stop")!).IsCancellationRequested,"closing Ready keeps server token live");
 await host.DisposeAsync();Check(readyHookCalls==1,"actual reader cleanup finishes without unexpected Ready fault");
 }
 catch(Exception error){scenarioFailure=error;throw;}
 finally
 {
  // Always observe cancellation callbacks after releasing the Host gate, also
  // when the scenario failed. Preserve both failures rather than hiding either.
  try{await Task.WhenAll(cancellationTasks).WaitAsync(TimeSpan.FromSeconds(2));}
  catch(Exception error)when(scenarioFailure is not null){throw new AggregateException("scenario and off-gate cancellation failed",scenarioFailure,error);}
 }
}
Group("actual periodic sample and Ready closing windows preserve other Peers and invariant failures");
File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks=Count,groups=Groups,scope="real metric canonical identity/backing and NEW connection registration; no Player reset/load/checker scheduling"},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine($"RESULT {Count} assertions, {Groups.Count} groups, PASS");
