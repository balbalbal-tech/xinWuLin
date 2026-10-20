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
if(args.Length is <3 or >4)throw new ArgumentException("source-root original-maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;uint character=0,targetUid=28732;bool endurance=Environment.GetEnvironmentVariable("WUYING_MODE")=="endurance";string activeSave=save;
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
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootCombat:!endurance,enableBladeRootEndurance:endurance);
long lastPump=Stopwatch.GetTimestamp();string username="blade"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual()
{lock(Gate()){var owner=owners[character];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return(owner.Registry.CaptureMetric(owner.Handle).State,owner.Registry.InspectMetricQueue(owner.Handle),owner.Registry.IsMetricSpatialTransferReady(owner.Handle));}}
bool ActualIdle(){var a=Actual();return !a.State.Moving&&a.Queue.PendingCount==0&&a.Queue.RouteToken is null&&a.Ready;}
void Until(Func<bool> done,string label,int seconds=20)
{
 long until=Environment.TickCount64+seconds*1000;
 while(true)
 {
  long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(lastPump,now).TotalSeconds;lastPump=now;client.Pump();client.AdvanceRepeated(dt);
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
 File.WriteAllLines(Path.Combine(output,label+"-wire.jsonl"),wire.Observations.Where(p=>p.Packet.Opcode is 187 or 188 or 193 or 194 or 195 or 176 or 197 or 47 or 49 or 98 or 100 or 2961 or 417 or 2967 or 2968 or 2969 or 82 or 83 or 85 or 171 or 2962 or 2963)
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
 Enter(true);Check(State()!.ActionCatalogVersion==20&&State()!.Definitions!.Take(13).Select(d=>d.DefinitionId).SequenceEqual(BladeRootEnduranceDefinitions.Catalog18All.Select(d=>d.DefinitionId)),"wire catalog retains frozen13 prefix");
 Equip(1001);var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} t&&IsTarget(t),"same known target");var npc=host.CaptureOrdinaryCreature(8,targetUid);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 StoredMobileMetricResources ResourcesForStored()=>host.Store.State.MobileMetricRecords[character].Resources;
}
MobileTumoDemoState? State()=>endurance?client.BladeRootEnduranceState:client.BladeRootCombatState;
bool Pending()=>endurance?client.BladeRootEndurancePending:client.BladeRootCombatPending;
string SkillError()=>endurance?client.BladeRootEnduranceError:client.BladeRootCombatError;
bool RequestState()=>endurance?client.RequestBladeRootEnduranceState():client.RequestBladeRootCombatState();
bool CanCast(New_OrdinaryObject t,int id)=>endurance?client.CanCastBladeRootEndurance(t,id):client.CanCastBladeRootCombat(t,id);
bool TryCast(New_OrdinaryObject t,int id)=>endurance?client.TryCastBladeRootEndurance(t,id):client.TryCastBladeRootCombat(t,id);
bool IsTarget(New_OrdinaryObject t)=>endurance?client.IsBladeRootEnduranceTarget(t):client.IsBladeRootCombatTarget(t);
IEnumerable<MobileTumoDemoEvent> Events()=>endurance?client.BladeRootEnduranceEvents:client.BladeRootCombatEvents;
string? pendingCopy=null;long pendingSequence=0;uint pendingCharacter=0;
void SnapshotPending()
{
 if(pendingCopy is not null)return;
 lock(Gate())
 {
  var c=Ledger().Casts.Last();Check(c.Status=="pending"&&c.WuyingThree?.Impacts.Count==1,"capture actual durable prefix1 while runtime still pending");
  pendingCopy=Path.Combine(output,"pending-prefix1-copy");pendingSequence=c.Sequence;pendingCharacter=character;
  Directory.CreateDirectory(pendingCopy);
  foreach(string file in Directory.GetFiles(activeSave,"*.json"))File.Copy(file,Path.Combine(pendingCopy,Path.GetFileName(file)));
 }
}
void RefillGas()
{
 Refresh();if(Ledger().Gas>=3)return;
 for(int attempt=0;attempt<3;attempt++)
 {
  Until(()=>client.CanRefillBladeTestGas,"real explicit K refill admitted");int n=Ledger().GasSupplies?.Count??0;int begin=wire!.Observations.Count;
  Check(client.TryRefillBladeTestGas(),"real2962 explicit K request");Until(()=>!client.BladeTestGasRefillPending,"real K reply");
  if((Ledger().GasSupplies?.Count??0)==n+1){Check(Ledger().Gas==10&&Since(begin).Count(p=>p.Upload&&p.Packet.Opcode==2962)==1,"one real K receipt restores Gas10 without skill debit");return;}
  Check(client.BladeTestGasRefillError==MobileBladeGasSupplyContract.StaleError,"only legitimate stale K CAS retry");Refresh();
 }
 throw new InvalidOperationException("real_K_retry_exhausted");
}
StoredMobileTumoCast ThreeCast(int cancelAfter=0,bool snapshotPending=false)
{
 Equip(1005);RefillGas();Refresh();Until(()=>CanCast(Target(),11076),"ready current three-impact42",15);
 int ordinal=Ledger().Casts.Count,begin=wire!.Observations.Count,mp=Resources().Mp,gas=Ledger().Gas!.Value;ulong cancelToken=Actual().Queue.LastToken+1;
 object acceptedCreation=host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity;
 var actualHealth=new SortedDictionary<int,(long Hp,bool Dead,long Revision)>();
 void ObserveHealth()
 {
  lock(Gate())
  {
   if(Ledger().Casts.Count!=ordinal+1||Ledger().Casts[^1].WuyingThree is not{} p)return;
   foreach(var e in p.Impacts.Where(e=>!actualHealth.ContainsKey(e.Ordinal)))
   {
    var live=host.CaptureOrdinaryCreature(8,targetUid);
    if(!ReferenceEquals(live.CreationIdentity,acceptedCreation))throw new InvalidOperationException("unexpected_replacement_during_cast");
    actualHealth.Add(e.Ordinal,(live.ResourceState.Hp,live.IsDead,live.Revision));
   }
  }
 }
 lock(Gate()){if(host.BeforeMobileMetricHeartbeatForTest is not null)throw new InvalidOperationException("fixture_observer_already_owned");host.BeforeMobileMetricHeartbeatForTest=id=>{if(id==character)ObserveHealth();};}
 try
 {
  Check(TryCast(Target(),11076),"actual187 triple42");
  if(cancelAfter>0||snapshotPending)
  {
   int waitHits=cancelAfter>0?cancelAfter:1;
   Until(()=>Since(begin).Count(p=>!p.Upload&&p.Packet.Opcode==176&&PlayerPacket(p.Packet))>=waitHits,"actual176 before chosen interruption");ObserveHealth();
   if(snapshotPending)SnapshotPending();
   if(cancelAfter>0){var pos=client.RepeatedPath!.Motion.Position;Check(client.RequestRepeatedPath(new(pos.X+.35f,0,pos.Z)),"actual47 cancels after ordinal"+cancelAfter);}
  }
  Until(()=>Ledger().Casts.Count==ordinal+1&&Ledger().Casts[^1].Status!="pending"&&!Pending(),"three42 terminal",15);
  var receipt=Ledger().Casts[^1];ObserveHealth();
  Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==197&&MobileWorldCodec.DecodeSpellStop(new(197,p.Packet.Payload)).SpellSerial==receipt.Serial),"triple197 flushed");
  var observed=Since(begin);var packets=observed.Where(p=>!p.Upload&&PlayerPacket(p.Packet)).Select(p=>p.Packet).ToArray();
  var plan=receipt.WuyingThree??throw new Exception("missing actual three journal");
  Check(receipt.DefinitionId==MobilePlayerRootBatch2Contract.WuyingDefinitionId&&receipt.SourceSkillId==42&&receipt.DisplaySkillId==11076&&receipt.RootImpact is null&&receipt.FollowupImpact is null,"new definition uses only dedicated per-ordinal journal");
  Check(observed.Count(p=>p.Upload&&p.Packet.Opcode==187)==1,"one uploaded187 for entire triple");
  var request=observed.Single(p=>p.Upload&&p.Packet.Opcode==187).Packet;
  var response=MobileWorldCodec.DecodeSpellCastResponse(new(188,packets.Single(p=>p.Opcode==188).Payload));
  Check(response.Error==0&&response.SpellSerial==receipt.Serial&&response.InstanceId!=0,"one accepted188 matches root receipt");
  Check(receipt.GasCost==3&&receipt.GasBefore!.Current==gas&&receipt.GasAfter!.Current==gas-3&&Ledger().Gas==gas-3&&receipt.MpBefore==mp&&receipt.MpAfter==mp&&Resources().Mp==mp,"single accepted Gas3 charge and MP unchanged across all impacts");
  Check(Ledger().PlayerSkillBatch2PolicyId==MobilePlayerRootBatch2Contract.PolicyId&&Ledger().PlayerSkillBatch2FirstSequence==1,"independent batch2 marker activated once");
  var stop=MobileWorldCodec.DecodeSpellStop(new(197,packets.Single(p=>p.Opcode==197).Payload));
  Check(stop.SpellSerial==receipt.Serial&&stop.InstanceId==response.InstanceId&&stop.IsCanceled==(cancelAfter>0)&&receipt.Status==(cancelAfter>0?"cancelled":"resolved"),"one197 exact cancellation/normal identity");
  Check(plan.Impacts.Count==(cancelAfter>0?cancelAfter:plan.Impacts.Last().Impact.Trace.HpAfter==0?plan.Impacts.Count:3),"terminal has expected committed prefix no invented remainder");
  Check(packets.Where(p=>p.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Opcode).SequenceEqual(new ushort[]{188,193,194,195}.Concat(Enumerable.Repeat((ushort)176,plan.Impacts.Count)).Append((ushort)197)),"real stage chain has one195 and one176 per committed ordinal");
  var stage=MobileWorldCodec.DecodeSpellStage(new(195,packets.Single(p=>p.Opcode==195).Payload));Check(stage.SpellId==11076&&stage.SpellSerial==receipt.Serial,"one195 identifies accepted root not standalone child");
  var hurts=packets.Where(p=>p.Opcode==176).Select(p=>MobileWorldCodec.DecodeUnitHurt(new(176,p.Payload))).ToArray();
  var witnesses=packets.Where(p=>p.Opcode==2961).Select(p=>p.Json<MobileTumoDemoState>().RootImpact).Where(w=>w is not null).ToArray();
  Check(witnesses.Length==plan.Impacts.Count,"exact one-shot witness for each committed176");
  var events=Events().Where(e=>e.CastSerial==receipt.Serial&&e.Kind==MobileTumoDemoEventKind.Hurt).ToArray();
  Check(events.Select(e=>e.ImpactOrdinal).SequenceEqual(Enumerable.Range(1,plan.Impacts.Count)),"production client consumes distinct ordinal identities");
  for(int i=0;i<plan.Impacts.Count;i++)
  {
   var entry=plan.Impacts[i];var impact=entry.Impact;var trace=impact.Trace;var hurt=hurts[i];var witness=witnesses[i]!;
   Check(entry.Ordinal==i+1&&entry.SourceSkillId==new[]{42,188,189}[i]&&trace.SourceSkillId==entry.SourceSkillId&&trace.DisplaySkillId==11076&&trace.Contract==WuyingThreeImpactCombatArithmetic.Contract,"journal ordinal"+(i+1)+" owns actual42/188/189 source");
   Check(hurt.SpellId==11076&&hurt.Attacker==client.HeroGuid&&hurt.Target==Target().Guid&&hurt.Damage==trace.Damage&&hurt.FinalHp==trace.HpAfter&&trace.HpBefore-trace.HpAfter==trace.Damage,"actual176 ordinal"+(i+1)+" matches separate HP settlement");
   Check(witness.Ordinal==i+1&&witness.DefinitionId==receipt.DefinitionId&&witness.CastSerial==receipt.Serial&&witness.Damage==trace.Damage&&witness.HpBefore==trace.HpBefore&&witness.HpAfter==trace.HpAfter&&witness.TargetCreationGeneration==receipt.TargetCreation,"witness ordinal"+(i+1)+" bound to same authoritative outcome");
   Check(actualHealth.TryGetValue(i+1,out var actual)&&(actual.Hp==trace.HpAfter||trace.HpAfter==0&&actual.Dead&&actual.Hp==1),"read-only live authority observation after actual ordinal"+(i+1)+" HP write");
   Check(entry.ElapsedFromFirstMs>=(i*300)&&(i>0||entry.ElapsedFromFirstMs==0),"persisted ordinal"+(i+1)+" monotonic elapsed threshold");
   if(i>0)Check(trace.SeedBefore==plan.Impacts[i-1].Impact.Trace.SeedAfter&&trace.MagicAttack!.ExternalSeedBefore==plan.Impacts[i-1].Impact.Trace.MagicAttack!.ExternalSeedAfter,"ordinal"+(i+1)+" advances continuous distinct random streams");
  }
  if(cancelAfter>0)
  {
   Until(()=>Actual().Queue.LastToken>cancelToken&&ActualIdle()&&client.RepeatedPath is{ActiveOperation:null,CanClick:true,Motion.Moving:false}&&client.MovementWritesCompleted,"cancel47 plus actual49/FIFO completion");
   long terminal=observed.Single(p=>!p.Upload&&p.Packet.Opcode==197).Timestamp;long until=Environment.TickCount64+1000;Until(()=>Environment.TickCount64>=until,"observe beyond third600 after cancellation");
   Check(!Since(begin).Any(p=>!p.Upload&&p.Timestamp>terminal&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 195 or 176),"no delayed player hit after cancelled197");
  }
  Console.WriteLine("THREE_EVIDENCE "+Json(new{mode=endurance?"world50-1440":"world48-144",cancelAfter,receipt.Sequence,receipt.Serial,receipt.Status,receipt.GasBefore,receipt.GasAfter,receipt.WuyingThree,actualHealth=actualHealth.Select(x=>new{x.Key,x.Value.Hp,x.Value.Dead,x.Value.Revision})}));
  Replay(request);return receipt;
 }
 finally{lock(Gate())host.BeforeMobileMetricHeartbeatForTest=null;}
}
void RetirePendingScope()
{
 Equip(1005);RefillGas();Refresh();Until(()=>CanCast(Target(),11076),"scope-retirement triple ready");
 int count=Ledger().Casts.Count,gas=Ledger().Gas!.Value,begin=wire!.Observations.Count;
 Check(TryCast(Target(),11076),"actual187 before scope retirement");
 Until(()=>Since(begin).Count(p=>!p.Upload&&p.Packet.Opcode==176&&PlayerPacket(p.Packet))==1,"first actual176 before ordinary leave");
 string prefix=Json(Ledger().Casts.Last().WuyingThree!);uint seed=host.Store.State.MobileBladeRootCombats![character].ProbabilitySeed;
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"ordinary leave retires active triple scope");
 int afterLeave=wire.Observations.Count;Enter(true);Refresh();
 Until(()=>Ledger().Casts.Count==count+1&&Ledger().Casts.Last().Status=="cancelled","new scope terminates orphaned held cast");
 long until=Environment.TickCount64+1000;Until(()=>Environment.TickCount64>=until,"scope-retired late third observation");
 var receipt=Ledger().Casts.Last();
 Console.WriteLine("SCOPE_RETIREMENT_EVIDENCE "+Json(new{receipt.Status,receipt.Reason,impacts=receipt.WuyingThree!.Impacts.Count,prefixUnchanged=Json(receipt.WuyingThree)==prefix,gasBefore=gas,gasAfter=Ledger().Gas,seedBefore=seed,seedAfter=host.Store.State.MobileBladeRootCombats![character].ProbabilitySeed}));
 Check(receipt.Status=="cancelled"&&receipt.Reason=="accepted_departure","ordinary leave persists exact accepted_departure reason");
 Check(receipt.WuyingThree!.Impacts.Count==1&&Json(receipt.WuyingThree)==prefix,"scope retirement preserves committed prefix1 exactly");
 Check(Ledger().Gas==gas-3,"scope retirement retains exactly one Gas3 charge");
 Check(host.Store.State.MobileBladeRootCombats![character].ProbabilitySeed==seed&&!Since(afterLeave).Any(p=>!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 176 or 188 or 193 or 194 or 195 or 197),"new scope cannot resume old timers or consume random draws");
}
void EnsureRespawn(StoredMobileTumoCast lethal)
{
 var old=Target();object oldCreation=old.CreationIdentity,serverCreation=host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity;int begin=wire!.Observations.Count;
 Until(()=>host.CaptureOrdinaryCreature(8,targetUid).IsDead&&old.Snapshot().Body.Unit.IsDead,"actual source171 after lethal176");
 var dead=host.InspectMobileCombatRespawnWait(targetUid);Check(dead.DelayFrames==540&&dead.Runtime.IsDead,"original source540 respawn gate");
 Until(()=>!ReferenceEquals(host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity,serverCreation)&&client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} fresh&&!ReferenceEquals(fresh.CreationIdentity,oldCreation)&&State() is{TargetKnown:true,Available:true},"actual540 then83/new82",40);
 var lifecycle=Since(begin).Where(p=>!p.Upload&&p.Packet.Opcode is 82 or 83).Where(p=>new Jianxia2.MobileWorldProtocol.PacketReader(p.Packet.Payload).Guid()==ObjGuid.Create(targetUid,10)).Select(p=>p.Packet.Opcode).ToArray();
 var freshServer=host.CaptureOrdinaryCreature(8,targetUid);int maximum=endurance?1440:144;
 Check(lifecycle.SequenceEqual(new ushort[]{83,82})&&freshServer.ResourceState.Hp==maximum&&!freshServer.IsDead&&Target().Snapshot().Body.Values64[3]==maximum,"actual replacement restores policy health on new creation");
 Check(State()!.TargetCreationGeneration!=lethal.TargetCreation&&!Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==176&&PlayerPacket(p.Packet)),"old triple cannot damage replacement while original clock expires");
 Console.WriteLine("RESPAWN_EVIDENCE "+Json(new{oldCreation=lethal.TargetCreation,newCreation=State()!.TargetCreationGeneration,dead.DelayFrames,lethalCount=lethal.WuyingThree!.Impacts.Count,maximum}));
}
void RestartAndLogin(string path,string label,bool pending=false)
{
 activeSave=path;host=NewHost();host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);
 Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),label+" actual TCP");
 Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,label+" ordinary login");Enter(true);Refresh();
 if(pending)
 {
  Until(()=>Ledger().Casts.Last(c=>c.Sequence==pendingSequence).Status=="cancelled","cold runtime-less plan explicitly terminated");
  var c=Ledger().Casts.Last(c=>c.Sequence==pendingSequence);
  Check(c.WuyingThree!.Impacts.Count==1&&c.Reason=="interrupted_scope_or_cold_load","cold partial prefix1 preserved and cancelled not resumed");
  long end=Environment.TickCount64+1000;Until(()=>Environment.TickCount64>=end,"cold partial late-hit observation");
 }
 Check(!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 176 or 188 or 193 or 194 or 195 or 197),label+" no replayed public skill stages or damage");
 CaptureWire(label);Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,label+" leave");client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;
}
try
{
 Check(BladeRootCombatDefinitions.Catalog18All.Count==13&&BladeRootEnduranceDefinitions.Catalog18All.Count==13,"old13 counts unchanged");
 Check(MobileBladeRootCombatPolicy.Hash=="33d1393d5471bcc119569c7bb9caac0552b71c921a3eba9a3e546c653edf61f9"&&MobileBladeRootCombatPolicy.EnduranceHash=="00ce7a640820db434bd09332f1230f08bb7cf5e86a09aa69cfe3daab1ee52105","world48/50 historical hashes unchanged");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"actual loopback TCP transparent observer");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});Check(auth.Success&&auth.PlayerRootCatalogVersion==20,"ordinary authenticated catalog20 register");NewCharacter();
 var normal=ThreeCast(snapshotPending:true);Check(normal.WuyingThree!.Impacts.Count==3,"one ordinary cast actually completed all three hits");
 RejectWire(11076,MobileBladeCooldownContract.CooldownError);RetireEnemyEngagement();
 ThreeCast(cancelAfter:1);RetireEnemyEngagement();ThreeCast(cancelAfter:2);RetireEnemyEngagement();
 RetirePendingScope();
 int naturalCasts=0,lethalOrdinal=0;
 if(!endurance)
 {
  StoredMobileTumoCast? lethal=null;
  while(naturalCasts<24)
  {
   var c=ThreeCast();naturalCasts++;if(c.WuyingThree!.Impacts.Last().Impact.Trace.HpAfter==0){lethal=c;break;}
   RetireEnemyEngagement();
  }
  Check(lethal is not null,"natural actual hits reach one lethal outcome without HP/seed injection");lethalOrdinal=lethal!.WuyingThree!.Impacts.Count;EnsureRespawn(lethal);
 }
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"ordinary leave before cold");
 var exact=Json(host.Store.State);CaptureWire("pre-cold");client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;
 host=NewHost();Check(Json(host.Store.State)==exact,"cold whole state includes exact three journals RNG fees activation unchanged");host.DisposeAsync().AsTask().GetAwaiter().GetResult();RestartAndLogin(save,"cold-completed");
 Check(pendingCopy is not null,"real pending snapshot exists");character=pendingCharacter;RestartAndLogin(pendingCopy!,"cold-pending",true);
 if(args.Length==4)
 {
  string original=Path.GetFullPath(args[3]),copy=Path.Combine(output,"old-v1-cold-copy");Directory.CreateDirectory(copy);
  foreach(string file in Directory.GetFiles(original,"*.json"))File.Copy(file,Path.Combine(copy,Path.GetFileName(file)));
  string filePath=Path.Combine(copy,"business-world.json"),marker=Path.Combine(copy,"mobile-bootstrap-save.json");var a=File.ReadAllBytes(filePath);var b=File.ReadAllBytes(marker);var before=JsonSerializer.Deserialize<OnlineState>(a,BusinessStore.Json)!;
  Check(before.MobileTumoCasts!.Values.SelectMany(x=>x.Casts).Any(c=>c.DefinitionId==MobilePlayerRootExtensionContract.WuyingDefinitionId)&&before.MobileTumoCasts.Values.All(o=>o.PlayerSkillBatch2PolicyId is null),"actual historical v1 fixture has42 receipts and no batch2 activation");
  string[] oldCli=cli.Select(s=>s=="--mobile-blade-root-combat"?"--mobile-blade-root-endurance":s==save?copy:s).ToArray();var oldOptions=MobileBootstrapLaunch.Parse(oldCli)!;
  var oldHost=new BusinessServer(new(business,copy,args[1],0,AdventureNavigationPath:east,MobileBootstrap:oldOptions));
  Check(Json(oldHost.Store.State)==Json(before),"old-v1 full BusinessStore cold open does not reinterpret single42 journals");oldHost.DisposeAsync().AsTask().GetAwaiter().GetResult();
  Check(a.SequenceEqual(File.ReadAllBytes(filePath))&&b.SequenceEqual(File.ReadAllBytes(marker)),"old-v1 save and marker remain byte-for-byte unchanged");
 }
 File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,checks,mode=endurance?"world50-endurance1440":"world48-standard144",naturalCasts,lethalOrdinal,transport="actual BusinessServer TCP and production client through transparent observer",testSubstitutes="none for HP, RNG, arithmetic, clock or transport; read-only live heartbeat inspection; real persistent prefix copied for cold reopen; legacy full save only copied",originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true}));
 Console.WriteLine($"FINALPASS {checks} actual triple TCP endurance={endurance} lethalOrdinal={lethalOrdinal}");
}
catch(Exception ex)
{
 Directory.CreateDirectory(output);CaptureWire("failure");File.WriteAllText(Path.Combine(output,"failure.txt"),ex.ToString());
 Console.WriteLine("FAILURE_STATE "+Json(new{phase=client.Phase.ToString(),client.Failure,error=SkillError(),state=State(),casts=character==0?null:Ledger()}));throw;
}
finally{AppDomain.CurrentDomain.FirstChanceException-=observedError;client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{wire?.Dispose();}}
