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
if(args.Length!=3)throw new ArgumentException("source-root original-maps fresh-output; this joint40 fixture is only Endurance interoperation");
args=[..args,"endurance","interop"];
if(args.Length is <3 or >5)throw new ArgumentException("source-root original-maps fresh-output [standard|field|endurance] [basic|handshake-only|extended|counter-death|interop]");
var tail=args.Skip(3).ToArray();
if(tail.Any(a=>a is not ("standard" or "field" or "endurance" or "basic" or "handshake-only" or "extended" or "counter-death" or "interop"))||tail.Count(a=>a is "standard" or "field" or "endurance")>1||tail.Count(a=>a is "basic" or "handshake-only" or "extended" or "counter-death" or "interop")>1)throw new ArgumentException("one exact mode and scenario required");
string mode=tail.FirstOrDefault(a=>a is "standard" or "field" or "endurance")??"endurance";
bool standard=mode=="standard",field=mode=="field",endurance=mode=="endurance";
if(args.Contains("interop")&&!endurance)throw new ArgumentException("interop requires actual endurance50");
Console.WriteLine("CANDIDATE40_JOINT_ACTUAL_RUN mode="+mode+" publicCatalog="+MobileBladeRootCombatContract.ActionCatalogVersion+"; no inherited37 or38 result");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;uint character=0;
EventHandler<System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs> observedError=(_,e)=>
{
 if(e.Exception is InvalidDataException or InvalidOperationException or ProtocolException&&(e.Exception.Message.StartsWith("mobile_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("support_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("chanyuan_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("wuxiang_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("root_medicine_",StringComparison.Ordinal)))
 {Console.WriteLine("OBSERVED_EXCEPTION "+e.Exception.Message+" "+e.Exception.StackTrace);}
};
AppDomain.CurrentDomain.FirstChanceException+=observedError;


void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true",standard?"--mobile-blade-root-combat":field?"--mobile-blade-root-field":"--mobile-blade-root-endurance","true"];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("CLI");
var projection=options.Projection;MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootCombat:standard,bladeRootField:field,bladeRootEndurance:endurance);
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
AuthRequest? firstAuthentication=null;
BusinessServer NewHost()
{var value=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));value.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);value.BeforeHandle=packet=>{if(firstAuthentication is null&&packet.Opcode==Op.AuthRegister)firstAuthentication=WireJson.Decode<AuthRequest>(packet.Payload);};return value;}
var host=NewHost();BladeRootWireProbe? wire=null;var probes=new List<BladeRootWireProbe>();
BladeRootWireProbe NewWire(){var p=new BladeRootWireProbe(host.Port);probes.Add(p);return p;}
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootCombat:standard,enableBladeRootField:field,enableBladeRootEndurance:endurance);
MobileTumoDemoState? RootState()=>standard?client.BladeRootCombatState:field?client.BladeRootFieldState:client.BladeRootEnduranceState;
bool RootPending()=>standard?client.BladeRootCombatPending:field?client.BladeRootFieldPending:client.BladeRootEndurancePending;
string RootError()=>standard?client.BladeRootCombatError:field?client.BladeRootFieldError:client.BladeRootEnduranceError;
bool RequestRootState()=>standard?client.RequestBladeRootCombatState():field?client.RequestBladeRootFieldState():client.RequestBladeRootEnduranceState();
long lastPump=Stopwatch.GetTimestamp();string username="chanyuan"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual()
{lock(Gate()){var owner=owners[character];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return(owner.Registry.CaptureMetric(owner.Handle).State,owner.Registry.InspectMetricQueue(owner.Handle),owner.Registry.IsMetricSpatialTransferReady(owner.Handle));}}
bool ActualIdle(){var a=Actual();return !a.State.Moving&&a.Queue.PendingCount==0&&a.Queue.RouteToken is null&&a.Ready;}
void Until(Func<bool> done,string label,int seconds=20)
{
 long until=Environment.TickCount64+seconds*1000;
 while(true)
 {
  CaptureSourceIdle();
  long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(lastPump,now).TotalSeconds;lastPump=now;client.Pump();client.AdvanceRepeated(dt);
  if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected||Environment.TickCount64>until)
  {
   var view=client.ChanyuanLearning.Value;
   Console.WriteLine("SAFE_WAIT_DIAGNOSTIC "+JsonSerializer.Serialize(new{label,phase=client.Phase.ToString(),client.Presentation.CurrentHp,client.Presentation.CurrentMp,client.Presentation.CurrentMaxMp,status=view?.Status,collectedMs=view?.CollectedMs,completedWindows=view?.CompletedWindows,pending=client.ChanyuanLearning.Pending}));
   throw new Exception(label+":"+client.Phase+":"+client.Failure+":"+RootError()+":"+host.MobileAdmissionDiagnostics+":"+host.MobileBootstrapDiagnostics);
  }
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
 Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted&&RootState() is {Saved:true,Status:not ("loading" or "save_pending")},"57 accepted/current saved non-loading2961");
}
void Refresh(){long before=RootState()?.StateSequence??0;Check(RequestRootState(),"read-only2960");Until(()=>RootState()?.StateSequence>before&&!RootPending(),"new2961");}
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
void Equip(uint type)
{
 var equipment=client.EquipmentState!;long seq=RootState()!.StateSequence;
 if(equipment.Items.SingleOrDefault(i=>i.Storage==0&&i.Slot==10)?.TypeId==type)return;
 var before45=InteropWindow();RecordInteropWindow("before actual98 equip "+type);
 Check(client.RequestEquipment(equipment,equipment.Items.Single(i=>i.TypeId==type)),"actual98 equip "+type);
 Until(()=>{var current=RootState();return !equipment.Busy&&current is{Weapon:{Approved:true} w}&&w.Type==type&&current.StateSequence>seq;},"actual equipment qualification "+type);
 if(before45.FirstMs is not null&&type!=1010)
 {
  Until(()=>{var w=InteropWindow();return w.Runtime==before45.Runtime&&w.Epoch>before45.Epoch&&w.FirstMs is null&&w.DisplayStatus=="weapon_required";},"actual98 observed server epoch/window/status cleared "+type,5);
  Check(Ledger()!.Ticks.Count==1,"actual98 partial does not produce a banked45 receipt "+type);
 }
 RecordInteropWindow("after actual98 equip "+type);
}
ChanyuanStored? Ledger(){lock(Gate())return host.Store.State.MobileMetricRecords[character].Chanyuan;}
var idle=new Dictionary<long,IdleAttributeWrite[]>();
void CaptureSourceIdle()
{
 lock(Gate())
 {
  var step=host.MobileLastMetricHeartbeatResult;
  if(step?.Heartbeat.Idle is{} trace)
  {
   var writes=trace.Effects.OfType<IdleAttributeWrite>().Where(e=>e.PC==0x5bca4f&&e.Slot==IdleAttributeSlot.Mp).ToArray();
   if(writes.Length>0)idle.TryAdd(step.Snapshot.RootRevision,writes);
  }
 }
}
string Json(object? o)=>JsonSerializer.Serialize(o,BusinessStore.Json);
void AssertActualWorldMarker(string stage)
{
 int expectedVersion=standard?48:field?49:50;
 string expectedPolicy=standard?MobileBladeRootCombatContract.RuntimeMode:field?MobileBladeRootFieldContract.RuntimeMode:MobileBladeRootEnduranceContract.RuntimeMode;
 string expectedHash=standard?MobileBladeRootCombatPolicy.Hash:field?MobileBladeRootCombatPolicy.FieldHash:MobileBladeRootCombatPolicy.EnduranceHash;
 lock(Gate())
 {
  var live=host.Store.State.MobileTumoWorld;
  Check(live is not null&&live.Version==expectedVersion&&live.Policy==expectedPolicy&&live.Sha256==expectedHash,"actual "+stage+" live world"+expectedVersion+" exact policy/hash not reinterpreted");
  using var disk=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(save,"business-world.json")));
  var stored=disk.RootElement.GetProperty("MobileTumoWorld");
  Check(stored.GetProperty("Version").GetInt32()==expectedVersion&&stored.GetProperty("Policy").GetString()==expectedPolicy&&stored.GetProperty("Sha256").GetString()==expectedHash,"actual "+stage+" persisted world"+expectedVersion+" exact policy/hash not reinterpreted");
 }
}
void ExerciseActualCounterDeath()
{
 int completed=Ledger()!.Ticks.Count;var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Equip(1010);Refresh();var npc=host.CaptureOrdinaryCreature(8,28732);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 New_OrdinaryObject Target()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28732,10))??throw new Exception("actual NPC unavailable");
 bool engaged=false;
 for(int attempt=0;attempt<5&&!engaged;attempt++)
 {
  Until(()=>client.CanCastBladeRootBasicAttack(Target()),"actual source6 engagement ready");
  long beforeCast=host.Store.State.MobileTumoCasts![character].Casts.Count;
  Check(client.TryCastBladeRootBasicAttack(Target()),"actual source6 attack for counter engagement");
  Until(()=>host.Store.State.MobileTumoCasts![character].Casts.Count>beforeCast&&host.Store.State.MobileTumoCasts![character].Casts.Last().Status!="pending","actual source6 terminal");
  // This fixture never forces RNG; accepted misses remain real and retries are new casts.
  lock(Gate())engaged=host.Store.State.MobileMetricRecords[character].RootEnemyCombat?.Counters.Count>0;
  if(!engaged)
  {
   long stop=Environment.TickCount64+1500;Until(()=>Environment.TickCount64>=stop,"actual source counter opportunity",4);
   lock(Gate())engaged=host.Store.State.MobileMetricRecords[character].RootEnemyCombat?.Counters.Count>0;
  }
 }
 Check(engaged,"actual701 engagement established without injected damage or seed");
 int baseline=Ledger()!.Ticks.Count;
 Until(()=>client.Presentation.CurrentHp==0,"actual701 lethal counter",40);
 Check(Ledger()!.Ticks.Count==baseline,"repeated actual701 counter clears10s window");
 Until(()=>client.ChanyuanLearning.Value is{Status:"dead"},"authoritative dead passive state",4);
 Check(!client.CanRequestChanyuanLearning&&!client.TryLearnChanyuan(),"dead client no learning or passive action");
 long at=Environment.TickCount64+11000;Until(()=>Environment.TickCount64>=at,"actual eleven-second dead observation",15);
 Check(Ledger()!.Ticks.Count==baseline&&client.Presentation.CurrentHp==0,"dead never restores or banks passive tick");
 Check(Ledger()!.Grant.TeacherSourceUid==24849&&Ledger()!.Ticks.Count>=completed,"scope transfer preserves old learning and prior witnesses");
}



void ExerciseActualAuthentication()
{
 var original=firstAuthentication??throw new Exception("actual prepared auth template absent");
 AuthResult Raw(ushort op,Versioned request)
 {
  string id=Guid.NewGuid().ToString("N");request=request with{RequestId=id};
  client.Connection.SendPacketAsync(new(op,WireJson.Encode((object)request))).GetAwaiter().GetResult();
  long deadline=Environment.TickCount64+5000;
  while(Environment.TickCount64<deadline)
  {
   if(client.Connection.TakeIncoming(out var packet)==ReceiveQueueStatus.Packet&&packet!.Opcode==Op.AuthResult)
   {var reply=WireJson.Decode<AuthResult>(packet.Payload);if(reply.RequestId==id)return reply;}
   Thread.Sleep(2);
  }
  throw new Exception("raw actual auth reply timeout");
 }
 void Assert(AuthResult result,bool enabled,string label)
 {
  Check(result.Success,"actual "+label+" authenticated");
  Check(enabled?MobileChanyuanLearningContract.Capability(result.ChanyuanPolicyId,result.ChanyuanVersion,result.ChanyuanSha256):result.ChanyuanPolicyId is null&&result.ChanyuanVersion==0&&result.ChanyuanSha256 is null,"actual "+label+" exact response tuple");
  lock(Gate())
  {
   var peers=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_peers",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(host)!;
   var peer=peers.Values.Cast<object>().Single();bool value=(bool)peer.GetType().GetField("ChanyuanAccepted",BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public)!.GetValue(peer)!;
   Check(value==enabled,"actual "+label+" same-peer accepted flag recomputed");
  }
 }
 AuthRequest Change(AuthRequest a,string shape)=>shape switch
 {"omitted"=>a with{ChanyuanPolicyId=null,ChanyuanVersion=0,ChanyuanSha256=null},"wrong"=>a with{ChanyuanSha256=new('0',64)},_=>a};
 string token="";
 foreach(string shape in new[]{"omitted","exact","wrong"})
 {
  var r=Raw(Op.AuthLogin,Change(original,shape));Assert(r,shape=="exact","Login "+shape);token=r.Token;
 }
 var resume=WireJson.Decode<ResumeRequest>(WireJson.Encode(original)) with{Token=token};
 foreach(string shape in new[]{"exact","omitted","exact","wrong"})
 {
  var request=shape switch{"omitted"=>resume with{ChanyuanPolicyId=null,ChanyuanVersion=0,ChanyuanSha256=null},"wrong"=>resume with{ChanyuanSha256=new('0',64)},_=>resume};
  Assert(Raw(Op.AuthResume,request),shape=="exact","Resume "+shape);
 }
 foreach(string shape in new[]{"exact","omitted","wrong"})
 {
  var request=Change(original with{Username="chanyuan"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")},shape);
  Assert(Raw(Op.AuthRegister,request),shape=="exact","Register "+shape);
 }
 foreach(int wrongCatalog in new[]{28,35,36,37,38,39})
 {
  var denied=Raw(Op.AuthLogin,original with{PlayerRootCatalogVersion=wrongCatalog});
  Check(!denied.Success&&denied.Error==MobilePlayerRootExtensionContract.UpgradeError&&denied.ChanyuanPolicyId is null&&denied.ChanyuanVersion==0&&denied.ChanyuanSha256 is null,"exact45 does not rescue wrong root catalog "+wrongCatalog);
 }
 Console.WriteLine("RAW_AUTH_BOUNDARY actual Host handlers and same peer state; negative raw replies intentionally not pumped through frontend correlation; no auth payloads/tokens exported");
}

void ExerciseReconnectFullCooldown(string token)
{
 int firstCount=Ledger()!.Ticks.Count;string originalGrant=Json(Ledger()!.Grant);var oldBinding=Ledger()!.Ticks.Last().Binding;
 Until(()=>client.ChanyuanLearning.Value is{Status:"collecting",CollectedMs:>=3000},"actual partial window before disconnect",8);
 var old=owners[character];client.Disconnect();
 long retiredDeadline=Environment.TickCount64+5000;
 while(old.Registry.IsLive(old.Handle)&&Environment.TickCount64<retiredDeadline)Thread.Sleep(2);
 Check(!old.Registry.IsLive(old.Handle),"actual disconnect retires old runtime before offline observation");
 int offlineMp;lock(Gate())offlineMp=host.Store.State.MobileMetricRecords[character].Resources.Mp;
 long offlineUntil=Environment.TickCount64+11000;while(Environment.TickCount64<offlineUntil)Thread.Sleep(5);
 lock(Gate())Check(Ledger()!.Ticks.Count==firstCount&&host.Store.State.MobileMetricRecords[character].Resources.Mp==offlineMp,"actual offline11s noMP no tick no bank");
 wire=NewWire();Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"real reconnect TCP");
 var resumed=Call<AuthResult>(Op.AuthResume,new ResumeRequest{Token=token});
 Check(resumed.Success&&MobileChanyuanLearningContract.Capability(resumed.ChanyuanPolicyId,resumed.ChanyuanVersion,resumed.ChanyuanSha256),"actual resume exact45 capability recomputed");
 Enter(true);Refresh();
 Check(Json(Ledger()!.Grant)==originalGrant&&Ledger()!.Ticks.Count==firstCount,"reconnect preserves single grant and old witnesses without catchup");
 Check(client.ChanyuanLearning.Value is{Learned:true,CollectedMs:<3000}&&!client.CanRequestChanyuanLearning&&!client.TryLearnChanyuan(),"resumed learning remains passive and starts fresh partial window");
 Until(()=>Ledger()!.Ticks.Count==firstCount+1,"new full10s after reconnect",18);
 var resumedTick=Ledger()!.Ticks.Last();
 Check(resumedTick.Binding.Runtime!=oldBinding.Runtime&&resumedTick.Samples[^1].NowMs-resumedTick.Samples[0].NowMs>=10000,"same character fresh runtime owns a new complete10s witness");
 Until(()=>client.Presentation.CurrentMp==client.Presentation.CurrentMaxMp&&client.ChanyuanLearning.Value is{Status:"full"},"actual recovery caps at current maximum",25);
 int fullCount=Ledger()!.Ticks.Count;var capped=Ledger()!.Ticks.Last();
 Check(capped.MpAfter==capped.MaxMp&&capped.MpAfter-capped.MpBefore is>0 and<=40,"partial last benefit caps exact currentMaxMp");
 long fullUntil=Environment.TickCount64+11000;Until(()=>Environment.TickCount64>=fullUntil,"full11s observation",15);
 Check(Ledger()!.Ticks.Count==fullCount&&client.ChanyuanLearning.Value is{Status:"full",CollectedMs:0},"full mana produces no extra grant or retained window");
 long remaining=Math.Max(0,client.WuxiangState!.ReadyAtMs-DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
 Console.WriteLine($"ACTUAL_COOLDOWN_WAIT remainingMs={remaining} originalReadyAt={client.WuxiangState.ReadyAtMs}; original120s unchanged");
 Until(()=>client.CanCastWuxiang,"wait actual original120s53 cooldown",checked((int)((remaining+999)/1000)+12));
 Check(Ledger()!.Ticks.Count==fullCount,"full through real cooldown has no additional45 grant");
 Check(client.TryCastWuxiang(),"second real53 after original cooldown");
 Until(()=>!client.WuxiangPending&&client.WuxiangState is{ActiveUntilMs:>0},"second real53 terminal");
 lock(Gate()){var c=host.Store.State.MobileMetricRecords[character].Wuxiang!.Casts.Last();Check(c.Before.Mp-c.After.Mp==100,"second actual53 keeps100MP cost");}
 long noBankUntil=Environment.TickCount64+5000;Until(()=>Environment.TickCount64>=noBankUntil,"first5s after second debit",8);
 Check(Ledger()!.Ticks.Count==fullCount,"full/offline prior time cannot bank immediate recovery after second debit");
 Until(()=>Ledger()!.Ticks.Count==fullCount+1,"new10s after second debit",12);
 var after=Ledger()!.Ticks.Last();Check(after.Samples[^1].NowMs-after.Samples[0].NowMs>=10000&&after.MpAfter-after.MpBefore==40,"second debit owns independent complete10s plus40");
 Until(()=>client.ChanyuanLearning.Value is{Status:"collecting",CollectedMs:>=3000},"partial window before real47",8);
 var position=Actual().State.Position;WalkTo((float)(position.X+1), (float)position.Z);Refresh();
 int movedCount=Ledger()!.Ticks.Count;
 Check(client.ChanyuanLearning.Value!.CollectedMs<1500,"accepted real47 stop clears old elapsed window");
 Until(()=>client.ChanyuanLearning.Value is{Status:"collecting",CollectedMs:>=3000},"partial window before real equipment change",8);
 Equip(1001);Refresh();long wrongUntil=Environment.TickCount64+11000;Until(()=>Environment.TickCount64>=wrongUntil,"actual wrong-weapon11s observation",15);
 Check(Ledger()!.Ticks.Count==movedCount&&client.ChanyuanLearning.Value is{Status:"weapon_required",CollectedMs:0},"actual unequip1010 clears and blocks extraMP");
 Equip(1010);Refresh();Until(()=>Ledger()!.Ticks.Count==movedCount+1,"reequip starts a full new10s",18);
 Check(Ledger()!.Ticks.Last().Samples[^1].NowMs-Ledger()!.Ticks.Last().Samples[0].NowMs>=10000,"new real equipment revision does not borrow prior time");
}

// Test-only actual source-return observer. It observes the source heartbeat's
// own snapshot, before the separate Chanyuan wholeCommit, never invents +1.
int interopIdleCredits=0;uint interopHeartbeatOwner=0;NewMobileResourceState? interopBeforeHeartbeat=null;
void FlushInteropHeartbeat()
{
 if(interopHeartbeatOwner==0||interopBeforeHeartbeat is null)return;
 var before=interopBeforeHeartbeat;interopBeforeHeartbeat=null;uint id=interopHeartbeatOwner;interopHeartbeatOwner=0;
 var returned=host.MobileLastMetricHeartbeatResult??throw new Exception("interop_missing_source_heartbeat");
 if(returned.Heartbeat.Disposition!=FiniteHeartbeatDisposition.SourceReturned||returned.Heartbeat.BoundaryPc!=0x5aaec4)throw new Exception("interop_source_not_returned");
 int delta=returned.Snapshot.Resources.Mp-before.Mp;
 if(delta<0)throw new Exception("interop_negative_source_idle_credit");
 if(id==character&&delta>0){interopIdleCredits=checked(interopIdleCredits+delta);Console.WriteLine("INTEROP_SOURCE_IDLE "+Json(new{boundary="SourceReturned/0x5aaec4",before=before.Mp,after=returned.Snapshot.Resources.Mp,delta}));}
}
void AttachInteropHeartbeat()
{
 host.BeforeMobileMetricHeartbeatForTest=id=>{FlushInteropHeartbeat();var o=owners[id];interopHeartbeatOwner=id;interopBeforeHeartbeat=o.Registry.CaptureMetric(o.Handle).Resources;};
 host.AfterLifecycleTickBoundaryForTest=FlushInteropHeartbeat;
}
// Read-only diagnostic under the actual Host gate. Trigger labels below are
// test events, not invented source reasons; exact Live/DisplayStatus is recorded.
(string? Runtime,long Epoch,long? FirstMs,long? LastMs,string LiveStatus,string DisplayStatus) InteropWindow()
{
 lock(Gate())
 {
  var sessions=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_mobileChanyuanSessions",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
  if(sessions.Count==0)return(null,-1,null,null,"absent","retired");
  var session=sessions.Values.Cast<object>().Single();var type=session.GetType();const BindingFlags fields=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
  var live=(ChanyuanSession)type.GetField("Live",fields)!.GetValue(session)!;var w=live.Window;
  return((string)type.GetField("Identity",fields)!.GetValue(session)!,live.InterruptionEpoch,w?.Samples[0].NowMs,w?.Samples[^1].NowMs,live.Status,(string)type.GetField("DisplayStatus",fields)!.GetValue(session)!);
 }
}
void RecordInteropWindow(string trigger)
{
 lock(Gate())
 {
  var w=InteropWindow();var owner=owners[character];var metric=owner.Registry.IsLive(owner.Handle)?owner.Registry.CaptureMetric(owner.Handle):null;var live=metric?.Resources;var stored=host.Store.State.MobileMetricRecords[character];
  Console.WriteLine("INTEROP_WINDOW_RESOURCE "+Json(new{trigger,observedReason=w.DisplayStatus,liveStatus=w.LiveStatus,runtime=w.Runtime,epoch=w.Epoch,firstMs=w.FirstMs,lastMs=w.LastMs,collectedMs=w.LastMs-w.FirstMs,storedRevision=stored.Revision,liveRootRevision=metric?.RootRevision,stored=stored.Resources,live,completed45=stored.Chanyuan?.Ticks.Count??0,totalSourceIdleCredits=interopIdleCredits,clientStatus=client.ChanyuanLearning.Value?.Status,clientCollectedMs=client.ChanyuanLearning.Value?.CollectedMs}));
 }
}
NewMobileResourceState InteropResources(){lock(Gate()){var o=owners[character];return o.Registry.CaptureMetric(o.Handle).Resources;}}
StoredMobileTumoCasts AttackLedger(){lock(Gate())return host.Store.State.MobileTumoCasts![character];}
New_OrdinaryObject? CurrentInteropTarget()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28732,10));
New_OrdinaryObject InteropTarget()=>CurrentInteropTarget()??throw new Exception("interop actual target unknown");
// Test-only finite observation. Copy primitive snapshots under Host gate; all
// serialization/file writes occur after leaving the gate. No source advance.
var interopTargetRows=new List<object>();var interopTargetErrors=new List<object>();
var interopTargetRefs=new Dictionary<object,int>(ReferenceEqualityComparer.Instance);
int TargetRef(object value){if(!interopTargetRefs.TryGetValue(value,out int id))interopTargetRefs[value]=id=interopTargetRefs.Count+1;return id;}
void CaptureInteropTarget(string phase)
{
 try
 {
  object row;
  lock(Gate())
  {
   if(interopTargetRows.Count>=128||character==0)return;
   var maps=(MobileOrdinaryMapEntries?)typeof(BusinessServer).GetField("_mobileOrdinaryMaps",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host);
   var entry=maps?.Find(8,28732);var canonical=entry is null?null:host.CaptureOrdinaryCreature(8,28732);var held=entry?.Creature.Capture();var runtime=entry?.Creature.InspectRuntime();
   var creations=(MobilePracticeCreationRegistry)typeof(BusinessServer).GetField("_mobilePracticeCreations",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
   long? generation=canonical is not null&&creations.TryGetValue(canonical.CreationIdentity,out long cg)?cg:null;
   var current=CurrentInteropTarget();object? decoded=null;
   if(current is not null){var snap=current.Snapshot();decoded=new{current.Guid,current.Alive,creationRef=TargetRef(current.CreationIdentity),scopeRef=TargetRef(current.ScopeIdentity),current.AppliedHealthMessages,hp=snap.Body.Values64[3],maxHp=snap.Body.Values64[4],snap.Body.Unit.IsDead,snap.Body.Locatable.Position,scopeCurrent=client.OrdinaryScope!.Current(current),authoritativeTarget=client.IsBladeRootEnduranceTarget(current),localRange=client.BladeTargetLocallyInRange(current)};}
   var owner=owners[character];var metric=owner.Registry.IsLive(owner.Handle)?owner.Registry.CaptureMetric(owner.Handle):null;
   double? distance=metric is not null&&canonical is not null?MetricPoint.Distance(metric.State.Position,new(canonical.Position.X,canonical.Position.Z)):null;
   row=new{phase,ticks=Stopwatch.GetTimestamp(),frequency=Stopwatch.Frequency,client.ScopeEpoch,scopeRef=client.OrdinaryScope is{} scope?TargetRef(scope):0,map=client.EnteredMap?.InstanceGuid.MapId,phaseState=client.Phase.ToString(),client.Presentation.CurrentHp,client.Presentation.CurrentMp,generation,
    canonical=canonical is null?null:new{canonical.Guid,canonical.Instance,creationRef=TargetRef(canonical.CreationIdentity),canonical.Revision,canonical.Live,canonical.IsDead,canonical.ResourceState.Hp,canonical.ResourceState.MaxHp,canonical.Position},
    held=held is null?null:new{held.Guid,creationRef=TargetRef(held.CreationIdentity),sameAsCanonical=canonical is not null&&ReferenceEquals(held.CreationIdentity,canonical.CreationIdentity),held.Revision,held.Live,held.IsDead,held.ResourceState.Hp,held.ResourceState.MaxHp},
    runtime=runtime is null?null:new{runtime.LastFrame,runtime.IsDead,runtime.Action,runtime.Counter18B0,sourceHp=runtime.LastResult?.Snapshot.Root.Attributes.GetValueOrDefault(2),sourceMaxHp=runtime.LastResult?.Snapshot.Root.Attributes.GetValueOrDefault(1),sourceBoundary=runtime.LastResult?.BoundaryPc},
    owner=metric is null?null:new{metric.RootRevision,metric.State.Position,metric.State.Moving,metric.Resources.Hp,metric.Resources.Mp},distance,registry=decoded,
    acceptedTarget=RootState() is{} state?new{state.TargetKnown,state.TargetCreationGeneration}:null};
  }
  interopTargetRows.Add(row);
 }
 catch(Exception e){if(interopTargetErrors.Count<16)interopTargetErrors.Add(new{phase,type=e.GetType().FullName,message=e.Message});}
}
void AwaitInteropTarget(string stage)
{
 var epoch=client.ScopeEpoch;var scope=client.OrdinaryScope;bool recordedNull=false;
 CaptureInteropTarget(stage+" before bounded ready");
 Until(()=>
 {
  var current=CurrentInteropTarget();
  if(current is null){if(!recordedNull){recordedNull=true;CaptureInteropTarget(stage+" first actual null");}return false;}
  if(scope is null||client.ScopeEpoch!=epoch||!ReferenceEquals(scope,client.OrdinaryScope)||!scope.Current(current)||!current.Alive||current.Guid!=ObjGuid.Create(28732,10)||current.Snapshot().Body.Unit.IsDead||!client.IsBladeRootEnduranceTarget(current)||client.BladeTargetLocallyInRange(current)!=true)return false;
  lock(Gate())
  {
   var canonical=host.CaptureOrdinaryCreature(8,28732);var a=Actual();
   return canonical.Live&&!canonical.IsDead&&canonical.Guid==current.Guid&&canonical.Instance.MapId==8&&canonical.ResourceState.Hp>0&&ActualIdle()&&MetricPoint.Distance(a.State.Position,new(canonical.Position.X,canonical.Position.Z))<=1.2;
  }
 },stage+" exact current scope/epoch, real28732 creation, alive and both actual1.2m ranges",8);
 CaptureInteropTarget(stage+" ready");
 Check(client.ScopeEpoch==epoch&&ReferenceEquals(scope,client.OrdinaryScope),stage+" bounded readiness did not replace scope/epoch");
}
bool SafeInteropPacket(BladeRootWireProbe.Observation observation)
{
 var p=observation.Packet;
 if(!(observation.Upload?p.Opcode is 187 or 47 or 49 or 98 or 100 or 2432 or 2433 or 2967:p.Opcode is 82 or 83 or 85 or 171 or 172 or 176 or 188 or 193 or 194 or 195 or 197 or 99 or 101 or 106 or 417 or 2961 or 2434 or 2968 or 2969))return false;
 if(p.Opcode is not(82 or 83 or 85 or 171 or 172))return true;
 var guid=new PacketReader(p.Payload).Guid();return guid.TypeId==10&&guid.Uid==28732||guid.TypeId==11&&guid.Uid==character&&character!=0;
}
void FlushSafeInteropEvidence()
{
 // Deliberately called before rethrow as unhandled process termination need not
 // execute finally. Never run this function while holding the Host gate.
 foreach(var pair in probes.Select((probe,i)=>(probe,i)))File.WriteAllLines(Path.Combine(output,"wire-"+pair.i+".jsonl"),pair.probe.Observations.Where(SafeInteropPacket).Select(p=>JsonSerializer.Serialize(new{p.Upload,p.Timestamp,p.Packet.Opcode,payloadBase64=Convert.ToBase64String(p.Packet.Payload)})));
 if(probes.Count==1)File.Copy(Path.Combine(output,"wire-0.jsonl"),Path.Combine(output,"wire.jsonl"),true);
 File.WriteAllText(Path.Combine(output,"target-readiness.json"),JsonSerializer.Serialize(new{scope="test-only raw actual same-scope target readiness, no injected source state",rows=interopTargetRows,errors=interopTargetErrors},new JsonSerializerOptions{WriteIndented=true}));
 File.WriteAllText(Path.Combine(output,"source-idle.json"),Json(idle));
}
(string Identity,long Started,long UnixBase,object Scope,NewMobileRuntimeHandle Runtime,long Epoch,ChanyuanWindow? Window) ReadInteropRuntime()
{
 lock(Gate())
 {
  var sessions=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_mobileChanyuanSessions",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
  var session=sessions.Values.Cast<object>().Single();var t=session.GetType();const BindingFlags f=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
  var live=(ChanyuanSession)t.GetField("Live",f)!.GetValue(session)!;var w=live.Window;
  if(w is not null&&w.Samples.Count>MobileChanyuanContract.MaximumSamples)throw new InvalidDataException("fixture_actual_window_sample_capacity");
  return((string)t.GetField("Identity",f)!.GetValue(session)!,(long)t.GetField("Started",f)!.GetValue(session)!,(long)t.GetField("UnixBase",f)!.GetValue(session)!,t.GetField("Scope",f)!.GetValue(session)!,(NewMobileRuntimeHandle)t.GetField("Runtime",f)!.GetValue(session)!,live.InterruptionEpoch,w is null?null:new(w.Binding,w.Samples.ToArray()));
 }
}
(string OldIdentity,string NewIdentity,long Started,long UnixBase,object Scope,NewMobileRuntimeHandle Runtime,long ClientEpoch,object? ClientScope,long BeforeSelectUtc,long BeforeSelectTicks)? lastInteropReselection=null;
void InteropRetireEngagement()
{
 var retiring=ReadInteropRuntime();
 string before;lock(Gate())before=Json(new{Casts=AttackLedger(),Qi=host.Store.State.MobileAggregatedQiExtensions?.GetValueOrDefault(character),Legacy=host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character),Learned=Ledger()});
 RecordInteropWindow("before actual leave");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"interop actual leave retires encounter, no injected healing");
 Check(InteropWindow().Runtime is null,"actual leave removes45 runtime window owner");RecordInteropWindow("after actual leave before select");
 long beforeSelectUtc=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),beforeSelectTicks=Stopwatch.GetTimestamp();
 Enter(true);var entered=ReadInteropRuntime();
 Check(entered.Identity!=retiring.Identity&&!ReferenceEquals(entered.Scope,retiring.Scope)&&!ReferenceEquals(entered.Runtime,retiring.Runtime)&&ReferenceEquals(entered.Runtime,owners[character].Handle),"actual new runtime and scope replace the truly retired45 owner");
 lastInteropReselection=(retiring.Identity,entered.Identity,entered.Started,entered.UnixBase,entered.Scope,entered.Runtime,client.ScopeEpoch,client.OrdinaryScope,beforeSelectUtc,beforeSelectTicks);
 Console.WriteLine("INTEROP_ACTUAL_RESELECT_BOUNDARY "+Json(new{retiredIdentity=retiring.Identity,newIdentity=entered.Identity,entered.Started,entered.UnixBase,sourceScopeRef=TargetRef(entered.Scope),sourceRuntimeRef=TargetRef(entered.Runtime),client.ScopeEpoch,beforeSelectUtc,beforeSelectTicks}));
 RecordInteropWindow("after actual reselect fresh runtime");AwaitInteropTarget("actual reselection");
 lock(Gate())Check(Json(new{Casts=AttackLedger(),Qi=host.Store.State.MobileAggregatedQiExtensions?.GetValueOrDefault(character),Legacy=host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character),Learned=Ledger()})==before,"interop ordinary reselection preserves all attack/Qi/45 durable history");
}
var jointReceipts=new List<object>();
StoredMobileTumoCast InteropCast(int display,int gs,uint weapon,int cost)
{
 Equip(weapon);Refresh();AwaitInteropTarget("before root "+gs);Until(()=>CurrentInteropTarget() is{} current&&client.CanCastBladeRootEndurance(current,display),"interop exact actual cast preflight "+display);
 int ordinal,mpStart,idleStart,gasStart,tickCount;string prefix;
 lock(Gate()){ordinal=AttackLedger().Casts.Count;prefix=Json(AttackLedger().Casts.ToArray());mpStart=InteropResources().Mp;idleStart=interopIdleCredits;gasStart=AttackLedger().Gas!.Value;tickCount=Ledger()!.Ticks.Count;}
 int begin=wire!.Observations.Count;
 var before45=InteropWindow();long actual187At=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();RecordInteropWindow("before actual187 root "+gs);
 Check(client.TryCastBladeRootEndurance(InteropTarget(),display),"interop actual187 "+display);
 Until(()=>{lock(Gate())return AttackLedger().Casts.Count==ordinal+1&&AttackLedger().Casts[^1].Status!="pending"&&!client.BladeRootEndurancePending;},"interop durable terminal "+display);
 StoredMobileTumoCast receipt;lock(Gate())receipt=AttackLedger().Casts[^1];
 Until(()=>wire.Observations.Skip(begin).Any(p=>!p.Upload&&p.Packet.Opcode==197&&MobileWorldCodec.DecodeSpellStop(new(197,p.Packet.Payload)).SpellSerial==receipt.Serial),"interop actual197 "+display);
 var packets=wire.Observations.Skip(begin).Where(p=>!p.Upload&&(p.Packet.Opcode!=176||MobileWorldCodec.DecodeUnitHurt(new(176,p.Packet.Payload)).Attacker==client.HeroGuid)).Select(p=>p.Packet).ToArray();
 var stages=packets.Where(p=>p.Opcode is 188 or 193 or 194 or 195 or 176 or 197).ToArray();
 Check(stages.Select(p=>p.Opcode).SequenceEqual(new ushort[]{188,193,194,195,176,197}),"interop ordered188/193/194/195/176/197 "+display);
 var accept=MobileWorldCodec.DecodeSpellCastResponse(new(188,stages[0].Payload));var stop=MobileWorldCodec.DecodeSpellStop(new(197,stages[^1].Payload));
 var stage=MobileWorldCodec.DecodeSpellStage(new(195,stages.Single(p=>p.Opcode==195).Payload));var hurt=MobileWorldCodec.DecodeUnitHurt(new(176,stages.Single(p=>p.Opcode==176).Payload));
 Check(accept.Error==0&&accept.SpellSerial==receipt.Serial&&accept.InstanceId!=0&&stop.SpellSerial==receipt.Serial&&stop.InstanceId==accept.InstanceId&&!stop.IsCanceled,"interop accepted identity and uncancelled terminal "+display);
 Check(receipt.SourceSkillId==gs&&receipt.DisplaySkillId==display&&receipt.Requirement!.WeaponType==weapon&&receipt.Status=="resolved"&&receipt.RootImpact is not null&&receipt.FollowupImpact is null,"interop exact own single-primary receipt "+display);
 Check(receipt.MpBefore-receipt.MpAfter==cost,"interop exact named MP debit "+display);
 var trace=receipt.RootImpact!.Trace;
 Check(stage.SpellId==display&&stage.SpellSerial==receipt.Serial&&hurt.SpellId==display&&hurt.Target==InteropTarget().Guid&&hurt.Attacker==client.HeroGuid&&hurt.Damage==trace.Damage&&hurt.FinalHp==trace.HpAfter&&trace.HpBefore-trace.HpAfter==trace.Damage,"interop actual public damage equals committed HP, legal misses preserved "+display);
 lock(Gate())
 {
  Check(InteropResources().Mp==mpStart-cost+interopIdleCredits-idleStart&&AttackLedger().Gas==gasStart&&Ledger()!.Ticks.Count==tickCount,"interop separate exact source-idle MP conservation, no45 or Gas debit "+display);
  Check(Json(AttackLedger().Casts.Take(ordinal).ToArray())==prefix,"interop all accepted prefix receipts unchanged "+display);
  if(gs==107)
  {
   Check(AttackLedger().BawangPolicyId==MobileBawangRootContract.PolicyId&&AttackLedger().BawangPolicySha256==MobileBawangRootContract.Sha256&&AttackLedger().BawangValuePolicyId==MobileBawangRootContract.ValuePolicyId&&AttackLedger().BawangValuePolicySha256==MobileBawangRootContract.ValueSha256&&AttackLedger().BawangPolicyFirstSequence==receipt.Sequence&&AttackLedger().BawangValuePolicyFirstSequence==receipt.Sequence,"interop exact107 marker/value identity activated once");
   Check(receipt.BawangSnapshot is{} s&&s.Glove.SourceInstanceId==2&&s.Attributes.WorldHash==MobileBladeRootCombatPolicy.EnduranceHash&&receipt.GunsaoSnapshot is null&&receipt.AggregatedQiExtension is null&&receipt.MeihuaSnapshot is null&&receipt.JingangSnapshot is null&&receipt.JingangCleanup is null&&receipt.AggregatedQi is null,"interop actual1005 producer107 and world50, no foreign snapshot");
  }
  else if(gs==2367)
  {
   var first=AttackLedger().Casts.First(c=>c.SourceSkillId==2367);
   Check(AttackLedger().MingjingPolicyId==MobileMingjingRootContract.PolicyId&&AttackLedger().MingjingPolicySha256==MobileMingjingRootContract.Sha256&&AttackLedger().MingjingPolicyFirstSequence==first.Sequence,"joint2367 marker activates at its true first receipt and remains fixed");
   Check(receipt.DefinitionId==MobileMingjingRootContract.DefinitionId&&receipt.MingjingSnapshot is{} s&&s.Staff.SourceInstanceId==3&&s.Attributes.WorldPolicy==MobileBladeRootEnduranceContract.RuntimeMode&&s.Attributes.WorldHash==MobileBladeRootCombatPolicy.EnduranceHash&&receipt.BawangSnapshot is null&&receipt.GunsaoSnapshot is null&&receipt.AggregatedQiExtension is null&&receipt.MeihuaSnapshot is null&&receipt.JingangSnapshot is null&&receipt.JingangCleanup is null&&receipt.AggregatedQi is null,"joint2367 true1010 instance3 own world witness excludes107/Gunsao/Qi");
   var ext=trace.MagicAttack??throw new InvalidDataException("joint2367_actual_magic_trace_required");
   Check(trace.RawFactor==125&&trace.DrawCount==(trace.Outcome=="miss"?1:3)&&ext.ExternalDrawCount==0&&ext.ExternalSeedAfter==ext.ExternalSeedBefore,"joint2367 independent five10 raw125 probability stream and zero external draws");
   Check(trace.SourceSkillId==2367&&trace.DisplaySkillId==11049&&receipt.ManaCost==10&&receipt.ConfigurationDigest==MobileMingjingRootContract.EnduranceSha256,"joint2367 exact original MP10 identity and endurance digest");
  }
  else if(gs==2337)
  {
   Check(AttackLedger().GunsaoPolicyId==MobileGunsaoRootContract.PolicyId&&AttackLedger().GunsaoPolicySha256==MobileGunsaoRootContract.Sha256&&AttackLedger().GunsaoPolicyFirstSequence==receipt.Sequence,"interop exact2337 marker identity activated once");
   Check(receipt.GunsaoSnapshot is{} s&&s.Stick.SourceInstanceId==8&&s.Attributes.WorldHash==MobileBladeRootCombatPolicy.EnduranceHash&&receipt.BawangSnapshot is null&&receipt.AggregatedQiExtension is null&&receipt.MeihuaSnapshot is null&&receipt.JingangSnapshot is null&&receipt.JingangCleanup is null&&receipt.AggregatedQi is null,"interop actual1009 producer2337 and world50, no foreign snapshot");
  }
 }
 if(gs==2367)
 {
  Check(before45.FirstMs is not null&&before45.LastMs-before45.FirstMs>=3000,"joint2367 starts with actual staff45 partial window, not fabricated elapsed");
  Until(()=>{var w=InteropWindow();return w.Runtime==before45.Runtime&&w.Epoch>before45.Epoch&&(w.FirstMs is null||w.FirstMs>=actual187At);},"joint2367 real187 advances45 interruption epoch and clears old partial without banking",5);
 }
 if(gs==107)
 {
  var ext=trace.PhysicalAttack??throw new InvalidDataException("joint107_actual_physical_trace_required");
  Check(ext.Snapshot==receipt.BawangSnapshot!.Glove&&ext.Snapshot.SourceInstanceId==2&&receipt.MingjingSnapshot is null,"joint107 sourceX180 owns actual glove2 trace, not2367 magic witness");
  Check(trace.Outcome=="miss"?trace.DrawCount==1&&ext.ExternalDrawCount==0&&ext.ExternalSeedAfter==ext.ExternalSeedBefore:trace.DrawCount==5&&ext.ExternalDrawCount==2&&ext.ExternalSeedAfter!=ext.ExternalSeedBefore,"joint107 separate probability and two external draw budgets");
 }
 if(gs is 107 or 2337)
 {
  Until(()=>{var w=InteropWindow();return w.Runtime==before45.Runtime&&w.Epoch>before45.Epoch&&w.FirstMs is null&&w.DisplayStatus=="weapon_required";},"new root actual activity epoch advances while wrong weapon holds window empty "+gs,5);
 }
 RecordInteropWindow("after actual197 root "+gs);
 jointReceipts.Add(new{display,gs,receipt.Sequence,receipt.DefinitionId,receipt.ConfigurationDigest,receipt.MpBefore,receipt.MpAfter,trace.Outcome,trace.Damage,trace.HpBefore,trace.HpAfter,trace.RawFactor,trace.DrawCount,trace.MagicAttack,trace.PhysicalAttack});Console.WriteLine("INTEROP_ACTUAL_CAST "+Json(jointReceipts[^1]));return receipt;
}
void ExerciseActualNewRoots()
{
 Check(endurance,"interop uses actual endurance50 only");
 int firstTickCount=Ledger()!.Ticks.Count;string grant=Json(Ledger()!.Grant);
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 var npc=host.CaptureOrdinaryCreature(8,28732);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 Until(()=>client.ChanyuanLearning.Value is{Status:"collecting",CollectedMs:>=3000 and<9000},"joint actual staff45 partial before first2367",10);
 InteropCast(11049,2367,1010,10);
 string firstMingjingMarker=Json(new{AttackLedger().MingjingPolicyId,AttackLedger().MingjingPolicySha256,AttackLedger().MingjingPolicyFirstSequence});
 InteropRetireEngagement();npc=host.CaptureOrdinaryCreature(8,28732);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 Check(host.Store.State.MobileAggregatedQiExtensions?.GetValueOrDefault(character) is null,"interop no manufactured Qi owner before actual prefix");
 var mei=InteropCast(11063,2374,1005,1);
 lock(Gate())Check(mei.AggregatedQiExtension is not null&&mei.MeihuaSnapshot is not null&&mei.JingangSnapshot is null&&host.Store.State.MobileAggregatedQiExtensions![character].Current==2,"interop actual Meihua source gain creates Qi2");
 var jin=InteropCast(11065,2376,1005,0);
 string qi,legacy,prefix;int prefixCount;
 lock(Gate())
 {
  var qiOwner=host.Store.State.MobileAggregatedQiExtensions?.GetValueOrDefault(character)??throw new Exception("interop_actual_Qi_owner_missing");
  Check(jin.AggregatedQiExtension is not null&&jin.JingangSnapshot is not null&&jin.MeihuaSnapshot is null&&jin.JingangCleanup is{SourcePhase:3,Ordinal:1,ElapsedFromAcceptanceMs:>=866}&&qiOwner.Current==0,"interop actual Jingang cost2 and Cleanup866 creates real Qi prefix");
  qi=Json(qiOwner);legacy=Json(host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character));prefixCount=AttackLedger().Casts.Count;prefix=Json(AttackLedger().Casts.ToArray());
 }
 foreach(var root in new[]{(Display:11793,Gs:107,Weapon:1005u,Cost:4),(Display:11803,Gs:2337,Weapon:1009u,Cost:1),(Display:11049,Gs:2367,Weapon:1010u,Cost:10)})
 {
  InteropRetireEngagement();Equip(1010);npc=host.CaptureOrdinaryCreature(8,28732);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
  Until(()=>client.ChanyuanLearning.Value is{Status:"collecting",CollectedMs:>=3000 and<9000},"interop real partial1010 window before equipment "+root.Gs,10);
  Check(Ledger()!.Ticks.Count==firstTickCount,"interop no premature45 benefit in partial window "+root.Gs);
  Equip(root.Weapon);if(root.Weapon!=1010)Until(()=>client.ChanyuanLearning.Value is{Status:"weapon_required",CollectedMs:0},"interop real98 clears1010 partial window "+root.Gs,5);
  InteropCast(root.Display,root.Gs,root.Weapon,root.Cost);
  lock(Gate())Check(Json(host.Store.State.MobileAggregatedQiExtensions![character])==qi&&Json(host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character))==legacy&&Json(AttackLedger().Casts.Take(prefixCount).ToArray())==prefix&&Ledger()!.Ticks.Count==firstTickCount,"interop new root preserves real Qi owner/balance/receipt prefix and cannot bank45 "+root.Gs);
 }
 InteropRetireEngagement();long freshStart=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();Equip(1010);Refresh();
 var freshBoundary=lastInteropReselection??throw new InvalidDataException("fixture_real_reselection_boundary_missing");
 Until(()=>ReadInteropRuntime().Window is not null,"actual new runtime has source-owned45 sample prefix",4);
 var observedWindow=ReadInteropRuntime();var livePrefix=observedWindow.Window??throw new InvalidDataException("fixture_actual45_window_missing");
 Check(observedWindow.Identity==freshBoundary.NewIdentity&&observedWindow.Identity!=freshBoundary.OldIdentity&&observedWindow.Started==freshBoundary.Started&&observedWindow.UnixBase==freshBoundary.UnixBase&&ReferenceEquals(observedWindow.Scope,freshBoundary.Scope)&&ReferenceEquals(observedWindow.Runtime,freshBoundary.Runtime)&&client.ScopeEpoch==freshBoundary.ClientEpoch&&ReferenceEquals(client.OrdinaryScope,freshBoundary.ClientScope),"final45 window belongs to exact actual newly selected runtime and unchanged scope");
 Check(livePrefix.Binding.Runtime==observedWindow.Identity&&livePrefix.Binding.InterruptionEpoch==observedWindow.Epoch&&livePrefix.Samples.Count>0&&livePrefix.Samples[0].NowMs>=observedWindow.UnixBase&&Ledger()!.Ticks.Count==firstTickCount,"source-owned fresh45 prefix starts after actual session creation and no old3s benefit");
 Console.WriteLine("INTEROP_FINAL45_ACTUAL_PREFIX "+Json(new{lateFixtureFreshStart=freshStart,newRuntime=observedWindow.Identity,observedWindow.Started,observedWindow.UnixBase,observedWindow.Epoch,beforeSelectUtc=freshBoundary.BeforeSelectUtc,beforeSelectTicks=freshBoundary.BeforeSelectTicks,livePrefix.Binding,samples=livePrefix.Samples.ToArray()}));
 string attacksBefore;int mpBefore,idleBefore;lock(Gate()){attacksBefore=Json(AttackLedger());mpBefore=InteropResources().Mp;idleBefore=interopIdleCredits;}
 Until(()=>Ledger()!.Ticks.Count==firstTickCount+1,"interop new complete1010 window after both roots",18);
 var tick=Ledger()!.Ticks.Last();
 var atTick=ReadInteropRuntime();
 var freshChecks=new{map8=tick.Binding.Map==8,staff1010=tick.Binding.WeaponType==1010,sameBinding=tick.Binding==livePrefix.Binding,sameCapturedPrefix=tick.Samples.Take(livePrefix.Samples.Count).SequenceEqual(livePrefix.Samples),sameNewRuntime=atTick.Identity==freshBoundary.NewIdentity&&atTick.Identity!=freshBoundary.OldIdentity&&atTick.Started==freshBoundary.Started&&atTick.UnixBase==freshBoundary.UnixBase&&ReferenceEquals(atTick.Scope,freshBoundary.Scope)&&ReferenceEquals(atTick.Runtime,freshBoundary.Runtime)&&atTick.Epoch==tick.Binding.InterruptionEpoch,sameClientScope=client.ScopeEpoch==freshBoundary.ClientEpoch&&ReferenceEquals(client.OrdinaryScope,freshBoundary.ClientScope),afterActualCreation=tick.Samples[0].NowMs>=freshBoundary.UnixBase,whole10000ms=tick.Samples[^1].NowMs-tick.Samples[0].NowMs>=10000,exact40=tick.MpAfter-tick.MpBefore==40};
 Console.WriteLine("INTEROP_FINAL45_ACTUAL_PROOF "+Json(new{lateFixtureFreshStart=freshStart,first=tick.Samples[0].NowMs,last=tick.Samples[^1].NowMs,duration=tick.Samples[^1].NowMs-tick.Samples[0].NowMs,lateFreshStartComparisonDiagnosticOnly=tick.Samples[0].NowMs>=freshStart,actualRuntimeStarted=freshBoundary.Started,actualRuntimeUnixBase=freshBoundary.UnixBase,tick.Binding,tick.MpBefore,tick.MpAfter,tick.MaxMp,checks=freshChecks}));
 Check(freshChecks.map8&&freshChecks.staff1010&&freshChecks.sameBinding&&freshChecks.sameCapturedPrefix&&freshChecks.sameNewRuntime&&freshChecks.sameClientScope&&freshChecks.afterActualCreation&&freshChecks.whole10000ms&&freshChecks.exact40,"interop exact new runtime full10s, unchanged live sample prefix, no old3s bank, exact40");
 Until(()=>client.Presentation.CurrentMp==InteropResources().Mp,"interop committed MP visible in production client");
 lock(Gate())
 {
  Check(InteropResources().Mp==mpBefore+40+interopIdleCredits-idleBefore,"interop final40 separate from actual source-idle credits");
  Check(Json(AttackLedger())==attacksBefore&&Json(host.Store.State.MobileAggregatedQiExtensions![character])==qi&&Json(host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character))==legacy&&Json(Ledger()!.Grant)==grant,"interop45 wholeCommit preserves new markers/snapshots, oldQi and unique learning");
  Check(AttackLedger().Casts.Select(c=>c.SourceSkillId).SequenceEqual(new int?[]{2367,2374,2376,107,2337,2367})&&host.Store.State.MobileMetricRecords[character].Wuxiang!.Casts.Count==1,"joint exact six real casts and only one53, no second cooldown wait");
  Check(Json(new{AttackLedger().MingjingPolicyId,AttackLedger().MingjingPolicySha256,AttackLedger().MingjingPolicyFirstSequence})==firstMingjingMarker,"joint2367 first marker unchanged through107/Qi/Gunsao and45 ticks");
  BusinessStore.Validate(host.Store.State);Check(true,"interop actual complete state validates under current40 plus unchanged independent45");
 }
 AssertActualWorldMarker("interop-final");
 File.WriteAllText(Path.Combine(output,"joint-summary.json"),Json(new{scope="new40 real Endurance same-character45/2367/2374/2376/107/2337",checks,receipts=jointReceipts,firstMingjingMarker,qiPreserved=true,sourceIdleCredits=interopIdleCredits,ticks45=Ledger()!.Ticks.Select(t=>new{t.Sequence,t.MpBefore,t.MpAfter,t.MaxMp,t.Binding,firstMs=t.Samples[0].NowMs,lastMs=t.Samples[^1].NowMs}).ToArray(),normalCold="not performed by this interoperation fixture; separate actual same-mode constructor later",notClaimed="originalAOE/child2372 or fullGUI"}));
}

long interopFirstCastAt=0,interopBefore53Epoch=-1;string? interopBefore53Runtime=null;
try
{
 if(args.Contains("interop"))AttachInteropHeartbeat();
 host.StartAsync().GetAwaiter().GetResult();wire=NewWire();Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"production Networking loopback TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.PlayerRootCatalogVersion==40&&MobileChanyuanLearningContract.Capability(auth.ChanyuanPolicyId,auth.ChanyuanVersion,auth.ChanyuanSha256),"real register catalog40 plus independent exact45 capability after current Tumo acceptance");
 Check(auth.BladeRootCombatAccepted==standard&&auth.BladeRootFieldAccepted==field&&auth.BladeRootEnduranceAccepted==endurance,"exact actual selected world mode not rebound");
 AssertActualWorldMarker("registered");
 if(args.Contains("handshake-only")){ExerciseActualAuthentication();AssertActualWorldMarker("auth-final");Console.WriteLine("CHANYUAN_AUTH_ACTUAL_FINALPASS "+checks);return;}
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="禅圆"+Guid.NewGuid().ToString("N")[..6],AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"fresh ordinary role");character=created.CharacterId;wire.SetTrackedHero(character);Enter(true);
 Check(Ledger() is null&&client.ChanyuanLearning.Value is{Learned:false},"old nullable owner not auto learned");
 Check(client.CanUseChanyuanRecovery,"ordinary exact negotiated capability");
 Check(RootState() is{ActionCatalogVersion:40,Definitions.Length:25}&&RootState()!.Definitions!.Any(d=>MobileGunsaoRootContract.MatchesWorldDefinition(d,endurance))&&RootState()!.Definitions!.Any(d=>MobileBawangRootContract.MatchesWorldDefinition(d,auth.RuntimeMode))&&RootState()!.Definitions!.Any(d=>MobileMingjingRootContract.MatchesWorldDefinition(d,endurance))&&MobileBladeRootEnduranceContract.IsCatalogShapeValid(RootState()!.Definitions!),"actual40 exact25 directory preserves2337/107 and appends2367 selected world shapes");
 Equip(1001);Refresh();Check(!client.CanRequestChanyuanLearning&&!client.TryOpenChanyuan(24849),"client true wrong weapon gate");
 Equip(1010);Refresh();
 var teacher=host.CaptureOrdinaryCreature(25,24849);Check(teacher.Live&&!teacher.IsDead&&teacher.Guid==ObjGuid.Create(24849,10),"actual source teacher creation");
 WalkTo(teacher.Position.X-1,teacher.Position.Z);Refresh();
 Check(client.TryOpenRootWeaponSupply(24849),"actual weapon state/contact starts before45 learning");
 Check(client.RootWeaponSupply.Pending&&!client.CanRequestChanyuanLearning&&!client.TryOpenChanyuan(24849),"real weapon pending blocks fresh45 contact");
 Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value is not null,"actual weapon contact terminal before45");
 Check(Ledger() is null,"weapon contact cannot auto grant45");Refresh();
 Check(client.TryOpenChanyuan(24849),"typed2432 actual contact request");
 Check(!client.TryOpenChanyuan(24849),"immediate double click denied");
 Until(()=>!client.ChanyuanLearning.Pending&&client.ChanyuanLearning.Value is{CanLearn:true,ContactToken.Length:64},"actual NPC open receipt");
 Check(Ledger() is null,"contact is not learning");
 int before=wire.Observations.Count;
 Check(client.TryLearnChanyuan(),"explicit typed2433 learning");
 Check(!client.CanCastWuxiang&&!client.TryOpenRootWeaponSupply(24849)&&!client.TryGrantRootWeapons(),"pending learning blocks new53 and weapon open/grant requests");
 var equipment=client.EquipmentState!;
 Check(!client.RequestEquipment(equipment,equipment.Items.Single(i=>i.TypeId==1001)),"pending learning blocks equipment request");
 Until(()=>!client.ChanyuanLearning.Pending&&client.ChanyuanLearning.Value is{Learned:true}&&Ledger() is not null,"durable learned typed2434");
 var grant=Ledger()!.Grant;
 Check(grant.TeacherSourceUid==24849&&grant.TeacherObjectType==10&&grant.TeacherCreation>0,"durable actual teacher identity");
 Check(grant.RootRevisionAfter==grant.RootRevisionBefore+1&&grant.MetricRevisionAfter==grant.MetricRevisionBefore+1,"named learning single live and metric revision");
 Check(Ledger()!.Ticks.Count==0,"learning did not grant MP tick");
 Check(!wire.Observations.Skip(before).Any(p=>p.Packet.Opcode is 187 or 188 or 193 or 194 or 195 or 197 or 176),"passive learning emitted no active combat frames");
 if(args.Contains("interop"))
 {
  Check(client.TryOpenRootWeaponSupply(24849),"interop actual supplier open for real stick1009");
  Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value is{CanGrant:true},"interop actual supplier contact");
  Check(client.TryGrantRootWeapons(),"interop explicit ordinary weapons grant");
  Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value is{HasExtension:true}&&client.EquipmentState!.Items.Any(i=>i.TypeId==1009),"interop actual instance8 stick1009 in inventory");
  Until(()=>client.ChanyuanLearning.Value is{Status:"collecting",CollectedMs:>=3000 and<9000},"interop actual1010 partial3s before sole53 cast",10);
  Check(Ledger()!.Ticks.Count==0,"interop no45 tick before sole53 cast interrupts first partial");
  var before53=InteropWindow();interopBefore53Epoch=before53.Epoch;interopBefore53Runtime=before53.Runtime;
  Check(before53.FirstMs is not null&&before53.LastMs-before53.FirstMs>=3000,"actual Host owns partial window before sole53");
  RecordInteropWindow("before sole53 actual187");
  interopFirstCastAt=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
 }
 Until(()=>client.CanCastWuxiang,"real53 ready before depletion");
 int depletionStart=wire.Observations.Count;
 Check(client.TryCastWuxiang(),"real original187 self53 drains100MP");
 Until(()=>!client.WuxiangPending&&client.WuxiangState is{ActiveUntilMs:>0},"real53 terminal active pool");
 lock(Gate())
 {
  var cast=host.Store.State.MobileMetricRecords[character].Wuxiang!.Casts.Last();
  Check(cast.Before.Mp-cast.After.Mp==100,"actual53 durable100MP debit no fixture injection");
 }
 if(args.Contains("interop"))
 {
  Until(()=>client.ChanyuanLearning.Value is{CollectedMs:<3000},"interop sole53 cast clears old partial window",5);
  Check(Ledger()!.Ticks.Count==0,"interop53 clear cannot bank old3s as a completed window");
  Until(()=>{var w=InteropWindow();return w.Runtime==interopBefore53Runtime&&w.Epoch>interopBefore53Epoch&&(w.FirstMs is null||w.FirstMs>=interopFirstCastAt);},"actual53 server activity epoch and fresh/no-window observed",5);
  RecordInteropWindow("after sole53 actual197");
 }
 Until(()=>Ledger()!.Ticks.Count==1&&client.ChanyuanLearning.Value!.CompletedWindows==1,"actual ten-second source-owner extraMP window",25);
 var tick=Ledger()!.Ticks.Single();
 Check(tick.Samples[^1].NowMs-tick.Samples[0].NowMs>=10000,"full continuous actual10s witness");
 if(args.Contains("interop"))Check(tick.Samples[0].NowMs>=interopFirstCastAt,"interop first recovery starts after real53 not old partial");
 Check(tick.MpAfter-tick.MpBefore==40&&tick.MpAfter<=tick.MaxMp,"extra40 separately conserved under actual maxMP");
 Check(tick.Samples[^1].Mp==tick.MpBefore&&tick.Samples.Zip(tick.Samples.Skip(1)).All(p=>p.Second.Mp>=p.First.Mp),"window original idle gains not overwritten");
 Check(idle.Values.SelectMany(x=>x).Any(x=>x.Before<10&&x.After==x.Before+1),"actual Host source5bca4f MP plus1 witness observed");
 var manaFrames=wire.Observations.Skip(depletionStart).Where(p=>!p.Upload&&p.Packet.Opcode==85&&new PacketReader(p.Packet.Payload).Guid()==client.HeroGuid).Select(p=>AttributeCodec.Decode(new(85,p.Packet.Payload),ObjectPropertyType.Hero)).ToArray();
 Check(manaFrames.Any(p=>p.Values.Any(v=>v.Index==5&&v.RawBits==(ulong)tick.MpAfter)&&p.Values.Any(v=>v.Index==6&&v.RawBits==(ulong)tick.MaxMp)),"real85 Hero fields5/6 publish committed MP and max");
 Check(client.Presentation.CurrentMp==tick.MpAfter,"production client applies actual recovered MP");
 Check(!wire.Observations.Skip(depletionStart).Any(p=>!p.Upload&&p.Packet.Opcode==176),"passive recovery never invents NPC hurt");
 if(!args.Contains("counter-death")&&!args.Contains("extended")&&!args.Contains("interop"))
 {
 var original=wire.Observations.Skip(before).Single(p=>p.Upload&&p.Packet.Opcode==2433).Packet;
 var learnJson=Json(Ledger());int replyStart=wire.Observations.Count;
 client.Connection.SendPacketAsync(original).GetAwaiter().GetResult();
 // Raw replay is deliberately collected at the wire, not fed as a fake local pending operation.
 long replayDeadline=Environment.TickCount64+3000;
 while(!wire.Observations.Skip(replyStart).Any(p=>!p.Upload&&p.Packet.Opcode==2434)&&Environment.TickCount64<replayDeadline)Thread.Sleep(2);
 Check(wire.Observations.Skip(replyStart).Any(p=>!p.Upload&&p.Packet.Opcode==2434),"committed learning replay wire");
 Check(Json(Ledger())==learnJson,"replay no second learning or receipt");
 Console.WriteLine("REPLAY raw duplicate collected; client strict unsolicited response intentionally not pumped further in this fixture stage");
 }
 else if(args.Contains("interop"))
 {
  ExerciseActualNewRoots();
 }
 else if(args.Contains("counter-death"))
 {
  ExerciseActualCounterDeath();
 }
 else
 {
  ExerciseReconnectFullCooldown(auth.Token);
 }
 AssertActualWorldMarker("scenario-final");
 Console.WriteLine($"MINGJING40_CHANYUAN_JOINT_{(args.Contains("interop")?"INTEROP":args.Contains("extended")?"EXTENDED":args.Contains("counter-death")?"COUNTER_DEATH":"BASIC")}_FINALPASS {checks}; actual ordinary NPC learning,53debit,10s extra40 plus source idle1; no full client GUI claim");
}
catch(Exception e){Console.WriteLine(e);File.WriteAllText(Path.Combine(output,"failure.txt"),e.ToString());CaptureInteropTarget("catch before rethrow");try{FlushSafeInteropEvidence();}catch(Exception capture){Console.WriteLine("SAFE_CAPTURE_FAILED "+capture.GetType().FullName);File.WriteAllText(Path.Combine(output,"capture-failure.txt"),capture.GetType().FullName);}throw;}
finally
{
 FlushSafeInteropEvidence();
 client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();foreach(var p in probes)p.Dispose();
}
