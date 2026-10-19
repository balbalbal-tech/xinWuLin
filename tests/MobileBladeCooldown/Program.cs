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
// Read-only receipt verification reuses this original test executable and helper.
// The complete live path below is unchanged except for its immutable input capture.
if(args is ["--verify-root-enemy-receipts",var frozenReceiptPath,var frozenOwnerText])
{
 string frozenPath=Path.GetFullPath(frozenReceiptPath);
 byte[] frozenBytes=File.ReadAllBytes(frozenPath);
 string frozenBefore=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(frozenBytes));
 var frozenState=JsonSerializer.Deserialize<OnlineState>(frozenBytes,BusinessStore.Json)??throw new InvalidDataException("frozen_receipt_state_null");
 uint frozenOwner=uint.Parse(frozenOwnerText,System.Globalization.CultureInfo.InvariantCulture);
 BusinessStore.Validate(frozenState);
 int frozenChecks=RootEnemyReceiptChecks.Run(frozenState,frozenOwner);
 string frozenAfter=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(frozenPath)));
 if(frozenChecks!=8||frozenBefore!=frozenAfter)throw new InvalidOperationException("frozen_receipt_checks_or_input_changed");
 Console.WriteLine("FROZEN_RECEIPT "+JsonSerializer.Serialize(new{Path=frozenPath,Owner=frozenOwner,Sha256Before=frozenBefore,Sha256After=frozenAfter,Checks=frozenChecks},BusinessStore.Json));
 Console.WriteLine("FINALPASS 8 private receipt groups; fourth actual revived snapshot read-only; no Host, TCP, counter or file rewrite");
 return;
}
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
long lastPump=Stopwatch.GetTimestamp();string[] usernames=Enumerable.Range(0,2).Select(_=>"life"+Guid.NewGuid().ToString("N")[..12]).ToArray();string password=Guid.NewGuid().ToString("N");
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
 Until(()=>clients.All(c=>c.CanUseBladeRootEnemyCombat&&c.HeroLifeEnabled)&&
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
  int fatal=Array.FindLastIndex(visible,p=>p.Packet.Opcode==2966);
  int death=Array.FindIndex(visible,p=>p.Packet.Opcode==171&&new PacketReader(p.Packet.Payload).Guid()==ObjGuid.Create(characters[0],11));
  Check(death>fatal+2,"fatal committed witness/hurt/zero85 precedes original171");
 }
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
  BladeRootEndurance=true,BladeRootObserver=true,BladeRootObserverGloveGroup=true,BladeRootObserverComplete=true,BladeRootEnemyCombat=false},Op.AuthResult);
 Check(old.Success&&old.BladeRootEnduranceAccepted&&old.BladeRootObserverCompleteAccepted&&!old.BladeRootEnemyCombatAccepted,"actual old life-cap negotiation retains complete Root observer");
 var made=Raw<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="反击观察者",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version},AdventureOp.CreateResult);
 Check(made.Accepted&&made.Saved,"actual second owner exists before old-cap selection attempt");characters[1]=made.CharacterId;
 var held=owners[characters[0]];string castBefore,rngBefore,equipmentBefore;
 lock(Gate()){castBefore=Json(host.Store.State.MobileTumoCasts![characters[0]]);rngBefore=Json(host.Store.State.MobileBladeRootCombats![characters[0]]);equipmentBefore=Json(host.Store.State.MobileTumoWeapons![characters[0]]);}
 int before=received.Count;
 var denied=Raw<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=characters[1]},Op.Result);
 Check(!denied.Success&&denied.RequestOpcode==Op.CharacterSelect&&denied.Error=="mobile_root_enemy_capability_mismatch","actual mixed-cap selection rejected before runtime");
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
  Check(auth.Success&&auth.BladeRootEnemyCombatAccepted&&auth.BladeRootObserverAccepted&&auth.BladeRootEnduranceAccepted,"negotiated Root enemy combat independent capability "+active);
  if(active==0)
  {
   var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="反击承受者",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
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
 Until(()=>EnemyLedger() is{Deaths.Count:1}&&clients[0].HeroLife.State==MobileHeroLifeState.Dead&&
  clients[1].RemotePlayerScope?.Registry.FindController(ObjGuid.Create(characters[0],11))?.Snapshot().Body.Unit.IsDead==true,
  "bounded stationary NPC701 actual lethal owner171 and observer171",50);
 var deadLedger=EnemyLedger()!;var ownerPackets=wires[0]!.Observations.Skip(ownerStart).ToArray();var observerPackets=wires[1]!.Observations.Skip(observerStart).ToArray();
 Check(deadLedger.Counters.Count is >=1 and <=32&&deadLedger.Counters[^1].ElapsedMilliseconds<=40000&&deadLedger.Counters.All(c=>c.CauseSequence==cause.Sequence)&&
  deadLedger.Counters.Select(c=>c.Attempt).SequenceEqual(Enumerable.Range(1,deadLedger.Counters.Count)),"one real bounded monotonic engagement; no catchup or retarget");
 Check(deadLedger.Counters[0].ElapsedMilliseconds>=1000&&deadLedger.Counters.Zip(deadLedger.Counters.Skip(1)).All(p=>p.Second.ElapsedMilliseconds-p.First.ElapsedMilliseconds>=1000),"committed actual monotonic elapsed gaps at least1000ms");
 Check(clients[0].Presentation.CurrentHp==0&&clients[0].Presentation.CurrentMaxHp==105&&!clients[0].CanMutateLivingHero&&
  !clients[0].CanCastBladeRootEndurance(Target(),11069)&&!clients[0].CanRefillBladeTestGas&&clients[0].CanRequestDefaultRevive,"real dead HP0 blocks new cast/refill and permits explicit159");
 CheckPublicCounters(ownerPackets,observerPackets,deadLedger);
 Check(clients.All(c=>c.BladeEnemyCombatEvents.Count==deadLedger.Counters.Count)&&clients.All(c=>c.BladeEnemyCombatEvents.All(c.CurrentBladeEnemyCombatEvent)),"both real consumers hold each authorized counter including lethal samecreation tail");
 Check(observerPackets.Where(p=>!p.Upload&&p.Packet.Opcode==2961).All(p=>p.Packet.Json<MobileTumoDemoState>() is{NextCastSequence:1,Gas.Current:10}),"observer private2961 never acquires owner costs or enemy ledger");
 string deadJson=Json(deadLedger),castJson=Json(Ledger()),playerRng=Json(host.Store.State.MobileBladeRootCombats![characters[0]]);
 Console.WriteLine("ACTUAL_DEATH "+Json(new{owner=characters[0],cause.Sequence,deadLedger,ownerEvents=clients[0].BladeEnemyCombatEvents.Count,observerEvents=clients[1].BladeEnemyCombatEvents.Count,auditedCounters}));
 host.Store.AfterWholeTransitionReplace=null;
 foreach(var c in clients)c.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();foreach(var w in wires)w!.Dispose();foreach(var c in clients)c.Dispose();
 File.Copy(Path.Combine(save,"business-world.json"),Path.Combine(output,"dead-business-world.json"));
 owners.Clear();host=NewHost();clients=Enumerable.Range(0,2).Select(_=>new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootEndurance:true)).ToArray();wires=new BladeRootWireProbe?[2];
 host.StartAsync().GetAwaiter().GetResult();lastPump=Stopwatch.GetTimestamp();
 for(active=0;active<2;active++)
 {
  wires[active]=new(host.Port);Check(Client().ConnectAsync("127.0.0.1",Wire().Port).GetAwaiter().GetResult(),"cold real TCP "+active);
  var auth=Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=usernames[active],Password=password});
  Check(auth.Success&&auth.BladeRootEnemyCombatAccepted,"cold negotiated same enemy capability "+active);Enter(true,active==0);
 }
 active=0;BothKnown();
 Check(Json(EnemyLedger())==deadJson&&Json(Ledger())==castJson&&Json(host.Store.State.MobileBladeRootCombats![characters[0]])==playerRng&&
  Client().HeroLife.State==MobileHeroLifeState.Dead&&Client().Presentation.CurrentHp==0&&Client().Presentation.CurrentMaxHp==105,"real cold HP0/death ledger/player cost and RNG retained without reconstruction refill");
 long coldAnchor=Stopwatch.GetTimestamp();Until(()=>Stopwatch.GetElapsedTime(coldAnchor).TotalMilliseconds>=2100,"dead cold finite hold without reengagement",5);
 Check(Json(EnemyLedger())==deadJson&&!wires.Any(w=>w!.Observations.Any(p=>!p.Upload&&p.Packet.Opcode==2966)),"cold server does not replay old engagement or counter");
 host.Store.AfterWholeTransitionReplace=AuditCommit;
 int reviveStart=wires[0]!.Observations.Count;
 Check(Client().TryRequestDefaultRevive(),"user explicit original159 method2");
 Until(()=>EnemyLedger() is{Revives.Count:1}&&Client().HeroLife.State==MobileHeroLifeState.Alive&&Client().Presentation.CurrentHp is>0&&
  clients[1].RemotePlayerScope?.Registry.FindController(ObjGuid.Create(characters[0],11))?.Snapshot().Body.Unit.IsDead==false,"actual owner172+health and remote172 revive");
 host.Store.AfterWholeTransitionReplace=null;
 var revived=EnemyLedger()!;var receipt=revived.Revives.Single();
 var revivePackets=wires[0]!.Observations.Skip(reviveStart).ToArray();
 Check(revivePackets.Count(p=>p.Upload&&p.Packet.Opcode==159&&p.Packet.Payload.SequenceEqual(new byte[]{2}))==1&&
  revivePackets.Count(p=>!p.Upload&&p.Packet.Opcode==172)==1,"one original159 byte2 and server172 no invented ACK");
 var revivalHealth=revivePackets.Where(p=>!p.Upload&&p.Packet.Opcode==85&&new PacketReader(p.Packet.Payload).Guid()==ObjGuid.Create(characters[0],11)).Select(p=>AttributeCodec.Decode(new(p.Packet.Opcode,p.Packet.Payload),ObjectPropertyType.Hero)).First(u=>u.Guid==ObjGuid.Create(characters[0],11)&&u.Values.Any(v=>v.Index==3&&v.RawBits==53));
 Check(revivalHealth.Values.Any(v=>v.Index==4&&v.RawBits==105)&&receipt.Method==2&&receipt.After.Resources.Hp==53&&receipt.After.Resources.MaxHp==105&&
  receipt.After==(receipt.Before with{Resources=receipt.Before.Resources with{Hp=53}}),"actual explicit85 restores exact NEW53/105 at commit while later idle may progress");
 Check(Json(Ledger())==castJson&&Json(host.Store.State.MobileBladeRootCombats![characters[0]])==playerRng&&
  Json(host.Store.State.MobileTumoCasts![characters[1]])==observerCasts&&Json(host.Store.State.MobileBladeRootCombats![characters[1]])==observerRng,
  "death/cold/revive preserve paid cost/cooldown/player RNG and observer private ledger");
 Check(Ledger().Casts.Count is >=1 and <=2&&Ledger().Casts.All(c=>c.SourceSkillId==35&&c.Status=="resolved")&&
  Ledger().Casts.Sum(c=>c.GasCost)==Ledger().Casts.Count&&Ledger().Casts.Sum(c=>c.MpBefore-c.MpAfter)==0,"bounded live trigger budget at most twoGas zeroMP; no extra live pending cast");
 Check(auditedCounters==revived.Counters.Count&&auditedRevives==1&&audits==3*(auditedCounters+1),"each actual enemy wholecommit audited once within same gate");
 OnlineState receiptSnapshot;
 lock(Gate())receiptSnapshot=JsonSerializer.Deserialize<OnlineState>(Json(host.Store.State),BusinessStore.Json)??throw new InvalidDataException("receipt_snapshot_null");
 int privateChecks=RootEnemyReceiptChecks.Run(receiptSnapshot,characters[0]);Check(privateChecks==8,"eight private clone receipt/cold/pending boundaries");
 Console.WriteLine("ACTUAL_REVIVE "+Json(new{receipt,auditedCounters,auditedRevives,audits,privateChecks,Gas=MobileTumoDemoPolicy.Gas(host.Store.State,characters[0]),actualHp=Client().Presentation.CurrentHp}));
 Console.WriteLine($"FINALPASS {checks} including {audits} same-gate checks plus {privateChecks} private clone groups; real single-NPC bounded counter/lethal/cold-zero/explicit159 revival, both public streams; stationary NEW policy, no pursuit or live pending-death claim");
}
catch
{
 Console.WriteLine("ENEMY_DIAGNOSTIC "+Json(new{active,ledger=characters[0]==0?null:EnemyLedger(),phases=clients.Select(c=>new{c.Phase,c.Failure,c.ScopeEpoch,map=c.EnteredMap?.InstanceGuid.MapId,c.HeroLife,Hp=c.Presentation.CurrentHp,state=c.BladeRootEnduranceState is{} s?new{s.Status,s.Code,s.NextCastSequence,s.PendingCastSerial,s.Gas}:null,enemyEvents=c.BladeEnemyCombatEvents.Count}).ToArray()}));throw;
}
finally
{
 host.Store.AfterWholeTransitionReplace=null;foreach(var c in clients)c.Disconnect();
 try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{foreach(var w in wires)w?.Dispose();foreach(var c in clients)c.Dispose();}
}
