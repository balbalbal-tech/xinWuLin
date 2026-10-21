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
if(args.Length==2&&args[0]=="--hp-proof-fixture"){NpcSourceHpTailFixture.Run(args[1]);return;}
if(args.Length==2&&args[0]=="--hp-maintenance-fixture"){NpcMaintenance180Fixture.Run(args[1]);return;}
if(args.Length is <3 or >6)throw new ArgumentException("source-root original-maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;uint character=0,targetUid=28733;
var prior43=JsonSerializer.Deserialize<Dictionary<string,MobileBladeActionDefinition[]>>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"catalog43-actual-definitions.json")),new JsonSerializerOptions{PropertyNameCaseInsensitive=true,UnmappedMemberHandling=System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow})!["endurance"];
string? prior2337Receipt=null,prior2337Marker=null;
uint? prior2337ProbabilityAfter=null,prior2337ExternalAfter=null;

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
string activeSave=save; (string Path,long Sequence,int Mp,int Gas,string Rng)? pendingCopy=null;
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer NewHost()
{var value=new BusinessServer(new(business,activeSave,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));value.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);return value;}
var host=NewHost();BladeRootWireProbe? wire=null;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootEndurance:true);
long lastPump=Stopwatch.GetTimestamp();string username="blade"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
// Test-only read-only observation. Never mutates source fields or delays transport.
var diagnosticRows=new List<object>();var diagnosticErrors=new List<object>();var diagnosticRefs=new Dictionary<object,int>(ReferenceEqualityComparer.Instance);
int diagnosticLost=0,diagnosticWireCursor=0;
int RefId(object value){if(!diagnosticRefs.TryGetValue(value,out int id))diagnosticRefs[value]=id=diagnosticRefs.Count+1;return id;}
void CaptureDiagnostic(string phase,bool includeClient=false)
{
 try
 {
 lock(Gate())
 {
  if(character==0)return;
  if(diagnosticRows.Count>=8192){diagnosticLost++;return;}
  var maps=(MobileOrdinaryMapEntries?)typeof(BusinessServer).GetField("_mobileOrdinaryMaps",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host);
  var entry=maps?.Find(8,targetUid);if(entry is null)return;
  var canonical=host.CaptureOrdinaryCreature(8,targetUid);var held=entry.Creature.Capture();var runtime=entry.Creature.InspectRuntime();
  var creations=(MobilePracticeCreationRegistry)typeof(BusinessServer).GetField("_mobilePracticeCreations",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
  long? generation=creations.TryGetValue(canonical.CreationIdentity,out long cg)?cg:null;
  var ledger=host.Store.State.MobileTumoCasts?.GetValueOrDefault(character);
  var sessions=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_mobileTumoSessions",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
  var heldCasts=new List<object>();
  foreach(var session in sessions.Values)
  {
   var cast=session!.GetType().GetField("Cast",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(session);if(cast is null)continue;
   object Read(string name)=>cast.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(cast)!;
   var target=(MobileOrdinaryMapEntry)Read("Target");var receipt=(StoredMobileTumoCast)Read("Receipt");
   if(target.Subject.SourceNpcId!=targetUid)continue;var value=target.Creature.Capture();
   heldCasts.Add(new{receipt.Serial,receipt.SourceSkillId,receipt.TargetCreation,actualGuid=value.Guid,actualCreationRef=RefId(value.CreationIdentity),acceptedCreationRef=RefId(Read("TargetCreation")),matchesCanonical=ReferenceEquals(value.CreationIdentity,canonical.CreationIdentity),value.Revision,value.Live,value.IsDead,value.ResourceState.Hp,value.ResourceState.MaxHp});
  }
  object? clientState=null;
  if(includeClient&&client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} owner)
  {var snap=owner.Snapshot();clientState=new{owner.Guid,owner.Alive,creationRef=RefId(owner.CreationIdentity),scopeRef=RefId(owner.ScopeIdentity),owner.AppliedHealthMessages,hp=snap.Body.Values64[3],maxHp=snap.Body.Values64[4],snap.Body.Unit.IsDead};}
  var heartbeat=runtime.LastResult;
  object? source=heartbeat is null?null:new{disposition=heartbeat.Disposition.ToString(),heartbeat.BoundaryPc,heartbeat.Reason,hp=heartbeat.Snapshot.Root.Attributes[2],maxHp=heartbeat.Snapshot.Root.Attributes[1],heartbeat.Snapshot.RootRevision,
   tail=heartbeat.TailTrace.Take(128).Select(e=>new{e.PC,e.Operation,e.Offset,e.Value}).ToArray(),tailTruncated=heartbeat.TailTrace.Count>128,
   idle=heartbeat.Idle is{} idle?new{idle.CanApply,idle.Regenerated,expectedHp=idle.Expected.Attributes[2],expectedMaxHp=idle.Expected.Attributes[1],attributeEffects=idle.Effects.OfType<IdleAttributeWrite>().Take(128).Select(e=>new{e.PC,slot=e.Slot.ToString(),mode=e.Mode.ToString(),e.Argument,e.Before,e.After}).ToArray(),counterEffects=idle.Effects.OfType<IdleCounterWrite>().Take(128).Select(e=>new{e.PC,e.Before,e.After}).ToArray(),effectsTruncated=idle.Effects.Count>128}:null,
   maintenance=heartbeat.Maintenance is{} maintenance?new{maintenance.Revision,maintenance.Frame,effects=maintenance.Effects.Take(128).Select(e=>new{e.PC,target=e.Target.ToString(),e.Index,e.Before,e.After,e.Operand,e.Mode}).ToArray(),effectsCount=maintenance.Effects.Count,traceCount=maintenance.Trace.Count,traceCaptureLimit=256,trace=maintenance.Trace.Take(256).Select(e=>new{e.PC,e.Operation,e.Index,e.Value}).ToArray(),finalHp=maintenance.FinalAttributes.GetValueOrDefault(2),finalMaxHp=maintenance.FinalAttributes.GetValueOrDefault(1),effectsTruncated=maintenance.Effects.Count>128,traceTruncated=maintenance.Trace.Count>256}:null};
  var prefixes=ledger?.Casts.Select(c=>new{c.Sequence,c.Serial,c.SourceSkillId,c.Status,c.MpBefore,c.MpAfter,c.TargetUid,c.TargetCreation,c.DefinitionId,c.ConfigurationDigest,root=c.RootImpact is{} imp?new{imp.ResolvedMs,imp.Frame,imp.TargetRevision,imp.Trace.Damage,imp.Trace.HpBefore,imp.Trace.HpAfter,imp.Trace.SeedBefore,imp.Trace.SeedAfter,imp.Trace.DrawCount}:null}).ToArray();
  var rng=host.Store.State.MobileBladeRootCombats?.GetValueOrDefault(character);
  diagnosticRows.Add(new{phase,ticks=Stopwatch.GetTimestamp(),clockFrequency=Stopwatch.Frequency,targetUid,generation,canonical=new{canonical.Guid,creationRef=RefId(canonical.CreationIdentity),canonical.Revision,canonical.Live,canonical.IsDead,canonical.ResourceState.Hp,canonical.ResourceState.MaxHp,canonical.Position},held=new{held.Guid,creationRef=RefId(held.CreationIdentity),sameAsCanonical=ReferenceEquals(held.CreationIdentity,canonical.CreationIdentity),held.Revision,held.Live,held.IsDead,held.ResourceState.Hp,held.ResourceState.MaxHp},heldCasts,owner=clientState,runtime=new{rootRef=RefId(runtime.RootLifetime),runtime.LastFrame,runtime.Completed,runtime.Counter18B0,runtime.Idle18C4,runtime.Action,runtime.Duration,runtime.IsDead},sourceHeartbeat=source,probabilityAndExternal=rng is null?null:new{rng.InitialProbabilitySeed,rng.ProbabilitySeed,rng.DrawCount,rng.InitialExternalSeed,rng.ExternalSeed,rng.ExternalDrawCount},prefixes});
 }
 }
 catch(Exception ex)
 {
  // Diagnostics must not throw into a production callback or alter its outcome.
  lock(Gate()){if(diagnosticErrors.Count<16)diagnosticErrors.Add(new{phase,type=ex.GetType().FullName,message=ex.Message});else diagnosticLost++;}
 }
}
void ObserveDiagnosticPackets()
{
 if(wire is null)return;var all=wire.Observations.ToArray();
 foreach(var item in all.Skip(diagnosticWireCursor))if(!item.Upload&&item.Packet.Opcode is 82 or 83 or 85 or 171 or 172 or 188 or 193 or 194 or 195 or 176 or 197)
  CaptureDiagnostic("after_actual_client_pump_op"+item.Packet.Opcode,true);
 diagnosticWireCursor=all.Length;
}
void FlushDiagnostic()
{
 object[] rows,errors;int lost;lock(Gate()){rows=diagnosticRows.ToArray();errors=diagnosticErrors.ToArray();lost=diagnosticLost;}
 // All JSON formatting and filesystem writes occur after releasing the Host gate.
 Directory.CreateDirectory(output);File.WriteAllLines(Path.Combine(output,"health-observations.jsonl"),rows.Select(Json));
 File.WriteAllText(Path.Combine(output,"health-observation-boundary.json"),Json(new{lost,rows=rows.Length,errors,limit=8192,source="read-only existing lifecycle/player-heartbeat and outbound seams; no direct primary-commit hook; wire and after-publication points are labeled separately",prefixScope="selected immutable scalar snapshot only; complete historical-prefix equality remains checked by unchanged original fixture",sourceEvidenceBorrowedFromVerifiedMingjingV4=true,liuheOwnerFirstRun=true}));
}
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
void AttachHeartbeat(){pendingHeartbeat=0;pendingResource=null;host.BeforeMobileMetricHeartbeatForTest=id=>{FlushHeartbeat();CaptureDiagnostic("before_actual_player_heartbeat_same_source_frame");var held=owners[id];pendingHeartbeat=id;pendingResource=held.Registry.CaptureMetric(held.Handle).Resources;};
host.BeforeLifecycleTick=()=>CaptureDiagnostic("before_actual_lifecycle");
host.AfterLifecycleTickBoundaryForTest=()=>{FlushHeartbeat();CaptureDiagnostic("after_actual_lifecycle");};
host.BeforeOutboundWriteForTest=(op,ct)=>{if(op is 188 or 195 or 176 or 197)CaptureDiagnostic("before_actual_outbound_op"+op);return Task.CompletedTask;};}
AttachHeartbeat();
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual()
{lock(Gate()){var owner=owners[character];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return(owner.Registry.CaptureMetric(owner.Handle).State,owner.Registry.InspectMetricQueue(owner.Handle),owner.Registry.IsMetricSpatialTransferReady(owner.Handle));}}
bool ActualIdle(){var a=Actual();return !a.State.Moving&&a.Queue.PendingCount==0&&a.Queue.RouteToken is null&&a.Ready;}
void Until(Func<bool> done,string label,int seconds=20)
{
 long until=Environment.TickCount64+seconds*1000;
 while(true)
 {
  long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(lastPump,now).TotalSeconds;lastPump=now;client.Pump();client.AdvanceRepeated(dt);ObserveDiagnosticPackets();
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
string Json(object? value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
void CheckPrior2337(string label)
{
 var current=Ledger();
 Check(prior2337Receipt is not null&&current.Casts.Count>=1&&Json(current.Casts[0])==prior2337Receipt&&Json(new{current.GunsaoPolicyId,current.GunsaoPolicySha256,current.GunsaoPolicyFirstSequence})==prior2337Marker,"real2337 full receipt and three-marker prefix unchanged "+label);
 Check(current.BawangPolicyId is null&&current.BawangPolicySha256 is null&&current.BawangPolicyFirstSequence is null&&current.BawangValuePolicyId is null&&current.BawangValuePolicySha256 is null&&current.BawangValuePolicyFirstSequence is null&&current.MingjingPolicyId is null&&current.MingjingPolicySha256 is null&&current.MingjingPolicyFirstSequence is null&&host.Store.State.MobileMetricRecords[character].Chanyuan is null&&host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character) is null&&host.Store.State.MobileAggregatedQiExtensions?.GetValueOrDefault(character) is null&&host.Store.State.MobileAggregatedQiRecovery?.GetValueOrDefault(character) is null,"107 2367 learned45 and Qi v3 v4 v5 unchanged-null controls only "+label);
}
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
 File.WriteAllLines(Path.Combine(output,label+"-wire.jsonl"),wire.Observations.Where(p=>p.Packet.Opcode is 102 or 187 or 188 or 193 or 194 or 195 or 176 or 197 or 47 or 49 or 98 or 100 or 2961 or 417 or 2967 or 2968 or 2969)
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
 var stateRequestField=typeof(MobileBootstrapClient).GetField("_tumoStateRequest",BindingFlags.Instance|BindingFlags.NonPublic)!;
 Until(()=>stateRequestField.GetValue(client) is null,"prior2960 retired before replay");
 StoredMobileTumoCasts beforeLedger;StoredMobileBladeRootCombat beforeRng;int mp,creditsBefore;
 lock(Gate()){FlushHeartbeat();beforeLedger=Ledger();beforeRng=host.Store.State.MobileBladeRootCombats![character];mp=Resources().Mp;creditsBefore=sourceMpCredits.GetValueOrDefault(character);}
 string before=Json(beforeLedger),rng=Json(beforeRng);int begin=wire!.Observations.Count;
 Send(request);Check(client.RequestBladeRootEnduranceState(),"sameTCP correlated2960 follows captured187 replay");
 string barrier=(string?)stateRequestField.GetValue(client)??throw new Exception("replay actual RequestId missing");
 Until(()=>Since(begin).Where(p=>!p.Upload&&p.Packet.Opcode==2961).Select(p=>p.Packet.Json<MobileTumoDemoState>()).SingleOrDefault(x=>x.RequestId==barrier) is not null&&stateRequestField.GetValue(client) is null,"actual2960 RequestId response processed after replay187");
 StoredMobileTumoCasts afterLedger;StoredMobileBladeRootCombat afterRng;int afterMp,creditsAfter;
 lock(Gate()){FlushHeartbeat();afterLedger=Ledger();afterRng=host.Store.State.MobileBladeRootCombats![character];afterMp=Resources().Mp;creditsAfter=sourceMpCredits.GetValueOrDefault(character);}
 Check(Json(afterLedger)==before&&Json(afterRng)==rng&&afterMp==mp+creditsAfter-creditsBefore&&!Since(begin).Any(p=>!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197),"captured replay exact fullledger RNG no debit no stages after actual correlated barrier");
}

StoredMobileTumoCast Cast(int display,int gs,uint weapon,int cost,bool gas,bool cancel=false)
{
 Equip(weapon);Refresh();Until(()=>client.CanCastBladeRootEndurance(Target(),display),"ready current root "+display,15);
 int ordinal=Ledger().Casts.Count,begin=wire!.Observations.Count,mp,creditBefore;lock(Gate()){mp=Resources().Mp;creditBefore=sourceMpCredits.GetValueOrDefault(character);}int gasBefore=Ledger().Gas!.Value;ulong cancelToken=Actual().Queue.LastToken+1;
 Check(client.TryCastBladeRootEndurance(Target(),display),"actual187 "+display);
 if(cancel)
 {
  Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Packet.Payload)).Error==0)&&Ledger().Casts.Count==ordinal+1&&Ledger().Casts[^1].Status=="pending","accepted weapon and durable pending before actual47");
  lock(Gate())
  {
   var held=Ledger().Casts[^1];Check(held.Status=="pending"&&held.RootImpact is null,"actual accepted188 durable pending captured before primary");
   string path=Path.Combine(output,"pending110");Directory.CreateDirectory(path);foreach(var file in Directory.GetFiles(activeSave,"*.json"))File.Copy(file,Path.Combine(path,Path.GetFileName(file)));
   pendingCopy=(path,held.Sequence,Resources().Mp,Ledger().Gas!.Value,Json(host.Store.State.MobileBladeRootCombats![character]));
  }
  var pos=client.RepeatedPath!.Motion.Position;
  Check(client.RequestRepeatedPath(new(pos.X+.35f,0,pos.Z)),"actual47 cancellation "+display);
 }
 Until(()=>Ledger().Casts.Count==ordinal+1&&Ledger().Casts[^1].Status!="pending"&&!client.BladeRootEndurancePending,"current root terminal "+display,15);
 var receipt=Ledger().Casts[^1];Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==197&&MobileWorldCodec.DecodeSpellStop(new(197,p.Packet.Payload)).SpellSerial==receipt.Serial),"wire197 flushed "+display);var observed=Since(begin);var packets=observed.Where(p=>!p.Upload&&PlayerPacket(p.Packet)).Select(p=>p.Packet).ToArray();
 Check(observed.Count(p=>p.Upload&&p.Packet.Opcode==187)==1,"one actual uploaded187 "+display);
 var request=observed.Single(p=>p.Upload&&p.Packet.Opcode==187).Packet;
 var response=MobileWorldCodec.DecodeSpellCastResponse(new(188,packets.Single(p=>p.Opcode==188).Payload));
 Check(response.Error==0&&response.SpellSerial==receipt.Serial&&response.InstanceId!=0&&receipt.SourceSkillId==gs&&receipt.DisplaySkillId==display,"accepted188 exact source identity "+display);
 Check(receipt.Requirement!.WeaponType==weapon&&receipt.MpBefore==mp&&receipt.MpAfter==mp-(gas?0:cost)&&Ledger().Gas==gasBefore-(gas?cost:0),"exact accepted receipt resource debit (source idle MP credits are separate) "+display);
 lock(Gate())
 {
  int credits=sourceMpCredits.GetValueOrDefault(character)-creditBefore,live=Resources().Mp;
  Check(live==mp-(gas?0:cost)+credits,"actual runtime MP debit plus exact SourceReturned idle credits "+display);
  Console.WriteLine("ACTUAL_MP_CONSERVATION "+Json(new{display,before=mp,receipt.MpBefore,receipt.MpAfter,live,sourceIdleCredits=credits}));
 }
 Check(receipt.SourceSkillId==110&&receipt.ConfigurationDigest is{Length:64}&&Ledger().LiuhePolicyId==MobileLiuheRootContract.PolicyId&&Ledger().LiuhePolicySha256==MobileLiuheRootContract.Sha256&&Ledger().LiuhePolicyFirstSequence==Ledger().Casts.First(c=>c.SourceSkillId==110).Sequence&&Ledger().LiuheValuePolicyId==MobileLiuheRootContract.ValuePolicyId&&Ledger().LiuheValuePolicySha256==MobileLiuheRootContract.ValueSha256&&Ledger().LiuheValuePolicyFirstSequence==Ledger().Casts.First(c=>c.SourceSkillId==110).Sequence&&Ledger().PlayerWeaponSkillPolicyId is null&&Ledger().PlayerSkillExtensionPolicyId is null&&Ledger().PlayerSkillBatch2PolicyId is null,"exact110 activation without prior19/20/21 markers "+display);
 CheckPrior2337("after110 terminal");
 Check(receipt.LiuheSnapshot is{} own&&own.Attributes.WorldVersion==50&&own.Attributes.WorldPolicy==MobileBladeRootEnduranceContract.RuntimeMode&&own.Attributes.WorldHash==MobileBladeRootCombatPolicy.EnduranceHash&&own.Attributes.Character==character&&receipt.GunsaoSnapshot is null&&receipt.MingjingSnapshot is null&&receipt.AggregatedQiRecovery is null,"110 actualworld50 own typed witness foreign2367/v5 absent");
 var stop=MobileWorldCodec.DecodeSpellStop(new(197,packets.Single(p=>p.Opcode==197).Payload));
 Check(stop.SpellSerial==receipt.Serial&&stop.InstanceId==response.InstanceId&&stop.IsCanceled==cancel,"real197 exact root terminal "+display);
 if(cancel)
 {
  Check(receipt.Status=="cancelled"&&receipt.FollowupImpact is null&&MobileBladeRootCombatPolicy.Impacts(receipt).Count()==(receipt.RootImpact is null?0:1),"movement cancellation terminal without invented followup "+display);
  var ordered=observed.Where(p=>p.Upload&&p.Packet.Opcode==47||!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 195 or 176 or 197).OrderBy(p=>p.Timestamp).ToArray();
  int stageCount=ordered.Count(p=>!p.Upload&&p.Packet.Opcode==195),hurtCount=ordered.Count(p=>!p.Upload&&p.Packet.Opcode==176);
  Check(ordered.Count(p=>p.Upload&&p.Packet.Opcode==47)==1&&stageCount==hurtCount&&stageCount==(receipt.RootImpact is null?0:1),"cancellation trace has exactly receipt-backed primary count "+display);
  Check(gs==110&&stageCount==0&&hurtCount==0,"nonzero-channel weapon cancellation before primary produces no195 or176");
  Console.WriteLine("CANCEL_TIMELINE "+Json(new{display,gs,receipt.Serial,timing=stageCount==0?"before_primary":"after_committed_primary",events=ordered.Select(p=>new{p.Upload,p.Packet.Opcode,p.Timestamp}).ToArray(),clockFrequency=Stopwatch.Frequency}));
  Until(()=>Actual().Queue.LastToken>cancelToken&&ActualIdle()&&client.RepeatedPath is{ActiveOperation:null,CanClick:true,Motion.Moving:false}&&client.MovementWritesCompleted,"cancelled47 plus actual49 stop token and full movement completion");
  long observeUntil=Environment.TickCount64+1400;Until(()=>Environment.TickCount64>=observeUntil,"post197 cancellation observation beyond original110 primary/NEW stop schedule");
  long terminal=ordered.Single(p=>!p.Upload&&p.Packet.Opcode==197).Timestamp;
  Check(!Since(begin).Any(p=>!p.Upload&&p.Timestamp>terminal&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 195 or 176),"no delayed primary or damage after cancellation197 "+display);
 }
 else
 {
  Check(receipt.Status=="resolved"&&receipt.RootImpact is not null&&receipt.FollowupImpact is null&&MobileBladeRootCombatPolicy.Impacts(receipt).Count()==(receipt.RootImpact is null?0:1),"one NEW primary without invented children "+display);
  Check(packets.Where(p=>p.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Opcode).SequenceEqual(new ushort[]{188,193,194,195,176,197}),"ordered real188-193-194-195-176-197 "+display);
  var stage=MobileWorldCodec.DecodeSpellStage(new(195,packets.Single(p=>p.Opcode==195).Payload));
  var hurt=MobileWorldCodec.DecodeUnitHurt(new(176,packets.Single(p=>p.Opcode==176).Payload));
  var impact=receipt.RootImpact!;var trace=impact.Trace;
  Check(stage.SpellId==display&&stage.SpellSerial==receipt.Serial&&hurt.SpellId==display&&hurt.Target==Target().Guid&&hurt.Attacker==client.HeroGuid&&hurt.Damage==trace.Damage&&hurt.FinalHp==trace.HpAfter,"public195/176 carries accepted root and committed damage "+display);
  // Independent consistency checks only. No duplicated settlement formula and
  // no call into Resolve() to manufacture a damage oracle.
  Check(receipt.PhysicalAttack is null&&trace.PhysicalAttack?.Snapshot==receipt.LiuheSnapshot?.Glove&&trace.PhysicalAttack?.Snapshot.SourceInstanceId==2&&trace.PhysicalAttack?.Snapshot.Detail==0,"actual nullable producer snapshot with real source glove2 detail0 "+display);
  Check(trace.SourceSkillId==gs&&trace.DisplaySkillId==display&&trace.HpBefore-trace.HpAfter==trace.Damage&&trace.Damage>=0&&trace.HpAfter>=0&&trace.HpAfter<=1440,"independent committed trace HP conservation "+display);
  object[] hpObservations;
  lock(Gate())
  {
   CaptureDiagnostic("at_original_strict_HP_assert",true);hpObservations=diagnosticRows.ToArray();
  }
  // JSON conversion is outside the Host gate. The timepoint proof rejects every
  // unexplained HP delta, creation change, frame gap, or missing source writer.
  var hpProof=NpcSourceHpTailProof.Verify(hpObservations.Select(o=>JsonSerializer.SerializeToElement(o,BusinessStore.Json)).ToArray(),receipt.Serial,receipt.Sequence,targetUid,receipt.TargetCreation,trace.HpAfter,trace.SeedAfter,trace.PhysicalAttack!.ExternalSeedAfter);
  Check(diagnosticLost==0&&diagnosticErrors.Count==0,"complete source-observation interval for exact HP tail proof "+display);
  Console.WriteLine("ACTUAL_SOURCE_HP_TAIL_PROOF "+Json(new{display,receipt.Serial,receipt.Sequence,receipt.TargetCreation,hpProof}));

  var witnesses=packets.Where(p=>p.Opcode==2961).Select(p=>p.Json<MobileTumoDemoState>()).Where(s=>s.RootImpact is not null).ToArray();
  Check(witnesses.Length==1&&witnesses[0].RootImpact!.DefinitionId==receipt.DefinitionId&&witnesses[0].RootImpact!.Damage==hurt.Damage&&witnesses[0].RootImpact!.HpAfter==hurt.FinalHp,"one witness bound to actual176 "+display);
  Console.WriteLine("ROOT_EVIDENCE "+Json(new{display,gs,receipt.Status,receipt.GasCost,receipt.GasBefore,receipt.GasAfter,receipt.ManaCost,receipt.MpBefore,receipt.MpAfter,trace.Outcome,trace.Damage,trace.HpBefore,trace.HpAfter,trace.SeedBefore,trace.SeedAfter,trace.PhysicalAttack,trace.RawFactor}));
 }
 if(!cancel)
 {
  var trace=receipt.RootImpact!.Trace;var external=trace.PhysicalAttack!;
  Check(trace.Outcome=="miss"?trace.DrawCount==1&&external.ExternalDrawCount==0&&external.ExternalSeedAfter==external.ExternalSeedBefore:trace.DrawCount==5&&external.ExternalDrawCount==2&&external.ExternalSeedAfter!=external.ExternalSeedBefore,"independent probability/external stream draw budgets "+display);
  if(receipt.Sequence==2)Check(trace.SeedBefore==prior2337ProbabilityAfter&&external.ExternalSeedBefore==prior2337ExternalAfter,"first110 begins exactly at real2337 two-stream endpoint");
  var rootState=host.Store.State.MobileBladeRootCombats![character];Check(rootState.ProbabilitySeed==trace.SeedAfter&&rootState.ExternalSeed==external.ExternalSeedAfter,"committed two RNG stream endpoints "+display);
 }
 Replay(request);return receipt;
}
StoredMobileTumoCast EstablishOtherRoot()
{
 const int display=11803;const uint weapon=1009;
 Equip(weapon);Refresh();Until(()=>client.CanCastBladeRootEndurance(Target(),display),"genuine2337 prefix ready");
 int begin=wire!.Observations.Count,n=Ledger().Casts.Count,mp,credits;uint probabilityBefore,externalBefore;
 lock(Gate()){FlushHeartbeat();mp=Resources().Mp;credits=sourceMpCredits.GetValueOrDefault(character);var r=host.Store.State.MobileBladeRootCombats![character];probabilityBefore=r.ProbabilitySeed;externalBefore=r.ExternalSeed??throw new InvalidOperationException("real2337_external_rng_owner_missing");}
 Check(client.TryCastBladeRootEndurance(Target(),display),"genuine2337 prefix actual187");
 Until(()=>Ledger().Casts.Count==n+1&&Ledger().Casts[^1].Status=="resolved"&&!client.BladeRootEndurancePending,"genuine2337 prefix terminal");
 var c=Ledger().Casts[^1];Until(()=>Since(begin).Any(x=>!x.Upload&&x.Packet.Opcode==197&&MobileWorldCodec.DecodeSpellStop(new(197,x.Packet.Payload)).SpellSerial==c.Serial),"genuine2337 prefix197");
 var packets=Since(begin).Where(x=>!x.Upload&&PlayerPacket(x.Packet)).Select(x=>x.Packet).ToArray();
 var hurt=MobileWorldCodec.DecodeUnitHurt(new(176,packets.Single(x=>x.Opcode==176).Payload));var trace=c.RootImpact?.Trace??throw new Exception("2337 prefix actual impact absent");
 int currentMp,currentCredits;lock(Gate()){FlushHeartbeat();currentMp=Resources().Mp;currentCredits=sourceMpCredits.GetValueOrDefault(character);}
 Check(n==0&&c.SourceSkillId==2337&&c.DisplaySkillId==display&&c.DefinitionId==MobileGunsaoRootContract.DefinitionId&&c.ConfigurationDigest==MobileGunsaoRootContract.EnduranceSha256&&c.Requirement is{WeaponType:1009,CostKind:"mp",Amount:1}&&c.MpBefore==mp&&c.MpAfter==mp-1&&currentMp==mp-1+currentCredits-credits,"real2337 exactidentity1009 MP1 plus source idle credit");
 Check(c.GunsaoSnapshot is{} snap&&snap.Attributes.WorldPolicy==MobileBladeRootEnduranceContract.RuntimeMode&&snap.Attributes.WorldHash==MobileBladeRootCombatPolicy.EnduranceHash&&snap.Attributes.Character==character&&trace.PhysicalAttack?.Snapshot==snap.Stick&&c.PhysicalAttack is null&&c.LiuheSnapshot is null&&c.BawangSnapshot is null&&c.MingjingSnapshot is null&&c.AggregatedQiRecovery is null,"real2337 own accepted witness and no foreign snapshots");
 Check(packets.Where(x=>x.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(x=>x.Opcode).SequenceEqual(new ushort[]{188,193,194,195,176,197})&&hurt.Attacker==client.HeroGuid&&hurt.Target==Target().Guid&&hurt.SpellId==display&&hurt.Damage==trace.Damage&&hurt.FinalHp==trace.HpAfter&&trace.HpBefore-trace.HpAfter==trace.Damage,"real2337 exact public176 commit timepoint not cross-tick HP assumption");
 var rng=host.Store.State.MobileBladeRootCombats![character];
 Check(trace.SeedBefore==probabilityBefore&&trace.SeedAfter==rng.ProbabilitySeed&&trace.PhysicalAttack is{ExternalDrawCount:0} e&&e.ExternalSeedBefore==externalBefore&&e.ExternalSeedAfter==externalBefore&&rng.ExternalSeed==externalBefore,"real2337 probability prefix endpoint and zero external draws");
 var owner=Ledger();Check(owner.GunsaoPolicyId==MobileGunsaoRootContract.PolicyId&&owner.GunsaoPolicySha256==MobileGunsaoRootContract.Sha256&&owner.GunsaoPolicyFirstSequence==c.Sequence,"genuine2337 complete firstmarker");
 prior2337Receipt=Json(c);prior2337Marker=Json(new{owner.GunsaoPolicyId,owner.GunsaoPolicySha256,owner.GunsaoPolicyFirstSequence});prior2337ProbabilityAfter=trace.SeedAfter;prior2337ExternalAfter=trace.PhysicalAttack!.ExternalSeedAfter;
 CheckPrior2337("before first110");Replay(Since(begin).Single(x=>x.Upload&&x.Packet.Opcode==187).Packet);return c;
}
void RejectOldHandshake(int version)
{
 using var old=new GameConnection();Check(old.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"legacy handshake TCP "+version);
 old.SendAsync(Op.AuthRegister,new AuthRequest{RequestId="catalog-"+version,Username="old"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N"),BladeRootEndurance=true,MultiCornerPath=true,PlayerRootCatalogVersion=version}).GetAwaiter().GetResult();
 AuthResult? result=null;long until=Environment.TickCount64+10000;while(result is null&&Environment.TickCount64<until){while(old.Incoming.TryDequeue(out var p))if(p.Opcode==Op.AuthResult)result=p.Json<AuthResult>();Thread.Sleep(2);}
 Check(result is{Success:false}&&result.Error==MobilePlayerRootExtensionContract.UpgradeError&&host.Store.State.Accounts.Count==0,"legacy catalog rejected before account creation "+version);
}
void RetireEnemyEngagement()
{
 // Ordinary leave/select retires the live enemy encounter, not the durable
 // role ledger. This keeps the skill fixture independent of medicine CAS.
 string gasBefore=Json(new{Ledger().Gas,Ledger().GasRevision,Ledger().Casts,Ledger().PlayerSkillExtensionPolicyId,Ledger().PlayerSkillExtensionSha256});
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"ordinary leave retires enemy engagement without healing");Enter(true);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} t&&client.IsBladeRootEnduranceTarget(t),"same authoritative target known in next selection");
 Check(Json(new{Ledger().Gas,Ledger().GasRevision,Ledger().Casts,Ledger().PlayerSkillExtensionPolicyId,Ledger().PlayerSkillExtensionSha256})==gasBefore,"same role gas, accepted casts and activation unchanged by ordinary reselection");
}
void NewCharacter()
{
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="新技"+Guid.NewGuid().ToString("N")[..6],AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"ordinary fresh character creation");character=created.CharacterId;wire!.SetTrackedHero(character);
 Check(Ledger().PlayerSkillExtensionPolicyId is null&&Ledger().PlayerSkillExtensionSha256 is null&&Ledger().PlayerSkillBatch2PolicyId is null&&Ledger().PlayerWeaponSkillPolicyId is null&&Ledger().Gas==10&&ResourcesForStored().Mp==100,"fresh grants unchanged and no extension activation");
 Enter(true);Check(client.BladeRootEnduranceState!.ActionCatalogVersion==44&&client.BladeRootEnduranceState.Definitions!.Length==26&&client.BladeRootEnduranceState.Definitions!.Take(13).Select(d=>d.DefinitionId).SequenceEqual(BladeRootEnduranceDefinitions.Catalog18All.Select(d=>d.DefinitionId)),"wire catalog retains frozen13 prefix");
 Check(client.BladeRootEnduranceState!.Definitions!.SequenceEqual(BladeRootEnduranceDefinitions.All)&&client.BladeRootEnduranceState.Definitions!.Take(25).SequenceEqual(BladeRootEnduranceDefinitions.Catalog43All)&&client.BladeRootEnduranceState.Definitions!.Take(25).SequenceEqual(prior43)&&client.BladeRootEnduranceState.Definitions![24].SourceSkillId==2367&&client.BladeRootEnduranceState.Definitions![25]==MobileLiuheRootContract.Definition(true),"actual44_wire_exact_prior43_25_full_records_then_only110");
 Equip(1001);WalkTo(74.416f,78.4823f);Refresh();
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(24849,10)) is not null,"actual ordinary supplier known");
 Check(client.TryOpenRootWeaponSupply(24849),"real NPC24849 stopped2m menu");Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value?.CanGrant==true,"actual ordinary supply menu");
 Check(Ledger().PlayerWeaponSkillPolicyId is null&&client.EquipmentState!.Items.Count==3,"state/open no inventory or skill marker");
 Check(client.TryGrantRootWeapons(),"explicit ordinary pair grant");Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value?.HasExtension==true,"durable pair receipt");
 Until(()=>!client.BladeRootEndurancePending,"fresh postgrant original qualification");
 Check(client.EquipmentState!.Items.Count==5&&host.Store.State.MobileTumoWeapons![character].RootWeaponExtension is not null&&Ledger().PlayerWeaponSkillPolicyId is null,"actual inventory5 independent from skill activation");
 Equip(1009);Equip(1006);Equip(1001);var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} t&&client.IsBladeRootEnduranceTarget(t),"same known target");var npc=host.CaptureOrdinaryCreature(8,targetUid);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 StoredMobileMetricResources ResourcesForStored()=>host.Store.State.MobileMetricRecords[character].Resources;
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
 MobileTumoDemoState Swap(string digest)=>captured with{Definitions=captured.Definitions!.Select(d=>d.SourceSkillId==110?d with{ConfigurationDigest=digest}:d).ToArray()};
 Check(Live(captured),"receiver actual captured2961 live control accepted");
 Check(!Live(Swap(MobileLiuheRootContract.Sha256))&&!Live(Swap(new string('A',64))),"receiver live rejects other known world and forged64hex");
 string request=client.SendControl(Op.CharacterLeave,new EmptyRequest());
 Check(client.Phase==MobileBootstrapPhase.Leaving&&prefix.GetValue(client) is not null,"actual CharacterLeave creates production retired prefix before Pump");
 bool Drain(MobileTumoDemoState state)=>(bool)retired.Invoke(client,[new Jianxia2.Shared.Packet(MobileTumoDemoOp.State,WireJson.Encode(state))])!;
 object held=prefix.GetValue(client)!;
 var legal=captured with{RequestId=""};
 Check(Drain(legal)&&ReferenceEquals(held,prefix.GetValue(client)),"retired receiver same-world real2961 control leaves prefix unchanged");
 Check(!Drain(Swap(MobileLiuheRootContract.Sha256) with{RequestId=""})&&ReferenceEquals(held,prefix.GetValue(client)),"retired receiver known foreign-world digest rejected unchanged");
 Check(!Drain(Swap(new string('A',64)) with{RequestId=""})&&ReferenceEquals(held,prefix.GetValue(client)),"retired receiver arbitrary64hex rejected unchanged");
 ActionResult? reply=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var v))if(v.RequestId==request)reply=(ActionResult)v.Value;return reply is not null;},"real leave reply after receiver negatives");
 Check(reply!.Success,"actual leave completes after isolated receiver negatives");
}


try
{
 Check(BladeRootEnduranceDefinitions.Catalog18All.Count==13&&BladeRootCombatDefinitions.Catalog18All.Count==13,"frozen old13 definition counts");
 Check(MobileBladeRootCombatPolicy.EnduranceHash=="00ce7a640820db434bd09332f1230f08bb7cf5e86a09aa69cfe3daab1ee52105"&&Json(BladeRootEnduranceDefinitions.All.Take(13).ToArray())==Json(BladeRootEnduranceDefinitions.Catalog18All),"independently frozen historical world50 hash and all13 exact runtime definitions unchanged");
 Console.WriteLine("LEGACY_HASHES "+Json(new{MobileBladeRootCombatPolicy.Hash,MobileBladeRootCombatPolicy.FieldHash,MobileBladeRootCombatPolicy.EnduranceHash,definitions=BladeRootEnduranceDefinitions.Catalog18All}));
 host.StartAsync().GetAwaiter().GetResult();foreach(int version in new[]{0,18,19,20,21,22,23,24,25,26,27,28,31,32,33,34,35,36,37,38,39,40,41,42,43})RejectOldHandshake(version);
 wire=new(host.Port,targetUid);diagnosticWireCursor=0;if(character!=0)wire.SetTrackedHero(character);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"actual loopback TCP via transparent observer");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.PlayerRootCatalogVersion==44&&MobileChanyuanLearningContract.Capability(auth.ChanyuanPolicyId,auth.ChanyuanVersion,auth.ChanyuanSha256)&&auth.ChanyuanSha256=="b40938079f50dacdd98531d1e212f5abce8d941c1fb2e44acdfd552678143eb2","actual44_auth_exact_independent45_cap_without_learning");NewCharacter();
 var prefix=EstablishOtherRoot();RetireEnemyEngagement();
 Equip(1001);RejectWire(11798,MobileLuohanRootContract.WeaponRequiredError);
 Equip(1006);RejectWire(11798,MobileLuohanRootContract.WeaponRequiredError);
 Check(Ledger().LiuhePolicyId is null,"wrong blade or spear cannot activate110 marker");
 var hit=Cast(11798,110,1005,5,false);const int actualNormalCasts=1;
 Check(hit.RootImpact!.Trace.Outcome is "hit" or "miss","single natural110 outcome retained without positive-seeking retries");
 Console.WriteLine("SINGLE_NORMAL110_OUTCOME "+Json(new{hit.RootImpact.Trace.Outcome,hit.RootImpact.Trace.Damage,hit.RootImpact.Trace.HpBefore,hit.RootImpact.Trace.HpAfter,hit.RootImpact.Trace.DrawCount,externalDrawCount=hit.RootImpact.Trace.PhysicalAttack!.ExternalDrawCount,positiveCovered=hit.RootImpact.Trace.Damage>0,actualNormalCasts,forcedRngOrHp=false}));
 Check(hit.LiuheSnapshot is{Attributes:{Strength:10,RootBone:10,Dexterity:10,Energy:10,Observe:10}}&&(hit.RootImpact!.Trace.Outcome=="miss"?hit.RootImpact.Trace.RawFactor is null:hit.RootImpact.Trace.PhysicalAttack!.SampledAttack is int sampled&&hit.RootImpact.Trace.RawFactor==sampled*200/100),"actual committed X200 from independently sampled glove normal attack, not constant damage");
 RetireEnemyEngagement();Cast(11798,110,1005,5,false,true);
 Check(Ledger().Casts.Count==actualNormalCasts+2&&Ledger().Gas==10&&Ledger().Casts.Where(c=>c.SourceSkillId==110).All(c=>c.MpBefore-c.MpAfter==5)&&Ledger().Casts[0].MpBefore-Ledger().Casts[0].MpAfter==1,"actual normal primaries and one cancelled110 cost5MP each no Gas or source children");
 Equip(1001);Refresh();
 Check(client.EquipmentState!.Items.Count==5&&client.BladeRootEnduranceState!.Weapon!.Type==1001,"old blade still equip and qualify with exact five inventory");
 VerifyActualLiveAndRetiredWorldGate();
 CaptureWire("pre-cold");string exact;ValueTask stopping;
 lock(Gate()){exact=Json(host.Store.State);client.Disconnect();stopping=host.DisposeAsync();}
 File.WriteAllText(Path.Combine(output,"cold-before-stop.private.json"),exact);stopping.AsTask().GetAwaiter().GetResult();
 string stopped;lock(Gate())stopped=Json(host.Store.State);File.WriteAllText(Path.Combine(output,"cold-after-stop.private.json"),stopped);
 File.Copy(Path.Combine(activeSave,"business-world.json"),Path.Combine(output,"cold-durable-stop.private.json"));
 var durable=JsonSerializer.Deserialize<OnlineState>(File.ReadAllText(Path.Combine(output,"cold-durable-stop.private.json")),BusinessStore.Json)!;
 wire.Dispose();wire=null;host=NewHost();AttachHeartbeat();string reloaded;lock(Gate())reloaded=Json(host.Store.State);File.WriteAllText(Path.Combine(output,"cold-after-load.private.json"),reloaded);
 Check(stopped==Json(durable)&&reloaded==stopped,"fully_stopped_memory_durable_reloaded_all_fields_equal");
 Check(reloaded==exact,"cold restart whole state, extension activation, resources, RNG and receipts unchanged");CheckPrior2337("normal cold");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port,targetUid);diagnosticWireCursor=0;if(character!=0)wire.SetTrackedHero(character);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"cold actual TCP");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"cold ordinary login");Enter(true);Refresh();
 Check(!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 176 or 188 or 193 or 194 or 195 or 197),"cold does not replay accepted or cancelled stages");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"cold leave");CaptureWire("cold");client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;
 var pending=pendingCopy??throw new Exception("actual pending copy absent");activeSave=pending.Path;host=NewHost();AttachHeartbeat();host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port,targetUid);diagnosticWireCursor=0;if(character!=0)wire.SetTrackedHero(character);
 Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"actual pending cold TCP");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"actual pending cold login");Enter(true);Refresh();
 Until(()=>Ledger().Casts.Single(c=>c.Sequence==pending.Sequence).Status=="cancelled","actual pending cold explicitly terminates");var canceled=Ledger().Casts.Single(c=>c.Sequence==pending.Sequence);
 Check(canceled.Reason=="interrupted_scope_or_cold_load"&&canceled.RootImpact is null&&canceled.FollowupImpact is null&&canceled.MpBefore-canceled.MpAfter==5,"cold pending no resumed primary and original MP5 retained");
 Check(Resources().Mp==pending.Mp&&Ledger().Gas==pending.Gas&&Json(host.Store.State.MobileBladeRootCombats![character])==pending.Rng,"cold pending no refund or RNG advance");CheckPrior2337("actual188 pending cold");
 long pendingUntil=Environment.TickCount64+1300;Until(()=>Environment.TickCount64>=pendingUntil,"cold pending beyond stop1000");
 Check(!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 176 or 188 or 193 or 194 or 195 or 197)&&client.EquipmentState!.Items.Count==5,"cold pending zero stage replay and exact five inventory");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"pending cold leave");CaptureWire("pending-cold");client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;
 for(int i=3;i<args.Length;i++)
 {
  string old=Path.GetFullPath(args[i]);string file=Path.Combine(old,"business-world.json"),marker=Path.Combine(old,"mobile-bootstrap-save.json");var a=File.ReadAllBytes(file);var b=File.ReadAllBytes(marker);var before=JsonSerializer.Deserialize<OnlineState>(a,BusinessStore.Json)!;
  Check(before.MobileTumoWorld!.Sha256==MobileBladeRootCombatPolicy.EnduranceHash&&before.MobileTumoCasts!.Values.All(l=>l.LiuhePolicyId is null&&l.Casts.All(c=>c.LiuheSnapshot is null))&&before.Characters.Count>0,"actual old36 fixture has no new110 activation "+i);
  using var hold=new HostDisposer(new BusinessServer(new(business,old,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options)));
  Check(Json(hold.Host.Store.State)==Json(before),"historical cold entire semantic state unchanged "+i);hold.Host.DisposeAsync().AsTask().GetAwaiter().GetResult();
  Check(a.SequenceEqual(File.ReadAllBytes(file))&&b.SequenceEqual(File.ReadAllBytes(marker)),"historical save and marker byte-for-byte unchanged "+i);
 }
 FlushDiagnostic();
 File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,checks,normal110Outcome=hit.RootImpact!.Trace.Outcome,normal110Damage=hit.RootImpact.Trace.Damage,normal110PositiveCovered=hit.RootImpact.Trace.Damage>0,normal110DrawCount=hit.RootImpact.Trace.DrawCount,normal110ExternalDrawCount=hit.RootImpact.Trace.PhysicalAttack!.ExternalDrawCount,normal110Attempts=actualNormalCasts,sourceSkills=new[]{2337,110},displaySkills=new[]{11803,11798},catalog=44,prior2337Real=true,learned45AndV5="unchanged null controls only, no positive coexistence claim",primaryOnly=true,secondaryDispatched=false,pendingColdFromActualAccepted188=true,transport="actual BusinessServer loopback TCP and production client; transparent packet observation",testSubstitutes="none for production state, clock, resource, arithmetic or transport; reflection used to inspect live owner/speed and advance client issued-serial bookkeeping for negative requests bypassing local preflight; Host and incoming frames are never substituted",damageOracle="exact committed trace and actual176; actual publication HP followed by complete same-creation stationary source-frame proof, never a tolerance or independent settlement formula",sourceHpTailProof="copied verified v4 helper; new private44 actual source observations separately validated; copied original37 pure sample remains a separate component input; full raw observations retained locally",hpTailDomain="alive stationary same creation, at most180 source frames; unknown source writes or nonzero maintenance reject",actualSourceIdleMpSteps=sourceMpSteps,originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true}));
 Console.WriteLine($"FINALPASS LIUHE_TCP {checks} real TCP candidate44 real2337 prefix and selected110 primary");
}
catch(Exception ex)
{
 FlushDiagnostic();Directory.CreateDirectory(output);CaptureWire("failure");File.WriteAllText(Path.Combine(output,"failure.txt"),ex.ToString());
 Console.WriteLine("FAILURE_STATE "+Json(new{phase=client.Phase.ToString(),client.Failure,client.BladeRootEnduranceError,state=client.BladeRootEnduranceState,medicine=client.RootMedicine,casts=character==0?null:Ledger()}));throw;
}
finally{AppDomain.CurrentDomain.FirstChanceException-=observedError;client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{wire?.Dispose();}}
internal sealed class HostDisposer(BusinessServer host):IDisposable {public BusinessServer Host=>host;public void Dispose()=>host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
