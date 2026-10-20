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
int checks=0;uint character=0,targetUid=28732;
EventHandler<System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs> observedError=(_,e)=>
{
 if(e.Exception is InvalidDataException or InvalidOperationException or ProtocolException&&(e.Exception.Message.StartsWith("mobile_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("support_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("wuxiang_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("root_medicine_",StringComparison.Ordinal)))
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
long lastPump=Stopwatch.GetTimestamp();string username="wuxiang"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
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
New_OrdinaryObject Target()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10))??throw new Exception("known Enemy absent");
void Equip(uint type)
{
 var equipment=client.EquipmentState!;long seq=client.BladeRootEnduranceState!.StateSequence;
 if(equipment.Items.SingleOrDefault(i=>i.Storage==0&&i.Slot==10)?.TypeId==type)return;
 Check(client.RequestEquipment(equipment,equipment.Items.Single(i=>i.TypeId==type)),"actual98 equip "+type);
 Until(()=>!equipment.Busy&&client.BladeRootEnduranceState is{Weapon:{Approved:true} w}&&w.Type==type&&client.BladeRootEnduranceState.StateSequence>seq,"actual equipment qualification "+type);
}
void EngageActualNpc(string label)
{
 // Test precondition only: a queued source6 request or a natural miss does not
 // establish retaliation ownership. Never edit RNG, resources or source state.
 for(int attempt=0;attempt<8;attempt++)
 {
  Until(()=>client.CanCastBladeRootBasicAttack(Target()),"real source6 retry ready");
  int begin=wire!.Observations.Count;long before;
  lock(Gate())before=host.Store.State.MobileTumoCasts![character].Casts.LastOrDefault()?.Sequence??0;
  if(!client.TryCastBladeRootBasicAttack(Target()))throw new InvalidOperationException("fixture_source6_not_sent");
  Until(()=>wire.Observations.Skip(begin).Any(p=>!p.Upload&&p.Packet.Opcode==188),"actual source6 response188");
  var response=wire.Observations.Skip(begin).First(p=>!p.Upload&&p.Packet.Opcode==188);
  if(MobileWorldCodec.DecodeSpellCastResponse(new(188,response.Packet.Payload)).Error!=0)
    throw new InvalidOperationException("fixture_source6_188_rejected_not_engaged");
  Until(()=>{lock(Gate())return host.Store.State.MobileTumoCasts![character].Casts.LastOrDefault() is{} c&&c.Sequence>before&&c.Status=="resolved"&&!client.BladeRootEndurancePending;},"real source6 durable resolved");
  lock(Gate())
  {
   var cast=host.Store.State.MobileTumoCasts![character].Casts.Last();
   var trace=cast.RootImpact?.Trace??throw new InvalidOperationException("fixture_source6_no_collision");
   if(cast.SourceSkillId!=6||cast.MpBefore!=cast.MpAfter)throw new InvalidDataException("fixture_source6_identity_cost");
   Console.WriteLine($"ACTUAL_ENGAGEMENT attempt={attempt+1} damage={trace.Damage} outcome={trace.Outcome} seedBefore={trace.SeedBefore} seedAfter={trace.SeedAfter} draws={trace.DrawCount} MP={cast.MpBefore}->{cast.MpAfter}");
   if(trace.Damage>0){Check(true,label+" after accepted resolved positive damage");return;}
   if(trace.Outcome!="miss"||trace.HitDraw.Passed||trace.DrawCount!=1||trace.FactorDraw is not null||trace.Settlement is not null)
    throw new InvalidDataException("fixture_unexpected_zero_damage_outcome");
  }
 }
 throw new InvalidOperationException("fixture_eight_legitimate_misses_no_retaliation_owner");
}
NewMobileResourceState Resources(){lock(Gate()){var o=owners[character];return o.Registry.CaptureMetric(o.Handle).Resources;}}
string Json(object? value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
BladeRootWireProbe.Observation[] Since(int n)=>wire!.Observations.Skip(n).ToArray();
StoredMobileWuxiang? Shield(){lock(Gate())return host.Store.State.MobileMetricRecords[character].Wuxiang;}
void NewCharacter(bool westMap)
{
 var c=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="无相"+Guid.NewGuid().ToString("N")[..6],AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(c.Accepted&&c.Saved,"ordinary role created");character=c.CharacterId;Enter(true);
 Check(Resources().Mp==100&&Resources().MaxMp==110,"fresh ordinary Root MP100/110");
 if(westMap){var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);}
 Equip(1010);Refresh();Until(()=>client.CanCastWuxiang,"exact staff1010 self readiness");
}
void Send(Jianxia2.Shared.Packet p)=>client.Connection.SendPacketAsync(p).GetAwaiter().GetResult();
Jianxia2.Shared.Packet Raw(ObjGuid? target=null,float offset=0)
{
 var t=typeof(MobileBootstrapClient);var f=t.GetField("_tumoSerial",BindingFlags.Instance|BindingFlags.NonPublic)!;
 uint serial=checked((uint)f.GetValue(client)!+1);f.SetValue(client,serial);
 // Only outgoing negative-request bookkeeping. No Host/runtime/resource writes.
 t.GetField("_wuxiangLastSerial",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(client,serial);
 var p=client.RepeatedPath!.Motion.Position;var q=p with{X=p.X+offset};
 uint epoch=(uint)t.GetField("_combatSpeedEpoch",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(client)!;
 var packet=MobileWorldCodec.EncodeSpellCastRequest(new(11057,serial,target??client.HeroGuid,q,epoch,q,client.RepeatedPath.Motion.Direction));
 return new(packet.Opcode,packet.Payload);
}
void Reject(string reason,ObjGuid? target=null,float offset=0)
{
 string before=Json(Shield());int mp=Resources().Mp,start=wire!.Observations.Count;Send(Raw(target,offset));
 Until(()=>Since(start).Any(p=>!p.Upload&&p.Packet.Opcode==2961&&p.Packet.Json<MobileTumoDemoState>().Code==reason),reason);
 Check(Since(start).Count(p=>!p.Upload&&p.Packet.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Packet.Payload)).Error==1)==1,"one188 rejection "+reason);
 Check(!Since(start).Any(p=>!p.Upload&&p.Packet.Opcode is 193 or 194 or 195 or 197)&&Json(Shield())==before&&Resources().Mp==mp,"no debit/stage/ledger "+reason);
 Refresh();
}
void Cast(bool cancel)
{
 Until(()=>client.CanCastWuxiang,"ready before real53");int mp=Resources().Mp,start=wire!.Observations.Count;
 Check(client.TryCastWuxiang(),"typed self53 original187 issued");
 Until(()=>Shield()?.Casts.LastOrDefault()?.Phase==WuxiangPhase.Pending&&Since(start).Any(p=>!p.Upload&&p.Packet.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Packet.Payload)).Error==0),"accepted188 and durable pending53");
 if(cancel)
 {
  var path=client.RepeatedPath!;var pos=path.Motion.Position;
  Check(client.RequestRepeatedPath(new(pos.X+1,0,pos.Z)),"real47 after accepted188 to cancel53");
 }
 Until(()=>!client.WuxiangPending&&Shield()?.Casts.LastOrDefault()?.Phase!=WuxiangPhase.Pending,"53 terminal197");
 var cast=Shield()!.Casts.Last();Check(Resources().Mp==mp-100&&cast.After.Mp==mp-100,"exact100 MP charged once");
 var wireStages=Since(start).Where(p=>!p.Upload&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 197).ToArray();
 Check(wireStages.Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{188,193,194,195,197}),"exact original owner receipt sequence");
 var stop=MobileWorldCodec.DecodeSpellStop(new(197,wireStages[^1].Packet.Payload));Check(stop.IsCanceled==cancel,"terminal cancellation marker");
 Check(cast.Phase==(cancel?WuxiangPhase.Ended:WuxiangPhase.Active)&&(!cancel||cast.Reason=="movement"),"durable authoritative phase");
 Check(client.WuxiangVisualEvents.Count(e=>e.Serial==cast.Serial)==4,"only validated receipt visual events");
 if(cancel){Until(()=>ActualIdle()&&!client.RepeatedPath!.Motion.Moving&&client.MovementWritesCompleted,"cancel path actually stopped");Refresh();}
 else
 {
  Until(()=>client.WuxiangState is{RemainingPool:1030,ActiveUntilMs:>0,Status:"cooldown"},"typed shield pool activated");
  var request=Since(start).First(p=>p.Upload&&p.Packet.Opcode==187).Packet;
  string old=Json(Shield());int begin=wire.Observations.Count;Send(request);
  Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==2961),"actual captured187 replay");
  Check(Json(Shield())==old&&Resources().Mp==mp-100&&!Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 197),"replay no second cost/stages/pool refresh");
 }
}
try
{
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"actual loopback TCP");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,"actual auth");
 if(!args.Contains("death-only"))
 {
 NewCharacter(true);Reject("wuxiang_self_target_required",ObjGuid.Create(28732,10));Reject("wuxiang_position",offset:1.05f);
 Equip(1001);Refresh();Reject("wuxiang_weapon_required");Equip(1010);Refresh();
 var npc=host.CaptureOrdinaryCreature(8,targetUid);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 Cast(false);Reject("wuxiang_cooldown");
 Until(()=>client.CanCastBladeRootBasicAttack(Target()),"staff basic attack zero MP ready");
 EngageActualNpc("real source6 staff basic root engages NPC");
 Until(()=>Shield()!.Casts.Last().Counters.Count>=1,"actual NPC701 shield witness",15);
 lock(Gate())
 {
  var cast=Shield()!.Casts.Last();var w=cast.Counters.Last();var counter=host.Store.State.MobileMetricRecords[character].RootEnemyCombat!.Counters.Single(c=>c.Sequence==w.CounterSequence);
  Check(w.Absorbed>0&&w.AppliedDamage==0&&counter.AppliedDamage==0&&counter.HpAfter==counter.HpBefore&&counter.Wuxiang==w,"real retaliation consumed pool with no HP loss");
  Check(counter.Trace.RawDamage==w.RawDamage&&w.PoolAfter==w.PoolBefore-w.Absorbed,"old trace retained with independent consumption witness");
 }
 Until(()=>client.WuxiangState!.RemainingPool<1030,"client authoritative consumed pool");
 Equip(1001);Until(()=>Shield()!.Casts.Last().Phase==WuxiangPhase.Ended,"real equipment retirement");
 Check(Shield()!.Casts.Last().Reason=="weapon_changed","weapon change retires without refund");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"leave scope");NewCharacter(false);Cast(true);
 Check(client.WuxiangState!.ActiveUntilMs==0&&client.WuxiangState.RemainingPool==0,"cancel never grants pool");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"leave cancelled actor");NewCharacter(false);Cast(false);
 var oldCast=Shield()!.Casts.Last();var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>Shield()!.Casts.Last().Phase==WuxiangPhase.Ended,"actual map/session retirement");
 Check(Shield()!.Casts.Last().Reason=="cold_load"&&Resources().Mp==0&&client.WuxiangState is{ActiveUntilMs:0,RemainingPool:0},"map change cannot resume pool or refund MP");
 Check(Shield()!.Casts.Last().AcceptedMs==oldCast.AcceptedMs&&Shield()!.Casts.Count==1,"map change retains original receipt/cooldown");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"leave map-retired actor");
 }
 NewCharacter(true);
 var deathNpc=host.CaptureOrdinaryCreature(8,targetUid);WalkTo(deathNpc.Position.X,deathNpc.Position.Z);Refresh();
 Until(()=>client.CanCastBladeRootBasicAttack(Target()),"death fixture actual basic ready");
 EngageActualNpc("actual basic starts unshielded retaliation");
 Until(()=>
 {
  lock(Gate())
  {
   var metric=host.Store.State.MobileMetricRecords[character];var counters=metric.RootEnemyCombat;
   if(counters is null||counters.Counters.Count==0||metric.Resources.Hp is <=0 or >8)return false;
   var next=MobileNpc701RootSource.Resolve(metric.Resources.Hp,counters.Seed);
   long age=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()-counters.Counters.Last().AcceptedMs;
   return next.RawDamage==metric.Resources.Hp&&age is >=650 and <850&&client.CanCastWuxiang;
  }
 },"real lowHP next lethal counter window, no resource/clock injection",35);
 int deathStart=wire!.Observations.Count;Check(client.TryCastWuxiang(),"accepted self53 before actual lethal counter");
 Until(()=>Resources().Hp==0&&!client.WuxiangPending&&Shield()?.Casts.Last().Phase==WuxiangPhase.Ended,"death cancels pending53",8);
 Check(Shield()!.Casts.Last().Reason=="death"&&Shield()!.Casts.Last().Activation is null&&Resources().Mp==Shield()!.Casts.Last().After.Mp&&Shield()!.Casts.Last().Before.Mp-Shield()!.Casts.Last().After.Mp==100,"actual death never activates pool or refunds100MP");
 Check(!client.CanCastWuxiang&&client.Presentation.CurrentHp==0,"dead client cannot request53");
 var deathStop=Since(deathStart).Where(p=>!p.Upload&&p.Packet.Opcode==197).Select(p=>MobileWorldCodec.DecodeSpellStop(new(197,p.Packet.Payload))).Single(p=>p.SpellId==11057);
 Check(deathStop.IsCanceled,"actual death matching197 cancelled");
 Console.WriteLine($"WUXIANG_TCP_FINALPASS {checks}; real private Host, ordinary fresh role, owner-only support presentation; not released/multiplayer complete");
}
catch(Exception e){Console.WriteLine(e);File.WriteAllText(Path.Combine(output,"failure.txt"),e.ToString());throw;}
finally
{
 if(wire is not null)File.WriteAllLines(Path.Combine(output,"wire.jsonl"),wire.Observations.Select(p=>JsonSerializer.Serialize(new{p.Upload,p.Timestamp,p.Packet.Opcode,payloadBase64=Convert.ToBase64String(p.Packet.Payload)})));
 client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire?.Dispose();
}
