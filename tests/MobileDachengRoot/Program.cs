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
object? creationSummary=null;

void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool denied=false;try{action();}catch(Exception e)when(e is ArgumentException or InvalidDataException){denied=true;}Check(denied,label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("CLI");
Check(options.EnableBladeRootEndurance&&!options.EnableBladeRootCombat&&options.EnableMultiCornerPath&&options.EnableBoundedPortalLifetimeTransfer&&!options.EnableCombatPractice&&!options.EnableSourceLoop,"isolated default-off capability with exact existing transport parents");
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
var host=NewHost();BladeRootWireProbe? wire=null;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootEndurance:true);
long lastPump=Stopwatch.GetTimestamp();string username="blade"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual()
{lock(Gate()){var owner=owners[character];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return(owner.Registry.CaptureMetric(owner.Handle).State,owner.Registry.InspectMetricQueue(owner.Handle),owner.Registry.IsMetricSpatialTransferReady(owner.Handle));}}
int ActualMana()
{lock(Gate()){var owner=owners[character];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return owner.Registry.CaptureMetric(owner.Handle).Resources.Mp;}}
bool ActualIdle(){var a=Actual();return !a.State.Moving&&a.Queue.PendingCount==0&&a.Queue.RouteToken is null&&a.Ready;}
void Until(Func<bool> done,string label,int seconds=20)
{
 long until=Environment.TickCount64+seconds*1000;
 while(true)
 {
  long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(lastPump,now).TotalSeconds;lastPump=now;client.Pump();client.AdvanceRepeated(dt);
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
New_OrdinaryObject Target()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10))??throw new Exception("known Enemy absent");
void Equip(bool expected)
{
 var equipment=client.EquipmentState!;long seq=client.BladeRootEnduranceState!.StateSequence;int start=wire!.Observations.Count;
 Check(client.RequestEquipment(equipment,equipment.Items.Single()),"actual"+(expected?98:100));
 Until(()=>!equipment.Busy&&client.BladeRootEnduranceState is{Weapon:{} w}&&w.Approved==expected&&client.BladeRootEnduranceState.StateSequence>seq,"actual equipment and pushed qualification");
 var packets=wire.Observations.Skip(start).Where(p=>!p.Upload).ToArray();
 Check(packets.Where(p=>p.Packet.Opcode is 106 or 99 or 101 or 417).Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{106,expected?(ushort)99:(ushort)101,417})&&packets.SkipWhile(p=>p.Packet.Opcode!=417).Skip(1).Any(p=>p.Packet.Opcode==2961),"swap then ack then417 then fresh2961");
}

NewMobileResourceState Resources()
{lock(Gate()){var owner=owners[character];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return owner.Registry.CaptureMetric(owner.Handle).Resources;}}
HeroCreateBody Hero82(BladeRootWireProbe probe)=>
 (HeroCreateBody)MobileWorldCodec.DecodeCreateObject(new(82,probe.Observations.First(p=>!p.Upload&&p.Packet.Opcode==82&&new PacketReader(p.Packet.Payload).Guid()==client.HeroGuid).Packet.Payload),client.HeroGuid).Body;
Dictionary<int,long>[] Hero85(BladeRootWireProbe probe,int start=0)=>probe.Observations.Skip(start)
 .Where(p=>!p.Upload&&p.Packet.Opcode==85&&new PacketReader(p.Packet.Payload).Guid()==client.HeroGuid)
 .Select(p=>AttributeCodec.Decode(new(85,p.Packet.Payload),ObjectPropertyType.Hero).Values.ToDictionary(v=>(int)v.Index,v=>v.AsSigned64())).ToArray();
AdventureCreateRequest FreshRequest()=>new(){CreationId=Guid.NewGuid().ToString("N"),Name="被动测试",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version};
bool PresentationMatchesResources()
{
 lock(Gate())
 {
  var r=Resources();var saved=host.Store.State.MobileMetricRecords[character].Resources;
  return r.Hp==saved.Hp&&r.MaxHp==saved.MaxHp&&r.Mp==saved.Mp&&r.MaxMp==saved.MaxMp&&
   client.Presentation.CurrentHp==r.Hp&&client.Presentation.CurrentMaxHp==r.MaxHp&&client.Presentation.CurrentMp==r.Mp&&client.Presentation.CurrentMaxMp==r.MaxMp;
 }
}
var observedIdle=new List<NewMobileMetricHeartbeatResult>();
void ObserveCompletedIdle(uint id)
{
 if(id!=character||host.MobileLastMetricHeartbeatResult is not{} result||!result.Heartbeat.FullHeartbeatCompleted||
    result.Heartbeat.Idle is not{Regenerated:true} idle||!idle.Effects.OfType<IdleAttributeWrite>().Any(w=>w.Slot==IdleAttributeSlot.Hp&&w.After>w.Before))return;
 if(observedIdle.Any(x=>ReferenceEquals(x,result)))return;
 if(observedIdle.Count>=16)throw new InvalidOperationException("fixture_idle_observation_bound");observedIdle.Add(result);
}
try
{
 host.StartAsync().GetAwaiter().GetResult();
 wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"RootEndurance actual TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.BladeRootEnduranceAccepted&&!auth.BladeActionDemoAccepted&&auth.RuntimeMode==MobileBladeRootEnduranceContract.RuntimeMode,"same explicitly negotiated root capability");
 string beforeCreate=JsonSerializer.Serialize(host.Store.State,BusinessStore.Json);
 byte[] beforeDisk=File.ReadAllBytes(Path.Combine(save,"business-world.json"));int attemptedReplace=0;
 lock(Gate())host.Store.BeforeReplace=()=>{attemptedReplace++;throw new IOException("fixture_creation_replace_failure");};
 AdventureCreateResult refused;
 try{refused=Call<AdventureCreateResult>(AdventureOp.Create,FreshRequest());}
 finally{lock(Gate())host.Store.BeforeReplace=null;}
 Check(attemptedReplace==1&&!refused.Accepted&&!refused.Saved&&refused.Code=="adventure_creation_save_failed","actual fresh wholecommit failure reported");
 Check(JsonSerializer.Serialize(host.Store.State,BusinessStore.Json)==beforeCreate&&File.ReadAllBytes(Path.Combine(save,"business-world.json")).SequenceEqual(beforeDisk)&&
  host.Store.State.MobileDachengPassives is{Count:0}&&host.Store.State.AdventurePlayers.Count==0&&host.Store.State.MobileMetricRecords.Count==0,"failed proposal publishes no passive/player/metric or durable partial grant");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,FreshRequest());creationSummary=new{created.Accepted,created.Saved,created.Code};
 Console.WriteLine("CREATE_REPLY "+JsonSerializer.Serialize(creationSummary));
 Check(created.Accepted&&created.Saved,"fresh grant and resources commit together");character=created.CharacterId;
 lock(Gate())
 {
  var s=host.Store.State;var r=s.MobileMetricRecords[character].Resources;var p=s.AdventurePlayers[character];
  Check(p.Hp==100&&p.MaxHp==105&&r is{Hp:100,MaxHp:105,Mp:100,MaxMp:110,Third:100,MaxThird:100},"creation current resources remain100 with105/110 maxima");
  Check(MobileDachengPassivePolicy.Snapshot(s,character)==MobileDachengPassiveContract.Grant&&s.MobileDachengPassives![character].State is{Revision:2,Selected:true,Retired:false},"one durable source30 grant from known baseline");
  host.BeforeMobileMetricHeartbeatForTest=ObserveCompletedIdle;
 }
 Enter(true);
 var fresh82=Hero82(wire);
 Check(fresh82.Values64[3]==100&&fresh82.Values64[4]==105&&fresh82.Values64[5]==100&&fresh82.Values64[6]==110,"actual first Hero82 current100/max105 and current100/max110");
 Check(client.BladeRootEnduranceState is{ActionCatalogVersion:10,DachengPassive:{} grant}&&MobileDachengPassiveContract.IsGrantValid(grant)&&
  MobileBladeRootEnduranceContract.IsCatalogShapeValid(client.BladeRootEnduranceState.Definitions),"server confirmed catalog10 grant independent of current resources");
 // The restored idle callback is allowed to change actual current resources.
 // Wait for its real completed write and the exact saved85, never a fixed delay.
 Until(()=>
 {
  lock(Gate())
  {
   var r=Resources();return observedIdle.Count>0&&r.Hp>100&&r.MaxHp==105&&r.MaxMp==110&&PresentationMatchesResources()&&
    Hero85(wire).Any(u=>u.GetValueOrDefault(3)==r.Hp&&u.GetValueOrDefault(4)==r.MaxHp);
  }
 },"source idle HP write and current same-owner85",25);
 lock(Gate())
 {
  host.BeforeMobileMetricHeartbeatForTest=null;
  Console.WriteLine("ACTUAL_IDLE "+JsonSerializer.Serialize(observedIdle.Select(r=>new{r.Snapshot.RootRevision,resources=r.Snapshot.Resources,
   writes=r.Heartbeat.Idle!.Effects.OfType<IdleAttributeWrite>().Where(w=>w.Slot is IdleAttributeSlot.Hp or IdleAttributeSlot.Mp).Select(w=>new{slot=(int)w.Slot,w.Before,w.After,w.PC})})));
 }
 Check(PresentationMatchesResources(),"post-source actual/saved/projected resources agree without forced refill");
 Equip(true);string blade=JsonSerializer.Serialize(MobileTumoEquipmentPolicy.Find(host.Store.State,character)!.Item,BusinessStore.Json);
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} selected&&client.BladeRootEnduranceState is{TargetKnown:true}&&client.IsBladeRootEnduranceTarget(selected),"known same source target");
 var npc=host.CaptureOrdinaryCreature(8,targetUid);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 Check(ActualIdle()&&client.CanCastBladeRootEndurance(Target(),11038),"idle actual target eligible");
 foreach(int display in new[]{11038,1038})
 {
  var definition=BladeRootEnduranceDefinitions.Find(display)!;
  Check(ActualMana()>=definition.ManaCost,"bounded actual MP budget");
  int ordinal=Ledger().Casts.Count+1,begin=wire.Observations.Count;
  Check(client.TryCastBladeRootEndurance(Target(),display),"actual187 "+display);
  Until(()=>Ledger().Casts.Count==ordinal&&Ledger().Casts[^1].Status=="resolved"&&!client.BladeRootEndurancePending,"normal current root finishes");
  var receipt=Ledger().Casts[^1];var impacts=receipt.FollowupImpact is{} followup?new[]{receipt.RootImpact!,followup}:new[]{receipt.RootImpact!};
  Check(receipt.DachengPassive==MobileDachengPassiveContract.Grant&&receipt.MaxMp==110&&receipt.ManaCost==definition.ManaCost&&receipt.MpBefore-receipt.MpAfter==definition.ManaCost,"accepted exact passive and actual named MP debit "+display);
  Check(impacts.Length==MobileBladeRootCombatContract.ExpectedImpactCount(definition)&&impacts.All(i=>i.Trace.DachengPassive is{Accuracy:120} impactGrant&&impactGrant==receipt.DachengPassive&&i.Trace.HitRate==95),"both source paths use frozen accuracy120 and retained95 cap "+display);
  var packets=wire.Observations.Skip(begin).Where(p=>!p.Upload).ToArray();var witnesses=packets.Where(p=>p.Packet.Opcode==2961&&p.Packet.Json<MobileTumoDemoState>().RootImpact is not null).ToArray();
  Check(witnesses.Length==impacts.Length&&packets.Count(p=>p.Packet.Opcode==176)==impacts.Length&&packets.Count(p=>p.Packet.Opcode==195)==1&&packets.Count(p=>p.Packet.Opcode==197)==1,"one root stage with exact impact count "+display);
  var events=client.BladeRootEnduranceEvents.Where(e=>e.CastSerial==receipt.Serial&&e.Kind==MobileTumoDemoEventKind.Hurt).ToArray();
  Check(events.Length==impacts.Length&&events.Select(e=>e.ImpactOrdinal).SequenceEqual(Enumerable.Range(1,impacts.Length)),"client consumes each actual176 in order "+display);
  int previous=Array.FindIndex(packets,p=>p.Packet.Opcode==195);
  for(int i=0;i<impacts.Length;i++)
  {
   var state=witnesses[i].Packet.Json<MobileTumoDemoState>();var w=state.RootImpact!;var value=impacts[i];
   int wi=Array.FindIndex(packets,p=>ReferenceEquals(p,witnesses[i])),hi=Array.FindIndex(packets,wi+1,p=>p.Packet.Opcode==176);
   Check(wi>previous&&hi==wi+1&&w.Ordinal==i+1&&w.Damage==value.Trace.Damage&&w.HpBefore==value.Trace.HpBefore&&w.HpAfter==value.Trace.HpAfter&&
    w.TargetCreationGeneration==receipt.TargetCreation&&w.DefinitionId==definition.DefinitionId&&MobileBladeRootEnduranceContract.IsWitnessShapeValid(w)&&
    state.DachengPassive==receipt.DachengPassive&&events[i].Damage==value.Trace.Damage&&events[i].FinalHp==value.Trace.HpAfter,"per-impact witness retains exact transaction and grant "+display+"/"+(i+1));
   previous=hi;
  }
  Check(Array.FindIndex(packets,p=>p.Packet.Opcode==197)>previous&&Hero85(wire,begin).Any(u=>u.GetValueOrDefault(5)==receipt.MpAfter&&u.GetValueOrDefault(6)==110),"actual MP85 max110 and post-impact197 "+display);
  Console.WriteLine("PASSIVE_ROOT "+JsonSerializer.Serialize(new{display,receipt.ManaCost,receipt.MpBefore,receipt.MpAfter,receipt.MaxMp,receipt.DachengPassive,
   impacts=impacts.Select(i=>new{i.Trace.SourceSkillId,i.Trace.Outcome,i.Trace.HitRate,i.Trace.Damage,i.Trace.HpBefore,i.Trace.HpAfter,i.AcceptedCoreFrame})}));
 }
 checks+=DachengRootReceiptChecks.Run(host.Store.State,character);
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave before cold snapshot");
 string owner=JsonSerializer.Serialize(host.Store.State.MobileDachengPassives![character],BusinessStore.Json),ledger=JsonSerializer.Serialize(Ledger(),BusinessStore.Json),rng=JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats![character],BusinessStore.Json);
 var stored=host.Store.State.MobileMetricRecords[character].Resources;
 client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;host=NewHost();
 Check(JsonSerializer.Serialize(host.Store.State.MobileDachengPassives![character],BusinessStore.Json)==owner&&host.Store.State.MobileMetricRecords[character].Resources==stored&&
  JsonSerializer.Serialize(Ledger(),BusinessStore.Json)==ledger&&JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats![character],BusinessStore.Json)==rng&&
  JsonSerializer.Serialize(MobileTumoEquipmentPolicy.Find(host.Store.State,character)!.Item,BusinessStore.Json)==blade,"cold preserves exact resources/passive revision and cast/RNG without regrant");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"cold TCP");
 Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"cold auth");Enter(true);Refresh();
 var cold82=Hero82(wire);
 Check(cold82.Values64[3]==stored.Hp&&cold82.Values64[4]==105&&cold82.Values64[5]==stored.Mp&&cold82.Values64[6]==110&&
  client.BladeRootEnduranceState!.DachengPassive==MobileDachengPassiveContract.Grant&&!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 176 or 188 or 193 or 194 or 195 or 197),"cold actual82/state keeps stored current amounts and does not replay impacts");
 Console.WriteLine("COLD_RESOURCES "+JsonSerializer.Serialize(new{stored,grant=client.BladeRootEnduranceState?.DachengPassive}));
 Console.WriteLine($"FINALPASS {checks} Dacheng source30 fresh-only grant catalog10; failure atomicity,100/105 100/110, actual82/85, accuracy120 cap95,31/172 and2359, cold no duplicate");
}
catch
{
 Console.WriteLine("PUBLIC_DIAGNOSTIC "+JsonSerializer.Serialize(new{creationSummary,phase=client.Phase.ToString(),client.Failure,
  grant=client.BladeRootEnduranceState?.DachengPassive,catalog=client.BladeRootEnduranceState?.ActionCatalogVersion,
  client.Presentation.CurrentHp,client.Presentation.CurrentMaxHp,client.Presentation.CurrentMp,client.Presentation.CurrentMaxMp,
  observedIdle=observedIdle.Count,castCount=character==0?0:Ledger().Casts.Count}));throw;
}
finally{host.BeforeMobileMetricHeartbeatForTest=null;client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{wire?.Dispose();}}
