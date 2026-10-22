using System.Reflection;
using Jianxia2.Server.GS.IdleContinuation;
using Jianxia2.Server.GS.HeartbeatMaintenance;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
if(args.Length!=5||!int.TryParse(args[3],out int multiplier)||multiplier is <1 or >3||args[4] is not("lifecycle-default" or "lifecycle-third"))throw new ArgumentException("source-root original-maps fresh-output multiplier1|2|3 lifecycle-default|lifecycle-third");
bool v2=true,lifecycle=true;int maximum=144*multiplier;
int respawnFrames=lifecycle&&args[4]=="lifecycle-third"?180:540;
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
Directory.CreateDirectory(output);
string configPath=Path.Combine(AppContext.BaseDirectory,"Adventure/Resources/ordinary-gs-health-domains-v2.json");
var deployment=JsonSerializer.Deserialize<System.Text.Json.Nodes.JsonObject>(File.ReadAllText(configPath))!;
deployment["current"]="ordinary-new-x"+multiplier;File.WriteAllText(configPath,deployment.ToJsonString());
string lifecyclePath=Path.Combine(AppContext.BaseDirectory,"Adventure/Resources/ordinary-gs-lifecycle-v1.json");
var lifecycleDeployment=JsonSerializer.Deserialize<System.Text.Json.Nodes.JsonObject>(File.ReadAllText(lifecyclePath))!;
lifecycleDeployment["enabled"]=lifecycle;lifecycleDeployment["current"]=(respawnFrames==180?"new-fast-third-x":"gs-default-x")+multiplier;File.WriteAllText(lifecyclePath,lifecycleDeployment.ToJsonString());
int checks=0;uint character=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
string business=Path.Combine(root,"server-business/ModernLua/data/npc-learning"),growth=Path.Combine(root,"server-business/ModernLua/data/mobile-growth/growth"),experience=Path.Combine(root,"server-business/ModernLua/data/mobile-growth/experience"),starter=Path.Combine(root,"server-business/Online/StarterStory/Resources");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-manual-level-up","true","--mobile-starter-261","true","--mobile-combat-practice","true","--mobile-combat-basic-attack","true","--mobile-gs-npc-health-v2",v2?"true":"false","--ordinary-growth-data",growth,"--ordinary-growth-experience-data",experience,"--starter-story-data",starter];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("actual launch parser");
MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience);
var clock=new TestClock();var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer NewHost(){var h=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,OrdinaryGrowthRoot:growth,OrdinaryGrowthExperienceRoot:experience,StarterStoryRoot:starter,MobileBootstrap:options),clock);h.BeforeMobilePlayerPublishForTest=(r,v)=>owners[uint.Parse(v.Input.CharacterId)]=(r,v);return h;}
var host=NewHost();
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatBasicAttack:true,enableGsNpcHealthV2:v2);
object Field(string name)=>typeof(BusinessServer).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(host)!;
object Gate()=>Field("_gate");
MobileOrdinaryMapEntry Entry(){lock(Gate())return((MobileOrdinaryMapEntries)Field("_mobileOrdinaryMaps")).Find(8,28732)!;}
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual(){lock(Gate()){var o=owners[character];return(o.Registry.CaptureMetric(o.Handle).State,o.Registry.InspectMetricQueue(o.Handle),o.Registry.IsMetricSpatialTransferReady(o.Handle));}}
bool Idle(){var x=Actual();return !x.State.Moving&&x.Queue.PendingCount==0&&x.Queue.RouteToken is null&&x.Ready;}
var observedDeaths=new Dictionary<object,(long Frame,int Deadline)>();
int preciseFrameSamples=0;
var impactReadbacks=new Dictionary<string,(long Frame,long Hp,bool Live,object Creation)>();
var observedHealthWrites=new List<(object Creation,long Frame,uint Pc,long Before,long After)>();
var sampledFrames=new Dictionary<object,long>();
void Step()
{
 // Advance the controlled clock and observe the just-completed source frame under
 // the same Host gate. Waiting until cast retirement is not an impact readback:
 // original idle regeneration can legitimately run between those two moments.
 lock(Gate())
 {
  var previous=((MobileOrdinaryMapEntries)Field("_mobileOrdinaryMaps")).Find(8,28732);
  var prior=previous?.Creature.InspectRuntime();
  clock.Advance(50);host.PollMobileBootstrapOnce();
  if(((MobileOrdinaryMapEntries)Field("_mobileOrdinaryMaps")).Find(8,28732) is {} current)
  {
   var d=current.Creature.InspectRuntime();
   if(prior is{Action:5 or 6}&&ReferenceEquals(previous!.CreationIdentity,current.CreationIdentity))
   {long delta=d.LastFrame-prior.LastFrame;if(delta is <0 or >1)throw new Exception("native death-phase frame increment must be0or1: "+delta);preciseFrameSamples++;}
   if(d.Action==6)observedDeaths.TryAdd(current.CreationIdentity,(d.LastFrame,d.Duration));
   if(!sampledFrames.TryGetValue(current.CreationIdentity,out long lastFrame)||lastFrame!=d.LastFrame)
   {
    if(lastFrame>0&&d.LastFrame-lastFrame!=1)throw new Exception("native health audit skipped a source frame");
    sampledFrames[current.CreationIdentity]=d.LastFrame;
    var healthWrites=new List<(uint Pc,long Before,long After)>();
    if(d.LastResult is {FullHeartbeatCompleted:true} heartbeat)
    {
     if(heartbeat.Idle is {} idle)foreach(var w in idle.Effects.OfType<IdleAttributeWrite>().Where(w=>w.Slot==IdleAttributeSlot.Hp&&w.Before!=w.After))healthWrites.Add((w.PC,w.Before,w.After));
     if(heartbeat.Maintenance is {} maintenance)foreach(var w in maintenance.Effects.Where(w=>w.Target==MaintenanceTarget.Attribute&&w.Index==2&&w.Before!=w.After))healthWrites.Add((w.PC,w.Before,w.After));
    }
    foreach(var w in healthWrites)
    {observedHealthWrites.Add((current.CreationIdentity,d.LastFrame,w.Pc,w.Before,w.After));Console.WriteLine("SAFE_NATIVE_HP_WRITE "+JsonSerializer.Serialize(new{Frame=d.LastFrame,PC=w.Pc,Before=w.Before,After=w.After}));}
   }
   if(character!=0&&host.Store.State.MobileMetricRecords.TryGetValue(character,out var metric)&&metric.BasicAttack?.Casts.LastOrDefault() is {Impact:{} impact} cast&&!impactReadbacks.ContainsKey(cast.OperationId))
   {
    var snap=current.Creature.Capture();
    if(d.LastFrame!=impact.Frame||snap.ResourceState.Hp!=(impact.Trace.Damage?.HpAfter??impact.TargetBefore.Hp)||!snap.Live)throw new Exception("exact impact-frame native readback mismatch");
    impactReadbacks.Add(cast.OperationId,(d.LastFrame,snap.ResourceState.Hp,snap.Live,current.CreationIdentity));
    Console.WriteLine("SAFE_IMPACT_FRAME "+JsonSerializer.Serialize(new{Frame=d.LastFrame,Before=impact.TargetBefore.Hp,Damage=impact.Trace.Damage?.Damage??0,After=snap.ResourceState.Hp}));
   }
  }
 }
 client.Pump();client.AdvanceRepeated(.050);
}
void Until(Func<bool> done,string label,int seconds=60)
{
 long deadline=Environment.TickCount64+seconds*1000;
 while(true){Step();
  if(client.Phase==MobileBootstrapPhase.Failed||Environment.TickCount64>deadline)throw new Exception(label+":"+client.Phase+":"+client.Failure+":"+client.CombatPractice.Error+":"+host.MobileAdmissionDiagnostics);
  if(done())return;Thread.Sleep(1);}
}
T Call<T>(ushort op,Versioned request)where T:Versioned{string id=client.SendControl(op,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Enter(){Until(()=>client.Phase==MobileBootstrapPhase.Loading,"map44");Check(client.CompleteMapLoad(client.ScopeEpoch),"real45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null,"real82/56");client.RepeatedPath!.SetNavigation(NavigationMesh.Load(client.EnteredMap!.InstanceGuid.MapId==8?west:east));Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted,"real57 ready");}
void Walk(float x,float z,bool portal=false)
{
 var path=client.RepeatedPath!;var before=Actual();ulong token=checked(before.Queue.LastToken+1);
 Check(client.RequestRepeatedPath(new(x,0,z)),"real47 route");
 if(portal){Until(()=>client.Phase==MobileBootstrapPhase.Loading,"portal43/44");return;}
 Until(()=>client.MovementWritesCompleted&&Actual().Queue.LastToken>=token,"route accepted");
 Until(()=>!path.Motion.Moving&&client.MovementWritesCompleted&&Actual().Queue.LastToken>token&&Idle(),"real49 idle");
}
void Story(Func<bool> request){Check(request(),"actual261 request");Until(()=>client.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,"story reply");Check(client.Starter261.Reply is{Accepted:true,Saved:true},"story saved");}
New_OrdinaryObject Target()=>client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(28732,10))??throw new Exception("target not known");
try
{
 host.StartAsync().GetAwaiter().GetResult();
 Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"real TCP");
 string username="health"+Guid.NewGuid().ToString("N")[..10],password=Guid.NewGuid().ToString("N");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.GsNpcHealthAcceptedVersion==(v2?2:0)&&(v2?auth.GsNpcHealthDomainV2?.MaxHp==maximum:auth.GsNpcHealthDomainV2 is null),"real health-v2 auth/domain");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="测试无赖",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"fresh real character");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual select");Enter();
 Walk(74.4160003662f,79.4822998047f);Story(client.TryRequestStarter261State);Story(client.TryOpenStarter261);Story(client.TryAcceptStarter261);Story(client.TryFinishStarter261);Story(client.TryCloseStarter261);
 Check(client.TryRequestManualLevelUp(),"real622");Until(()=>client.Presentation.CurrentLevel==2,"level2");Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"growth timer");
 var portal=MobileWalkPortal.ForMap(25);Walk((float)portal.X,(float)portal.Z,true);Enter();Check(client.EnteredMap!.InstanceGuid.MapId==8,"real map8");Walk(35.2f,53.2f);
 Check(client.TryRequestCombatPracticeState(),"actual combat state request");Until(()=>client.CombatPractice.State==MobileCombatPracticeLoadState.Ready,"combat ready");
 int observedExpiryDeadline=0;
 var entry=Entry();var retiredRuntime=typeof(New_CanonicalCreatureState).GetField("runtime",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(entry.Creature)!;var creation=entry.CreationIdentity;var oldClientTarget=Target();var domain=entry.Creature.GsHealthDomain;
 Check(entry.Creature.ReadPracticeRespawnDelay()==respawnFrames,"native GS/core-frame delay "+respawnFrames);
 Check(entry.Creature.GsLifecycleDomain==host.Store.State.NpcLifecycleDomain&&(!lifecycle||entry.Creature.GsLifecycleDomain is not null),"creation captures enrolled lifecycle identity");
 Check(entry.Creature.Capture().ResourceState.MaxHp==144*multiplier&&Target().Snapshot().Body.Values64[4]==144*multiplier,"actual native and decoded client max from config");
 int casts=0;
 while(!entry.Creature.Capture().IsDead)
 {
  Until(()=>client.CanCastCombatBasicAttack(Target())&&Idle(),"basic ready");int beforeCount=host.Store.State.MobileMetricRecords[character].BasicAttack?.Casts.Count??0;long hp=entry.Creature.Capture().ResourceState.Hp;
  Check(client.TryCastCombatBasicAttack(Target()),"real basic187");
  Until(()=>host.Store.State.MobileMetricRecords[character].BasicAttack is {} b&&b.Casts.Count==beforeCount+1&&b.Casts[^1].Status!="pending","real source impact/retirement");
  var stored=host.Store.State.MobileMetricRecords[character].BasicAttack!;var last=stored.Casts[^1];Check(last.Status=="resolved"&&last.Impact is not null,"actual source collision receipt");
  Check(stored.NpcHealthDomainV2==domain&&last.Target.MaxHp==maximum,"actual receipt domain and target max");
  Check(stored.NpcLifecycleDomain==entry.Creature.GsLifecycleDomain,"actual receipt captures same lifecycle identity");
  lock(Gate())
  {
   Check(impactReadbacks.TryGetValue(last.OperationId,out var atImpact)&&ReferenceEquals(atImpact.Creation,creation)&&atImpact.Live&&atImpact.Frame==last.Impact!.Frame&&atImpact.Hp==last.Impact.TargetBefore.Hp-(last.Impact.Trace.Damage?.Damage??0),"exact same-frame native source damage equation");
   long after=atImpact.Hp;var now=entry.Creature.InspectRuntime();var snap=entry.Creature.Capture();int writes=0;
   foreach(var w in observedHealthWrites.Where(w=>ReferenceEquals(w.Creation,creation)&&w.Frame>atImpact.Frame&&w.Frame<=now.LastFrame))
   {if(w.Before!=after)throw new Exception("native HP write chain does not continue exact impact HP");after=w.After;writes++;}
   Console.WriteLine("SAFE_RESOLVED_HP "+JsonSerializer.Serialize(new{RequestHp=hp,ImpactFrame=atImpact.Frame,ImpactHp=atImpact.Hp,ResolvedFrame=now.LastFrame,NativeHp=snap.ResourceState.Hp,AuditedWrites=writes,Expected=after,Dead=snap.IsDead}));
   Check(!snap.IsDead&&snap.ResourceState.Hp==after||atImpact.Hp==0&&snap.IsDead&&snap.ResourceState.Hp==1,"resolved HP equals exact audited source writes or original dead HP1 sentinel");
  }
  if(++casts>30)throw new Exception("unexpected nonlethal source loop");
 }
 Until(()=>Target().Snapshot().Body.Unit.IsDead,"actual client death171");
 Check(entry.Creature.Capture().IsDead&&entry.Creature.Capture().ResourceState.Hp==1&&Target().Snapshot().Body.Unit.IsDead,"actual native/client death");
 if(lifecycle)
 {
  Until(()=>entry.Creature.InspectRuntime().Action==6,"source action5 to6 captures expiry deadline");
  var death=entry.Creature.InspectRuntime();int deadline=death.Duration;observedExpiryDeadline=deadline;
  Check(observedDeaths.TryGetValue(creation,out var transition)&&deadline==transition.Frame+respawnFrames&&transition.Deadline==deadline,"source deadline equals observed action6 transition frame plus captured GS delay");
  while(entry.Creature.InspectRuntime().LastFrame<deadline)
  {
   Step();
   Check(ReferenceEquals(Entry().CreationIdentity,creation),"not replaced before or at exact native deadline");
  }
  Check(entry.Creature.InspectRuntime().LastFrame==deadline&&entry.Creature.InspectRuntime().Action==6,"strict expiry comparison still refuses at deadline");
 }
 Until(()=>!ReferenceEquals(Entry().CreationIdentity,creation)&&client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(28732,10)) is {} current&&!ReferenceEquals(current,oldClientTarget),"real native retire83/recreate82 after captured deadline");
 if(lifecycle)
 {
  // Read managed lastFrame only, never dereference the disposed native lease.
  long stoppedFrame=(long)typeof(NewOrdinaryNpcRuntime).GetField("lastFrame",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(retiredRuntime)!;
  Check(preciseFrameSamples>0,"actual native death-phase increments all observed as0or1");
  Check(stoppedFrame==observedExpiryDeadline+1,"native stopped on exact next frame after observed deadline equality");
 }
 Check(Entry().Creature.GsLifecycleDomain==host.Store.State.NpcLifecycleDomain&&Entry().Creature.ReadPracticeRespawnDelay()==respawnFrames,"replacement retains captured lifecycle rather than mutable current");
 Check(Entry().Creature.Capture().ResourceState.Hp==maximum&&Target().Snapshot().Body.Values64[3]==maximum&&Entry().Creature.GsHealthDomain==domain,"replacement full captured domain HP");
 // Establish nonlethal live damage before cold read. History is durable; world HP is not.
 do
 {
  Until(()=>client.CanCastCombatBasicAttack(Target())&&Idle(),"post-rebuild basic ready");
  int n=host.Store.State.MobileMetricRecords[character].BasicAttack!.Casts.Count;
  Check(client.TryCastCombatBasicAttack(Target()),"post-rebuild actual187");
  Until(()=>host.Store.State.MobileMetricRecords[character].BasicAttack is {} v&&v.Casts.Count==n+1&&v.Casts[^1].Status=="resolved","post-rebuild receipt");
 }while(Entry().Creature.Capture().ResourceState.Hp==maximum);
 Check(Entry().Creature.Capture().ResourceState.Hp is >0&&Entry().Creature.Capture().ResourceState.Hp<maximum,"nonlethal HP before cold start");
 string history=JsonSerializer.Serialize(host.Store.State.MobileMetricRecords[character].BasicAttack,BusinessStore.Json);
 client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();host=NewHost();
 Check(JsonSerializer.Serialize(host.Store.State.MobileMetricRecords[character].BasicAttack,BusinessStore.Json)==history,"actual cold exact receipt/domain/RNG read without reinterpretation");
 Check(Entry().Creature.Capture().ResourceState.Hp==maximum&&Entry().Creature.Capture().ResourceState.MaxHp==maximum,"cold new creation full configured HP not persisted remainder");
 Check(Entry().Creature.GsLifecycleDomain==host.Store.State.NpcLifecycleDomain&&Entry().Creature.ReadPracticeRespawnDelay()==respawnFrames,"cold fresh creation captures same enrolled lifecycle; prior corpse deadline not persisted");
 if(v2)
 {
 int otherMultiplier=multiplier==1?2:1;var other=domain! with{NewMultiplier=otherMultiplier,MaxHp=domain!.GsBaseHp*otherMultiplier};other=other with{DomainId=MobileNpcHealthDomainContract.Digest(other)};OrdinaryGsHealthDomains.Current.Require(other);
 host.Store.ConfigureMobileBasicAttack(true,other);
 var proposal=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.Serialize(host.Store.State,BusinessStore.Json),BusinessStore.Json)!;string proposalBefore=JsonSerializer.Serialize(proposal,BusinessStore.Json);
 var prior=proposal.MobileMetricRecords[character].BasicAttack!.Casts[^1];bool denied=false;
 try{host.Store.StageMobileBasicRoot(proposal,character,checked((int)proposal.MobileMetricRecords[character].CharacterGeneration),"cross_domain_rejected",clock.GetUtcNow().ToUnixTimeMilliseconds(),0,prior.Target,prior.Origin,1,1);}
 catch(InvalidOperationException e)when(e.Message=="basic_health_history_domain_mismatch_fresh_profile_required"){denied=true;}
 Check(denied&&JsonSerializer.Serialize(proposal,BusinessStore.Json)==proposalBefore,"retained archive cannot append in different current domain and proposal unchanged");host.Store.ConfigureMobileBasicAttack(true,domain);
 }
}
finally{client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Console.WriteLine("PASS actual ordinary basic health-v2 checks="+checks);
internal sealed class TestClock:TimeProvider
{
 long ticks;long utcMilliseconds=new DateTimeOffset(2026,10,15,23,58,0,TimeSpan.Zero).ToUnixTimeMilliseconds();
 public override long TimestampFrequency=>TimeSpan.TicksPerSecond;public override long GetTimestamp()=>Interlocked.Read(ref ticks);
 public override DateTimeOffset GetUtcNow()=>DateTimeOffset.FromUnixTimeMilliseconds(Interlocked.Read(ref utcMilliseconds));
 internal void Advance(long milliseconds){Interlocked.Add(ref ticks,checked(milliseconds*TimeSpan.TicksPerMillisecond));Interlocked.Add(ref utcMilliseconds,milliseconds);}
 public override ITimer CreateTimer(TimerCallback callback,object? state,TimeSpan dueTime,TimeSpan period)=>new InertTimer();
 sealed class InertTimer:ITimer{public bool Change(TimeSpan dueTime,TimeSpan period)=>true;public void Dispose(){}public ValueTask DisposeAsync()=>ValueTask.CompletedTask;}
}
