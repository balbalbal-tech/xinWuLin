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
string activeSave=save; (string Path,long Sequence,int Mp,int Gas,string Rng)? pendingCopy=null;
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
   string path=Path.Combine(output,"pending2337");Directory.CreateDirectory(path);foreach(var file in Directory.GetFiles(activeSave,"*.json"))File.Copy(file,Path.Combine(path,Path.GetFileName(file)));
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
 Check(receipt.SourceSkillId==2337&&receipt.ConfigurationDigest is{Length:64}&&Ledger().GunsaoPolicyId==MobileGunsaoRootContract.PolicyId&&Ledger().GunsaoPolicySha256==MobileGunsaoRootContract.Sha256&&Ledger().GunsaoPolicyFirstSequence==Ledger().Casts.First(c=>c.SourceSkillId==2337).Sequence&&Ledger().PlayerWeaponSkillPolicyId is null&&Ledger().PlayerSkillExtensionPolicyId is null&&Ledger().PlayerSkillBatch2PolicyId is null,"exact2337 activation without prior19/20/21 markers "+display);
 var stop=MobileWorldCodec.DecodeSpellStop(new(197,packets.Single(p=>p.Opcode==197).Payload));
 Check(stop.SpellSerial==receipt.Serial&&stop.InstanceId==response.InstanceId&&stop.IsCanceled==cancel,"real197 exact root terminal "+display);
 if(cancel)
 {
  Check(receipt.Status=="cancelled"&&receipt.FollowupImpact is null&&MobileBladeRootCombatPolicy.Impacts(receipt).Count()==(receipt.RootImpact is null?0:1),"movement cancellation terminal without invented followup "+display);
  var ordered=observed.Where(p=>p.Upload&&p.Packet.Opcode==47||!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 195 or 176 or 197).OrderBy(p=>p.Timestamp).ToArray();
  int stageCount=ordered.Count(p=>!p.Upload&&p.Packet.Opcode==195),hurtCount=ordered.Count(p=>!p.Upload&&p.Packet.Opcode==176);
  Check(ordered.Count(p=>p.Upload&&p.Packet.Opcode==47)==1&&stageCount==hurtCount&&stageCount==(receipt.RootImpact is null?0:1),"cancellation trace has exactly receipt-backed primary count "+display);
  Check(gs==2337&&stageCount==0&&hurtCount==0,"nonzero-channel weapon cancellation before primary produces no195 or176");
  Console.WriteLine("CANCEL_TIMELINE "+Json(new{display,gs,receipt.Serial,timing=stageCount==0?"before_primary":"after_committed_primary",events=ordered.Select(p=>new{p.Upload,p.Packet.Opcode,p.Timestamp}).ToArray(),clockFrequency=Stopwatch.Frequency}));
  Until(()=>Actual().Queue.LastToken>cancelToken&&ActualIdle()&&client.RepeatedPath is{ActiveOperation:null,CanClick:true,Motion.Moving:false}&&client.MovementWritesCompleted,"cancelled47 plus actual49 stop token and full movement completion");
  long observeUntil=Environment.TickCount64+1400;Until(()=>Environment.TickCount64>=observeUntil,"post197 cancellation observation beyond original42 primary/stop schedule");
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
  Check(receipt.PhysicalAttack is null&&trace.PhysicalAttack?.Snapshot==receipt.GunsaoSnapshot?.Stick&&trace.PhysicalAttack?.Snapshot.SourceInstanceId==8&&trace.PhysicalAttack?.Snapshot.Detail==5,"actual nullable producer snapshot with real source stick8 detail5 "+display);
  Check(trace.SourceSkillId==gs&&trace.DisplaySkillId==display&&trace.HpBefore-trace.HpAfter==trace.Damage&&trace.Damage>=0&&trace.HpAfter>=0&&trace.HpAfter<=1440&&host.CaptureOrdinaryCreature(8,targetUid).ResourceState.Hp==trace.HpAfter,"independent HP conservation and actual target authority "+display);
  var witnesses=packets.Where(p=>p.Opcode==2961).Select(p=>p.Json<MobileTumoDemoState>()).Where(s=>s.RootImpact is not null).ToArray();
  Check(witnesses.Length==1&&witnesses[0].RootImpact!.DefinitionId==receipt.DefinitionId&&witnesses[0].RootImpact!.Damage==hurt.Damage&&witnesses[0].RootImpact!.HpAfter==hurt.FinalHp,"one witness bound to actual176 "+display);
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
void RejectOldHandshake(int version)
{
 using var old=new GameConnection();Check(old.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"legacy handshake TCP "+version);
 old.SendAsync(Op.AuthRegister,new AuthRequest{RequestId="catalog-"+version,Username="old"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N"),BladeRootEndurance=true,MultiCornerPath=true,PlayerRootCatalogVersion=version}).GetAwaiter().GetResult();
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
 MobileTumoDemoState Swap(string digest)=>captured with{Definitions=captured.Definitions!.Select(d=>d.SourceSkillId==2337?d with{ConfigurationDigest=digest}:d).ToArray()};
 MobileTumoDemoState SwapBawang(string digest)=>captured with{Definitions=captured.Definitions!.Select(d=>d.SourceSkillId==107?d with{ConfigurationDigest=digest}:d).ToArray()};
 Check(Live(captured),"receiver actual captured2961 live control accepted");
 Check(!Live(SwapBawang(MobileBawangRootContract.Sha256))&&!Live(SwapBawang(new string('A',64))),"actual live2961 also rejects Bawang known-other-world and forged hash");
 Check(!Live(Swap(MobileGunsaoRootContract.Sha256))&&!Live(Swap(new string('A',64))),"receiver live rejects other known world and forged64hex");
 string request=client.SendControl(Op.CharacterLeave,new EmptyRequest());
 Check(client.Phase==MobileBootstrapPhase.Leaving&&prefix.GetValue(client) is not null,"actual CharacterLeave creates production retired prefix before Pump");
 bool Drain(MobileTumoDemoState state)=>(bool)retired.Invoke(client,[new Jianxia2.Shared.Packet(MobileTumoDemoOp.State,WireJson.Encode(state))])!;
 object held=prefix.GetValue(client)!;
 var legal=captured with{RequestId=""};
 Check(Drain(legal)&&ReferenceEquals(held,prefix.GetValue(client)),"retired receiver same-world real2961 control leaves prefix unchanged");
 Check(!Drain(Swap(MobileGunsaoRootContract.Sha256) with{RequestId=""})&&ReferenceEquals(held,prefix.GetValue(client)),"retired receiver known foreign-world digest rejected unchanged");
 Check(!Drain(Swap(new string('A',64)) with{RequestId=""})&&ReferenceEquals(held,prefix.GetValue(client)),"retired receiver arbitrary64hex rejected unchanged");
 Check(!Drain(SwapBawang(MobileBawangRootContract.Sha256) with{RequestId=""})&&ReferenceEquals(held,prefix.GetValue(client)),"actual retired2961 also rejects Bawang known-other-world with held prefix unchanged");
 Check(!Drain(SwapBawang(new string('A',64)) with{RequestId=""})&&ReferenceEquals(held,prefix.GetValue(client)),"actual retired2961 also rejects forged Bawang digest with held prefix unchanged");
 ActionResult? reply=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var v))if(v.RequestId==request)reply=(ActionResult)v.Value;return reply is not null;},"real leave reply after receiver negatives");
 Check(reply!.Success,"actual leave completes after isolated receiver negatives");
}


void VerifyActualQiCoexistence()
{
 Refresh();int originalCount=Ledger().Casts.Count;string prefix=Json(Ledger().Casts.ToArray());
 string gunsaoMarker=Json(new{Ledger().GunsaoPolicyId,Ledger().GunsaoPolicySha256,Ledger().GunsaoPolicyFirstSequence});
 string legacyQi=Json(new{Owner=host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character)});
 Check(host.Store.State.MobileAggregatedQiExtensions?.GetValueOrDefault(character) is null,"same actual Gunsao role has no v4 Qi owner before original Meihua");
 StoredMobileTumoCast BawangCast()
 {
  Equip(1005);Refresh();Until(()=>client.CanCastBladeRootEndurance(Target(),11793),"same-role exact Bawang v3 ready");
  string qiBefore=Json(new{Legacy=host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character),V4=host.Store.State.MobileAggregatedQiExtensions?.GetValueOrDefault(character)});
  int beforeCount=Ledger().Casts.Count,mp,credits,gas;lock(Gate()){mp=Resources().Mp;credits=sourceMpCredits.GetValueOrDefault(character);gas=Ledger().Gas!.Value;}
  string acceptedPrefix=Json(Ledger().Casts.ToArray());int start=wire!.Observations.Count;
  Check(client.TryCastBladeRootEndurance(Target(),11793),"same-role actual Bawang187 after real1005 equipment");
  Until(()=>Ledger().Casts.Count==beforeCount+1&&Ledger().Casts[^1].Status=="resolved"&&!client.BladeRootEndurancePending,"same-role actual Bawang terminal");
  var done=Ledger().Casts[^1];Until(()=>Since(start).Any(p=>!p.Upload&&p.Packet.Opcode==197&&MobileWorldCodec.DecodeSpellStop(new(197,p.Packet.Payload)).SpellSerial==done.Serial),"same-role Bawang actual197");
  var packets=Since(start).Where(p=>!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Packet).ToArray();
  Check(packets.Select(p=>p.Opcode).SequenceEqual(new ushort[]{188,193,194,195,176,197}),"same-role Bawang ordered actual owner188 stages damage stop");
  Check(done.DefinitionId=="gs107-mobile11793-l1-root-primary-recovery-v3"&&done.SourceSkillId==107&&done.DisplaySkillId==11793&&done.BawangSnapshot?.Glove.SourceInstanceId==2&&done.GunsaoSnapshot is null&&done.JingangSnapshot is null&&done.MeihuaSnapshot is null&&done.AggregatedQiExtension is null,"same-role Bawang exact own v3 identity snapshot no foreign root stamp");
  lock(Gate())Check(done.ManaCost==4&&done.MpBefore==mp&&done.MpAfter==mp-4&&Resources().Mp==mp-4+sourceMpCredits.GetValueOrDefault(character)-credits&&Ledger().Gas==gas,"same-role Bawang exact MP4 Gas unchanged actual idle credits separate");
  var trace=done.RootImpact!.Trace;var hurt=MobileWorldCodec.DecodeUnitHurt(new(176,packets.Single(p=>p.Opcode==176).Payload));
  Check(trace.PhysicalAttack?.Snapshot==done.BawangSnapshot!.Glove&&trace.SourceSkillId==107&&hurt.SpellId==11793&&hurt.Target==Target().Guid&&hurt.Damage==trace.Damage&&hurt.FinalHp==trace.HpAfter&&trace.HpBefore-trace.HpAfter==trace.Damage,"same-role Bawang actual176 committed own source trace and HP conservation");
  Check(trace.Outcome=="miss"?trace.RawFactor is null:trace.PhysicalAttack!.SampledAttack is int sampled&&trace.RawFactor==sampled*180/100,"same-role Bawang original X180 uses actual normal-attack sample not fixed damage");
  Check(Json(new{Legacy=host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character),V4=host.Store.State.MobileAggregatedQiExtensions?.GetValueOrDefault(character)})==qiBefore,"same-role Bawang never credits or debits legacy or v4 Qi");
  Check(Json(Ledger().Casts.Take(beforeCount).ToArray())==acceptedPrefix&&Json(new{Ledger().GunsaoPolicyId,Ledger().GunsaoPolicySha256,Ledger().GunsaoPolicyFirstSequence})==gunsaoMarker,"same-role Bawang preserves entire prior prefix and Gunsao firstmarker");
  Check(Ledger().BawangPolicyId==MobileBawangRootContract.PolicyId&&Ledger().BawangPolicySha256==MobileBawangRootContract.Sha256&&Ledger().BawangPolicyFirstSequence==Ledger().Casts.First(c=>c.SourceSkillId==107).Sequence&&Ledger().BawangValuePolicySha256==MobileBawangRootContract.ValueSha256,"same-role Bawang distinct first wholecommit policy and value marker");
  Console.WriteLine("ACTUAL_JOINT36_BAWANG_RECEIPT "+Json(new{done.Sequence,done.DefinitionId,done.MpBefore,done.MpAfter,done.BawangSnapshot,trace,qiBefore}));return done;
 }
 BawangCast();string bawangMarker=Json(new{Ledger().BawangPolicyId,Ledger().BawangPolicySha256,Ledger().BawangPolicyFirstSequence,Ledger().BawangValuePolicySha256,Ledger().BawangValuePolicyFirstSequence});
 StoredMobileTumoCast QiCast(int display)
 {
  Equip(1005);Refresh();Until(()=>client.CanCastBladeRootEndurance(Target(),display),"actual same-role Qi preflight "+display);
  int beforeCount=Ledger().Casts.Count,mp,credits,gas;lock(Gate()){mp=Resources().Mp;credits=sourceMpCredits.GetValueOrDefault(character);gas=Ledger().Gas!.Value;}
  int start=wire!.Observations.Count;bool jingang=display==11065;
  Check(client.TryCastBladeRootEndurance(Target(),display),"actual same-role2374 or2376 187 "+display);
  Until(()=>Ledger().Casts.Count==beforeCount+1&&Ledger().Casts[^1].Status=="resolved"&&!client.BladeRootEndurancePending,"same-role actual Qi resolved "+display);
  var done=Ledger().Casts[^1];Until(()=>Since(start).Any(p=>!p.Upload&&p.Packet.Opcode==197&&MobileWorldCodec.DecodeSpellStop(new(197,p.Packet.Payload)).SpellSerial==done.Serial),"same-role actual197 "+display);
  var packets=Since(start).Where(p=>!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Packet).ToArray();
  Check(packets.Select(p=>p.Opcode).SequenceEqual(new ushort[]{188,193,194,195,176,197}),"same-role actual ordered stages and hurt "+display);
  int cost=jingang?0:1;lock(Gate())Check(done.MpBefore-done.MpAfter==cost&&Resources().Mp==mp-cost+sourceMpCredits.GetValueOrDefault(character)-credits&&Ledger().Gas==gas,"same-role exact MP cost with source heartbeat separate and Gas unchanged "+display);
  var qi=host.Store.State.MobileAggregatedQiExtensions![character];
  Check(done.DefinitionId==(jingang?MobileAggregatedQiExtensionContract.JingangDefinitionId:MobileAggregatedQiExtensionContract.MeihuaDefinitionId)&&done.AggregatedQiExtension is not null&&done.GunsaoSnapshot is null&&done.BawangSnapshot is null&&done.AggregatedQi is null,"same-role exact v4 identity/stamp no foreign Gunsao witness "+display);
  if(jingang)
   Check(qi.Current==0&&done.JingangSnapshot is not null&&done.MeihuaSnapshot is null&&done.JingangCleanup is{SourcePhase:3,Ordinal:1,ElapsedFromAcceptanceMs:>=866},"same-role actual Jingang cost2 and authoritative Cleanup866");
  else Check(qi.Current==2&&done.MeihuaSnapshot is not null&&done.JingangSnapshot is null&&done.AggregatedQiExtension!.PrimaryGainSourceSkill==2377,"same-role actual Meihua initial1 plus source gain1 reaches2");
  var hurt=MobileWorldCodec.DecodeUnitHurt(new(176,packets.Single(p=>p.Opcode==176).Payload));
  Check(done.RootImpact is{} impact&&hurt.SpellId==display&&hurt.Target==Target().Guid&&hurt.Damage==impact.Trace.Damage&&hurt.FinalHp==impact.Trace.HpAfter,"same-role actual176 equals committed own-root HP "+display);
  Check(Json(Ledger().Casts.Take(originalCount).ToArray())==prefix&&Json(new{Ledger().GunsaoPolicyId,Ledger().GunsaoPolicySha256,Ledger().GunsaoPolicyFirstSequence})==gunsaoMarker,"same-role original Gunsao accepted prefix and first marker unchanged "+display);
  Console.WriteLine("ACTUAL_QI_CROSS_RECEIPT "+Json(new{display,done.Sequence,done.DefinitionId,done.MpBefore,done.MpAfter,done.AggregatedQiExtension,done.JingangCleanup,qi.Current,qi.Revision}));return done;
 }
 QiCast(11063);QiCast(11065);
 string v4=Json(host.Store.State.MobileAggregatedQiExtensions![character]);int count=Ledger().Casts.Count;string allBefore=Json(Ledger().Casts.ToArray());
 var back=Cast(11803,2337,1009,1,false);
 Check(Ledger().Casts.Count==count+1&&Json(Ledger().Casts.Take(count).ToArray())==allBefore&&back.GunsaoSnapshot is not null&&back.BawangSnapshot is null&&back.AggregatedQiExtension is null&&back.JingangSnapshot is null&&back.JingangCleanup is null&&back.MeihuaSnapshot is null,"same role actual1009 back2337 adds only own witness preserves all accepted prefix");
 Check(Json(host.Store.State.MobileAggregatedQiExtensions![character])==v4&&Json(new{Owner=host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character)})==legacyQi&&host.Store.State.MobileAggregatedQiExtensions[character].Current==0,"back2337 MP1 does not mutate v4 Qi owner receipts revision or legacy owner");
 BawangCast();Check(Json(new{Ledger().BawangPolicyId,Ledger().BawangPolicySha256,Ledger().BawangPolicyFirstSequence,Ledger().BawangValuePolicySha256,Ledger().BawangValuePolicyFirstSequence})==bawangMarker,"joint36 final Bawang keeps its original distinct first marker across Qi and Gunsao roots");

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
 Check(Ledger().PlayerSkillExtensionPolicyId is null&&Ledger().PlayerSkillExtensionSha256 is null&&Ledger().PlayerSkillBatch2PolicyId is null&&Ledger().PlayerWeaponSkillPolicyId is null&&Ledger().Gas==10&&ResourcesForStored().Mp==100,"fresh grants unchanged and no extension activation");
 Enter(true);Check(client.BladeRootEnduranceState!.ActionCatalogVersion==36&&client.BladeRootEnduranceState.Definitions!.Length==24&&client.BladeRootEnduranceState.Definitions!.Take(13).Select(d=>d.DefinitionId).SequenceEqual(BladeRootEnduranceDefinitions.Catalog18All.Select(d=>d.DefinitionId)),"wire catalog retains frozen13 prefix");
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
 Check(MobileBladeRootCombatPolicy.EnduranceHash=="00ce7a640820db434bd09332f1230f08bb7cf5e86a09aa69cfe3daab1ee52105"&&Json(BladeRootEnduranceDefinitions.All.Take(13).ToArray())==Json(BladeRootEnduranceDefinitions.Catalog18All),"independently frozen historical world50 hash and all13 exact runtime definitions unchanged");
 Console.WriteLine("LEGACY_HASHES "+Json(new{MobileBladeRootCombatPolicy.Hash,MobileBladeRootCombatPolicy.FieldHash,MobileBladeRootCombatPolicy.EnduranceHash,definitions=BladeRootEnduranceDefinitions.Catalog18All}));
 host.StartAsync().GetAwaiter().GetResult();foreach(int version in new[]{0,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32,33,34,35})RejectOldHandshake(version);
 wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"actual loopback TCP via transparent observer");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.PlayerRootCatalogVersion==36,"ordinary authenticated combined catalog36 register");NewCharacter();
 Equip(1001);RejectWire(11803,MobileLuohanRootContract.WeaponRequiredError);
 Equip(1006);RejectWire(11803,MobileLuohanRootContract.WeaponRequiredError);
 Check(Ledger().GunsaoPolicyId is null,"wrong blade or spear cannot activate2337 marker");
 var hit=Cast(11803,2337,1009,1,false);
 Check(hit.GunsaoSnapshot is{Attributes:{Strength:10,RootBone:10,Dexterity:10,Energy:10,Observe:10}}&&hit.RootImpact!.Trace.RawFactor==80,"actual committed explicit five10 source terms, not injected constant damage");
 RetireEnemyEngagement();Cast(11803,2337,1009,1,false,true);
 Check(Ledger().Casts.Count==2&&Ledger().Gas==10&&Ledger().Casts.All(c=>c.MpBefore-c.MpAfter==1),"one primary and one cancelled2337 cost1MP each no Gas or source children");
 VerifyActualQiCoexistence();
 Equip(1001);Refresh();
 Check(client.EquipmentState!.Items.Count==5&&client.BladeRootEnduranceState!.Weapon!.Type==1001,"old blade still equip and qualify with exact five inventory");
 VerifyActualLiveAndRetiredWorldGate();
 var exact=Json(host.Store.State);CaptureWire("pre-cold");client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;host=NewHost();AttachHeartbeat();
 Check(Json(host.Store.State)==exact,"cold restart whole state, extension activation, resources, RNG and receipts unchanged");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"cold actual TCP");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"cold ordinary login");Enter(true);Refresh();
 Check(!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 176 or 188 or 193 or 194 or 195 or 197),"cold does not replay accepted or cancelled stages");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"cold leave");CaptureWire("cold");client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;
 var pending=pendingCopy??throw new Exception("actual pending copy absent");activeSave=pending.Path;host=NewHost();AttachHeartbeat();host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);
 Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"actual pending cold TCP");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"actual pending cold login");Enter(true);Refresh();
 Until(()=>Ledger().Casts.Single(c=>c.Sequence==pending.Sequence).Status=="cancelled","actual pending cold explicitly terminates");var canceled=Ledger().Casts.Single(c=>c.Sequence==pending.Sequence);
 Check(canceled.Reason=="interrupted_scope_or_cold_load"&&canceled.RootImpact is null&&canceled.FollowupImpact is null&&canceled.MpBefore-canceled.MpAfter==1,"cold pending no resumed primary and original MP1 retained");
 Check(Resources().Mp==pending.Mp&&Ledger().Gas==pending.Gas&&Json(host.Store.State.MobileBladeRootCombats![character])==pending.Rng,"cold pending no refund or RNG advance");
 long pendingUntil=Environment.TickCount64+1300;Until(()=>Environment.TickCount64>=pendingUntil,"cold pending beyond stop934");
 Check(!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 176 or 188 or 193 or 194 or 195 or 197)&&client.EquipmentState!.Items.Count==5,"cold pending zero stage replay and exact five inventory");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"pending cold leave");CaptureWire("pending-cold");client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;
 for(int i=3;i<args.Length;i++)
 {
  string old=Path.GetFullPath(args[i]);string file=Path.Combine(old,"business-world.json"),marker=Path.Combine(old,"mobile-bootstrap-save.json");var a=File.ReadAllBytes(file);var b=File.ReadAllBytes(marker);var before=JsonSerializer.Deserialize<OnlineState>(a,BusinessStore.Json)!;
  Check(before.MobileTumoWorld!.Sha256==MobileBladeRootCombatPolicy.EnduranceHash&&before.MobileTumoCasts!.Values.All(l=>l.PlayerSkillBatch2PolicyId is null)&&before.Characters.Count>0,"historical fixture has no batch2 activation "+i);
  using var hold=new HostDisposer(new BusinessServer(new(business,old,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options)));
  Check(Json(hold.Host.Store.State)==Json(before),"historical cold entire semantic state unchanged "+i);hold.Host.DisposeAsync().AsTask().GetAwaiter().GetResult();
  Check(a.SequenceEqual(File.ReadAllBytes(file))&&b.SequenceEqual(File.ReadAllBytes(marker)),"historical save and marker byte-for-byte unchanged "+i);
 }
 File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,checks,sourceSkills=new[]{2337},displaySkills=new[]{11803},primaryOnly=true,secondaryDispatched=false,pendingColdFromActualAccepted188=true,transport="actual BusinessServer loopback TCP and production client; transparent packet observation",testSubstitutes="none for production state, clock, resource, arithmetic or transport; reflection used to inspect live owner/speed and advance client issued-serial bookkeeping for negative requests bypassing local preflight; Host and incoming frames are never substituted",damageOracle="HP conservation and actual committed target/wire agreement; not independent mathematical fidelity proof",actualSourceIdleMpSteps=sourceMpSteps,originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true}));
 Console.WriteLine($"FINALPASS GUNSAO_RECOVERY_TCP {checks} real TCP NEW selected primary2337 only");
}
catch(Exception ex)
{
 Directory.CreateDirectory(output);CaptureWire("failure");File.WriteAllText(Path.Combine(output,"failure.txt"),ex.ToString());
 Console.WriteLine("FAILURE_STATE "+Json(new{phase=client.Phase.ToString(),client.Failure,client.BladeRootEnduranceError,state=client.BladeRootEnduranceState,medicine=client.RootMedicine,casts=character==0?null:Ledger()}));throw;
}
finally{AppDomain.CurrentDomain.FirstChanceException-=observedError;client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{wire?.Dispose();}}
internal sealed class HostDisposer(BusinessServer host):IDisposable {public BusinessServer Host=>host;public void Dispose()=>host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
