using C=Jianxia2.Shared.MobileAggregatedQiRecoveryContract;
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
int checks=0;uint character=0,targetUid=28732;bool endurance=false;string activeSave=save;
if (Environment.GetEnvironmentVariable("QI24_PRIOR23") is not null || Environment.GetEnvironmentVariable("QI28_PRIOR27") is not null)
 throw new InvalidOperationException("private44_fresh_three_world_only_no_historical_input");
string? prior23=null,prior27=null;
if(prior23 is not null||prior27 is not null)throw new ArgumentException("Field QA is fresh only");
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
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-field","true"];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("CLI");
var projection=options.Projection;MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootField:true);
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
SourceIdleMpAudit? sourceIdleAudit=null;
Action? flushSourceIdleAudit=null;
int boundarySequence=0;
int auditSequence=0;

BusinessServer NewHost()
{
 var value=new BusinessServer(new(business,activeSave,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));
 value.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);
 object actualGate=typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(value)!;
 var audit=new SourceIdleMpAudit(actualGate);sourceIdleAudit=audit;
 void Flush()
 {
  if(!audit.HasPending)return;
  if(value.Store.HasUnpublishedDurableSnapshot?.Invoke()==true)throw new InvalidOperationException("source_idle_audit_unpublished_whole_snapshot");
  uint id=audit.PendingCharacter;
  var returned=value.MobileLastMetricHeartbeatResult??throw new InvalidOperationException("source_idle_audit_missing_actual_return");
  var persisted=value.Store.State.MobileMetricRecords[id].Resources;
  if(persisted.Mp!=returned.Snapshot.Resources.Mp||persisted.MaxMp!=returned.Snapshot.Resources.MaxMp)
   throw new InvalidOperationException("source_idle_audit_actual_return_not_current_saved_MP");
  audit.Complete(returned);
 }
 flushSourceIdleAudit=Flush;
 value.BeforeMobileMetricHeartbeatForTest=id=>
 {
  Flush();var own=owners[id];
  if(!own.Registry.IsLive(own.Handle))throw new InvalidOperationException("source_idle_audit_actual_owner_retired");
  audit.Begin(id,own.Handle,own.Registry.CaptureMetric(own.Handle),value.MobileLastMetricHeartbeatResult);
 };
 value.AfterLifecycleTickBoundaryForTest=Flush;
 return value;
}
var host=NewHost();BladeRootWireProbe? wire=null;
using var primaryClient=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootField:true);
var client=primaryClient; MobileBootstrapClient? watcher=null; BladeRootWireProbe? watcherWire=null; uint watcherId=0;
bool observerMode=true;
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
  foreach(var peer in peers){peer.Pump();peer.AdvanceRepeated(dt);peer.OrdinaryScope?.AdvanceStopCorrections((float)dt);if(!ReferenceEquals(peer,client)&&peer.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)throw new Exception(label+":observer:"+peer.Phase+":"+peer.Failure);}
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
 File.WriteAllLines(Path.Combine(output,label+"-wire.safe-derived.jsonl"),SafeWireEvidence.Rows(wire.Observations));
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
ReplayAuthorityBoundary CaptureReplayBoundary()
{
 ReplayAuthorityBoundary? boundary=null;Exception? failure=null;
 SourceIdleMpAudit.CaptureProbe? beforeFlush=null,afterFlush=null;
 lock(Gate())
 {
  try
  {
   const BindingFlags flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
   var selected=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_selected",flags)!.GetValue(host)!;
   var hostPeers=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_peers",flags)!.GetValue(host)!;
   long peerId=(long)(selected[character]??throw new InvalidOperationException("replay_actual_selected_owner_missing"));
   object peer=hostPeers[peerId]??throw new InvalidOperationException("replay_actual_peer_missing");
   object scope=peer.GetType().GetField("MobileWorld",flags)!.GetValue(peer)??throw new InvalidOperationException("replay_actual_scope_missing");
   var runtime=(NewMobileRuntimeHandle?)scope.GetType().GetField("Runtime",flags)!.GetValue(scope)??throw new InvalidOperationException("replay_actual_runtime_missing");
   var own=owners[character];
   if(!ReferenceEquals(own.Handle,runtime)||!own.Registry.IsLive(runtime)||runtime.Input.PeerId!=peerId.ToString(System.Globalization.CultureInfo.InvariantCulture))
    throw new InvalidOperationException("replay_actual_owner_binding_mismatch");
   var audit=sourceIdleAudit??throw new InvalidOperationException("source_idle_audit_not_attached");
   beforeFlush=audit.InspectCapture(runtime,own.Registry.CaptureMetric(runtime),host.MobileLastMetricHeartbeatResult);
   // Flush ONLY this observer's already-returned actual heartbeat after its
   // saved-MP check. No source invocation, clock advance or actor mutation.
   (flushSourceIdleAudit??throw new InvalidOperationException("source_idle_audit_flush_not_attached"))();
   afterFlush=audit.InspectCapture(runtime,own.Registry.CaptureMetric(runtime),host.MobileLastMetricHeartbeatResult);
   var ledger=host.Store.State.MobileTumoCasts![character];
   if(ledger.Casts.Count>MobileTumoDemoPolicy.MaximumCasts||(ledger.GasSupplies?.Count??0)>1024)
    throw new InvalidOperationException("replay_bounded_ledger_limit");
   var copy=ledger with{Casts=[..ledger.Casts],GasSupplies=ledger.GasSupplies is null?null:[..ledger.GasSupplies]};
   var rng=host.Store.State.MobileBladeRootCombats![character] with{};
   var mark=audit.Capture(character,runtime,own.Registry.CaptureMetric(runtime));
   boundary=new(copy,rng,mark,peerId,scope,runtime);
  }
  catch(Exception e){failure=e;}
 }
 // Only bounded immutable scalar diagnostics are serialized, after the gate.
 Directory.CreateDirectory(output);
 File.WriteAllText(Path.Combine(output,$"capture-boundary-{++boundarySequence:D3}.json"),Json(new{beforeFlush,afterFlush,failure=failure?.Message}));
 if(failure is not null)System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
 return boundary??throw new InvalidOperationException("replay_missing_boundary_without_failure");
}
SourceIdleMpAudit.Sample[] CopyActualCredits(ReplayAuthorityBoundary before,ReplayAuthorityBoundary after)
{lock(Gate())return(sourceIdleAudit??throw new InvalidOperationException("source_idle_audit_not_attached")).CopyInterval(before.Mana,after.Mana);}
void RecordNoDebit(string label,ReplayAuthorityBoundary before,ReplayAuthorityBoundary after,bool noOwnerStage,object wireFacts)
{
 var credits=CopyActualCredits(before,after);
 bool sameLedger=Json(before.Ledger)==Json(after.Ledger),sameRng=Json(before.Rng)==Json(after.Rng);
 bool sameScope=ReferenceEquals(before.ActualScope,after.ActualScope)&&ReferenceEquals(before.ActualRuntime,after.ActualRuntime)&&before.ActualPeerId==after.ActualPeerId;
 string? manaFailure=null;
 try{SourceIdleMpAudit.RequireZeroAdditionalManaDebit(before.Mana,after.Mana,credits);}
 catch(InvalidDataException e){manaFailure=e.Message;}
 // Full snapshots / both random streams / actual writes / every boolean are
 // captured BEFORE any assertion. No source clock or resource mutation.
 var record=new{label,before,after,credits,sameLedger,sameRng,sameScope,noOwnerStage,manaConserved=manaFailure is null,manaFailure,wireFacts};
 string json=Json(record);Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,$"causal-audit-{++auditSequence:D3}.json"),json);
 Console.WriteLine("ACTUAL_REPLAY_SOURCE_IDLE_CAUSAL "+json);
 Check(sameLedger,label+" full actual accepted ledger and markers unchanged");
 Check(sameRng,label+" both actual RNG streams seeds counts revisions unchanged");
 Check(sameScope,label+" same actual selected peer scope runtime epoch");
 Check(noOwnerStage,label+" no additional actual owner publication or stages");
 Check(manaFailure is null,label+" exact actual source-write MP chain zero additional debit");
}
void RecordAcceptedDebit(ReplayAuthorityBoundary before,StoredMobileTumoCast receipt,int cost)
{
 var after=CaptureReplayBoundary();var credits=CopyActualCredits(before,after);
 string? manaFailure=null;try{SourceIdleMpAudit.RequireExactlyOneAcceptedDebit(before.Mana,after.Mana,credits,receipt.MpBefore,receipt.MpAfter,cost);}
 catch(InvalidDataException e){manaFailure=e.Message;}
 bool sameScope=ReferenceEquals(before.ActualScope,after.ActualScope)&&ReferenceEquals(before.ActualRuntime,after.ActualRuntime)&&before.ActualPeerId==after.ActualPeerId;
 var record=new{label="accepted187_actual_mana",before,after,credits,receipt.OperationId,receipt.Sequence,receipt.MpBefore,receipt.MpAfter,cost,sameScope,manaConserved=manaFailure is null,manaFailure};
 string json=Json(record);Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,$"causal-audit-{++auditSequence:D3}.json"),json);
 Console.WriteLine("ACTUAL_ACCEPTED_SOURCE_IDLE_CAUSAL "+json);
 Check(sameScope&&manaFailure is null,"accepted exact original MP cost placed once among actual source credits");
}
void RejectWire(int display,string expected)
{
 Refresh();var before=CaptureReplayBoundary();int begin=wire!.Observations.Count;
 Send(RawRequest(display));
 Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==2961&&p.Packet.Json<MobileTumoDemoState>().Code==expected),"real187 denial "+expected);
 var after=CaptureReplayBoundary();var observed=Since(begin);
 int rejected=observed.Count(p=>!p.Upload&&p.Packet.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Packet.Payload)).Error!=0);
 var stages=observed.Where(p=>!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 193 or 194 or 195 or 176 or 197).ToArray();
 RecordNoDebit("denial "+expected,before,after,stages.Length==0,new{rejected,stages=stages.Select(p=>new{p.Packet.Opcode,p.Timestamp})});
 Check(rejected==1,"one rejected188 "+expected);Refresh();
}
void Replay(Jianxia2.Shared.Packet request)
{
 int observerEvents=watcher?.BladeObserverEvents.Count??0,observerWire=watcherWire?.Observations.Count??0;
 // Drain any prior request before the boundary, then send the replay and
 // a genuine correlated 2960 on this same TCP connection, in that order.
 var stateRequestField=typeof(MobileBootstrapClient).GetField("_tumoStateRequest",BindingFlags.Instance|BindingFlags.NonPublic)
  ??throw new InvalidOperationException("replay_state_request_field_missing");
 Until(()=>stateRequestField.GetValue(client) is null,"prior state request retired before replay");
 var before=CaptureReplayBoundary();int begin=wire!.Observations.Count;
 Send(request);Check(RequestState(),"same TCP correlated2960 follows actual replay187");
 string barrierId=(string?)stateRequestField.GetValue(client)??throw new InvalidOperationException("replay_correlated_barrier_id_missing");
 MobileTumoDemoState? barrierResponse=null;
 Until(()=>
 {
  barrierResponse=Since(begin).Where(p=>!p.Upload&&p.Packet.Opcode==2961)
   .Select(p=>p.Packet.Json<MobileTumoDemoState>()).SingleOrDefault(s=>s.RequestId==barrierId);
  return barrierResponse is not null&&stateRequestField.GetValue(client) is null;
 },"exact2960 requestId response after replay187");
 var after=CaptureReplayBoundary();var frames=Since(begin);
 var stages=frames.Where(p=>!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197).ToArray();
 var counts=new ushort[]{188,193,194,195,176,197}.Select(op=>new{opcode=op,count=stages.Count(p=>p.Packet.Opcode==op)}).ToArray();
 RecordNoDebit("replay187",before,after,stages.Length==0,new{ownerStageCounts=counts,uploaded187=frames.Count(p=>p.Upload&&p.Packet.Opcode==187),barrierId,barrierResponseSequence=barrierResponse!.StateSequence,barrierResponseCatalog=barrierResponse.ActionCatalogVersion});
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
 watcher=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootField:true);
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
 File.WriteAllLines(Path.Combine(output,"observer-wire.safe-derived.jsonl"),SafeWireEvidence.Rows(watcherWire!.Observations));
 peers.Remove(watcher);watcher.Disconnect();watcher.Dispose();watcher=null;watcherWire.Dispose();watcherWire=null;
}
MobileTumoDemoState? State()=>client.BladeRootFieldState;
bool Pending()=>client.BladeRootFieldPending;
string SkillError()=>client.BladeRootFieldError;
bool RequestState()=>client.RequestBladeRootFieldState();
bool CanCast(New_OrdinaryObject t,int id)=>client.CanCastBladeRootField(t,id);
bool TryCast(New_OrdinaryObject t,int id)=>client.TryCastBladeRootField(t,id);
bool IsTarget(New_OrdinaryObject t)=>client.IsBladeRootFieldTarget(t);
IEnumerable<MobileTumoDemoEvent> Events()=>client.BladeRootFieldEvents;

StoredAggregatedQiRecoveryOwner? Qi()=>host.Store.State.MobileAggregatedQiRecovery?.GetValueOrDefault(character);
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
 var acceptedManaBefore=CaptureReplayBoundary();
 Check(TryCast(Target(),display),"actual187 "+display);Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==188),"actual accepted188");
 var actualResponse=MobileWorldCodec.DecodeSpellCastResponse(new(188,Since(begin).First(p=>!p.Upload&&p.Packet.Opcode==188).Packet.Payload));
 if(actualResponse.Error!=0)
 {
  Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==2961&&p.Packet.Json<MobileTumoDemoState>().Code.Length>0),"rejected cast exact reason");
  var rejectedAfter=CaptureReplayBoundary();
  RecordNoDebit("range-rejected187",acceptedManaBefore,rejectedAfter,!Since(begin).Any(p=>!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 193 or 194 or 195 or 176 or 197),new{code=SkillError(),transientAttempt,actualResponse.Error});
  Check(SkillError()=="mobile_tumo_position_or_range"&&transientAttempt<3&&Ledger().Casts.Count==count&&Json(host.Store.State.MobileBladeRootCombats![character])==Json(rng)&&Json(host.Store.State.MobileAggregatedQi!)==legacy,"only real moving-target range denial retried without accepted history or RNG");
  Console.WriteLine("ACTUAL_RANGE_RETRY "+Json(new{transientAttempt,code=SkillError(),actual=Actual().State.Position,npc=host.CaptureOrdinaryCreature(8,targetUid).Position,wire=Target().Snapshot().Body.Locatable.Position}));
  RetireEnemyEngagement();return Cast(display,cancellation,capturePending,transientAttempt+1);
 }
 var accepted=Ledger().Casts[^1];RecordAcceptedDebit(acceptedManaBefore,accepted,jingang||lieyang?0:1);int debit=jingang?2:lieyang?1:0;
 Check(accepted.DefinitionId==expected&&accepted.Sequence==count+1&&(qiongtu?accepted.AggregatedQiRecovery is null&&accepted.QiongtuSnapshot is not null:accepted.AggregatedQiRecovery is not null&&accepted.QiongtuSnapshot is null)&&accepted.AggregatedQi is null,"exact new identity and separate extension stamp "+display);
 Check(Qi() is{} q&&q.Current==balance-debit&&q.Revision==qiRevision+(debit>0?1:0)&&accepted.MpAfter==accepted.MpBefore-(jingang||lieyang?0:1)&&Ledger().Gas==gas,"accepted exact cost once separate MP Gas Qi "+display);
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
  if(meihua)Check(done.AggregatedQiRecovery!.PrimaryGainSourceSkill==2377,"explicit NEW2377 committed primary witness not rawWait3");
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
  Check(host.Store.State.MobileAggregatedQiRecovery?.GetValueOrDefault(watcherId)is null&&watcher.AggregatedQi is{Activated:false}&&host.Store.State.MobileTumoCasts![watcherId].Casts.Count==0,"observer never gains resource or accepted ledger");
 }
 string qi=Json(Qi()!);Replay(observations.Single(p=>p.Upload&&p.Packet.Opcode==187).Packet);Check(Json(Qi()!)==qi,"replayed187 no second cost or gain");
 if(cancellation!="none")
 {
  Until(()=>ActualIdle()&&client.RepeatedPath is{ActiveOperation:null,CanClick:true,Motion.Moving:false}&&client.MovementWritesCompleted,"real cancellation stop and FIFO complete");long until=Environment.TickCount64+1100;Until(()=>Environment.TickCount64>=until,"beyond original cleanup after cancel");long terminal=frames.Single(p=>p.Packet.Opcode==197).Timestamp;Check(!Since(begin).Any(p=>!p.Upload&&p.Timestamp>terminal&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 195 or 176),"cancel never late Cleanup or hit");
 }
 Console.WriteLine("QI24_CAST_EVIDENCE "+Json(new{display,cancellation,done.Sequence,done.Serial,done.Status,done.Reason,done.DefinitionId,done.MpBefore,done.MpAfter,done.AggregatedQiRecovery,done.JingangCleanup,impacts,qi=Qi()}));return done;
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
float ClientSpeed(MobileBootstrapClient peer)=>BitConverter.Int32BitsToSingle(peer.OrdinaryScope!.Registry.FindController(ObjGuid.Create(28732,10))!.Snapshot().Body.Values32[9]);
BladeRootWireProbe.Observation[] Speeds(BladeRootWireProbe probe,int begin)=>probe.Observations.Skip(begin).Where(p=>!p.Upload&&p.Packet.Opcode==84&&new Jianxia2.MobileWorldProtocol.PacketReader(p.Packet.Payload).Guid()==ObjGuid.Create(28732,10)).ToArray();
void ExactSpeed(BladeRootWireProbe.Observation observation,float speed,string label)
{
 var update=AttributeCodec.Decode(new(observation.Packet.Opcode,observation.Packet.Payload),ObjectPropertyType.Creature);
 Check(update.Values.Count==1&&update.Values[0].Index==9&&update.Values[0].RawBits==unchecked((uint)BitConverter.SingleToInt32Bits(speed)),label+" exact rawF32 slot9 only");
}

// QA-only read-side gate samples. Values come from the actual runtime and
// production CanCast path, never substitute position, HP, clock or authority.
var fieldGateSamples=new List<object>();
void FieldGate(string label,int display=11931)
{
 var a=Actual();var resources=Resources();var state=State()??throw new InvalidOperationException("field_gate_missing_state");
 var scope=client.OrdinaryScope??throw new InvalidOperationException("field_gate_missing_scope");
 var target=scope.Registry.FindController(ObjGuid.Create(targetUid,10));var npc=host.CaptureOrdinaryCreature(8,targetUid);
 var definition=state.Definitions.Single(d=>d.DisplaySkillId==display);var pos=client.RepeatedPath!.Motion.Position;
 bool PrivateBool(string name)=>(bool)(typeof(MobileBootstrapClient).GetProperty(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)?.GetValue(client)??throw new InvalidOperationException("field_gate_property:"+name));
 object? Invoke(string name,params object[] args)=>(typeof(MobileBootstrapClient).GetMethod(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)??throw new InvalidOperationException("field_gate_method:"+name)).Invoke(client,args);
 fieldGateSamples.Add(new{label,timestamp=Stopwatch.GetTimestamp(),frequency=Stopwatch.Frequency,character,scopeEpoch=client.ScopeEpoch,
  runtimeLive=owners[character].Registry.IsLive(owners[character].Handle),resources.Hp,resources.Mp,qi=Qi()?.Current,qiRevision=Qi()?.Revision,
  definition.DefinitionId,definition.ConfigurationDigest,state.Status,state.Available,state.Saved,state.Code,state.ServerTimeMs,
  readyAt=state.Cooldowns?.Single(c=>c.DefinitionId==definition.DefinitionId).ReadyAtMs,
  actualPosition=a.State.Position,actualMoving=a.State.Moving,pendingMetric=a.Queue.PendingCount,hasMetricRoute=a.Queue.RouteToken is not null,metricReady=a.Ready,
  clientPosition=pos,clientMoving=client.RepeatedPath.Motion.Moving,hasClientOperation=client.RepeatedPath.ActiveOperation is not null,
  client.MovementWritesCompleted,client.MovementWritesFailed,clientHp=client.Presentation.CurrentHp,
  mutateLiving=PrivateBool("CanMutateLivingHero"),tumoIdle=PrivateBool("TumoIdle"),pending=Pending(),
  cooldownReady=Invoke("BladeCooldownReady",display),resourceGate=Invoke("TumoResourcesAvailable",definition),weaponGate=Invoke("TumoWeaponEquipped",definition),
  targetUid,targetHp=npc.ResourceState.Hp,npcDead=npc.IsDead,targetInDirectory=state.Targets?.Any(t=>t.Uid==targetUid)==true,
  targetGeneration=state.Targets?.SingleOrDefault(t=>t.Uid==targetUid)?.CreationGeneration,
  knownCurrent=target is not null&&IsTarget(target),localRange=target is null?null:Invoke("BladeTargetLocallyInRange",target),
  productionCanCast=target is not null&&CanCast(target,display),npcPosition=npc.Position,
  actualDistance=MetricPoint.Distance(a.State.Position,new(npc.Position.X,npc.Position.Z)),
  clientDistance=MetricPoint.Distance(new(pos.X,pos.Z),new(npc.Position.X,npc.Position.Z))});
 Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,"field-preflight-samples.json"),Json(fieldGateSamples));
}

(float Canonical,int OwnerRaw,int ObserverRaw,bool Bound,bool Chase) ReadPassiveSpeed(string label)
{
 var observer=watcher??throw new InvalidOperationException("passive_speed_observer_missing");
 int Original82(MobileBootstrapClient peer,BladeRootWireProbe probe)
 {
  var p=probe.Observations.Last(x=>!x.Upload&&x.Packet.Opcode==82&&new Jianxia2.MobileWorldProtocol.PacketReader(x.Packet.Payload).Guid()==ObjGuid.Create(28733,10)).Packet;
  return MobileWorldCodec.DecodeCreateObject(new(82,p.Payload),peer.HeroGuid).Body.Values32[9];
 }
 lock(Gate())
 {
  var maps=(MobileOrdinaryMapEntries)(typeof(BusinessServer).GetField("_mobileOrdinaryMaps",BindingFlags.Instance|BindingFlags.NonPublic)?.GetValue(host)??throw new InvalidOperationException("passive_speed_maps_missing"));
  var creature=maps.Find(8,28733)?.Creature??throw new InvalidOperationException("passive_speed_creature_missing");
  float canonical=creature.Capture().Movement.MoveSpeed;int ownerRaw=Original82(client,wire!),observerRaw=Original82(observer,watcherWire!);
  bool bound=typeof(New_CanonicalCreatureState).GetField("lieyangSlowTarget",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(creature) is not null;
  int ownerCurrent=Target().Snapshot().Body.Values32[9],observerCurrent=(observer.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28733,10))??throw new InvalidOperationException("passive_speed_current_observer_missing")).Snapshot().Body.Values32[9];
  fieldGateSamples.Add(new{label,canonical,ownerRaw,observerRaw,ownerCurrent,observerCurrent,bound,chase=creature.RootEnemyChaseEnabled,hasMetricMotion=creature.CaptureMotion() is not null});
  File.WriteAllText(Path.Combine(output,"field-preflight-samples.json"),Json(fieldGateSamples));
  Check(ownerCurrent==ownerRaw&&observerCurrent==observerRaw,"passive current decoded speed remains exact own original82 value");
  return(canonical,ownerRaw,observerRaw,bound,creature.RootEnemyChaseEnabled);
 }
}

void RetireBothFieldScopes()
{
 // Both ordinary leave/select operations retire source engagement and scope.
 // No heal, fresh character, save rewrite or resumed credential is used.
 var ownerClient=client;var ownerWire=wire;uint ownerId=character;
 string prefix=Json(new{host.Store.State.MobileAggregatedQiRecovery,owner=Ledger().Casts});
 foreach(var selected in new[]{(Peer:ownerClient,Wire:ownerWire!,Id:ownerId),(Peer:watcher??throw new InvalidOperationException("field_observer_missing"),Wire:watcherWire!,Id:watcherId)})
 {
  client=selected.Peer;wire=selected.Wire;character=selected.Id;
  var oldHandle=owners[character].Handle;var oldScope=client.OrdinaryScope;long oldEpoch=client.ScopeEpoch;
  Check(Resources().Hp>0,"Field retirement starts living, never fake revive");
  int hpBefore=Resources().Hp;
  Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual Field leave retires old encounter");
  Check(!owners[character].Registry.IsLive(oldHandle),"actual old runtime retired by leave");
  int hpLeft=host.Store.State.MobileMetricRecords[character].Resources.Hp;
  Enter(true);
  Check(!ReferenceEquals(oldScope,client.OrdinaryScope)&&client.ScopeEpoch!=oldEpoch&&!ReferenceEquals(oldHandle,owners[character].Handle)&&Resources().Hp>0,"actual new Field scope and runtime remain living");
  fieldGateSamples.Add(new{label="ordinary_leave_select",character,oldEpoch,newEpoch=client.ScopeEpoch,hpBefore,hpLeft,hpAfter=Resources().Hp,noInjectedHealth=true});
 }
 client=ownerClient;wire=ownerWire;character=ownerId;
 Check(Json(new{host.Store.State.MobileAggregatedQiRecovery,owner=Ledger().Casts})==prefix,"ordinary reselection preserves exact highest Qi and full accepted cast prefix");
 lock(Gate())Check(typeof(BusinessServer).GetField("_mobileRootEnemyEngagement",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host) is null,"both leave/select actually retired enemy engagement without a new positive28732 cause");
 Until(()=>watcher!.RemotePlayerScope?.Registry.FindController(client.HeroGuid) is not null&&client.RemotePlayerScope?.Registry.FindController(watcher.HeroGuid) is not null,"both reselected peers mutually known");
 FieldGate("after_both_living_reselections");
}
void WaitFieldNaturalCreation(StoredMobileTumoCast refill,New_OrdinaryObject oldOwner,New_OrdinaryObject oldObserver,object oldServerCreation)
{
 var observer=watcher??throw new InvalidOperationException("field_respawn_observer_missing");
 var hit=MobileBladeRootCombatPolicy.Impacts(refill).Single();
 if(hit.Trace.HpAfter>0)
 {
  Check(hit.Trace.Damage==0&&host.CaptureOrdinaryCreature(8,targetUid).ResourceState.Hp==144,"natural refill miss leaves full original144 target; no fake respawn");
  FieldGate("refill_natural_miss_no_respawn");return;
 }
 Until(()=>host.CaptureOrdinaryCreature(8,targetUid).IsDead&&oldOwner.Snapshot().Body.Unit.IsDead&&oldObserver.Snapshot().Body.Unit.IsDead,"both actual171 and authoritative passive death");
 var wait=host.InspectMobileCombatRespawnWait(targetUid);Check(wait.DelayFrames==540&&ReferenceEquals(wait.Creation,oldServerCreation),"exact original540-frame queued passive creation");
 long began=Stopwatch.GetTimestamp();FieldGate("passive_dead_original540_queued");
 Until(()=>
 {
  var authority=host.CaptureOrdinaryCreature(8,targetUid);var own=client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10));var observed=observer.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10));
  return !ReferenceEquals(authority.CreationIdentity,oldServerCreation)&&!authority.IsDead&&authority.ResourceState.Hp==144&&
   own is not null&&observed is not null&&!ReferenceEquals(own.CreationIdentity,oldOwner.CreationIdentity)&&!ReferenceEquals(observed.CreationIdentity,oldObserver.CreationIdentity)&&
   !own.Snapshot().Body.Unit.IsDead&&!observed.Snapshot().Body.Unit.IsDead&&IsTarget(own)&&observer.IsBladeRootFieldTarget(observed)&&
   State()!.Targets!.Single(t=>t.Uid==targetUid).CreationGeneration>refill.TargetCreation&&
   observer.BladeRootFieldState!.Targets!.Single(t=>t.Uid==targetUid).CreationGeneration>refill.TargetCreation;
 },"actual source540 replacement and both current Field new creation alive",45);
 Check(client.OrdinaryScope!.Project(Target()).Health64==144&&observer.OrdinaryScope!.Project(observer.OrdinaryScope.Registry.FindController(ObjGuid.Create(targetUid,10))!).Health64==144,"both new original82 source health144");
 fieldGateSamples.Add(new{label="original540_natural_replacement",actualWaitMilliseconds=Stopwatch.GetElapsedTime(began).TotalMilliseconds,oldCreation=refill.TargetCreation,newCreation=State()!.Targets!.Single(t=>t.Uid==targetUid).CreationGeneration});
 Refresh();FieldGate("both_new_passive_creation_before_real_navigation");
}

try
{
 Check(MobileBladeRootCombatContract.ActionCatalogVersion==44&&BladeRootCombatDefinitions.All.Count==26,"actual private current44 exact26 roots");
 Check(MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,44)&&new[]{19,20,21,22,23,24,25,28,34,36,39,40,41,42,43}.All(v=>!MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,v)),"old peers never negotiate new current44 roots");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"actual TCP transparent observer");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,"new synthetic cloud account auth");NewCharacter();SetupObserver();
 Check(State()!.Definitions!.Length==26&&State()!.Definitions!.Select(d=>d.DisplaySkillId).Distinct().Count()==26,"actual44 wire exactly26 unique current roots");
 Check(State()!.Definitions!.Take(25).SequenceEqual(endurance?BladeRootEnduranceDefinitions.Catalog43All:BladeRootCombatDefinitions.Catalog43All),"actual44 wire preserves complete exact43 first25 roots in order");
 Check(client.CanUseChanyuanRecovery&&client.ChanyuanLearning.Value is{Learned:false}&&watcher!.CanUseChanyuanRecovery&&watcher.ChanyuanLearning.Value is{Learned:false},"both actual44 Auth negotiate retained45 without learning grant");
 string currentMode=MobileBladeRootFieldContract.RuntimeMode;
 Check(MobileBawangRootContract.MatchesWorldDefinition(State()!.Definitions!.Single(d=>d.SourceSkillId==107),currentMode)&&MobileGunsaoRootContract.MatchesWorldDefinition(State()!.Definitions!.Single(d=>d.SourceSkillId==2337),endurance),"retained107_2337 exact actual world definitions beside four v5 roots");
 Check(State()!.Definitions![24].SourceSkillId==2367&&MobileMingjingRootContract.MatchesWorldDefinition(State()!.Definitions![24],endurance),"retained2367 exact actual world index24 preserved");
 Check(State()!.Definitions![25].SourceSkillId==110&&MobileLiuheRootContract.MatchesWorldDefinition(State()!.Definitions![25],currentMode),"new110 only index25 and exact actual world digest");
 Check(State()!.Definitions!.Where(d=>C.IsResourceDefinition(d.DefinitionId)).Count()==4&&State()!.Definitions!.Where(d=>C.IsResourceDefinition(d.DefinitionId)).All(d=>MobileAggregatedQiRecoveryWireContract.MatchesDefinition(d,currentMode)),"exact four preserved current44 resource identities on actual wire");
 Check(MobileBladeRootCombatPolicy.FieldWorldEnabled(host.Store.State)&&!MobileBladeRootCombatPolicy.SingleWorldEnabled(host.Store.State)&&!MobileBladeRootCombatPolicy.EnduranceWorldEnabled(host.Store.State),"actual exact Field world49 provider, not standard mode alias");
 Check(State() is{TargetUid:0,TargetKnown:false,TargetCreationGeneration:0,Targets:not null} fieldState&&fieldState.PolicyId==MobileBladeRootFieldContract.PolicyId&&MobileBladeRootFieldContract.IsTargetsShapeValid(fieldState.Targets)&&fieldState.Targets.Any(t=>t.Uid==28732)&&fieldState.Targets.Any(t=>t.Uid==28733),"actual2961 Field directory includes source eligible28732 and passive28733");
 Check(State()!.Definitions!.Where(d=>C.IsResourceDefinition(d.DefinitionId)).All(d=>MobileAggregatedQiRecoveryWireContract.MatchesDefinition(d,MobileBladeRootFieldContract.RuntimeMode)&&d.ConfigurationDigest==C.Find(d.DefinitionId)!.ConfigurationDigest),"actual Field four roots carry exact standard damage digests under separate Field mode");
 Check(ClientSpeed(client)==4&&ClientSpeed(watcher!)==4,"both original create82 speed4 before any slow");
 var displayView=new Jianxia2.Client.Business.MobileTumoDemoView(true,State()!.Definitions!,11931,"",0,true,true,true,true,"无赖",false,true,"ready",RootCombat:true,Gas:State()!.Gas,AggregatedQi:C.Inactive());
 Check(displayView.AggregatedQiKnown&&displayView.ResourcesEnough&&displayView.CostText=="消耗聚气1"&&displayView.SupportText.Contains("85%持续3秒"),"actual K-view new v5 known and cost1 independent from MP0 with explicit NEW slow hint");
 var zeroView=displayView with{CurrentMp=100,AggregatedQi=C.Inactive() with{Activated=true,Current=0,Revision=1}};
 Check(!zeroView.ResourcesEnough&&zeroView.Reason.Contains("聚气不足"),"actual K-view zeroqi cannot borrow MP100 or free cost0");
 Check(!(displayView with{AggregatedQi=MobileAggregatedQiExtensionContract.Inactive()}).AggregatedQiKnown,"actual K-view rejects old epoch as new current view authority");

 int ownerStart=wire.Observations.Count,watchStart=watcherWire!.Observations.Count;
 // Fresh source initial1 allows one genuine cost1 root. No RNG, clock or resource injection.
 var done=Cast(11931);
 var slow=done.LieyangSlowAudit;
 if(slow is null)
 {
  Check(done.LieyangTwo!.Impacts.Count(x=>x.Ordinal==2&&x.Impact.Trace.Damage>0&&x.Impact.Trace.HpAfter>0)==0,"no eligible natural source second hit means no fabricated slow");
  RetireEnemyEngagement();Cast(11926);RetireEnemyEngagement();ownerStart=wire.Observations.Count;watchStart=watcherWire.Observations.Count;done=Cast(11931);slow=done.LieyangSlowAudit;
 }
 Check(slow is{Disposition:MobileLieyangSlowDisposition.Started}&&done.AggregatedQiRecovery is not null&&done.AggregatedQiExtension is null,"ordinary187 source1069 positive actual same-commit slow audit");
 Until(()=>Speeds(wire,ownerStart).Length>=1&&Speeds(watcherWire,watchStart).Length>=1,"actual dual start84");
 ExactSpeed(Speeds(wire,ownerStart)[0],3.4f,"owner start");ExactSpeed(Speeds(watcherWire,watchStart)[0],3.4f,"observer start");
 Check(ClientSpeed(client)==3.4f&&ClientSpeed(watcher!)==3.4f&&host.CaptureOrdinaryCreature(8,28732).Movement.MoveSpeed==3.4f,"both production Networking and real canonical read85percent");
 Until(()=>Speeds(wire,ownerStart).Length>=2&&Speeds(watcherWire,watchStart).Length>=2,"actual natural deadline dual restore84",8);
 ExactSpeed(Speeds(wire,ownerStart)[1],4f,"owner expiry");ExactSpeed(Speeds(watcherWire,watchStart)[1],4f,"observer expiry");
 Check(ClientSpeed(client)==4&&ClientSpeed(watcher!)==4&&host.CaptureOrdinaryCreature(8,28732).Movement.MoveSpeed==4,"both decoded current scope and actual authority restored4");
 var os=Speeds(wire,ownerStart);var ws=Speeds(watcherWire,watchStart);
 Console.WriteLine("SLOW_WIRE_TIME "+Json(new{ownerMilliseconds=Stopwatch.GetElapsedTime(os[0].Timestamp,os[1].Timestamp).TotalMilliseconds,observerMilliseconds=Stopwatch.GetElapsedTime(ws[0].Timestamp,ws[1].Timestamp).TotalMilliseconds,actualDurationTicks=slow!.ActiveEnds-slow.ActiveStarted,slow.Frequency}));
 Check(slow.ActiveEnds-slow.ActiveStarted==3*slow.Frequency,"actual held duration exactly3 Stopwatch seconds not sourcepersist units");
 Check(os.Length==2&&ws.Length==2,"one start and one restore per actual current peer");
 Check(done.LieyangTwo!.Impacts.Length==2&&done.LieyangTwo.Impacts[1].Impact.Trace.SourceSkillId==1069&&done.LieyangSlowAudit!.Parent.HpAfter==done.LieyangTwo.Impacts[1].Impact.Trace.HpAfter,"two source damage traces unchanged by speed publication");
 RetireBothFieldScopes();
 // The adjacent, originally configured28733 is a legal Field target, not a
 // fallback alias for28732. Original positions are used by real47/targeting.
 targetUid=28733;Refresh();
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28733,10)) is{} passive&&IsTarget(passive)&&watcher is{} fieldObserver&&fieldObserver.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28733,10)) is{} watchedPassive&&fieldObserver.IsBladeRootFieldTarget(watchedPassive),"both actual Field directories bind current passive28733");
 var passiveSpeedBefore=ReadPassiveSpeed("before_passive_acceptance");
 Check(passiveSpeedBefore is{Canonical:0,OwnerRaw:0,ObserverRaw:0,Bound:false,Chase:false},"actual stationary passive canonical and both original82 speed0, unbound and not chase");
 var passiveQiBefore=Qi()??throw new InvalidOperationException("passive_qi_prefix_missing");
 int passiveOwnerStart=wire.Observations.Count,passiveObserverStart=watcherWire.Observations.Count;
 var passiveOldOwner=Target();var passiveOldObserver=watcher!.OrdinaryScope!.Registry.FindController(ObjGuid.Create(28733,10))??throw new InvalidOperationException("passive_observer_creation_missing");var passiveOldServer=host.CaptureOrdinaryCreature(8,28733).CreationIdentity;
 FieldGate("before_passive_refill",11926);
 var refill=Cast(11926);Check(refill.TargetUid==28733&&refill.AggregatedQiRecovery is{PrimaryGainSourceSkill:2481}&&Qi()!.Current==1,"ordinary source2458 on legal passive target supplies one NEW qi for next cost");
 WaitFieldNaturalCreation(refill,passiveOldOwner,passiveOldObserver,passiveOldServer);
 // Always issue the real47 navigation even if its destination is near the current metric; do not replace a readiness wait with a synthetic stop.
 var passivePosition=host.CaptureOrdinaryCreature(8,28733).Position;WalkTo(passivePosition.X,passivePosition.Z);Refresh();FieldGate("before_passive11931_after_real47_and49");
 Check(Resources().Hp>0&&ActualIdle(),"living owner actual stopped runtime before passive11931");
 var passiveDone=Cast(11931);
 Check(passiveDone.TargetUid==28733&&passiveDone.LieyangSlowPlan is{ChaseEnabledAtAcceptance:false}&&passiveDone.LieyangSlowAudit is null,"mandatory explicit ineligible passive plan, no fabricated slow audit");
 Check(passiveDone.LieyangTwo is{} two&&two.Impacts.Length==2&&two.Impacts[0].Impact.Trace.SourceSkillId==1056&&two.Impacts[1].Impact.Trace.SourceSkillId==1069&&two.Impacts[1].Impact.Trace.HpAfter>0,"legal passive Field target keeps both original damage ordinals and remains alive");
 Check(!wire.Observations.Skip(passiveOwnerStart).Concat(watcherWire.Observations.Skip(passiveObserverStart)).Any(p=>!p.Upload&&p.Packet.Opcode==84&&new Jianxia2.MobileWorldProtocol.PacketReader(p.Packet.Payload).Guid()==ObjGuid.Create(28733,10)&&AttributeCodec.Decode(new(84,p.Packet.Payload),ObjectPropertyType.Creature).Values.Any(v=>v.Index==9)),"no speed84 is published for passive target on either actual peer");
 var passiveSpeedAfter=ReadPassiveSpeed("after_passive_two_original_impacts");
 Check(passiveSpeedAfter==passiveSpeedBefore&&passiveSpeedAfter is{Canonical:0,Bound:false,Chase:false},"passive actual canonical speed unchanged at original0 with no slow binding");
 var passiveQiAfter=Qi()??throw new InvalidOperationException("passive_qi_final_missing");
 Check(passiveQiAfter.Current==0,"passive final actual highestQi balance0 independent of speed assertion");
 Check(passiveQiAfter.Revision==passiveQiBefore.Revision+2&&passiveQiAfter.Receipts.Length==passiveQiBefore.Receipts.Length+2,"passive exact gain then cost resource revision and receipt count");
 var gain=passiveQiAfter.Receipts[^2];var cost=passiveQiAfter.Receipts[^1];
 Check(gain.Reason==AggregatedQiRecoveryReason.YangyanPrimaryCommittedGain&&gain.Parent.ParentSequence==refill.Sequence&&gain.CurrentBefore==0&&gain.CurrentAfter==1&&refill.AggregatedQiRecovery?.PrimaryGainSourceSkill==2481,"actual passive2481 gain receipt and exact parent stamp");
 Check(cost.Reason==AggregatedQiRecoveryReason.LieyangAcceptedCost&&cost.Parent.ParentSequence==passiveDone.Sequence&&cost.CurrentBefore==1&&cost.CurrentAfter==0&&passiveDone.AggregatedQiRecovery is{PrimaryGainSourceSkill:null},"actual passive1056 cost receipt and no primary gain stamp");
 fieldGateSamples.Add(new{label="passive_final_qi_conjunct",passiveQiAfter.Current,passiveQiAfter.Revision,receipts=passiveQiAfter.Receipts.Select(x=>new{x.ResourceSequence,x.Reason,x.CurrentBefore,x.CurrentAfter,x.RevisionBefore,x.RevisionAfter,parentSequence=x.Parent.ParentSequence})});
 File.WriteAllText(Path.Combine(output,"field-preflight-samples.json"),Json(fieldGateSamples));
 // Real acknowledgements and retired runtime/scope fences precede the cold snapshot.
 var finalBHandle=owners[watcherId].Handle;var finalAHandle=owners[character].Handle;
 var finalAClient=client;var finalAWire=wire;uint finalAId=character;
 try
 {
  client=watcher??throw new InvalidOperationException("final_observer_required");wire=watcherWire;character=watcherId;
  Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"observer actual Leave acknowledged before cold snapshot");
 }
 finally{client=finalAClient;wire=finalAWire;character=finalAId;}
 Check(!owners[watcherId].Registry.IsLive(finalBHandle)&&watcher!.OrdinaryScope is null,"observer actual scope and runtime retired before cold snapshot");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"owner actual Leave acknowledged before cold snapshot");
 Check(!owners[character].Registry.IsLive(finalAHandle)&&client.OrdinaryScope is null,"owner actual scope and runtime retired before cold snapshot");
 string exact;lock(Gate())exact=Json(host.Store.State);
 CloseObserver();CloseCurrent("complete");host=NewHost();Check(Json(host.Store.State)==exact,"cold actual Host preserves audit qi MP RNG and full history without replay");host.DisposeAsync().AsTask().GetAwaiter().GetResult();
 Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,"summary.json"),Json(new{passed=true,checks,catalog=44,endurance,ordinary187=true,dualActual84=true,naturalExpiry=true,actualWalking=false,reentry=false,field=true,passiveTarget=28733,scope="actual Field49 directory, eligible28732 same-commit slow and dual84 expiry, passive28733 explicit ineligible plan retains two source impacts and no speed84; no sourceRNG or HP injection"}));Console.WriteLine("JOINT44_SLOW_FIELD_ACTUAL_TCP_PASS "+checks);
}
catch(Exception e){Directory.CreateDirectory(output);try{FieldGate("terminal_failure");}catch(Exception diagnostic){File.WriteAllText(Path.Combine(output,"diagnostic-failure.txt"),diagnostic.ToString());}CaptureWire("failure");CloseObserver();File.WriteAllText(Path.Combine(output,"failure.txt"),e.ToString());Console.WriteLine("FAILURE_STATE_DERIVED_CREDENTIAL_KEYS_REMOVED "+SafeWireEvidence.Serialize(new{client.Phase,client.Failure,error=SkillError(),state=State(),casts=character==0?null:Ledger()}));throw;}
finally{AppDomain.CurrentDomain.FirstChanceException-=observedError;CloseObserver();client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{wire?.Dispose();}}
