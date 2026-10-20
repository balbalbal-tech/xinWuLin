using C=Jianxia2.Shared.MobileAggregatedQiExtensionContract;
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
if(args.Length!=3)throw new ArgumentException("source-root original-maps fresh-output [prior-generated-test-save]");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;uint character=0,targetUid=28732;bool endurance=Environment.GetEnvironmentVariable("QI24_MODE")=="endurance";string activeSave=save;
string? prior23=Environment.GetEnvironmentVariable("QI24_PRIOR23"),prior27=Environment.GetEnvironmentVariable("QI28_PRIOR27");
if(prior23 is not null&&prior27 is not null)throw new ArgumentException("one historical fixture only");
string? priorPath=prior27??prior23;using var priorResume=priorPath is null?null:JsonDocument.Parse(File.ReadAllBytes(Path.Combine(priorPath,"private-resume.json")));
byte[]? oldWorldBytes=null;string? oldLegacyJson=null;string[]? oldCastPrefix=null;string? oldQiongtuMarker=null,oldWuxiang=null;
if(priorResume is not null)
{
 if(!endurance||!priorResume.RootElement.GetProperty("syntheticCloudTestOnly").GetBoolean())throw new InvalidDataException("only actual generated cloud fixture admitted");
 string oldSave=Path.Combine(priorPath!,"save");Directory.CreateDirectory(save);foreach(string f in Directory.GetFiles(oldSave,"*.json"))File.Copy(f,Path.Combine(save,Path.GetFileName(f)));oldWorldBytes=File.ReadAllBytes(Path.Combine(oldSave,"business-world.json"));
}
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
bool observerMode=Environment.GetEnvironmentVariable("QI24_OBSERVER")=="1";
var peers=new List<MobileBootstrapClient>{primaryClient};
long lastPump=Stopwatch.GetTimestamp();string username="meihua"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
if(priorResume is not null){username=priorResume.RootElement.GetProperty("username").GetString()!;password=priorResume.RootElement.GetProperty("password").GetString()!;character=priorResume.RootElement.GetProperty("character").GetUInt32();oldLegacyJson=JsonSerializer.Serialize(host.Store.State.MobileAggregatedQi,BusinessStore.Json);oldCastPrefix=host.Store.State.MobileTumoCasts![character].Casts.Select(c=>JsonSerializer.Serialize(c,BusinessStore.Json)).ToArray();if(prior27 is not null){oldQiongtuMarker=QiongtuMarker();oldWuxiang=Json(host.Store.State.MobileMetricRecords[character].Wuxiang!);}}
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
string QiongtuMarker()=>Json(new{Ledger().QiongtuPolicyId,Ledger().QiongtuPolicySha256,Ledger().QiongtuPolicyFirstSequence});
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
 File.WriteAllLines(Path.Combine(output,label+"-wire.jsonl"),wire.Observations.Where(p=>p.Packet.Opcode is 187 or 188 or 193 or 194 or 195 or 176 or 197 or 47 or 49 or 98 or 100 or 2961 or 417 or 2967 or 2968 or 2969 or 82 or 83 or 85 or 171 or 2962 or 2963 or 2964 or 2965 or 88 or 89 or 102 or 103 or 109)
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
bool PlayerPacket(Jianxia2.Shared.Packet p)=>p.Opcode switch
{
 176=>MobileWorldCodec.DecodeUnitHurt(new(176,p.Payload)).Attacker==client.HeroGuid,
 193 or 194 or 195=>MobileWorldCodec.DecodeSpellStage(new(p.Opcode,p.Payload)).Caster==client.HeroGuid,
 197=>MobileWorldCodec.DecodeSpellStop(new(197,p.Payload)).Caster==client.HeroGuid,_=>true
};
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
 if(watcher is not null)
 {
  var received=watcherWire!.Observations.Skip(observerWire).Where(x=>!x.Upload&&x.Packet.Opcode is 2964 or 2965 or 193 or 194 or 195 or 176 or 197).ToArray();
  Console.WriteLine("REPLAY_OBSERVER_DIAGNOSTIC "+Json(new{beforeEvents=observerEvents,afterEvents=watcher.BladeObserverEvents.Count,packets=received.Select(x=>new{x.Packet.Opcode,own=PlayerPacket(x.Packet),payloadBase64=Convert.ToBase64String(x.Packet.Payload)})}));
  Check(watcher.BladeObserverEvents.Count==observerEvents&&!received.Any(x=>PlayerPacket(x.Packet)),"real captured replay no owner observer publication or stages; unrelated NPC traffic distinct");
 }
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
void CloseObserver()
{
 if(watcher is null)return;
 File.WriteAllLines(Path.Combine(output,"observer-wire.jsonl"),watcherWire!.Observations.Where(p=>p.Packet.Opcode is 187 or 188 or 193 or 194 or 195 or 176 or 197 or 47 or 49 or 98 or 100 or 2961 or 417 or 2967 or 2968 or 2969 or 82 or 83 or 85 or 171 or 2962 or 2963 or 2964 or 2965 or 88 or 89 or 102 or 103 or 109).Select(p=>JsonSerializer.Serialize(new{p.Upload,p.Timestamp,p.Packet.Opcode,payloadBase64=Convert.ToBase64String(p.Packet.Payload)})));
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

StoredAggregatedQiExtensionOwner? Qi()=>host.Store.State.MobileAggregatedQiExtensions?.GetValueOrDefault(character);
string? pendingCopy=null;long pendingSequence=0;string? pendingAccepted=null;
void ObserverReady(uint weapon)
{
 if(watcher is null)return;
 Until(()=>watcher.CanUseBladeObserverComplete&&watcher.RemotePlayerScope?.Registry.FindController(ObjGuid.Create(character,11))?.Snapshot().Body is PlayerCreateBody p&&p.Player.VisibleEquipment.SingleOrDefault(i=>i.Slot==10)?.Item.TypeId==weapon,"observer knows exact owner weapon "+weapon);
}
StoredMobileTumoCast Cast(int display,string cancellation="none",bool capturePending=false,int transientAttempt=0)
{
 if(display is not(11063 or 11065 or 11926 or 11931 or 11802)||cancellation is not("none" or "early" or "between"))throw new ArgumentException("typed fixture domain");
 bool jingang=display==11065,meihua=display==11063,lieyang=display==11931,qiongtu=display==11802;uint weapon=qiongtu?1009u:meihua||jingang?1005u:1001u;
 string expected=display switch{11063=>C.MeihuaDefinitionId,11065=>C.JingangDefinitionId,11926=>C.YangyanDefinitionId,11802=>MobileQiongtuRootContract.DefinitionId,_=>C.LieyangDefinitionId};
 Equip(weapon);Refresh();
 var positionBefore=Actual().State.Position;var npcBefore=host.CaptureOrdinaryCreature(8,targetUid).Position;
 if(MetricPoint.Distance(positionBefore,new(npcBefore.X,npcBefore.Z))>.85)WalkTo(npcBefore.X,npcBefore.Z);
 Until(()=>{var p=Target().Snapshot().Body.Locatable.Position;var n=host.CaptureOrdinaryCreature(8,targetUid).Position;return MetricPoint.Distance(new(p.X,p.Z),new(n.X,n.Z))<.12;},"current target wire position near real authority, no substitution");
 Until(()=>CanCast(Target(),display),"exact current preflight "+display,15);ObserverReady(weapon);
 int begin=wire!.Observations.Count,observerBegin=watcherWire?.Observations.Count??0;long observerEvent=watcher?.BladeObserverEvents.LastOrDefault()?.Sequence??0;
 int count=Ledger().Casts.Count,mp=Resources().Mp,gas=Ledger().Gas!.Value,balance=Qi()?.Current??host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character)?.Current??1;long qiRevision=Qi()?.Revision??host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character)?.Revision??0;var rng=host.Store.State.MobileBladeRootCombats![character];
 string legacy=Json(host.Store.State.MobileAggregatedQi!);object targetLife=host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity;
 Check(TryCast(Target(),display),"actual187 "+display);Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==188),"actual accepted188");
 var actualResponse=MobileWorldCodec.DecodeSpellCastResponse(new(188,Since(begin).First(p=>!p.Upload&&p.Packet.Opcode==188).Packet.Payload));
 if(actualResponse.Error!=0)
 {
  Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==2961&&p.Packet.Json<MobileTumoDemoState>().Code.Length>0),"rejected cast exact reason");
  Check(SkillError()=="mobile_tumo_position_or_range"&&transientAttempt<3&&Ledger().Casts.Count==count&&Json(host.Store.State.MobileBladeRootCombats![character])==Json(rng)&&Json(host.Store.State.MobileAggregatedQi!)==legacy,"only real moving-target range denial retried without accepted history or RNG");
  Console.WriteLine("ACTUAL_RANGE_RETRY "+Json(new{transientAttempt,code=SkillError(),actual=Actual().State.Position,npc=host.CaptureOrdinaryCreature(8,targetUid).Position,wire=Target().Snapshot().Body.Locatable.Position}));
  RetireEnemyEngagement();return Cast(display,cancellation,capturePending,transientAttempt+1);
 }
 var accepted=Ledger().Casts[^1];int debit=jingang?2:lieyang?1:0;
 Check(accepted.DefinitionId==expected&&accepted.Sequence==count+1&&(qiongtu?accepted.AggregatedQiExtension is null&&accepted.QiongtuSnapshot is not null:accepted.AggregatedQiExtension is not null&&accepted.QiongtuSnapshot is null)&&accepted.AggregatedQi is null,"exact new identity and separate extension stamp "+display);
 Check(Qi() is{} q&&q.Current==balance-debit&&q.Revision==qiRevision+(debit>0?1:0)&&accepted.MpBefore==mp&&accepted.MpAfter==mp-(jingang||lieyang?0:1)&&Ledger().Gas==gas,"accepted exact cost once separate MP Gas Qi "+display);
 if(cancellation=="between"||capturePending)
 {
  if(!jingang)throw new InvalidOperationException("between fixture only jingang cleanup");
  Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==195),"actual195 before Cleanup866");
  Check(Ledger().Casts[^1].RootImpact is null&&Ledger().Casts[^1].JingangCleanup is null&&Since(begin).All(p=>p.Upload||!PlayerPacket(p.Packet)||p.Packet.Opcode!=176),"Cast2 at266 emits no damage before Cleanup3");
  if(capturePending)
  {
   lock(Gate())
   {
    var c=Ledger().Casts[^1];Check(c.Status=="pending"&&c.RootImpact is null,"actual pending no-hit durable copy");pendingCopy=Path.Combine(output,"pending-cleanup-copy");pendingSequence=c.Sequence;pendingAccepted=Json(c);Directory.CreateDirectory(pendingCopy);foreach(string f in Directory.GetFiles(activeSave,"*.json"))File.Copy(f,Path.Combine(pendingCopy,Path.GetFileName(f)));
   }
  }
 }
 if(cancellation!="none"){var pos=client.RepeatedPath!.Motion.Position;Check(client.RequestRepeatedPath(new(pos.X+.25f,0,pos.Z)),"actual47 cancel "+cancellation);}
 Until(()=>Ledger().Casts.Count==count+1&&Ledger().Casts[^1].Status!="pending"&&!Pending(),"real terminal197",15);
 var done=Ledger().Casts[^1];Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==197&&MobileWorldCodec.DecodeSpellStop(new(197,p.Packet.Payload)).SpellSerial==done.Serial),"terminal flush");
 var observations=Since(begin);var frames=observations.Where(p=>!p.Upload&&PlayerPacket(p.Packet)).ToArray();var impacts=MobileBladeRootCombatPolicy.Impacts(done);
 var response=MobileWorldCodec.DecodeSpellCastResponse(new(188,frames.Single(p=>p.Packet.Opcode==188).Packet.Payload));var stop=MobileWorldCodec.DecodeSpellStop(new(197,frames.Single(p=>p.Packet.Opcode==197).Packet.Payload));
 Check(response.Error==0&&response.InstanceId==stop.InstanceId&&response.SpellSerial==done.Serial&&stop.SpellSerial==done.Serial&&stop.IsCanceled==(cancellation!="none"),"188 197 exact identity cancellation "+display);
 Check(done.Status==(cancellation=="none"?"resolved":"cancelled")&&observations.Count(p=>p.Upload&&p.Packet.Opcode==187)==1,"one actual accepted root terminal "+display);
 int expectedHits=cancellation=="none"?(lieyang&&impacts[0].Trace.HpAfter>0?2:1):0;
 Check(impacts.Count==expectedHits&&frames.Count(p=>p.Packet.Opcode==176)==expectedHits,"every damage is one real committed ordinal "+display);
 int gain=cancellation=="none"&&(meihua||display==11926)?1:0;int expectedQi=Math.Min(3,balance-debit+gain);
 Check(Qi()!.Current==expectedQi&&Qi()!.Revision==qiRevision+(debit>0?1:0)+gain&&client.AggregatedQi?.Current==expectedQi&&client.AggregatedQi?.Revision==Qi()!.Revision,"durable and public qi exact cost gain no refund "+display);
 Check(Json(host.Store.State.MobileAggregatedQi!)==legacy&&Ledger().Gas==gas,"legacy owner and Shaolin Gas unchanged "+display);
 if(expectedHits==0)
 {
  Check(Json(host.Store.State.MobileBladeRootCombats![character])==Json(rng)&&done.RootImpact is null&&done.JingangCleanup is null,"cancel no trace HP or random draws");
  if(cancellation=="early")Check(frames.All(p=>p.Packet.Opcode!=195),"early cancel no195");else Check(frames.Count(p=>p.Packet.Opcode==195)==1,"between cancel retains actual195 without176");
 }
 else
 {
  var hurts=frames.Where(p=>p.Packet.Opcode==176).Select(p=>MobileWorldCodec.DecodeUnitHurt(new(176,p.Packet.Payload))).ToArray();var witnesses=frames.Where(p=>p.Packet.Opcode==2961).Select(p=>p.Packet.Json<MobileTumoDemoState>().RootImpact).OfType<MobileBladeRootImpactWitness>().ToArray();
  for(int i=0;i<expectedHits;i++){var trace=impacts[i].Trace;Check(hurts[i].SpellId==display&&hurts[i].Attacker==client.HeroGuid&&hurts[i].Target.Uid==targetUid&&hurts[i].Damage==trace.Damage&&hurts[i].FinalHp==trace.HpAfter&&trace.HpBefore-trace.HpAfter==trace.Damage&&witnesses[i].Ordinal==i+1&&witnesses[i].DefinitionId==expected&&witnesses[i].TargetCreationGeneration==done.TargetCreation,"source actual176 and HP authority ordinal "+(i+1));}
  Check(ReferenceEquals(host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity,targetLife),"no substitution of target life");
  Check(Events().Count(e=>e.CastSerial==done.Serial&&e.Kind==MobileTumoDemoEventKind.Hurt)==expectedHits,"production owner Networking exact confirmed hurts");
  if(meihua||jingang)
  {
   var trace=impacts[0].Trace;Check(trace.SourceSkillId==(jingang?2376:2374)&&trace.RawFactor==(jingang?140:100)&&trace.MagicAttack is null&&trace.PhysicalAttack is null&&host.Store.State.MobileBladeRootCombats![character].ExternalSeed==rng.ExternalSeed,"own five-attribute arithmetic no borrowed attack sampling "+display);
   Check(jingang?done.JingangSnapshot is{} j&&j.Attributes.RootBone==10&&j.Attributes.Strength==10&&j.Attributes.Dexterity==10&&j.Attributes.Energy==10&&j.Attributes.Observe==10:done.MeihuaSnapshot is{} m&&m.Attributes.RootBone==10,"explicit finite-world attributes actually persisted");
  }
  if(jingang)
  {
   var stamp=done.JingangCleanup!;var castAt=frames.Single(p=>p.Packet.Opcode==195).Timestamp;var hurtAt=frames.Single(p=>p.Packet.Opcode==176).Timestamp;
   Check(stamp is{SourcePhase:3,Ordinal:1}&&stamp.ElapsedFromAcceptanceMs>=866&&done.RootImpact!.Trace.Contract==JingangRootCombatArithmetic.Contract,"original Cleanup3 distinct authority schedule at866");
   // Wire spacing is diagnostic, not the scheduler authority. Arrival batching
   // can compress timestamps; persisted accepted-monotonic stamp is the gate.
   Console.WriteLine("JINGANG_WIRE_SPACING_MS "+Stopwatch.GetElapsedTime(castAt,hurtAt).TotalMilliseconds);
  }
  if(meihua)Check(done.AggregatedQiExtension!.PrimaryGainSourceSkill==2377,"explicit NEW2377 committed primary witness not rawWait3");
  if(qiongtu)
  {
   Check(done.QiongtuSnapshot is not null&&done.RootImpact!.Trace.SourceSkillId==2336&&done.RootImpact.Trace.RawFactor==215&&done.RootImpact.Trace.MagicAttack is null&&done.PhysicalAttack is null&&done.RootImpact.Trace.PhysicalAttack is{} qt&&qt.Snapshot==done.QiongtuSnapshot.Stick&&qt.ExternalDrawCount==0&&qt.ExternalSeedBefore==qt.ExternalSeedAfter&&done.JingangSnapshot is null&&done.JingangCleanup is null&&done.MeihuaSnapshot is null,"2336 own strict provider raw215 no foreign resource or Cleanup snapshot");
   Check(QiongtuMarker()==oldQiongtuMarker&&Json(host.Store.State.MobileMetricRecords[character].Wuxiang!)==oldWuxiang,"2336 exact old marker and independent Wuxiang state unchanged");
  }
 }
 if(watcher is not null)
 {
  Until(()=>watcher.BladeObserverEvents.Any(e=>e.Sequence>observerEvent&&e.Kind==MobileTumoDemoEventKind.Stop&&e.Start.CastSerial==done.Serial),"second actual observer terminal");
  var seen=watcher.BladeObserverEvents.Where(e=>e.Sequence>observerEvent).ToArray();var packets=watcherWire!.Observations.Skip(observerBegin).Where(p=>!p.Upload).Select(p=>p.Packet).ToArray();
  Check(seen.All(e=>e.Start.Definition!.DefinitionId==expected&&e.Start.CastSerial==done.Serial&&e.Start.CasterUid==character&&e.Start.TargetCreationGeneration==done.TargetCreation)&&seen.Count(e=>e.Kind==MobileTumoDemoEventKind.Hurt)==expectedHits,"observer exact current identity and ordinal count "+display);
  Check(packets.Count(p=>p.Opcode==2964)==1&&packets.Count(p=>p.Opcode==2965)==expectedHits&&packets.All(p=>p.Opcode!=188)&&seen[^1].IsCanceled==(cancellation!="none"),"observer start damage witnesses terminal no owner188");
  Check(host.Store.State.MobileAggregatedQiExtensions?.GetValueOrDefault(watcherId)is null&&watcher.AggregatedQi is{Activated:false}&&host.Store.State.MobileTumoCasts![watcherId].Casts.Count==0,"observer never gains resource or accepted ledger");
 }
 string qi=Json(Qi()!);Replay(observations.Single(p=>p.Upload&&p.Packet.Opcode==187).Packet);Check(Json(Qi()!)==qi,"replayed187 no second cost or gain");
 if(cancellation!="none")
 {
  Until(()=>ActualIdle()&&client.RepeatedPath is{ActiveOperation:null,CanClick:true,Motion.Moving:false}&&client.MovementWritesCompleted,"real cancellation stop and FIFO complete");long until=Environment.TickCount64+1100;Until(()=>Environment.TickCount64>=until,"beyond original cleanup after cancel");long terminal=frames.Single(p=>p.Packet.Opcode==197).Timestamp;Check(!Since(begin).Any(p=>!p.Upload&&p.Timestamp>terminal&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 195 or 176),"cancel never late Cleanup or hit");
 }
 Console.WriteLine("QI24_CAST_EVIDENCE "+Json(new{display,cancellation,done.Sequence,done.Serial,done.Status,done.Reason,done.DefinitionId,done.MpBefore,done.MpAfter,done.AggregatedQiExtension,done.JingangCleanup,impacts,qi=Qi()}));return done;
}
void SuppliesCoexist()
{
 Equip(1005);Refresh();Until(()=>CanCast(Target(),11069),"legacy Luohan preflight after four-root history");
 string qi=Json(Qi()!),legacy=Json(host.Store.State.MobileAggregatedQi!);int gas=Ledger().Gas!.Value,count=Ledger().Casts.Count;
 Check(TryCast(Target(),11069),"real old Luohan187 consumes Shaolin Gas only");Until(()=>Ledger().Casts.Count==count+1&&Ledger().Casts[^1].Status=="resolved"&&!Pending(),"old Luohan resolved after new history");
 Check(Ledger().Gas==gas-1&&Json(Qi()!)==qi&&Json(host.Store.State.MobileAggregatedQi!)==legacy,"old root keeps v4 and legacy resource owners exact");RetireEnemyEngagement();
 string casts=Json(Ledger().Casts),rng=Json(host.Store.State.MobileBladeRootCombats![character]);bool supplied=false;
 for(int attempt=0;attempt<8&&!supplied;attempt++)
 {
  Refresh();Until(()=>client.CanRefillBladeTestGas,"real K refill admitted after v4 impacts");int before=Ledger().GasSupplies?.Count??0,begin=wire!.Observations.Count;
  Check(client.TryRefillBladeTestGas(),"actual2962 K supply after v4 history");Until(()=>!client.BladeTestGasRefillPending,"real K completion");
  supplied=(Ledger().GasSupplies?.Count??0)==before+1;
  if(supplied)Check(Ledger().Gas==10&&Since(begin).Count(p=>p.Upload&&p.Packet.Opcode==2962)==1,"one K receipt restores Gas10");
  else Check(client.BladeTestGasRefillError==MobileBladeGasSupplyContract.StaleError,"only explicit stale K CAS retried");
 }
 Check(supplied&&Json(Qi()!)==qi&&Json(host.Store.State.MobileAggregatedQi!)==legacy&&Json(Ledger().Casts)==casts&&Json(host.Store.State.MobileBladeRootCombats![character])==rng,"real K leaves v4 prefix balance accepted casts and RNG exact");
 MobileRootMedicineState ReadMedicine(){long seq=client.RootMedicine.Value?.StateSequence??0;Check(client.TryRequestRootMedicineState(),"real2967 medicine read");Until(()=>!client.RootMedicine.Pending&&client.RootMedicine.Value?.StateSequence>seq,"new2968 medicine view");return client.RootMedicine.Value!;}
 StoredMobileRootMedicine? Medicine()=>host.Store.State.MobileMetricRecords[character].RootMedicine;
 bool granted=false;
 for(int attempt=0;attempt<8&&!granted;attempt++)
 {
  var view=ReadMedicine();if(view.Granted){granted=true;break;}
  Check(client.TrySupplyRootMedicine(),"real explicit medicine supply");Until(()=>!client.RootMedicine.Pending,"medicine supply completion");granted=client.RootMedicine.Value?.Granted==true;
  if(!granted)Check(client.RootMedicine.Error==MobileRootMedicineContract.StaleError,"only real stale medicine supply retried");
 }
 Check(granted&&Medicine() is not null&&Json(Qi()!)==qi&&Json(Ledger().Casts)==casts&&Json(host.Store.State.MobileBladeRootCombats![character])==rng,"medicine grant coexists with v4 balance casts and RNG");
 bool used=false;int n=Medicine()!.Uses.Count;
 for(int attempt=0;attempt<8&&!used;attempt++)
 {
  var item=ReadMedicine().Items.Single(i=>i.SourceInstanceId==6);int begin=wire!.Observations.Count;Check(client.TryUseRootMedicine(item),"real MP medicine use authorization after v4");Until(()=>!client.RootMedicine.Pending,"actual medicine88 completion");used=Medicine()!.Uses.Count==n+1;
  if(used){var u=Medicine()!.Uses[^1];Check(u.MpAfter==Math.Min(110,u.MpBefore+66)&&u.HpAfter==u.HpBefore&&u.ItemAfter!.Count==item.Count-1,"original MP66 and exactly one item consumed");Check(Since(begin).Count(p=>p.Upload&&p.Packet.Opcode==88)==1&&Since(begin).Count(p=>!p.Upload&&p.Packet.Opcode==89)==1,"one actual88 and89");}
  else Check(client.RootMedicine.Error==MobileRootMedicineContract.StaleError,"only real stale medicine use retried");
 }
 Check(used&&Json(Qi()!)==qi&&Json(host.Store.State.MobileAggregatedQi!)==legacy&&Json(Ledger().Casts)==casts&&Json(host.Store.State.MobileBladeRootCombats![character])==rng,"real medicine use does not rewrite v4 legacy casts or RNG");
}
void RejectCapturedLegacySession()
{
 if(prior23 is null)return;
 var candidates=File.ReadLines(Path.Combine(prior23,"pre-cold-wire.jsonl")).Select(line=>JsonDocument.Parse(line)).ToArray();
 uint epoch=(uint)typeof(MobileBootstrapClient).GetField("_combatSpeedEpoch",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(client)!;
 Jianxia2.Shared.Packet? chosen=null;MobileSpellCastRequest? decoded=null;
 foreach(var entry in candidates)
 {
  using(entry){var j=entry.RootElement;if(!j.GetProperty("Upload").GetBoolean()||j.GetProperty("Opcode").GetInt32()!=187)continue;var p=new Jianxia2.Shared.Packet(187,Convert.FromBase64String(j.GetProperty("payloadBase64").GetString()!));var d=MobileWorldCodec.DecodeSpellCastRequest(new(187,p.Payload));if(d.SpellId==11926&&d.SpeedEpoch!=epoch){chosen=p;decoded=d;break;}}
 }
 Check(chosen is not null&&decoded is not null,"actual old23 captured187 has distinct old speed epoch");
 Equip(1001);Refresh();string before=Json(Ledger()),rng=Json(host.Store.State.MobileBladeRootCombats![character]),legacy=Json(host.Store.State.MobileAggregatedQi!);int begin=wire!.Observations.Count;
 // Negative request bookkeeping only. The captured wire bytes remain exact;
 // no old server movement-session token is restored or injected.
 var field=typeof(MobileBootstrapClient).GetField("_tumoSerial",BindingFlags.Instance|BindingFlags.NonPublic)!;field.SetValue(client,Math.Max((uint)field.GetValue(client)!,decoded!.SpellSerial));
 Send(chosen!);Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==2961&&p.Packet.Json<MobileTumoDemoState>().Code=="mobile_tumo_position_or_range"),"actual old23 packet rejected under new live scope");
 Check(Since(begin).Count(p=>!p.Upload&&p.Packet.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Packet.Payload)).Error!=0)==1&&Json(Ledger())==before&&Json(host.Store.State.MobileBladeRootCombats![character])==rng&&Json(host.Store.State.MobileAggregatedQi!)==legacy&&Qi() is null,"old captured cross-session request no acceptance charge gain or upgrade");
}
void CloseCurrent(string label){CaptureWire(label);client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire?.Dispose();wire=null;}
void RefillTwo(){while((Qi()?.Current??host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character)?.Current??1)<2){Cast(11063);RetireEnemyEngagement();}}
void EnsureRespawn(StoredMobileTumoCast lethal)
{
 var old=Target();var oldCreation=old.CreationIdentity;var serverCreation=host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity;int begin=wire!.Observations.Count;
 Until(()=>host.CaptureOrdinaryCreature(8,targetUid).IsDead&&old.Snapshot().Body.Unit.IsDead,"actual lethal171");Check(host.InspectMobileCombatRespawnWait(targetUid).DelayFrames==540,"source540-frame respawn");
 Until(()=>!ReferenceEquals(host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity,serverCreation)&&client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} fresh&&!ReferenceEquals(fresh.CreationIdentity,oldCreation)&&State() is{TargetKnown:true,Available:true},"actual replacement83 82",40);
 Check(host.CaptureOrdinaryCreature(8,targetUid).ResourceState.Hp==(endurance?1440:144)&&State()!.TargetCreationGeneration!=lethal.TargetCreation,"new target creation full source health");Check(!Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==176&&PlayerPacket(p.Packet)),"no old Cleanup hits reborn NPC");
}
try
{
 Check(MobileBladeRootCombatContract.ActionCatalogVersion>=24&&BladeRootCombatDefinitions.All.Count==22&&new[]{C.JingangDefinitionId,C.MeihuaDefinitionId,C.YangyanDefinitionId,C.LieyangDefinitionId,MobileQiongtuRootContract.DefinitionId}.All(id=>BladeRootCombatDefinitions.All.Any(d=>d.DefinitionId==id)),"actual current Shared catalog contains all four exact pinned identities and Cleanup entry");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"real TCP transparent probe");if(priorResume is null){Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,"synthetic cloud test account registration");NewCharacter();}
 else{Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"actual historical synthetic account login");Enter(true);Refresh();if(prior23 is not null)Check(Qi() is null&&client.AggregatedQi is{Activated:true}&&client.AggregatedQi.Current==host.Store.State.MobileAggregatedQi![character].Current,"cold23 read-through old zero balance no automatic upgrade");else Check(Qi() is null&&client.AggregatedQi is{Activated:false,Current:null,Revision:null}&&Ledger().Casts.Any(c=>c.DefinitionId==MobileQiongtuRootContract.DefinitionId&&c.Status=="resolved"&&c.RootImpact is not null)&&QiongtuMarker()==oldQiongtuMarker,"cold27 actual2336 receipt and marker preserved, no qi upgrade on login");}
 RejectCapturedLegacySession();SetupObserver();
 Equip(1005);Refresh();var freshState=Json(host.Store.State.MobileAggregatedQiExtensions!);RejectWire(11065,MobileAggregatedQiRootContract.InsufficientError);Check(Json(host.Store.State.MobileAggregatedQiExtensions!)==freshState,"fresh initial1 cost2 rejects without extension marker");
 var mei=Cast(11063);RetireEnemyEngagement();RefillTwo();var normal=Cast(11065,capturePending:endurance);if(normal.RootImpact!.Trace.HpAfter==0)EnsureRespawn(normal);RetireEnemyEngagement();
 if(prior27 is not null){var back=Cast(11802);Check(back.MpAfter==back.MpBefore-1&&back.AggregatedQiExtension is null&&Qi()!.Current==0,"same actual role old2336 to Meihua gain1 to Jingang cost2 back2336 MP1 qi0");RetireEnemyEngagement();}
 if(endurance&&prior27 is null)
 {
  RefillTwo();Cast(11065,"between");RetireEnemyEngagement();RefillTwo();Cast(11065,"early");RetireEnemyEngagement();Cast(11926);RetireEnemyEngagement();Cast(11931);RetireEnemyEngagement();
 }
 else if(!endurance)
 {
  StoredMobileTumoCast? lethal=normal.RootImpact.Trace.HpAfter==0?normal:null;
  for(int i=0;lethal is null&&i<16;i++){var c=Cast(11063);if(c.RootImpact!.Trace.HpAfter==0){lethal=c;EnsureRespawn(c);}else RetireEnemyEngagement();}
  Check(lethal is not null,"natural standard-world lethal without HP seed or clock injection");
 }
 if(endurance&&prior27 is null)SuppliesCoexist();
 Check(!client.ManualLevelUpAccepted&&!client.CanRequestManualLevelUp&&!client.TryRequestManualLevelUp()&&host.Store.State.Gameplay.Actors[character].Level==1,"finite Root L1 never silently enables unrelated manual growth");
 if(prior23 is not null)
 {
  Check(Json(host.Store.State.MobileAggregatedQi!)==oldLegacyJson&&Ledger().Casts.Take(oldCastPrefix!.Length).Select(Json).SequenceEqual(oldCastPrefix),"actual TCP23 to24 upgrade preserves complete old owner and cast prefix");
  Check(Qi()!.Upgrade.Legacy is{} a&&a.Current==host.Store.State.MobileAggregatedQi![character].Current&&a.Revision==host.Store.State.MobileAggregatedQi[character].Revision,"actual first24 upgrade anchored old23 exact zero not Opening1");
  Check(oldWorldBytes!.SequenceEqual(File.ReadAllBytes(Path.Combine(prior23!,"save/business-world.json"))),"original generated23 fixture bytes never modified");
 }
 if(prior27 is not null)
 {
  Check(Json(host.Store.State.MobileAggregatedQi!)==oldLegacyJson&&Ledger().Casts.Take(oldCastPrefix!.Length).Select(Json).SequenceEqual(oldCastPrefix),"actual TCP27 to28 preserves complete old2336 cast prefix and absent v3 owner");
  Check(Qi()!.Upgrade.Legacy is null&&Qi()!.OpeningCurrent==1&&Qi()!.OpeningRevision==0&&QiongtuMarker()==oldQiongtuMarker&&Json(host.Store.State.MobileMetricRecords[character].Wuxiang!)==oldWuxiang,"first authorized new root initializes once; old Qiongtu marker and Wuxiang remain independent");
  Check(oldWorldBytes!.SequenceEqual(File.ReadAllBytes(Path.Combine(prior27,"save/business-world.json"))),"original generated27 fixture bytes never modified");
 }
 CloseObserver();Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"ordinary leave before cold");string exact=Json(host.Store.State);CloseCurrent("complete");host=NewHost();Check(Json(host.Store.State)==exact,"full Host constructor cold preserves all exact histories balances snapshots RNG");host.DisposeAsync().AsTask().GetAwaiter().GetResult();
 if(pendingCopy is not null)
 {
  activeSave=pendingCopy;host=NewHost();host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"pending cold real reconnect");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"pending cold actual auth");Enter(true);Refresh();
  var c=Ledger().Casts.Single(x=>x.Sequence==pendingSequence);var accepted=JsonSerializer.Deserialize<StoredMobileTumoCast>(pendingAccepted!,BusinessStore.Json)!;
  Check(c.Status=="cancelled"&&c.Reason=="interrupted_scope_or_cold_load"&&c.RootImpact is null&&c.JingangCleanup is null&&c.AggregatedQiExtension==accepted.AggregatedQiExtension&&c.JingangSnapshot==accepted.JingangSnapshot,"cold pending terminates no cleanup resume or re-debit");
  long until=Environment.TickCount64+1200;Until(()=>Environment.TickCount64>=until,"cold pending beyond Cleanup866");Check(!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 176 or 188 or 193 or 194 or 195 or 197),"cold pending no gameplay replay");Check(Qi()!.Current==0&&client.AggregatedQi?.Current==0,"cold pending cost2 retained no refund or initial reset");Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"cold pending ordinary leave");CloseCurrent("cold-pending");
 }
 Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,"summary.json"),Json(new{passed=true,checks,catalog=MobileBladeRootCombatContract.ActionCatalogVersion,observerMode,endurance,scope="real TCP187 owner/observer; no HP RNG attributes clocks or positive state injected",originalGsExecuted=false}));Console.WriteLine("QI24_ACTUAL_TCP_PASS "+checks);
}
catch(Exception e){Directory.CreateDirectory(output);CaptureWire("failure");CloseObserver();File.WriteAllText(Path.Combine(output,"failure.txt"),e.ToString());Console.WriteLine("FAILURE_STATE "+Json(new{client.Phase,client.Failure,error=SkillError(),state=State(),casts=character==0?null:Ledger()}));throw;}
finally{AppDomain.CurrentDomain.FirstChanceException-=observedError;CloseObserver();client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{wire?.Dispose();}}
