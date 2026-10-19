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
long lastPump=Stopwatch.GetTimestamp();string[] usernames=Enumerable.Range(0,2).Select(_=>"facing"+Guid.NewGuid().ToString("N")[..12]).ToArray();string password=Guid.NewGuid().ToString("N");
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

int auditedCounters=0;
Vector3f? capturedSource=null,capturedCoreDirection=null,capturedFeedback=null;
MetricPoint? capturedTarget=null;
Vector3f Direction(Vector3f source,MetricPoint target)
{
 double dx=target.X-source.X,dz=target.Z-source.Z,length=Math.Sqrt(dx*dx+dz*dz);
 if(length==0)throw new InvalidOperationException("test_defined_facing_required");
 return new((float)(dx/length),0,(float)(dz/length));
}
bool SameDirection(Vector3f a,Vector3f b)=>Math.Abs(a.X-b.X)<0.000001&&Math.Abs(a.Y-b.Y)<0.000001&&Math.Abs(a.Z-b.Z)<0.000001;
MobileOrdinaryMapEntry Npc()
{
 var maps=(MobileOrdinaryMapEntries)typeof(BusinessServer).GetField("_mobileOrdinaryMaps",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
 return maps.Find(8,28732)??throw new InvalidOperationException("actual28732");
}
void AuditCommit()
{
 if(characters.Any(id=>id==0))return;
 var before=host.Store.State;
 var after=JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(save,"business-world.json")),BusinessStore.Json)!;
 uint id=characters[0],other=characters[1];var a=before.MobileMetricRecords[id];var b=after.MobileMetricRecords[id];
 if((b.RootEnemyCombat?.Counters.Count??0)!=(a.RootEnemyCombat?.Counters.Count??0)+1)return;
 Check((b.Resources with{Hp=a.Resources.Hp})==a.Resources&&Json(before.MobileTumoWeapons![id])==Json(after.MobileTumoWeapons![id])&&
  Json(before.MobileBladeRootCombats![id])==Json(after.MobileBladeRootCombats![id])&&MobileTumoDemoPolicy.Gas(before,id)==MobileTumoDemoPolicy.Gas(after,id),
  "sameGate counter preserves MP third equipment Gas both player RNG streams");
 Check(Json(before.MobileTumoCasts![other])==Json(after.MobileTumoCasts![other])&&Json(before.MobileMetricRecords[other])==Json(after.MobileMetricRecords[other])&&
  Json(before.MobileBladeRootCombats![other])==Json(after.MobileBladeRootCombats![other]),"sameGate observer domains unchanged");
 Check(before.MobileTumoCasts[id].Casts.Select(c=>c.CooldownReadyAtMs).SequenceEqual(after.MobileTumoCasts[id].Casts.Select(c=>c.CooldownReadyAtMs))&&
  after.AdventurePlayers[id].Hp==b.Resources.Hp&&b.Resources.MaxHp==105,"sameGate original cooldown and authoritative HP105 unchanged contract");
 var npc=Npc().Creature.Capture();var queue=Npc().Creature.InspectPracticeChaseQueue();
 Check(!npc.Move.IsMoving&&queue.PendingCount==0&&queue.RouteToken is null&&queue.CurrentToken is null,"sameGate current NPC idle empty FIFO before committed counter feedback");
 capturedSource=npc.Position;capturedCoreDirection=npc.Direction;capturedTarget=owners[id].Registry.CaptureMetric(owners[id].Handle).State.Position;
 capturedFeedback=Direction(npc.Position,capturedTarget.Value);
 audits+=4;auditedCounters++;
}
void BehindTarget()
{
 var npc=host.CaptureOrdinaryCreature(8,28732);var before=Actual();var path=Client().RepeatedPath!;
 var nav=NavigationMesh.Load(west);var metricNav=MetricNavigation.Load(west,MobileMapDefinition.Resolve(8,true));
 MetricPoint? chosen=null;var candidates=new List<object>();double angle=Math.Atan2(-npc.Direction.Z,-npc.Direction.X);
 foreach(double radius in new[]{0.55,0.4,0.7})
 {
  for(int i=0;i<9;i++)
  {
   int offset=i==0?0:(i+1)/2*(i%2==1?1:-1);double theta=angle+offset*Math.PI/16;
   var end=new MetricPoint((float)(npc.Position.X+radius*Math.Cos(theta)),(float)(npc.Position.Z+radius*Math.Sin(theta)));
   var toward=Direction(npc.Position,end);if(toward.X*npc.Direction.X+toward.Z*npc.Direction.Z> -0.5)continue;
   var route=nav.FindPath(new(path.Motion.Position.X,0,path.Motion.Position.Z),new((float)end.X,0,(float)end.Z));string code;
   if(route is null){candidates.Add(new{end,code="navigation_path_unavailable"});continue;}
   if(!metricNav.TryAcceptPath(before.State.Position,end,route.Select(p=>new MetricPoint(p.X,p.Z)).ToArray(),out _,out code))
   {candidates.Add(new{end,code});continue;}
   lock(Gate())
   {
    var point=Npc().Creature.InspectProjectedState().SourcePoint;var classified=point.Projection.Classify(point.Projection.World.Navigation,end);
    code=classified is null?"source_projection_rejected":!ReferenceEquals(classified.Location.Region,point.Location.Region)?"source_region_crossing":"ready";
   }
   candidates.Add(new{end,code});if(code!="ready")continue;chosen=end;break;
  }
  if(chosen is not null)break;
 }
 Console.WriteLine("BEHIND_CANDIDATES "+Json(new{npc.Position,npc.Direction,origin=before.State.Position,candidates}));
 Check(chosen is not null,"finite normalized same-region behind-target route exists");
 WalkTo((float)chosen!.Value.X,(float)chosen.Value.Z);
 var actual=Actual().State.Position;var actualDirection=Direction(npc.Position,actual);
 Check(MetricPoint.Distance(actual,new(npc.Position.X,npc.Position.Z))<1.2&&actualDirection.X*npc.Direction.X+actualDirection.Z*npc.Direction.Z< -0.5,
  "actual47 arrives behind original NPC heading inside current source35 range");
 Console.WriteLine("ACTUAL_BEHIND "+Json(new{actual,npc.Position,npc.Direction,actualDirection}));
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
 Until(()=>Client().CanCastBladeRootEndurance(Target(),definition.DisplaySkillId),"current true1005 source35 ready");
 int count=Ledger().Casts.Count;
 Check(Client().TryCastBladeRootEndurance(Target(),definition.DisplaySkillId),"one real owner187 trigger35");
 Until(()=>Ledger().Casts.Count==count+1&&Ledger().Casts[^1].Status=="resolved"&&!Client().BladeRootEndurancePending,"real35 original197");
 var cast=Ledger().Casts[^1];Check(cast.RootImpact is not null&&cast.GasCost==1&&cast.MpBefore==cast.MpAfter,"one actual35 Gas1 noMP naturally hit or miss");
 Console.WriteLine("TRIGGER "+Json(new{cast.Sequence,cast.RootImpact,cast.GasAfter}));return cast;
}
void CheckBatch(int index,int start,MobileRootEnemyCounterReceipt counter)
{
 var stream=wires[index]!.Observations.Skip(start).Where(p=>!p.Upload).ToArray();
 int at=Array.FindIndex(stream,p=>p.Packet.Opcode==2966);
 Check(at>0&&at+2<stream.Length&&stream[at-1].Packet.Opcode==63&&stream[at+1].Packet.Opcode==176&&stream[at+2].Packet.Opcode==85,
  "actual ordered63 2966 176 85 same visible batch recipient"+index);
 var face=MobileWorldCodec.DecodeObjectFace(new(63,stream[at-1].Packet.Payload));var witness=stream[at].Packet.Json<MobileBladeEnemyImpactWitness>();
 var hurt=MobileWorldCodec.DecodeUnitHurt(new(176,stream[at+1].Packet.Payload));
 Check(face.Guid==ObjGuid.Create(28732,10)&&capturedFeedback is{} expected&&SameDirection(face.Direction,expected),"actual63 equals sameGate current two-point direction recipient"+index);
 Check(MobileBladeEnemyCombatContract.IsWitnessValid(witness)&&witness.CounterSequence==counter.Sequence&&witness.TargetCharacterId==characters[0]&&
  witness.Damage==counter.AppliedDamage&&hurt.Attacker==face.Guid&&hurt.Target==ObjGuid.Create(characters[0],11)&&hurt.Damage==witness.Damage&&hurt.FinalHp==witness.FinalHp,
  "actual committed original176 witness identities and damage recipient"+index);
 Check(index==0?witness.OwnerExactHealth&&witness.MaximumHp==105&&witness.FinalHp==counter.HpAfter:
  !witness.OwnerExactHealth&&witness.MaximumHp==100&&witness.FinalHp==Recovered_SourceHpPercent.Encode(counter.HpAfter,105),"owner exactHP observer percentage unchanged recipient"+index);
 var entry=clients[index].OrdinaryScope!.Registry.FindController(face.Guid)!;
 float expectedDegrees=MathF.Atan2(face.Direction.X,face.Direction.Z)*180/MathF.PI;
 Check(entry.PathHeadingDegrees is{} angle&&Math.Abs(angle-expectedDegrees)<0.001,"actual63 persistent registry facing recipient"+index);
 Console.WriteLine("ACTUAL_FACING "+Json(new{recipient=index,face,angle=entry.PathHeadingDegrees,witness.CounterSequence,witness.PublicationId}));
}
try
{
 // Private vector admission checks call exactly the new Host feedback helper,
 // not native701 turning or an invented client timer.
 var faceHelper=typeof(BusinessServer).GetMethod("RootEnemyFeedbackDirection",BindingFlags.Static|BindingFlags.NonPublic)!;
 Check(faceHelper.Invoke(null,[new Vector3f(1,0,2),new MetricPoint(1,2)]) is null,"private zero-vector emits no face packet and cannot reset heading to zero");
 Check(faceHelper.Invoke(null,[new Vector3f(0,0,0),new MetricPoint(0.000001,0)]) is null,"private NEW tiny-vector policy retains prior heading");
 var cardinal=(Vector3f)faceHelper.Invoke(null,[new Vector3f(1,0,2),new MetricPoint(0,2)])!;
 var roundTrip=MobileWorldCodec.DecodeObjectFace(MobileWorldCodec.EncodeObjectFace(new(ObjGuid.Create(28732,10),cardinal)));
 Check(cardinal==new Vector3f(-1,0,0)&&roundTrip.Direction==cardinal,"private original63 GUID and float XYZ schema no native64 quantization invented");
 host.StartAsync().GetAwaiter().GetResult();
 for(active=0;active<2;active++)
 {
  wires[active]=new(host.Port);Check(Client().ConnectAsync("127.0.0.1",Wire().Port).GetAwaiter().GetResult(),"real TCP "+active);
  var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=usernames[active],Password=password});
  Check(auth.Success&&auth.BladeRootEnemyCombatAccepted&&auth.BladeRootEnemyChaseAccepted&&auth.BladeRootObserverAccepted&&auth.BladeRootEnduranceAccepted,"existing Root enemy and observer capabilities "+active);
  var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=active==0?"反击朝向目标":"反击朝向旁观",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
  Check(created.Accepted&&created.Saved,"real separate character created "+active);characters[active]=created.CharacterId;
  Enter(true);Check(Current().ActionCatalogVersion==18&&Ledger().Version==50&&Current().Gas is{Current:10,Revision:1},"unchanged catalog18 world50 Gas10 "+active);
  if(active==0)SelectEquipment(1005);
  var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);MoveToTarget();
 }
 active=0;BothKnown();CheckHealthPolicy();BehindTarget();
 int ownStart=wires[0]!.Observations.Count,otherStart=wires[1]!.Observations.Count;
 string observerCasts,observerRng;lock(Gate()){observerCasts=Json(host.Store.State.MobileTumoCasts![characters[1]]);observerRng=Json(host.Store.State.MobileBladeRootCombats![characters[1]]);}
 host.Store.AfterWholeTransitionReplace=AuditCommit;
 var cause=Trigger();if(cause.RootImpact!.Trace.Damage==0)cause=Trigger();
 Check(cause.RootImpact!.Trace.Damage>0,"at most two real35 and twoGas establish one positive cause");
 Until(()=>clients.All(c=>c.BladeEnemyCombatEvents.Count==1)&&auditedCounters==1&&wires.All(w=>
 {
  var seen=w!.Observations.Where(p=>!p.Upload).ToArray();int at=Array.FindIndex(seen,p=>p.Packet.Opcode==2966);
  return at>0&&at+2<seen.Length&&seen[at+2].Packet.Opcode==85;
 }),"one real committed counter and complete batch observed by both current recipients",5);
 var committed=EnemyLedger()!.Counters.Single();
 CheckBatch(0,ownStart,committed);CheckBatch(1,otherStart,committed);
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"immediate explicit Leave retires engagement after the one representative counter");
 host.Store.AfterWholeTransitionReplace=null;
 var ledger=EnemyLedger()!;Check(ledger.Counters.Count==1&&auditedCounters==1&&audits==4,"one actual counter and four sameGate checks only");
 var counter=ledger.Counters[0];
 Check(counter.CauseSequence==cause.Sequence&&counter.Attempt==1&&counter.ElapsedMilliseconds>=1000&&counter.ElapsedMilliseconds<=40000&&counter.Chase is null,
  "unchanged original engagement clock source identity and stationary receipt");
 // Owner departure retires its scope: inspect its captured wire before clearing,
 // while the still-current observer proves persistent heading below.
 var own=wires[0]!.Observations.Skip(ownStart).Where(p=>!p.Upload).ToArray();int ownAt=Array.FindIndex(own,p=>p.Packet.Opcode==2966);
 Check(ownAt>0&&own[ownAt-1].Packet.Opcode==63&&own[ownAt+1].Packet.Opcode==176&&own[ownAt+2].Packet.Opcode==85,"owner actual ordered63 2966 176 85 before departure");
 var ownFace=MobileWorldCodec.DecodeObjectFace(new(63,own[ownAt-1].Packet.Payload));
 Check(capturedFeedback is{} ownExpected&&SameDirection(ownFace.Direction,ownExpected),"owner face uses the same captured authority direction");
 long anchor=Stopwatch.GetTimestamp();active=1;Until(()=>Stopwatch.GetElapsedTime(anchor).TotalMilliseconds>=1200,"observer facing remains after subsequent idle projection frames",3);
 var observed=Target();var serverNpc=host.CaptureOrdinaryCreature(8,28732);
 Check(capturedFeedback is{} feedback&&observed.PathHeadingDegrees is{} persistent&&Math.Abs(persistent-MathF.Atan2(feedback.X,feedback.Z)*180/MathF.PI)<0.001,
  "no per-frame projection rollback of committed visual facing");
 Check(capturedSource==serverNpc.Position&&capturedCoreDirection==serverNpc.Direction&&!serverNpc.Move.IsMoving,"feedback leaves actual Core position and heading unchanged");
 lock(Gate())
 {
  var queue=Npc().Creature.InspectPracticeChaseQueue();
  Check(queue.PendingCount==0&&queue.RouteToken is null&&queue.CurrentToken is null&&EnemyLedger()!.Counters.Count==1,"Leave has no late route or counter");
  Check(observerCasts==Json(host.Store.State.MobileTumoCasts![characters[1]])&&observerRng==Json(host.Store.State.MobileBladeRootCombats![characters[1]]),"observer casts and RNG remain private and unchanged");
  Check(host.Store.State.MobileTumoCasts![characters[0]].Casts.Count<=2&&MobileTumoDemoPolicy.Gas(host.Store.State,characters[0]) is {Current:>=8},"bounded at most two accepted roots and twoGas");
 }
 Console.WriteLine("ACTUAL_COUNTER "+Json(new{counter,capturedSource,capturedTarget,capturedCoreDirection,capturedFeedback,auditedCounters,audits}));
 Console.WriteLine($"FINALPASS {checks} committed enemy facing checks including {audits} sameGate; one live counter, no new clock or Core heading mutation");
}
finally
{
 host.Store.AfterWholeTransitionReplace=null;
 foreach(var client in clients)client.Dispose();foreach(var wire in wires)wire?.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();
}
