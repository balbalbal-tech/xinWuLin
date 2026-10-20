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
if(args.Length is <3 or >5)throw new ArgumentException("source-root original-maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;uint character=0,targetUid=28732;bool cancelFocus=Environment.GetEnvironmentVariable("EXTENSION_FOCUS")=="cancel",mitigationFocus=Environment.GetEnvironmentVariable("EXTENSION_FOCUS")=="mitigation";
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
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootEndurance:true);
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
 File.WriteAllLines(Path.Combine(output,label+"-wire.jsonl"),wire.Observations.Where(p=>p.Packet.Opcode is 187 or 188 or 193 or 194 or 195 or 176 or 197 or 47 or 49 or 98 or 100 or 2961 or 417 or 2967 or 2968 or 2969)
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
 int ordinal=Ledger().Casts.Count,begin=wire!.Observations.Count,mp=Resources().Mp;int gasBefore=Ledger().Gas!.Value;ulong cancelToken=Actual().Queue.LastToken+1;
 Check(client.TryCastBladeRootEndurance(Target(),display),"actual187 "+display);
 if(cancel)
 {
  // Real movement request, not host time/state injection. Queue immediately
  // behind187. GS51 has a nonzero channel window; GS42 has zero
  // channel and can commit its only primary before movement is applied.
  var pos=client.RepeatedPath!.Motion.Position;
  Check(client.RequestRepeatedPath(new(pos.X+.35f,0,pos.Z)),"actual47 cancellation "+display);
 }
 Until(()=>Ledger().Casts.Count==ordinal+1&&Ledger().Casts[^1].Status!="pending"&&!client.BladeRootEndurancePending,"current root terminal "+display,15);
 var receipt=Ledger().Casts[^1];Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==197&&MobileWorldCodec.DecodeSpellStop(new(197,p.Packet.Payload)).SpellSerial==receipt.Serial),"wire197 flushed "+display);var observed=Since(begin);var packets=observed.Where(p=>!p.Upload&&PlayerPacket(p.Packet)).Select(p=>p.Packet).ToArray();
 Check(observed.Count(p=>p.Upload&&p.Packet.Opcode==187)==1,"one actual uploaded187 "+display);
 var request=observed.Single(p=>p.Upload&&p.Packet.Opcode==187).Packet;
 var response=MobileWorldCodec.DecodeSpellCastResponse(new(188,packets.Single(p=>p.Opcode==188).Payload));
 Check(response.Error==0&&response.SpellSerial==receipt.Serial&&response.InstanceId!=0&&receipt.SourceSkillId==gs&&receipt.DisplaySkillId==display,"accepted188 exact source identity "+display);
 Check(receipt.Requirement!.WeaponType==weapon&&receipt.MpBefore==mp&&receipt.MpAfter==mp-(gas?0:cost)&&Resources().Mp==receipt.MpAfter&&Ledger().Gas==gasBefore-(gas?cost:0),"exact independent resource debit "+display);
 Check(receipt.PlayerSkillExtensionSafe()&&Ledger().PlayerSkillExtensionPolicyId==MobilePlayerRootExtensionContract.PolicyId,"explicit extension activation only after acceptance "+display);
 var stop=MobileWorldCodec.DecodeSpellStop(new(197,packets.Single(p=>p.Opcode==197).Payload));
 Check(stop.SpellSerial==receipt.Serial&&stop.InstanceId==response.InstanceId&&stop.IsCanceled==cancel,"real197 exact root terminal "+display);
 if(cancel)
 {
  Check(receipt.Status=="cancelled"&&receipt.FollowupImpact is null,"movement cancellation terminal without invented followup "+display);
  var ordered=observed.Where(p=>p.Upload&&p.Packet.Opcode==47||!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 195 or 176 or 197).OrderBy(p=>p.Timestamp).ToArray();
  int stageCount=ordered.Count(p=>!p.Upload&&p.Packet.Opcode==195),hurtCount=ordered.Count(p=>!p.Upload&&p.Packet.Opcode==176);
  Check(ordered.Count(p=>p.Upload&&p.Packet.Opcode==47)==1&&stageCount==hurtCount&&stageCount==(receipt.RootImpact is null?0:1),"cancellation trace has exactly receipt-backed primary count "+display);
  if(gs==51)Check(stageCount==0,"nonzero-channel51 cancelled before primary, no damage");
  else
  {
   Check(gs==42&&stageCount<=1,"zero-channel42 cannot produce extra primary");
   if(stageCount==1)
   {
    var st=MobileWorldCodec.DecodeSpellStage(new(195,ordered.Single(p=>!p.Upload&&p.Packet.Opcode==195).Packet.Payload));
    var hurt=MobileWorldCodec.DecodeUnitHurt(new(176,ordered.Single(p=>!p.Upload&&p.Packet.Opcode==176).Packet.Payload));var trace=receipt.RootImpact!.Trace;
    Check(st.SpellSerial==receipt.Serial&&st.SpellId==display&&hurt.SpellId==display&&hurt.Attacker==client.HeroGuid&&hurt.Target==Target().Guid&&hurt.Damage==trace.Damage&&hurt.FinalHp==trace.HpAfter&&trace.HpBefore-trace.HpAfter==trace.Damage,"cancelled42 already-committed primary matches receipt, wire and HP conservation");
    Check(ordered.Single(p=>!p.Upload&&p.Packet.Opcode==195).Timestamp<ordered.Single(p=>!p.Upload&&p.Packet.Opcode==176).Timestamp&&ordered.Single(p=>!p.Upload&&p.Packet.Opcode==176).Timestamp<ordered.Single(p=>!p.Upload&&p.Packet.Opcode==197).Timestamp,"cancelled42 primary195 then176 strictly precede197");
   }
  }
  Console.WriteLine("CANCEL_TIMELINE "+Json(new{display,gs,receipt.Serial,timing=stageCount==0?"before_primary":"after_committed_primary",events=ordered.Select(p=>new{p.Upload,p.Packet.Opcode,p.Timestamp}).ToArray(),clockFrequency=Stopwatch.Frequency}));
  Until(()=>Actual().Queue.LastToken>cancelToken&&ActualIdle()&&client.RepeatedPath is{ActiveOperation:null,CanClick:true,Motion.Moving:false}&&client.MovementWritesCompleted,"cancelled47 plus actual49 stop token and full movement completion");
  long observeUntil=Environment.TickCount64+1400;Until(()=>Environment.TickCount64>=observeUntil,"post197 cancellation observation beyond original42 primary/stop schedule");
  long terminal=ordered.Single(p=>!p.Upload&&p.Packet.Opcode==197).Timestamp;
  Check(!Since(begin).Any(p=>!p.Upload&&p.Timestamp>terminal&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 195 or 176),"no delayed primary or damage after cancellation197 "+display);
 }
 else
 {
  Check(receipt.Status=="resolved"&&receipt.RootImpact is not null&&receipt.FollowupImpact is null,"one NEW primary without invented children "+display);
  Check(packets.Where(p=>p.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Opcode).SequenceEqual(new ushort[]{188,193,194,195,176,197}),"ordered real188-193-194-195-176-197 "+display);
  var stage=MobileWorldCodec.DecodeSpellStage(new(195,packets.Single(p=>p.Opcode==195).Payload));
  var hurt=MobileWorldCodec.DecodeUnitHurt(new(176,packets.Single(p=>p.Opcode==176).Payload));
  var impact=receipt.RootImpact!;var trace=impact.Trace;
  Check(stage.SpellId==display&&stage.SpellSerial==receipt.Serial&&hurt.SpellId==display&&hurt.Target==Target().Guid&&hurt.Attacker==client.HeroGuid&&hurt.Damage==trace.Damage&&hurt.FinalHp==trace.HpAfter,"public195/176 carries accepted root and committed damage "+display);
  // Independent consistency checks only. No duplicated settlement formula and
  // no call into Resolve() to manufacture a damage oracle.
  Check(trace.SourceSkillId==gs&&trace.DisplaySkillId==display&&trace.HpBefore-trace.HpAfter==trace.Damage&&trace.Damage>=0&&trace.HpAfter>=0&&trace.HpAfter<=1440&&host.CaptureOrdinaryCreature(8,targetUid).ResourceState.Hp==trace.HpAfter,"independent HP conservation and actual target authority "+display);
  var witnesses=packets.Where(p=>p.Opcode==2961).Select(p=>p.Json<MobileTumoDemoState>()).Where(s=>s.RootImpact is not null).ToArray();
  Check(witnesses.Length==1&&witnesses[0].RootImpact!.DefinitionId==receipt.DefinitionId&&witnesses[0].RootImpact!.Damage==hurt.Damage&&witnesses[0].RootImpact!.HpAfter==hurt.FinalHp,"one witness bound to actual176 "+display);
  Console.WriteLine("ROOT_EVIDENCE "+Json(new{display,gs,receipt.Status,receipt.GasCost,receipt.GasBefore,receipt.GasAfter,receipt.ManaCost,receipt.MpBefore,receipt.MpAfter,trace.Outcome,trace.Damage,trace.HpBefore,trace.HpAfter,trace.SeedBefore,trace.SeedAfter,trace.MagicAttack}));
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
StoredMobileSelfSupport? Support()=>host.Store.State.MobileMetricRecords[character].SelfSupport;
void RejectSupportBoundary(bool wrongTarget)
{
 Equip(1001);Refresh();Until(()=>client.CanCastSelfSupport,"self support ready for guard rejection");
 var motion=client.RepeatedPath!.Motion;var actual=Actual().State.Position;var position=wrongTarget?motion.Position:motion.Position with{X=(float)actual.X+1.05f,Z=(float)actual.Z};
 uint epoch=(uint)typeof(MobileBootstrapClient).GetField("_combatSpeedEpoch",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(client)!;
 var p=MobileWorldCodec.EncodeSpellCastRequest(new(11043,RawSerial(),wrongTarget?Target().Guid:client.HeroGuid,position,epoch,position,motion.Direction));
 string before=Json(Support()!);int mp=Resources().Mp,begin=wire!.Observations.Count;Send(new(187,p.Payload));
 string expected=wrongTarget?"support_self_target_required":"support_position";
 Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==2961&&p.Packet.Json<MobileTumoDemoState>().Code==expected),"actual self26 guard rejection "+expected);
 Check(Since(begin).Count(p=>!p.Upload&&p.Packet.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Packet.Payload)).Error!=0)==1&&Json(Support()!)==before&&Resources().Mp==mp&&!Since(begin).Any(p=>!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 193 or 194 or 195 or 176 or 197),"self26 guard no acceptance, debit or stages "+expected);Refresh();
}
void SupportCast(bool cancel)
{
 Equip(1001);Refresh();Until(()=>client.CanCastSelfSupport,"self support ready");int begin=wire!.Observations.Count,mp=Resources().Mp;ulong cancelToken=Actual().Queue.LastToken+1;
 Console.WriteLine("SUPPORT_PRE_ACCEPT "+Json(new{actualState=Actual().State,actualQueue=Actual().Queue,actualReady=Actual().Ready,local=client.RepeatedPath!.Motion.Position,canClick=client.RepeatedPath.CanClick,activeOperation=client.RepeatedPath.ActiveOperation,state=client.SelfSupportState,resources=Resources()}));
 Check(client.TryCastSelfSupport(),"actual187 self26");
 if(cancel)
 {
  Until(()=>{
   var r=Since(begin).Where(p=>!p.Upload&&p.Packet.Opcode==188).Select(p=>MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Packet.Payload))).FirstOrDefault();
   if(r is not null&&r.Error!=0)throw new Exception("self26 rejected before cancellation movement");
   return r is{Error:0,InstanceId:>0}&&Support()?.Casts.LastOrDefault() is{Status:"pending"};
  },"self26 accepted188 and durable pending before cancellation");
  var pos=client.RepeatedPath!.Motion.Position;Check(client.RequestRepeatedPath(new(pos.X+.35f,0,pos.Z)),"actual47 self26 cancellation");
 }
 Until(()=>{
  if(Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Packet.Payload)).Error!=0))
   throw new Exception("self26 rejected before acceptance: "+Json(Since(begin).Where(p=>!p.Upload&&p.Packet.Opcode==2961).Select(p=>p.Packet.Json<MobileTumoDemoState>().Code).ToArray()));
  return Support()?.Casts.LastOrDefault() is{Status:not "pending"}&&!client.SelfSupportPending&&!client.BladeRootEndurancePending;
 },"self26 terminal");
 var c=Support()!.Casts.Last();var packets=Since(begin).Where(p=>!p.Upload&&PlayerPacket(p.Packet)).Select(p=>p.Packet).ToArray();
 Check(c.MpBefore==mp&&c.MpAfter==mp-1&&Resources().Mp==mp-1,"self26 exact one MP accepted debit");
 Check(packets.Where(p=>p.Opcode is 188 or 193 or 194 or 195 or 197).Select(p=>p.Opcode).SequenceEqual(new ushort[]{188,193,194,195,197})&&!packets.Any(p=>p.Opcode==176),"self26 real stage chain without fabricated NPC176");
 foreach(var p in packets.Where(p=>p.Opcode is 193 or 194 or 195)){var st=MobileWorldCodec.DecodeSpellStage(new(p.Opcode,p.Payload));Check(st.Caster==client.HeroGuid&&st.Target==client.HeroGuid&&st.SpellId==11043&&st.SpellSerial==c.Serial,"self26 stage remains self-target "+p.Opcode);}
 var stop=MobileWorldCodec.DecodeSpellStop(new(197,packets.Single(p=>p.Opcode==197).Payload));Check(stop.IsCanceled==cancel&&c.Status==(cancel?"cancelled":"completed"),"self26 correct197 cancellation status");
 if(cancel){Until(()=>Actual().Queue.LastToken>cancelToken&&ActualIdle()&&client.RepeatedPath is{ActiveOperation:null,CanClick:true,Motion.Moving:false}&&client.MovementWritesCompleted,"self cancel47 plus actual49 stop token and full movement completion");Check(client.SelfSupportState!.ActiveUntilMs==0,"cancelled self26 not active");}
 else Check(client.SelfSupportState!.ActiveUntilMs==c.AcceptedMs+10000&&client.SelfSupportState.ReadyAtMs==c.AcceptedMs+60000,"self26 published bounded duration and cooldown");
 var request=Since(begin).Single(p=>p.Upload&&p.Packet.Opcode==187).Packet;string ledger=Json(Support()!);long deadline=client.SelfSupportState!.ReadyAtMs,active=client.SelfSupportState.ActiveUntilMs;
 Replay(request);Check(Json(Support()!)==ledger&&client.SelfSupportState.ReadyAtMs==deadline&&client.SelfSupportState.ActiveUntilMs==active,"self26 replay no ledger, duration or cooldown refresh");
 Refresh();var motion=client.RepeatedPath!.Motion;uint epoch=(uint)typeof(MobileBootstrapClient).GetField("_combatSpeedEpoch",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(client)!;
 var denied=MobileWorldCodec.EncodeSpellCastRequest(new(11043,RawSerial(),client.HeroGuid,motion.Position,epoch,motion.Position,motion.Direction));begin=wire.Observations.Count;Send(new(187,denied.Payload));
 Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Packet.Payload)).Error!=0),"self26 cooldown denied188");
 Check(Json(Support()!)==ledger&&Resources().Mp==mp-1&&!Since(begin).Any(p=>!p.Upload&&PlayerPacket(p.Packet)&&p.Packet.Opcode is 193 or 194 or 195 or 176 or 197),"self26 cooldown no extra debit or stages");Refresh();
}
void ActualSupportMitigation()
{
 // Source28732/1183 retaliates with source701/L2. This probe selects the
 // concrete raw8 vector and independently expects7. The written NEW spec
 // floors the reduction amount (1), not the remaining damage. No production
 // Reduce() call or copied arithmetic is used as an oracle.
 int begin=wire!.Observations.Count;bool engaged=false;
 for(int attempt=0;attempt<3&&!engaged;attempt++)
 {
  Refresh();Until(()=>client.CanCastBladeRootEndurance(Target(),1038),"old blade root ready for live support retaliation");int ordinal=Ledger().Casts.Count;
  Check(client.TryCastBladeRootEndurance(Target(),1038),"actual old1038 engages source monster under self26");
  Until(()=>Ledger().Casts.Count==ordinal+1&&Ledger().Casts[^1].Status!="pending"&&!client.BladeRootEndurancePending,"old blade root terminal");
  engaged=Ledger().Casts[^1].RootImpact?.Trace.Damage>0;
 }
 Check(engaged,"live source monster engagement without injected RNG");
 MobileRootEnemyCounterReceipt? receipt=null;
 Until(()=>{receipt=host.Store.State.MobileMetricRecords[character].RootEnemyCombat?.Counters.FirstOrDefault(c=>c.SelfSupport is not null&&c.Trace.RawDamage==8);return receipt is not null;},"actual source701 raw8 counter mitigated while26 active",8);
 var r=receipt!;
 Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==176&&MobileWorldCodec.DecodeUnitHurt(new(176,p.Packet.Payload)) is{} h&&h.Attacker==Target().Guid&&h.Target==client.HeroGuid&&h.FinalHp==r.HpAfter&&h.Damage==7),"actual monster-to-Hero176 carries7 damage");
 Check(r.Source.Uid==targetUid&&r.Source.PrototypeId==1183&&r.Trace.RawDamage==8&&r.AppliedDamage==7&&r.HpBefore-r.HpAfter==7&&r.SelfSupport!.AppliedDamage==7,"independent concrete8-to7 source damage vector and actual HP conservation");
 Console.WriteLine("SELF_SUPPORT_MITIGATION_EVIDENCE "+Json(r));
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
 Check(Ledger().PlayerSkillExtensionPolicyId is null&&Ledger().PlayerSkillExtensionSha256 is null&&Ledger().Gas==10&&ResourcesForStored().Mp==100,"fresh grants unchanged and no extension activation");
 Enter(true);Check(client.BladeRootEnduranceState!.ActionCatalogVersion>=19&&client.BladeRootEnduranceState.Definitions!.Take(13).Select(d=>d.DefinitionId).SequenceEqual(BladeRootEnduranceDefinitions.Catalog18All.Select(d=>d.DefinitionId)),"wire catalog retains frozen13 prefix");
 Equip(1001);var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} t&&client.IsBladeRootEnduranceTarget(t),"same known target");var npc=host.CaptureOrdinaryCreature(8,targetUid);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 StoredMobileMetricResources ResourcesForStored()=>host.Store.State.MobileMetricRecords[character].Resources;
}
try
{
 Check(BladeRootEnduranceDefinitions.Catalog18All.Count==13&&BladeRootCombatDefinitions.Catalog18All.Count==13,"frozen old13 definition counts");
 Check(MobileBladeRootCombatPolicy.EnduranceHash=="00ce7a640820db434bd09332f1230f08bb7cf5e86a09aa69cfe3daab1ee52105"&&Json(BladeRootEnduranceDefinitions.All.Take(13).ToArray())==Json(BladeRootEnduranceDefinitions.Catalog18All),"independently frozen historical world50 hash and all13 exact runtime definitions unchanged");
 Console.WriteLine("LEGACY_HASHES "+Json(new{MobileBladeRootCombatPolicy.Hash,MobileBladeRootCombatPolicy.FieldHash,MobileBladeRootCombatPolicy.EnduranceHash,definitions=BladeRootEnduranceDefinitions.Catalog18All}));
 host.StartAsync().GetAwaiter().GetResult();RejectOldHandshake(0);RejectOldHandshake(18);wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"actual loopback TCP via transparent observer");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});Check(auth.Success&&auth.PlayerRootCatalogVersion==19,"ordinary authenticated v19 register");NewCharacter();
 if(mitigationFocus){SupportCast(false);ActualSupportMitigation();}
 else {if(!cancelFocus){RejectSupportBoundary(false);RejectSupportBoundary(true);SupportCast(false);
 RejectWire(11076,MobileLuohanRootContract.WeaponRequiredError);RejectWire(11058,MobileLuohanRootContract.WeaponRequiredError);
 Cast(11076,42,1005,3,true);RejectWire(11076,MobileBladeCooldownContract.CooldownError);RetireEnemyEngagement();
 Cast(11076,42,1005,3,true);RetireEnemyEngagement();Cast(11076,42,1005,3,true);RetireEnemyEngagement();
 Until(()=>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()>=Ledger().Casts[^1].CooldownReadyAtMs,"Wuying expired before insufficient rejection");
 RejectWire(11076,MobileLuohanRootContract.GasInsufficientError);
 Cast(11058,51,1010,65,false);RetireEnemyEngagement();
 Until(()=>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()>=Ledger().Casts[^1].CooldownReadyAtMs,"Indra expired before insufficient rejection");
 RejectWire(11058,"mobile_tumo_mana_insufficient");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"ordinary leave first actor");NewCharacter();}
 Cast(11058,51,1010,65,false,true);Cast(11076,42,1005,3,true,true);SupportCast(true);}
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"ordinary leave before cold");
 var exact=Json(host.Store.State);CaptureWire("pre-cold");client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;host=NewHost();
 Check(Json(host.Store.State)==exact,"cold restart whole state, extension activation, resources, RNG and receipts unchanged");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"cold actual TCP");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"cold ordinary login");Enter(true);Refresh();
 Check(!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 176 or 188 or 193 or 194 or 195 or 197),"cold does not replay accepted or cancelled stages");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"cold leave");CaptureWire("cold");client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;
 for(int i=3;i<args.Length;i++)
 {
  string old=Path.GetFullPath(args[i]);string file=Path.Combine(old,"business-world.json"),marker=Path.Combine(old,"mobile-bootstrap-save.json");var a=File.ReadAllBytes(file);var b=File.ReadAllBytes(marker);var before=JsonSerializer.Deserialize<OnlineState>(a,BusinessStore.Json)!;
  Check(before.MobileMetricRecords.Values.All(m=>m.SelfSupport is null)&&before.MobileTumoWorld!.Sha256==MobileBladeRootCombatPolicy.EnduranceHash&&before.MobileTumoCasts!.Values.All(l=>l.PlayerSkillExtensionPolicyId is null)&&before.Characters.Count>0,"historical fixture no extension activation "+i);
  using var hold=new HostDisposer(new BusinessServer(new(business,old,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options)));
  Check(Json(hold.Host.Store.State)==Json(before),"historical cold entire semantic state unchanged "+i);hold.Host.DisposeAsync().AsTask().GetAwaiter().GetResult();
  Check(a.SequenceEqual(File.ReadAllBytes(file))&&b.SequenceEqual(File.ReadAllBytes(marker)),"historical save and marker byte-for-byte unchanged "+i);
 }
 File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,checks,cancelFocus,mitigationFocus,transport="actual BusinessServer loopback TCP and production client; transparent packet observation",testSubstitutes="none for production state, clock, resource, arithmetic or transport; reflection used to inspect live owner/speed and advance client issued-serial bookkeeping for negative requests bypassing local preflight; Host and incoming frames are never substituted",damageOracle="HP conservation and actual committed target/wire agreement; not independent mathematical fidelity proof",originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true}));
 Console.WriteLine($"FINALPASS {checks} real TCP cancelFocus={cancelFocus} mitigationFocus={mitigationFocus}");
}
catch(Exception ex)
{
 Directory.CreateDirectory(output);CaptureWire("failure");File.WriteAllText(Path.Combine(output,"failure.txt"),ex.ToString());
 Console.WriteLine("FAILURE_STATE "+Json(new{phase=client.Phase.ToString(),client.Failure,client.BladeRootEnduranceError,state=client.BladeRootEnduranceState,medicine=client.RootMedicine,casts=character==0?null:Ledger()}));throw;
}
finally{AppDomain.CurrentDomain.FirstChanceException-=observedError;client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{wire?.Dispose();}}
internal static class ReceiptChecks { internal static bool PlayerSkillExtensionSafe(this StoredMobileTumoCast c)=>c.SourceSkillId is 42 or 51&&c.ConfigurationDigest is{Length:64}; }
internal sealed class HostDisposer(BusinessServer host):IDisposable {public BusinessServer Host=>host;public void Dispose()=>host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
