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
int checks=0;uint character=0,targetUid=28732;bool endurance=Environment.GetEnvironmentVariable("QI24_MODE")=="endurance";string activeSave=save;
if (Environment.GetEnvironmentVariable("QI24_PRIOR23") is not null || Environment.GetEnvironmentVariable("QI28_PRIOR27") is not null)
 throw new InvalidOperationException("private43_fresh_three_world_only_no_historical_input");
string? prior23=null,prior27=null;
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
SourceIdleMpAudit? sourceIdleAudit=null;
Action? flushSourceIdleAudit=null;
int boundarySequence=0;
Action? movementSampler=null;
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
using var primaryClient=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootCombat:!endurance,enableBladeRootEndurance:endurance);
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
  movementSampler?.Invoke();if(done())return;Thread.Sleep(2);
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
 File.WriteAllLines(Path.Combine(output,"observer-wire.safe-derived.jsonl"),SafeWireEvidence.Rows(watcherWire!.Observations));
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

void ObserveActualSlowedWalk(StoredMobileTumoCast cast,int ownerWireStart,int observerWireStart)
{
 var audit=cast.LieyangSlowAudit??throw new InvalidOperationException("actual committed slow required");
 New_CanonicalCreatureState Creature()
 {
  var entries=(MobileOrdinaryMapEntries)typeof(BusinessServer).GetField("_mobileOrdinaryMaps",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
  return entries.Find(8,28732)!.Creature;
 }
 object Engagement()=>typeof(BusinessServer).GetField("_mobileRootEnemyEngagement",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)??throw new InvalidOperationException("actual engagement required");
 object? Held(object o,string n)=>o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!.GetValue(o);
 object engagement;object creation;Vector3f start;long hp;
 lock(Gate())
 {
  engagement=Engagement();var e=Creature();var snap=e.Capture();creation=snap.CreationIdentity;start=snap.Position;hp=snap.ResourceState.Hp;
  Check((uint)Held(Held(engagement,"Scope")!,"Character")! == character,"actual first-positive engagement still belongs to caster");
  Check(ReferenceEquals(Held(engagement,"NpcCreation"),creation),"actual engagement and current NPC share creation before movement");
 }
 var records=new List<MovementSample>();
 string qiBefore=Json(Qi()??throw new InvalidOperationException("movement_committed_qi_missing"));string auditBefore=Json(audit);string rngBefore=Json(host.Store.State.MobileBladeRootCombats![character]);
 void Sample()
 {
  lock(Gate())
  {
   var e=Creature();var snap=e.Capture();var metric=e.CaptureMotion()!.State;
   if(!ReferenceEquals(snap.CreationIdentity,creation)||snap.IsDead)throw new InvalidOperationException("movement target lifecycle changed");
   var a=owners[character];var b=owners[watcherId];var ap=a.Registry.CaptureMetric(a.Handle).State.Position;var bp=b.Registry.CaptureMetric(b.Handle).State.Position;
   var sample=new MovementSample(Stopwatch.GetTimestamp(),metric.LastAcceptedFrame,metric.Revision,metric.LastCommandSequence,metric.Position.X,metric.Position.Z,metric.Moving,snap.Movement.MoveSpeed,MetricPoint.Distance(ap,metric.Position),MetricPoint.Distance(bp,metric.Position));
   if(records.Count==0||records[^1].Frame!=sample.Frame||records[^1].Speed!=sample.Speed||records[^1].X!=sample.X||records[^1].Z!=sample.Z||Math.Abs(records[^1].OwnerDistance-sample.OwnerDistance)>.01||Math.Abs(records[^1].ObserverDistance-sample.ObserverDistance)>.01)records.Add(sample);
  }
 }
 // A real requested route, not a coordinate write. Both actual metric owners must
 // cross the source chase Range3; requesting only2.2m is not a chase proof.
 var destination=new Vector3f(start.X+(float)(MobileBladeEnemyChaseContract.RangeMetres+1.2),0,start.Z);
 Sample();movementSampler=Sample;
 try
 {
  Check(client.RequestRepeatedPath(destination),"owner real47 to candidate reachable Range+1.2 endpoint");
  Check(watcher!.RequestRepeatedPath(destination),"observer real47 to same candidate endpoint");
  Until(()=>Stopwatch.GetTimestamp()>=audit.ActiveEnds+Stopwatch.Frequency/8,"unchanged original3second movement observation",8);
 }
 finally{movementSampler=null;Sample();Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,"actual-movement-samples.json"),Json(new{actualEngagementCharacter=character,creationStayedCurrent=true,requestedDestination=destination,sourceRange=MobileBladeEnemyChaseContract.RangeMetres,sourceApproach=MobileBladeEnemyChaseContract.ApproachMetres,baseMetricBudget=MetricAction.FrameBudget,slowMetricBudget=MetricNpcSlowAction.FrameBudget,audit.ActiveStarted,audit.ActiveEnds,audit.Frequency,samples=records}));}
 Check(records.Any(x=>x.OwnerDistance>MobileBladeEnemyChaseContract.RangeMetres)&&records.Any(x=>x.ObserverDistance>MobileBladeEnemyChaseContract.RangeMetres),"both actual metric owners crossed Range3 not just requested movement");
 var steps=records.Zip(records.Skip(1),(a,b)=>new{A=a,B=b,Distance=MetricPoint.Distance(new(a.X,a.Z),new(b.X,b.Z))}).Where(x=>x.B.Frame==x.A.Frame+1&&x.A.Speed==3.4f&&x.B.Speed==3.4f&&x.B.Timestamp<audit.ActiveEnds&&x.Distance>1e-10).ToArray();
 Check(steps.Length>0,"actual source selected positive adjacent-frame step occurred while slow lease active");
 Check(steps.All(x=>x.Distance<=MetricNpcSlowAction.FrameBudget+1e-9)&&steps.Any(x=>Math.Abs(x.Distance-MetricNpcSlowAction.FrameBudget)<1e-9),"actual positive metric step uses85percent source budget with waypoint remainder allowed");
 Check(Math.Abs(MetricNpcSlowAction.FrameBudget/MetricAction.FrameBudget-.85)<1e-12,"observed slow step is85percent of exact existing normal callback budget, not wallclock interpolation");
 bool WalkFrame(BladeRootWireProbe.Observation p)=>!p.Upload&&p.Packet.Opcode==215&&new Jianxia2.MobileWorldProtocol.PacketReader(p.Packet.Payload).Guid()==ObjGuid.Create(28732,10);
 Check(wire!.Observations.Skip(ownerWireStart).Any(WalkFrame)&&watcherWire!.Observations.Skip(observerWireStart).Any(WalkFrame),"both actual peers received original215 NPC walking publication");
 lock(Gate()){var snap=Creature().Capture();Check(ReferenceEquals(snap.CreationIdentity,creation)&&snap.ResourceState.Hp==hp,"actual NPC movement keeps same creation and damage-settled HP");Check(ReferenceEquals(Engagement(),engagement),"movement did not manufacture or retarget engagement");}
 Check(Json(Qi()??throw new InvalidOperationException("movement_after_qi_missing"))==qiBefore&&Json(Ledger().Casts[^1].LieyangSlowAudit??throw new InvalidOperationException("movement_after_audit_missing"))==auditBefore&&Json(host.Store.State.MobileBladeRootCombats![character])==rngBefore,"movement adds no Qi audit refresh or player-skill random draw");
}

try
{
 Check(endurance&&observerMode,"joint43 exact endurance positive movement fresh dual scene");
 Check(MobileBladeRootCombatContract.ActionCatalogVersion==43&&BladeRootCombatDefinitions.All.Count==25,"actual private current43 exact25 roots");
 Check(MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,43)&&new[]{19,20,21,22,23,24,25,28,34,36,39,40,41,42}.All(v=>!MobilePlayerRootExtensionContract.AcceptsClientCatalog(true,v)),"old peers never negotiate new current43 roots");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"actual TCP transparent observer");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,"new synthetic cloud account auth");NewCharacter();SetupObserver();
 Check(State()!.Definitions!.Length==25&&State()!.Definitions!.Select(d=>d.DisplaySkillId).Distinct().Count()==25,"actual43 wire exactly25 unique current roots");
 Check(client.CanUseChanyuanRecovery&&client.ChanyuanLearning.Value is{Learned:false}&&watcher!.CanUseChanyuanRecovery&&watcher.ChanyuanLearning.Value is{Learned:false},"both actual43 Auth negotiate retained45 without learning grant");
 string currentMode=(endurance?MobileBladeRootEnduranceContract.RuntimeMode:MobileBladeRootCombatContract.RuntimeMode);
 Check(MobileBawangRootContract.MatchesWorldDefinition(State()!.Definitions!.Single(d=>d.SourceSkillId==107),currentMode)&&MobileGunsaoRootContract.MatchesWorldDefinition(State()!.Definitions!.Single(d=>d.SourceSkillId==2337),endurance),"retained107_2337 exact actual world definitions beside four v5 roots");
 Check(State()!.Definitions![^1].SourceSkillId==2367&&MobileMingjingRootContract.MatchesWorldDefinition(State()!.Definitions![^1],endurance)&&State()!.Definitions!.All(d=>d.SourceSkillId!=110),"retained2367 exact actual world tail25 and foreign110 absent");
 Check(State()!.Definitions!.Where(d=>C.IsResourceDefinition(d.DefinitionId)).Count()==4&&State()!.Definitions!.Where(d=>C.IsResourceDefinition(d.DefinitionId)).All(d=>MobileAggregatedQiRecoveryWireContract.MatchesDefinition(d,currentMode)),"exact four new current43 resource identities on actual wire");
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
 ObserveActualSlowedWalk(done,ownerStart,watchStart);
 Until(()=>Speeds(wire,ownerStart).Length>=2&&Speeds(watcherWire,watchStart).Length>=2,"actual natural deadline dual restore84",8);
 ExactSpeed(Speeds(wire,ownerStart)[1],4f,"owner expiry");ExactSpeed(Speeds(watcherWire,watchStart)[1],4f,"observer expiry");
 Check(ClientSpeed(client)==4&&ClientSpeed(watcher!)==4&&host.CaptureOrdinaryCreature(8,28732).Movement.MoveSpeed==4,"both decoded current scope and actual authority restored4");
 var os=Speeds(wire,ownerStart);var ws=Speeds(watcherWire,watchStart);
 Console.WriteLine("SLOW_WIRE_TIME "+Json(new{ownerMilliseconds=Stopwatch.GetElapsedTime(os[0].Timestamp,os[1].Timestamp).TotalMilliseconds,observerMilliseconds=Stopwatch.GetElapsedTime(ws[0].Timestamp,ws[1].Timestamp).TotalMilliseconds,actualDurationTicks=slow!.ActiveEnds-slow.ActiveStarted,slow.Frequency}));
 Check(slow.ActiveEnds-slow.ActiveStarted==3*slow.Frequency,"actual held duration exactly3 Stopwatch seconds not sourcepersist units");
 Check(os.Length==2&&ws.Length==2,"one start and one restore per actual current peer");
 Check(done.LieyangTwo!.Impacts.Length==2&&done.LieyangTwo.Impacts[1].Impact.Trace.SourceSkillId==1069&&done.LieyangSlowAudit!.Parent.HpAfter==done.LieyangTwo.Impacts[1].Impact.Trace.HpAfter,"two source damage traces unchanged by speed publication");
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
 Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,"summary.json"),Json(new{passed=true,checks,catalog=43,endurance,ordinary187=true,dualActual84=true,naturalExpiry=true,actualWalking=true,reentry=false,scope="actual TCP source1056/1069 two impacts with v5 cost1 and same committed audit; no sourceRNG or HP injection"}));Console.WriteLine("JOINT43_SLOW_ACTUAL_MOVEMENT_TCP_PASS "+checks);
}
catch(Exception e){Directory.CreateDirectory(output);CaptureWire("failure");CloseObserver();File.WriteAllText(Path.Combine(output,"failure.txt"),e.ToString());Console.WriteLine("FAILURE_STATE_DERIVED_CREDENTIAL_KEYS_REMOVED "+SafeWireEvidence.Serialize(new{client.Phase,client.Failure,error=SkillError(),state=State(),casts=character==0?null:Ledger()}));throw;}
finally{AppDomain.CurrentDomain.FirstChanceException-=observedError;CloseObserver();client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{wire?.Dispose();}}

sealed record MovementSample(long Timestamp,ulong Frame,ulong Revision,ulong Command,double X,double Z,bool Moving,float Speed,double OwnerDistance,double ObserverDistance);
