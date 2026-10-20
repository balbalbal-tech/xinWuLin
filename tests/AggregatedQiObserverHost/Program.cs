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
long lastPump=Stopwatch.GetTimestamp();string username="blade"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
var sourceMpCredits=new Dictionary<uint,int>();uint pendingHeartbeat=0;NewMobileResourceState? pendingResource=null;
void FlushHeartbeat()
{
 if(pendingHeartbeat==0||pendingResource is null)return;
 uint id=pendingHeartbeat;var before=pendingResource;pendingHeartbeat=0;pendingResource=null;
 var result=host.MobileLastMetricHeartbeatResult??throw new Exception("missing actual source return");
 if(result.Heartbeat.Disposition!=FiniteHeartbeatDisposition.SourceReturned||result.Heartbeat.BoundaryPc!=0x5aaec4)throw new Exception("actual source heartbeat not returned");
 var after=result.Snapshot.Resources;int delta=after.Mp-before.Mp;
 if(delta<0)throw new Exception("unexpected source heartbeat mana debit");
 if(delta!=0){sourceMpCredits[id]=checked(sourceMpCredits.GetValueOrDefault(id)+delta);Console.WriteLine("ACTUAL_SOURCE_MP_WRITE "+Json(new{character=id,sourceBoundary="SourceReturned/0x5aaec4",before=before.Mp,after=after.Mp,delta}));}
}
host.BeforeMobileMetricHeartbeatForTest=id=>{FlushHeartbeat();var held=owners[id];pendingHeartbeat=id;pendingResource=held.Registry.CaptureMetric(held.Handle).Resources;};
(int Mp,int Credits) MpProof(){lock(Gate()){FlushHeartbeat();return(Resources().Mp,sourceMpCredits.GetValueOrDefault(character));}}
bool MpUnchangedExceptSource((int Mp,int Credits) before,int cost=0){var after=MpProof();return after.Mp==before.Mp-cost+after.Credits-before.Credits;}
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual()
{lock(Gate()){var owner=owners[character];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return(owner.Registry.CaptureMetric(owner.Handle).State,owner.Registry.InspectMetricQueue(owner.Handle),owner.Registry.IsMetricSpatialTransferReady(owner.Handle));}}
bool ActualIdle(){var a=Actual();return !a.State.Moving&&a.Queue.PendingCount==0&&a.Queue.RouteToken is null&&a.Ready;}
var targetRecovery = new List<(object Creation,long Frame,long Revision,int Before,int After,uint PC)>();
object? recoveryCreation=null;long recoveryFrame=-1;
void ObserveTargetRecovery()
{
 lock(Gate())
 {
  var maps=(MobileOrdinaryMapEntries?)typeof(BusinessServer).GetField("_mobileOrdinaryMaps",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host);
  var creature=maps?.Find(8,targetUid)?.Creature;if(creature is null)return;
  var snapshot=creature.Capture();var inspection=creature.InspectRuntime();
  if(ReferenceEquals(recoveryCreation,snapshot.CreationIdentity)&&recoveryFrame==inspection.LastFrame)return;
  recoveryCreation=snapshot.CreationIdentity;recoveryFrame=inspection.LastFrame;
  if(inspection.LastResult is{} result)
  {
   var writes=new List<(int Before,int After,uint PC)>();
   if(result.Idle is{CanApply:true} idle)writes.AddRange(idle.Effects.OfType<IdleAttributeWrite>().Where(w=>w.Slot==IdleAttributeSlot.Hp&&result.TailTrace.Any(t=>t.Operation=="idle.commit"&&t.PC==w.PC)).Select(w=>(w.Before,w.After,w.PC)));
   if(result.Maintenance is{} maintenance)writes.AddRange(maintenance.Effects.Where(w=>w.Target==MaintenanceTarget.Attribute&&w.Index==2&&result.TailTrace.Any(t=>t.Operation=="maintenance.commit"&&t.PC==w.PC&&t.Offset==2&&t.Value==w.After)).Select(w=>(w.Before,w.After,w.PC)));
   if(writes.Count>0&&writes[0].Before!=writes[^1].After)
   {
    for(int i=1;i<writes.Count;i++)Check(writes[i].Before==writes[i-1].After,"source HP writes form exact sequential heartbeat plan");
    var before=writes[0].Before;var after=writes[^1].After;
    targetRecovery.Add((snapshot.CreationIdentity,inspection.LastFrame,snapshot.Revision,before,after,writes[0].PC));
    Console.WriteLine("SOURCE_TARGET_HP_WRITE "+Json(new{inspection.LastFrame,snapshot.Revision,Before=before,After=after,PC=writes[0].PC,result.Disposition,result.BoundaryPc,result.Reason,Steps=writes.Select(w=>new{w.Before,w.After,w.PC}).ToArray()}));
   }
  }

 }
}
void Until(Func<bool> done,string label,int seconds=20)
{
 long until=Environment.TickCount64+seconds*1000;
 while(true)
 {
  long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(lastPump,now).TotalSeconds;lastPump=now;ownerClient.Pump();ownerClient.AdvanceRepeated(dt);observerClient.Pump();observerClient.AdvanceRepeated(dt);lock(Gate())FlushHeartbeat();ObserveTargetRecovery();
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
 var equipment=client.EquipmentState!;long seq=client.BladeRootEnduranceState!.StateSequence;
 if(equipment.Items.SingleOrDefault(i=>i.Storage==0&&i.Slot==10)?.TypeId==type)return;
 Check(client.RequestEquipment(equipment,equipment.Items.Single(i=>i.TypeId==type)),"actual98 equip "+type);
 Until(()=>!equipment.Busy&&client.BladeRootEnduranceState is{Weapon:{Approved:true} w}&&w.Type==type&&client.BladeRootEnduranceState.StateSequence>seq,"actual equipment qualification "+type);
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
 File.WriteAllLines(Path.Combine(output,label+"-wire.jsonl"),wire.Observations.Where(p=>p.Packet.Opcode is 2964 or 2965 or 187 or 188 or 193 or 194 or 195 or 176 or 197 or 47 or 49 or 98 or 100 or 2961 or 417 or 2967 or 2968 or 2969)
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
 Refresh();var before=Json(Ledger());var rng=Json(host.Store.State.MobileBladeRootCombats![character]);var mp=MpProof();int begin=wire!.Observations.Count;
 Send(RawRequest(display));
 Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==2961&&p.Packet.Json<MobileTumoDemoState>().Code==expected),"real187 denial "+expected);
 Check(Since(begin).Count(p=>!p.Upload&&p.Packet.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Packet.Payload)).Error!=0)==1,"one rejected188 "+expected);
 Check(!Since(begin).Any(p=>!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 193 or 194 or 195 or 176 or 197)&&Json(Ledger())==before&&Json(host.Store.State.MobileBladeRootCombats![character])==rng&&MpUnchangedExceptSource(mp),"denial no stages, damage, debit, history or RNG "+expected);
 Refresh();
}
void Replay(Jianxia2.Shared.Packet request)
{
 var before=Json(Ledger());var rng=Json(host.Store.State.MobileBladeRootCombats![character]);var mp=MpProof();int begin=wire!.Observations.Count;
 Send(request);Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==2961),"captured187 replay reply");
 Check(Json(Ledger())==before&&Json(host.Store.State.MobileBladeRootCombats![character])==rng&&MpUnchangedExceptSource(mp)&&!Since(begin).Any(p=>!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197),"real captured replay no extra debit, RNG or public stages");
}
void SelectOwner(){client=ownerClient;wire=ownerWire;character=ownerId;}
void SelectObserver(){client=observerClient;wire=observerWire;character=observerId;}
void KnownPair()
{
 SelectOwner();Until(()=>observerClient.CanUseBladeObserverComplete&&observerClient.RemotePlayerScope?.Registry.FindController(ownerClient.HeroGuid) is{}&&observerClient.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{}&&!observerClient.BladeRootEndurancePending,"observer knows current owner and target creation");
}
void AuditObserved(int begin,long eventBefore,StoredMobileTumoCast receipt)
{
 var impacts=MobileBladeRootCombatPolicy.Impacts(receipt);
 Until(()=>observerClient.BladeObserverEvents.Any(e=>e.Sequence>eventBefore&&e.Kind==MobileTumoDemoEventKind.Stop),"observer actual197");
 var packets=observerWire!.Observations.Skip(begin).Where(p=>!p.Upload&&p.Packet.Opcode is 2964 or 193 or 194 or 195 or 2965 or 176 or 197).Where(p=>p.Packet.Opcode!=176||MobileWorldCodec.DecodeUnitHurt(new(176,p.Packet.Payload)).Attacker==ownerClient.HeroGuid).ToArray();
 var start=packets.Single(p=>p.Packet.Opcode==2964).Packet.Json<MobileBladeObserverStart>();
 Check(start.ObserverCharacterId==observerId&&start.CasterUid==ownerId&&start.Definition!.DefinitionId==receipt.DefinitionId&&MobileBladeObserverContract.IsStartValid(start)&&MobileBladeObserverContract.RequiresCompleteCapability(start.Definition),"exact new root public start and capability");
 Check(!observerWire.Observations.Skip(begin).Any(p=>!p.Upload&&p.Packet.Opcode==188),"observer never sees owner188");
 var sequence=new List<ushort>{2964,193,194};if(impacts.Count>0){sequence.Add(195);for(int i=0;i<impacts.Count;i++){sequence.Add(2965);sequence.Add(176);}}sequence.Add(197);
 Check(packets.Select(p=>p.Packet.Opcode).SequenceEqual(sequence),"public one195 and exact witness176 pairs");
 var events=observerClient.BladeObserverEvents.Where(e=>e.Sequence>eventBefore).ToArray();
 Check(events.All(e=>e.Start.PublicationId==start.PublicationId&&e.Caster.Guid==ownerClient.HeroGuid&&e.Target.Guid==Target().Guid),"same current publication caster and target");
 var witnesses=packets.Where(p=>p.Packet.Opcode==2965).Select(p=>p.Packet.Json<MobileBladeObserverImpact>()).ToArray();
 Check(events.Count(e=>e.Kind==MobileTumoDemoEventKind.Hurt)==impacts.Count,"observer consumed each ordinal exactly once");
 for(int i=0;i<witnesses.Length;i++){
  var w=witnesses[i];var trace=impacts[i].Trace;
  Check(MobileBladeObserverContract.IsImpactValid(w,start)&&w.Witness!.Ordinal==i+1&&w.Witness.Damage==trace.Damage&&w.Witness.HpAfter==trace.HpAfter,"observer ordinal same actual owner settlement");
  Check(!MobileBladeObserverContract.IsImpactValid(w with{CasterCreationGeneration=w.CasterCreationGeneration+1},start)&&!MobileBladeObserverContract.IsImpactValid(w with{Witness=w.Witness! with{TargetCreationGeneration=w.Witness!.TargetCreationGeneration+1}},start),"actual start rejects foreign caster or target generation");
 }
 Check(!Json(start).Contains("Receipts")&&!Json(start).Contains("ProbabilitySeed")&&!Json(start).Contains("AggregatedQiView"),"observer sees no private resource or RNG owner");
 Check(host.Store.State.MobileAggregatedQi?.GetValueOrDefault(observerId) is null&&observerClient.AggregatedQi is{Activated:false},"observer does not gain or spend caster qi");
}
StoredAggregatedQiOwner? Qi()=>host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character);
StoredMobileTumoCast Cast(int display,int cancelAt=0)
{
 SelectOwner();Equip(1001);Refresh();KnownPair();Until(()=>client.CanCastBladeRootEndurance(Target(),display),"ready current root "+display,15);
 int observerBegin=observerWire!.Observations.Count;long eventBefore=observerClient.BladeObserverEvents.LastOrDefault()?.Sequence??0;
 bool ly=display==11931;int gs=ly?1056:2458;
 int count=Ledger().Casts.Count,begin=wire!.Observations.Count,gas=Ledger().Gas!.Value;var mp=MpProof();
 var qi=Qi();int qiBefore=qi?.Current??1;long qiRevision=qi?.Revision??0;
 ulong cancelToken=Actual().Queue.LastToken+1;
 Check(client.TryCastBladeRootEndurance(Target(),display),"actual187 "+display);
 if(cancelAt>0)
 {
  Until(()=>Ledger().Casts.Count==count+1&&Ledger().Casts[^1].Status=="pending"&&
   Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Packet.Payload)).Error==0)&&
   (cancelAt==1||Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==176&&PlayerPacket(p.Packet))),"accepted or first impact before actual47");
  var pos=client.RepeatedPath!.Motion.Position;
  Check(client.RequestRepeatedPath(new(pos.X+.2f,0,pos.Z)),"actual47 cancellation "+display);
 }
 Until(()=>Ledger().Casts.Count==count+1&&Ledger().Casts[^1].Status!="pending"&&!client.BladeRootEndurancePending,"current root terminal "+display,15);
 var receipt=Ledger().Casts[^1];Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==197&&MobileWorldCodec.DecodeSpellStop(new(197,p.Packet.Payload)).SpellSerial==receipt.Serial),"wire197 flushed");
 var observed=Since(begin);var packets=observed.Where(p=>!p.Upload&&PlayerPacket(p.Packet)).Select(p=>p.Packet).ToArray();
 var impacts=MobileBladeRootCombatPolicy.Impacts(receipt);
 Check(observed.Count(p=>p.Upload&&p.Packet.Opcode==187)==1,"one actual uploaded187");
 var request=observed.Single(p=>p.Upload&&p.Packet.Opcode==187).Packet;
 var response=MobileWorldCodec.DecodeSpellCastResponse(new(188,packets.Single(p=>p.Opcode==188).Payload));
 Check(response.Error==0&&response.SpellSerial==receipt.Serial&&response.InstanceId!=0&&receipt.SourceSkillId==gs&&receipt.DisplaySkillId==display,"accepted188 source identity");
 Check(receipt.DefinitionId==(ly?MobileAggregatedQiRootContract.LieyangDefinitionId:MobileAggregatedQiRootContract.YangyanDefinitionId)&&receipt.AggregatedQi is not null,"new definition and persisted resource stamp");
 Check(receipt.Requirement!.WeaponType==1001&&receipt.MpAfter==receipt.MpBefore-(ly?0:1)&&MpUnchangedExceptSource(mp,ly?0:1)&&Ledger().Gas==gas,"exact MP cost plus only observed source recovery with unchanged independent Shaolin Gas");
 int expectedQi=ly?qiBefore-1:impacts.Count>0?Math.Min(3,qiBefore+1):qiBefore;
 long expectedRevision=qiRevision+(ly||impacts.Count>0?1:0);
 Check(Qi()!.Current==expectedQi&&Qi()!.Revision==expectedRevision&&client.AggregatedQi?.Current==expectedQi&&client.AggregatedQi?.Revision==expectedRevision,"durable and public qi match exact commit outcome");
 Check(Ledger().PlayerSkillBatch2PolicyId is null&&Ledger().PlayerSkillExtensionPolicyId is null,"new activation does not reinterpret old19/20 marker");
 var stop=MobileWorldCodec.DecodeSpellStop(new(197,packets.Single(p=>p.Opcode==197).Payload));
 Check(stop.SpellSerial==receipt.Serial&&stop.InstanceId==response.InstanceId&&stop.IsCanceled==(cancelAt>0),"real197 exact root terminal");
 int expectedHits=cancelAt==1?0:cancelAt==2?1:ly?2:1;
 Check(impacts.Count==expectedHits&&packets.Count(p=>p.Opcode==176)==expectedHits&&packets.Count(p=>p.Opcode==195)==(expectedHits>0?1:0),"one195 and source-plan actual176 count");
 var seq=packets.Where(p=>p.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Opcode).ToArray();
 var expected=new List<ushort>{188,193,194};if(expectedHits>0){expected.Add(195);expected.AddRange(Enumerable.Repeat((ushort)176,expectedHits));}expected.Add(197);
 Check(seq.SequenceEqual(expected),"ordered real stage and impact sequence");
 var hurts=packets.Where(p=>p.Opcode==176).Select(p=>MobileWorldCodec.DecodeUnitHurt(new(176,p.Payload))).ToArray();
 var witnesses=packets.Where(p=>p.Opcode==2961).Select(p=>p.Json<MobileTumoDemoState>().RootImpact).OfType<MobileBladeRootImpactWitness>().ToArray();
 Check(witnesses.Length==expectedHits&&witnesses.Select(w=>w.Ordinal).SequenceEqual(Enumerable.Range(1,expectedHits)),"each actual176 has ordered witness");
 for(int i=0;i<expectedHits;i++)
 {
  var impact=impacts[i];var trace=impact.Trace;var hurt=hurts[i];
  Check(trace.SourceSkillId==(ly?(i==0?1056:1069):2458)&&trace.DisplaySkillId==display&&hurt.SpellId==display&&hurt.Target==Target().Guid&&hurt.Attacker==client.HeroGuid&&hurt.Damage==trace.Damage&&hurt.FinalHp==trace.HpAfter,"public wire bound to source ordinal "+(i+1));
  Check(trace.HpBefore-trace.HpAfter==trace.Damage&&witnesses[i].Damage==trace.Damage&&witnesses[i].HpAfter==trace.HpAfter,"independent HP conservation ordinal "+(i+1));
  if(i>0)Check(trace.SeedBefore==impacts[i-1].Trace.SeedAfter&&trace.PhysicalAttack!.ExternalSeedBefore==impacts[i-1].Trace.PhysicalAttack!.ExternalSeedAfter,"continuous two RNG streams");
 }
 if(expectedHits>0)
 {
  lock(Gate())
  {
   ObserveTargetRecovery();var snap=host.CaptureOrdinaryCreature(8,targetUid);var final=impacts[^1];
   int expectedHp=final.Trace.HpAfter;long expectedTargetRevision=final.TargetRevision+(final.Trace.Damage>0?1:0);
   var writes=targetRecovery.Where(w=>ReferenceEquals(w.Creation,snap.CreationIdentity)&&w.Frame>final.Frame).ToArray();
   foreach(var write in writes){Check(write.Before==expectedHp&&write.After>write.Before&&write.After<=snap.ResourceState.MaxHp,"exact observed source HP recovery after final impact");expectedHp=write.After;expectedTargetRevision++;}
   Console.WriteLine("FINAL_TARGET_COMPARE "+Json(new{committed=final.Trace.HpAfter,expected=expectedHp,actual=snap.ResourceState.Hp,expectedTargetRevision,snap.Revision,sourceRecoveryWrites=writes.Length}));
   Check(snap.ResourceState.Hp==expectedHp&&snap.Revision==expectedTargetRevision,"live NPC HP and revision equal durable final damage plus only observed source heartbeat recovery");
  }
 }

 if(ly&&expectedHits>0)Check(receipt.LieyangTwo!.Impacts.Select(i=>i.ElapsedFromAcceptanceMs).Zip(new[]{333,599}).All(p=>p.First>=p.Second),"NEW monotonic schedule never earlier than333/599");
 if(cancelAt>0)
 {
  Check(receipt.Status=="cancelled","movement cancelled without refund");
  Until(()=>Actual().Queue.LastToken>cancelToken&&ActualIdle()&&client.RepeatedPath is{ActiveOperation:null,CanClick:true,Motion.Moving:false}&&client.MovementWritesCompleted,"real stop after cancellation");
  long end=Environment.TickCount64+1100;Until(()=>Environment.TickCount64>=end,"observe beyond complete schedule");
  long terminal=observed.Single(p=>!p.Upload&&p.Packet.Opcode==197).Timestamp;
  Check(!Since(begin).Any(p=>!p.Upload&&p.Timestamp>terminal&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 195 or 176),"no delayed second after cancelled197");
 }
 else Check(receipt.Status=="resolved","complete source plan resolved");
 AuditObserved(observerBegin,eventBefore,receipt);int observedBeforeReplay=observerWire!.Observations.Count;
 Replay(request);Check(!observerWire.Observations.Skip(observedBeforeReplay).Any(p=>!p.Upload&&p.Packet.Opcode is 2964 or 193 or 194 or 195 or 2965 or 176 or 197),"replay never duplicates observer publication");return receipt;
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
 Check(created.Accepted&&created.Saved,"ordinary fresh character creation");character=created.CharacterId;
 Check(Ledger().PlayerSkillExtensionPolicyId is null&&Ledger().PlayerSkillExtensionSha256 is null&&Ledger().PlayerSkillBatch2PolicyId is null&&Ledger().Gas==10&&ResourcesForStored().Mp==100,"fresh grants unchanged and no extension activation");
 Enter(true);Check(client.BladeRootEnduranceState!.ActionCatalogVersion==23&&client.BladeRootEnduranceState.Definitions!.Take(13).Select(d=>d.DefinitionId).SequenceEqual(BladeRootEnduranceDefinitions.Catalog18All.Select(d=>d.DefinitionId)),"wire catalog retains frozen13 prefix");
 Equip(1001);var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} t&&client.IsBladeRootEnduranceTarget(t),"same known target");var npc=host.CaptureOrdinaryCreature(8,targetUid);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 StoredMobileMetricResources ResourcesForStored()=>host.Store.State.MobileMetricRecords[character].Resources;
}
try
{
 host.StartAsync().GetAwaiter().GetResult();RejectOldHandshake(21);RejectOldHandshake(22);
 ownerWire=new(host.Port);wire=ownerWire;Check(ownerClient.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"owner TCP");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,"owner register");NewCharacter();ownerId=character;
 observerWire=new(host.Port);client=observerClient;wire=observerWire;Check(observerClient.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"observer TCP");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="watch"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")}).Success,"observer register");NewCharacter();observerId=character;KnownPair();
 Cast(11931);
 var oldEvent=observerClient.BladeObserverEvents.Last(e=>e.Kind==MobileTumoDemoEventKind.Hurt);object oldCreation=oldEvent.TargetCreation;
 Check(observerClient.CurrentBladeObserverEvent(oldEvent),"observed1056 event initially current");
 SelectObserver();Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual observer leaves scope");Enter(true);KnownPair();
 Check(!observerClient.CurrentBladeObserverEvent(oldEvent)&&!ReferenceEquals(observerClient.OrdinaryScope!.Registry.FindController(ObjGuid.Create(targetUid,10))!.CreationIdentity,oldCreation),"real new scope rejects retained1056 event");
 RetireEnemyEngagement();Cast(11926);RetireEnemyEngagement();Cast(11931,1);RetireEnemyEngagement();Cast(11926,1);
 RetireEnemyEngagement();Cast(11926);RetireEnemyEngagement();Cast(11931,2);
 Until(()=>client.BladeCooldownFor(11931).RemainingMs==0,"cost skill cooldown passed");RejectWire(11931,MobileAggregatedQiRootContract.InsufficientError);
 Check(!observerClient.BladeObserverEvents.Any(e=>e.Start.PublicationId==oldEvent.Start.PublicationId),"retired publication not resumed by later roots");
 var last=observerClient.BladeObserverEvents.Last(e=>e.Kind==MobileTumoDemoEventKind.Hurt);object serverCreation=host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity;
 int drain=0;bool lethal=false;
 while(drain++<20&&!lethal)
 {
  Refresh();Until(()=>client.CanCastBladeRootEndurance(Target(),1038),"natural lethal drain ready");int count=Ledger().Casts.Count;
  Check(client.TryCastBladeRootEndurance(Target(),1038),"natural source1038 actual187");Until(()=>Ledger().Casts.Count==count+1&&Ledger().Casts[^1].Status!="pending"&&!client.BladeRootEndurancePending,"natural drain terminal");
  lethal=Ledger().Casts[^1].RootImpact?.Trace.HpAfter==0;
 }
 Check(lethal,"natural actual damage reaches lethal without injected HP RNG or resource");
 Until(()=>!ReferenceEquals(host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity,serverCreation)&&observerClient.OrdinaryScope!.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} fresh&&!ReferenceEquals(fresh.CreationIdentity,last.TargetCreation),"actual target83/82 regeneration",40);
 Check(!observerClient.CurrentBladeObserverEvent(last),"old observed new-root event invalid after actual sameUID regeneration");
 RetireEnemyEngagement();Cast(11926);RetireEnemyEngagement();Cast(11931);
 SelectObserver();CaptureWire("observer");Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"observer final leave");observerClient.Disconnect();
 SelectOwner();CaptureWire("owner");Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"owner final leave");string exact=Json(host.Store.State);ownerClient.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();ownerWire.Dispose();ownerWire=null;observerWire.Dispose();observerWire=null;wire=null;
 host=NewHost();Check(Json(host.Store.State)==exact,"cold actual observer+owner state unchanged");
 File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,checks,sourceSkills=new[]{2458,1056,1069},catalog=23,transport="two production Networking clients and actual loopback Host",actualTargetRespawn=true,sourceDrainCasts=drain,originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true}));
 Console.WriteLine("FINALPASS AGGREGATED_QI_OBSERVER_TCP "+checks);
}

catch(Exception ex)
{
 Directory.CreateDirectory(output);CaptureWire("failure");if(observerWire is not null){wire=observerWire;CaptureWire("failure-observer");}File.WriteAllText(Path.Combine(output,"failure.txt"),ex.ToString());
 Console.WriteLine("FAILURE_STATE "+Json(new{phase=client.Phase.ToString(),client.Failure,client.BladeRootEnduranceError,state=client.BladeRootEnduranceState,medicine=client.RootMedicine,casts=character==0?null:Ledger()}));throw;
}
finally{AppDomain.CurrentDomain.FirstChanceException-=observedError;ownerClient.Disconnect();observerClient.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{ownerWire?.Dispose();observerWire?.Dispose();}}
internal sealed class HostDisposer(BusinessServer host):IDisposable {public BusinessServer Host=>host;public void Dispose()=>host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
