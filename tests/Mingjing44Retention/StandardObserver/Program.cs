// Independent actual Standard48 two-client runner. Target whitelist28732, original144 HP, exact standard definition digest.
using System.Diagnostics;
using System.Buffers.Binary;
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
int checks=0;uint character=0,targetUid=28732;
var frozenCatalog40=JsonSerializer.Deserialize<MobileBladeActionDefinition[]>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"catalog40-standard-definitions.json")),new JsonSerializerOptions(WireJson.Options){UnmappedMemberHandling=System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow})??throw new InvalidDataException("frozen catalog40 definitions missing");
var exact43=frozenCatalog40.Select(d=>d.DefinitionId switch
{
 MobileAggregatedQiExtensionContract.YangyanDefinitionId=>MobileAggregatedQiRecoveryWireContract.Expected(MobileBladeRootCombatContract.RuntimeMode,MobileAggregatedQiRecoveryContract.YangyanDefinitionId)!,
 MobileAggregatedQiExtensionContract.LieyangDefinitionId=>MobileAggregatedQiRecoveryWireContract.Expected(MobileBladeRootCombatContract.RuntimeMode,MobileAggregatedQiRecoveryContract.LieyangDefinitionId)!,
 MobileAggregatedQiExtensionContract.MeihuaDefinitionId=>MobileAggregatedQiRecoveryWireContract.Expected(MobileBladeRootCombatContract.RuntimeMode,MobileAggregatedQiRecoveryContract.MeihuaDefinitionId)!,
 MobileAggregatedQiExtensionContract.JingangDefinitionId=>MobileAggregatedQiRecoveryWireContract.Expected(MobileBladeRootCombatContract.RuntimeMode,MobileAggregatedQiRecoveryContract.JingangDefinitionId)!,
 _=>d
}).ToArray();
var frozen43Modes=JsonSerializer.Deserialize<Dictionary<string,MobileBladeActionDefinition[]>>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"catalog43-actual-definitions.json")),new JsonSerializerOptions(WireJson.Options){UnmappedMemberHandling=System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow})??throw new InvalidDataException("actual43 full definitions missing");
if(!frozen43Modes.TryGetValue("standard",out var frozen43Actual)||frozen43Actual is null)throw new InvalidDataException("actual43 standard definitions missing");
var exact44=exact43.Append(MobileLiuheRootContract.Definition(endurance:false)).ToArray();

EventHandler<System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs> observedError=(_,e)=>
{
 if(e.Exception is InvalidDataException or InvalidOperationException or ProtocolException&&(e.Exception.Message.StartsWith("mobile_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("support_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("root_medicine_",StringComparison.Ordinal)))
 {Console.WriteLine("OBSERVED_EXCEPTION "+e.Exception.Message+" "+e.Exception.StackTrace);}
};
AppDomain.CurrentDomain.FirstChanceException+=observedError;


void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-combat","true"];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("CLI");
var projection=options.Projection;MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootCombat:true);
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer NewHost()
{var value=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));value.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);return value;}
var host=NewHost();BladeRootWireProbe? wire=null;
MobileBootstrapClient NewClient()=>new(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootCombat:true);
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
   throw new Exception(label+":"+client.Phase+":"+client.Failure+":"+client.BladeRootCombatError+":"+host.MobileAdmissionDiagnostics+":"+host.MobileBootstrapDiagnostics);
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
 Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted&&client.BladeRootCombatState is {Saved:true,Status:not ("loading" or "save_pending")},"57 accepted/current saved non-loading2961");
}
void Refresh(){long before=client.BladeRootCombatState?.StateSequence??0;Check(client.RequestBladeRootCombatState(),"read-only2960");Until(()=>client.BladeRootCombatState?.StateSequence>before&&!client.BladeRootCombatPending,"new2961");}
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
 Until(()=>!client.BladeRootCombatPending,"fresh equipment owner state");
 var equipment=client.EquipmentState!;long seq=client.BladeRootCombatState!.StateSequence;
 if(equipment.Items.SingleOrDefault(i=>i.Storage==0&&i.Slot==10)?.TypeId==type)return;
 Check(client.RequestEquipment(equipment,equipment.Items.Single(i=>i.TypeId==type)),"actual98 equip "+type);
 Until(()=>!equipment.Busy&&client.BladeRootCombatState is{Weapon:{Approved:true} w}&&w.Type==type&&client.BladeRootCombatState.StateSequence>seq,"actual equipment qualification "+type);
}
NewMobileResourceState Resources(){lock(Gate()){var o=owners[character];return o.Registry.CaptureMetric(o.Handle).Resources;}}
string Json(object value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
void CaptureWire(string label)
{
 if(wire is null)return;Directory.CreateDirectory(output);
 File.WriteAllLines(Path.Combine(output,label+"-wire.jsonl"),wire.Observations.Where(p=>p.Packet.Opcode is 82 or 83 or 85 or 171 or 172 && p.Packet.Payload.Length>=8 && BinaryPrimitives.ReadUInt64LittleEndian(p.Packet.Payload)==((10UL<<32)|targetUid) || p.Packet.Opcode is 102 or 2700 or 2701 or 2702 or 2703 or 187 or 188 or 193 or 194 or 195 or 176 or 197 or 47 or 49 or 98 or 100 or 2961 or 2964 or 2965 or 417 or 2967 or 2968 or 2969)
  .Select(p=>JsonSerializer.Serialize(new{p.Upload,p.Timestamp,p.Packet.Opcode,payloadBase64=Convert.ToBase64String(p.Packet.Payload)})));
}
void NewCharacter(bool supply)
{
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="新技"+Guid.NewGuid().ToString("N")[..6],AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"ordinary fresh character creation");character=created.CharacterId;
 Check(Ledger().PlayerSkillExtensionPolicyId is null&&Ledger().PlayerSkillExtensionSha256 is null&&Ledger().PlayerSkillBatch2PolicyId is null&&Ledger().PlayerWeaponSkillPolicyId is null&&Ledger().Gas==10&&ResourcesForStored().Mp==100,"fresh grants unchanged and no extension activation");
 Enter(true);Check(client.BladeRootCombatState!.ActionCatalogVersion==44&&client.BladeRootCombatState.Definitions is{} actualDefs&&actualDefs.Length==26&&Json(actualDefs)==Json(exact44),"wire exact44 full actual43 prefix25 plus110 only");
 Equip(1001);if(supply){WalkTo(74.416f,78.4823f);Refresh();
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(24849,10)) is not null,"actual ordinary supplier known");
 Check(client.TryOpenRootWeaponSupply(24849),"real NPC24849 stopped2m menu");Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value?.CanGrant==true,"actual ordinary supply menu");
 Check(Ledger().PlayerWeaponSkillPolicyId is null&&client.EquipmentState!.Items.Count==3,"state/open no inventory or skill marker");
 Check(client.TryGrantRootWeapons(),"explicit ordinary pair grant");Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value?.HasExtension==true,"durable pair receipt");
 Until(()=>!client.BladeRootCombatPending,"fresh postgrant original qualification");
 Check(client.EquipmentState!.Items.Count==5&&host.Store.State.MobileTumoWeapons![character].RootWeaponExtension is not null&&Ledger().PlayerWeaponSkillPolicyId is null,"actual inventory5 independent from skill activation");
 Equip(1009);Equip(1006);Equip(1001);}var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} t&&client.IsBladeRootCombatTarget(t),"same known target");var npc=host.CaptureOrdinaryCreature(8,targetUid);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 StoredMobileMetricResources ResourcesForStored()=>host.Store.State.MobileMetricRecords[character].Resources;
}
void VerifyUntriggered110(string phase)
{
 bool empty;lock(Gate())
 {
  var l=Ledger();empty=l.LiuhePolicyId is null&&l.LiuhePolicySha256 is null&&l.LiuhePolicyFirstSequence is null&&l.LiuheValuePolicyId is null&&l.LiuheValuePolicySha256 is null&&l.LiuheValuePolicyFirstSequence is null&&l.Casts.All(c=>c.LiuheSnapshot is null);
 }
 Check(empty,"all six110 markers and all110 snapshots remain null "+phase);
}
void SelectOwner(){client=ownerClient;wire=ownerWire;character=ownerId;}
void SelectObserver(){client=observerClient;wire=observerWire;character=observerId;}
void KnownPair()
{
 SelectOwner();Until(()=>observerClient.CanUseBladeObserverComplete&&observerClient.RemotePlayerScope?.Registry.FindController(ownerClient.HeroGuid) is{}&&observerClient.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{}&&!observerClient.BladeRootCombatPending,"observer knows current owner and target creation");
}

// These are isolated receiver-method negatives on a real Start and actual live
// observer. They are NOT serverTCP input or synthetic accepted publications.
void VerifyCapturedStartReceiverNegatives(MobileBladeObserverStart start)
{
 const BindingFlags f=BindingFlags.NonPublic|BindingFlags.Instance;
 var method=typeof(MobileBootstrapClient).GetMethod("ReceiveBladeObserverControl",f)!;
 var field=typeof(MobileBootstrapClient).GetField("_bladeObserverRoot",f)!;
 var seenField=typeof(MobileBootstrapClient).GetField("_bladeObserverSeen",f)!;
 object? held=field.GetValue(observerClient);int events=observerClient.BladeObserverEvents.Count;
 string[] Seen()=>((HashSet<string>)seenField.GetValue(observerClient)!).Order().ToArray();var seen=Seen();
 void Invoke(MobileBladeObserverStart value,bool mustThrow,string label)
 {
  bool rejected=false;try{method.Invoke(observerClient,[new Jianxia2.Shared.Packet(MobileBladeObserverContract.Start,WireJson.Encode(value))]);}
  catch(TargetInvocationException e)when(e.InnerException is InvalidDataException){rejected=true;}
  Check(rejected==mustThrow&&ReferenceEquals(held,field.GetValue(observerClient))&&events==observerClient.BladeObserverEvents.Count&&seen.SequenceEqual(Seen()),"isolated actual Start receiver "+label+" unchanged live state");
 }
 bool endurance=start.RuntimeMode==MobileBladeRootEnduranceContract.RuntimeMode;
 string opposite=endurance?MobileMingjingRootContract.Sha256:MobileMingjingRootContract.EnduranceSha256;
 Invoke(start with{Definition=start.Definition! with{ConfigurationDigest=opposite}},true,"known opposite digest rejected");
 Invoke(start with{Definition=start.Definition! with{ConfigurationDigest=new string('A',64)}},true,"forged digest rejected");
 var oppositeWorld=start with{PublicationId=Guid.NewGuid().ToString("N"),RuntimeMode=endurance?MobileBladeRootCombatContract.RuntimeMode:MobileBladeRootEnduranceContract.RuntimeMode,TargetUid=28732,TargetHealth=endurance?null:MobileBladeRootEnduranceContract.TargetHealth,MaximumHp=endurance?144:1440,Definition=start.Definition! with{ConfigurationDigest=opposite}};
 Check(MobileBladeObserverContract.IsStartValid(oppositeWorld),"isolated opposite-world definition/shape is known valid, not forged64hex");
 Invoke(oppositeWorld,false,"coherent wrong runtime ignored before seen/publication mutation");
}

StoredMobileTumoCast CastObserved(int display,uint weapon,bool cancel=false,bool retireObserver=false)
{
 SelectOwner();Equip(weapon);Refresh();KnownPair();
 Until(()=>observerClient.RemotePlayerScope!.Registry.FindController(ownerClient.HeroGuid)!.Snapshot().Body is PlayerCreateBody body&&body.Player.VisibleEquipment.SingleOrDefault(e=>e.Slot==10)?.Item.TypeId==weapon,"actual417 visible equipment before public root");
 bool awaitingDeadTarget=host.CaptureOrdinaryCreature(8,targetUid).IsDead;
 object? priorOwnerCreation=awaitingDeadTarget?ownerClient.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10))?.CreationIdentity:null;
 object? priorObserverCreation=awaitingDeadTarget?observerClient.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10))?.CreationIdentity:null;
 // Source respawn legitimately removes the old creation before publishing the new82.
 // Wait for both actual receiver registries, not a throwing lookup during that gap.
 Until(()=>!host.CaptureOrdinaryCreature(8,targetUid).IsDead&&
  ownerClient.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} currentOwnerTarget&&!currentOwnerTarget.Snapshot().Body.Unit.IsDead&&(priorOwnerCreation is null||!ReferenceEquals(priorOwnerCreation,currentOwnerTarget.CreationIdentity))&&
  observerClient.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} currentObserverTarget&&!currentObserverTarget.Snapshot().Body.Unit.IsDead&&(priorObserverCreation is null||!ReferenceEquals(priorObserverCreation,currentObserverTarget.CreationIdentity)),
  "actual Standard target alive and current82 at both clients or original source respawn",40);
 Until(()=>client.CanCastBladeRootCombat(Target(),display),"owner ready "+display);
 int begin=observerWire!.Observations.Count,ordinal=Ledger().Casts.Count,mp,creditBefore;lock(Gate()){mp=Resources().Mp;creditBefore=sourceMpCredits.GetValueOrDefault(ownerId);}long eventBefore=observerClient.BladeObserverEvents.LastOrDefault()?.Sequence??0;
 Check(client.TryCastBladeRootCombat(Target(),display),"actual owner187 "+display);
 // The501ms primary is shorter than a second client's round trip under load.
 // Queue a normal owner47 directly after the actual187; still require observed
 // accepted start/193, and prove upload ordering before declaring cancellation.
 if(cancel){var pos=client.RepeatedPath!.Motion.Position;Check(client.RequestRepeatedPath(new(pos.X+.35f,0,pos.Z)),"actual owner47 cancels observed root "+display);}
 Until(()=>observerWire.Observations.Skip(begin).Any(p=>!p.Upload&&p.Packet.Opcode==2964)&&observerClient.BladeObserverEvents.Any(e=>e.Sequence>eventBefore&&e.Kind==MobileTumoDemoEventKind.Chant),"actual2964 then193 observed "+display);
 var start=observerWire.Observations.Skip(begin).First(p=>!p.Upload&&p.Packet.Opcode==2964).Packet.Json<MobileBladeObserverStart>();
 Check(start.ObserverCharacterId==observerId&&start.CasterUid==ownerId&&start.Definition!.DisplaySkillId==display&&MobileBladeObserverContract.IsStartValid(start)&&MobileBladeObserverContract.RequiresCompleteCapability(start.Definition),"exact same-known public start identity and Complete capability "+display);
 Check(Json(start.Definition!)==Json(exact43.Single(d=>d.SourceSkillId==2367)),"actual44 Start carries exact unchanged2367 historical43 index24 definition");
 VerifyCapturedStartReceiverNegatives(start);
 Check(!MobileBladeObserverContract.IsStartValid(start with{Definition=start.Definition! with{ConfigurationDigest=MobileMingjingRootContract.EnduranceSha256}})&&!MobileBladeObserverContract.IsStartValid(start with{Definition=start.Definition! with{ConfigurationDigest=new string('A',64)}}),"captured actual Standard48 Start rejects known other-world and forged64hex");
 MobileBladeObserverEvent? oldEvent=null;object? oldTarget=null;
 if(retireObserver)
 {
  oldEvent=observerClient.BladeObserverEvents.Last(e=>e.Sequence>eventBefore);oldTarget=oldEvent.TargetCreation;
  SelectObserver();Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual observer leaves pending root scope");Enter(true);KnownPair();
  Check(!observerClient.CurrentBladeObserverEvent(oldEvent)&&!ReferenceEquals(observerClient.OrdinaryScope!.Registry.FindController(ObjGuid.Create(targetUid,10))!.CreationIdentity,oldTarget),"observer scope/new target lifetime rejects retained old event");
 }
 SelectOwner();Until(()=>Ledger().Casts.Count==ordinal+1&&Ledger().Casts[^1].Status!="pending"&&!client.BladeRootCombatPending,"owner terminal "+display);
 var receipt=Ledger().Casts[^1];lock(Gate())
 {
  int credits=sourceMpCredits.GetValueOrDefault(ownerId)-creditBefore,live=Resources().Mp,cost=10;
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
 VerifyUntriggered110("after actual2367 observed transaction");
 return receipt;
}
// Test-only snapshots. Host gate contains only bounded primitive/reference copies;
// formatting and I/O happen after the lock. No state/clock/HP/source mutation.
var respawnBoundaries=new List<object>();
var referenceIds=new Dictionary<object,int>(ReferenceEqualityComparer.Instance);
int Ref(object? value){if(value is null)return 0;if(!referenceIds.TryGetValue(value,out var n)){n=referenceIds.Count+1;referenceIds.Add(value,n);}return n;}
(bool OldEventCurrent,long ServerHp) CaptureRespawnBoundary(string label,MobileBladeObserverEvent old,object previousServer,object previousOwner,object previousObserver)
{
 object server;long hp;
 lock(Gate())
 {
  var snap=host.CaptureOrdinaryCreature(8,targetUid);hp=snap.ResourceState.Hp;
  server=new{Uid=targetUid,CreationRef=Ref(snap.CreationIdentity),PreviousRef=Ref(previousServer),NewCreation=!ReferenceEquals(previousServer,snap.CreationIdentity),snap.Live,snap.IsDead,Hp=hp,snap.ResourceState.MaxHp};
 }
 object ClientState(MobileBootstrapClient receiver,object prior)
 {
  var scope=receiver.OrdinaryScope;var current=scope?.Registry.FindController(ObjGuid.Create(targetUid,10));
  return new{Phase=receiver.Phase.ToString(),receiver.ScopeEpoch,RegistryActive=scope?.Registry.Active??false,Present=current is not null,Current=current is not null&&scope!.Current(current),CreationRef=Ref(current?.CreationIdentity),PreviousRef=Ref(prior),NewCreation=current is not null&&!ReferenceEquals(prior,current.CreationIdentity),Refresh=current?.RefreshCount,IsDead=current?.Snapshot().Body.Unit.IsDead};
 }
 bool oldCurrent=observerClient.CurrentBladeObserverEvent(old);
 var row=new{Label=label,Timestamp=Stopwatch.GetTimestamp(),OldEventCurrent=oldCurrent,OriginalCombinedPass=!oldCurrent&&hp==144,Server=server,Owner=ClientState(ownerClient,previousOwner),Observer=ClientState(observerClient,previousObserver),OldEvent=new{old.Sequence,old.ScopeEpoch,old.Start.PublicationId,old.Start.TargetUid,old.Start.TargetSessionEpoch,old.Start.TargetCreationGeneration,old.TargetRefresh,TargetRef=Ref(old.TargetCreation)}};
 respawnBoundaries.Add(row);Console.WriteLine("RESPAWN_BOUNDARY "+Json(row));
 Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,"respawn-boundaries.json"),Json(respawnBoundaries));return(oldCurrent,hp);
}
void RejectOldHandshake(int version)
{
 using var old=new GameConnection();Check(old.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"legacy handshake TCP "+version);
 old.SendAsync(Op.AuthRegister,new AuthRequest{RequestId="catalog-"+version,Username="old"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N"),BladeRootCombat=true,MultiCornerPath=true,PlayerRootCatalogVersion=version}).GetAwaiter().GetResult();
 AuthResult? result=null;long until=Environment.TickCount64+10000;while(result is null&&Environment.TickCount64<until){while(old.Incoming.TryDequeue(out var p))if(p.Opcode==Op.AuthResult)result=p.Json<AuthResult>();Thread.Sleep(2);}
 Check(result is{Success:false}&&result.Error==MobilePlayerRootExtensionContract.UpgradeError&&host.Store.State.Accounts.Count==0,"legacy catalog rejected before account creation "+version);
}

void LegacyNoInventoryCapability()
{
 SelectObserver();Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"observer leave before exact old-capability test");observerClient.Disconnect();
 using var legacy=new GameConnection();Check(legacy.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old no inventory capability actual TCP");var seen=new List<ushort>();
 T Read<T>(ushort opcode)where T:Versioned{T? found=null;Until(()=>{while(legacy.Incoming.TryDequeue(out var packet)){seen.Add(packet.Opcode);if(packet.Opcode==opcode)found=packet.Json<T>();}return found is not null;},"legacy reply "+opcode);return found!;}
 SelectOwner();legacy.SendAsync(Op.AuthLogin,observedAuth! with{RequestId=Guid.NewGuid().ToString("N"),RootWeaponSupplySha256=null}).GetAwaiter().GetResult();var auth=Read<AuthResult>(Op.AuthResult);
 Check(auth.Success&&auth.RootWeaponSupplySha256 is null,"old cap authenticates without implicit upgrade");legacy.SendAsync(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=observerId}).GetAwaiter().GetResult();var result=Read<ActionResult>(Op.Result);
 Check(!result.Success&&result.Error=="root_weapon_supply_observer_capability_required","old three-item peer denied incompatible equipped cohort before world admission");
 Check(!seen.Any(op=>op is 44 or 82 or 102 or 417 or 2964 or 193 or 194 or 195 or 2965 or 176 or 197),"old no-cap receives no incompatible appearance or weapon publication");
}

try
{
 Check(MobileBladeRootCombatContract.ActionCatalogVersion==44&&frozenCatalog40.Length==25&&Json(BladeRootCombatDefinitions.Catalog40All)==Json(frozenCatalog40),"frozen actual40 complete25 remains historical");
 Check(exact43.Length==25&&exact43.Zip(frozenCatalog40).Count(p=>Json(p.First)!=Json(p.Second))==4&&Json(BladeRootCombatDefinitions.Catalog43All)==Json(exact43)&&Json(exact43)==Json(frozen43Actual),"actual43 complete25 records retain only four named v5 replacements");
 Check(exact44.Length==26&&Json(BladeRootCombatDefinitions.All)==Json(exact44)&&Json(exact44.Take(25).ToArray())==Json(frozen43Actual)&&exact44[24].DefinitionId==MobileMingjingRootContract.DefinitionId&&exact44[^1].DefinitionId==MobileLiuheRootContract.DefinitionId,"44 exact26 preserves2367 index24 and only appends110");
 host.StartAsync().GetAwaiter().GetResult();RejectOldHandshake(43);ownerWire=new(host.Port);wire=ownerWire;
 Check(ownerClient.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"owner actual TCP");Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,"owner actual registration");NewCharacter(true);ownerId=character;VerifyUntriggered110("fresh owner");
 observerWire=new(host.Port);client=observerClient;wire=observerWire;
 Check(observerClient.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"observer actual TCP");Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="watch"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")}).Success,"observer actual registration");NewCharacter(false);observerId=character;VerifyUntriggered110("fresh observer");KnownPair();
 CastObserved(11049,1010);CastObserved(11049,1010,true);CastObserved(11049,1010,retireObserver:true);CastObserved(11049,1010);
 Check(host.Store.State.MobileTumoWorld is{Version:48,Policy:MobileBladeRootCombatContract.RuntimeMode}&&Ledger().Casts.Where(c=>c.SourceSkillId==2367).All(c=>c.MingjingSnapshot!.Attributes.WorldHash==MobileBladeRootCombatPolicy.Hash),"actual Standard48 receipts all capture actual Standard witness");
 var old=observerClient.BladeObserverEvents.Last(e=>e.Kind==MobileTumoDemoEventKind.Hurt&&e.Start.Definition!.SourceSkillId==2367);var oldTarget=old.Target;object serverCreation=host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity;object ownerCreation=ownerClient.OrdinaryScope!.Registry.FindController(ObjGuid.Create(targetUid,10))!.CreationIdentity;object observerCreation=old.TargetCreation;
 Check(observerClient.CurrentBladeObserverEvent(old),"observed2367 event current before natural lethal root drain");
 int natural=0;StoredMobileTumoCast? lethal=Ledger().Casts.LastOrDefault(c=>c.SourceSkillId==2367&&c.RootImpact?.Trace.HpAfter==0);
 while(!host.CaptureOrdinaryCreature(8,targetUid).IsDead&&natural++<4){var c=CastObserved(11049,1010);if(c.RootImpact!.Trace.HpAfter==0){lethal=c;break;}}
 Check(lethal is not null&&host.CaptureOrdinaryCreature(8,targetUid).IsDead,"natural source2367 damage reaches lethal without resource HP or RNG injection");
 Until(()=>host.CaptureOrdinaryCreature(8,targetUid).IsDead&&oldTarget.Snapshot().Body.Unit.IsDead,"actual target171 death");var respawn=host.InspectMobileCombatRespawnWait(targetUid);Check(respawn.DelayFrames==540&&respawn.Runtime.IsDead,"original540 source respawn wait");
 Until(()=>!host.CaptureOrdinaryCreature(8,targetUid).IsDead&&!ReferenceEquals(serverCreation,host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity),"actual source target respawn",40);
 var initialBoundary=CaptureRespawnBoundary("server_replaced_before_client_barrier",old,serverCreation,ownerCreation,observerCreation);
 Check(initialBoundary.ServerHp==144,"actual source replacement immediately has original144 HP");
 // Source sampler publishes new82 after the server replacement. An actual receiver
 // lifecycle barrier is required before asserting receiver invalidation. No delay,
 // sourceAdvance or synthetic incoming frame replaces this bounded real predicate.
 Until(()=>ownerClient.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} nowOwner&&ownerClient.OrdinaryScope.Current(nowOwner)&&!nowOwner.Snapshot().Body.Unit.IsDead&&!ReferenceEquals(ownerCreation,nowOwner.CreationIdentity)&&
  observerClient.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} nowObserver&&observerClient.OrdinaryScope.Current(nowObserver)&&!nowObserver.Snapshot().Body.Unit.IsDead&&!ReferenceEquals(observerCreation,nowObserver.CreationIdentity),"both actual receiver new82 alive creations after original540",20);
 var readyBoundary=CaptureRespawnBoundary("both_new82_alive_before_strict_assertion",old,serverCreation,ownerCreation,observerCreation);
 Check(!readyBoundary.OldEventCurrent&&readyBoundary.ServerHp==144,"old observed2367 event invalid after actual target regeneration");
 CastObserved(11049,1010);SelectObserver();CaptureWire("observer");SelectOwner();CaptureWire("owner");LegacyNoInventoryCapability();
 Check(observerClient.Phase==MobileBootstrapPhase.Disconnected&&observerClient.OrdinaryScope is null,"actual observer leave and disconnected scope precede cold snapshot");Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"owner final ordinary leave");string exact=Json(host.Store.State);ownerClient.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();ownerWire.Dispose();ownerWire=null;observerWire!.Dispose();observerWire=null;wire=null;
 host=NewHost();Check(Json(host.Store.State)==exact,"new observer-capable Host cold preserves all actual source receipts and costs");
 File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,checks,catalog=44,historicalActual43Full25Compared=true,untriggered110Control=true,sourceSkills=new[]{2367},transport="two production clients with actual NEW Host TCP; no incoming frame or state substitution",actualTargetRespawn=true,naturalLethalCasts=natural,standard48DefinitionDigest=true,actualSourceIdleMpSteps=sourceMpSteps,originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine("FINALPASS MINGJING44_STANDARD_OBSERVER_TCP "+checks);
}

catch(Exception ex)
{
 Directory.CreateDirectory(output);CaptureWire("failure");if(observerWire is not null){wire=observerWire;CaptureWire("failure-observer");}File.WriteAllText(Path.Combine(output,"failure.txt"),ex.ToString());
 Console.WriteLine("FAILURE_STATE "+Json(new{phase=client.Phase.ToString(),client.Failure,client.BladeRootCombatError,state=client.BladeRootCombatState,medicine=client.RootMedicine,casts=character==0?null:Ledger()}));throw;
}
finally{AppDomain.CurrentDomain.FirstChanceException-=observedError;ownerClient.Disconnect();observerClient.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{ownerWire?.Dispose();observerWire?.Dispose();}}
internal sealed class HostDisposer(BusinessServer host):IDisposable {public BusinessServer Host=>host;public void Dispose()=>host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
