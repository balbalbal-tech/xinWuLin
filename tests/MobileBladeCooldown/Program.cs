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
long lastPump=Stopwatch.GetTimestamp();string[] usernames=Enumerable.Range(0,2).Select(_=>"obs"+Guid.NewGuid().ToString("N")[..12]).ToArray();string password=Guid.NewGuid().ToString("N");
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
void Enter(bool select)
{
 if(select)Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=Character()}).Success,"actual role selection");
 Until(()=>Client().Phase==MobileBootstrapPhase.Loading,"44");Check(Client().CompleteMapLoad(Client().ScopeEpoch),"actual45");
 Until(()=>Client().Phase==MobileBootstrapPhase.InMap&&Client().RepeatedPath is not null&&Client().EquipmentState is not null,"82/56");
 Client().RepeatedPath!.SetNavigation(NavigationMesh.Load(Client().EnteredMap!.InstanceGuid.MapId==8?west:east));
 Until(()=>Client().RepeatedPath is{CanClick:true}&&Client().MovementWritesCompleted&&Client().BladeRootEnduranceState is {Saved:true,Status:not ("loading" or "save_pending")},"57 accepted/current saved non-loading2961");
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
 Until(()=>clients.All(c=>c.CanUseBladeObserver&&c.CanUseBladeObserverGloveGroup&&c.CanUseBladeObserverComplete)&&
  clients[0].RemotePlayerScope?.Registry.FindController(ObjGuid.Create(characters[1],11)) is not null&&
  clients[1].RemotePlayerScope?.Registry.FindController(ObjGuid.Create(characters[0],11)) is not null,"both current remote82 and observer capability");
 var remote=clients[1].RemotePlayerScope!.Registry.FindController(ObjGuid.Create(characters[0],11))!;
 Until(()=>remote.Snapshot().Body is PlayerCreateBody p&&p.Player.VisibleEquipment.SingleOrDefault(i=>i.Slot==10)?.Item.TypeId==1001,"remote committed417 true blade");
 Check(!clients[1].BladeRootEndurancePending&&clients[1].BladeRootEnduranceState is{NextCastSequence:1,Gas.Current:10},"observer has no local owner cast or resource change");
}
void ReadyDefinition(MobileBladeActionDefinition definition)
{
 active=0;SelectEquipment(definition.Requirement!.WeaponType);Refresh();
 var remote=clients[1].RemotePlayerScope!.Registry.FindController(ObjGuid.Create(characters[0],11))!;
 Until(()=>remote.Snapshot().Body is PlayerCreateBody body&&body.Player.VisibleEquipment.SingleOrDefault(i=>i.Slot==10)?.Item.TypeId==definition.Requirement.WeaponType,"remote actual417 matches accepted requirement");
 var last=Ledger().Casts.LastOrDefault(c=>c.DefinitionId==definition.DefinitionId&&c.ConfigurationDigest==definition.ConfigurationDigest);
 while(last?.CooldownReadyAtMs is{} due&&Current().ServerTimeMs<due)
 {
  long wait=due-Current().ServerTimeMs;long anchor=Stopwatch.GetTimestamp();
  Until(()=>Stopwatch.GetElapsedTime(anchor).TotalMilliseconds>=wait,"same server deadline wake",5);Refresh();
 }
 Until(()=>Client().CanCastBladeRootEndurance(Target(),definition.DisplaySkillId),"current exact definition ready");
}
var retiredEvents=new List<MobileBladeObserverEvent>();
var auditStages=new Dictionary<string,int>{{"accepted",0},{"impact",0},{"ended",0}};
void AuditCommit()
{
 if(characters.Any(id=>id==0))return;
 var before=host.Store.State;
 var after=JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(save,"business-world.json")),BusinessStore.Json)!;
 var a=before.MobileTumoCasts![characters[0]];var b=after.MobileTumoCasts![characters[0]];
 if(a.Revision==b.Revision)return;
 string? stage=b.Casts.Count==a.Casts.Count+1?"accepted":
  b.Casts.Count==a.Casts.Count&&b.Casts.Count>0&&(a.Casts[^1].RootImpact is null&&b.Casts[^1].RootImpact is not null||a.Casts[^1].FollowupImpact is null&&b.Casts[^1].FollowupImpact is not null)?"impact":
  b.Casts.Count==a.Casts.Count&&b.Casts.Count>0&&a.Casts[^1].Status=="pending"&&b.Casts[^1].Status!="pending"?"ended":null;
 if(stage is null)return;
 audits+=LuohanObserverReceiptChecks.CheckTransition(before,after,characters[0],characters[1],stage);auditStages[stage]++;
}
StoredMobileTumoCast RunDefinition(MobileBladeActionDefinition definition,bool observerLeaves)
{
 ReadyDefinition(definition);int count=Ledger().Casts.Count,ownerBegin=Wire().Observations.Count,observerBegin=wires[1]!.Observations.Count;
 var target0=clients[0].OrdinaryScope!.Registry.FindController(ObjGuid.Create(targetUid,10))!;
 var target1=clients[1].OrdinaryScope!.Registry.FindController(ObjGuid.Create(targetUid,10))!;
 long health0=target0.AppliedHealthMessages,health1=target1.AppliedHealthMessages;
 Check(Client().TryCastBladeRootEndurance(Target(),definition.DisplaySkillId),"actual owner187 source"+definition.SourceSkillId);
 Until(()=>wires[1]!.Observations.Skip(observerBegin).Any(p=>!p.Upload&&p.Packet.Opcode==193)&&clients[1].BladeObserverEvents.Any(e=>e.Kind==MobileTumoDemoEventKind.Chant&&e.Start.CastSerial==Ledger().Casts[^1].Serial),"actual observer2964/193");
 var start=wires[1]!.Observations.Skip(observerBegin).Single(p=>!p.Upload&&p.Packet.Opcode==2964).Packet.Json<MobileBladeObserverStart>();
 Check(MobileBladeObserverContract.IsStartValid(start)&&start.CasterUid==characters[0]&&start.ObserverCharacterId==characters[1]&&
  start.Definition==definition&&start.PolicyId==MobileBladeObserverContract.CompletePolicyId&&start.PolicyVersion==MobileBladeObserverContract.CompleteVersion&&start.CastInstance==((ulong)characters[0]<<32|checked((uint)Ledger().Casts[^1].Sequence)),"public start exact Complete-v3 two-owner/current-target/full-definition identity");
 Check(!MobileBladeObserverContract.IsStartValid(start with{PolicyId=MobileBladeObserverContract.PolicyId,PolicyVersion=MobileBladeObserverContract.Version})&&
  !MobileBladeObserverContract.IsStartValid(start with{PolicyId=MobileBladeObserverContract.GloveGroupPolicyId,PolicyVersion=MobileBladeObserverContract.GloveGroupVersion}),"new nine cannot borrow old35 or GloveGroup public policy");
 if(observerLeaves)
 {
  Until(()=>clients[1].BladeObserverEvents.Any(e=>e.Start.PublicationId==start.PublicationId&&e.Kind==MobileTumoDemoEventKind.Hurt&&e.ImpactOrdinal==1),"observer consumes actual first176 before departure");
  Check(Ledger().Casts[^1].FollowupImpact is null,"actual observer departure starts before second committed impact");
  var heldEvent=clients[1].BladeObserverEvents.Last(e=>e.Start.PublicationId==start.PublicationId);
  retiredEvents.AddRange(clients[1].BladeObserverEvents);
  active=1;Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"observer actual Leave after first impact");
  Check(!Client().CurrentBladeObserverEvent(heldEvent)&&!Client().CanUseBladeObserver,"observer scope departure immediately retires held public event");active=0;
 }
 Until(()=>Ledger().Casts.Count==count+1&&Ledger().Casts[^1].Status=="resolved"&&!Client().BladeRootEndurancePending,"owner normal197 independent of observer lifetime");
 var rootCast=Ledger().Casts[^1];var impacts=new[]{rootCast.RootImpact,rootCast.FollowupImpact}.Where(i=>i is not null).Select(i=>i!).ToArray();
 int expected=MobileBladeRootCombatContract.ExpectedImpactCount(definition);
 Check(rootCast.SourceSkillId==definition.SourceSkillId&&rootCast.GasCost==(definition.Requirement!.CostKind=="gas"?definition.Requirement.Amount:0)&&
  rootCast.MpBefore-rootCast.MpAfter==definition.ManaCost&&rootCast.GasBefore!.Current-rootCast.GasAfter!.Current==rootCast.GasCost&&impacts.Length==expected,
  "one owner accepted exact cost and complete committed impact plan");
 var ownerPackets=wires[0]!.Observations.Skip(ownerBegin).Where(p=>!p.Upload).ToArray();
 var expectedOwner=new List<ushort>{188,193,194,195};expectedOwner.AddRange(Enumerable.Repeat((ushort)176,expected));expectedOwner.Add(197);
 Check(ownerPackets.Where(p=>p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Packet.Opcode).SequenceEqual(expectedOwner),"owner original ordered native sequence unchanged");
 var observerPackets=wires[1]!.Observations.Skip(observerBegin).Where(p=>!p.Upload).ToArray();
 Check(!observerPackets.Any(p=>p.Packet.Opcode==188)&&observerPackets.Where(p=>p.Packet.Opcode==2961).All(p=>p.Packet.Json<MobileTumoDemoState>() is{RootImpact:null,NextCastSequence:1,PendingCastSerial:0,Gas.Current:10}),"observer receives no private accepted or impact state");
 if(observerLeaves)
 {
  Check(observerPackets.Where(p=>p.Packet.Opcode is 2964 or 193 or 194 or 195 or 2965 or 176 or 197).Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{2964,193,194,195,2965,176}),"observer departure after first176 prevents late second impact and stop");
  Check(rootCast.FollowupImpact is not null&&rootCast.Status=="resolved","owner still commits actual followup after observer left");
 }
 else
 {
  Until(()=>clients[1].BladeObserverEvents.Any(e=>e.Start.PublicationId==start.PublicationId&&e.Kind==MobileTumoDemoEventKind.Stop),"observer consumes normal197 only after plan complete");
  observerPackets=wires[1]!.Observations.Skip(observerBegin).Where(p=>!p.Upload).ToArray();
  var expectedObserver=new List<ushort>{2964,193,194,195};for(int i=0;i<expected;i++){expectedObserver.Add(2965);expectedObserver.Add(176);}expectedObserver.Add(197);
  Check(observerPackets.Where(p=>p.Packet.Opcode is 2964 or 193 or 194 or 195 or 2965 or 176 or 197).Select(p=>p.Packet.Opcode).SequenceEqual(expectedObserver),"observer exact public authorization and per-ordinal native sequence");
  var proofs=observerPackets.Where(p=>p.Packet.Opcode==2965).Select(p=>p.Packet.Json<MobileBladeObserverImpact>()).ToArray();
  var natives=observerPackets.Where(p=>p.Packet.Opcode==176).ToArray();var ownerHurts=ownerPackets.Where(p=>p.Packet.Opcode==176).ToArray();
  for(int i=0;i<expected;i++)
  {
   var proof=proofs[i];var impact=impacts[i];
   Check(MobileBladeObserverContract.IsImpactValid(proof,start)&&proof.Witness is{} w&&w.Ordinal==i+1&&w.Damage==impact.Trace.Damage&&w.HpBefore==impact.Trace.HpBefore&&w.HpAfter==impact.Trace.HpAfter,"observer exact committed witness ordinal"+(i+1));
   Check(natives[i].Packet.Payload.SequenceEqual(ownerHurts[i].Packet.Payload),"both actual176 byte-identical ordinal"+(i+1));
  }
  var events=clients[1].BladeObserverEvents.Where(e=>e.Start.PublicationId==start.PublicationId).ToArray();
  var kinds=new List<MobileTumoDemoEventKind>{MobileTumoDemoEventKind.Chant,MobileTumoDemoEventKind.Channel,MobileTumoDemoEventKind.Cast};kinds.AddRange(Enumerable.Repeat(MobileTumoDemoEventKind.Hurt,expected));kinds.Add(MobileTumoDemoEventKind.Stop);
  Check(events.Select(e=>e.Kind).SequenceEqual(kinds)&&events.Where(e=>e.Kind==MobileTumoDemoEventKind.Hurt).Select(e=>e.ImpactOrdinal).SequenceEqual(Enumerable.Range(1,expected))&&events.All(clients[1].CurrentBladeObserverEvent),"real remote consumer exact held plan and ordinal events");
  Until(()=>target0.AppliedHealthMessages>health0&&target1.AppliedHealthMessages>health1,"existing actual85 reaches both known target entries");
  Check(wires[0]!.Observations.Skip(ownerBegin).Any(p=>!p.Upload&&p.Packet.Opcode==85&&new PacketReader(p.Packet.Payload).Guid()==ObjGuid.Create(targetUid,10))&&
   wires[1]!.Observations.Skip(observerBegin).Any(p=>!p.Upload&&p.Packet.Opcode==85&&new PacketReader(p.Packet.Payload).Guid()==ObjGuid.Create(targetUid,10)),"both TCP streams receive original targetHP85");
  var upload=wires[0]!.Observations.Skip(ownerBegin).Single(p=>p.Upload&&p.Packet.Opcode==187);
  var stages=observerPackets.Where(p=>p.Packet.Opcode is 193 or 194 or 195).ToArray();
  var durations=stages.Select(p=>MobileWorldCodec.DecodeSpellStage(new(p.Packet.Opcode,p.Packet.Payload)).AnimationTime).ToArray();
  double channelMs=Stopwatch.GetElapsedTime(upload.Timestamp,stages[1].Timestamp).TotalMilliseconds;
  double castMs=Stopwatch.GetElapsedTime(upload.Timestamp,stages[2].Timestamp).TotalMilliseconds;
  double hurtMs=Stopwatch.GetElapsedTime(upload.Timestamp,natives[0].Timestamp).TotalMilliseconds;
  Check(durations.SequenceEqual(new[]{definition.ChantMilliseconds,definition.ChannelMilliseconds,definition.CastMilliseconds})&&channelMs>=definition.ChantMilliseconds&&
   castMs>=(double)definition.ChantMilliseconds+definition.ChannelMilliseconds&&hurtMs>=(double)definition.ChantMilliseconds+definition.ChannelMilliseconds,"public stages use owner actual monotonic chant/channel timing");
  Console.WriteLine("PUBLIC_TIMING "+Json(new{definition.SourceSkillId,durations,channelMs,castMs,hurtMs}));
 }
 if(expected==2)Check(rootCast.FollowupDueAcceptedCoreFrame is{} due&&rootCast.FollowupImpact!.AcceptedCoreFrame is{} executed&&executed>=due&&rootCast.FollowupImpact.TargetCreation==rootCast.RootImpact!.TargetCreation,"owner followup original accepted-Core due and same target creation retained");
 Console.WriteLine("OBSERVER_ROOT "+Json(new{rootCast.Sequence,rootCast.Serial,rootCast.MpBefore,rootCast.MpAfter,rootCast.GasBefore,rootCast.GasAfter,rootCast.RootImpact,rootCast.FollowupImpact,rootCast.FollowupDueAcceptedCoreFrame,observerLeaves,start.PublicationId,start.CasterCreationGeneration,start.TargetCreationGeneration,
  observerOpcodes=observerPackets.Where(p=>p.Packet.Opcode is 2964 or 193 or 194 or 195 or 2965 or 176 or 197).Select(p=>p.Packet.Opcode).ToArray()}));
 return rootCast;
}

try
{
 host.StartAsync().GetAwaiter().GetResult();
 for(active=0;active<2;active++)
 {
  wires[active]=new(host.Port);Check(Client().ConnectAsync("127.0.0.1",Wire().Port).GetAwaiter().GetResult(),"real TCP "+active);
  var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=usernames[active],Password=password});
  Check(auth.Success&&auth.BladeRootObserverAccepted&&auth.BladeRootObserverGloveGroupAccepted&&auth.BladeRootObserverCompleteAccepted&&auth.BladeRootEnduranceAccepted,"exact negotiated base GloveGroup and Complete observer caps "+active);
  var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=active==0?"全技施法者":"全技观察者",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
  Check(created.Accepted&&created.Saved,"real separate character created "+active);characters[active]=created.CharacterId;Enter(true);
  Check(Current().ActionCatalogVersion==18&&Ledger().Version==50&&Current().Gas is{Current:10,Revision:1},"existing catalog18/world50/Gas10 "+active);
  if(active==0)SelectEquipment(1001);
  var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);MoveToTarget();
 }
 active=0;BothKnown();CheckHealthPolicy();
 Check(MobileBladeObserverContract.PolicyIdFor(BladeRootEnduranceDefinitions.Luohan)==MobileBladeObserverContract.PolicyId&&
  MobileBladeObserverContract.VersionFor(BladeRootEnduranceDefinitions.Luohan)==1&&!MobileBladeObserverContract.RequiresGloveGroupCapability(BladeRootEnduranceDefinitions.Luohan),"old35 exact v1 policy remains unchanged");
 Check(MobileBladeObserverContract.PolicyIdFor(BladeRootEnduranceDefinitions.Jiaye)==MobileBladeObserverContract.GloveGroupPolicyId&&MobileBladeObserverContract.VersionFor(BladeRootEnduranceDefinitions.Jiaye)==2,"old GloveGroup exact v2 remains unchanged");
 Check(BladeRootEnduranceDefinitions.All.Count==13&&BladeRootEnduranceDefinitions.All.All(MobileBladeObserverContract.IsDefinitionValid)&&
  BladeRootEnduranceDefinitions.All.Count(MobileBladeObserverContract.RequiresCompleteCapability)==9,"closed13 shape with exactly nine Complete-v3 additions");
 string observerLedger=Json(host.Store.State.MobileTumoCasts![characters[1]]),observerRng=Json(host.Store.State.MobileBladeRootCombats![characters[1]]);
 host.Store.AfterWholeTransitionReplace=AuditCommit;
 RunDefinition(BladeRootEnduranceDefinitions.Tumo,false);
 RunDefinition(BladeRootEnduranceDefinitions.Wuchang,false);
 RunDefinition(BladeRootEnduranceDefinitions.Damo,false);
 RunDefinition(BladeRootEnduranceDefinitions.Daxumi,false);
 RunDefinition(BladeRootEnduranceDefinitions.Fuhu,false);
 RunDefinition(BladeRootEnduranceDefinitions.Wuchang,true);
 var oldEvents=retiredEvents.ToArray();
 active=1;int reenterStart=Wire().Observations.Count;Enter(true);MoveToTarget();BothKnown();
 Check(oldEvents.All(e=>!Client().CurrentBladeObserverEvent(e))&&!Wire().Observations.Skip(reenterStart).Any(p=>!p.Upload&&p.Packet.Opcode is 2964 or 2965 or 193 or 194 or 195 or 176 or 197),"observer reentry retires old scope and receives no root replay");
 active=0;
 host.Store.AfterWholeTransitionReplace=null;
 Check(Ledger().Casts.Count==6&&Ledger().Casts.Select(c=>c.SourceSkillId).SequenceEqual(new int?[]{2359,28,31,41,46,28})&&
  Ledger().Casts.All(c=>c.Status=="resolved")&&Ledger().Casts.Sum(c=>c.MpBefore-c.MpAfter)==35&&Ledger().Casts.Sum(c=>c.GasCost)==2&&
  MobileTumoDemoPolicy.Gas(host.Store.State,characters[0])!.Current==8,"exact six roots/35MP/twoGas with natural hit or miss");
 Check(Json(host.Store.State.MobileTumoCasts![characters[1]])==observerLedger&&Json(host.Store.State.MobileBladeRootCombats![characters[1]])==observerRng,
  "observer persisted cast/Gas and both RNG streams unchanged over real two-client chain");
 Check(auditStages["accepted"]==6&&auditStages["impact"]==9&&auditStages["ended"]==6&&audits==168,"each actual accepted impact and end audited once within same commit gate");
 Check(!wires.Any(w=>w!.Observations.Any(p=>!p.Upload&&p.Packet.Opcode==171)),"no live death claimed in this bounded highHP chain");
 Console.WriteLine("AUDITS "+Json(new{audits,auditStages,accepted=Ledger().Casts.Count,owner=characters[0],observer=characters[1]}));
 Console.WriteLine($"FINALPASS {checks} plus {audits} same-gate checks; sealed13 observer contract with six branch-representative real two-client roots, dual-ordinal and nonzero chant, both85, observer leave/reenter, owner-only resources and RNG; no live death claim");
}
catch
{
 Console.WriteLine("PUBLIC_DIAGNOSTIC "+Json(new{active,phases=clients.Select(c=>new{c.Phase,c.Failure,c.ScopeEpoch,map=c.EnteredMap?.InstanceGuid.MapId,state=c.BladeRootEnduranceState is{} s?new{s.Status,s.Code,s.NextCastSequence,s.PendingCastSerial,s.Gas}:null,events=c.BladeObserverEvents.Select(e=>new{e.Kind,e.Start.CastSerial,e.Start.CastInstance}).TakeLast(8).ToArray()}).ToArray()}));throw;
}
finally
{
 host.Store.AfterWholeTransitionReplace=null;foreach(var c in clients)c.Disconnect();
 try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{foreach(var w in wires)w?.Dispose();foreach(var c in clients)c.Dispose();}
}
