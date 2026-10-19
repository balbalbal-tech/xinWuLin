using System.Diagnostics;
using System.Reflection;
using System.Net.Sockets;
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
int checks=0,audits=0;uint targetUid=28732;int active=0;var characters=new uint[2];
uint Character()=>characters[active];


void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool denied=false;try{action();}catch(Exception e)when(e is ArgumentException or InvalidDataException){denied=true;}Check(denied,label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("CLI");
Check(options.EnableBladeRootEndurance&&!options.EnableBladeRootCombat&&options.EnableMultiCornerPath&&options.EnableBoundedPortalLifetimeTransfer&&!options.EnableCombatPractice&&!options.EnableSourceLoop,"existing Root Endurance profile and unchanged catalog");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-combat-practice","true"]),"old six-skill profile cannot mix");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-blade-action-demo","true"]),"no-damage demo remains exclusive");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-blade-root-combat","true"]),"single target RootCombat remains exclusive");
var oldCli=cli.Select(v=>v=="--mobile-blade-root-endurance"?"--mobile-blade-root-combat":v).ToArray();
var oldOptions=MobileBootstrapLaunch.Parse(oldCli)!;Check(oldOptions.EnableBladeRootCombat&&!oldOptions.EnableBladeRootEndurance,"old menu23 retains single-target capability");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-blade-root-field","true"]),"Field29 profile remains exclusive");
Check(MobileBladeRootEnduranceContract.IsTargetHealthValid(MobileBladeRootEnduranceContract.TargetHealth)&&MobileBladeRootEnduranceContract.TargetHealth.MaxHp==1440,"exact NEW144x10 health policy");
Check(BladeRootEnduranceDefinitions.Tumo.ConfigurationDigest!=BladeRootCombatDefinitions.Tumo.ConfigurationDigest&&BladeRootEnduranceDefinitions.Wubu.ConfigurationDigest!=BladeRootCombatDefinitions.Wubu.ConfigurationDigest,"health1440 receives distinct definition digests");
var projection=options.Projection;MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootEndurance:true);
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer NewHost()
{var value=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));value.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);return value;}
var host=NewHost();var wires=new BladeRootWireProbe?[2];
var clients=Enumerable.Range(0,2).Select(_=>new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootEndurance:true)).ToArray();
MobileBootstrapClient Client()=>clients[active];BladeRootWireProbe Wire()=>wires[active]??throw new InvalidOperationException("wire");
long lastPump=Stopwatch.GetTimestamp();string[] usernames=Enumerable.Range(0,2).Select(_=>"chase"+Guid.NewGuid().ToString("N")[..12]).ToArray();string password=Guid.NewGuid().ToString("N");
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual()
{lock(Gate()){var owner=owners[Character()];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return(owner.Registry.CaptureMetric(owner.Handle).State,owner.Registry.InspectMetricQueue(owner.Handle),owner.Registry.IsMetricSpatialTransferReady(owner.Handle));}}
bool ActualIdle(){var a=Actual();return !a.State.Moving&&a.Queue.PendingCount==0&&a.Queue.RouteToken is null&&a.Ready;}
void Until(Func<bool> done,string label,int seconds=20)
{
 long until=Environment.TickCount64+seconds*1000;
 while(true)
 {
  long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(lastPump,now).TotalSeconds;lastPump=now;foreach(var c in clients)if(c.Phase is not(MobileBootstrapPhase.Disconnected or MobileBootstrapPhase.Failed)){c.Pump();c.AdvanceRepeated(dt);}
  if(clients.Any(c=>c.Phase==MobileBootstrapPhase.Failed)||Client().Phase==MobileBootstrapPhase.Disconnected||Environment.TickCount64>until)
   throw new Exception(label+":"+Client().Phase+":"+Client().Failure+":"+Client().BladeRootEnduranceError+":"+host.MobileAdmissionDiagnostics+":"+host.MobileBootstrapDiagnostics);
  if(done())return;Thread.Sleep(2);
 }
}
T Call<T>(ushort op,Versioned request)where T:Versioned
{string id=Client().SendControl(op,request);T? value=null;Until(()=>{while(Client().ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)value=(T)reply.Value;return value is not null;},"control"+op);return value!;}
void Enter(bool select,bool dead=false)
{
 if(select)Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=Character()}).Success,"actual role selection");
 Until(()=>Client().Phase==MobileBootstrapPhase.Loading,"44");Check(Client().CompleteMapLoad(Client().ScopeEpoch),"actual45");
 Until(()=>Client().Phase==MobileBootstrapPhase.InMap&&Client().RepeatedPath is not null&&Client().EquipmentState is not null,"82/56");
 Client().RepeatedPath!.SetNavigation(NavigationMesh.Load(Client().EnteredMap!.InstanceGuid.MapId==8?west:east));
 Until(()=>(dead?Client().HeroLife.State==MobileHeroLifeState.Dead:Client().RepeatedPath is{CanClick:true})&&Client().MovementWritesCompleted&&Client().BladeRootEnduranceState is {Saved:true,Status:not ("loading" or "save_pending")},"57 accepted/current saved non-loading2961");
}
void Refresh(){long before=Client().BladeRootEnduranceState?.StateSequence??0;Check(Client().RequestBladeRootEnduranceState(),"read-only2960");Until(()=>Client().BladeRootEnduranceState?.StateSequence>before&&!Client().BladeRootEndurancePending,"new2961");}
void WalkTo(float x,float z,bool portal=false)
{
 var path=Client().RepeatedPath!;uint map=Client().EnteredMap!.InstanceGuid.MapId;string navFile=map==8?west:east;
 var nav=NavigationMesh.Load(navFile);var metricNav=MetricNavigation.Load(navFile,MobileMapDefinition.Resolve(map,true));var before=Actual();
 var route=nav.FindPath(new(path.Motion.Position.X,0,path.Motion.Position.Z),new(x,0,z))??throw new Exception("whole route unavailable");
 Check(ActualIdle()&&metricNav.TryAcceptPath(before.State.Position,new(x,z),route.Select(p=>new MetricPoint(p.X,p.Z)).ToArray(),out _,out _),"whole47 actual-origin navigation");
 ulong walkToken=checked(before.Queue.LastToken+1);var old=owners[Character()];bool portalReady=false;
 if(portal)host.BeforeBoundedPortalCommitForTest=()=>portalReady=old.Registry.IsMetricSpatialTransferReady(old.Handle)&&old.Registry.InspectMetricQueue(old.Handle).PendingCount==0;
 Check(Client().RequestRepeatedPath(new(x,0,z)),"one actual47 whole path");
 if(portal){Until(()=>Client().Phase==MobileBootstrapPhase.Loading,"portal43/44",65);host.BeforeBoundedPortalCommitForTest=null;Check(portalReady,"real portal idle/FIFO gate");return;}
 Until(()=>Client().MovementWritesCompleted&&Actual().Queue.LastToken>=walkToken,"47 accepted",65);
 Until(()=>!path.Motion.Moving&&Client().MovementWritesCompleted&&Actual().Queue.LastToken>walkToken&&ActualIdle(),"actual49 stop token and completed current",65);
 Console.WriteLine($"ROUTE map={map} points={route.Count} actual={Actual().State.Position} local={path.Motion.Position} remaining={MetricPoint.Distance(Actual().State.Position,new(x,z)):R}");
}
StoredMobileTumoCasts Ledger(){lock(Gate())return host.Store.State.MobileTumoCasts![Character()];}
void CheckHealthPolicy()
{
 var view=Client().BladeRootEnduranceState!;
 Check(view.Targets is null&&view.TargetUid==28732&&MobileBladeRootEnduranceContract.IsTargetHealthValid(view.TargetHealth),"negotiated single target policy and no field directory");
 var actual=host.CaptureOrdinaryCreature(8,targetUid);
 Check(actual.Configuration.SpawnId==28732&&actual.Configuration.PrototypeId==1183&&actual.Configuration.ModelId==4058&&actual.ResourceState.MaxHp==1440&&host.InspectMobileCombatRespawnWait(targetUid).DelayFrames==540,"actual same source identity and fixed1440/540 policy");
}
New_OrdinaryObject Target()=>Client().OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10))??throw new Exception("known Enemy absent");
void Equip(uint type,bool expected)
{
 var equipment=Client().EquipmentState!;long seq=Client().BladeRootEnduranceState!.StateSequence;int start=Wire().Observations.Count;
 var item=equipment.Items.Single(i=>i.TypeId==type);
 Check((item.Storage==0)!=expected,"actual source item location before explicit swap "+type);
 Check(Client().RequestEquipment(equipment,item),"actual"+(expected?98:100)+" type="+type);
 Until(()=>!equipment.Busy&&Client().BladeRootEnduranceState is{Weapon:{} w} state&&w.Approved==expected&&(!expected||w.Type==type)&&state.StateSequence>seq,"actual equipment and pushed definition qualification");
 var packets=Wire().Observations.Skip(start).Where(p=>!p.Upload).ToArray();
 Check(packets.Where(p=>p.Packet.Opcode is 106 or 99 or 101 or 417).Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{106,expected?(ushort)99:(ushort)101,417})&&packets.SkipWhile(p=>p.Packet.Opcode!=417).Skip(1).Any(p=>p.Packet.Opcode==2961),"swap then ack then417 then fresh2961");
}
void SelectEquipment(uint type)
{
 var current=Client().EquipmentState!.Items.SingleOrDefault(i=>i.Storage==0);
 if(current is not null){if(current.TypeId==type)return;Equip(current.TypeId,false);}
 Equip(type,true);
}
string Json<T>(T value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
MobileTumoDemoState Current()=>Client().BladeRootEnduranceState??throw new InvalidOperationException("current state");
void MoveToTarget()
{
 Check(Client().EnteredMap!.InstanceGuid.MapId==8,"actual target map8");
 var npc=host.CaptureOrdinaryCreature(8,targetUid);
 if(MetricPoint.Distance(Actual().State.Position,new(npc.Position.X,npc.Position.Z))>0.8)WalkTo(npc.Position.X,npc.Position.Z);
 Until(()=>Client().OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} target&&Client().IsBladeRootEnduranceTarget(target),"current target82");Refresh();
}

void BothKnown()
{
 Until(()=>clients.All(c=>c.CanUseBladeRootEnemyCombat&&c.CanUseBladeRootEnemyChase&&c.HeroLifeEnabled)&&
  clients[0].RemotePlayerScope?.Registry.FindController(ObjGuid.Create(characters[1],11)) is not null&&
  clients[1].RemotePlayerScope?.Registry.FindController(ObjGuid.Create(characters[0],11)) is not null,"both current remote82 and independent Root enemy capability");
}
StoredMobileRootEnemyCombat? EnemyLedger(){lock(Gate())return host.Store.State.MobileMetricRecords[characters[0]].RootEnemyCombat;}
int auditedCounters=0,auditedRevives=0;
void AuditCommit()
{
 if(characters.Any(id=>id==0))return;
 var before=host.Store.State;
 var after=JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(save,"business-world.json")),BusinessStore.Json)!;
 uint id=characters[0],other=characters[1];var a=before.MobileMetricRecords[id];var b=after.MobileMetricRecords[id];
 bool counter=(b.RootEnemyCombat?.Counters.Count??0)==(a.RootEnemyCombat?.Counters.Count??0)+1;
 bool revive=(b.RootEnemyCombat?.Revives.Count??0)==(a.RootEnemyCombat?.Revives.Count??0)+1;
 if(!counter&&!revive)return;
 Check((b.Resources with{Hp=a.Resources.Hp})==a.Resources&&Json(before.MobileTumoWeapons![id])==Json(after.MobileTumoWeapons![id])&&
  Json(before.MobileBladeRootCombats![id])==Json(after.MobileBladeRootCombats![id])&&MobileTumoDemoPolicy.Gas(before,id)==MobileTumoDemoPolicy.Gas(after,id),
  "sameGate enemy transition preserves MP/third/equipment/Gas and both player RNG streams");
 Check(Json(before.MobileTumoCasts![other])==Json(after.MobileTumoCasts![other])&&Json(before.MobileMetricRecords[other])==Json(after.MobileMetricRecords[other])&&
  Json(before.MobileBladeRootCombats![other])==Json(after.MobileBladeRootCombats![other]),"sameGate observer domains unchanged");
 Check(before.MobileTumoCasts[id].Casts.Select(c=>c.CooldownReadyAtMs).SequenceEqual(after.MobileTumoCasts[id].Casts.Select(c=>c.CooldownReadyAtMs))&&
  after.AdventurePlayers[id].Hp==b.Resources.Hp&&b.Resources.MaxHp==105,"sameGate whole proposal preserves cooldown and synchronizes actual player HP105");
 if(counter)
 {
  var npc=Npc();var motion=npc.Creature.CaptureMotion();var queue=npc.Creature.InspectPracticeChaseQueue();
  Check(motion is not null&&!motion.State.Moving&&queue.PendingCount==0&&queue.RouteToken is null&&queue.CurrentToken is null,
   "sameGate original counter only after actual NPC FIFO idle Stop");
  audits++;
 }
 audits+=3;if(counter)auditedCounters++;else auditedRevives++;
}
StoredMobileTumoCast Trigger()
{
 active=0;Refresh();var definition=BladeRootEnduranceDefinitions.Luohan;
 var previous=Ledger().Casts.LastOrDefault();
 while(previous?.CooldownReadyAtMs is{} due&&Current().ServerTimeMs<due)
 {
  long wait=due-Current().ServerTimeMs,anchor=Stopwatch.GetTimestamp();
  Until(()=>Stopwatch.GetElapsedTime(anchor).TotalMilliseconds>=wait,"same server deadline wake",5);Refresh();
 }
 Until(()=>Client().CanCastBladeRootEndurance(Target(),definition.DisplaySkillId),"current true1005/source35 ready");
 int count=Ledger().Casts.Count;
 Check(Client().TryCastBladeRootEndurance(Target(),definition.DisplaySkillId),"one real owner187 trigger35");
 Until(()=>Ledger().Casts.Count==count+1&&Ledger().Casts[^1].Status=="resolved"&&!Client().BladeRootEndurancePending,"real35 original197");
 var cast=Ledger().Casts[^1];Check(cast.RootImpact is not null&&cast.GasCost==1&&cast.MpBefore==cast.MpAfter,"one actual35/Gas1/noMP naturally hit or miss");
 Console.WriteLine("TRIGGER "+Json(new{cast.Sequence,cast.RootImpact,cast.GasAfter}));return cast;
}
void CheckPublicCounters(BladeRootWireProbe.Observation[] own,BladeRootWireProbe.Observation[] other,StoredMobileRootEnemyCombat ledger)
{
 var ownerProofs=own.Where(p=>!p.Upload&&p.Packet.Opcode==2966).ToArray();var observerProofs=other.Where(p=>!p.Upload&&p.Packet.Opcode==2966).ToArray();
 Check(ownerProofs.Length==ledger.Counters.Count&&observerProofs.Length==ledger.Counters.Count,"one actual public2966 per committed counter on both TCP streams");
 for(int i=0;i<ledger.Counters.Count;i++)
 {
  var a=ownerProofs[i].Packet.Json<MobileBladeEnemyImpactWitness>();var b=observerProofs[i].Packet.Json<MobileBladeEnemyImpactWitness>();var c=ledger.Counters[i];
  Check(MobileBladeEnemyCombatContract.IsWitnessValid(a)&&MobileBladeEnemyCombatContract.IsWitnessValid(b)&&a.PublicationId==b.PublicationId&&
   a.CounterSequence==c.Sequence&&b.CounterSequence==c.Sequence&&a.OwnerExactHealth&&!b.OwnerExactHealth&&a.Damage==c.AppliedDamage&&b.Damage==c.AppliedDamage&&
   a.FinalHp==c.HpAfter&&a.MaximumHp==105&&b.MaximumHp==100&&b.FinalHp==Recovered_SourceHpPercent.Encode(c.HpAfter,105),"actual owner exactHP versus observer public percentage counter"+c.Sequence);
 }
 foreach(var stream in new[]{own,other})
 {
  var visible=stream.Where(p=>!p.Upload).ToArray();
  foreach(int index in Enumerable.Range(0,visible.Length).Where(i=>visible[i].Packet.Opcode==2966))
  {
   var proof=visible[index].Packet.Json<MobileBladeEnemyImpactWitness>();
   Check(index+2<visible.Length&&visible[index+1].Packet.Opcode==176&&visible[index+2].Packet.Opcode==85&&
    new PacketReader(visible[index+2].Packet.Payload).Guid()==ObjGuid.Create(characters[0],11),"actual ordered2966/176/85 batch");
   var hurt=MobileWorldCodec.DecodeUnitHurt(new(176,visible[index+1].Packet.Payload));
   Check(hurt.Attacker==ObjGuid.Create(28732,10)&&hurt.Target==ObjGuid.Create(characters[0],11)&&hurt.SpellId==0&&hurt.Damage==proof.Damage&&hurt.FinalHp==proof.FinalHp,"original176 exact public witness consumption");
  }

 }
}
MobileOrdinaryMapEntry Npc()
{
 var maps=(MobileOrdinaryMapEntries)typeof(BusinessServer).GetField("_mobileOrdinaryMaps",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
 return maps.Find(8,28732)??throw new InvalidOperationException("actual28732");
}
int NpcPaths(BladeRootWireProbe wire,ushort opcode)=>wire.Observations.Count(p=>!p.Upload&&p.Packet.Opcode==opcode&&new PacketReader(p.Packet.Payload).Guid()==ObjGuid.Create(28732,10));
void StartWalkAway(bool finish)
{
 var before=Actual();var path=Client().RepeatedPath!;var nav=NavigationMesh.Load(west);var metricNav=MetricNavigation.Load(west,MobileMapDefinition.Resolve(8,true));
 Check(ActualIdle(),"actual living player idle before chase stimulus47");
 var npc=host.CaptureOrdinaryCreature(8,28732);double angle=Math.Atan2(before.State.Position.Z-npc.Position.Z,before.State.Position.X-npc.Position.X);
 MetricPoint? chosen=null;var candidates=new List<object>();
 // Finite stimulus only: sample outside the existing3m attack radius within
 // the actual5.12m source region, rather than assuming a6m player-centred ring fits.
 foreach(double radius in new[]{3.5,4.0})
 {
  for(int i=0;i<16;i++)
  {
   double a=angle+i*Math.PI/8;var end=new MetricPoint((float)(npc.Position.X+radius*Math.Cos(a)),(float)(npc.Position.Z+radius*Math.Sin(a)));
   string code;var route=nav.FindPath(new(path.Motion.Position.X,0,path.Motion.Position.Z),new((float)end.X,0,(float)end.Z));
   if(route is null){candidates.Add(new{radius,i,end,code="navigation_path_unavailable"});continue;}
   if(!metricNav.TryAcceptPath(before.State.Position,end,route.Select(p=>new MetricPoint(p.X,p.Z)).ToArray(),out _,out code))
   {candidates.Add(new{radius,i,end,code});continue;}
   lock(Gate())
   {
    var point=Npc().Creature.InspectProjectedState().SourcePoint;
    var classified=point.Projection.Classify(point.Projection.World.Navigation,end);
    code=classified is null?"source_projection_rejected":!ReferenceEquals(classified.Location.Region,point.Location.Region)?"source_region_crossing":"ready";
   }
   candidates.Add(new{radius,i,end,code});if(code!="ready")continue;
   chosen=end;break;
  }
  if(chosen is not null)break;
 }
 Console.WriteLine("ESCAPE_CANDIDATES "+Json(new{origin=before.State.Position,npc=npc.Position,candidates}));
 Check(chosen is not null,"one real same-region player escape route exists");var target=chosen!.Value;ulong token=checked(before.Queue.LastToken+1);
 Check(Client().RequestRepeatedPath(new((float)target.X,0,(float)target.Z)),"one explicit original47 escape movement");
 Until(()=>Client().MovementWritesCompleted&&Actual().Queue.LastToken>=token,"real escape47 accepted",10);
 if(finish)Until(()=>!path.Motion.Moving&&Client().MovementWritesCompleted&&Actual().Queue.LastToken>token&&ActualIdle(),"real escape49 finished",15);
 Console.WriteLine("ESCAPE "+Json(new{target,finish,actual=Actual().State.Position}));
}
void RejectMixedCapabilityBeforeSecondSelection()
{
 using var raw=new TcpClient();raw.Connect("127.0.0.1",host.Port);using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(15));
 var stream=raw.GetStream();var received=new List<ushort>();
 T Raw<T>(ushort opcode,Versioned request,ushort response)where T:Versioned
 {
  string requestId=Guid.NewGuid().ToString("N");
  FrameCodec.WriteAsync(stream,opcode,WireJson.Encode((object)(request with{RequestId=requestId})),timeout.Token).GetAwaiter().GetResult();
  while(true)
  {
   var packet=FrameCodec.ReadAsync(stream,timeout.Token).GetAwaiter().GetResult()??throw new IOException("old_cap_tcp_closed");
   received.Add(packet.Opcode);
   if(packet.Opcode!=response)continue;
   T reply=packet.Json<T>();if(reply.RequestId==requestId)return reply;
  }
 }
 var old=Raw<AuthResult>(Op.AuthRegister,new AuthRequest{Username=usernames[1],Password=password,MultiCornerPath=true,
  BladeRootEndurance=true,BladeRootObserver=true,BladeRootObserverGloveGroup=true,BladeRootObserverComplete=true,BladeRootEnemyCombat=true,BladeRootEnemyChase=false},Op.AuthResult);
 Check(old.Success&&old.BladeRootEnduranceAccepted&&old.BladeRootObserverCompleteAccepted&&old.BladeRootEnemyCombatAccepted&&!old.BladeRootEnemyChaseAccepted,"actual old chase-cap negotiation retains complete Root observer");
 var made=Raw<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="追击观察者",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version},AdventureOp.CreateResult);
 Check(made.Accepted&&made.Saved,"actual second owner exists before old-cap selection attempt");characters[1]=made.CharacterId;
 var held=owners[characters[0]];string castBefore,rngBefore,equipmentBefore;
 lock(Gate()){castBefore=Json(host.Store.State.MobileTumoCasts![characters[0]]);rngBefore=Json(host.Store.State.MobileBladeRootCombats![characters[0]]);equipmentBefore=Json(host.Store.State.MobileTumoWeapons![characters[0]]);}
 int before=received.Count;
 var denied=Raw<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=characters[1]},Op.Result);
 Check(!denied.Success&&denied.RequestOpcode==Op.CharacterSelect&&denied.Error=="mobile_root_enemy_chase_capability_mismatch","actual mixed-cap selection rejected before runtime");
 lock(Gate())
 {
  var selected=(Dictionary<uint,long>)typeof(BusinessServer).GetField("_selected",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
  Check(!owners.ContainsKey(characters[1])&&!selected.ContainsKey(characters[1])&&owners[characters[0]]==held&&held.Registry.IsLive(held.Handle)&&
   castBefore==Json(host.Store.State.MobileTumoCasts![characters[0]])&&rngBefore==Json(host.Store.State.MobileBladeRootCombats![characters[0]])&&equipmentBefore==Json(host.Store.State.MobileTumoWeapons![characters[0]]),"rejected second selection preserves first runtime and owner ledgers");
 }
 Check(!received.Skip(before).Any(op=>op is 42 or 43 or 44 or 82),"mixed-cap refusal sends no map entry or actor82");
 Check(Raw<ActionResult>(Op.Logout,new EmptyRequest(),Op.Result).Success,"old-cap account explicitly logged out before new-cap login");
 Console.WriteLine("ACTUAL_MIXED_CAP_REJECTION "+Json(new{denied.RequestOpcode,denied.Success,denied.Error,CharacterId=characters[1],NoRuntime=true,NoActorPublication=true}));
}
try
{
 host.StartAsync().GetAwaiter().GetResult();
 for(active=0;active<2;active++)
 {
  if(active==1)RejectMixedCapabilityBeforeSecondSelection();
  wires[active]=new(host.Port);Check(Client().ConnectAsync("127.0.0.1",Wire().Port).GetAwaiter().GetResult(),"real TCP "+active);
  var auth=Call<AuthResult>(active==0?Op.AuthRegister:Op.AuthLogin,new AuthRequest{Username=usernames[active],Password=password});
  Check(auth.Success&&auth.BladeRootEnemyCombatAccepted&&auth.BladeRootEnemyChaseAccepted&&auth.BladeRootObserverAccepted&&auth.BladeRootEnduranceAccepted,"negotiated Root enemy combat independent capability "+active);
  if(active==0)
  {
   var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="追击目标",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
   Check(created.Accepted&&created.Saved,"real separate character created "+active);characters[active]=created.CharacterId;
  }
  Enter(true);
  Check(Current().ActionCatalogVersion==18&&Ledger().Version==50&&Current().Gas is{Current:10,Revision:1},"unchanged catalog18/world50 initialGas10 "+active);
  if(active==0)SelectEquipment(1005);
  var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);MoveToTarget();
 }
 active=0;BothKnown();CheckHealthPolicy();
 string observerCasts=Json(host.Store.State.MobileTumoCasts![characters[1]]),observerRng=Json(host.Store.State.MobileBladeRootCombats![characters[1]]);
 int ownerStart=wires[0]!.Observations.Count,observerStart=wires[1]!.Observations.Count;
 host.Store.AfterWholeTransitionReplace=AuditCommit;
 var cause=Trigger();if(cause.RootImpact!.Trace.Damage==0)cause=Trigger();
 Check(cause.RootImpact!.Trace.Damage>0,"at most two actual35 attempts produce first positive engagement cause");
 int initialPaths=NpcPaths(wires[0]!,215),initialStops=NpcPaths(wires[0]!,217);
 StartWalkAway(true);
 Until(()=>NpcPaths(wires[0]!,215)>initialPaths&&NpcPaths(wires[1]!,215)>0&&EnemyLedger()?.Counters.Any(c=>c.Chase is not null)==true,
  "real actual215 chase path then actual Stop and committed original701",20);
 var arrived=EnemyLedger()!;
 Check(NpcPaths(wires[0]!,217)>initialStops&&NpcPaths(wires[1]!,217)>0,"both actual TCP recipients see original217 stop");
 Check(arrived.Counters.All(c=>c.CauseSequence==cause.Sequence)&&arrived.Counters.Select(c=>c.Attempt).SequenceEqual(Enumerable.Range(1,arrived.Counters.Count))&&
  arrived.Counters[^1].ElapsedMilliseconds<=40000&&arrived.Counters.Zip(arrived.Counters.Skip(1)).All(p=>p.Second.ElapsedMilliseconds-p.First.ElapsedMilliseconds>=1000),
  "chase did not reset original40second32attempt1000ms engagement clock");
 Check(arrived.Counters.Where(c=>c.Chase is not null).All(c=>c.ProfileSha256==MobileNpc701RootSource.ChaseProfileSha256)&&
  arrived.Counters.Where(c=>c.Chase is null).All(c=>c.ProfileSha256==MobileNpc701RootSource.ProfileSha256),"old stationary and named chase evidence identities remain distinct");
 string playerRng=Json(host.Store.State.MobileBladeRootCombats![characters[0]]),castJson=Json(Ledger());
 var chaseProof=arrived.Counters.First(c=>c.Chase is not null).Chase!;
 Check(chaseProof.PlanCount>=1&&chaseProof.StopCommandSequence>0&&chaseProof.StopCoreFrame>=chaseProof.LastPlanCoreFrame,"actual route/stop/coreframe frozen before counter");
 int secondPaths=NpcPaths(wires[1]!,215);
 StartWalkAway(false);
 Until(()=>NpcPaths(wires[1]!,215)>secondPaths&&host.CaptureOrdinaryCreature(8,28732).Move.IsMoving,"second actual chase route moving before owner departure",15);
 int observerStopBefore=NpcPaths(wires[1]!,217);
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"explicit owner Leave while actual NPC route pending");
 Until(()=>NpcPaths(wires[1]!,217)>observerStopBefore,"observer original217 from actual FIFO stop on owner retirement",5);
 string enemyBeforeLeave;lock(Gate())enemyBeforeLeave=Json(EnemyLedger());
 lock(Gate())
 {
  var motion=Npc().Creature.CaptureMotion()!;var queue=Npc().Creature.InspectPracticeChaseQueue();
  Check(!motion.State.Moving&&queue.PendingCount==0&&queue.CurrentToken is null&&queue.RouteToken is null,"retirement stops same NPC creation and empties real FIFO");
 }
 long hold=Stopwatch.GetTimestamp();Until(()=>Stopwatch.GetElapsedTime(hold).TotalMilliseconds>=1200,"bounded hold after true retirement",5);
 Check(Json(EnemyLedger())==enemyBeforeLeave&&Json(host.Store.State.MobileBladeRootCombats![characters[0]])==playerRng&&Json(Ledger())==castJson,
  "movement and owner departure add zero damage/seed draws/cast cost/cooldown changes");
 var final=EnemyLedger()!;var ownerPackets=wires[0]!.Observations.Skip(ownerStart).ToArray();var observerPackets=wires[1]!.Observations.Skip(observerStart).ToArray();
 CheckPublicCounters(ownerPackets,observerPackets,final);
 foreach(var wire in wires)
 {
  bool moving=false;
  foreach(var packet in wire!.Observations.Skip(wire==wires[0]?ownerStart:observerStart).Where(p=>!p.Upload))
  {
   if(packet.Packet.Opcode is 215 or 217&&new PacketReader(packet.Packet.Payload).Guid()==ObjGuid.Create(28732,10))moving=packet.Packet.Opcode==215;
   if(packet.Packet.Opcode==2966)Check(!moving,"public counter never precedes actual217 after215");
  }
 }
 int pathsAfter=NpcPaths(wires[1]!,215);Enter(true);
 Until(()=>Client().CanUseBladeRootEnemyChase&&Client().OrdinaryScope?.Registry.FindController(ObjGuid.Create(28732,10)) is not null,"reentered current moving-cap NPC creation");
 hold=Stopwatch.GetTimestamp();Until(()=>Stopwatch.GetElapsedTime(hold).TotalMilliseconds>=1200,"bounded reentry without old cause replay",5);
 Check(NpcPaths(wires[1]!,215)==pathsAfter&&Json(EnemyLedger())==enemyBeforeLeave,"reentry does not replay old route or counter cause");
 Check(Json(host.Store.State.MobileTumoCasts![characters[1]])==observerCasts&&Json(host.Store.State.MobileBladeRootCombats![characters[1]])==observerRng,
  "observer receives public motion/result only and retains private casts/Gas/RNG");
 Check(Ledger().Casts.Count is >=1 and <=2&&Ledger().Casts.All(c=>c.SourceSkillId==35&&c.Status=="resolved")&&
  Ledger().Casts.Sum(c=>c.GasCost)==Ledger().Casts.Count&&Ledger().Casts.Sum(c=>c.MpBefore-c.MpAfter)==0,"bounded at most twoGas zeroMP; no extra root damage attempts");
 Check(auditedCounters==final.Counters.Count&&auditedRevives==0&&audits==4*auditedCounters,"every original enemy wholecommit has sameGate idle and private-domain checks");
 OnlineState receiptSnapshot;
 lock(Gate())receiptSnapshot=JsonSerializer.Deserialize<OnlineState>(Json(host.Store.State),BusinessStore.Json)??throw new InvalidDataException("receipt_snapshot_null");
 int privateChecks=RootEnemyReceiptChecks.RunChase(receiptSnapshot,characters[0]);Check(privateChecks==8,"eight immutable chase receipt and cold/identity groups");
 Console.WriteLine("ACTUAL_CHASE "+Json(new{owner=characters[0],cause.Sequence,ledger=final,pathsOwner=NpcPaths(wires[0]!,215),stopsOwner=NpcPaths(wires[0]!,217),pathsObserver=NpcPaths(wires[1]!,215),stopsObserver=NpcPaths(wires[1]!,217),auditedCounters,audits,privateChecks}));
 Console.WriteLine($"FINALPASS {checks} including {audits} sameGate checks plus {privateChecks} private groups; actual single28732 chase/FIFO-stop/counter/owner-Leave/reentry; no live death/540 or29NPC claim");
}
catch
{
 Console.WriteLine("CHASE_DIAGNOSTIC "+Json(new{active,ledger=characters[0]==0?null:EnemyLedger(),phases=clients.Select(c=>new{c.Phase,c.Failure,c.ScopeEpoch,map=c.EnteredMap?.InstanceGuid.MapId,c.HeroLife,Hp=c.Presentation.CurrentHp,state=c.BladeRootEnduranceState is{} s?new{s.Status,s.Code,s.NextCastSequence,s.PendingCastSerial,s.Gas}:null,enemyEvents=c.BladeEnemyCombatEvents.Count}).ToArray()}));throw;
}
finally
{
 host.Store.AfterWholeTransitionReplace=null;foreach(var c in clients)c.Disconnect();
 try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{foreach(var w in wires)w?.Dispose();foreach(var c in clients)c.Dispose();}
}
