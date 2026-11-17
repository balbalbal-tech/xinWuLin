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
 if(e.Exception is InvalidDataException or InvalidOperationException or ProtocolException)
 {Console.WriteLine("OBSERVED_EXCEPTION "+e.Exception.Message+" "+e.Exception.StackTrace);}
};
AppDomain.CurrentDomain.FirstChanceException+=observedError;


void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true","--mobile-qiongtu-survival-cap","true"];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("CLI");
var projection=options.Projection;MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootEndurance:true,qiongtuSurvivalCap:true);
string activeSave=save;
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer NewHost()
{var value=new BusinessServer(new(business,activeSave,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));value.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);return value;}
var host=NewHost();BladeRootWireProbe? wire=null;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootEndurance:true);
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
void AttachHeartbeat(){pendingHeartbeat=0;pendingResource=null;host.BeforeMobileMetricHeartbeatForTest=id=>{FlushHeartbeat();var held=owners[id];pendingHeartbeat=id;pendingResource=held.Registry.CaptureMetric(held.Handle).Resources;};
host.AfterLifecycleTickBoundaryForTest=FlushHeartbeat;}
AttachHeartbeat();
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
 File.WriteAllLines(Path.Combine(output,label+"-wire.jsonl"),wire.Observations.Where(p=>p.Packet.Opcode is 102 or 2700 or 2701 or 2702 or 2703 or 187 or 188 or 193 or 194 or 195 or 176 or 197 or 47 or 49 or 98 or 100 or 2961 or 417 or 2967 or 2968 or 2969)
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
StoredMobileTumoCast Cast(int display,int gs,uint weapon,int cost,bool gas,bool cancel=false,bool cancelAfterPrimary=false)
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
   string path=Path.Combine(output,"pending2336");Directory.CreateDirectory(path);foreach(var file in Directory.GetFiles(activeSave,"*.json"))File.Copy(file,Path.Combine(path,Path.GetFileName(file)));
  }
  var pos=client.RepeatedPath!.Motion.Position;
  Check(client.RequestRepeatedPath(new(pos.X+.35f,0,pos.Z)),"actual47 cancellation "+display);
 }
 if(cancelAfterPrimary)
 {
  Until(()=>Ledger().Casts.Count==ordinal+1&&Ledger().Casts[^1].RootImpact is not null&&Ledger().Casts[^1].QiongtuSubskill is{Status:"pending"},"actual root hit and durable pending child before movement");
  lock(Gate()){string path=Path.Combine(output,"pending2336-after-primary");Directory.CreateDirectory(path);foreach(var file in Directory.GetFiles(activeSave,"*.json"))File.Copy(file,Path.Combine(path,Path.GetFileName(file)));}
  var pos=client.RepeatedPath!.Motion.Position;Check(client.RequestRepeatedPath(new(pos.X+.35f,0,pos.Z)),"actual47 cancellation after root before child");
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
 Check(receipt.SourceSkillId==2336&&receipt.ConfigurationDigest is{Length:64}&&Ledger().QiongtuPolicyId==MobileQiongtuRootContract.PolicyId&&Ledger().QiongtuPolicySha256==MobileQiongtuRootContract.Sha256&&Ledger().QiongtuPolicyFirstSequence==Ledger().Casts.First(c=>c.SourceSkillId==2336).Sequence&&Ledger().PlayerWeaponSkillPolicyId is null&&Ledger().PlayerSkillExtensionPolicyId is null&&Ledger().PlayerSkillBatch2PolicyId is null,"exact2336 activation without prior19/20/21 markers "+display);
 var stop=MobileWorldCodec.DecodeSpellStop(new(197,packets.Single(p=>p.Opcode==197).Payload));
 Check(stop.SpellSerial==receipt.Serial&&stop.InstanceId==response.InstanceId&&stop.IsCanceled==(cancel||cancelAfterPrimary),"real197 exact root terminal "+display);
 if(cancel||cancelAfterPrimary)
 {
  Check(receipt.Status=="cancelled"&&receipt.FollowupImpact is null&&MobileBladeRootCombatPolicy.Impacts(receipt).Count()==(receipt.RootImpact is null?0:1),"movement cancellation terminal without invented followup "+display);
  var ordered=observed.Where(p=>p.Upload&&p.Packet.Opcode==47||!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 195 or 176 or 197).OrderBy(p=>p.Timestamp).ToArray();
  int stageCount=ordered.Count(p=>!p.Upload&&p.Packet.Opcode==195),hurtCount=ordered.Count(p=>!p.Upload&&p.Packet.Opcode==176);
  Check(ordered.Count(p=>p.Upload&&p.Packet.Opcode==47)==1&&stageCount==hurtCount&&stageCount==(receipt.RootImpact is null?0:1),"cancellation trace has exactly receipt-backed primary count "+display);
  Check(gs==2336&&(cancelAfterPrimary?stageCount==1&&hurtCount==1:stageCount==0&&hurtCount==0),"movement cancellation preserves exactly the already committed primary and blocks child");
  Console.WriteLine("CANCEL_TIMELINE "+Json(new{display,gs,receipt.Serial,timing=stageCount==0?"before_primary":"after_committed_primary",events=ordered.Select(p=>new{p.Upload,p.Packet.Opcode,p.Timestamp}).ToArray(),clockFrequency=Stopwatch.Frequency}));
  Until(()=>Actual().Queue.LastToken>cancelToken&&ActualIdle()&&client.RepeatedPath is{ActiveOperation:null,CanClick:true,Motion.Moving:false}&&client.MovementWritesCompleted,"cancelled47 plus actual49 stop token and full movement completion");
  long observeUntil=Environment.TickCount64+1400;Until(()=>Environment.TickCount64>=observeUntil,"post197 cancellation observation beyond original42 primary/stop schedule");
  long terminal=ordered.Single(p=>!p.Upload&&p.Packet.Opcode==197).Timestamp;
  Check(!Since(begin).Any(p=>!p.Upload&&p.Timestamp>terminal&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 195 or 176),"no delayed primary or damage after cancellation197 "+display);
 }
 else
 {
  var impacts=MobileBladeRootCombatPolicy.Impacts(receipt);
  if(gs==2336)Check(receipt.Status=="resolved"&&receipt.RootImpact is not null&&receipt.QiongtuSubskill is{Status:"not-eligible" or "not-selected" or "resolved"}&&
    (receipt.QiongtuSubskill.Status=="resolved"?receipt.FollowupImpact is not null&&impacts.Count==2:receipt.FollowupImpact is null&&impacts.Count==1),
    "NEW Qiongtu child transaction resolves or records a sealed skip "+display);
  else Check(receipt.Status=="resolved"&&receipt.RootImpact is not null&&receipt.FollowupImpact is null&&impacts.Count==1,"single primary remains for unrelated skill "+display);
  var orderedOps=new List<ushort>{188,193,194,195};orderedOps.AddRange(Enumerable.Repeat((ushort)176,impacts.Count));orderedOps.Add(197);
  Check(packets.Where(p=>p.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Opcode).SequenceEqual(orderedOps),"ordered real stages with receipt-backed child impact "+display);
  var stage=MobileWorldCodec.DecodeSpellStage(new(195,packets.Single(p=>p.Opcode==195).Payload));
  var hurt=MobileWorldCodec.DecodeUnitHurt(new(176,packets.First(p=>p.Opcode==176).Payload));
  var impact=receipt.RootImpact!;var trace=impact.Trace;
  Check(stage.SpellId==display&&stage.SpellSerial==receipt.Serial&&hurt.SpellId==display&&hurt.Target==Target().Guid&&hurt.Attacker==client.HeroGuid&&hurt.Damage==trace.Damage&&hurt.FinalHp==trace.HpAfter,"public195/176 carries accepted root and committed damage "+display);
  // Independent consistency checks only. No duplicated settlement formula and
  // no call into Resolve() to manufacture a damage oracle.
  Check(receipt.PhysicalAttack is null&&trace.PhysicalAttack?.Snapshot==receipt.QiongtuSnapshot?.Stick&&trace.PhysicalAttack?.Snapshot.SourceInstanceId==8&&trace.PhysicalAttack?.Snapshot.Detail==5,"actual nullable producer snapshot with real source stick8 detail5 "+display);
  var liveHp=host.CaptureOrdinaryCreature(8,targetUid).ResourceState.Hp;
  Check(trace.SourceSkillId==gs&&trace.DisplaySkillId==display&&trace.HpBefore-trace.HpAfter==trace.Damage&&trace.Damage>=0&&trace.HpAfter>=0&&trace.HpAfter<=1440&&
    (gs==2336&&impacts[^1].Trace.HpAfter==0?receipt.QiongtuSubskill is{Status:"not-eligible"}:liveHp==impacts[^1].Trace.HpAfter),
    "independent HP conservation and actual target authority or recorded lethal skip "+display);
  var witnesses=packets.Where(p=>p.Opcode==2961).Select(p=>p.Json<MobileTumoDemoState>()).Where(s=>s.RootImpact is not null).ToArray();
  Check(witnesses.Length==impacts.Count&&witnesses[0].RootImpact!.DefinitionId==receipt.DefinitionId&&witnesses[0].RootImpact!.Damage==hurt.Damage&&witnesses[0].RootImpact!.HpAfter==hurt.FinalHp,"one witness per committed impact bound to actual176 "+display);
  Console.WriteLine("ROOT_EVIDENCE "+Json(new{display,gs,receipt.Status,receipt.GasCost,receipt.GasBefore,receipt.GasAfter,receipt.ManaCost,receipt.MpBefore,receipt.MpAfter,trace.Outcome,trace.Damage,trace.HpBefore,trace.HpAfter,trace.SeedBefore,trace.SeedAfter,trace.PhysicalAttack,trace.RawFactor}));
 }
 if(!cancel)
 {
  var trace=receipt.RootImpact!.Trace;var external=trace.PhysicalAttack!;
  Check(trace.Outcome=="miss"?trace.DrawCount==1&&external.ExternalDrawCount==0&&external.ExternalSeedAfter==external.ExternalSeedBefore:trace.DrawCount==3&&external.ExternalDrawCount==0&&external.ExternalSeedAfter==external.ExternalSeedBefore,"independent probability/external stream draw budgets "+display);
  var rootState=host.Store.State.MobileBladeRootCombats![character];Check(rootState.ProbabilitySeed==trace.SeedAfter&&rootState.ExternalSeed==external.ExternalSeedAfter,"committed two RNG stream endpoints "+display);
 }
 Replay(request);return receipt;
}
void NewCharacter()
{
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="新技"+Guid.NewGuid().ToString("N")[..6],AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"ordinary fresh character creation");character=created.CharacterId;
 Check(Ledger().PlayerSkillExtensionPolicyId is null&&Ledger().PlayerSkillExtensionSha256 is null&&Ledger().PlayerSkillBatch2PolicyId is null&&Ledger().PlayerWeaponSkillPolicyId is null&&Ledger().Gas==10&&ResourcesForStored().Mp==100,"fresh grants unchanged and no extension activation");
 Enter(true);Check(client.BladeRootEnduranceState!.ActionCatalogVersion==MobileBladeRootCombatContract.ActionCatalogVersion&&client.BladeRootEnduranceState.Definitions!.Any(d=>d.SourceSkillId==2336),"current wire catalog includes the sourced Qiongtu definition");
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
try
{
 Check(BladeRootEnduranceDefinitions.Catalog18All.Count==13&&BladeRootCombatDefinitions.Catalog18All.Count==13,"frozen old13 definition counts");
 Console.WriteLine("LEGACY_HASHES "+Json(new{MobileBladeRootCombatPolicy.Hash,MobileBladeRootCombatPolicy.FieldHash,MobileBladeRootCombatPolicy.EnduranceHash,definitions=BladeRootEnduranceDefinitions.Catalog18All}));
 host.StartAsync().GetAwaiter().GetResult();
 wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"actual loopback TCP via transparent observer");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.PlayerRootCatalogVersion==MobileBladeRootCombatContract.ActionCatalogVersion,"current root catalog authentication");NewCharacter();
 Equip(1001);RejectWire(11802,MobileLuohanRootContract.WeaponRequiredError);
 Equip(1006);RejectWire(11802,MobileLuohanRootContract.WeaponRequiredError);
 Check(Ledger().QiongtuPolicyId is null,"wrong blade or spear cannot activate2336 marker");
 var hit=Cast(11802,2336,1009,1,false);
 Check(hit.QiongtuSnapshot is{Attributes:{Strength:10,RootBone:10,Dexterity:10,Energy:10,Observe:10}}&&hit.RootImpact!.Trace.RawFactor==215&&hit.RootImpact.Trace.Damage==36&&hit.RootImpact.Trace.HpBefore==144&&hit.RootImpact.Trace.HpAfter==108&&hit.QiongtuSubskill is{Status:"resolved"}&&hit.FollowupImpact?.Trace.Damage==7&&hit.FollowupImpact.Trace.HpAfter==101,"opt-in NEW cap keeps exact source raw factor and executes nonlethal child on real source target");
 var cancelled=Cast(11802,2336,1009,1,false,cancelAfterPrimary:true);
 Check(cancelled.Status=="cancelled"&&cancelled.RootImpact?.Trace is{Damage:36,HpAfter:65}&&cancelled.QiongtuSubskill is{Status:"terminated"}&&cancelled.FollowupImpact is null,"real movement cancels pending child after preserving durable primary receipt");
 string coldSave=Path.Combine(output,"pending2336-after-primary");
 var coldHost=new BusinessServer(new(business,coldSave,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));
 try
 {
 using var coldClient=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootEndurance:true);
  coldHost.StartAsync().GetAwaiter().GetResult();using var coldWire=new BladeRootWireProbe(coldHost.Port);
  Check(coldClient.ConnectAsync("127.0.0.1",coldWire.Port).GetAwaiter().GetResult(),"cold-copy actual loopback TCP reconnect");
  string rid=coldClient.SendControl(Op.AuthLogin,new AuthRequest{Username=username,Password=password});AuthResult? login=null;
  long coldDeadline=Environment.TickCount64+20000,last=Stopwatch.GetTimestamp();
  while(login is null&&Environment.TickCount64<coldDeadline){long now=Stopwatch.GetTimestamp();coldClient.Pump();coldClient.AdvanceRepeated(Stopwatch.GetElapsedTime(last,now).TotalSeconds);last=now;while(coldClient.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==rid)login=(AuthResult)reply.Value;Thread.Sleep(2);}
  Check(login is{Success:true},"cold-recovery account login over TCP");
  rid=coldClient.SendControl(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character});ActionResult? selected=null;last=Stopwatch.GetTimestamp();
  while(selected is null&&Environment.TickCount64<coldDeadline){long now=Stopwatch.GetTimestamp();coldClient.Pump();coldClient.AdvanceRepeated(Stopwatch.GetElapsedTime(last,now).TotalSeconds);last=now;while(coldClient.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==rid)selected=(ActionResult)reply.Value;Thread.Sleep(2);}
  Check(selected is{Success:true},"cold-recovery same character selection over TCP");
  while(coldClient.Phase!=MobileBootstrapPhase.Loading&&coldClient.Phase is not (MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)&&Environment.TickCount64<coldDeadline){long now=Stopwatch.GetTimestamp();coldClient.Pump();coldClient.AdvanceRepeated(Stopwatch.GetElapsedTime(last,now).TotalSeconds);last=now;Thread.Sleep(2);}
  Check(coldClient.Phase==MobileBootstrapPhase.Loading&&coldClient.CompleteMapLoad(coldClient.ScopeEpoch),"cold-recovery actual map load start");
  while(coldClient.Phase!=MobileBootstrapPhase.InMap&&coldClient.Phase is not (MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)&&Environment.TickCount64<coldDeadline){long now=Stopwatch.GetTimestamp();coldClient.Pump();coldClient.AdvanceRepeated(Stopwatch.GetElapsedTime(last,now).TotalSeconds);last=now;Thread.Sleep(2);}
  Check(coldClient.Phase==MobileBootstrapPhase.InMap,"cold-recovery actual map admission");
  long terminalDeadline=Environment.TickCount64+10000;
  while(Environment.TickCount64<terminalDeadline&&coldHost.Store.State.MobileTumoCasts![character].Casts[^1].Status=="pending"){coldClient.Pump();Thread.Sleep(2);}
  var recovered=coldHost.Store.State.MobileTumoCasts![character].Casts[^1];
  Check(recovered.Status=="cancelled"&&recovered.RootImpact?.Trace is{Damage:36,HpAfter:65}&&recovered.QiongtuSubskill is{Status:"terminated"}&&recovered.FollowupImpact is null,"cold Host/TCP recovery terminates persisted pending child without replaying either impact");
 }
 finally{coldHost.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,checks,sourceSkills=new[]{2336},displaySkills=new[]{11802},primaryOnly=false,secondaryDispatched=true,transport="actual BusinessServer loopback TCP production client; includes duplicate replay, movement cancellation, and copied-save cold Host/TCP recovery",testSubstitutes="none for production state, clock, resource, arithmetic or transport; reflection used only by the inherited driver to inspect live owner/speed and advance client issued-serial bookkeeping for negative requests bypassing local preflight; Host and incoming frames are never substituted",damageOracle="HP conservation and actual committed target/wire agreement; not independent mathematical fidelity proof",actualSourceIdleMpSteps=sourceMpSteps,originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true}));
 Console.WriteLine($"FINALPASS QIONGTU_TCP {checks} real TCP NEW capped primary/child, duplicate, cancel and cold recovery");
}
catch(Exception ex)
{
 Directory.CreateDirectory(output);CaptureWire("failure");File.WriteAllText(Path.Combine(output,"failure.txt"),ex.ToString());
 Console.WriteLine("FAILURE_STATE "+Json(new{phase=client.Phase.ToString(),client.Failure,client.BladeRootEnduranceError,state=client.BladeRootEnduranceState,medicine=client.RootMedicine,casts=character==0?null:Ledger()}));throw;
}
finally{AppDomain.CurrentDomain.FirstChanceException-=observedError;client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{wire?.Dispose();}}
internal sealed class HostDisposer(BusinessServer host):IDisposable {public BusinessServer Host=>host;public void Dispose()=>host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
