using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Client.Networking;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("source-root original-maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;uint character=0,targetUid=28782;
object? creationSummary=null,lastHealthSummary=null;
var creationExceptions=new System.Collections.Concurrent.ConcurrentQueue<string>();
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool denied=false;try{action();}catch(Exception e)when(e is ArgumentException or InvalidDataException){denied=true;}Check(denied,label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-field","true"];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("CLI");
Check(options.EnableBladeRootField&&!options.EnableBladeRootCombat&&options.EnableMultiCornerPath&&options.EnableBoundedPortalLifetimeTransfer&&!options.EnableCombatPractice&&!options.EnableSourceLoop,"isolated default-off capability with exact existing transport parents");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-combat-practice","true"]),"old six-skill profile cannot mix");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-blade-action-demo","true"]),"no-damage demo remains exclusive");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-blade-root-combat","true"]),"single target RootCombat remains exclusive");
var oldCli=cli.Select(v=>v=="--mobile-blade-root-field"?"--mobile-blade-root-combat":v).ToArray();
var oldOptions=MobileBootstrapLaunch.Parse(oldCli)!;Check(oldOptions.EnableBladeRootCombat&&!oldOptions.EnableBladeRootField,"old menu23 retains single-target capability");
var catalog=MobileBladeRootFieldContract.TargetCatalog;
Check(catalog.Count==29&&catalog.Select(t=>t.SpawnId).Distinct().Count()==29&&catalog.All(t=>t.MapId==8&&t.PrototypeId==1183&&t.ModelId==4058)&&!MobileBladeRootFieldContract.IsTarget(28741)&&!MobileBladeRootFieldContract.IsTarget(45132),"exact existing29 source1183 targets, no missing28741 or guide");
var projection=options.Projection;MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootField:true);
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer NewHost()
{var value=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));value.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);return value;}
var host=NewHost();BladeRootWireProbe? wire=null;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootField:true);
long lastPump=Stopwatch.GetTimestamp();string username="blade"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual()
{lock(Gate()){var owner=owners[character];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return(owner.Registry.CaptureMetric(owner.Handle).State,owner.Registry.InspectMetricQueue(owner.Handle),owner.Registry.IsMetricSpatialTransferReady(owner.Handle));}}
bool ActualIdle(){var a=Actual();return !a.State.Moving&&a.Queue.PendingCount==0&&a.Queue.RouteToken is null&&a.Ready;}
void Until(Func<bool> done,string label,int seconds=20)
{
 long until=Environment.TickCount64+seconds*1000;
 while(true)
 {
  long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(lastPump,now).TotalSeconds;lastPump=now;client.Pump();client.AdvanceRepeated(dt);
  if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected||Environment.TickCount64>until)
   throw new Exception(label+":"+client.Phase+":"+client.Failure+":"+client.BladeRootFieldError+":"+host.MobileAdmissionDiagnostics+":"+host.MobileBootstrapDiagnostics);
  if(done())return;Thread.Sleep(2);
 }
}
T Call<T>(ushort op,Versioned request)where T:Versioned
{string id=client.SendControl(op,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)value=(T)reply.Value;return value is not null;},"control"+op);return value!;}
void Enter(bool select)
{
 if(select)Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual role selection");
 Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"actual45");
 Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null&&client.EquipmentState is not null,"82/56");
 client.RepeatedPath!.SetNavigation(NavigationMesh.Load(client.EnteredMap!.InstanceGuid.MapId==8?west:east));
 Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted&&client.BladeRootFieldState is {Saved:true,Status:not ("loading" or "save_pending")},"57 accepted/current saved non-loading2961");
}
void Refresh(){long before=client.BladeRootFieldState?.StateSequence??0;Check(client.RequestBladeRootFieldState(),"read-only2960");Until(()=>client.BladeRootFieldState?.StateSequence>before&&!client.BladeRootFieldPending,"new2961");}
void WalkTo(float x,float z,bool portal=false)
{
 var path=client.RepeatedPath!;uint map=client.EnteredMap!.InstanceGuid.MapId;string navFile=map==8?west:east;
 var nav=NavigationMesh.Load(navFile);var metricNav=MetricNavigation.Load(navFile,MobileMapDefinition.Resolve(map,true));var before=Actual();
 var route=nav.FindPath(new(path.Motion.Position.X,0,path.Motion.Position.Z),new(x,0,z))??throw new Exception("whole route unavailable");
 Check(ActualIdle()&&metricNav.TryAcceptPath(before.State.Position,new(x,z),route.Select(p=>new MetricPoint(p.X,p.Z)).ToArray(),out _,out _),"whole47 actual-origin navigation");
 ulong walkToken=checked(before.Queue.LastToken+1);var old=owners[character];bool portalReady=false;
 if(portal)host.BeforeBoundedPortalCommitForTest=()=>portalReady=old.Registry.IsMetricSpatialTransferReady(old.Handle)&&old.Registry.InspectMetricQueue(old.Handle).PendingCount==0;
 Check(client.RequestRepeatedPath(new(x,0,z)),"one actual47 whole path");
 if(portal){Until(()=>client.Phase==MobileBootstrapPhase.Loading,"portal43/44",65);host.BeforeBoundedPortalCommitForTest=null;Check(portalReady,"real portal idle/FIFO gate");return;}
 Until(()=>client.MovementWritesCompleted&&Actual().Queue.LastToken>=walkToken,"47 accepted",65);
 Until(()=>!path.Motion.Moving&&client.MovementWritesCompleted&&Actual().Queue.LastToken>walkToken&&ActualIdle(),"actual49 stop token and completed current",65);
 Console.WriteLine($"ROUTE map={map} points={route.Count} actual={Actual().State.Position} local={path.Motion.Position} remaining={MetricPoint.Distance(Actual().State.Position,new(x,z)):R}");
}
StoredMobileTumoCasts Ledger(){lock(Gate())return host.Store.State.MobileTumoCasts![character];}
void CheckDirectory()
{
 lock(Gate())
 {
  var view=client.BladeRootFieldState!;
  Check(view.TargetUid==0&&!view.TargetKnown&&view.TargetCreationGeneration==0&&MobileBladeRootFieldContract.IsTargetsShapeValid(view.Targets),"field state uses bounded directory only");
  var creations=(Dictionary<object,long>)typeof(BusinessServer).GetField("_mobilePracticeCreations",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
  Check(view.Targets!.All(t=>{var actual=host.CaptureOrdinaryCreature(8,t.Uid);return !actual.IsDead&&actual.ResourceState.Hp>0&&creations.TryGetValue(actual.CreationIdentity,out long generation)&&generation==t.CreationGeneration;}),"every current known row binds its exact actual source creation");
  Console.WriteLine("DIRECTORY known="+view.Targets!.Length+" configured="+MobileBladeRootFieldContract.TargetCatalog.Count);
 }
}
New_OrdinaryObject Target()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10))??throw new Exception("known Enemy absent");
void Equip(bool expected)
{
 var equipment=client.EquipmentState!;long seq=client.BladeRootFieldState!.StateSequence;int start=wire!.Observations.Count;
 Check(client.RequestEquipment(equipment,equipment.Items.Single()),"actual"+(expected?98:100));
 Until(()=>!equipment.Busy&&client.BladeRootFieldState is{Weapon:{} w}&&w.Approved==expected&&client.BladeRootFieldState.StateSequence>seq,"actual equipment and pushed qualification");
 var packets=wire.Observations.Skip(start).Where(p=>!p.Upload).ToArray();
 Check(packets.Where(p=>p.Packet.Opcode is 106 or 99 or 101 or 417).Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{106,expected?(ushort)99:(ushort)101,417})&&packets.SkipWhile(p=>p.Packet.Opcode!=417).Skip(1).Any(p=>p.Packet.Opcode==2961),"swap then ack then417 then fresh2961");
}
try
{
 host.StartAsync().GetAwaiter().GetResult();
 using(var demo=new GameConnection())
 {
  Check(demo.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old no-damage demo TCP");
  demo.SendAsync(Op.AuthRegister,new AuthRequest{RequestId="old-demo",Username=username,Password=password,BladeActionDemo=true,MultiCornerPath=true}).GetAwaiter().GetResult();AuthResult? denied=null;
  long end=Environment.TickCount64+10000;while(denied is null&&Environment.TickCount64<end){while(demo.Incoming.TryDequeue(out var p))if(p.Opcode==Op.AuthResult)denied=p.Json<AuthResult>();Thread.Sleep(2);}
  Check(denied is{Success:false,Error:"mobile_blade_action_capability_mismatch"}&&host.Store.State.Accounts.Count==0,"demo capability never registers in combat profile");
 }
 wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"Field29 root combat real TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.BladeRootFieldAccepted&&!auth.BladeRootCombatAccepted&&!auth.BladeActionDemoAccepted&&!auth.TumoDemoAccepted&&auth.MultiCornerPathAccepted&&!auth.CombatPracticeAccepted&&auth.RuntimeMode==MobileBladeRootFieldContract.RuntimeMode,"independent bilateral root capability/runtime");
 // Bounded test-only observation of the existing create transaction. The
 // handler neither changes exception handling nor retries the request. Accept
 // only symbolic business codes, never account/name/credentials or full stacks.
 EventHandler<System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs> observeCreate=(_,e)=>
 {
  string code=e.Exception.Message;
  if((e.Exception is InvalidDataException or InvalidOperationException) &&
     code.Length is >0 and <=128 && code.All(c=>c is >= 'a' and <= 'z' or >= '0' and <= '9' or '_') &&
     new[]{"adventure_","mobile_","blade_","metric_","online_","weapon_","inventory_"}.Any(prefix=>code.StartsWith(prefix,StringComparison.Ordinal)))
   lock(creationExceptions){if(creationExceptions.Count<4)creationExceptions.Enqueue(e.Exception.GetType().Name+":"+code);}
 };
 AdventureCreateResult created;
 AppDomain.CurrentDomain.FirstChanceException+=observeCreate;
 try{created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="刀主根测试",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});}
 finally{AppDomain.CurrentDomain.FirstChanceException-=observeCreate;}
 creationSummary=new{created.Accepted,created.Saved,created.Code};
 Console.WriteLine("CREATE_REPLY "+JsonSerializer.Serialize(new{reply=creationSummary,observedBusinessExceptions=creationExceptions.ToArray()}));
 Check(created.Accepted&&created.Saved,"fresh source character and one blade wholecommit");character=created.CharacterId;Enter(true);
 Check(client.EnteredMap!.InstanceGuid.MapId==25&&client.BladeRootFieldState is{Status:"wrong_map",Weapon:{Known:true,Approved:false}}&&client.EquipmentState is{TumoDomain:true,Items.Count:1},"fresh25 real single blade in bag and no cast");
 Equip(true);string blade=JsonSerializer.Serialize(MobileTumoEquipmentPolicy.Find(host.Store.State,character)!.Item,BusinessStore.Json);
 Check(!host.Store.MobileGrowthEnabled&&host.Store.State.MobileEquipmentPreviews.Count==0&&host.Store.State.Gameplay.Actors[character].Skills.Count==0&&host.Store.State.MobileMetricRecords[character].PracticeSkill is null,"one blade ledger and no old growth or six-skill grant");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} selected&&client.BladeRootFieldState?.Targets?.Any(t=>t.Uid==targetUid)==true&&client.IsBladeRootFieldTarget(selected),"known original Field29 Enemy");
 var allActual=MobileBladeRootFieldContract.TargetCatalog.Select(d=>host.CaptureOrdinaryCreature(8,d.SpawnId)).ToArray();
 Check(allActual.Length==29&&allActual.Select(a=>a.CreationIdentity).Distinct(ReferenceEqualityComparer.Instance).Count()==29&&allActual.All(a=>a.Live&&!a.IsDead&&a.ResourceState.Hp==144&&a.ResourceState.MaxHp==144),"all29 configured actual roots have distinct creations and original144");
 Check(MobileBladeRootFieldContract.TargetCatalog.All(d=>{var a=host.CaptureOrdinaryCreature(8,d.SpawnId);return a.Configuration.SpawnId==d.SpawnId&&a.Position.X==d.X&&a.Position.Z==d.Z&&host.InspectMobileCombatRespawnWait(d.SpawnId).DelayFrames==540;}),"all29 preserve actual configured positions and existing540 field");
 CheckDirectory();
 var npc=host.CaptureOrdinaryCreature(8,targetUid);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 Check(MetricPoint.Distance(Actual().State.Position,new(npc.Position.X,npc.Position.Z))<=1.2&&ActualIdle()&&client.CanCastBladeRootField(Target(),1038),"actual stop/idle and NEW1.2m range");
 Check(client.BladeRootFieldState is{ActionCatalogVersion:3,SourceSkillId:0,DisplaySkillId:0,Level:0,ManaCost:0} actionCatalog&&MobileBladeRootFieldContract.IsCatalogShapeValid(actionCatalog.Definitions),"exact two-definition root-only catalog3");
 int respawns=0,normalCount=0;
 StoredMobileTumoCast Normal(int display)
 {
  var definition=BladeRootCombatDefinitions.Find(display)!;Until(()=>client.CanCastBladeRootField(Target(),display),"current selected root ready");
  object hitCreation=host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity;
  int begin=wire.Observations.Count;int ordinal=Ledger().Casts.Count+1;Check(client.TryCastBladeRootField(Target(),display),"actual187 "+display);
  Until(()=>Ledger().Casts.Count==ordinal&&Ledger().Casts[^1].Status=="resolved"&&!client.BladeRootFieldPending,"committed impact then normal197/fresh2961");
  var receipt=Ledger().Casts[^1];var impact=receipt.RootImpact??throw new Exception("missing actual impact");var trace=impact.Trace;
  var events=client.BladeRootFieldEvents.Where(e=>e.CastSerial==receipt.Serial).ToArray();
  Check(receipt.SourceSkillId==definition.SourceSkillId&&receipt.DisplaySkillId==display&&receipt.SkillLevel==1&&receipt.ManaCost==1&&receipt.DefinitionId==definition.DefinitionId&&receipt.ConfigurationDigest==definition.ConfigurationDigest&&receipt.MpAfter==receipt.MpBefore-1&&receipt.TargetUid==targetUid&&impact.TargetUid==targetUid&&receipt.TargetSessionEpoch==impact.TargetSessionEpoch&&receipt.TargetCreation==impact.TargetCreation,"durable exact definition/MP1/epoch/creation "+display);
  Check(events.Select(e=>e.Kind).SequenceEqual(new[]{MobileTumoDemoEventKind.Chant,MobileTumoDemoEventKind.Channel,MobileTumoDemoEventKind.Cast,MobileTumoDemoEventKind.Hurt,MobileTumoDemoEventKind.Stop})&&events.All(e=>e.SkillId==display&&e.DefinitionId==definition.DefinitionId)&&!events[^1].IsCanceled,"actual stage and one impact event sequence "+display);
  var hurtEvent=events.Single(e=>e.Kind==MobileTumoDemoEventKind.Hurt);
  Check(hurtEvent.ImpactOrdinal==1&&hurtEvent.AttackResult==(trace.Outcome=="hit"?2:1)&&hurtEvent.Damage==trace.Damage&&hurtEvent.FinalHp==trace.HpAfter,"client consumes exact real176 including possible miss "+display);
  var packets=wire.Observations.Skip(begin).Where(p=>!p.Upload).ToArray();
  Check(packets.Where(p=>p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{188,193,194,195,176,197}),"original owner FIFO stages/hurt/stop "+display);
  var witnesses=packets.Where(p=>p.Packet.Opcode==2961&&p.Packet.Json<MobileTumoDemoState>().RootImpact is not null).ToArray();
  var witness=witnesses.Single().Packet.Json<MobileTumoDemoState>().RootImpact!;
  int wi=Array.FindIndex(packets,p=>ReferenceEquals(p,witnesses[0]));int ci=Array.FindIndex(packets,p=>p.Packet.Opcode==195),hi=Array.FindIndex(packets,p=>p.Packet.Opcode==176),si=Array.FindIndex(packets,p=>p.Packet.Opcode==197);
  Check(wi>ci&&hi>wi&&si>hi&&witness.CastSerial==receipt.Serial&&witness.CastInstance==(((ulong)character<<32)|checked((uint)receipt.Sequence))&&witness.TargetUid==targetUid&&witness.TargetCreationGeneration==receipt.TargetCreation&&witness.Damage==trace.Damage&&witness.HpAfter==trace.HpAfter,"one-shot committed witness between195 and176 "+display);
  var mana85=packets.Where(p=>p.Packet.Opcode==85&&new PacketReader(p.Packet.Payload).Guid()==client.HeroGuid)
   .Select(p=>AttributeCodec.Decode(new(p.Packet.Opcode,p.Packet.Payload),ObjectPropertyType.Hero))
   .SelectMany(u=>u.Values.Where(v=>v.Index==5).Select(v=>v.AsSigned64())).ToArray();
  var afterImpact=host.CaptureOrdinaryCreature(8,targetUid);bool sameCreation=ReferenceEquals(afterImpact.CreationIdentity,hitCreation);
  lastHealthSummary=new{display,committedHp=trace.HpAfter,actualHp=afterImpact.ResourceState.Hp,afterImpact.IsDead,sameCreation,expectedMp=receipt.MpAfter,observedHeroMp85=mana85.TakeLast(4).ToArray()};
  Console.WriteLine("POST_IMPACT_HEALTH "+JsonSerializer.Serialize(lastHealthSummary));
  Check(mana85.Contains(receipt.MpAfter),"actual committed MP85 before owner stages "+display);
  // The original command8 continuation at0x5b85c8 writes HP1 while retaining
  // dead. A later197 observation must not demand the earlier impact HP0 forever.
  // Require this exact old creation and either its pre-death HP or that exact
  // source dead/HP1 shape;171 and540/83/new82 are checked independently below.
  Check(sameCreation&&(!afterImpact.IsDead&&afterImpact.ResourceState.Hp==trace.HpAfter||
   trace.HpAfter==0&&afterImpact.IsDead&&afterImpact.ResourceState.Hp==1),"same creation impact health or source dead HP1 "+display);
  Console.WriteLine($"ROOT display={display} outcome={trace.Outcome} damage={trace.Damage} hp={trace.HpBefore}->{trace.HpAfter} sourceFrame={impact.Frame} NEWtimingMs={receipt.EndedMs-receipt.AcceptedMs}");normalCount++;return receipt;
 }
 void EnsureAlive(StoredMobileTumoCast receipt)
 {
  var impact=receipt.RootImpact!;if(impact.Trace.HpAfter>0)return;
  var old=Target();var oldHurt=client.BladeRootFieldEvents.Last(e=>e.Kind==MobileTumoDemoEventKind.Hurt);var oldCreation=old.CreationIdentity;object serverCreation=host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity;int first=wire.Observations.Count;
  Until(()=>host.CaptureOrdinaryCreature(8,targetUid).IsDead&&old.Snapshot().Body.Unit.IsDead,"actual source171 after lethal176");
  var dead=host.InspectMobileCombatRespawnWait(targetUid);Check(dead.DelayFrames==540&&dead.Runtime.IsDead,"source-configured respawn delay540");
  long observedDeadFrame=dead.Runtime.LastFrame;
  Until(()=>!ReferenceEquals(host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity,serverCreation)&&client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} fresh&&!ReferenceEquals(fresh.CreationIdentity,oldCreation)&&client.BladeRootFieldState is{Available:true,Targets:{} targets}&&targets.Any(t=>t.Uid==targetUid),"actual source deadline then83/new82/current state",40);
  var freshServer=host.CaptureOrdinaryCreature(8,targetUid);var lifecycle=wire.Observations.Skip(first).Where(p=>!p.Upload&&p.Packet.Opcode is 82 or 83).Where(p=>new PacketReader(p.Packet.Payload).Guid()==ObjGuid.Create(targetUid,10)).Select(p=>p.Packet.Opcode).ToArray();
  Check(lifecycle.SequenceEqual(new ushort[]{83,82})&&freshServer.ResourceState.Hp==144&&!freshServer.IsDead&&Target().Snapshot().Body.Values64[3]==144,"new creation restores144 by actual83/82");
  Check(!client.CurrentBladeRootFieldEvent(oldHurt)&&client.BladeRootFieldState!.Targets!.Single(t=>t.Uid==targetUid).CreationGeneration!=receipt.TargetCreation,"old committed hit receipt cannot authorize replacement");
  Console.WriteLine($"RESPAWN sourceDelay={dead.DelayFrames} observedDeadFrame={observedDeadFrame} freshFrame={host.InspectMobileCombatRespawnWait(targetUid).Runtime.LastFrame}; original source gate plus NEW replacement");respawns++;
 }
 foreach(var trial in new[]{(Uid:28782u,Display:1038),(Uid:28783u,Display:11027)})
 {
  targetUid=trial.Uid;
  Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} known&&client.IsBladeRootFieldTarget(known),"second exact known target");
  var position=host.CaptureOrdinaryCreature(8,targetUid).Position;
  if(MetricPoint.Distance(Actual().State.Position,new(position.X,position.Z))>0.7)WalkTo(position.X,position.Z);
  Refresh();CheckDirectory();bool killed=false;
  for(int attempt=0;attempt<3&&!killed;attempt++)
  {
   var receipt=Normal(trial.Display);killed=receipt.RootImpact!.Trace.HpAfter==0;
   if(killed)EnsureAlive(receipt);
  }
  Check(killed,"natural finite actual lethal and540 replacement for UID"+targetUid);
  CheckDirectory();
 }
 Check(respawns==2,"two different original UID actual deaths and replacements");
 checks+=BladeRootFieldReceiptChecks.Run(host.Store.State,character);
 string ledger=JsonSerializer.Serialize(Ledger(),BusinessStore.Json),rng=JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats![character],BusinessStore.Json);
 client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;host=NewHost();
 Check(JsonSerializer.Serialize(MobileTumoEquipmentPolicy.Find(host.Store.State,character)!.Item,BusinessStore.Json)==blade&&JsonSerializer.Serialize(Ledger(),BusinessStore.Json)==ledger&&JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats![character],BusinessStore.Json)==rng,"cold exact blade/impact/retirement/RNG history");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"cold actual TCP");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"cold auth");Enter(true);Refresh();
 Check(client.EnteredMap!.InstanceGuid.MapId==8&&client.BladeRootFieldState is{PendingCastSerial:0,RootImpact:null,Weapon:{Approved:true}}&&client.BladeRootFieldState.NextCastSequence==Ledger().Casts.Count+1&&!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 197 or 176)&&MobileBladeRootFieldContract.TargetCatalog.All(d=>host.CaptureOrdinaryCreature(8,d.SpawnId).ResourceState.Hp==144),"cold82/state never reapplies historical NPC damage");
 Console.WriteLine($"FINALPASS {checks} Field29 two-target TCP normals={normalCount} respawns={respawns}; real MP1/176/171/540/83/82 and cold; no child chain or original GS timing claim");
}
catch
{
 // Only bounded public cast/state facts. Never serialize authentication,
 // connection credentials or the opaque state MovementSession token.
 var evidence=new List<object>();
 foreach(var item in (wire?.Observations.ToArray()??[]))
 {
  var p=item.Packet;
  if(p.Opcode==187&&item.Upload)evidence.Add(new{kind="sent187",request=MobileWorldCodec.DecodeSpellCastRequest(new(p.Opcode,p.Payload))});
  else if(p.Opcode==188&&!item.Upload)evidence.Add(new{kind="received188",reply=MobileWorldCodec.DecodeSpellCastResponse(new(p.Opcode,p.Payload))});
  else if(p.Opcode is 193 or 194 or 195 or 197&&!item.Upload)evidence.Add(new{kind="receivedStage",opcode=p.Opcode});
  else if(p.Opcode==2961&&!item.Upload)
  {
   var s=p.Json<MobileTumoDemoState>();
   if(s.Code.Length!=0||s.PendingCastSerial!=0)evidence.Add(new{kind="received2961",s.Code,s.Status,s.StateSequence,s.Revision,s.NextCastSequence,s.PendingCastSerial,s.PendingCastInstance});
  }
 }
 var current=client.BladeRootFieldState;
 var currentSummary=current is null?null:new{current.Status,current.Code,current.StateSequence,current.PendingCastSerial,current.NextCastSequence,weapon=current.Weapon is{} w?new{w.Known,w.Approved,w.BagSlot}:null};
 var bounded=new{lastHealth=lastHealthSummary,creation=creationSummary,creationExceptions=creationExceptions.ToArray(),currentState=currentSummary,actualMap=client.EnteredMap?.InstanceGuid.MapId,equipment=client.EquipmentState is{} eq?new{eq.TumoDomain,eq.Active,eq.Busy,itemCount=eq.Items.Count}:null,events=evidence.TakeLast(32).ToArray(),clientPending=client.BladeRootFieldPending,clientEvents=client.BladeRootFieldEvents.Select(e=>new{e.Kind,e.CastSerial,e.CastInstance}).TakeLast(12).ToArray(),castCount=character==0?0:Ledger().Casts.Count};
 string json=JsonSerializer.Serialize(bounded,new JsonSerializerOptions{WriteIndented=true});
 if(Directory.Exists(output))File.WriteAllText(Path.Combine(output,"failure-public-diagnostic.json"),json);
 Console.WriteLine("PUBLIC_DIAGNOSTIC "+json);throw;
}
finally{client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{wire?.Dispose();}}

