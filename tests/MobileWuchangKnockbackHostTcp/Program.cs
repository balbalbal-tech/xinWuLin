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
using Jianxia2.Server.GS.IdleContinuation;
using Jianxia2.Server.GS.HeartbeatMaintenance;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("source-root original-maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;uint character=0,targetUid=28732;
object? creationSummary=null,lastHealthSummary=null;
var creationExceptions=new System.Collections.Concurrent.ConcurrentQueue<string>();var knockbackExceptions=new System.Collections.Concurrent.ConcurrentQueue<string>();
AppDomain.CurrentDomain.FirstChanceException+=(_,e)=>{string m=e.Exception.Message;if((m.Contains("wuchang_knockback",StringComparison.Ordinal)||m.StartsWith("mobile_tumo_",StringComparison.Ordinal)||m.StartsWith("blade_root_",StringComparison.Ordinal))&&knockbackExceptions.Count<32)knockbackExceptions.Enqueue(e.Exception.GetType().Name+":"+m);};
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
var plannerHitA=new MobileWuchangKnockbackProposal.CommittedHit("cast",28,1,true,false,5,20);
var plannerHitB=new MobileWuchangKnockbackProposal.CommittedHit("cast",1910,2,true,false,5,15);
var plannerCast=new MobileWuchangKnockbackProposal.CommittedCast("cast",28,plannerHitA,plannerHitB);
var plannerPose=new MobileWuchangKnockbackProposal.TargetPose(8,28732,1,1,3,new(10,10),false);
Check(MobileWuchangKnockbackProposal.TryPlanFinal(plannerCast,plannerPose,new(9,10),_=>true,(_,_)=>true,out var plannerProposal)&&plannerProposal is not null,"final 28→1910 committed receipt plans NEW 0.5m move");
Check(!MobileWuchangKnockbackProposal.MatchesCurrent(plannerProposal!,plannerPose with{Revision=4},false)&&
      !MobileWuchangKnockbackProposal.MatchesCurrent(plannerProposal!,plannerPose with{Position=new(10.1,10)},false),"stale revision and moved pose reject the same durable operation");
Check(!MobileWuchangKnockbackProposal.TryPlanFinal(plannerCast,plannerPose,new(10,10),_=>true,(_,_)=>true,out _),"zero-vector caster pose cannot invent a push direction");
void Reject(Action action,string label){bool denied=false;try{action();}catch(Exception e)when(e is ArgumentException or InvalidDataException){denied=true;}Check(denied,label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true","--mobile-wuchang-knockback","true"];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("CLI");
Check(options.EnableBladeRootEndurance&&options.EnableWuchangKnockback&&!options.EnableBladeRootCombat&&options.EnableMultiCornerPath&&options.EnableBoundedPortalLifetimeTransfer&&!options.EnableCombatPractice&&!options.EnableSourceLoop,"isolated default-off capability with exact existing transport parents");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-combat-practice","true"]),"old six-skill profile cannot mix");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-blade-action-demo","true"]),"no-damage demo remains exclusive");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-blade-root-combat","true"]),"single target RootCombat remains exclusive");
var oldCli=cli.Where((v,i)=>v!="--mobile-wuchang-knockback"&&!(i>0&&cli[i-1]=="--mobile-wuchang-knockback")).Select(v=>v=="--mobile-blade-root-endurance"?"--mobile-blade-root-combat":v).ToArray();
var oldOptions=MobileBootstrapLaunch.Parse(oldCli)!;Check(oldOptions.EnableBladeRootCombat&&!oldOptions.EnableBladeRootEndurance,"old menu23 retains single-target capability");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-blade-root-field","true"]),"Field29 profile remains exclusive");
Check(MobileBladeRootEnduranceContract.IsTargetHealthValid(MobileBladeRootEnduranceContract.TargetHealth)&&
    MobileBladeRootEnduranceContract.TargetHealth==SourceTargetHealth.Policy&&MobileBladeRootEnduranceContract.TargetHealth.MaxHp==int.Parse(SourceTargetHealth.Descriptor.Value,System.Globalization.CultureInfo.InvariantCulture),
    "exact pinned GS source-health policy");
Check(BladeRootEnduranceDefinitions.Tumo.ConfigurationDigest!=BladeRootCombatDefinitions.Tumo.ConfigurationDigest&&BladeRootEnduranceDefinitions.Wubu.ConfigurationDigest!=BladeRootCombatDefinitions.Wubu.ConfigurationDigest,"source-health receives distinct definition digests");
var projection=options.Projection;MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootEndurance:true,wuchangKnockback:true);
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer NewHost()
{var value=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));value.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);return value;}
var host=NewHost();BladeRootWireProbe? wire=null;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootEndurance:true);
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
  long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(lastPump,now).TotalSeconds;lastPump=now;client.Pump();client.AdvanceRepeated(dt);client.OrdinaryScope?.AdvanceStopCorrections((float)dt);
  if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected||Environment.TickCount64>until)
   throw new Exception(label+":"+client.Phase+":"+client.Failure+":"+client.BladeRootEnduranceError+":"+host.MobileAdmissionDiagnostics+":"+host.MobileBootstrapDiagnostics);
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
 Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted&&client.BladeRootEnduranceState is {Saved:true,Status:not ("loading" or "save_pending")},"57 accepted/current saved non-loading2961");
}
void Refresh(){long before=client.BladeRootEnduranceState?.StateSequence??0;Check(client.RequestBladeRootEnduranceState(),"read-only2960");Until(()=>client.BladeRootEnduranceState?.StateSequence>before&&!client.BladeRootEndurancePending,"new2961");}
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
void CheckHealthPolicy()
{
 var view=client.BladeRootEnduranceState!;
 Check(view.TargetUid==28732&&MobileBladeEnduranceCampContract.IsTargetsShapeValid(view.Targets)&&view.Targets!.Any(t=>t.Uid==28732)&&MobileBladeRootEnduranceContract.IsTargetHealthValid(view.TargetHealth),"negotiated source-health camp roster includes pinned target");
 var actual=host.CaptureOrdinaryCreature(8,targetUid);
 Check(actual.Configuration.SpawnId==28732&&actual.Configuration.PrototypeId==1183&&actual.Configuration.ModelId==4058&&actual.ResourceState.MaxHp==MobileBladeRootEnduranceContract.TargetHealth.MaxHp&&host.InspectMobileCombatRespawnWait(targetUid).DelayFrames==540,"actual source identity and source-health/540 policy");
}
New_OrdinaryObject Target()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10))??throw new Exception("known Enemy absent");
void Equip(bool expected)
{
 var equipment=client.EquipmentState!;long seq=client.BladeRootEnduranceState!.StateSequence;int start=wire!.Observations.Count;
 var blade=equipment.Items.Single(x=>x.TypeId==MobileTumoWeaponCatalog.Type);
 Check(blade.Guid==MobileTumoWeaponCatalog.WireGuid(character)&&client.RequestEquipment(equipment,blade),"actual"+(expected?98:100));
 Until(()=>!equipment.Busy&&client.BladeRootEnduranceState is{Weapon:{} w}&&w.Approved==expected&&client.BladeRootEnduranceState.StateSequence>seq,"actual equipment and pushed qualification");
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
 wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"source-health root real TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.BladeRootEnduranceAccepted&&!auth.BladeRootFieldAccepted&&!auth.BladeRootCombatAccepted&&!auth.BladeActionDemoAccepted&&!auth.TumoDemoAccepted&&auth.MultiCornerPathAccepted&&!auth.CombatPracticeAccepted&&auth.RuntimeMode==MobileBladeRootEnduranceContract.RuntimeMode,"independent bilateral root capability/runtime");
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
 Check(client.EnteredMap!.InstanceGuid.MapId==25&&client.BladeRootEnduranceState is{Status:"wrong_map",Weapon:{Known:true,Approved:false}}&&client.EquipmentState is{TumoDomain:true,Items.Count:3} inventory&&inventory.Items.Select(x=>x.TypeId).Order().SequenceEqual(new[]{MobileTumoWeaponCatalog.Type,MobileLuohanWeaponCatalog.Type,MobileFuhuWeaponCatalog.Type}),"fresh25 source-root weapon set in bag and no cast");
 Equip(true);string blade=JsonSerializer.Serialize(MobileTumoEquipmentPolicy.Find(host.Store.State,character)!.Item,BusinessStore.Json);
 Check(!host.Store.MobileGrowthEnabled&&host.Store.State.MobileEquipmentPreviews.Count==0&&host.Store.State.Gameplay.Actors[character].Skills.Count==0&&host.Store.State.MobileMetricRecords[character].PracticeSkill is null,"one blade ledger and no old growth or six-skill grant");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} selected&&client.BladeRootEnduranceState is{TargetKnown:true}&&client.IsBladeRootEnduranceTarget(selected),"known original single Enemy28732");
 CheckHealthPolicy();
 var initial=host.CaptureOrdinaryCreature(8,targetUid);
 Check(initial.Live&&!initial.IsDead&&initial.ResourceState.Hp==MobileBladeRootEnduranceContract.TargetHealth.MaxHp&&Target().Snapshot().Body.Values64[3]==MobileBladeRootEnduranceContract.TargetHealth.MaxHp&&Target().Snapshot().Body.Values64[4]==MobileBladeRootEnduranceContract.TargetHealth.MaxHp,"actual fresh82 carries pinned source HP and maximum");
 var npc=host.CaptureOrdinaryCreature(8,targetUid);float combatApproachX=npc.Position.X-0.75f;WalkTo(combatApproachX,npc.Position.Z);Refresh();
 Check(MetricPoint.Distance(Actual().State.Position,new(npc.Position.X,npc.Position.Z))>0.1&&MetricPoint.Distance(Actual().State.Position,new(npc.Position.X,npc.Position.Z))<=1.2&&ActualIdle()&&client.CanCastBladeRootEndurance(Target(),1038),"nonzero west-side approach remains inside NEW1.2m range");
 Check(client.BladeRootEnduranceState is{ActionCatalogVersion:MobileBladeRootCombatContract.ActionCatalogVersion,SourceSkillId:0,DisplaySkillId:0,Level:0,ManaCost:0} actionCatalog&&MobileBladeRootEnduranceContract.IsCatalogShapeValid(actionCatalog.Definitions)&&actionCatalog.Definitions.SequenceEqual(BladeRootEnduranceDefinitions.For(actionCatalog.ActionCatalogVersion)),"exact current source-health skill catalog and definition receipts");
 int respawns=0,normalCount=0,nonlethalHits=0,completedKnockbacks=0;var nonlethalSkills=new HashSet<int>();
 StoredMobileTumoCast Normal(int display)
 {
  var definition=BladeRootEnduranceDefinitions.Find(display)!;Until(()=>client.CanCastBladeRootEndurance(Target(),display),"current selected root ready");
  object hitCreation=host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity;
  var hitTarget=Target();
  // Read-only fixture observer on the existing accepted player-visit hook.
  // Every entry is an actual NPC continuation result, never a planned heal.
  var sourceFrames=new SortedDictionary<long,OrdinaryNpcInspection>();
  void ObserveSourceHealth()
  {
   lock(Gate())
   {
    var current=host.InspectMobileCombatRespawnWait(targetUid);
    if(!ReferenceEquals(current.Creation,hitCreation))throw new InvalidOperationException("fixture_health_observer_creation_changed");
    if(!sourceFrames.ContainsKey(current.Runtime.LastFrame))
    {
     if(sourceFrames.Count>=1024)throw new InvalidOperationException("fixture_health_observer_bound");
     sourceFrames.Add(current.Runtime.LastFrame,current.Runtime);
    }
   }
  }
  lock(Gate())
  {
   if(host.BeforeMobileMetricHeartbeatForTest is not null)throw new InvalidOperationException("fixture_health_observer_already_owned");
   ObserveSourceHealth();host.BeforeMobileMetricHeartbeatForTest=id=>{if(id==character)ObserveSourceHealth();};
  }
  try
  {
  int begin=wire.Observations.Count;int ordinal=Ledger().Casts.Count+1;Check(client.TryCastBladeRootEndurance(Target(),display),"actual187 "+display);
  Until(()=>Ledger().Casts.Count==ordinal&&Ledger().Casts[^1].Status=="resolved"&&!client.BladeRootEndurancePending,"committed impact then normal197/fresh2961");
  var receipt=Ledger().Casts[^1];var primaryImpact=receipt.RootImpact??throw new Exception("missing actual primary impact");var impacts=MobileBladeRootCombatPolicy.Impacts(receipt).ToArray();if(impacts.Length==0)throw new Exception("missing actual impact plan");var primaryTrace=primaryImpact.Trace;var impact=impacts[^1];var trace=impact.Trace;
  var events=client.BladeRootEnduranceEvents.Where(e=>e.CastSerial==receipt.Serial).ToArray();
  Check(receipt.SourceSkillId==definition.SourceSkillId&&receipt.DisplaySkillId==display&&receipt.SkillLevel==1&&receipt.ManaCost==definition.ManaCost&&receipt.DefinitionId==definition.DefinitionId&&receipt.ConfigurationDigest==definition.ConfigurationDigest&&receipt.MpAfter==receipt.MpBefore-definition.ManaCost&&receipt.TargetUid==targetUid&&impact.TargetUid==targetUid&&receipt.TargetSessionEpoch==impact.TargetSessionEpoch&&receipt.TargetCreation==impact.TargetCreation&&MobileBladeRootEnduranceContract.IsTargetHealthValid(receipt.TargetHealth)&&impact.TargetHealth==receipt.TargetHealth&&impact.MaximumHp==MobileBladeRootEnduranceContract.TargetHealth.MaxHp,"durable exact definition/named MP/epoch/creation "+display);
  if(display is 11036 or 11037 or 11040 or 11041)
  {
   var attack=primaryTrace.PhysicalAttack??throw new Exception("missing actual physical double-RNG trace");
   Check(receipt.ManaCost==(display==11041?6:display==11040?3:display==11037?5:2)&&definition.ChannelMilliseconds==(display is 11040 or 11041?600:666)&&definition.CastMilliseconds==(display==11041?266:display==11040?433:333)&&definition.NormalStopMilliseconds==(display is 11036 or 11041?1000:1034)&&attack.Snapshot.WeaponGuid==receipt.WeaponGuid&&attack.Snapshot.WeaponSerial==receipt.WeaponSerial,"held source blade snapshot and exact MP2/MP5/MP3/MP6 NEW stage contract");
   if(primaryTrace.Outcome=="hit")Check(attack.SampledAttack is not null&&attack.SampledWeapon is not null&&attack.EvaluatedRawFactor==primaryTrace.RawFactor&&attack.MaximumOverrideDraw is not null&&attack.MidpointOverrideDraw is not null,"actual source physical Project/Sample plus both P0 probability draws");
   else Check(primaryTrace.Damage==0&&primaryTrace.HpAfter==primaryTrace.HpBefore,"natural physical root miss preserves HP");
   Console.WriteLine("PHYSICAL_ATTACK "+JsonSerializer.Serialize(new{display,attack.SampledAttack,attack.SampledWeapon,attack.EvaluatedRawFactor,attack.ExternalDrawCount,probabilityDraws=trace.DrawCount,physicalMinimum=attack.Snapshot.Physical.Minimum,physicalMaximum=attack.Snapshot.Physical.Maximum}));
  }
  var hurtEvents=events.Where(e=>e.Kind==MobileTumoDemoEventKind.Hurt).ToArray();
  Check(events.Select(e=>e.Kind).SequenceEqual(new[]{MobileTumoDemoEventKind.Chant,MobileTumoDemoEventKind.Channel,MobileTumoDemoEventKind.Cast}.Concat(Enumerable.Repeat(MobileTumoDemoEventKind.Hurt,impacts.Length)).Append(MobileTumoDemoEventKind.Stop))&&events.All(e=>e.SkillId==display&&e.DefinitionId==definition.DefinitionId)&&!events[^1].IsCanceled,"actual stages and committed impact event sequence "+display);
  Check(hurtEvents.Length==impacts.Length&&hurtEvents.Select((e,i)=>e.ImpactOrdinal==i+1&&e.AttackResult==(impacts[i].Trace.Outcome=="hit"?2:1)&&e.Damage==impacts[i].Trace.Damage&&e.FinalHp==impacts[i].Trace.HpAfter).All(x=>x),"client consumes each exact real176 including possible miss "+display);
  var hurtEvent=hurtEvents[^1];
  var packets=wire.Observations.Skip(begin).Where(p=>!p.Upload).ToArray();
  bool IsOwnerHurt(BladeRootWireProbe.Observation p)
  {if(p.Packet.Opcode!=176)return false;var h=MobileWorldCodec.DecodeUnitHurt(new(p.Packet.Opcode,p.Packet.Payload));return h.Target==ObjGuid.Create(targetUid,10)&&h.Attacker==client.HeroGuid&&h.SpellId==display;}
  var ownerFifo=packets.Where(p=>p.Packet.Opcode is 188 or 193 or 194 or 195 or 197||IsOwnerHurt(p)).Select(p=>p.Packet.Opcode).ToArray();
  Check(ownerFifo.SequenceEqual(new ushort[]{188,193,194,195}.Concat(Enumerable.Repeat((ushort)176,impacts.Length)).Append((ushort)197)),"original owner FIFO stages/all committed hurts/stop "+display+" actual="+string.Join(',',ownerFifo));
  if(display==11041)
  {
   var sent=wire.Observations.Skip(begin).Single(p=>p.Upload&&p.Packet.Opcode==187);
   var stopped=packets.Single(p=>p.Packet.Opcode==197);
   double observedMilliseconds=Stopwatch.GetElapsedTime(sent.Timestamp,stopped.Timestamp).TotalMilliseconds;
   Check(observedMilliseconds>=1000,"actual Wuchang request-to197 monotonic duration honors NEW1000 minimum");
   Console.WriteLine($"WUCHANG_STOP observedRequestTo197Ms={observedMilliseconds:R} serverScheduledMinimumMs={definition.NormalStopMilliseconds}; no client render-progress inference");
  }
  var witnesses=packets.Where(p=>p.Packet.Opcode==2961&&p.Packet.Json<MobileTumoDemoState>().RootImpact is not null).ToArray();
  int ci=Array.FindIndex(packets,p=>p.Packet.Opcode==195),si=Array.FindIndex(packets,p=>p.Packet.Opcode==197);
  Check(witnesses.Length==impacts.Length&&witnesses.Select((p,i)=>
  {
   var witness=p.Packet.Json<MobileTumoDemoState>().RootImpact!;int wi=Array.FindIndex(packets,x=>ReferenceEquals(x,p));int hi=Array.FindIndex(packets,wi+1,IsOwnerHurt);var expected=impacts[i].Trace;
   return wi>ci&&hi>wi&&si>hi&&witness.Ordinal==i+1&&witness.CastSerial==receipt.Serial&&witness.CastInstance==(((ulong)character<<32)|checked((uint)receipt.Sequence))&&witness.TargetUid==targetUid&&witness.TargetCreationGeneration==receipt.TargetCreation&&witness.Damage==expected.Damage&&witness.HpBefore==expected.HpBefore&&witness.HpAfter==expected.HpAfter&&MobileBladeRootEnduranceContract.IsWitnessShapeValid(witness)&&witness.TargetHealth==receipt.TargetHealth;
  }).All(x=>x),"each committed witness precedes its real176 "+display);
  var mana85=packets.Where(p=>p.Packet.Opcode==85&&new PacketReader(p.Packet.Payload).Guid()==client.HeroGuid)
   .Select(p=>AttributeCodec.Decode(new(p.Packet.Opcode,p.Packet.Payload),ObjectPropertyType.Hero))
   .SelectMany(u=>u.Values.Where(v=>v.Index==5).Select(v=>v.AsSigned64())).ToArray();
  (long Hp,long MaximumHp,bool Dead,bool SameCreation,bool ExactSource,long Frame,int Idle,long ExpectedHp) CurrentHealth()
  {
   lock(Gate())
   {
    ObserveSourceHealth();
    var current=host.CaptureOrdinaryCreature(8,targetUid);var runtime=host.InspectMobileCombatRespawnWait(targetUid).Runtime;
    bool same=ReferenceEquals(current.CreationIdentity,hitCreation);long expected=trace.HpAfter;
    bool exact=same;var writes=new List<object>();
    if(trace.HpAfter>0&&!current.IsDead)
    {
     // Frame numbers select effects AFTER the impact transaction. Completed
     // counts prove no accepted NPC visits were missed; frame deltas are not
     // treated as callback counts. Replay only captured, already-applied writes.
     exact&=sourceFrames.TryGetValue(impact.Frame,out var origin);
     long completed=origin?.Completed??-1;
     foreach(var frame in sourceFrames.Where(p=>p.Key>impact.Frame&&p.Key<=runtime.LastFrame))
     {
      var step=frame.Value;var result=step.LastResult;
      exact&=step.Completed==completed+1&&result is{FullHeartbeatCompleted:true}&&!step.IsDead;
      completed=step.Completed;
      if(result is null){exact=false;continue;}
      if(result.Idle is{} idle)
       foreach(var write in idle.Effects.OfType<IdleAttributeWrite>().Where(w=>w.Slot==IdleAttributeSlot.Hp))
       {
        exact&=idle.CanApply&&idle.Regenerated&&write.Before==expected;
        writes.Add(new{frame=frame.Key,stage="idle",write.PC,write.Before,write.After});expected=write.After;
       }
      if(result.Maintenance is{} maintenance)
       foreach(var write in maintenance.Effects.Where(w=>w.Target==MaintenanceTarget.Attribute&&w.Index==2))
       {
        exact&=write.Before==expected;
        if(write.Before!=write.After)writes.Add(new{frame=frame.Key,stage="maintenance",write.PC,write.Before,write.After});
        expected=write.After;
       }
      exact&=result.Snapshot.Root.Attributes[2]==expected;
     }
     exact&=completed==runtime.Completed&&current.ResourceState.Hp==expected&&current.ResourceState.MaxHp==MobileBladeRootEnduranceContract.TargetHealth.MaxHp;
    }
    else exact&=trace.HpAfter==0&&current.IsDead&&current.ResourceState.Hp==1;
    // Do not persist managed identities, account data, or full actor snapshots.
    lastHealthSummary=new{display,committedHp=trace.HpAfter,actualHp=current.ResourceState.Hp,current.IsDead,sameCreation=same,
     expectedFromCommittedWrites=expected,exactSource=exact,impact.Frame,currentFrame=runtime.LastFrame,runtime.Idle18C4,
     observedNpcVisits=sourceFrames.Count,hpWrites=writes.TakeLast(8).ToArray(),expectedMp=receipt.MpAfter,observedHeroMp85=mana85.TakeLast(4).ToArray()};
    return(current.ResourceState.Hp,current.ResourceState.MaxHp,current.IsDead,same,exact,runtime.LastFrame,runtime.Idle18C4,expected);
   }
  }
  var afterImpact=CurrentHealth();
  Console.WriteLine("POST_IMPACT_HEALTH "+JsonSerializer.Serialize(lastHealthSummary));
  Check(mana85.Contains(receipt.MpAfter),"actual committed MP85 before owner stages "+display);
  // Witness/176 above prove the exact committed impact. Independent source idle
  // HP writes may follow it before197. Lethal command8 retains its exact dead/HP1
  // rule; no numeric tolerance or fabricated regen is accepted here.
  Check(afterImpact.SameCreation&&afterImpact.ExactSource,"same creation health explained by captured source writes or dead HP1 "+display);
  if(trace.Damage>0&&trace.HpAfter>0)
  {
   Until(()=>
   {
    var current=CurrentHealth();
    if(!current.SameCreation||!current.ExactSource||current.Dead)throw new InvalidOperationException("fixture_current_health_source_mismatch");
    return client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} observed&&ReferenceEquals(observed,hitTarget)&&
     !observed.Snapshot().Body.Unit.IsDead&&observed.Snapshot().Body.Values64[3]==current.Hp&&observed.Snapshot().Body.Values64[4]==current.MaximumHp;
   },"independent85 matches current same-creation source HP");
   Console.WriteLine("CURRENT_HP85 "+JsonSerializer.Serialize(lastHealthSummary));
  Check(client.CurrentBladeRootEnduranceEvent(hurtEvent)&&hurtEvent.Damage>0&&hurtEvent.FinalHp>0&&!hitTarget.Snapshot().Body.Unit.IsDead,"real nonlethal hurt receipt remains current");
   nonlethalHits++;nonlethalSkills.Add(display);
  }
  Console.WriteLine($"ROOT display={display} outcome={trace.Outcome} damage={trace.Damage} hp={trace.HpBefore}->{trace.HpAfter} sourceFrame={impact.Frame} NEWtimingMs={receipt.EndedMs-receipt.AcceptedMs}");normalCount++;return receipt;
  }
  finally{lock(Gate())host.BeforeMobileMetricHeartbeatForTest=null;}
 }
 void EnsureAlive(StoredMobileTumoCast receipt)
 {
  var impact=MobileBladeRootCombatPolicy.Impacts(receipt)[^1];if(impact.Trace.HpAfter>0)return;
  var old=Target();var oldHurt=client.BladeRootEnduranceEvents.Last(e=>e.Kind==MobileTumoDemoEventKind.Hurt);var oldCreation=old.CreationIdentity;object serverCreation=host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity;int first=wire.Observations.Count;
  Until(()=>host.CaptureOrdinaryCreature(8,targetUid).IsDead&&old.Snapshot().Body.Unit.IsDead,"actual source171 after lethal176");
  var dead=host.InspectMobileCombatRespawnWait(targetUid);Check(dead.DelayFrames==540&&dead.Runtime.IsDead,"source-configured respawn delay540");
  long observedDeadFrame=dead.Runtime.LastFrame;
  Until(()=>!ReferenceEquals(host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity,serverCreation)&&client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} fresh&&!ReferenceEquals(fresh.CreationIdentity,oldCreation)&&client.BladeRootEnduranceState is{Available:true,TargetKnown:true}&&MobileBladeRootEnduranceContract.IsTargetHealthValid(client.BladeRootEnduranceState.TargetHealth),"actual source deadline then83/new82/current state",90);
  var freshServer=host.CaptureOrdinaryCreature(8,targetUid);var lifecycle=wire.Observations.Skip(first).Where(p=>!p.Upload&&p.Packet.Opcode is 82 or 83).Where(p=>new PacketReader(p.Packet.Payload).Guid()==ObjGuid.Create(targetUid,10)).Select(p=>p.Packet.Opcode).ToArray();
  Check(lifecycle.SequenceEqual(new ushort[]{83,82})&&freshServer.ResourceState.Hp==MobileBladeRootEnduranceContract.TargetHealth.MaxHp&&freshServer.ResourceState.MaxHp==MobileBladeRootEnduranceContract.TargetHealth.MaxHp&&!freshServer.IsDead&&Target().Snapshot().Body.Values64[3]==MobileBladeRootEnduranceContract.TargetHealth.MaxHp&&Target().Snapshot().Body.Values64[4]==MobileBladeRootEnduranceContract.TargetHealth.MaxHp,"new creation restores pinned source HP by actual83/82");
  Check(!client.CurrentBladeRootEnduranceEvent(oldHurt)&&client.BladeRootEnduranceState!.TargetCreationGeneration!=receipt.TargetCreation,"old committed hit receipt cannot authorize replacement");
  Console.WriteLine($"RESPAWN sourceDelay={dead.DelayFrames} observedDeadFrame={observedDeadFrame} freshFrame={host.InspectMobileCombatRespawnWait(targetUid).Runtime.LastFrame}; original source gate plus NEW replacement");respawns++;
 }
bool killed=false,sawNaturalDeath=false;int wuchangSurvivingHits=0,oldRootsAccepted=0;
// Keep the source-health profile at its pinned 144 HP. The verified six-root
// exercise therefore spans natural deaths and fresh source respawns instead
// of pretending all six roots fit one target life. Each nonlethal Wuchang
// result and old-root acceptance remains a real Host/TCP receipt; no HP/MP
// grants, seed overrides or assumed idle refills. Source28 UseAR0/TargetType1
// still differs from this NEW known-Enemy/95% policy.
int[] previousDisplays=[1038,11027,11036,11037,11040];
for(int attempt=0;attempt<40&&!killed&&respawns<8;attempt++)
 {
  int display=wuchangSurvivingHits<2?11041:oldRootsAccepted<previousDisplays.Length?previousDisplays[oldRootsAccepted]:1038;
  var beforeCastNpc=host.CaptureOrdinaryCreature(8,targetUid);if(MetricPoint.Distance(Actual().State.Position,new(beforeCastNpc.Position.X,beforeCastNpc.Position.Z))>0.9)WalkTo(beforeCastNpc.Position.X-0.75f,beforeCastNpc.Position.Z);
  var receipt=Normal(display);var trace=MobileBladeRootCombatPolicy.Impacts(receipt)[^1].Trace;
  if(display==11041&&receipt.WuchangKnockback is{} staged)
  {
   Until(()=>Ledger().Casts.Single(c=>c.Sequence==receipt.Sequence).WuchangKnockback?.Status is "completed" or "rejected" or "abandoned","durable Wuchang operation terminal");
   var operation=Ledger().Casts.Single(c=>c.Sequence==receipt.Sequence).WuchangKnockback!;
   if(operation.Status=="completed")
   {
    var moved=host.CaptureOrdinaryCreature(8,targetUid);
    Check(operation.TransitionCount==3,"durable Armed→Claimed→Queued→Completed exactly once");
    Check(operation.DestinationX is double dx&&operation.DestinationZ is double dz&&Math.Abs(moved.Position.X-dx)<1e-4&&Math.Abs(moved.Position.Z-dz)<1e-4,"actual Host/TCP target arrived at durable Completed destination");
    double proposalDx=staged.HitTargetX-staged.HitCasterX,proposalDz=staged.HitTargetZ-staged.HitCasterZ,proposalLength=Math.Sqrt(proposalDx*proposalDx+proposalDz*proposalDz);
    double idealX=staged.HitTargetX+proposalDx/proposalLength*MobileWuchangKnockbackProfileContract.DistanceMetres;
    double idealZ=staged.HitTargetZ+proposalDz/proposalLength*MobileWuchangKnockbackProfileContract.DistanceMetres;
    float wireX=(float)idealX,wireZ=(float)idealZ;
    double halfUlpX=Math.Max(Math.Abs(MathF.BitIncrement(wireX)-wireX),Math.Abs(wireX-MathF.BitDecrement(wireX)))/2d;
    double halfUlpZ=Math.Max(Math.Abs(MathF.BitIncrement(wireZ)-wireZ),Math.Abs(wireZ-MathF.BitDecrement(wireZ)))/2d;
    double actualDistance=MetricPoint.Distance(new(staged.HitTargetX,staged.HitTargetZ),new(operation.DestinationX!.Value,operation.DestinationZ!.Value));
    Check(operation.DestinationX==wireX&&operation.DestinationZ==wireZ&&Math.Abs(actualDistance-0.5)<=Math.Sqrt(halfUlpX*halfUlpX+halfUlpZ*halfUlpZ)+1e-9,"NEW 0.5m proposal persisted at exact float wire endpoint within quantization bound");completedKnockbacks++;
   }
   Console.WriteLine($"WUCHANG_KNOCKBACK status={operation.Status} reason={operation.Reason} transitions={operation.TransitionCount} targetRevision={operation.HitTargetRevision} queuedRevision={operation.QueuedRevision} hit=({operation.HitTargetX:R},{operation.HitTargetZ:R}) caster=({operation.HitCasterX:R},{operation.HitCasterZ:R}) child={receipt.FollowupImpact?.Trace.SourceSkillId}/{receipt.FollowupImpact?.Trace.Damage}/{receipt.FollowupImpact?.Trace.HpAfter}");
  }
  if(display==11041&&trace.Damage>0&&trace.HpAfter>0)wuchangSurvivingHits++;
  else if(display!=11041&&oldRootsAccepted<previousDisplays.Length)oldRootsAccepted++;
  if(trace.HpAfter==0)
  {
   sawNaturalDeath=true;
   EnsureAlive(receipt);
  }
  killed=sawNaturalDeath&&wuchangSurvivingHits>=2&&oldRootsAccepted==previousDisplays.Length;
 }
Check(killed&&wuchangSurvivingHits>=2&&completedKnockbacks>0&&oldRootsAccepted==previousDisplays.Length&&respawns is >0 and <=8,
 "two actual28 surviving receipts and one Completed NEW knockback, all five old-root accepts, natural death and bounded actual540 replacements");CheckHealthPolicy();
 checks+=WuchangRootReceiptChecks.Run(host.Store.State,character);
 string ledger=JsonSerializer.Serialize(Ledger(),BusinessStore.Json),rng=JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats![character],BusinessStore.Json);
 client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;host=NewHost();
 Check(JsonSerializer.Serialize(MobileTumoEquipmentPolicy.Find(host.Store.State,character)!.Item,BusinessStore.Json)==blade&&JsonSerializer.Serialize(Ledger(),BusinessStore.Json)==ledger&&JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats![character],BusinessStore.Json)==rng,"cold exact blade/impact/retirement/RNG history");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"cold actual TCP");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"cold auth");Enter(true);Refresh();
 Check(client.EnteredMap!.InstanceGuid.MapId==8&&client.BladeRootEnduranceState is{PendingCastSerial:0,RootImpact:null,Weapon:{Approved:true}}&&client.BladeRootEnduranceState.NextCastSequence==Ledger().Casts.Count+1&&!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 197 or 176)&&host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp==MobileBladeRootEnduranceContract.TargetHealth.MaxHp&&host.CaptureOrdinaryCreature(8,28732).ResourceState.MaxHp==MobileBladeRootEnduranceContract.TargetHealth.MaxHp&&MobileBladeRootEnduranceContract.IsTargetHealthValid(client.BladeRootEnduranceState.TargetHealth),"cold82/state never reapplies historical NPC damage");
 Console.WriteLine($"FINALPASS {checks} Wuchang28 explicit NEW profile and actual 0.5m queue movement single-executor TCP normals={normalCount} nonlethal={nonlethalHits} respawns={respawns}; real namedMP6/MP3/MP5/MP2/MP1, physical source sampling,176/171/540/83/82 and cold; no unverified Go/Hit/child chain or original GS phase clock claim");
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
   if(s.Code.Length!=0||s.PendingCastSerial!=0)evidence.Add(new{kind="received2961",s.Code,s.Status,s.StateSequence,s.Revision,s.NextCastSequence,s.PendingCastSerial,s.PendingCastInstance,rootImpact=s.RootImpact});
  }
 }
 var current=client.BladeRootEnduranceState;
 var currentSummary=current is null?null:new{current.Status,current.Code,current.StateSequence,current.PendingCastSerial,current.NextCastSequence,weapon=current.Weapon is{} w?new{w.Known,w.Approved,w.BagSlot}:null};
 var bounded=new{lastHealth=lastHealthSummary,creation=creationSummary,creationExceptions=creationExceptions.ToArray(),currentState=currentSummary,actualMap=client.EnteredMap?.InstanceGuid.MapId,equipment=client.EquipmentState is{} eq?new{eq.TumoDomain,eq.Active,eq.Busy,itemCount=eq.Items.Count}:null,events=evidence.TakeLast(32).ToArray(),wuchang=character==0?null:Ledger().Casts.LastOrDefault()?.WuchangKnockback,target=character==0?(object?)null:host.CaptureOrdinaryCreature(8,targetUid).Position,knockbackExceptions=knockbackExceptions.ToArray(),clientPending=client.BladeRootEndurancePending,clientEvents=client.BladeRootEnduranceEvents.Select(e=>new{e.Kind,e.CastSerial,e.CastInstance}).TakeLast(12).ToArray(),castCount=character==0?0:Ledger().Casts.Count};
 string json=JsonSerializer.Serialize(bounded,new JsonSerializerOptions{WriteIndented=true});
 if(Directory.Exists(output))File.WriteAllText(Path.Combine(output,"failure-public-diagnostic.json"),json);
 Console.WriteLine("PUBLIC_DIAGNOSTIC "+json);throw;
}
finally{client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{wire?.Dispose();}}
