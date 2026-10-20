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
if(args.Length is <3 or >5)throw new ArgumentException("source-root original-maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;uint character=0,targetUid=28732;
Action<Exception>? diagnostic=null;
EventHandler<System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs> observedError=(_,e)=>
{
 if(e.Exception is InvalidDataException or InvalidOperationException or ProtocolException&&(e.Exception.Message.StartsWith("mobile_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("support_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("wuxiang_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("root_medicine_",StringComparison.Ordinal)))
 {Console.WriteLine("OBSERVED_EXCEPTION "+e.Exception.Message+" "+e.Exception.StackTrace);diagnostic?.Invoke(e.Exception);}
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
MobileBootstrapClient NewClient(bool observe=true)=>new(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootEndurance:true){EnableWuxiangObserver=observe};
using var ownerClient=NewClient();using var observerClient=NewClient();using var legacyClient=NewClient(false);var client=ownerClient;
var clients=new[]{ownerClient,observerClient,legacyClient};var probes=new List<(string Name,BladeRootWireProbe Probe)>();
BladeRootWireProbe? ownerWire=null,observerWire=null,legacyWire=null;uint ownerId=0,observerId=0;string ownerToken="";int ownerCharacterCount=1;
string observerUsername="watch"+Guid.NewGuid().ToString("N")[..12],observerPassword=Guid.NewGuid().ToString("N");
var authShapes=new List<object>();host.BeforeHandle=p=>{if(p.Opcode is Op.AuthRegister or Op.AuthLogin){var a=WireJson.Decode<AuthRequest>(p.Payload);authShapes.Add(new{opcode=p.Opcode,version=a.WuxiangObserverVersion,sha=a.WuxiangObserverSha256});}else if(p.Opcode==Op.AuthResume){var a=WireJson.Decode<ResumeRequest>(p.Payload);authShapes.Add(new{opcode=p.Opcode,version=a.WuxiangObserverVersion,sha=a.WuxiangObserverSha256});}};
long lastPump=Stopwatch.GetTimestamp();string username="wuxiang"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
diagnostic=error=>{if(error.Message!="wuxiang_actual_staff_required")return;lock(Gate()){foreach(var item in owners){if(!item.Value.Registry.IsLive(item.Value.Handle))continue;var m=item.Value.Registry.CaptureMetric(item.Value.Handle);Console.WriteLine("PRODUCER_REJECT_DIAGNOSTIC "+JsonSerializer.Serialize(new{character=item.Key,rootRevision=m.RootRevision,world=MobileBladeRootCombatPolicy.WorldEnabled(host.Store.State),weapon=MobileTumoEquipmentPolicy.View(host.Store.State,item.Key)}));}}};
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual()
{lock(Gate()){var owner=owners[character];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return(owner.Registry.CaptureMetric(owner.Handle).State,owner.Registry.InspectMetricQueue(owner.Handle),owner.Registry.IsMetricSpatialTransferReady(owner.Handle));}}
bool ActualIdle(){var a=Actual();return !a.State.Moving&&a.Queue.PendingCount==0&&a.Queue.RouteToken is null&&a.Ready;}
void Until(Func<bool> done,string label,int seconds=20)
{
 long until=Environment.TickCount64+seconds*1000;
 while(true)
 {
  long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(lastPump,now).TotalSeconds;lastPump=now;foreach(var c in clients){c.Pump();c.AdvanceRepeated(dt);if(c.Phase==MobileBootstrapPhase.Failed)throw new Exception("participant_failed:"+c.Failure);}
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
New_OrdinaryObject Target()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10))??throw new Exception("known Enemy absent");
void Equip(uint type)
{
 var equipment=client.EquipmentState!;long seq=client.BladeRootEnduranceState!.StateSequence;
 if(equipment.Items.SingleOrDefault(i=>i.Storage==0&&i.Slot==10)?.TypeId==type)return;
 Check(client.RequestEquipment(equipment,equipment.Items.Single(i=>i.TypeId==type)),"actual98 equip "+type);
 Until(()=>!equipment.Busy&&client.BladeRootEnduranceState is{Weapon:{Approved:true} w}&&w.Type==type&&client.BladeRootEnduranceState.StateSequence>seq,"actual equipment qualification "+type);
}
void EngageActualNpc(string label)
{
 // Test precondition only: a queued source6 request or a natural miss does not
 // establish retaliation ownership. Never edit RNG, resources or source state.
 for(int attempt=0;attempt<8;attempt++)
 {
  Until(()=>client.CanCastBladeRootBasicAttack(Target()),"real source6 retry ready");
  int begin=wire!.Observations.Count;long before;
  lock(Gate())before=host.Store.State.MobileTumoCasts![character].Casts.LastOrDefault()?.Sequence??0;
  if(!client.TryCastBladeRootBasicAttack(Target()))throw new InvalidOperationException("fixture_source6_not_sent");
  Until(()=>wire.Observations.Skip(begin).Any(p=>!p.Upload&&p.Packet.Opcode==188),"actual source6 response188");
  var response=wire.Observations.Skip(begin).First(p=>!p.Upload&&p.Packet.Opcode==188);
  if(MobileWorldCodec.DecodeSpellCastResponse(new(188,response.Packet.Payload)).Error!=0)
    throw new InvalidOperationException("fixture_source6_188_rejected_not_engaged");
  Until(()=>{lock(Gate())return host.Store.State.MobileTumoCasts![character].Casts.LastOrDefault() is{} c&&c.Sequence>before&&c.Status=="resolved"&&!client.BladeRootEndurancePending;},"real source6 durable resolved");
  lock(Gate())
  {
   var cast=host.Store.State.MobileTumoCasts![character].Casts.Last();
   var trace=cast.RootImpact?.Trace??throw new InvalidOperationException("fixture_source6_no_collision");
   if(cast.SourceSkillId!=6||cast.MpBefore!=cast.MpAfter)throw new InvalidDataException("fixture_source6_identity_cost");
   Console.WriteLine($"ACTUAL_ENGAGEMENT attempt={attempt+1} damage={trace.Damage} outcome={trace.Outcome} seedBefore={trace.SeedBefore} seedAfter={trace.SeedAfter} draws={trace.DrawCount} MP={cast.MpBefore}->{cast.MpAfter}");
   if(trace.Damage>0){Check(true,label+" after accepted resolved positive damage");return;}
   if(trace.Outcome!="miss"||trace.HitDraw.Passed||trace.DrawCount!=1||trace.FactorDraw is not null||trace.Settlement is not null)
    throw new InvalidDataException("fixture_unexpected_zero_damage_outcome");
  }
 }
 throw new InvalidOperationException("fixture_eight_legitimate_misses_no_retaliation_owner");
}
NewMobileResourceState Resources(){lock(Gate()){var o=owners[character];return o.Registry.CaptureMetric(o.Handle).Resources;}}
string Json(object? value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
StoredMobileWuxiang? Shield(){lock(Gate())return host.Store.State.MobileMetricRecords[character].Wuxiang;}
void NewCharacter(bool westMap)
{
 var c=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="无相"+Guid.NewGuid().ToString("N")[..6],AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(c.Accepted&&c.Saved,"ordinary role created");character=c.CharacterId;Enter(true);
 Check(Resources().Mp==100&&Resources().MaxMp==110,"fresh ordinary Root MP100/110");
 if(westMap){var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);}
 Equip(1010);Refresh();Until(()=>client.CanCastWuxiang,"exact staff1010 self readiness");
}
void Send(Jianxia2.Shared.Packet p)=>client.Connection.SendPacketAsync(p).GetAwaiter().GetResult();
void SelectOwner(){client=ownerClient;wire=ownerWire;character=ownerId;}
void SelectObserver(){client=observerClient;wire=observerWire;character=observerId;}
void KnownPair()
{
 SelectOwner();Until(()=>observerClient.CanUseWuxiangObserver&&observerClient.RemotePlayerScope?.Registry.FindController(ownerClient.HeroGuid) is{} remote&&
  remote.Snapshot().Body is PlayerCreateBody b&&b.Player.VisibleEquipment.SingleOrDefault(i=>i.Slot==10)?.Item.TypeId==1010&&
  ownerClient.RemotePlayerScope?.Registry.FindController(observerClient.HeroGuid) is{}&&ownerClient.EnteredMap?.InstanceGuid==observerClient.EnteredMap?.InstanceGuid,"two actual known current actor creations");
}
void FreshOwner(bool west=false)
{
 SelectOwner();if(client.Phase==MobileBootstrapPhase.InMap)Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"owner real scope leave");
 if(ownerCharacterCount==4)
 {
  ownerClient.Disconnect();ownerWire=new(host.Port);probes.Add(("owner-account"+probes.Count,ownerWire));wire=ownerWire;
  username="wuxiang"+Guid.NewGuid().ToString("N")[..12];password=Guid.NewGuid().ToString("N");
  Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"fresh local account TCP at normal four-role cap");
  var fresh=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
  Check(fresh.Success&&MobileWuxiangObserverContract.IsCapability(fresh.WuxiangObserverAcceptedVersion,fresh.WuxiangObserverSha256),"fresh account exact capability");
  ownerToken=fresh.Token;ownerCharacterCount=0;
 }
 NewCharacter(west);ownerId=character;ownerCharacterCount++;
}
(MobileWuxiangObserverStart Start,int OwnerBegin,int ObserverBegin,MobileWuxiangObserverEvent Event) BeginObserved()
{
 KnownPair();Until(()=>client.CanCastWuxiang,"owner readiness");int ob=ownerWire!.Observations.Count,wb=observerWire!.Observations.Count;
 long seq=observerClient.WuxiangObserverEvents.LastOrDefault()?.Sequence??0;
 Check(client.TryCastWuxiang(),"owner actual187 self53");
 Until(()=>Shield()?.Casts.Last().Phase==WuxiangPhase.Pending&&ownerWire.Observations.Skip(ob).Any(p=>!p.Upload&&p.Packet.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Packet.Payload)).Error==0)&&
  observerClient.WuxiangObserverEvents.Any(e=>e.Sequence>seq&&e.Opcode==195),"accepted owner188 plus remote Start193194195");
 var start=observerWire.Observations.Skip(wb).Where(p=>!p.Upload&&p.Packet.Opcode==2964).Select(p=>p.Packet.Json<MobileWuxiangObserverStart>()).Single();
 var e=observerClient.WuxiangObserverEvents.First(e=>e.Sequence>seq&&e.Opcode==193);
 Check(MobileWuxiangObserverContract.IsStartValid(start)&&start.CasterUid==ownerId&&start.TargetUid==ownerId&&start.ObserverCharacterId==observerId,"exact self target/public creation identity");
 Check(observerClient.CurrentWuxiangObserverEvent(e)&&!ReferenceEquals(e.Creation,observerClient.Presentation.Hero)&&e.Caster.Guid==ownerClient.HeroGuid,"real remote actor not observer own hero");
 Check(observerClient.WuxiangState is{Revision:0,PendingSerial:0,RemainingPool:0}&&!observerClient.WuxiangPending,"public stages never bind private owner request or pool");
 return(start,ob,wb,e);
}
void FinishObserved((MobileWuxiangObserverStart Start,int OwnerBegin,int ObserverBegin,MobileWuxiangObserverEvent Event) held,bool cancel)
{
 SelectOwner();Until(()=>!client.WuxiangPending&&Shield()?.Casts.Last().Phase!=WuxiangPhase.Pending&&observerClient.WuxiangObserverEvents.Any(e=>e.Start.PublicationId==held.Start.PublicationId&&e.Opcode==197),"both original197 terminal");
 var records=observerWire!.Observations.Skip(held.ObserverBegin).Where(p=>!p.Upload&&p.Packet.Opcode is 2964 or 193 or 194 or 195 or 197).ToArray();
 Check(records.Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{2964,193,194,195,197}),"public original stages exactly once and ordered");
 var own=ownerWire!.Observations.Skip(held.OwnerBegin).Where(p=>!p.Upload&&p.Packet.Opcode is 193 or 194 or 195 or 197).ToArray();
 Check(own.Length==4&&own.Zip(records.Skip(1)).All(p=>p.First.Packet.Payload.SequenceEqual(p.Second.Packet.Payload)),"public legacy stage bytes exactly owner stage bytes");
 Check(!observerWire.Observations.Skip(held.ObserverBegin).Any(p=>!p.Upload&&p.Packet.Opcode is 176 or 2965),"self53 never emits NPC hurt/impact");
 var stop=MobileWorldCodec.DecodeSpellStop(new(197,records[^1].Packet.Payload));Check(stop.IsCanceled==cancel&&stop.Target==stop.Caster,"same actor terminal cancellation");
 Check(observerClient.WuxiangObservedRootCount==0&&observerClient.WuxiangObserverEvents.Count(e=>e.Start.PublicationId==held.Start.PublicationId)==4,"single event lane closes without duplicate");
 var receipt=Shield()!.Casts.Last();Check(receipt.Before.Mp-receipt.After.Mp==100,"owner source100MP once");
 Check(host.Store.State.MobileMetricRecords[observerId].Wuxiang is null,"observer has no private shield ledger");
 if(cancel){Until(()=>ActualIdle()&&!client.RepeatedPath!.Motion.Moving,"real cancel motion stopped");Refresh();}
}
void CaptureWires()
{
 Directory.CreateDirectory(output);
 foreach(var p in probes)File.WriteAllLines(Path.Combine(output,p.Name+"-wire.jsonl"),p.Probe.Observations.Select(v=>JsonSerializer.Serialize(new{v.Upload,v.Timestamp,v.Packet.Opcode,payloadBase64=Convert.ToBase64String(v.Packet.Payload)})));
 File.WriteAllText(Path.Combine(output,"auth-shapes.json"),JsonSerializer.Serialize(authShapes,new JsonSerializerOptions{WriteIndented=true}));
}
void FaultAndColdRecovery()
{
 KnownPair();int ob=ownerWire!.Observations.Count,wb=observerWire!.Observations.Count;int originalMp=Resources().Mp;
 host.BeforeHandle=p=>{if(p.Opcode==187&&MobileWorldCodec.DecodeSpellCastRequest(new(187,p.Payload)).SpellId==11057)
  host.Store.AfterWholeTransitionReplace=()=>{host.Store.AfterWholeTransitionReplace=null;throw new IOException("TEST observer post-replace prepublication failure");};};
 Check(client.TryCastWuxiang(),"real187 with explicit post-replace fault injection");
 long deadline=Environment.TickCount64+10000;
 while(ownerClient.Phase!=MobileBootstrapPhase.Disconnected||observerClient.Phase!=MobileBootstrapPhase.Disconnected)
 {foreach(var c in clients)c.Pump();if(Environment.TickCount64>deadline)throw new Exception("global recovery disconnect deadline");Thread.Sleep(2);}
 Check(host.Store.WholeTransitionUnpublished,"actual durable replace latches unpublished recovery");
 Check(!ownerWire.Observations.Skip(ob).Any(p=>!p.Upload&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 197)&&
  !observerWire.Observations.Skip(wb).Any(p=>!p.Upload&&p.Packet.Opcode is 2964 or 193 or 194 or 195 or 197),"unpublished transition never broadcasts owner or observer success");
 var saved=JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(save,"business-world.json")),BusinessStore.Json)!;
 var committed=saved.MobileMetricRecords[ownerId].Wuxiang!.Casts.Single();
 Check(committed.Phase==WuxiangPhase.Pending&&committed.Activation is null&&committed.Before.Mp-committed.After.Mp==100&&saved.MobileMetricRecords[ownerId].Resources.Mp==originalMp-100,"disk has one exact debit pending, no pool");
 Check(host.Store.State.MobileMetricRecords[ownerId].Wuxiang is null,"failed publication did not mutate stale live ledger");
 bool stoppedUnpublished=false;
 try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 catch(InvalidOperationException error)when(error.Message=="ordinary_unpublished_snapshot_shutdown"){stoppedUnpublished=true;}
 Check(stoppedUnpublished,"shutdown explicitly refuses to overwrite unpublished durable snapshot");
 host=NewHost();host.StartAsync().GetAwaiter().GetResult();
 SelectOwner();ownerWire=new(host.Port);probes.Add(("owner-cold-recovery",ownerWire));wire=ownerWire;
 Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"fresh Host recovery TCP");
 Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"fresh Host actual login");Enter(true);
 Until(()=>Shield()?.Casts.Last().Phase==WuxiangPhase.Ended,"fresh Root0 cold retires unpaid-publication pending");
 Check(Shield()!.Casts.Count==1&&Shield()!.Casts.Last().Reason=="cold_load"&&Shield()!.Casts.Last().Activation is null&&Resources().Mp==originalMp-100,"cold recovery no second debit refund or activation");
 SelectObserver();observerWire=new(host.Port);probes.Add(("observer-cold-recovery",observerWire));wire=observerWire;
 Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"observer recovery TCP");
 Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=observerUsername,Password=observerPassword}).Success,"observer login across fresh Host");Enter(true);KnownPair();
 Check(ownerClient.WuxiangObserverEvents.Count==0&&observerClient.WuxiangObserverEvents.Count==0&&observerClient.WuxiangObservedRootCount==0,"cold new actors do not replay unpublished public action");
 CaptureWires();Console.WriteLine("WUXIANG_OBSERVER_FAULT_FINALPASS "+checks+"; explicit storage fault, real TCP and fresh Host recovery");
}
try
{
 host.StartAsync().GetAwaiter().GetResult();ownerWire=new(host.Port);probes.Add(("owner",ownerWire));wire=ownerWire;
 Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"owner real TCP");var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});ownerToken=auth.Token;
 Check(auth.Success&&MobileWuxiangObserverContract.IsCapability(auth.WuxiangObserverAcceptedVersion,auth.WuxiangObserverSha256),"register exact capability accepted");
 NewCharacter(false);ownerId=character;
 observerWire=new(host.Port);probes.Add(("observer",observerWire));SelectObserver();
 Check(client.ConnectAsync("127.0.0.1",wire!.Port).GetAwaiter().GetResult(),"observer real TCP");var observerAuth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=observerUsername,Password=observerPassword});
 Check(observerAuth.Success&&MobileWuxiangObserverContract.IsCapability(observerAuth.WuxiangObserverAcceptedVersion,observerAuth.WuxiangObserverSha256),"observer negotiated capability");
 NewCharacter(false);observerId=character;KnownPair();
 if(args.Contains("fault-only")){FaultAndColdRecovery();return;}
 Check(client.TryRequestRootWeaponSupplyState(),"actual weapon state request creates pending client operation");
 Check(client.RootWeaponSupply.Pending&&!client.CanCastWuxiang&&!client.TryCastWuxiang(),"weapon pending blocks53 before any send");
 Until(()=>!client.RootWeaponSupply.Pending,"actual weapon state reply");
 var normal=BeginObserved();
 Check(!client.TryOpenRootWeaponSupply(MobileRootWeaponSupplyContract.Supplier)&&!client.TryGrantRootWeapons(),"53 pending blocks client weapon open and grant");
 lock(Gate())
 {
  var peers=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_peers",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
  var peer=peers.Values.Cast<object>().Single(p=>(uint?)p.GetType().GetField("Character",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(p)==character);
  var denial=(string?)typeof(BusinessServer).GetMethod("MobileRootWeaponSupplyAdmission",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(host,[peer,true]);
  Check(denial=="root_weapon_supply_busy","actual Host fresh weapon admission rejects53 pending");
 }
 FinishObserved(normal,false);
 var request=ownerWire.Observations.Skip(normal.OwnerBegin).First(p=>p.Upload&&p.Packet.Opcode==187).Packet;int seen=observerWire.Observations.Count;string before=Json(Shield());Send(request);Refresh();
 Check(Json(Shield())==before&&!observerWire.Observations.Skip(seen).Any(p=>!p.Upload&&p.Packet.Opcode is 2964 or 193 or 194 or 195 or 197),"actual replay cannot republish remote action or debit");
 // Map transfer removes a finished action/audio identity through actual83.
 var retained=normal.Event;var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>!observerClient.CurrentWuxiangObserverEvent(retained)&&observerClient.RemotePlayerScope?.Registry.FindController(ownerClient.HeroGuid) is null,"actual map departure83 invalidates remote event");
 Check(observerClient.WuxiangObservedRootCount==0,"cross-map remote root empty");
 // Return with a fresh source actor for the independent movement cancellation.
 FreshOwner();KnownPair();var cancelled=BeginObserved();var pos=client.RepeatedPath!.Motion.Position;
 Check(client.RequestRepeatedPath(new(pos.X+1,0,pos.Z)),"real47 after accepted188 cancels observed53");FinishObserved(cancelled,true);
 // A recipient leaving/re-entering does not join a previously published cast.
 FreshOwner();var leaving=BeginObserved();SelectObserver();Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"observer real leave during cast");Enter(true);KnownPair();
 Until(()=>!ownerClient.WuxiangPending,"source completes after observer scope retire");
 Check(!observerClient.CurrentWuxiangObserverEvent(leaving.Event)&&!observerClient.WuxiangObserverEvents.Any(e=>e.Start.PublicationId==leaving.Start.PublicationId)&&observerClient.WuxiangObservedRootCount==0,"recipient new scope cannot resume old public root");
 // Actual source disconnect/resume must publish old83 before new82, with no late cast replay.
 FreshOwner();var reconnect=BeginObserved();ownerClient.Disconnect();SelectObserver();Until(()=>!observerClient.CurrentWuxiangObserverEvent(reconnect.Event),"source disconnect retires observed creation");
 SelectOwner();ownerWire=new(host.Port);probes.Add(("owner-resume",ownerWire));wire=ownerWire;
 Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"owner reconnect TCP");var resumed=Call<AuthResult>(Op.AuthResume,new ResumeRequest{Token=ownerToken});
 Check(resumed.Success&&MobileWuxiangObserverContract.IsCapability(resumed.WuxiangObserverAcceptedVersion,resumed.WuxiangObserverSha256),"resume exact capability renegotiated");Enter(true);KnownPair();
 Until(()=>Shield()?.Casts.Last().Phase==WuxiangPhase.Ended,"disconnected pending receipt cold retired");
 Check(!observerClient.CurrentWuxiangObserverEvent(reconnect.Event)&&!observerClient.WuxiangObserverEvents.Any(e=>e.Start.PublicationId==reconnect.Start.PublicationId)&&!ReferenceEquals(observerClient.RemotePlayerScope!.Registry.FindController(ownerClient.HeroGuid)!.CreationIdentity,reconnect.Event.Creation),"same GUID reconnect uses new actor creation no old animation");
 Check(Shield()!.Casts.Last().Activation is null&&Shield()!.Casts.Last().Before.Mp-Shield()!.Casts.Last().After.Mp==100,"disconnect retains one debit without activating pending shield");
 // The 193-only owner receipt prefix is a real transport cut, not forged inbound stages.
 FreshOwner();KnownPair();int cutOwner=ownerWire!.Observations.Count;
 var cutCreation=observerClient.RemotePlayerScope!.Registry.FindController(ownerClient.HeroGuid)!.CreationIdentity;
 ownerWire.CloseAfterDownstreamOpcode=193;Check(client.TryCastWuxiang(),"actual cast before193 connection cut");
 SelectObserver();Until(()=>ownerClient.Phase==MobileBootstrapPhase.Disconnected&&observerClient.RemotePlayerScope?.Registry.FindController(ownerClient.HeroGuid) is null,"actual downstream193 cut and original83 departure");
 Check(ownerWire.Observations.Skip(cutOwner).Where(p=>!p.Upload&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 197).Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{188,193}),"real cut prefix ends at193 never195");
 SelectOwner();ownerWire=new(host.Port);probes.Add(("owner-resume193",ownerWire));wire=ownerWire;
 Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"reconnect after193 TCP");var resumed193=Call<AuthResult>(Op.AuthResume,new ResumeRequest{Token=ownerToken});
 Check(resumed193.Success&&MobileWuxiangObserverContract.IsCapability(resumed193.WuxiangObserverAcceptedVersion,resumed193.WuxiangObserverSha256),"resume193 exact capability");Enter(true);KnownPair();Until(()=>Shield()?.Casts.Last().Phase==WuxiangPhase.Ended,"193 old pending cold retired");
 Check(Shield()!.Casts.Last().Activation is null&&Shield()!.Casts.Last().Reason=="cold_load"&&Shield()!.Casts.Last().Before.Mp-Shield()!.Casts.Last().After.Mp==100,"193 disconnect preserves one100MP no activation");
 Check(!ReferenceEquals(observerClient.RemotePlayerScope!.Registry.FindController(ownerClient.HeroGuid)!.CreationIdentity,cutCreation)&&observerClient.WuxiangObservedRootCount==0,"same GUID193 reconnect cannot revive old public root");
 // Put both real clients in the fighting map for real lethal NPC701 interruption.
 SelectObserver();portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);FreshOwner(true);KnownPair();
 var npc=host.CaptureOrdinaryCreature(8,targetUid);WalkTo(npc.Position.X,npc.Position.Z);Refresh();Until(()=>client.CanCastBladeRootBasicAttack(Target()),"actual source6 ready");EngageActualNpc("real retaliation starts");
 Until(()=>{lock(Gate()){var m=host.Store.State.MobileMetricRecords[character];var c=m.RootEnemyCombat;if(c is null||c.Counters.Count==0||m.Resources.Hp is<=0 or>8)return false;var next=MobileNpc701RootSource.Resolve(m.Resources.Hp,c.Seed);long age=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()-c.Counters.Last().AcceptedMs;return next.RawDamage==m.Resources.Hp&&age is>=650 and<850&&client.CanCastWuxiang;}},"actual lethal counter window",35);
 var dying=BeginObserved();Until(()=>Resources().Hp==0&&!client.WuxiangPending&&Shield()?.Casts.Last().Phase==WuxiangPhase.Ended&&observerClient.RemotePlayerScope!.Registry.FindController(ownerClient.HeroGuid)!.Snapshot().Body.Unit.IsDead,"actual owner and observer171 death",10);
 Check(!observerClient.CurrentWuxiangObserverEvent(dying.Event)&&observerClient.WuxiangObservedRootCount==0&&!observerClient.WuxiangObserverEvents.Any(e=>e.Start.PublicationId==dying.Start.PublicationId),"actual death removes all observed action and tail identities");
 Check(Shield()!.Casts.Last().Reason=="death"&&Shield()!.Casts.Last().Activation is null,"real death does not activate pool");
 var observedStop=observerWire.Observations.Skip(dying.ObserverBegin).Where(p=>!p.Upload&&p.Packet.Opcode==197).Select(p=>MobileWorldCodec.DecodeSpellStop(new(197,p.Packet.Payload))).Single(s=>s.SpellId==11057);
 Check(observedStop.IsCanceled,"same actual cancel197 reaches observer death lifecycle");
 // Old/no capability client remains a valid ordinary peer but sees no self-support public Start/stages.
 SelectObserver();Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"observer leaves for no-capability control");observerClient.Disconnect();
 SelectOwner();ownerClient.Disconnect();ownerWire=new(host.Port);probes.Add(("owner-login",ownerWire));wire=ownerWire;
 Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"owner login TCP");var logged=Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password});
 Check(logged.Success&&MobileWuxiangObserverContract.IsCapability(logged.WuxiangObserverAcceptedVersion,logged.WuxiangObserverSha256),"login exact capability renegotiated");
 FreshOwner();legacyWire=new(host.Port);probes.Add(("no-capability",legacyWire));client=legacyClient;wire=legacyWire;
 Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"no-capability TCP");var oldAuth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="legacy"+Guid.NewGuid().ToString("N")[..10],Password=Guid.NewGuid().ToString("N")});
 Check(oldAuth.Success&&oldAuth.WuxiangObserverAcceptedVersion==0&&oldAuth.WuxiangObserverSha256 is null,"absent capability not silently upgraded");NewCharacter(false);uint legacyId=character;
 SelectOwner();Until(()=>legacyClient.RemotePlayerScope?.Registry.FindController(ownerClient.HeroGuid) is not null,"legacy current-known source");int legacyBegin=legacyWire.Observations.Count;
 Check(client.TryCastWuxiang(),"owner cast with old-capability ordinary peer");Until(()=>!client.WuxiangPending&&Shield()?.Casts.Last().Phase==WuxiangPhase.Active,"owner terminal with no-capability peer");
 Check(!legacyWire.Observations.Skip(legacyBegin).Any(p=>!p.Upload&&p.Packet.Opcode is 2964 or 193 or 194 or 195 or 197)&&legacyClient.Phase==MobileBootstrapPhase.InMap&&legacyClient.WuxiangObservedRootCount==0,"no unknown2964 or self stages sent to unnegotiated peer");
 Check(host.Store.State.MobileMetricRecords[legacyId].Wuxiang is null,"unnegotiated recipient private ledger unchanged");
 client=legacyClient;wire=legacyWire;character=legacyId;int capableBefore=ownerWire.Observations.Count;
 Until(()=>client.CanCastWuxiang,"unnegotiated source ordinary self53 ready");
 Check(client.TryCastWuxiang(),"unnegotiated caster still executes its owner53");
 Until(()=>!client.WuxiangPending&&Shield()?.Casts.Last().Phase==WuxiangPhase.Active,"unnegotiated source own197 completes");
 Check(!ownerWire.Observations.Skip(capableBefore).Any(p=>!p.Upload&&p.Packet.Opcode is 2964 or 193 or 194 or 195 or 197)&&ownerClient.Phase==MobileBootstrapPhase.InMap&&ownerClient.WuxiangObservedRootCount==0,"source capability also required before public Start or stages");
 CaptureWires();Console.WriteLine($"WUXIANG_OBSERVER_TCP_FINALPASS {checks}; two production networking clients real private Host; no fabricated inbound frames/resources/clock");
}
catch(Exception e){Directory.CreateDirectory(output);CaptureWires();File.WriteAllText(Path.Combine(output,"failure.txt"),e.ToString());Console.WriteLine(e);throw;}
finally{foreach(var c in clients)c.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();foreach(var p in probes)p.Probe.Dispose();}
