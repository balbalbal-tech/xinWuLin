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
if(args.Length is <3 or >4)throw new ArgumentException("source-root original-maps fresh-output [prior-generated-test-save]");
const int Skill = 11063;
const string Definition = "gs2374-mobile11063-l1-root-primary-v1";
const string Arithmetic = "NEW-meihua2374-L1-NPC-explicit-five-Type1-primary-v1";
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;uint character=0,targetUid=28732;bool endurance=Environment.GetEnvironmentVariable("MEIHUA_MODE")=="endurance";string activeSave=save;
EventHandler<System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs> observedError=(_,e)=>
{
 if(e.Exception is InvalidDataException or InvalidOperationException or ProtocolException&&(e.Exception.Message.StartsWith("mobile_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("support_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("root_medicine_",StringComparison.Ordinal)))
 {Console.WriteLine("OBSERVED_EXCEPTION "+e.Exception.Message+" "+e.Exception.StackTrace);}
};
AppDomain.CurrentDomain.FirstChanceException+=observedError;


void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true",endurance?"--mobile-blade-root-endurance":"--mobile-blade-root-combat","true"];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("CLI");
var projection=options.Projection;MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootCombat:!endurance,bladeRootEndurance:endurance);
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer NewHost()
{var value=new BusinessServer(new(business,activeSave,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));value.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);return value;}
var host=NewHost();BladeRootWireProbe? wire=null;
using var primaryClient=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootCombat:!endurance,enableBladeRootEndurance:endurance);
var client=primaryClient; MobileBootstrapClient? watcher=null; BladeRootWireProbe? watcherWire=null; uint watcherId=0;
bool observerMode=Environment.GetEnvironmentVariable("MEIHUA_OBSERVER")=="1";
var peers=new List<MobileBootstrapClient>{primaryClient};
long lastPump=Stopwatch.GetTimestamp();string username="meihua"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual()
{lock(Gate()){var owner=owners[character];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return(owner.Registry.CaptureMetric(owner.Handle).State,owner.Registry.InspectMetricQueue(owner.Handle),owner.Registry.IsMetricSpatialTransferReady(owner.Handle));}}
bool ActualIdle(){var a=Actual();return !a.State.Moving&&a.Queue.PendingCount==0&&a.Queue.RouteToken is null&&a.Ready;}
void Until(Func<bool> done,string label,int seconds=20)
{
 long until=Environment.TickCount64+seconds*1000;
 while(true)
 {
  long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(lastPump,now).TotalSeconds;lastPump=now;
  foreach(var peer in peers){peer.Pump();peer.AdvanceRepeated(dt);if(!ReferenceEquals(peer,client)&&peer.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)throw new Exception(label+":observer:"+peer.Phase+":"+peer.Failure);}
  if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected||Environment.TickCount64>until)
   throw new Exception(label+":"+client.Phase+":"+client.Failure+":"+SkillError()+":"+host.MobileAdmissionDiagnostics+":"+host.MobileBootstrapDiagnostics);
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
 Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted&&State() is {Saved:true,Status:not ("loading" or "save_pending")},"57 accepted/current saved non-loading2961");
}
void Refresh(){long before=State()?.StateSequence??0;Check(RequestState(),"read-only2960");Until(()=>State()?.StateSequence>before&&!Pending(),"new2961");}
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
 var equipment=client.EquipmentState!;long seq=State()!.StateSequence;
 if(equipment.Items.SingleOrDefault(i=>i.Storage==0&&i.Slot==10)?.TypeId==type)return;
 Check(client.RequestEquipment(equipment,equipment.Items.Single(i=>i.TypeId==type)),"actual98 equip "+type);
 Until(()=>!equipment.Busy&&State() is{Weapon:{Approved:true} w}&&w.Type==type&&State()!.StateSequence>seq,"actual equipment qualification "+type);
}
NewMobileResourceState Resources(){lock(Gate()){var o=owners[character];return o.Registry.CaptureMetric(o.Handle).Resources;}}
string Json(object value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
BladeRootWireProbe.Observation[] Since(int n)=>wire!.Observations.Skip(n).ToArray();
uint RawSerial()
{
 // Negative-request driver only: production preflight correctly forbids these
 // requests. Register the issued serial in client bookkeeping so a legitimate
 // rejection188 is not treated as an unsolicited future serial. No Host state,
 // clock, resources, settlement or incoming frame is substituted.
 var field=typeof(MobileBootstrapClient).GetField("_tumoSerial",BindingFlags.Instance|BindingFlags.NonPublic)!;
 uint serial=checked((uint)field.GetValue(client)!+1);field.SetValue(client,serial);return serial;
}
void CaptureWire(string label)
{
 if(wire is null)return;Directory.CreateDirectory(output);
 File.WriteAllLines(Path.Combine(output,label+"-wire.jsonl"),wire.Observations.Where(p=>p.Packet.Opcode is 187 or 188 or 193 or 194 or 195 or 176 or 197 or 47 or 49 or 98 or 100 or 2961 or 417 or 2967 or 2968 or 2969 or 82 or 83 or 85 or 171 or 2962 or 2963 or 2964 or 2965)
  .Select(p=>JsonSerializer.Serialize(new{p.Upload,p.Timestamp,p.Packet.Opcode,payloadBase64=Convert.ToBase64String(p.Packet.Payload)})));
}
Jianxia2.Shared.Packet RawRequest(int display)
{
 var motion=client.RepeatedPath!.Motion;var position=Target().Snapshot().Body.Locatable.Position;
 Check(MobileTargetCastDirection.TryResolve(motion.Position,position,motion.Direction,out var direction),"raw request has legal direction");
 uint epoch=(uint)typeof(MobileBootstrapClient).GetField("_combatSpeedEpoch",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(client)!;
 var p=MobileWorldCodec.EncodeSpellCastRequest(new(display,RawSerial(),Target().Guid,position,epoch,motion.Position,direction));return new(p.Opcode,p.Payload);
}
void Send(Jianxia2.Shared.Packet p)=>client.Connection.SendPacketAsync(p).GetAwaiter().GetResult();
bool PlayerPacket(Jianxia2.Shared.Packet p)=>p.Opcode!=176||MobileWorldCodec.DecodeUnitHurt(new(176,p.Payload)).Attacker==client.HeroGuid;
void RejectWire(int display,string expected)
{
 Refresh();var before=Json(Ledger());var rng=Json(host.Store.State.MobileBladeRootCombats![character]);var mp=Resources().Mp;int begin=wire!.Observations.Count;
 Send(RawRequest(display));
 Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==2961&&p.Packet.Json<MobileTumoDemoState>().Code==expected),"real187 denial "+expected);
 Check(Since(begin).Count(p=>!p.Upload&&p.Packet.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Packet.Payload)).Error!=0)==1,"one rejected188 "+expected);
 Check(!Since(begin).Any(p=>!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 193 or 194 or 195 or 176 or 197)&&Json(Ledger())==before&&Json(host.Store.State.MobileBladeRootCombats![character])==rng&&Resources().Mp==mp,"denial no stages, damage, debit, history or RNG "+expected);
 Refresh();
}
void Replay(Jianxia2.Shared.Packet request)
{
 int observerEvents=watcher?.BladeObserverEvents.Count??0,observerWire=watcherWire?.Observations.Count??0;
 var before=Json(Ledger());var rng=Json(host.Store.State.MobileBladeRootCombats![character]);int mp=Resources().Mp;int begin=wire!.Observations.Count;
 Send(request);Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==2961),"captured187 replay reply");
 Check(Json(Ledger())==before&&Json(host.Store.State.MobileBladeRootCombats![character])==rng&&Resources().Mp==mp&&!Since(begin).Any(p=>!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197),"real captured replay no extra debit, RNG or public stages");
 if(watcher is not null)Check(watcher.BladeObserverEvents.Count==observerEvents&&!watcherWire!.Observations.Skip(observerWire).Any(x=>!x.Upload&&x.Packet.Opcode is 2964 or 2965 or 193 or 194 or 195 or 176 or 197),"real captured replay no observer publication or stages");
}
void RetireEnemyEngagement()
{
 // Ordinary leave/select retires the live enemy encounter, not the durable
 // role ledger. This keeps the skill fixture independent of medicine CAS.
 string gasBefore=Json(new{Ledger().Gas,Ledger().GasRevision,Ledger().Casts,Ledger().PlayerSkillExtensionPolicyId,Ledger().PlayerSkillExtensionSha256});
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"ordinary leave retires enemy engagement without healing");Enter(true);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} t&&IsTarget(t),"same authoritative target known in next selection");
 Check(Json(new{Ledger().Gas,Ledger().GasRevision,Ledger().Casts,Ledger().PlayerSkillExtensionPolicyId,Ledger().PlayerSkillExtensionSha256})==gasBefore,"same role gas, accepted casts and activation unchanged by ordinary reselection");
}
void NewCharacter()
{
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="新技"+Guid.NewGuid().ToString("N")[..6],AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"ordinary fresh character creation");character=created.CharacterId;
 Check(Ledger().PlayerSkillExtensionPolicyId is null&&Ledger().PlayerSkillExtensionSha256 is null&&Ledger().Gas==10&&ResourcesForStored().Mp==100,"fresh grants unchanged and no extension activation");
 Enter(true);Check(State()!.ActionCatalogVersion==MobileBladeRootCombatContract.ActionCatalogVersion&&State()!.Definitions!.Take(13).Select(d=>d.DefinitionId).SequenceEqual(BladeRootEnduranceDefinitions.Catalog18All.Select(d=>d.DefinitionId)),"wire catalog retains frozen13 prefix");
 Equip(1001);var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} t&&IsTarget(t),"same known target");var npc=host.CaptureOrdinaryCreature(8,targetUid);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 StoredMobileMetricResources ResourcesForStored()=>host.Store.State.MobileMetricRecords[character].Resources;
}
void SetupObserver()
{
 if(!observerMode)return;
 uint ownerId=character;var ownerWire=wire;
 watcher=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootCombat:!endurance,enableBladeRootEndurance:endurance);
 watcherWire=new(host.Port);client=watcher;wire=watcherWire;
 Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"second real TCP observer");peers.Add(watcher);
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="meihuaobs"+Guid.NewGuid().ToString("N")[..10],Password=Guid.NewGuid().ToString("N")}).Success,"second synthetic cloud test account auth");
 NewCharacter();watcherId=character;client=primaryClient;wire=ownerWire;character=ownerId;
 Until(()=>watcher.CanUseBladeObserverComplete&&watcher.RemotePlayerScope?.Registry.FindController(ObjGuid.Create(character,11)) is not null&&primaryClient.RemotePlayerScope?.Registry.FindController(ObjGuid.Create(watcherId,11)) is not null,"both ordinary clients mutually known and complete observer capability");
 Check(host.Store.State.MobileTumoCasts![watcherId].Casts.Count==0&&host.Store.State.MobileMetricRecords[watcherId].Resources.Mp==100,"observer starts no cast ledger and no debit");
}
void ObserverReady()
{
 if(watcher is null)return;
 Until(()=>watcher.CanUseBladeObserverComplete&&watcher.RemotePlayerScope?.Registry.FindController(ObjGuid.Create(character,11))?.Snapshot().Body is PlayerCreateBody p&&p.Player.VisibleEquipment.SingleOrDefault(i=>i.Slot==10)?.Item.TypeId==1005,"observer knows exact current owner and actual glove");
}
void VerifyObserver(StoredMobileTumoCast cast,int eventsBefore,int wireBefore,int mpBefore,string cancellation)
{
 if(watcher is null)return;
 Until(()=>watcher.BladeObserverEvents.Skip(eventsBefore).Any(e=>e.Kind==MobileTumoDemoEventKind.Stop&&e.Start.CastSerial==cast.Serial),"second production client consumes exact terminal197");
 var events=watcher.BladeObserverEvents.Skip(eventsBefore).ToArray();var frames=watcherWire!.Observations.Skip(wireBefore).Where(x=>!x.Upload).Select(x=>x.Packet).ToArray();
 var expected=cancellation=="before-hit"?new[]{MobileTumoDemoEventKind.Chant,MobileTumoDemoEventKind.Channel,MobileTumoDemoEventKind.Stop}:new[]{MobileTumoDemoEventKind.Chant,MobileTumoDemoEventKind.Channel,MobileTumoDemoEventKind.Cast,MobileTumoDemoEventKind.Hurt,MobileTumoDemoEventKind.Stop};
 Check(events.Select(e=>e.Kind).SequenceEqual(expected),"observer production event sequence exact "+cancellation);
 Check(events.All(e=>e.Start.Definition!.DefinitionId==Definition&&e.Start.CasterUid==character&&e.Start.TargetUid==targetUid&&e.Start.CastSerial==cast.Serial&&e.Start.CastInstance==events[0].Start.CastInstance&&e.Start.TargetCreationGeneration==cast.TargetCreation),"observer exact2374 owner cast and target creation identity");
 Check(frames.Count(p=>p.Opcode==2964)==1&&frames.Count(p=>p.Opcode==2965)==(cast.RootImpact is null?0:1)&&frames.All(p=>p.Opcode!=188),"observer one start and witnessed hit no owner188");
 Check(events[^1].IsCanceled==(cancellation!="none"),"observer exact cancellation terminal");
 if(cast.RootImpact is{} hit){var e=events.Single(e=>e.Kind==MobileTumoDemoEventKind.Hurt);Check(e.ImpactOrdinal==1&&e.Damage==hit.Trace.Damage&&e.FinalHp==hit.Trace.HpAfter,"observer actual176 matches owner one authority HP write");}
 var ledger=host.Store.State.MobileTumoCasts![watcherId];var observerResources=host.Store.State.MobileMetricRecords[watcherId].Resources;
 Check(ledger.Casts.Count==0,"observer no accepted cast ledger");Check(ledger.MeihuaValuePolicyId is null,"observer no Meihua producer activation");Check(ledger.Gas==10,"observer no gas debit or credit");
 // Standard world actual idle maintenance may regenerate MP above the initial
 // grant while waiting for source540 respawn. Never force it back to100.
 Check(observerResources.Mp>=mpBefore,"observer no MP decrease across owner cast; live idle regeneration allowed");
 Console.WriteLine("MEIHUA_OBSERVER_EVIDENCE "+Json(new{cast.Sequence,cast.Serial,cancellation,observerMpBefore=mpBefore,observerMpAfter=observerResources.Mp,observerMaxMp=observerResources.MaxMp,events=events.Select(e=>new{e.Kind,e.Start.CasterUid,e.Start.TargetUid,e.Start.CastSerial,e.Start.CastInstance,e.Start.TargetCreationGeneration,e.Damage,e.FinalHp,e.ImpactOrdinal,e.IsCanceled}),opcodes=frames.Where(p=>p.Opcode is 2964 or 2965 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Opcode)}));
}
void CloseObserver()
{
 if(watcher is null)return;
 File.WriteAllLines(Path.Combine(output,"observer-wire.jsonl"),watcherWire!.Observations.Select(p=>JsonSerializer.Serialize(new{p.Upload,p.Timestamp,p.Packet.Opcode,payloadBase64=Convert.ToBase64String(p.Packet.Payload)})));
 peers.Remove(watcher);watcher.Disconnect();watcher.Dispose();watcher=null;watcherWire.Dispose();watcherWire=null;
}
MobileTumoDemoState? State()=>endurance?client.BladeRootEnduranceState:client.BladeRootCombatState;
bool Pending()=>endurance?client.BladeRootEndurancePending:client.BladeRootCombatPending;
string SkillError()=>endurance?client.BladeRootEnduranceError:client.BladeRootCombatError;
bool RequestState()=>endurance?client.RequestBladeRootEnduranceState():client.RequestBladeRootCombatState();
bool CanCast(New_OrdinaryObject t,int id)=>endurance?client.CanCastBladeRootEndurance(t,id):client.CanCastBladeRootCombat(t,id);
bool TryCast(New_OrdinaryObject t,int id)=>endurance?client.TryCastBladeRootEndurance(t,id):client.TryCastBladeRootCombat(t,id);
bool IsTarget(New_OrdinaryObject t)=>endurance?client.IsBladeRootEnduranceTarget(t):client.IsBladeRootCombatTarget(t);
IEnumerable<MobileTumoDemoEvent> Events()=>endurance?client.BladeRootEnduranceEvents:client.BladeRootCombatEvents;

// Inspect the public persisted shape rather than compile a second arithmetic
// implementation into this runner. No optional field gets a synthetic default.
JsonElement Document(object value) => JsonSerializer.SerializeToElement(value, BusinessStore.Json);
JsonElement Snapshot(StoredMobileTumoCast cast)
{
 var doc=Document(cast);
 if(!doc.TryGetProperty("MeihuaSnapshot",out var value)||value.ValueKind!=JsonValueKind.Object)
  throw new InvalidDataException("actual_meihua_snapshot_required");
 return value;
}
void VerifySnapshot(StoredMobileTumoCast cast)
{
 var snapshot=Snapshot(cast);var a=snapshot.GetProperty("Attributes");var g=snapshot.GetProperty("Glove");
 Check(snapshot.GetProperty("Version").GetInt32()==1&&a.GetProperty("Version").GetInt32()==1,"explicit snapshot and witness version1");
 Check(a.GetProperty("ProducerId").GetString()=="NEW-root-L1-route0-finite-attributes-v1"&&a.GetProperty("ProducerHash").GetString() is{Length:64},"strict generic input producer identity retained not original birth");
 Check(new[]{"Strength","RootBone","Dexterity","Energy","Observe"}.All(k=>a.GetProperty(k).GetInt32()==10),"all five10 explicitly persisted by named temporary world producer");
 var world=host.Store.State.MobileTumoWorld!;var player=host.Store.State.AdventurePlayers[character];var actor=host.Store.State.Gameplay.Actors[character];var weapon=MobileTumoEquipmentPolicy.Find(host.Store.State,character)!;
 Check(a.GetProperty("WorldPolicy").GetString()==world.Policy&&a.GetProperty("WorldHash").GetString()==world.Sha256&&a.GetProperty("Character").GetUInt32()==character&&a.GetProperty("Generation").GetInt32()==player.CharacterGeneration,"snapshot binds actual persisted world character and generation");
 Check(a.GetProperty("PlayerLevel").GetInt32()==1&&a.GetProperty("PlayerRoute").GetInt32()==0,"actual L1 route0 explicit in new snapshot");
 Check(a.GetProperty("ActorRevision").GetInt64()>0&&a.GetProperty("ActorRevision").GetInt64()<=actor.Revision&&a.GetProperty("PlayerRevision").GetInt64()>0&&a.GetProperty("PlayerRevision").GetInt64()<=player.Revision&&a.GetProperty("WeaponOwnerRevision").GetInt64()>0&&a.GetProperty("WeaponOwnerRevision").GetInt64()<=weapon.Revision,"accepted three distinct revision sources remain non-future");
 Check(g.GetProperty("WeaponGuid").GetUInt32()==cast.WeaponGuid&&g.GetProperty("WeaponSerial").GetUInt32()==cast.WeaponSerial&&g.GetProperty("SourceInstanceId").GetUInt32()==2&&g.GetProperty("InventoryRevision").GetInt64()==a.GetProperty("WeaponOwnerRevision").GetInt64(),"full real glove instance frozen with own owner revision");
 Check(cast.MagicAttack is null&&cast.PhysicalAttack is null&&cast.OrdinaryAttack is null&&cast.WuyingThree is null&&cast.FollowupImpact is null,"new optional snapshot does not reinterpret legacy attack slots or triple journal");
}
void VerifyDefinition()
{
 var d=State()!.Definitions!.Single(x=>x.DisplaySkillId==Skill);
 Check(d.DefinitionId==Definition&&d.SourceSkillId==2374&&d.Level==1&&d.ManaCost==1,"ordinary catalog exposes exact Meihua source2374 display11063 and original MP1");
 Check(d.ChantMilliseconds==0&&d.ChannelMilliseconds==133&&d.CastMilliseconds==566&&d.NormalStopMilliseconds==1000,"source stages0 133 566 and separately NEW1000ms stop");
 Check(State()!.ActionCatalogVersion==MobileBladeRootCombatContract.ActionCatalogVersion,"live capability matches linked Shared constant not hardcoded next catalog number");
}
string? pendingCopy=null;long pendingSequence=0;string? pendingSnapshot=null;
void CopyPendingAfterActualHit()
{
 if(pendingCopy is not null)return;
 lock(Gate())
 {
  var c=Ledger().Casts[^1];Check(c.Status=="pending"&&c.RootImpact is not null,"real pending receipt after actual root hit before terminal");
  pendingCopy=Path.Combine(output,"pending-hit-copy");pendingSequence=c.Sequence;pendingSnapshot=Json(c.RootImpact!);
  Directory.CreateDirectory(pendingCopy);
  foreach(string file in Directory.GetFiles(activeSave,"*.json"))File.Copy(file,Path.Combine(pendingCopy,Path.GetFileName(file)));
 }
}
StoredMobileTumoCast MeihuaCast(string cancellation="none",bool capturePending=false)
{
 if(cancellation is not("none" or "before-hit" or "after-hit"))throw new ArgumentException(nameof(cancellation));
 Equip(1005);Refresh();Until(()=>CanCast(Target(),Skill),"current Meihua preflight",15);ObserverReady();
 int observerEvents=watcher?.BladeObserverEvents.Count??0,observerWire=watcherWire?.Observations.Count??0,observerMpBefore=watcher is null?0:host.Store.State.MobileMetricRecords[watcherId].Resources.Mp;
 int count=Ledger().Casts.Count,begin=wire!.Observations.Count,mp=Resources().Mp,gas=Ledger().Gas!.Value;
 var priorRandom=host.Store.State.MobileBladeRootCombats![character];object targetCreation=host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity;
 (long Hp,bool Dead,long Revision)? actualHealth=null;
 void ObserveHealth()
 {
  lock(Gate())
  {
   if(actualHealth is not null||Ledger().Casts.Count!=count+1||Ledger().Casts[^1].RootImpact is null)return;
   var live=host.CaptureOrdinaryCreature(8,targetUid);
   if(!ReferenceEquals(live.CreationIdentity,targetCreation))throw new InvalidDataException("unexpected_target_replacement_during_Meihua");
   actualHealth=(live.ResourceState.Hp,live.IsDead,live.Revision);
  }
 }
 lock(Gate()){if(host.BeforeMobileMetricHeartbeatForTest is not null)throw new InvalidOperationException("observer_owned");host.BeforeMobileMetricHeartbeatForTest=id=>{if(id==character)ObserveHealth();};}
 try
 {
  Check(TryCast(Target(),Skill),"actual187 Meihua request");
  Until(()=>Since(begin).Any(x=>!x.Upload&&x.Packet.Opcode==188),"accepted188 before planned interruption");
  var accepted=Ledger().Casts.Last();
  Check(accepted.Sequence==count+1&&accepted.Status=="pending"&&accepted.MpBefore==mp&&accepted.MpAfter==mp-1,"one MP1 acceptance debit before195");
  Check(accepted.GasCost==0&&accepted.GasBefore!.Current==gas&&accepted.GasAfter!.Current==gas&&Ledger().Gas==gas,"source gaslimit not debit or aggregated qi credit");
  Check(accepted.CooldownReadyAtMs-accepted.AcceptedMs==1000,"separately named NEW1000ms cooldown not original raw interval conversion");
  if(cancellation=="after-hit"||capturePending)
  {
   Until(()=>Since(begin).Any(x=>!x.Upload&&x.Packet.Opcode==176&&PlayerPacket(x.Packet)),"one actual176 before tail action");ObserveHealth();
   if(capturePending)CopyPendingAfterActualHit();
  }
  if(cancellation!="none")
  {
   var pos=client.RepeatedPath!.Motion.Position;
   Check(client.RequestRepeatedPath(new(pos.X+.35f,0,pos.Z)),"actual47 interrupt "+cancellation);
  }
  Until(()=>Ledger().Casts.Count==count+1&&Ledger().Casts[^1].Status!="pending"&&!Pending(),"Meihua terminal197",15);ObserveHealth();
  var c=Ledger().Casts[^1];Until(()=>Since(begin).Any(x=>!x.Upload&&x.Packet.Opcode==197&&MobileWorldCodec.DecodeSpellStop(new(197,x.Packet.Payload)).SpellSerial==c.Serial),"terminal197 flushed");
  var observed=Since(begin);var packets=observed.Where(x=>!x.Upload&&PlayerPacket(x.Packet)).Select(x=>x.Packet).ToArray();
  Check(c.DefinitionId==Definition&&c.SourceSkillId==2374&&c.DisplaySkillId==Skill&&c.ManaCost==1,"receipt distinct original root identity");VerifySnapshot(c);
  Check(observed.Count(x=>x.Upload&&x.Packet.Opcode==187)==1,"one real uploaded187 not fake button completion");
  var response=MobileWorldCodec.DecodeSpellCastResponse(new(188,packets.Single(x=>x.Opcode==188).Payload));
  var stop=MobileWorldCodec.DecodeSpellStop(new(197,packets.Single(x=>x.Opcode==197).Payload));
  Check(response.Error==0&&response.SpellSerial==c.Serial&&response.InstanceId!=0&&stop.InstanceId==response.InstanceId&&stop.SpellSerial==c.Serial,"one188 and197 same accepted identity");
  Check(stop.IsCanceled==(cancellation!="none")&&c.Status==(cancellation=="none"?"resolved":"cancelled"),"explicit normal or movement cancellation terminal");
  Check(c.MpAfter==c.MpBefore-1&&Ledger().Gas==gas,"only one MP1 debit no Shaolin gas or qi side effect");
  if(cancellation=="before-hit")
  {
   Check(c.RootImpact is null&&packets.All(x=>x.Opcode is not(195 or 176)),"actual early cancellation no195 or176 or damage receipt");
   Check(Json(priorRandom)==Json(host.Store.State.MobileBladeRootCombats![character]),"cancel before hit consumes no probability or external random draws");
  }
  else
  {
   var impact=c.RootImpact??throw new InvalidDataException("real_primary_impact_missing");var trace=impact.Trace;
   Check(packets.Where(x=>x.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(x=>x.Opcode).SequenceEqual(new ushort[]{188,193,194,195,176,197}),"ordinary exact188 193 194 195 176 197 no child2377 damage");
   var stage=MobileWorldCodec.DecodeSpellStage(new(195,packets.Single(x=>x.Opcode==195).Payload));var hurt=MobileWorldCodec.DecodeUnitHurt(new(176,packets.Single(x=>x.Opcode==176).Payload));
   Check(stage.SpellId==Skill&&stage.SpellSerial==c.Serial&&hurt.SpellId==Skill&&hurt.Attacker==client.HeroGuid&&hurt.Target==Target().Guid,"stages and actual176 owned by accepted Meihua not another root");
   Check(trace.Contract==Arithmetic&&trace.SourceSkillId==2374&&trace.DisplaySkillId==Skill&&trace.RawFactor==100&&trace.FactorProbability==100&&trace.MagicAttack is null&&trace.PhysicalAttack is null,"source five attributes AtoE200 computes raw100 no X30 or fake attack trace");
   Check(hurt.Damage==trace.Damage&&hurt.FinalHp==trace.HpAfter&&trace.HpBefore-trace.HpAfter==trace.Damage,"176 HP and damage equal one actual authority write");
   Check(actualHealth is{} hp&&(hp.Hp==trace.HpAfter||trace.HpAfter==0&&hp.Dead&&hp.Hp==1),"read-only heartbeat observed actual HP after root commit");
   Check(trace.SeedBefore==priorRandom.ProbabilitySeed&&trace.DrawCount==(trace.Outcome=="miss"?1:3)&&host.Store.State.MobileBladeRootCombats![character].ExternalSeed==priorRandom.ExternalSeed&&host.Store.State.MobileBladeRootCombats[character].ExternalDrawCount==priorRandom.ExternalDrawCount,"independent NEW probability flow and zero external attack draws");
   var witness=packets.Where(x=>x.Opcode==2961).Select(x=>x.Json<MobileTumoDemoState>().RootImpact).Single(x=>x is not null)!;
   Check(witness.Ordinal==1&&witness.DefinitionId==Definition&&witness.CastSerial==c.Serial&&witness.Damage==trace.Damage&&witness.HpAfter==trace.HpAfter&&witness.TargetCreationGeneration==c.TargetCreation,"one exact current-target authority witness");
   Check(Events().Count(e=>e.CastSerial==c.Serial&&e.Kind==MobileTumoDemoEventKind.Hurt&&e.ImpactOrdinal==1)==1,"production client consumes exactly one current Meihua hurt event");
  }
  VerifyObserver(c,observerEvents,observerWire,observerMpBefore,cancellation);
  if(cancellation=="before-hit")RejectWire(Skill,MobileBladeCooldownContract.CooldownError);
  if(cancellation!="none")
  {
   Until(()=>ActualIdle()&&client.RepeatedPath is{ActiveOperation:null,CanClick:true,Motion.Moving:false}&&client.MovementWritesCompleted,"cancel path and real49 FIFO completed");
   long terminal=observed.Single(x=>!x.Upload&&x.Packet.Opcode==197).Timestamp,end=Environment.TickCount64+1100;
   Until(()=>Environment.TickCount64>=end,"past original tail and NEW stop after cancellation");
   Check(!Since(begin).Any(x=>!x.Upload&&x.Timestamp>terminal&&PlayerPacket(x.Packet)&&x.Packet.Opcode is 195 or 176),"no late hit after cancelled197");
  }
  Console.WriteLine("MEIHUA_EVIDENCE "+Json(new{mode=endurance?"world50-1440":"world48-144",cancellation,c.Sequence,c.Serial,c.Status,c.Reason,c.MpBefore,c.MpAfter,c.GasCost,snapshot=Snapshot(c),c.RootImpact,actualHealth=actualHealth is{} ah?new{ah.Hp,ah.Dead,ah.Revision}:null}));
  Replay(observed.Single(x=>x.Upload&&x.Packet.Opcode==187).Packet);return c;
 }
 finally{lock(Gate())host.BeforeMobileMetricHeartbeatForTest=null;}
}
void RetirePendingScope()
{
 Equip(1005);Refresh();Until(()=>CanCast(Target(),Skill),"scope retirement Meihua ready");
 int begin=wire!.Observations.Count,count=Ledger().Casts.Count,mp=Resources().Mp,gas=Ledger().Gas!.Value;
 Check(TryCast(Target(),Skill),"actual187 before scope departure");
 Until(()=>Since(begin).Any(x=>!x.Upload&&x.Packet.Opcode==188),"actual188 before ordinary leave");
 var accepted=Ledger().Casts[^1];var rng=Json(host.Store.State.MobileBladeRootCombats![character]);
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"ordinary leave transaction retires Meihua");
 int afterLeave=wire.Observations.Count;Enter(true);Refresh();
 var c=Ledger().Casts[^1];
 Check(Ledger().Casts.Count==count+1&&c.Status=="cancelled"&&c.Reason=="accepted_departure","exact accepted_departure durable cancellation");
 Check(c.RootImpact is null&&c.MpBefore==mp&&c.MpAfter==mp-1&&Ledger().Gas==gas,"scope early cancellation keeps one MP1 no hit no gas credit");
 Check(Json(host.Store.State.MobileBladeRootCombats![character])==rng&&Snapshot(c).GetRawText()==Snapshot(accepted).GetRawText(),"scope retirement preserves exact accepted witness and RNG");
 long end=Environment.TickCount64+1100;Until(()=>Environment.TickCount64>=end,"retired scope beyond root tail");
 Check(!Since(afterLeave).Any(x=>!x.Upload&&PlayerPacket(x.Packet)&&x.Packet.Opcode is 176 or 188 or 193 or 194 or 195 or 197),"new selection cannot inherit old Meihua timer");
}
void EnsureRespawn(StoredMobileTumoCast lethal)
{
 var old=Target();object oldCreation=old.CreationIdentity,serverCreation=host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity;int begin=wire!.Observations.Count;
 Until(()=>host.CaptureOrdinaryCreature(8,targetUid).IsDead&&old.Snapshot().Body.Unit.IsDead,"actual171 from Meihua lethal176");
 var dead=host.InspectMobileCombatRespawnWait(targetUid);Check(dead.DelayFrames==540&&dead.Runtime.IsDead,"source540-frame respawn gate");
 Until(()=>!ReferenceEquals(host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity,serverCreation)&&client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} fresh&&!ReferenceEquals(fresh.CreationIdentity,oldCreation)&&State() is{TargetKnown:true,Available:true},"actual540 and replacement83 82",40);
 var lifecycle=Since(begin).Where(x=>!x.Upload&&x.Packet.Opcode is 82 or 83).Where(x=>new Jianxia2.MobileWorldProtocol.PacketReader(x.Packet.Payload).Guid()==ObjGuid.Create(targetUid,10)).Select(x=>x.Packet.Opcode).ToArray();
 int maximum=endurance?1440:144;var freshServer=host.CaptureOrdinaryCreature(8,targetUid);
 Check(lifecycle.SequenceEqual(new ushort[]{83,82})&&freshServer.ResourceState.Hp==maximum&&State()!.TargetCreationGeneration!=lethal.TargetCreation,"actual new creation full HP and new authority generation");
 Check(!Since(begin).Any(x=>!x.Upload&&x.Packet.Opcode==176&&PlayerPacket(x.Packet)),"old Meihua cannot hit replacement target");
}
void CloseCurrent(string label)
{
 CaptureWire(label);client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire?.Dispose();wire=null;
}
void ColdLogin(string path,string label,bool pending)
{
 activeSave=path;host=NewHost();host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);
 Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),label+" actual TCP");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,label+" actual auth");Enter(true);Refresh();
 if(pending)
 {
  var c=Ledger().Casts.Single(x=>x.Sequence==pendingSequence);
  Check(c.Status=="cancelled"&&c.Reason=="interrupted_scope_or_cold_load"&&Json(c.RootImpact!)==pendingSnapshot,"cold pending keeps exact committed hit and cancels without resume");
  long end=Environment.TickCount64+1100;Until(()=>Environment.TickCount64>=end,"cold pending beyond terminal clock");
 }
 Check(!wire.Observations.Any(x=>!x.Upload&&x.Packet.Opcode is 176 or 188 or 193 or 194 or 195 or 197),label+" no replayed gameplay or damage");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,label+" ordinary leave");CloseCurrent(label);
}
StoredAggregatedQiOwner? JointQi()=>host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character);
string MeihuaMarker()=>Json(new{Ledger().MeihuaValuePolicyId,Ledger().MeihuaValuePolicySha256,Ledger().MeihuaValuePolicyFirstSequence});
StoredMobileTumoCast JointBladeCast(int display)
{
 if(!endurance||display is not(11926 or 11931))throw new InvalidOperationException("joint_combo_endurance_domain");
 bool lieyang=display==11931;int expectedHits=lieyang?2:1;
 Equip(1001);Refresh();Until(()=>CanCast(Target(),display),"joint actual blade preflight "+display,15);
 if(watcher is not null)Until(()=>watcher.CanUseBladeObserverComplete&&watcher.RemotePlayerScope?.Registry.FindController(ObjGuid.Create(character,11))?.Snapshot().Body is PlayerCreateBody p&&p.Player.VisibleEquipment.SingleOrDefault(i=>i.Slot==10)?.Item.TypeId==1001,"joint observer current real blade");
 int begin=wire!.Observations.Count,count=Ledger().Casts.Count,mp=Resources().Mp,gas=Ledger().Gas!.Value;
 int observerWire=watcherWire?.Observations.Count??0;long observerEvent=watcher?.BladeObserverEvents.LastOrDefault()?.Sequence??0;
 string marker=MeihuaMarker(),priorMeihua=Json(Ledger().Casts.Where(c=>c.DefinitionId==Definition).ToArray());
 var qi=JointQi();int qiBefore=qi?.Current??MobileAggregatedQiRootContract.Initial;long qiRevision=qi?.Revision??0;
 object creation=host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity;
 Check(TryCast(Target(),display),"joint real187 "+display);
 Until(()=>Ledger().Casts.Count==count+1&&Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==188),"joint actual188");
 var accepted=Ledger().Casts[^1];
 Check(accepted.MpBefore==mp&&accepted.MpAfter==mp-(lieyang?0:1)&&accepted.GasCost==0&&Ledger().Gas==gas,"joint one accepted MP debit independent Shaolin Gas");
 var health=new List<object>();
 for(int ordinal=1;ordinal<=expectedHits;ordinal++)
 {
  Until(()=>MobileBladeRootCombatPolicy.Impacts(Ledger().Casts[^1]).Count>=ordinal,"joint actual committed ordinal "+ordinal);
  lock(Gate())
  {
   var impacts=MobileBladeRootCombatPolicy.Impacts(Ledger().Casts[^1]);var impact=impacts[ordinal-1];var live=host.CaptureOrdinaryCreature(8,targetUid);
   Check(impacts.Count==ordinal&&ReferenceEquals(live.CreationIdentity,creation)&&live.ResourceState.Hp==impact.Trace.HpAfter,"joint immediate actual HP equals independently committed ordinal "+ordinal);
   health.Add(new{ordinal,live.ResourceState.Hp,live.Revision,impact.Trace.HpBefore,impact.Trace.Damage,impact.Trace.HpAfter});
  }
 }
 Until(()=>Ledger().Casts[^1].Status!="pending"&&!Pending(),"joint real terminal197",15);
 var c=Ledger().Casts[^1];Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==197&&MobileWorldCodec.DecodeSpellStop(new(197,p.Packet.Payload)).SpellSerial==c.Serial),"joint197 flush");
 var observed=Since(begin);var packets=observed.Where(p=>!p.Upload&&PlayerPacket(p.Packet)).Select(p=>p.Packet).ToArray();var committed=MobileBladeRootCombatPolicy.Impacts(c);
 string expectedDefinition=lieyang?MobileAggregatedQiRootContract.LieyangDefinitionId:MobileAggregatedQiRootContract.YangyanDefinitionId;
 Check(c.DefinitionId==expectedDefinition&&c.SourceSkillId==(lieyang?1056:2458)&&c.DisplaySkillId==display&&c.Status=="resolved"&&c.MeihuaSnapshot is null&&c.AggregatedQi is not null,"joint distinct blade definition and stamp no Meihua snapshot");
 Check(observed.Count(p=>p.Upload&&p.Packet.Opcode==187)==1&&committed.Count==expectedHits,"joint one187 owns exact source impact plan");
 var response=MobileWorldCodec.DecodeSpellCastResponse(new(188,packets.Single(p=>p.Opcode==188).Payload));var stop=MobileWorldCodec.DecodeSpellStop(new(197,packets.Single(p=>p.Opcode==197).Payload));
 Check(response.Error==0&&response.SpellSerial==c.Serial&&response.InstanceId!=0&&stop.SpellSerial==c.Serial&&stop.InstanceId==response.InstanceId&&!stop.IsCanceled,"joint188 and197 same identity");
 var sequence=new List<ushort>{188,193,194,195};sequence.AddRange(Enumerable.Repeat((ushort)176,expectedHits));sequence.Add(197);
 Check(packets.Where(p=>p.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Opcode).SequenceEqual(sequence),"joint one195 each real176 exact order");
 var hurts=packets.Where(p=>p.Opcode==176).Select(p=>MobileWorldCodec.DecodeUnitHurt(new(176,p.Payload))).ToArray();
 var witnesses=packets.Where(p=>p.Opcode==2961).Select(p=>p.Json<MobileTumoDemoState>().RootImpact).OfType<MobileBladeRootImpactWitness>().ToArray();
 Check(witnesses.Length==expectedHits&&witnesses.Select(w=>w.Ordinal).SequenceEqual(Enumerable.Range(1,expectedHits)),"joint every committed ordinal has current witness");
 for(int i=0;i<expectedHits;i++)
 {
  var trace=committed[i].Trace;var hurt=hurts[i];
  Check(trace.SourceSkillId==(lieyang?(i==0?1056:1069):2458)&&trace.DisplaySkillId==display&&hurt.SpellId==display&&hurt.Attacker==client.HeroGuid&&hurt.Target==Target().Guid&&hurt.Damage==trace.Damage&&hurt.FinalHp==trace.HpAfter&&trace.HpBefore-trace.HpAfter==trace.Damage&&witnesses[i].Damage==trace.Damage&&witnesses[i].HpAfter==trace.HpAfter,"joint source and actual HP conservation ordinal "+(i+1));
  if(i>0)Check(trace.SeedBefore==committed[i-1].Trace.SeedAfter&&trace.PhysicalAttack!.ExternalSeedBefore==committed[i-1].Trace.PhysicalAttack!.ExternalSeedAfter,"joint two independent random streams contiguous");
 }
 if(lieyang)Check(c.LieyangTwo!.Impacts.Select(i=>i.ElapsedFromAcceptanceMs).Zip(new[]{333,599}).All(p=>p.First>=p.Second),"joint source-plan real monotonic333/599 not compressed");
 int expectedQi=lieyang?qiBefore-1:Math.Min(MobileAggregatedQiRootContract.Capacity,qiBefore+1);
 Check(JointQi() is{} q&&q.Current==expectedQi&&q.Revision==qiRevision+1&&client.AggregatedQi?.Current==expectedQi&&client.AggregatedQi?.Revision==q.Revision,"joint independent durable and public qi exact one change");
 Check(MeihuaMarker()==marker&&Json(Ledger().Casts.Where(x=>x.DefinitionId==Definition).ToArray())==priorMeihua,"joint blades preserve exact accepted Meihua value policy and history");
 if(watcher is not null)
 {
  Until(()=>watcher.BladeObserverEvents.Any(e=>e.Sequence>observerEvent&&e.Kind==MobileTumoDemoEventKind.Stop&&e.Start.CastSerial==c.Serial),"joint observer real197");
  var frames=watcherWire!.Observations.Skip(observerWire).Where(p=>!p.Upload&&p.Packet.Opcode is 2964 or 193 or 194 or 195 or 2965 or 176 or 197).Where(p=>p.Packet.Opcode!=176||MobileWorldCodec.DecodeUnitHurt(new(176,p.Packet.Payload)).Attacker==client.HeroGuid).Select(p=>p.Packet).ToArray();
  var start=frames.Single(p=>p.Opcode==2964).Json<MobileBladeObserverStart>();
  Check(start.ObserverCharacterId==watcherId&&start.CasterUid==character&&start.Definition!.DefinitionId==expectedDefinition&&MobileBladeObserverContract.IsStartValid(start),"joint observer typed blade public start");
  var expected=new List<ushort>{2964,193,194,195};for(int i=0;i<expectedHits;i++){expected.Add(2965);expected.Add(176);}expected.Add(197);
  Check(frames.Select(p=>p.Opcode).SequenceEqual(expected)&&!watcherWire.Observations.Skip(observerWire).Any(p=>!p.Upload&&p.Packet.Opcode==188),"joint observer exact witness176 pairs no owner188");
  var effects=frames.Where(p=>p.Opcode==2965).Select(p=>p.Json<MobileBladeObserverImpact>()).ToArray();
  for(int i=0;i<expectedHits;i++)Check(MobileBladeObserverContract.IsImpactValid(effects[i],start)&&effects[i].Witness!.Ordinal==i+1&&effects[i].Witness!.Damage==committed[i].Trace.Damage&&effects[i].Witness!.HpAfter==committed[i].Trace.HpAfter,"joint observer same authoritative ordinal "+(i+1));
  Check(watcher.BladeObserverEvents.Where(e=>e.Sequence>observerEvent).Count(e=>e.Kind==MobileTumoDemoEventKind.Hurt)==expectedHits&&host.Store.State.MobileAggregatedQi?.GetValueOrDefault(watcherId)is null&&watcher.AggregatedQi is{Activated:false}&&host.Store.State.MobileTumoCasts![watcherId].Casts.Count==0,"joint observer cannot gain caster resource or ledger");
 }
 string exactQi=Json(JointQi()!);Replay(observed.Single(p=>p.Upload&&p.Packet.Opcode==187).Packet);Check(Json(JointQi()!)==exactQi,"joint duplicate never repeats qi cost or gain");
 Console.WriteLine("JOINT_BLADE_EVIDENCE "+Json(new{character,c.DefinitionId,c.Sequence,c.Serial,c.Status,c.MpBefore,c.MpAfter,c.AggregatedQi,impacts=committed,actualHealth=health,qi=JointQi(),meihuaMarker=marker}));return c;
}
void JointCombo()
{
 Check(endurance&&observerMode&&Ledger().Casts.Last().DefinitionId==Definition&&JointQi()is null,"joint begins with real Meihua and no qi owner");
 string marker=MeihuaMarker();var first=Ledger().Casts.Last();
 var yangyan=JointBladeCast(11926);RetireEnemyEngagement();var lieyang=JointBladeCast(11931);RetireEnemyEngagement();
 string qi=Json(JointQi()!);var last=MeihuaCast();
 Check(last.AggregatedQi is null&&last.MeihuaSnapshot is not null&&Json(JointQi()!)==qi&&MeihuaMarker()==marker,"joint return to glove Meihua does not borrow or mutate qi owner");
 Check(new[]{first.Sequence,yangyan.Sequence,lieyang.Sequence,last.Sequence}.SequenceEqual(Enumerable.Range((int)first.Sequence,4).Select(i=>(long)i)),"same actual character consecutive2374_2458v2_1056_2374");
 Console.WriteLine("JOINT_COMBO_PASS "+Json(new{character,sequences=new[]{first.Sequence,yangyan.Sequence,lieyang.Sequence,last.Sequence},definitions=new[]{first.DefinitionId,yangyan.DefinitionId,lieyang.DefinitionId,last.DefinitionId},qi=JointQi(),meihuaMarker=MeihuaMarker()}));
 RetireEnemyEngagement();
}
void ColdCatalog22()
{
 string? original=Environment.GetEnvironmentVariable("MEIHUA_PRIOR22");if(string.IsNullOrWhiteSpace(original))return;
 string copy=Path.Combine(output,"prior-catalog22-cold-copy");Directory.CreateDirectory(copy);
 foreach(string f in Directory.GetFiles(original,"*.json"))File.Copy(f,Path.Combine(copy,Path.GetFileName(f)));
 byte[] a=File.ReadAllBytes(Path.Combine(copy,"business-world.json")),b=File.ReadAllBytes(Path.Combine(copy,"mobile-bootstrap-save.json"));
 var before=JsonSerializer.Deserialize<OnlineState>(a,BusinessStore.Json)!;
 Check(before.MobileTumoCasts!.Values.SelectMany(o=>o.Casts).Any(c=>c.DefinitionId==Definition&&c.MeihuaSnapshot is not null)&&before.MobileAggregatedQi is null,"real private22 fixture has Meihua snapshots and no future qi owner");
 bool oldEndurance=before.MobileTumoWorld!.Version==50;string[] oldCli=cli.Select(x=>x==save?copy:x=="--mobile-blade-root-combat"||x=="--mobile-blade-root-endurance"?oldEndurance?"--mobile-blade-root-endurance":"--mobile-blade-root-combat":x).ToArray();
 var oldOptions=MobileBootstrapLaunch.Parse(oldCli)!;var oldHost=new BusinessServer(new(business,copy,args[1],0,AdventureNavigationPath:east,MobileBootstrap:oldOptions));
 Check(Json(oldHost.Store.State)==Json(before)&&oldHost.Store.State.MobileAggregatedQi is null,"current23 cold reads exact22 history without qi activation or reinterpretation");oldHost.DisposeAsync().AsTask().GetAwaiter().GetResult();
 Check(a.SequenceEqual(File.ReadAllBytes(Path.Combine(copy,"business-world.json")))&&b.SequenceEqual(File.ReadAllBytes(Path.Combine(copy,"mobile-bootstrap-save.json"))),"real private22 copied bytes unchanged by current Host constructor");
 Check(a.SequenceEqual(File.ReadAllBytes(Path.Combine(original,"business-world.json")))&&b.SequenceEqual(File.ReadAllBytes(Path.Combine(original,"mobile-bootstrap-save.json"))),"original frozen22 source save never modified");
}

try
{
 Check(BladeRootCombatDefinitions.Catalog18All.Count==13&&BladeRootEnduranceDefinitions.Catalog18All.Count==13,"frozen thirteen-root prefix retained");
 // This gate deliberately fails on an old Host: a compiled test is not a
 // claimed runtime integration. The newer definition must actually be linked.
 Check(BladeRootCombatDefinitions.All.Any(x=>x.DefinitionId==Definition),"linked Host actually registers Meihua ordinary root");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"actual loopback TCP transparent observer");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});Check(auth.Success&&auth.PlayerRootCatalogVersion==MobileBladeRootCombatContract.ActionCatalogVersion,"ordinary authenticated current capability");NewCharacter();VerifyDefinition();SetupObserver();
 RejectWire(Skill,MobileLuohanRootContract.WeaponRequiredError);
 var normal=MeihuaCast(capturePending:true);RetireEnemyEngagement();
 if(Environment.GetEnvironmentVariable("MEIHUA_COMBO")=="1")JointCombo();
 // Early-cancel path retains its cooldown and MP debit; no fake clock advance.
 var early=MeihuaCast("before-hit");RetireEnemyEngagement();
 var late=MeihuaCast("after-hit");if(late.RootImpact!.Trace.HpAfter==0)EnsureRespawn(late);RetireEnemyEngagement();
 RetirePendingScope();
 int naturalCasts=0;StoredMobileTumoCast? lethal=null;
 if(!endurance)
 {
  while(naturalCasts<16)
  {
   var c=MeihuaCast();naturalCasts++;if(c.RootImpact!.Trace.HpAfter==0){lethal=c;break;}RetireEnemyEngagement();
  }
  Check(lethal is not null,"natural Meihua lethal reached without injected HP seed or clock");EnsureRespawn(lethal!);
 }
 CloseObserver();Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"ordinary leave before cold");string exact=Json(host.Store.State);CloseCurrent("pre-cold");
 host=NewHost();Check(Json(host.Store.State)==exact,"full cold state preserves exact snapshots fees histories random cursors");host.DisposeAsync().AsTask().GetAwaiter().GetResult();ColdLogin(save,"cold-completed",false);
 Check(pendingCopy is not null,"real pending snapshot was captured");ColdLogin(pendingCopy!,"cold-pending",true);
 if(args.Length==4)
 {
  string original=Path.GetFullPath(args[3]),copy=Path.Combine(output,"prior-cold-copy");Directory.CreateDirectory(copy);
  foreach(string file in Directory.GetFiles(original,"*.json"))File.Copy(file,Path.Combine(copy,Path.GetFileName(file)));
  byte[] a=File.ReadAllBytes(Path.Combine(copy,"business-world.json")),b=File.ReadAllBytes(Path.Combine(copy,"mobile-bootstrap-save.json"));var before=JsonSerializer.Deserialize<OnlineState>(a,BusinessStore.Json)!;
  Check(before.MobileTumoCasts!.Values.SelectMany(x=>x.Casts).All(c=>!Document(c).TryGetProperty("MeihuaSnapshot",out var s)||s.ValueKind==JsonValueKind.Null),"prior real generated-test receipts have no new Meihua snapshot");
  bool oldEndurance=before.MobileTumoWorld!.Version==50;string[] oldCli=cli.Select(x=>x==save?copy:x=="--mobile-blade-root-combat"||x=="--mobile-blade-root-endurance"?oldEndurance?"--mobile-blade-root-endurance":"--mobile-blade-root-combat":x).ToArray();
  var oldOptions=MobileBootstrapLaunch.Parse(oldCli)!;var oldHost=new BusinessServer(new(business,copy,args[1],0,AdventureNavigationPath:east,MobileBootstrap:oldOptions));
  Check(Json(oldHost.Store.State)==Json(before),"actual prior cold load preserves old receipt meaning and all snapshots");oldHost.DisposeAsync().AsTask().GetAwaiter().GetResult();
  Check(a.SequenceEqual(File.ReadAllBytes(Path.Combine(copy,"business-world.json")))&&b.SequenceEqual(File.ReadAllBytes(Path.Combine(copy,"mobile-bootstrap-save.json"))),"prior save bytes remain unchanged");
 }
 ColdCatalog22();
 File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,checks,observerMode,jointCombo=Environment.GetEnvironmentVariable("MEIHUA_COMBO")=="1",priorCatalog22=Environment.GetEnvironmentVariable("MEIHUA_PRIOR22")is not null,mode=endurance?"world50-endurance1440":"world48-standard144",naturalCasts,catalog=MobileBladeRootCombatContract.ActionCatalogVersion,definition=Definition,transport="real BusinessServer TCP and production networking",testSubstitutes="none for HP RNG attributes clock or transport; read-only live heartbeat inspection; historical fixtures are generated cloud test accounts not user accounts",originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true}));
 Console.WriteLine("MEIHUA_ACTUAL_TCP_PASS "+checks);
}
catch(Exception e)
{
 Directory.CreateDirectory(output);CaptureWire("failure");File.WriteAllText(Path.Combine(output,"failure.txt"),e.ToString());
 Console.WriteLine("FAILURE_STATE "+Json(new{phase=client.Phase.ToString(),client.Failure,error=SkillError(),state=State(),casts=character==0?null:Ledger()}));throw;
}
finally{AppDomain.CurrentDomain.FirstChanceException-=observedError;CloseObserver();client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{wire?.Dispose();}}
