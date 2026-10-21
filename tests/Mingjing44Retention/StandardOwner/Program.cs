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
if(args.Length==2&&args[0]=="--endpoint-fixture"){NpcPrimaryPublicationFixture.Run(args[1]);return;}
if(args.Length!=3)throw new ArgumentException("source-root original-maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0,alive2367Proofs=0,dead2367Proofs=0;uint character=0,targetUid=28732;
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
string activeSave=save; (string Path,long Sequence,int Mp,int Gas,string Rng)? pendingCopy=null;
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer NewHost()
{var value=new BusinessServer(new(business,activeSave,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));value.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);return value;}
var host=NewHost();BladeRootWireProbe? wire=null;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootCombat:true);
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
  // No account/token values are copied. The global opcode hook is accepted
  // only when the actual interval has one selected business peer and scope.
  var peers=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_peers",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
  const BindingFlags peerFields=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
  var selectedPeers=peers.Values.Cast<object>().Where(p=>p.GetType().GetField("Character",peerFields)!.GetValue(p) is uint c&&c==character).ToArray();
  var selectedPeer=selectedPeers.Length==1?selectedPeers[0]:null;
  object? PeerField(string name)=>selectedPeer?.GetType().GetField(name,peerFields)!.GetValue(selectedPeer);
  var peerWorld=PeerField("MobileWorld");var clientScope=client.OrdinaryScope;
  var connectionDomain=new{peerCount=peers.Count,selectedOwnerCount=selectedPeers.Length,character,peerId=(long?)PeerField("Id"),selectionEpoch=(long?)PeerField("WholeSelectionEpoch"),worldRef=peerWorld is null?(int?)null:RefId(peerWorld),clientScopeEpoch=client.ScopeEpoch,clientScopeRef=clientScope is null?(int?)null:RefId(clientScope)};
  var heartbeat=runtime.LastResult;
  object? source=heartbeat is null?null:new{disposition=heartbeat.Disposition.ToString(),heartbeat.BoundaryPc,heartbeat.Reason,hp=heartbeat.Snapshot.Root.Attributes[2],maxHp=heartbeat.Snapshot.Root.Attributes[1],heartbeat.Snapshot.RootRevision,flags138=heartbeat.Snapshot.Root.Flags138.Value,flags1448=heartbeat.Snapshot.Root.Flags1448.Value,
   prefixTrace=heartbeat.Prefix?.PrefixTrace.Take(256).Select(e=>new{e.PC,e.Operation,e.Offset,e.Bits}).ToArray(),prefixTruncated=(heartbeat.Prefix?.PrefixTrace.Count??0)>256,
   tail=heartbeat.TailTrace.Take(128).Select(e=>new{e.PC,e.Operation,e.Offset,e.Value}).ToArray(),tailTruncated=heartbeat.TailTrace.Count>128,
   idle=heartbeat.Idle is{} idle?new{idle.CanApply,idle.Regenerated,expectedHp=idle.Expected.Attributes[2],expectedMaxHp=idle.Expected.Attributes[1],attributeEffects=idle.Effects.OfType<IdleAttributeWrite>().Take(128).Select(e=>new{e.PC,slot=e.Slot.ToString(),mode=e.Mode.ToString(),e.Argument,e.Before,e.After}).ToArray(),counterEffects=idle.Effects.OfType<IdleCounterWrite>().Take(128).Select(e=>new{e.PC,e.Before,e.After}).ToArray(),effectsTruncated=idle.Effects.Count>128}:null,
   maintenance=heartbeat.Maintenance is{} maintenance?new{maintenance.Revision,maintenance.Frame,effects=maintenance.Effects.Take(128).Select(e=>new{e.PC,target=e.Target.ToString(),e.Index,e.Before,e.After,e.Operand,e.Mode}).ToArray(),trace=maintenance.Trace.Take(128).Select(e=>new{e.PC,e.Operation,e.Index,e.Value}).ToArray(),finalHp=maintenance.FinalAttributes.GetValueOrDefault(2),finalMaxHp=maintenance.FinalAttributes.GetValueOrDefault(1),effectsTruncated=maintenance.Effects.Count>128,traceTruncated=maintenance.Trace.Count>128}:null};
  var prefixes=ledger?.Casts.Select(c=>new{c.Sequence,c.Serial,c.SourceSkillId,c.Status,c.MpBefore,c.MpAfter,c.TargetUid,c.TargetCreation,c.DefinitionId,c.ConfigurationDigest,root=c.RootImpact is{} imp?new{imp.ResolvedMs,imp.Frame,imp.TargetRevision,imp.Trace.Damage,imp.Trace.HpBefore,imp.Trace.HpAfter,imp.Trace.SeedBefore,imp.Trace.SeedAfter,imp.Trace.DrawCount}:null}).ToArray();
  var rng=host.Store.State.MobileBladeRootCombats?.GetValueOrDefault(character);
  diagnosticRows.Add(new{phase,connectionDomain,ticks=Stopwatch.GetTimestamp(),clockFrequency=Stopwatch.Frequency,targetUid,generation,canonical=new{canonical.Guid,creationRef=RefId(canonical.CreationIdentity),canonical.Revision,canonical.Live,canonical.IsDead,canonical.ResourceState.Hp,canonical.ResourceState.MaxHp,canonical.Position},held=new{held.Guid,creationRef=RefId(held.CreationIdentity),sameAsCanonical=ReferenceEquals(held.CreationIdentity,canonical.CreationIdentity),held.Revision,held.Live,held.IsDead,held.ResourceState.Hp,held.ResourceState.MaxHp},heldCasts,owner=clientState,runtime=new{rootRef=RefId(runtime.RootLifetime),runtime.LastFrame,runtime.Completed,runtime.Counter18B0,runtime.Idle18C4,runtime.Action,runtime.Duration,runtime.DeathNotifications,runtime.IsDead},sourceHeartbeat=source,probabilityAndExternal=rng is null?null:new{rng.InitialProbabilitySeed,rng.ProbabilitySeed,rng.DrawCount,rng.InitialExternalSeed,rng.ExternalSeed,rng.ExternalDrawCount},prefixes});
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
 File.WriteAllText(Path.Combine(output,"health-observation-boundary.json"),Json(new{lost,rows=rows.Length,errors,limit=8192,source="read-only existing lifecycle/player-heartbeat and outbound seams; no direct primary-commit hook; wire and after-publication points are labeled separately",prefixScope="selected immutable scalar snapshot only; complete historical-prefix equality remains checked by unchanged original fixture",prior193SuccessfulRawRowsUnavailable=true}));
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
 File.WriteAllLines(Path.Combine(output,label+"-wire.jsonl"),wire.Observations.Where(p=>p.Packet.Opcode is 82 or 83 or 85 or 171 or 172 or 102 or 2700 or 2701 or 2702 or 2703 or 187 or 188 or 193 or 194 or 195 or 176 or 197 or 47 or 49 or 98 or 100 or 2961 or 417 or 2967 or 2968 or 2969)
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
 var before=Json(Ledger());var rng=Json(host.Store.State.MobileBladeRootCombats![character]);int mp=Resources().Mp;int begin=wire!.Observations.Count;
 Send(request);Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==2961),"captured187 replay reply");
 Check(Json(Ledger())==before&&Json(host.Store.State.MobileBladeRootCombats![character])==rng&&Resources().Mp==mp&&!Since(begin).Any(p=>!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197),"real captured replay no extra debit, RNG or public stages");
}
StoredMobileTumoCast Cast(int display,int gs,uint weapon,int cost,bool gas,bool cancel=false)
{
 Equip(weapon);Refresh();Until(()=>client.CanCastBladeRootCombat(Target(),display),"ready current root "+display,15);
 int ordinal=Ledger().Casts.Count,begin=wire!.Observations.Count,mp,creditBefore;lock(Gate()){mp=Resources().Mp;creditBefore=sourceMpCredits.GetValueOrDefault(character);}int gasBefore=Ledger().Gas!.Value;ulong cancelToken=Actual().Queue.LastToken+1;
 CaptureDiagnostic("before_actual187_"+display,true);Check(client.TryCastBladeRootCombat(Target(),display),"actual187 "+display);
 if(cancel)
 {
  Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Packet.Payload)).Error==0)&&Ledger().Casts.Count==ordinal+1&&Ledger().Casts[^1].Status=="pending","accepted weapon and durable pending before actual47");
  lock(Gate())
  {
   var held=Ledger().Casts[^1];Check(held.Status=="pending"&&held.RootImpact is null,"actual accepted188 durable pending captured before primary");
   string path=Path.Combine(output,"pending2367");Directory.CreateDirectory(path);foreach(var file in Directory.GetFiles(activeSave,"*.json"))File.Copy(file,Path.Combine(path,Path.GetFileName(file)));
   pendingCopy=(path,held.Sequence,Resources().Mp,Ledger().Gas!.Value,Json(host.Store.State.MobileBladeRootCombats![character]));
  }
  var pos=client.RepeatedPath!.Motion.Position;
  Check(client.RequestRepeatedPath(new(pos.X+.35f,0,pos.Z)),"actual47 cancellation "+display);
 }
 Until(()=>Ledger().Casts.Count==ordinal+1&&Ledger().Casts[^1].Status!="pending"&&!client.BladeRootCombatPending,"current root terminal "+display,15);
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
 Check(receipt.SourceSkillId==2367&&receipt.ConfigurationDigest is{Length:64}&&Ledger().MingjingPolicyId==MobileMingjingRootContract.PolicyId&&Ledger().MingjingPolicySha256==MobileMingjingRootContract.Sha256&&Ledger().MingjingPolicyFirstSequence==Ledger().Casts.First(c=>c.SourceSkillId==2367).Sequence&&Ledger().PlayerWeaponSkillPolicyId is null&&Ledger().PlayerSkillExtensionPolicyId is null&&Ledger().PlayerSkillBatch2PolicyId is null,"exact2367 activation without prior19/20/21 markers "+display);
 var stop=MobileWorldCodec.DecodeSpellStop(new(197,packets.Single(p=>p.Opcode==197).Payload));
 Check(stop.SpellSerial==receipt.Serial&&stop.InstanceId==response.InstanceId&&stop.IsCanceled==cancel,"real197 exact root terminal "+display);
 if(cancel)
 {
  Check(receipt.Status=="cancelled"&&receipt.FollowupImpact is null&&MobileBladeRootCombatPolicy.Impacts(receipt).Count()==(receipt.RootImpact is null?0:1),"movement cancellation terminal without invented followup "+display);
  var ordered=observed.Where(p=>p.Upload&&p.Packet.Opcode==47||!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 195 or 176 or 197).OrderBy(p=>p.Timestamp).ToArray();
  int stageCount=ordered.Count(p=>!p.Upload&&p.Packet.Opcode==195),hurtCount=ordered.Count(p=>!p.Upload&&p.Packet.Opcode==176);
  Check(ordered.Count(p=>p.Upload&&p.Packet.Opcode==47)==1&&stageCount==hurtCount&&stageCount==(receipt.RootImpact is null?0:1),"cancellation trace has exactly receipt-backed primary count "+display);
  Check(gs==2367&&stageCount==0&&hurtCount==0,"nonzero-channel weapon cancellation before primary produces no195 or176");
  Console.WriteLine("CANCEL_TIMELINE "+Json(new{display,gs,receipt.Serial,timing=stageCount==0?"before_primary":"after_committed_primary",events=ordered.Select(p=>new{p.Upload,p.Packet.Opcode,p.Timestamp}).ToArray(),clockFrequency=Stopwatch.Frequency}));
  Until(()=>Actual().Queue.LastToken>cancelToken&&ActualIdle()&&client.RepeatedPath is{ActiveOperation:null,CanClick:true,Motion.Moving:false}&&client.MovementWritesCompleted,"cancelled47 plus actual49 stop token and full movement completion");
  long observeUntil=Environment.TickCount64+1400;Until(()=>Environment.TickCount64>=observeUntil,"post197 cancellation observation beyond2367 stop1334");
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
  Check(receipt.PhysicalAttack is null&&receipt.MagicAttack is null&&trace.MagicAttack?.Snapshot==receipt.MingjingSnapshot?.Staff&&trace.MagicAttack?.Snapshot.SourceInstanceId==3&&trace.MagicAttack?.Snapshot.Detail==8,"actual nullable producer snapshot with real source staff3 detail8 "+display);
  Check(trace.SourceSkillId==gs&&trace.DisplaySkillId==display&&trace.HpBefore-trace.HpAfter==trace.Damage&&trace.Damage>=0&&trace.HpAfter>=0&&trace.HpAfter<=144,"independent committed trace HP conservation "+display);
  bool standardImplicitTarget=MobileBladeRootCombatPolicy.SingleWorldEnabled(host.Store.State);
  var actualWorld=host.Store.State.MobileTumoWorld!;var acceptedWorld=receipt.MingjingSnapshot!.Attributes;
  Check(host.Store.State.MobileTumoWorld is{Version:48,Policy:MobileBladeRootCombatContract.RuntimeMode}&&actualWorld.Sha256==MobileBladeRootCombatPolicy.Hash&&MobileBladeRootCombatPolicy.SingleWorldEnabled(host.Store.State)&&standardImplicitTarget==true,"exact mode48 and world hash before nullable target proof");
  Check(MobileBladeRootCombatPolicy.TargetUidFor(host.Store.State,receipt)==targetUid&&acceptedWorld.WorldPolicy==actualWorld.Policy&&acceptedWorld.WorldHash==actualWorld.Sha256&&
   (standardImplicitTarget?receipt.TargetUid is null&&targetUid==28732:receipt.TargetUid==targetUid),"exact original world-specific nullable target identity, no zero fallback");
  if(trace.HpAfter>0)
  {
  object[] hpObservations;
  lock(Gate())
  {
   CaptureDiagnostic("at_original_strict_HP_assert",true);hpObservations=diagnosticRows.ToArray();
  }
  // JSON conversion is outside the Host gate. The timepoint proof rejects every
  // unexplained HP delta, creation change, frame gap, or missing source writer.
  var hpEvidence=hpObservations.Select(o=>JsonSerializer.SerializeToElement(o,BusinessStore.Json)).ToArray();
  var publication=NpcPrimaryPublicationBinding.BindLiveSingleOwner(hpEvidence,observed.Select(p=>new NpcPrimaryPublicationBinding.Wire(p.Upload,p.Timestamp,p.Packet.Opcode,p.Packet.Payload)).ToArray(),new(receipt.Serial,receipt.Sequence,character,targetUid,receipt.TargetCreation,checked((uint)display),trace.Damage,trace.HpAfter),diagnosticLost,diagnosticErrors.Count);
  Check(publication.FreshSingleOwnerScopeVerified,"actual full176 FIFO binding in exact unique owner scope "+display);
  Console.WriteLine("ACTUAL_PRIMARY_PUBLICATION_BINDING "+Json(publication));
  var hpProof=NpcSourceHpTailProof.Verify(hpEvidence,publication,receipt.Serial,receipt.Sequence,targetUid,receipt.TargetCreation,trace.HpAfter,trace.SeedAfter,trace.MagicAttack!.ExternalSeedAfter,standardImplicitTarget);
  Check(diagnosticLost==0&&diagnosticErrors.Count==0,"complete source-observation interval for exact HP tail proof "+display);
  alive2367Proofs++;
  Console.WriteLine("ACTUAL_SOURCE_HP_TAIL_PROOF "+Json(new{display,receipt.Serial,receipt.Sequence,receipt.TargetCreation,hpProof}));
  }
  else
  {
   // Separate original source death: publication0 then exact source HP1 with
   // dead flag retained. This is not regeneration or an alive-proof exception.
   object[] deathRows;lock(Gate()){CaptureDiagnostic("at_original_strict_dead_HP_assert",true);deathRows=diagnosticRows.ToArray();}
   var deathEvidence=deathRows.Select(o=>JsonSerializer.SerializeToElement(o,BusinessStore.Json)).ToArray();
   var deathWire=observed.Where(p=>!p.Upload&&p.Packet.Opcode==171).Select(p=>{var guid=new Jianxia2.MobileWorldProtocol.PacketReader(p.Packet.Payload).Guid();return new NpcSourceDeathTailProof.DeathWire(p.Timestamp,guid.Uid,guid.TypeId);}).ToArray();
   var publication=NpcPrimaryPublicationBinding.BindLiveSingleOwner(deathEvidence,observed.Select(p=>new NpcPrimaryPublicationBinding.Wire(p.Upload,p.Timestamp,p.Packet.Opcode,p.Packet.Payload)).ToArray(),new(receipt.Serial,receipt.Sequence,character,targetUid,receipt.TargetCreation,checked((uint)display),trace.Damage,trace.HpAfter),diagnosticLost,diagnosticErrors.Count);
   Check(publication.FreshSingleOwnerScopeVerified,"actual full176 FIFO binding in exact unique owner scope "+display);
   Console.WriteLine("ACTUAL_PRIMARY_PUBLICATION_BINDING "+Json(publication));
   var deadProof=NpcSourceDeathTailProof.Verify(deathEvidence,deathWire,publication,receipt.Serial,receipt.Sequence,targetUid,receipt.TargetCreation,trace.SeedAfter,trace.MagicAttack!.ExternalSeedAfter,standardImplicitTarget);
   int deadNegatives=NpcSourceDeathTailProof.VerifyNegativeCopies(deathEvidence,deathWire,publication,receipt.Serial,receipt.Sequence,targetUid,receipt.TargetCreation,trace.SeedAfter,trace.MagicAttack!.ExternalSeedAfter,standardImplicitTarget);
   Check(diagnosticLost==0&&diagnosticErrors.Count==0&&deadNegatives==5,"actual dead0-to-source1 proof plus five malformed-copy negatives");
   dead2367Proofs++;
   Console.WriteLine("ACTUAL_SOURCE_DEATH_TAIL_PROOF "+Json(new{display,receipt.Serial,receipt.Sequence,receipt.TargetCreation,deadProof,deadNegatives}));
  }

  var witnesses=packets.Where(p=>p.Opcode==2961).Select(p=>p.Json<MobileTumoDemoState>()).Where(s=>s.RootImpact is not null).ToArray();
  Check(witnesses.Length==1&&witnesses[0].RootImpact!.DefinitionId==receipt.DefinitionId&&witnesses[0].RootImpact!.Damage==hurt.Damage&&witnesses[0].RootImpact!.HpAfter==hurt.FinalHp,"one witness bound to actual176 "+display);
  Console.WriteLine("ROOT_EVIDENCE "+Json(new{display,gs,receipt.Status,receipt.GasCost,receipt.GasBefore,receipt.GasAfter,receipt.ManaCost,receipt.MpBefore,receipt.MpAfter,trace.Outcome,trace.Damage,trace.HpBefore,trace.HpAfter,trace.SeedBefore,trace.SeedAfter,trace.MagicAttack,trace.RawFactor}));
 }
 if(!cancel)
 {
  var trace=receipt.RootImpact!.Trace;var external=trace.MagicAttack!;
  Check(trace.Outcome=="miss"?trace.DrawCount==1&&external.ExternalDrawCount==0&&external.ExternalSeedAfter==external.ExternalSeedBefore:trace.DrawCount==3&&external.ExternalDrawCount==0&&external.ExternalSeedAfter==external.ExternalSeedBefore,"independent probability/external stream draw budgets "+display);
  var rootState=host.Store.State.MobileBladeRootCombats![character];Check(rootState.ProbabilitySeed==trace.SeedAfter&&rootState.ExternalSeed==external.ExternalSeedAfter,"committed two RNG stream endpoints "+display);
 }
 Replay(request);return receipt;
}
void RejectOldHandshake(int version)
{
 using var old=new GameConnection();Check(old.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"legacy handshake TCP "+version);
 old.SendAsync(Op.AuthRegister,new AuthRequest{RequestId="catalog-"+version,Username="old"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N"),BladeRootCombat=true,MultiCornerPath=true,PlayerRootCatalogVersion=version}).GetAwaiter().GetResult();
 AuthResult? result=null;long until=Environment.TickCount64+10000;while(result is null&&Environment.TickCount64<until){while(old.Incoming.TryDequeue(out var p))if(p.Opcode==Op.AuthResult)result=p.Json<AuthResult>();Thread.Sleep(2);}
 Check(result is{Success:false}&&result.Error==MobilePlayerRootExtensionContract.UpgradeError&&host.Store.State.Accounts.Count==0,"legacy catalog rejected before account creation "+version);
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
 MobileTumoDemoState Swap(string digest)=>captured with{Definitions=captured.Definitions!.Select(d=>d.SourceSkillId==2367?d with{ConfigurationDigest=digest}:d).ToArray()};
 Check(Live(captured),"receiver actual captured2961 live control accepted");
 Check(!Live(Swap(MobileMingjingRootContract.EnduranceSha256))&&!Live(Swap(new string('A',64))),"receiver live rejects other known world and forged64hex");
 string request=client.SendControl(Op.CharacterLeave,new EmptyRequest());
 Check(client.Phase==MobileBootstrapPhase.Leaving&&prefix.GetValue(client) is not null,"actual CharacterLeave creates production retired prefix before Pump");
 bool Drain(MobileTumoDemoState state)=>(bool)retired.Invoke(client,[new Jianxia2.Shared.Packet(MobileTumoDemoOp.State,WireJson.Encode(state))])!;
 object held=prefix.GetValue(client)!;
 var legal=captured with{RequestId=""};
 Check(Drain(legal)&&ReferenceEquals(held,prefix.GetValue(client)),"retired receiver same-world real2961 control leaves prefix unchanged");
 Check(!Drain(Swap(MobileMingjingRootContract.EnduranceSha256) with{RequestId=""})&&ReferenceEquals(held,prefix.GetValue(client)),"retired receiver known foreign-world digest rejected unchanged");
 Check(!Drain(Swap(new string('A',64)) with{RequestId=""})&&ReferenceEquals(held,prefix.GetValue(client)),"retired receiver arbitrary64hex rejected unchanged");
 ActionResult? reply=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var v))if(v.RequestId==request)reply=(ActionResult)v.Value;return reply is not null;},"real leave reply after receiver negatives");
 Check(reply!.Success,"actual leave completes after isolated receiver negatives");
}


// This short owner intentionally never activates 107, any Qi epoch, or 45.
// Their exact null state is a negative control, not positive coexistence proof.
void VerifyUntriggeredControls(string phase)
{
 bool noQi,noForeign,no107,no110,no45;
 lock(Gate())
 {
  var ledger=Ledger();
  noQi=host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character) is null&&host.Store.State.MobileAggregatedQiExtensions?.GetValueOrDefault(character) is null&&host.Store.State.MobileAggregatedQiRecovery?.GetValueOrDefault(character) is null;
  noForeign=ledger.Casts.All(c=>c.AggregatedQi is null&&c.AggregatedQiExtension is null&&c.AggregatedQiRecovery is null&&c.BawangSnapshot is null&&c.LiuheSnapshot is null&&c.MeihuaSnapshot is null&&c.JingangSnapshot is null&&c.JingangCleanup is null);
  no107=ledger.BawangPolicyId is null&&ledger.BawangPolicySha256 is null&&ledger.BawangPolicyFirstSequence is null&&ledger.BawangValuePolicyId is null&&ledger.BawangValuePolicySha256 is null&&ledger.BawangValuePolicyFirstSequence is null;
  no110=ledger.LiuhePolicyId is null&&ledger.LiuhePolicySha256 is null&&ledger.LiuhePolicyFirstSequence is null&&ledger.LiuheValuePolicyId is null&&ledger.LiuheValuePolicySha256 is null&&ledger.LiuheValuePolicyFirstSequence is null;
  no45=host.Store.State.MobileMetricRecords[character].Chanyuan is null;
 }
 Check(noQi,"no v3/v4/v5 Qi owner "+phase);
 Check(noForeign,"no foreign Qi/107/110/Meihua/Jingang witness "+phase);
 Check(no107,"all six107 marker fields remain null "+phase);
 Check(no110,"all six110 marker fields remain null "+phase);
 Check(no45,"45 not learned and no ticks "+phase);
 var view=client.BladeRootCombatState!.AggregatedQi;
 Check(MobileAggregatedQiRecoveryContract.IsViewValid(view)&&view==MobileAggregatedQiRecoveryContract.Inactive(),"current44 highest view exact inactive v5 not legacy v4 "+phase);
}

StoredMobileTumoCast CastActualGunsaoPrefix()
{
 VerifyUntriggeredControls("before2337");
 Check(Ledger().Casts.Count==0&&Ledger().MingjingPolicyId is null&&Ledger().MingjingPolicySha256 is null&&Ledger().MingjingPolicyFirstSequence is null,"fresh real2337 prefix before any2367");
 Equip(1009);Refresh();Until(()=>client.CanCastBladeRootCombat(Target(),11803),"actual2337 ready with real1009");
 int begin=wire!.Observations.Count,mp,credits,gas;
 lock(Gate()){mp=Resources().Mp;credits=sourceMpCredits.GetValueOrDefault(character);gas=Ledger().Gas!.Value;}
 Check(client.TryCastBladeRootCombat(Target(),11803),"actual2337 real187 prefix");
 Until(()=>Ledger().Casts.Count==1&&Ledger().Casts[^1].Status=="resolved"&&!client.BladeRootCombatPending,"actual2337 prefix resolved");
 var done=Ledger().Casts[^1];
 Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==197&&MobileWorldCodec.DecodeSpellStop(new(197,p.Packet.Payload)).SpellSerial==done.Serial),"actual2337 prefix terminal197");
 var packets=Since(begin).Where(p=>!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Packet).ToArray();
 Check(packets.Select(p=>p.Opcode).SequenceEqual(new ushort[]{188,193,194,195,176,197}),"actual2337 ordered188/193/194/195/176/197");
 var accepted=MobileWorldCodec.DecodeSpellCastResponse(new(188,packets.Single(p=>p.Opcode==188).Payload));
 var hurt=MobileWorldCodec.DecodeUnitHurt(new(176,packets.Single(p=>p.Opcode==176).Payload));
 var stop=MobileWorldCodec.DecodeSpellStop(new(197,packets.Single(p=>p.Opcode==197).Payload));
 Check(accepted.Error==0&&accepted.SpellSerial==done.Serial&&stop.SpellSerial==done.Serial&&stop.InstanceId==accepted.InstanceId&&!stop.IsCanceled,"actual2337 accepted and terminal identity");
 Check(done.SourceSkillId==2337&&done.DisplaySkillId==11803&&done.DefinitionId==MobileGunsaoRootContract.DefinitionId&&done.ConfigurationDigest==BladeRootCombatDefinitions.Find(11803)!.ConfigurationDigest&&done.GunsaoSnapshot is not null&&done.MingjingSnapshot is null,"actual2337 exact retained world definition and own witness");
 Check(done.RootImpact is{} impact&&hurt.Attacker==client.HeroGuid&&hurt.Target==Target().Guid&&hurt.SpellId==11803&&hurt.Damage==impact.Trace.Damage&&hurt.FinalHp==impact.Trace.HpAfter&&impact.Trace.HpBefore-impact.Trace.HpAfter==impact.Trace.Damage,"actual2337 positive-or-legal-miss176 equals committed receipt");
 bool exactDebit;lock(Gate())exactDebit=done.MpBefore==mp&&done.MpBefore-done.MpAfter==1&&Resources().Mp==mp-1+sourceMpCredits.GetValueOrDefault(character)-credits&&Ledger().Gas==gas;
 Check(exactDebit,"actual2337 MP1 and source idle credits separate Gas unchanged");
 Check(Ledger().GunsaoPolicyId==MobileGunsaoRootContract.PolicyId&&Ledger().GunsaoPolicySha256==MobileGunsaoRootContract.Sha256&&Ledger().GunsaoPolicyFirstSequence==done.Sequence&&Ledger().MingjingPolicyId is null,"actual2337 own first marker no premature2367 marker");
 VerifyUntriggeredControls("after2337");
 Console.WriteLine("ACTUAL_2337_PREFIX "+Json(new{done.Sequence,done.DefinitionId,done.ConfigurationDigest,done.MpBefore,done.MpAfter,done.GunsaoSnapshot,done.RootImpact}));
 WaitForNaturalRespawnIfDead(done,begin,"2337 prefix");
 return done;
}

void WaitForNaturalRespawnIfDead(StoredMobileTumoCast receipt,int wireBegin,string label)
{
 if(receipt.RootImpact is null)throw new InvalidDataException("natural_respawn_requires_actual_resolved_receipt");
 if(receipt.RootImpact.Trace.HpAfter!=0)
 {
  Console.WriteLine("DEATH_LIFECYCLE_NOT_EXERCISED "+Json(new{label,receipt.Serial,receipt.SourceSkillId,receipt.RootImpact.Trace.HpAfter}));return;
 }
 var oldServerCreation=host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity;
 var oldClientCreation=Target().CreationIdentity;int respawnWireStart=wire!.Observations.Count;
 Check(Since(wireBegin).Count(p=>!p.Upload&&p.Packet.Opcode==171&&new PacketReader(p.Packet.Payload).Guid()==ObjGuid.Create(targetUid,10))==1,"actual lethal receipt has exactly one target171 "+label);
 Check(host.CaptureOrdinaryCreature(8,targetUid).IsDead&&Target().Snapshot().Body.Unit.IsDead,"actual source dead target before original540 "+label);
 var wait=host.InspectMobileCombatRespawnWait(targetUid);
 Check(wait.DelayFrames==540&&wait.Runtime.IsDead,"original source540 dead wait not synthetic revival "+label);
 Until(()=>!host.CaptureOrdinaryCreature(8,targetUid).IsDead
  &&!ReferenceEquals(oldServerCreation,host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity)
  &&client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} replacement
  &&replacement.Alive&&!replacement.Snapshot().Body.Unit.IsDead
  &&!ReferenceEquals(oldClientCreation,replacement.CreationIdentity)
  &&client.IsBladeRootCombatTarget(replacement),"original540 and actual owner new82 alive creation "+label,40);
 Check(Since(respawnWireStart).Any(p=>!p.Upload&&p.Packet.Opcode==82&&new PacketReader(p.Packet.Payload).Guid()==ObjGuid.Create(targetUid,10))
  &&host.CaptureOrdinaryCreature(8,targetUid).ResourceState.Hp==144,"actual new82/source144 after original540 "+label);
 Console.WriteLine("ACTUAL_DEATH_LIFECYCLE "+Json(new{label,receipt.Serial,receipt.SourceSkillId,receipt.TargetCreation,originalDelayFrames=540,newCreationRef=RefId(host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity)}));
}

void RetireEnemyEngagement()
{
 // Ordinary leave/select retires the live enemy encounter, not the durable
 // role ledger. This keeps the skill fixture independent of medicine CAS.
 string gasBefore=Json(new{Ledger().Gas,Ledger().GasRevision,Ledger().Casts,Ledger().PlayerSkillExtensionPolicyId,Ledger().PlayerSkillExtensionSha256});
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"ordinary leave retires enemy engagement without healing");Enter(true);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} t&&client.IsBladeRootCombatTarget(t),"same authoritative target known in next selection");
 Check(Json(new{Ledger().Gas,Ledger().GasRevision,Ledger().Casts,Ledger().PlayerSkillExtensionPolicyId,Ledger().PlayerSkillExtensionSha256})==gasBefore,"same role gas, accepted casts and activation unchanged by ordinary reselection");
}
void NewCharacter()
{
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="新技"+Guid.NewGuid().ToString("N")[..6],AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"ordinary fresh character creation");character=created.CharacterId;wire!.SetTrackedHero(character);
 Check(Ledger().PlayerSkillExtensionPolicyId is null&&Ledger().PlayerSkillExtensionSha256 is null&&Ledger().PlayerSkillBatch2PolicyId is null&&Ledger().PlayerWeaponSkillPolicyId is null&&Ledger().Gas==10&&ResourcesForStored().Mp==100,"fresh grants unchanged and no extension activation");
 Enter(true);Check(client.BladeRootCombatState!.ActionCatalogVersion==44&&Json(client.BladeRootCombatState.Definitions!)==Json(exact44),"actual44 wire exact26 equals full25 actual43 prefix plus110");VerifyUntriggeredControls("fresh44");
 Check(MobileBladeRootCombatPolicy.SingleWorldEnabled(host.Store.State)&&!MobileBladeRootCombatPolicy.EnduranceWorldEnabled(host.Store.State),"actual mode48 world policy/hash not borrowed Endurance");
 Equip(1001);WalkTo(74.416f,78.4823f);Refresh();
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(24849,10)) is not null,"actual ordinary supplier known");
 Check(client.TryOpenRootWeaponSupply(24849),"real NPC24849 stopped2m menu");Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value?.CanGrant==true,"actual ordinary supply menu");
 Check(Ledger().PlayerWeaponSkillPolicyId is null&&client.EquipmentState!.Items.Count==3,"state/open no inventory or skill marker");
 Check(client.TryGrantRootWeapons(),"explicit ordinary pair grant");Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value?.HasExtension==true,"durable pair receipt");
 Until(()=>!client.BladeRootCombatPending,"fresh postgrant original qualification");
 Check(client.EquipmentState!.Items.Count==5&&host.Store.State.MobileTumoWeapons![character].RootWeaponExtension is not null&&Ledger().PlayerWeaponSkillPolicyId is null,"actual inventory5 independent from skill activation");
 Equip(1009);Equip(1006);Equip(1001);var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} t&&client.IsBladeRootCombatTarget(t),"same known target");var npc=host.CaptureOrdinaryCreature(8,targetUid);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 StoredMobileMetricResources ResourcesForStored()=>host.Store.State.MobileMetricRecords[character].Resources;
}
try
{
 Check(MobileBladeRootCombatContract.ActionCatalogVersion==44&&frozenCatalog40.Length==25&&Json(BladeRootCombatDefinitions.Catalog40All)==Json(frozenCatalog40),"frozen actual40 definitions remain exact historical prefix");
 Check(exact43.Length==25&&exact43.Zip(frozenCatalog40).Count(p=>Json(p.First)!=Json(p.Second))==4&&Json(BladeRootCombatDefinitions.Catalog43All)==Json(exact43)&&Json(exact43)==Json(frozen43Actual),"actual43 complete25 exact historical records retain four named v5 replacements");
 Check(exact44.Length==26&&Json(BladeRootCombatDefinitions.All)==Json(exact44)&&Json(exact44.Take(25).ToArray())==Json(frozen43Actual)&&exact44[^1].SourceSkillId==110&&exact44[^1].DefinitionId==MobileLiuheRootContract.DefinitionId,"candidate44 only append110 after exact actual43 full25 records");
 Check(exact43[^1].DefinitionId==MobileMingjingRootContract.DefinitionId&&exact43.Single(d=>d.SourceSkillId==107).DefinitionId==MobileBawangRootContract.DefinitionId&&exact43.Single(d=>d.SourceSkillId==2337).DefinitionId==MobileGunsaoRootContract.DefinitionId,"2367 tail and exact107/2337 identities retained without positive107 claim");
 Check(BladeRootCombatDefinitions.Catalog18All.Count==13&&BladeRootCombatDefinitions.Catalog18All.Count==13,"frozen old13 definition counts");
 Check(MobileBladeRootCombatPolicy.Hash=="33d1393d5471bcc119569c7bb9caac0552b71c921a3eba9a3e546c653edf61f9"&&Json(BladeRootCombatDefinitions.All.Take(13).ToArray())==Json(BladeRootCombatDefinitions.Catalog18All),"independently frozen historical world48 hash and all13 exact runtime definitions unchanged");
 Console.WriteLine("LEGACY_HASHES "+Json(new{MobileBladeRootCombatPolicy.Hash,MobileBladeRootCombatPolicy.FieldHash,MobileBladeRootCombatPolicy.EnduranceHash,definitions=BladeRootCombatDefinitions.Catalog18All}));
 host.StartAsync().GetAwaiter().GetResult();foreach(int version in new[]{0,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32,33,34,35,36,37,38,39,40,41,42,43})RejectOldHandshake(version);
 wire=new(host.Port,targetUid);diagnosticWireCursor=0;if(character!=0)wire.SetTrackedHero(character);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"actual loopback TCP via transparent observer");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.PlayerRootCatalogVersion==44,"ordinary authenticated candidate44 register");NewCharacter();
 Equip(1001);RejectWire(11049,MobileLuohanRootContract.WeaponRequiredError);
 Equip(1006);RejectWire(11049,MobileLuohanRootContract.WeaponRequiredError);
 Check(Ledger().MingjingPolicyId is null,"wrong blade or spear cannot activate2367 marker");
 var prior2337=CastActualGunsaoPrefix();string prefix2337=Json(prior2337);string marker2337=Json(new{Ledger().GunsaoPolicyId,Ledger().GunsaoPolicySha256,Ledger().GunsaoPolicyFirstSequence});
 int mingjingWireStart=wire!.Observations.Count;
 var hit=Cast(11049,2367,1010,10,false);
 Check(hit.MingjingSnapshot is{Attributes:{Strength:10,RootBone:10,Dexterity:10,Energy:10,Observe:10}}&&hit.RootImpact!.Trace.RawFactor==125,"actual committed explicit five10 source terms, not injected constant damage");
 WaitForNaturalRespawnIfDead(hit,mingjingWireStart,"2367 primary");
 RetireEnemyEngagement();Cast(11049,2367,1010,10,false,true);
 Check(Ledger().Casts.Count==3&&Ledger().Gas==10&&Ledger().Casts.Where(c=>c.SourceSkillId==2367).Count()==2&&Ledger().Casts.Where(c=>c.SourceSkillId==2367).All(c=>c.MpBefore-c.MpAfter==10),"one primary and one cancelled2367 cost10MP each no Gas or source children");
 var minimum=new{scope="candidate44 actual2337 prefix then2367 resolved/cancel before normal/pending cold",sourceSkill=2367,displaySkill=11049,sourceWeapon=1010,firstReceipt=new{hit.MpBefore,hit.MpAfter,hit.ManaCost,hit.Status,hit.RootImpact!.Trace.Outcome,hit.RootImpact.Trace.Damage},cancelledReceipt=new{Ledger().Casts[2].Status,Ledger().Casts[2].MpBefore,Ledger().Casts[2].MpAfter},channelMilliseconds=501,stopMilliseconds=1334,sourceIdleMpCredits=sourceMpCredits.GetValueOrDefault(character),audioBoundary="actual194 wire plus separate native original audio binding; not audible sound proof from TCP"};
 File.WriteAllText(Path.Combine(output,"minimum-chain-summary.json"),JsonSerializer.Serialize(minimum,new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine("MINGJING_MINIMUM_ACTUAL_CHAIN "+Json(minimum));
 Check(Json(Ledger().Casts[0])==prefix2337&&Json(new{Ledger().GunsaoPolicyId,Ledger().GunsaoPolicySha256,Ledger().GunsaoPolicyFirstSequence})==marker2337,"both2367 transactions preserve entire actual2337 receipt and three first marker fields");
 VerifyUntriggeredControls("after2367 resolved and47cancel");
 Equip(1001);Refresh();
 Check(client.EquipmentState!.Items.Count==5&&client.BladeRootCombatState!.Weapon!.Type==1001,"old blade still equip and qualify with exact five inventory");
 VerifyActualLiveAndRetiredWorldGate();
 var exact=Json(host.Store.State);CaptureWire("pre-cold");client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;host=NewHost();AttachHeartbeat();
 Check(Json(host.Store.State)==exact,"cold restart whole state, extension activation, resources, RNG and receipts unchanged");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port,targetUid);diagnosticWireCursor=0;if(character!=0)wire.SetTrackedHero(character);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"cold actual TCP");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"cold ordinary login");Enter(true);Refresh();
 Check(!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 176 or 188 or 193 or 194 or 195 or 197),"cold does not replay accepted or cancelled stages");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"cold leave");CaptureWire("cold");client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;
 var pending=pendingCopy??throw new Exception("actual pending copy absent");activeSave=pending.Path;host=NewHost();AttachHeartbeat();host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port,targetUid);diagnosticWireCursor=0;if(character!=0)wire.SetTrackedHero(character);
 Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"actual pending cold TCP");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"actual pending cold login");Enter(true);Refresh();
 Until(()=>Ledger().Casts.Single(c=>c.Sequence==pending.Sequence).Status=="cancelled","actual pending cold explicitly terminates");var canceled=Ledger().Casts.Single(c=>c.Sequence==pending.Sequence);
 Check(canceled.Reason=="interrupted_scope_or_cold_load"&&canceled.RootImpact is null&&canceled.FollowupImpact is null&&canceled.MpBefore-canceled.MpAfter==10,"cold pending no resumed primary and original MP10 retained");
 Check(Resources().Mp==pending.Mp&&Ledger().Gas==pending.Gas&&Json(host.Store.State.MobileBladeRootCombats![character])==pending.Rng,"cold pending no refund or RNG advance");
 long pendingUntil=Environment.TickCount64+1700;Until(()=>Environment.TickCount64>=pendingUntil,"cold pending beyond stop1334");
 Check(!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 176 or 188 or 193 or 194 or 195 or 197)&&client.EquipmentState!.Items.Count==5,"cold pending zero stage replay and exact five inventory");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"pending cold leave");CaptureWire("pending-cold");client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;
 FlushDiagnostic();
 File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,checks,catalog=44,runtimeMode=MobileBladeRootCombatContract.RuntimeMode,worldVersion=48,targetUid,implicitStoredTarget=true,sourceSkills=new[]{2337,2367},displaySkills=new[]{11803,11049},untriggeredNullControls=new[]{"107","110","Qi-v3-v4-v5","45"},historicalCatalog40DefinitionsCompared=true,historicalActual43Full25Compared=true,alive2367Proofs,dead2367Proofs,dead2367Coverage=dead2367Proofs>0?"EXERCISED_ACTUAL_SOURCE_DEATH":"NOT_EXERCISED",rawHpObservationRowsPersisted=true,primaryOnly=true,secondaryDispatched=false,pendingColdFromActualAccepted188=true,transport="actual BusinessServer loopback TCP and production client; transparent packet observation",testSubstitutes="none for production state, clock, resource, arithmetic or transport; reflection used to inspect live owner/speed and advance client issued-serial bookkeeping for negative requests bypassing local preflight; Host and incoming frames are never substituted",damageOracle="HP conservation and actual committed target/wire agreement; not independent mathematical fidelity proof",actualSourceIdleMpSteps=sourceMpSteps,originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true}));
 Console.WriteLine($"FINALPASS MINGJING44_MODE_RETENTION_TCP {checks} real2337 prefix plus2367 resolved/cancel/normal/pendingcold");
}
catch(Exception ex)
{
 FlushDiagnostic();Directory.CreateDirectory(output);CaptureWire("failure");File.WriteAllText(Path.Combine(output,"failure.txt"),ex.ToString());
 Console.WriteLine("FAILURE_STATE "+Json(new{phase=client.Phase.ToString(),client.Failure,client.BladeRootCombatError,state=client.BladeRootCombatState,medicine=client.RootMedicine,casts=character==0?null:Ledger()}));throw;
}
finally{AppDomain.CurrentDomain.FirstChanceException-=observedError;client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{wire?.Dispose();}}
internal sealed class HostDisposer(BusinessServer host):IDisposable {public BusinessServer Host=>host;public void Dispose()=>host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
