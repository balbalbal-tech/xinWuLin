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
if(args.Length is <3 or >6)throw new ArgumentException("source-root original-maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;uint character=0,targetUid=28733;
EventHandler<System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs> observedError=(_,e)=>
{
 if(e.Exception is InvalidDataException or InvalidOperationException or ProtocolException&&(e.Exception.Message.StartsWith("mobile_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("support_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("root_medicine_",StringComparison.Ordinal)))
 {Console.WriteLine("OBSERVED_EXCEPTION "+e.Exception.Message+" "+e.Exception.StackTrace);}
};
AppDomain.CurrentDomain.FirstChanceException+=observedError;


void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("CLI");
var projection=options.Projection;MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootEndurance:true);
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer NewHost()
{var value=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));value.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);return value;}
var host=NewHost();BladeRootWireProbe? wire=null;
MobileBootstrapClient NewClient()=>new(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootEndurance:true);
using var ownerClient=NewClient();using var observerClient=NewClient();var client=ownerClient;
BladeRootWireProbe? ownerWire=null,observerWire=null;uint ownerId=0,observerId=0;
AuthRequest? observedAuth=null;host.BeforeHandle=p=>{if(p.Opcode==Op.AuthRegister)observedAuth=WireJson.Decode<AuthRequest>(p.Payload);};
long lastPump=Stopwatch.GetTimestamp();string username="blade"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
var sourceMpCredits=new Dictionary<uint,int>();var sourceMpSteps=new List<object>();uint pendingHeartbeat=0;NewMobileResourceState? pendingResource=null;
void FlushHeartbeat()
{
 if(pendingHeartbeat==0||pendingResource is null)return;
 uint id=pendingHeartbeat;var before=pendingResource;pendingHeartbeat=0;pendingResource=null;
 var result=host.MobileLastMetricHeartbeatResult??throw new Exception("missing actual source return");
 if(result.Heartbeat.Disposition!=FiniteHeartbeatDisposition.SourceReturned||result.Heartbeat.BoundaryPc!=0x5aaec4)throw new Exception("actual source heartbeat not returned");
 var after=result.Snapshot.Resources;int delta=after.Mp-before.Mp;
 if(delta<0)throw new Exception("unexpected idle mana debit");
 if(delta!=0){sourceMpCredits[id]=checked(sourceMpCredits.GetValueOrDefault(id)+delta);sourceMpSteps.Add(new{character=id,sourceBoundary="SourceReturned/0x5aaec4",before,after,delta});Console.WriteLine("ACTUAL_IDLE_MP "+Json(sourceMpSteps[^1]));}
}
host.BeforeMobileMetricHeartbeatForTest=id=>{FlushHeartbeat();var held=owners[id];pendingHeartbeat=id;pendingResource=held.Registry.CaptureMetric(held.Handle).Resources;};
host.AfterLifecycleTickBoundaryForTest=FlushHeartbeat;
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual()
{lock(Gate()){var owner=owners[character];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return(owner.Registry.CaptureMetric(owner.Handle).State,owner.Registry.InspectMetricQueue(owner.Handle),owner.Registry.IsMetricSpatialTransferReady(owner.Handle));}}
bool ActualIdle(){var a=Actual();return !a.State.Moving&&a.Queue.PendingCount==0&&a.Queue.RouteToken is null&&a.Ready;}
void Until(Func<bool> done,string label,int seconds=20)
{
 long until=Environment.TickCount64+seconds*1000;
 while(true)
 {
  long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(lastPump,now).TotalSeconds;lastPump=now;ownerClient.Pump();ownerClient.AdvanceRepeated(dt);observerClient.Pump();observerClient.AdvanceRepeated(dt);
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
void Equip(uint type)
{
 Until(()=>!client.BladeRootEndurancePending,"fresh equipment owner state");
 var equipment=client.EquipmentState!;long seq=client.BladeRootEnduranceState!.StateSequence;
 if(equipment.Items.SingleOrDefault(i=>i.Storage==0&&i.Slot==10)?.TypeId==type)return;
 Check(client.RequestEquipment(equipment,equipment.Items.Single(i=>i.TypeId==type)),"actual98 equip "+type);
 Until(()=>!equipment.Busy&&client.BladeRootEnduranceState is{Weapon:{Approved:true} w}&&w.Type==type&&client.BladeRootEnduranceState.StateSequence>seq,"actual equipment qualification "+type);
}
NewMobileResourceState Resources(){lock(Gate()){var o=owners[character];return o.Registry.CaptureMetric(o.Handle).Resources;}}
string Json(object value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
void CaptureWire(string label)
{
 if(wire is null)return;Directory.CreateDirectory(output);
 File.WriteAllLines(Path.Combine(output,label+"-wire.jsonl"),wire.Observations.Where(p=>p.Packet.Opcode is 102 or 187 or 188 or 193 or 194 or 195 or 176 or 197 or 47 or 49 or 98 or 100 or 2961 or 2964 or 2965 or 417 or 2967 or 2968 or 2969)
  .Select(p=>JsonSerializer.Serialize(new{p.Upload,p.Timestamp,p.Packet.Opcode,payloadBase64=Convert.ToBase64String(p.Packet.Payload)})));
}
void NewCharacter(bool supply)
{
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="新技"+Guid.NewGuid().ToString("N")[..6],AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"ordinary fresh character creation");character=created.CharacterId;
 Check(Ledger().PlayerSkillExtensionPolicyId is null&&Ledger().PlayerSkillExtensionSha256 is null&&Ledger().PlayerSkillBatch2PolicyId is null&&Ledger().PlayerWeaponSkillPolicyId is null&&Ledger().Gas==10&&ResourcesForStored().Mp==100,"fresh grants unchanged and no extension activation");
 Enter(true);Check(client.BladeRootEnduranceState!.ActionCatalogVersion==36&&client.BladeRootEnduranceState.Definitions!.Length==24&&client.BladeRootEnduranceState.Definitions!.Take(13).Select(d=>d.DefinitionId).SequenceEqual(BladeRootCombatDefinitions.Catalog18All.Select(d=>d.DefinitionId)),"wire catalog retains frozen13 prefix");
 Equip(1001);if(supply){WalkTo(74.416f,78.4823f);Refresh();
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(24849,10)) is not null,"actual ordinary supplier known");
 Check(client.TryOpenRootWeaponSupply(24849),"real NPC24849 stopped2m menu");Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value?.CanGrant==true,"actual ordinary supply menu");
 Check(Ledger().PlayerWeaponSkillPolicyId is null&&client.EquipmentState!.Items.Count==3,"state/open no inventory or skill marker");
 Check(client.TryGrantRootWeapons(),"explicit ordinary pair grant");Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value?.HasExtension==true,"durable pair receipt");
 Until(()=>!client.BladeRootEndurancePending,"fresh postgrant original qualification");
 Check(client.EquipmentState!.Items.Count==5&&host.Store.State.MobileTumoWeapons![character].RootWeaponExtension is not null&&Ledger().PlayerWeaponSkillPolicyId is null,"actual inventory5 independent from skill activation");
 Equip(1009);Equip(1006);Equip(1001);}var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} t&&client.IsBladeRootEnduranceTarget(t),"same known target");var npc=host.CaptureOrdinaryCreature(8,targetUid);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 StoredMobileMetricResources ResourcesForStored()=>host.Store.State.MobileMetricRecords[character].Resources;
}
void SelectOwner(){client=ownerClient;wire=ownerWire;character=ownerId;}
void SelectObserver(){client=observerClient;wire=observerWire;character=observerId;}
void KnownPair()
{
 SelectOwner();Until(()=>observerClient.CanUseBladeObserverComplete&&observerClient.RemotePlayerScope?.Registry.FindController(ownerClient.HeroGuid) is{}&&observerClient.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{}&&!observerClient.BladeRootEndurancePending,"observer knows current owner and target creation");
}
StoredMobileTumoCast CastObserved(int display,uint weapon,bool cancel=false,bool retireObserver=false)
{
 SelectOwner();Equip(weapon);Refresh();KnownPair();
 Until(()=>observerClient.RemotePlayerScope!.Registry.FindController(ownerClient.HeroGuid)!.Snapshot().Body is PlayerCreateBody body&&body.Player.VisibleEquipment.SingleOrDefault(e=>e.Slot==10)?.Item.TypeId==weapon,"actual417 visible equipment before public root");
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is {} current&&!current.Snapshot().Body.Unit.IsDead&&client.CanCastBladeRootEndurance(current,display),"owner current alive target ready "+display);
 int begin=observerWire!.Observations.Count,ordinal=Ledger().Casts.Count,mp,creditBefore;lock(Gate()){mp=Resources().Mp;creditBefore=sourceMpCredits.GetValueOrDefault(ownerId);}long eventBefore=observerClient.BladeObserverEvents.LastOrDefault()?.Sequence??0;
 Check(client.TryCastBladeRootEndurance(Target(),display),"actual owner187 "+display);
 // The566ms primary is shorter than a second client's round trip under load.
 // Queue a normal owner47 directly after the actual187; still require observed
 // accepted start/193, and prove upload ordering before declaring cancellation.
 if(cancel){var pos=client.RepeatedPath!.Motion.Position;Check(client.RequestRepeatedPath(new(pos.X+.35f,0,pos.Z)),"actual owner47 cancels observed root "+display);}
 Until(()=>observerWire.Observations.Skip(begin).Any(p=>!p.Upload&&p.Packet.Opcode==2964)&&observerClient.BladeObserverEvents.Any(e=>e.Sequence>eventBefore&&e.Kind==MobileTumoDemoEventKind.Chant),"actual2964 then193 observed "+display);
 var start=observerWire.Observations.Skip(begin).First(p=>!p.Upload&&p.Packet.Opcode==2964).Packet.Json<MobileBladeObserverStart>();
 Check(start.ObserverCharacterId==observerId&&start.CasterUid==ownerId&&start.Definition!.DisplaySkillId==display&&MobileBladeObserverContract.IsStartValid(start)&&start.PolicyId==MobileBladeObserverContract.PolicyIdFor(start.Definition)&&start.PolicyVersion==MobileBladeObserverContract.VersionFor(start.Definition),"exact same-known public start identity and source-specific capability "+display);
 Check(display==11793?MobileBladeObserverContract.RequiresCompleteCapability(start.Definition)&&start.PolicyId==MobileBladeObserverContract.CompletePolicyId&&start.PolicyVersion==MobileBladeObserverContract.CompleteVersion:start.Definition!.SourceSkillId==35&&!MobileBladeObserverContract.RequiresCompleteCapability(start.Definition)&&start.PolicyId==MobileBladeObserverContract.PolicyId&&start.PolicyVersion==MobileBladeObserverContract.Version,"107 requires exact Complete while legacy35 retains exact version1 observer "+display);
 if(display==11793)Check(!MobileBladeObserverContract.IsStartValid(start with{Definition=start.Definition! with{ConfigurationDigest=MobileBawangRootContract.Sha256}})&&!MobileBladeObserverContract.IsStartValid(start with{Definition=start.Definition! with{ConfigurationDigest=new string('A',64)}}),"actual captured2964 rejects known foreign-world and forged64hex without mutating incoming queue");
 MobileBladeObserverEvent? oldEvent=null;object? oldTarget=null;
 if(retireObserver)
 {
  oldEvent=observerClient.BladeObserverEvents.Last(e=>e.Sequence>eventBefore);oldTarget=oldEvent.TargetCreation;
  SelectObserver();Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual observer leaves pending root scope");Enter(true);KnownPair();
  Check(!observerClient.CurrentBladeObserverEvent(oldEvent)&&!ReferenceEquals(observerClient.OrdinaryScope!.Registry.FindController(ObjGuid.Create(targetUid,10))!.CreationIdentity,oldTarget),"observer scope/new target lifetime rejects retained old event");
 }
 SelectOwner();Until(()=>Ledger().Casts.Count==ordinal+1&&Ledger().Casts[^1].Status!="pending"&&!client.BladeRootEndurancePending,"owner terminal "+display);
 var receipt=Ledger().Casts[^1];
 if(display==11793)Check(host.Store.State.MobileTumoWorld is{Version:50,Policy:MobileBladeRootEnduranceContract.RuntimeMode} world&&world.Sha256==MobileBladeRootCombatPolicy.EnduranceHash&&receipt.BawangSnapshot is{} own&&own.Attributes.WorldPolicy==world.Policy&&own.Attributes.WorldHash==world.Sha256&&receipt.ConfigurationDigest==MobileBawangRootContract.EnduranceSha256&&receipt.TargetUid==targetUid&&targetUid!=28732,"real endurance50 captured source producer and target bound, not receiver-only permission");
 else Check(receipt.SourceSkillId==35&&receipt.GasBefore is {} gasBefore && receipt.GasAfter is {} gasAfter && gasBefore.Current-gasAfter.Current==1&&receipt.BawangSnapshot is null,"old endurance Luohan still actual Gas1 no Bawang snapshot");
 lock(Gate())
 {
  int credits=sourceMpCredits.GetValueOrDefault(ownerId)-creditBefore,live=Resources().Mp,cost=display==11069?0:4;
  Check(receipt.MpBefore-receipt.MpAfter==cost&&live==mp-cost+credits,"actual owner one cost plus separately witnessed source idle MP "+display);
  Console.WriteLine("OBSERVER_MP_CONSERVATION "+Json(new{display,before=mp,receipt.MpBefore,receipt.MpAfter,live,sourceIdleCredits=credits}));
 }
 if(!retireObserver)
 {
  Until(()=>observerClient.BladeObserverEvents.Any(e=>e.Sequence>eventBefore&&e.Kind==MobileTumoDemoEventKind.Stop),"actual observer197 "+display);
  var events=observerClient.BladeObserverEvents.Where(e=>e.Sequence>eventBefore).ToArray();var packets=observerWire.Observations.Skip(begin).Where(p=>!p.Upload&&p.Packet.Opcode is 2964 or 193 or 194 or 195 or 2965 or 176 or 197).ToArray();
  var own=packets.Where(p=>p.Packet.Opcode!=176||MobileWorldCodec.DecodeUnitHurt(new(176,p.Packet.Payload)).Attacker==ownerClient.HeroGuid).ToArray();
  Check(!observerWire.Observations.Skip(begin).Any(p=>!p.Upload&&p.Packet.Opcode==188),"observer never receives owner188 "+display);
  Check(events.All(e=>e.Start.PublicationId==start.PublicationId&&e.Caster.Guid==ownerClient.HeroGuid&&e.Target.Guid==Target().Guid),"events share actual publication and current caster target "+display);
  if(cancel)
  {
   Console.WriteLine("OBSERVER_CANCEL "+Json(new{display,receipt.Status,primary=receipt.RootImpact is not null,kinds=events.Select(e=>e.Kind.ToString()).ToArray(),wire=own.Select(p=>p.Packet.Opcode).ToArray()}));
   var submitted=ownerWire.Observations.Where(p=>p.Upload&&p.Packet.Opcode is 187 or 47).TakeLast(2).Select(p=>p.Packet.Opcode).ToArray();
   if(!submitted.SequenceEqual(new ushort[]{187,47}))throw new Exception("actual owner187 then47 order required, no injected cancellation");
   Check(receipt.Status=="cancelled"&&receipt.RootImpact is null&&events[0].Kind==MobileTumoDemoEventKind.Chant&&events[^1].Kind==MobileTumoDemoEventKind.Stop&&events[^1].IsCanceled&&events.Skip(1).SkipLast(1).All(e=>e.Kind==MobileTumoDemoEventKind.Channel)&&events.Count(e=>e.Kind==MobileTumoDemoEventKind.Channel)<=1&&!own.Any(p=>p.Packet.Opcode is 195 or 2965 or 176),"actual47 observer197 cancels without fake damage "+display);
   ulong token=Actual().Queue.LastToken;Until(()=>ActualIdle()&&client.RepeatedPath is{ActiveOperation:null,CanClick:true,Motion.Moving:false}&&client.MovementWritesCompleted,"actual cancellation movement settles");
  }
  else
  {
   Check(own.Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{2964,193,194,195,2965,176,197}),"real observer start193194195 witness176197 ordered "+display);
   var impact=own.Single(p=>p.Packet.Opcode==2965).Packet.Json<MobileBladeObserverImpact>();var trace=receipt.RootImpact!.Trace;
   Check(MobileBladeObserverContract.IsImpactValid(impact,start)&&impact.Witness!.Damage==trace.Damage&&impact.Witness.HpAfter==trace.HpAfter&&events.Single(e=>e.Kind==MobileTumoDemoEventKind.Hurt).Damage==trace.Damage,"observer witness and actual owner settlement agree "+display);
   Check(!MobileBladeObserverContract.IsImpactValid(impact with{CasterCreationGeneration=impact.CasterCreationGeneration+1},start)&&!MobileBladeObserverContract.IsImpactValid(impact with{Witness=impact.Witness! with{TargetCreationGeneration=impact.Witness!.TargetCreationGeneration+1}},start),"exact actual-start contract rejects foreign caster/target generations "+display);
  }
 }
 else
 {
  long end=Environment.TickCount64+1700;Until(()=>Environment.TickCount64>=end,"retired observer past root stop");
  Check(!observerClient.BladeObserverEvents.Any(e=>e.Start.PublicationId==start.PublicationId)&&!observerClient.CurrentBladeObserverEvent(oldEvent!),"new scope cannot resume retired publication "+display);
 }
 return receipt;
}

void VerifyActualLiveAndRetiredWorldGate()
{
 Refresh();
 // This real saved 2961 is observed from the socket. The following mutations
 // exercise receiver methods only, never the server or incoming packet queue.
 var captured=wire!.Observations.Last(p=>!p.Upload&&p.Packet.Opcode==2961&&p.Packet.Json<MobileTumoDemoState>() is{Saved:true,RootImpact:null}).Packet.Json<MobileTumoDemoState>();
 const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
 var live=typeof(MobileBootstrapClient).GetMethod("ValidateTumoDemoState",flags)!;
 var retired=typeof(MobileBootstrapClient).GetMethod("TryDrainRetiredTumoPacket",flags)!;
 var prefix=typeof(MobileBootstrapClient).GetField("_tumoRetiredPrefix",flags)!;
 bool Live(MobileTumoDemoState state){try{live.Invoke(client,[state]);return true;}catch(TargetInvocationException e)when(e.InnerException is InvalidDataException){return false;}}
 MobileTumoDemoState Swap(string digest)=>captured with{Definitions=captured.Definitions!.Select(d=>d.SourceSkillId==107?d with{ConfigurationDigest=digest}:d).ToArray()};
 Check(Live(captured),"receiver actual captured2961 live control accepted");
 Check(!Live(Swap(MobileBawangRootContract.Sha256))&&!Live(Swap(new string('A',64))),"receiver live rejects other known world and forged64hex");
 string request=client.SendControl(Op.CharacterLeave,new EmptyRequest());
 Check(client.Phase==MobileBootstrapPhase.Leaving&&prefix.GetValue(client) is not null,"actual CharacterLeave creates production retired prefix before Pump");
 bool Drain(MobileTumoDemoState state)=>(bool)retired.Invoke(client,[new Jianxia2.Shared.Packet(MobileTumoDemoOp.State,WireJson.Encode(state))])!;
 object held=prefix.GetValue(client)!;
 var legal=captured with{RequestId=""};
 Check(Drain(legal)&&ReferenceEquals(held,prefix.GetValue(client)),"retired receiver same-world real2961 control leaves prefix unchanged");
 Check(!Drain(Swap(MobileBawangRootContract.Sha256) with{RequestId=""})&&ReferenceEquals(held,prefix.GetValue(client)),"retired receiver known foreign-world digest rejected unchanged");
 Check(!Drain(Swap(new string('A',64)) with{RequestId=""})&&ReferenceEquals(held,prefix.GetValue(client)),"retired receiver arbitrary64hex rejected unchanged");
 ActionResult? reply=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var v))if(v.RequestId==request)reply=(ActionResult)v.Value;return reply is not null;},"real leave reply after receiver negatives");
 Check(reply!.Success,"actual leave completes after isolated receiver negatives");
}


try
{
 host.StartAsync().GetAwaiter().GetResult();ownerWire=new(host.Port);wire=ownerWire;
 Check(ownerClient.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"owner actual TCP");Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,"owner actual registration");NewCharacter(true);ownerId=character;
 observerWire=new(host.Port);client=observerClient;wire=observerWire;
 Check(observerClient.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"observer actual TCP");Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="watch"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")}).Success,"observer actual registration");NewCharacter(false);observerId=character;KnownPair();
 CastObserved(11069,1005);
 Check(Ledger().BawangPolicyId is null,"old endurance28 root does not activate new107 marker");
 CastObserved(11793,1005,true);CastObserved(11793,1005);
 SelectObserver();CaptureWire("observer");SelectOwner();CaptureWire("owner");
 VerifyActualLiveAndRetiredWorldGate();
 string exact;ValueTask stopping;
 // Snapshot and invoke real shutdown in one reentrant Host gate transaction.
 // DisposeAsync synchronously marks _disposed before its first await. Never
 // await it while holding this gate: peer/loop completion needs the same gate.
 lock(Gate()){exact=Json(host.Store.State);ownerClient.Disconnect();stopping=host.DisposeAsync();}
 // Diagnostic only. These complete projections stay local and must never be
 // included in any public/private evidence package because they contain test accounts.
 File.WriteAllText(Path.Combine(output,"cold-before-stop.private.json"),exact);
 stopping.AsTask().GetAwaiter().GetResult();
 string afterStop;lock(Gate())afterStop=Json(host.Store.State);
 File.WriteAllText(Path.Combine(output,"cold-after-stop.private.json"),afterStop);
 File.Copy(Path.Combine(save,"business-world.json"),Path.Combine(output,"cold-durable-stop.private.json"));
 ownerWire.Dispose();ownerWire=null;observerWire!.Dispose();observerWire=null;wire=null;
 host=NewHost();string afterLoad;lock(Gate())afterLoad=Json(host.Store.State);
 File.WriteAllText(Path.Combine(output,"cold-after-load.private.json"),afterLoad);
 var durableState=JsonSerializer.Deserialize<OnlineState>(File.ReadAllText(Path.Combine(output,"cold-durable-stop.private.json")),BusinessStore.Json)??throw new InvalidDataException("diagnostic_durable_state_missing");
 Check(afterStop==Json(durableState),"diagnostic fully stopped memory equals complete durable typed state");
 Check(afterLoad==afterStop,"diagnostic cold constructor equals complete fully stopped state");
 // Preserve the original strict assertion; no field filtering or runtime changes.
 Check(afterLoad==exact,"new observer-capable Host cold preserves all actual source receipts and costs");
 File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,checks,sourceSkills=new[]{107},transport="two production clients with actual NEW Host TCP; no incoming frame or state substitution",world50=true,exactActualEnduranceWitness=true,oldEnduranceRootStillWorks=true,actualTargetRespawn=false,actualSourceIdleMpSteps=sourceMpSteps,originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine("FINALPASS BAWANG_ENDURANCE_OBSERVER_TCP "+checks);
}

catch(Exception ex)
{
 Directory.CreateDirectory(output);CaptureWire("failure");if(observerWire is not null){wire=observerWire;CaptureWire("failure-observer");}File.WriteAllText(Path.Combine(output,"failure.txt"),ex.ToString());
 Console.WriteLine("FAILURE_STATE "+Json(new{phase=client.Phase.ToString(),client.Failure,client.BladeRootEnduranceError,state=client.BladeRootEnduranceState,medicine=client.RootMedicine,casts=character==0?null:Ledger()}));throw;
}
finally{AppDomain.CurrentDomain.FirstChanceException-=observedError;ownerClient.Disconnect();observerClient.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{ownerWire?.Dispose();observerWire?.Dispose();}}
internal sealed class HostDisposer(BusinessServer host):IDisposable {public BusinessServer Host=>host;public void Dispose()=>host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
