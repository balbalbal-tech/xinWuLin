using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using static Assertions;

if(args.Length is <3 or >4)throw new ArgumentException("root maps fresh-output [--baseline-proof]");
bool baseline=args.Length==4&&args[3]=="--baseline-proof";
if(args.Length==4&&!baseline)throw new ArgumentException("unknown mode");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh_output_required");Directory.CreateDirectory(output);
string nav=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
BusinessServerOptions Options(string name,MobileBootstrapAudience audience)=>new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),Path.Combine(output,name),maps,0,AdventureNavigationPath:nav,MobileBootstrap:new(projection,Audience:audience));
object Gate(BusinessServer h)=>Read(h,"_gate")!;
NewMobileRuntimeRegistry Registry(BusinessServer h)=>(NewMobileRuntimeRegistry)Read(h,"_mobileRegistry")!;
StableCurrentRegionSampler Sampler(BusinessServer h)=>(StableCurrentRegionSampler)Read(h,"_mobileSampler")!;
MobilePlayerSenderLease Current(BusinessServer h)=>((MobilePlayerSenderLease?[])Read(h,"_mobilePlayerLinks")!).Single(x=>x is not null)!;
StableSourceSubject Subject(MobilePlayerSenderLease lease)=>(StableSourceSubject)Read(lease.Selection,"Subject")!;
List<StableSourceSubject> Subjects(BusinessServer h)=>(List<StableSourceSubject>)Read(Sampler(h),"_subjects")!;
void Hook(BusinessServer host,Action? action)=>typeof(BusinessServer).GetProperty("AfterMobileReadySubjectAdmissionForTest",BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(host,action);
bool IsStopped(BusinessServer h)=>((CancellationTokenSource)Read(h,"_stop")!).IsCancellationRequested;
async Task Retired(Wire w,BusinessServer h,MobilePlayerSenderLease lease)
{
 await w.Until(()=>{lock(Gate(h))return lease.Retired&&!Registry(h).IsLive(lease.Runtime)&&Read(lease.Peer,"MobileWorld") is null;});
}
async Task<uint> SelectNew(Wire w,BusinessServer h,string name)
{
 await h.StartAsync();await w.Connect(h);Check((await w.Authenticate()).Success,"actual TCP auth");
 var created=await w.Create(name);Check(created.Accepted&&created.Saved,"actual durable create");Check((await w.Select(created.CharacterId)).Success,"actual select");return created.CharacterId;
}
var observations=new List<object>();
foreach(var audience in new[]{MobileBootstrapAudience.GodotSingleHeroMetricAdmission,MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission})
{
 var clock=new TestClock();await using var host=new BusinessServer(Options("residual-"+audience,audience),clock);using var wire=new Wire();
 uint id=await SelectNew(wire,host,"等待入场");await wire.Ready();var old=host.CaptureMobilePlayerSender(id);
 clock.Advance(56);host.PollMobileBootstrapOnce();Check((await wire.Leave()).Success,"actual leave before reselect");
 var sampler=Sampler(host);Check(sampler.ActivationValue==18&&sampler.LinkedReceiverCount==0&&sampler.SubjectCount==1,"last receiver leaves actual residual activation18 and static subject");
 int inheritedCursor=sampler.SharedCursor;Check((await wire.Select(id)).Success,"actual reselect without45");var pending=Current(host);var reg=Registry(host);var identity=reg.InspectPlayerBacking(pending.Runtime);
 Check(!ReferenceEquals(old.PlayerLifetime,pending.PlayerLifetime)&&old.Retired,"replacement owns new canonical lifetime");
 Check(reg.IsLive(pending.Runtime)&&host.MobilePlayerLinkCount==1&&reg.ReadPlayer32(pending.Runtime,identity.PlayerAddress+0x2fc)==(uint)pending.Link,"prepared canonical root and lease remain published before Ready");
 Check(!(bool)Read(pending.Selection,"Ready")!&&sampler.LinkedReceiverCount==0&&sampler.SharedCursor==inheritedCursor,"pending selection neither receiver nor cursor reset");
 var before=reg.CaptureMetric(pending.Runtime);long saves=host.Store.State.MobileMetricRecords[id].Revision,beats=host.MobileAdmissionDiagnostics.Heartbeats;
 var d0=host.MobileBootstrapDiagnostics;
 for(int n=0;n<18;n++){clock.Advance(56);host.PollMobileBootstrapOnce();}
 var after=reg.CaptureMetric(pending.Runtime);var d1=host.MobileBootstrapDiagnostics;
 long beatDelta=host.MobileAdmissionDiagnostics.Heartbeats-beats,saveDelta=host.Store.State.MobileMetricRecords[id].Revision-saves;
 observations.Add(new{audience,baseline,beatDelta,saveDelta,rootRevisionBefore=before.RootRevision,rootRevisionAfter=after.RootRevision,activation=sampler.ActivationValue,subjects=sampler.SubjectCount,cursor=sampler.SharedCursor});
 Console.WriteLine($"RESIDUAL audience={audience} baseline={baseline} beats={beatDelta} saves={saveDelta} root={before.RootRevision}->{after.RootRevision} activation={sampler.ActivationValue}");
 Check(d1.Accepted-d0.Accepted==18&&sampler.ActivationValue==0,"eighteen real Breathe visits naturally drain residual activation");
 if(baseline)
 {
  Check(beatDelta==18&&saveDelta==18&&after.RootRevision>before.RootRevision,"BASELINE_PROVED:unready replacement advanced and saved18 times");
  Check(d1.NpcUpdates-d0.NpcUpdates==36&&sampler.SubjectCount==2,"baseline actually visited static and pending Player subjects");
  Check((await wire.Leave()).Success,"baseline pending leave");continue;
 }
 Check(beatDelta==0&&saveDelta==0&&after.RootRevision==before.RootRevision&&after.Resources==before.Resources,"pending Player has no heartbeat resource counter or save changes");
 Check(d1.NpcUpdates-d0.NpcUpdates==18&&sampler.SubjectCount==1&&!Subjects(host).Contains(Subject(pending)),"only existing static subject visited before Ready");
 int cursorBeforeReady=sampler.SharedCursor;await wire.Ready();
 Check(ReferenceEquals(pending,host.CaptureMobilePlayerSender(id))&&ReferenceEquals(identity.PlayerLifetime,reg.InspectPlayerBacking(pending.Runtime).PlayerLifetime),"Ready preserves prepared canonical root and exact sender lease");
 Check(sampler.SubjectCount==2&&Subjects(host).Contains(Subject(pending))&&sampler.LinkedReceiverCount==1&&sampler.ActivationValue==19&&sampler.SharedCursor==cursorBeforeReady,"Ready adds exact subject then receiver without cursor reset");
 int count42=wire.Observed.Count(p=>p.Opcode==42),count82=wire.Observed.Count(p=>p.Opcode==82);
 await wire.Connection.SendPacketAsync(new(45,[]));await wire.Connection.SendPacketAsync(new(45,[]));await wire.Call(Op.Ping,new EmptyRequest());
 Check(sampler.SubjectCount==2&&sampler.LinkedReceiverCount==1&&sampler.ActivationValue==19&&sampler.SharedCursor==cursorBeforeReady&&wire.Observed.Count(p=>p.Opcode==42)==count42&&wire.Observed.Count(p=>p.Opcode==82)==count82,"duplicate45 neither readmits resets cursor nor republishes");
 clock.Advance(56);host.PollMobileBootstrapOnce();Check(host.MobileAdmissionDiagnostics.Heartbeats==beats+1&&host.Store.State.MobileMetricRecords[id].Revision==saves+1,"actual Ready enables next actual visit and durable save");
 Check((await wire.Leave()).Success,"ready leave");Check((await wire.Select(id)).Success,"pending replacement1");var first=Current(host);Check((await wire.Select(id)).Success,"pending replacement2");var second=Current(host);
 Check(first.Retired&&!reg.IsLive(first.Runtime)&&!ReferenceEquals(first,second)&&sampler.SubjectCount==1&&sampler.LinkedReceiverCount==0,"pending selection replacement never deletes static member or adds subject");
 wire.Connection.Dispose();await Retired(wire,host,second);Check(sampler.SubjectCount==1&&sampler.LinkedReceiverCount==0&&host.MobilePlayerLinkCount==0,"pending disconnect retires only its root lease and absent membership");
 Group("actual residual activation and Ready admission "+audience);
}
if(baseline)
{
 File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="BASELINE_PROVED",checks=Count,observations},new JsonSerializerOptions{WriteIndented=true}));
 Console.WriteLine("BASELINE_PROVED:actual leave reselect without45 advances replacement");return;
}

// Fault-only boundary check: invoke the real45 handler under its real Host gate
// using an actual TCP-authenticated pending Peer. Unlike the socket cases below,
// this deliberately observes the handler's finally BEFORE Run's Unselect finally
// can provide its independent cleanup. It is not a substitute for TCP admission.
{
 var clock=new TestClock();await using var host=new BusinessServer(Options("immediate-rollback",MobileBootstrapAudience.GodotSingleHeroMetricAdmission),clock);using var wire=new Wire();
 await SelectNew(wire,host,"即时回滚");var lease=Current(host);var sampler=Sampler(host);bool caught=false;int calls=0;
 Hook(host,()=>
 {
  calls++;Hook(host,null);Check(Subjects(host).Contains(Subject(lease)),"immediate rollback check reached actual owned-add");
  Check(sampler.TryAttachReceiver(new(1,0xf0000002,-1,true)),"immediate check owns competing receiver");
 });
 lock(Gate(host))
 {
  try{typeof(BusinessServer).GetMethod("TryHandleMobileProfile",BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(host,[lease.Peer,new Jianxia2.Shared.Packet(45,[])]);}
  catch(TargetInvocationException error)when(error.InnerException is InvalidOperationException failure&&failure.Message=="mobile_receiver_attach_failed"){caught=true;}
  Check(caught&&calls==1,"actual handler preserves receiver conflict exception");
  Check(sampler.SubjectCount==1&&!Subjects(host).Contains(Subject(lease)),"immediate rollback before Run finally removes only newly added subject");
  Check(Registry(host).IsLive(lease.Runtime)&&!lease.Retired&&host.MobilePlayerLinkCount==1&&ReferenceEquals(Read(lease.Peer,"MobileWorld"),lease.Selection),"independent retirement has not masked the Ready rollback");
  Check(!(bool)Read(lease.Selection,"Ready")!&&(int)Read(lease.Selection,"ReceiverIndex")! ==0&&sampler.LinkedReceiverCount==1&&sampler.ActivationValue==19&&sampler.SharedCursor==0,"precommit failure preserves competing receiver and source cursor activation");
  Check(sampler.TryDetachReceiver(1)&&sampler.ActivationValue==18,"fault-only competitor cleanup follows ordinary detach");
 }
 Check((await wire.Leave()).Success&&lease.Retired&&host.MobilePlayerLinkCount==0,"actual network Leave completes independent retirement afterward");
 Group("exact Ready rollback observed before independent Run cleanup");
}

// TryAdd's capacity refusal must not make this invocation the owner of any
// preexisting subject. Synthetic subjects only fill the test-owned list; no tick
// is run with them and they are not represented as live configured NPCs.
{
 var clock=new TestClock();var host=new BusinessServer(Options("subject-capacity",MobileBootstrapAudience.GodotSingleHeroMetricAdmission),clock);using var wire=new Wire();
 await SelectNew(wire,host,"容量拒绝");var lease=Current(host);var sampler=Sampler(host);StableSourceSubject[] prior;
 lock(Gate(host))
 {
  bool filled=true;
  for(uint i=0;i<1799;i++)filled&=sampler.TryAddSubject(new(0xe0000000+i,0,()=>new(0,0,0,0,0,new(0,0,0,0,0))));
  Check(filled&&sampler.SubjectCount==1800,"test owns exact1800 capacity domain");
  prior=Subjects(host).ToArray();
 }
 int cursor=sampler.SharedCursor,activation=sampler.ActivationValue;
 await wire.Connection.SendPacketAsync(new(45,[]));await Retired(wire,host,lease);
 Check(Subjects(host).SequenceEqual(prior)&&!Subjects(host).Contains(Subject(lease)),"TryAdd refusal and pending retirement preserve every prior subject");
 Check(sampler.SharedCursor==cursor&&sampler.ActivationValue==activation&&sampler.LinkedReceiverCount==0&&host.MobilePlayerLinkCount==0,"capacity failure changes no cursor activation or receiver and retires lease");
 Check(!IsStopped(host),"subject refusal does not cancel global loop");
 try{await host.DisposeAsync();}
 catch(InvalidOperationException error)when(error.Message=="mobile_subject_admission_failed")
 {Check(true,"subject admission invariant failure remains observable at Host join");}
 Group("actual Ready subject capacity refusal preserves prior membership");
}

// Deterministic real Ready failure after this invocation has added its subject.
// The preexisting injected receiver is a test-owned competitor, not another Player admission.
foreach(string kind in new[]{"receiver-conflict","stop","hook-failure"})
{
 var clock=new TestClock();var host=new BusinessServer(Options(kind,MobileBootstrapAudience.GodotSingleHeroMetricAdmission),clock);using var wire=new Wire();
 await SelectNew(wire,host,"入场中断");var lease=Current(host);var sampler=Sampler(host);int hookCalls=0,hookCursor=-1,hookActivation=-1;Task? cancel=null;Exception? scenarioError=null;
 try
 {
 Hook(host,()=>
 {
  Check(Monitor.IsEntered(Gate(host))&&Subjects(host).Contains(Subject(lease))&&sampler.LinkedReceiverCount==0&&!(bool)Read(lease.Selection,"Ready")!,"actual45 hook is after subject before receiver commit");
  hookCalls++;Hook(host,null);hookCursor=sampler.SharedCursor;
  if(kind=="receiver-conflict")Check(sampler.TryAttachReceiver(new(1,0xf0000001,-1,true)),"test competitor inserted after receiver index chosen");
  hookActivation=sampler.ActivationValue;
  if(kind=="stop")
  {
   var stop=(CancellationTokenSource)Read(lease.Peer,"Stop")!;cancel=Task.Run(()=>stop.Cancel());
   Check(SpinWait.SpinUntil(()=>stop.IsCancellationRequested,TimeSpan.FromSeconds(2)),"Stop flag observed off-gate before server finally can retire");
   Check(!lease.Retired&&Registry(host).IsLive(lease.Runtime),"stopped pending identity still current inside gate");
  }
  if(kind=="hook-failure")throw new IOException("ready_test_source_failure");
 });
 await wire.Connection.SendPacketAsync(new(45,[]));await Retired(wire,host,lease);if(cancel is not null)await cancel.WaitAsync(TimeSpan.FromSeconds(2));
 Check(hookCalls==1&&sampler.SubjectCount==1&&!Subjects(host).Contains(Subject(lease))&&host.MobilePlayerLinkCount==0,"failed or stopped Ready rolls back only its added subject and ordinary retirement releases lease");
 Check(sampler.SharedCursor==hookCursor&&sampler.ActivationValue==hookActivation,"rollback does not reset source cursor or activation");
 Check(!(bool)Read(lease.Selection,"Ready")!&&(int)Read(lease.Selection,"ReceiverIndex")! ==0&&!wire.Observed.Any(p=>p.Opcode is 42 or 82),"failed Ready commits no receiver identity or actor output");
 if(kind=="receiver-conflict")
 {
  var retained=((IEnumerable<SourceReceiver>)Read(sampler,"_receivers")!).Single();Check(retained.SourceNpcId==0xf0000001&&sampler.LinkedReceiverCount==1,"rollback retains preexisting competing receiver");
  lock(Gate(host))Check(sampler.TryDetachReceiver(1)&&sampler.ActivationValue==18,"test cleanup uses ordinary source detach19to18");
 }
 else Check(sampler.LinkedReceiverCount==0,"failed Ready leaves no receiver");
 Check(!IsStopped(host),"ordinary peer termination does not cancel Host");
 }
 catch(Exception error){scenarioError=error;throw;}
 finally
 {
  try{if(cancel is not null)await cancel.WaitAsync(TimeSpan.FromSeconds(2));}
  catch(Exception error)when(scenarioError is not null){throw new AggregateException(scenarioError,error);}
  try{await host.DisposeAsync();}
  catch(InvalidOperationException error)when(kind=="receiver-conflict"&&error.Message=="mobile_receiver_attach_failed")
  {Check(true,"original unexpected attach failure remains observable at Host join");}
 }
 Group("actual Ready "+kind+" exact rollback");
}
File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks=Count,groups=Groups,observations,scope="NEW Metric subject admission at actual45; unchanged canonical preparation, source cursor/activation and existing packet profile"},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine($"RESULT {Count} assertions, {Groups.Count} groups, PASS");
