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
 Until(()=>clients.All(c=>c.CanUseBladeObserver&&c.CanUseBladeObserverGloveGroup)&&
  clients[0].RemotePlayerScope?.Registry.FindController(ObjGuid.Create(characters[1],11)) is not null&&
  clients[1].RemotePlayerScope?.Registry.FindController(ObjGuid.Create(characters[0],11)) is not null,"both current remote82 and observer capability");
 var remote=clients[1].RemotePlayerScope!.Registry.FindController(ObjGuid.Create(characters[0],11))!;
 Until(()=>remote.Snapshot().Body is PlayerCreateBody p&&p.Player.VisibleEquipment.SingleOrDefault(i=>i.Slot==10)?.Item.TypeId==1005,"remote committed417 true glove");
 Check(!clients[1].BladeRootEndurancePending&&clients[1].BladeRootEnduranceState is{NextCastSequence:1,Gas.Current:10},"observer has no local owner cast or resource change");
}
void ReadyGlove(MobileBladeActionDefinition definition)
{
 active=0;Refresh();var last=Ledger().Casts.LastOrDefault(c=>c.DefinitionId==definition.DefinitionId&&c.ConfigurationDigest==definition.ConfigurationDigest);
 while(last?.CooldownReadyAtMs is{} due&&Current().ServerTimeMs<due)
 {
  long wait=due-Current().ServerTimeMs;long anchor=Stopwatch.GetTimestamp();
  Until(()=>Stopwatch.GetElapsedTime(anchor).TotalMilliseconds>=wait,"same server deadline wake",5);Refresh();
 }
 Until(()=>Client().CanCastBladeRootEndurance(Target(),definition.DisplaySkillId),"current glove definition ready");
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
  b.Casts.Count==a.Casts.Count&&b.Casts.Count>0&&a.Casts[^1].RootImpact is null&&b.Casts[^1].RootImpact is not null?"impact":
  b.Casts.Count==a.Casts.Count&&b.Casts.Count>0&&a.Casts[^1].Status=="pending"&&b.Casts[^1].Status!="pending"?"ended":null;
 if(stage is null)return;
 audits+=LuohanObserverReceiptChecks.CheckTransition(before,after,characters[0],characters[1],stage);auditStages[stage]++;
}
StoredMobileTumoCast RunGlove(MobileBladeActionDefinition definition,bool observerLeaves)
{
 ReadyGlove(definition);int count=Ledger().Casts.Count,ownerBegin=Wire().Observations.Count,observerBegin=wires[1]!.Observations.Count;
 var target0=clients[0].OrdinaryScope!.Registry.FindController(ObjGuid.Create(targetUid,10))!;
 var target1=clients[1].OrdinaryScope!.Registry.FindController(ObjGuid.Create(targetUid,10))!;
 long health0=target0.AppliedHealthMessages,health1=target1.AppliedHealthMessages;
 Check(Client().TryCastBladeRootEndurance(Target(),definition.DisplaySkillId),"actual owner187 source"+definition.SourceSkillId);
 Until(()=>wires[1]!.Observations.Skip(observerBegin).Any(p=>!p.Upload&&p.Packet.Opcode==193)&&clients[1].BladeObserverEvents.Any(e=>e.Kind==MobileTumoDemoEventKind.Chant&&e.Start.CastSerial==Ledger().Casts[^1].Serial),"actual observer2964/193");
 var start=wires[1]!.Observations.Skip(observerBegin).Single(p=>!p.Upload&&p.Packet.Opcode==2964).Packet.Json<MobileBladeObserverStart>();
 Check(MobileBladeObserverContract.IsStartValid(start)&&start.CasterUid==characters[0]&&start.ObserverCharacterId==characters[1]&&
  start.Definition==definition&&start.PolicyId==MobileBladeObserverContract.GloveGroupPolicyId&&start.PolicyVersion==MobileBladeObserverContract.GloveGroupVersion&&start.CastInstance==((ulong)characters[0]<<32|checked((uint)Ledger().Casts[^1].Sequence)),"public start exact two-owner/current-target/full-definition identity");
 Check(!MobileBladeObserverContract.IsStartValid(start with{PolicyId=MobileBladeObserverContract.PolicyId,PolicyVersion=MobileBladeObserverContract.Version}),"new group cannot borrow old35-only public policy");
 var heldEvent=clients[1].BladeObserverEvents.Last(e=>e.Start.PublicationId==start.PublicationId);
 if(observerLeaves)
 {
  retiredEvents.AddRange(clients[1].BladeObserverEvents);
  active=1;Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"observer actual Leave after193");
  Check(!Client().CurrentBladeObserverEvent(heldEvent)&&!Client().CanUseBladeObserver,"observer scope departure immediately retires held public event");active=0;
 }
 Until(()=>Ledger().Casts.Count==count+1&&Ledger().Casts[^1].Status=="resolved"&&!Client().BladeRootEndurancePending,"owner normal197 independent of observer lifetime");
 var rootCast=Ledger().Casts[^1];var impact=rootCast.RootImpact??throw new Exception("missing owner impact");
 Check(rootCast.SourceSkillId==definition.SourceSkillId&&rootCast.GasCost==definition.Requirement!.Amount&&rootCast.GasBefore!.Current-rootCast.GasAfter!.Current==definition.Requirement.Amount&&rootCast.MpBefore==rootCast.MpAfter&&rootCast.FollowupImpact is null,"one owner accepted exact glove Gas cost and single primary");
 var ownerPackets=wires[0]!.Observations.Skip(ownerBegin).Where(p=>!p.Upload).ToArray();
 Check(ownerPackets.Where(p=>p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{188,193,194,195,176,197}),"owner original ordered native sequence unchanged");
 var observerPackets=wires[1]!.Observations.Skip(observerBegin).Where(p=>!p.Upload).ToArray();
 Check(!observerPackets.Any(p=>p.Packet.Opcode==188)&&observerPackets.Where(p=>p.Packet.Opcode==2961).All(p=>p.Packet.Json<MobileTumoDemoState>() is{RootImpact:null,NextCastSequence:1,PendingCastSerial:0,Gas.Current:10}),"observer receives no private accepted or impact state");
 if(observerLeaves)
 {
  Check(observerPackets.Where(p=>p.Packet.Opcode is 2964 or 193 or 194 or 195 or 2965 or 176 or 197).Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{2964,193,194}),"observer departure before195 prevents late public impact and stop");
  Check(impact.ResolvedMs>rootCast.AcceptedMs&&rootCast.Status=="resolved","owner still commits actual primary after observer left");
 }
 else
 {
  Until(()=>clients[1].BladeObserverEvents.Any(e=>e.Start.PublicationId==start.PublicationId&&e.Kind==MobileTumoDemoEventKind.Stop),"observer consumes normal197");
  observerPackets=wires[1]!.Observations.Skip(observerBegin).Where(p=>!p.Upload).ToArray();
  Check(observerPackets.Where(p=>p.Packet.Opcode is 2964 or 193 or 194 or 195 or 2965 or 176 or 197).Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{2964,193,194,195,2965,176,197}),"observer exact public authorization/native sequence");
  var proof=observerPackets.Single(p=>p.Packet.Opcode==2965).Packet.Json<MobileBladeObserverImpact>();
  Check(MobileBladeObserverContract.IsImpactValid(proof,start)&&proof.Witness!.Damage==impact.Trace.Damage&&proof.Witness.HpAfter==impact.Trace.HpAfter,
   "observer witness is the one real committed owner impact");
  var native=observerPackets.Single(p=>p.Packet.Opcode==176).Packet.Payload;
  Check(native.SequenceEqual(ownerPackets.Single(p=>p.Packet.Opcode==176).Packet.Payload),"both actual176 byte-identical");
  var events=clients[1].BladeObserverEvents.Where(e=>e.Start.PublicationId==start.PublicationId).ToArray();
  Check(events.Select(e=>e.Kind).SequenceEqual(new[]{MobileTumoDemoEventKind.Chant,MobileTumoDemoEventKind.Channel,MobileTumoDemoEventKind.Cast,MobileTumoDemoEventKind.Hurt,MobileTumoDemoEventKind.Stop})&&
   events.Single(e=>e.Kind==MobileTumoDemoEventKind.Hurt).Damage==impact.Trace.Damage&&events.All(clients[1].CurrentBladeObserverEvent),"real remote consumer exact one root and one damage event");
  Until(()=>target0.AppliedHealthMessages>health0&&target1.AppliedHealthMessages>health1,"existing actual85 reaches both known target entries");
  Check(wires[0]!.Observations.Skip(ownerBegin).Any(p=>!p.Upload&&p.Packet.Opcode==85&&new PacketReader(p.Packet.Payload).Guid()==ObjGuid.Create(targetUid,10))&&
   wires[1]!.Observations.Skip(observerBegin).Any(p=>!p.Upload&&p.Packet.Opcode==85&&new PacketReader(p.Packet.Payload).Guid()==ObjGuid.Create(targetUid,10)),"both TCP streams receive original targetHP85");
 }
 Console.WriteLine("OBSERVER_ROOT "+Json(new{rootCast.Sequence,rootCast.Serial,rootCast.GasBefore,rootCast.GasAfter,rootCast.RootImpact,observerLeaves,start.PublicationId,start.CasterCreationGeneration,start.TargetCreationGeneration,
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
  Check(auth.Success&&auth.BladeRootObserverAccepted&&auth.BladeRootObserverGloveGroupAccepted&&auth.BladeRootEnduranceAccepted,"exact negotiated base and GloveGroup observer caps "+active);
  var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=active==0?"拳腿施法者":"拳腿观察者",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
  Check(created.Accepted&&created.Saved,"real separate character created "+active);characters[active]=created.CharacterId;Enter(true);
  Check(Current().ActionCatalogVersion==18&&Ledger().Version==50&&Current().Gas is{Current:10,Revision:1},"existing catalog18/world50/Gas10 "+active);
  if(active==0)SelectEquipment(1005);
  var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);MoveToTarget();
 }
 active=0;BothKnown();CheckHealthPolicy();
 Check(MobileBladeObserverContract.PolicyIdFor(BladeRootEnduranceDefinitions.Luohan)==MobileBladeObserverContract.PolicyId&&
  MobileBladeObserverContract.VersionFor(BladeRootEnduranceDefinitions.Luohan)==1&&!MobileBladeObserverContract.RequiresGloveGroupCapability(BladeRootEnduranceDefinitions.Luohan),"old35 exact v1 policy remains unchanged");
 Check(!MobileBladeObserverContract.IsDefinitionValid(BladeRootEnduranceDefinitions.Damo)&&!MobileBladeObserverContract.IsDefinitionValid(BladeRootEnduranceDefinitions.Fuhu)&&
  !MobileBladeObserverContract.IsDefinitionValid(BladeRootEnduranceDefinitions.Daxumi),"two-impact blade and nonzero chant and other glove skills remain outside public group");
 string observerLedger=Json(host.Store.State.MobileTumoCasts![characters[1]]),observerRng=Json(host.Store.State.MobileBladeRootCombats![characters[1]]);
 host.Store.AfterWholeTransitionReplace=AuditCommit;
 RunGlove(BladeRootEnduranceDefinitions.Jiaye,false);
 RunGlove(BladeRootEnduranceDefinitions.Weituo,false);
 RunGlove(BladeRootEnduranceDefinitions.Wenshu,false);
 RunGlove(BladeRootEnduranceDefinitions.Wenshu,true);
 var oldEvents=retiredEvents.ToArray();
 active=1;int reenterStart=Wire().Observations.Count;Enter(true);MoveToTarget();BothKnown();
 Check(oldEvents.All(e=>!Client().CurrentBladeObserverEvent(e))&&!Wire().Observations.Skip(reenterStart).Any(p=>!p.Upload&&p.Packet.Opcode is 2964 or 2965 or 193 or 194 or 195 or 176 or 197),"observer reentry retires old scope and receives no root replay");
 active=0;RunGlove(BladeRootEnduranceDefinitions.Jiaye,false);
 host.Store.AfterWholeTransitionReplace=null;
 Check(Ledger().Casts.Count==5&&Ledger().Casts.Select(c=>c.SourceSkillId).SequenceEqual(new int?[]{36,38,39,39,36})&&
  Ledger().Casts.All(c=>c.Status=="resolved"&&c.MpBefore==c.MpAfter)&&Ledger().Casts.Sum(c=>c.GasCost)==8&&
  MobileTumoDemoPolicy.Gas(host.Store.State,characters[0])!.Current==2,"exact five roots/eightGas/zeroMP with natural hit or miss");
 Check(Json(host.Store.State.MobileTumoCasts![characters[1]])==observerLedger&&Json(host.Store.State.MobileBladeRootCombats![characters[1]])==observerRng,
  "observer persisted cast/Gas and both RNG streams unchanged over real two-client chain");
 Check(auditStages.Values.All(n=>n==Ledger().Casts.Count)&&audits==Ledger().Casts.Count*3*8,"each actual accepted impact and end audited once within same commit gate");
 Check(!wires.Any(w=>w!.Observations.Any(p=>!p.Upload&&p.Packet.Opcode==171)),"no live death claimed in this bounded highHP chain");
 Console.WriteLine("AUDITS "+Json(new{audits,auditStages,accepted=Ledger().Casts.Count,owner=characters[0],observer=characters[1]}));
 Console.WriteLine($"FINALPASS {checks} plus {audits} same-gate checks; source36/38/39 real two-client public sequence, both85, observer leave/reenter fences, owner-only Gas and RNG; no live death or broad13-skill sync claim");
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
