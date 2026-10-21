using UpgradeProcess.Tests;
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
string safePhase="startup_public_inputs";
try
{
if(args.Length!=6)throw new ArgumentException("source-root original-maps fresh-output pipe-in pipe-out exact-role");
string inputHandle=args[3],outputHandle=args[4],processRole=args[5];
#if UPGRADE43
const int expectedCatalog=43;const string expectedRole="upgrade43";
#else
const int expectedCatalog=40;const string expectedRole="seed40";
#endif
if(processRole!=expectedRole||MobileBladeRootCombatContract.ActionCatalogVersion!=expectedCatalog)throw new InvalidDataException("child_version_role_mismatch");
safePhase="startup_secret_pipe";
var processSecret=UpgradeProcess.Tests.PipeTransfer.ReadSecret(inputHandle,expectedRole);
safePhase="startup_runtime_pins";
UpgradeProcess.Tests.RuntimePins.Require();
args=[args[0],args[1],args[2],"endurance","interop"];
bool standard=false,field=false,endurance=true;
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(processRole=="seed40"?Directory.Exists(output):!Directory.Exists(save)||Directory.GetFileSystemEntries(output).Length!=1)throw new IOException("fresh_or_exact_clone_output_required");
Directory.CreateDirectory(output);
var preConstructFiles=processRole=="upgrade43"?StoppedFiles.Read(save):null;
int completed=0;string finalWorldSha="";bool hostDisposed=false,probesDisposed=false;
int checks=0;uint character=processSecret.Character;
void Check(bool ok,string label){safePhase="assert: "+label;if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true",standard?"--mobile-blade-root-combat":field?"--mobile-blade-root-field":"--mobile-blade-root-endurance","true"];
safePhase="startup_launch_options";
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("CLI");
var projection=options.Projection;if(processRole=="seed40")MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootCombat:standard,bladeRootField:field,bladeRootEndurance:endurance);
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
AuthRequest? firstAuthentication=null;
BusinessServer NewHost()
{var value=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));value.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);value.BeforeHandle=packet=>{if(firstAuthentication is null&&packet.Opcode==Op.AuthRegister)firstAuthentication=WireJson.Decode<AuthRequest>(packet.Payload);};return value;}
safePhase="startup_host_constructor";
var host=NewHost();BladeRootWireProbe? wire=null;var probes=new List<BladeRootWireProbe>();
BladeRootWireProbe NewWire(){var p=new BladeRootWireProbe(host.Port);probes.Add(p);return p;}
safePhase="startup_production_client";
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootCombat:standard,enableBladeRootField:field,enableBladeRootEndurance:endurance);
MobileTumoDemoState? RootState()=>standard?client.BladeRootCombatState:field?client.BladeRootFieldState:client.BladeRootEnduranceState;
bool RootPending()=>standard?client.BladeRootCombatPending:field?client.BladeRootFieldPending:client.BladeRootEndurancePending;
string RootError()=>standard?client.BladeRootCombatError:field?client.BladeRootFieldError:client.BladeRootEnduranceError;
bool RequestRootState()=>standard?client.RequestBladeRootCombatState():field?client.RequestBladeRootFieldState():client.RequestBladeRootEnduranceState();
long lastPump=Stopwatch.GetTimestamp();string username=processSecret.Username,password=processSecret.Password;
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual()
{lock(Gate()){var owner=owners[character];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return(owner.Registry.CaptureMetric(owner.Handle).State,owner.Registry.InspectMetricQueue(owner.Handle),owner.Registry.IsMetricSpatialTransferReady(owner.Handle));}}
bool ActualIdle(){var a=Actual();return !a.State.Moving&&a.Queue.PendingCount==0&&a.Queue.RouteToken is null&&a.Ready;}
void Until(Func<bool> done,string label,int seconds=20)
{
 safePhase="wait: "+label;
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
Action<uint>? beforeInteropMetricObservation=null;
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
 host.BeforeMobileMetricHeartbeatForTest=id=>{FlushInteropHeartbeat();beforeInteropMetricObservation?.Invoke(id);var o=owners[id];interopHeartbeatOwner=id;interopBeforeHeartbeat=o.Registry.CaptureMetric(o.Handle).Resources;};
 host.AfterLifecycleTickBoundaryForTest=FlushInteropHeartbeat;
}
// Read-only diagnostic under the actual Host gate. Trigger labels below are
// test events, not invented source reasons; exact Live/DisplayStatus is recorded.
ChanyuanCrossCandidate.Tests.ChanyuanCrossCandidateAssertions.WindowObservation? Actual45()
{
 ChanyuanCrossCandidate.Tests.ChanyuanCrossCandidateAssertions.WindowCapture? captured;
 lock(Gate())captured=ChanyuanCrossCandidate.Tests.ChanyuanCrossCandidateAssertions.CaptureWindowUnderHostGate(host,Gate(),character);
 return ChanyuanCrossCandidate.Tests.ChanyuanCrossCandidateAssertions.MaterializeCapturedWindow(captured,BusinessStore.Json);
}
(string? Runtime,long Epoch,long? FirstMs,long? LastMs,string LiveStatus,string DisplayStatus) InteropWindow()
{var w=Actual45();return w is null?(null,-1,null,null,"not-captured","retired"):(w.Identity,w.InterruptionEpoch,w.FirstMs,w.LastMs,"not-captured",w.DisplayStatus);}
void RecordInteropWindow(string trigger)
{
 var w=Actual45();object resource;
 lock(Gate()){var o=owners[character];var m=o.Registry.IsLive(o.Handle)?o.Registry.CaptureMetric(o.Handle):null;var stored=host.Store.State.MobileMetricRecords[character];resource=new{stored.Revision,stored.Resources,rootRevision=m?.RootRevision,live=m?.Resources,completed45=stored.Chanyuan?.Ticks.Count??0,totalSourceIdleCredits=interopIdleCredits};}
 Console.WriteLine("PROCESS45_WINDOW "+Json(new{trigger,identity=w?.Identity,w?.PeerId,w?.Started,w?.UnixBase,w?.InterruptionEpoch,w?.DisplayStatus,w?.BindingJson,w?.SampleJson,w?.FirstMs,w?.LastMs,resource}));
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
 ChanyuanCrossCandidate.Tests.ChanyuanCrossCandidateAssertions.WindowCapture? capture;
 lock(Gate())capture=ChanyuanCrossCandidate.Tests.ChanyuanCrossCandidateAssertions.CaptureWindowUnderHostGate(host,Gate(),character);
 var c=capture??throw new InvalidDataException("actual_selected45_runtime_required");
 var window=c.BindingReference is null?null:new ChanyuanWindow((ChanyuanBinding)c.BindingReference,c.SampleReferences.Cast<ChanyuanSample>().ToArray());
 return(c.Identity,c.Started,c.UnixBase,c.ScopeReference,(NewMobileRuntimeHandle)c.RuntimeReference,c.InterruptionEpoch,window);
}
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
 Console.WriteLine("INTEROP_ACTUAL_RESELECT_BOUNDARY "+Json(new{retiredIdentity=retiring.Identity,newIdentity=entered.Identity,entered.Started,entered.UnixBase,sourceScopeRef=TargetRef(entered.Scope),sourceRuntimeRef=TargetRef(entered.Runtime),client.ScopeEpoch,beforeSelectUtc,beforeSelectTicks}));
 RecordInteropWindow("after actual reselect fresh runtime");AwaitInteropTarget("actual reselection");
 lock(Gate())Check(Json(new{Casts=AttackLedger(),Qi=host.Store.State.MobileAggregatedQiExtensions?.GetValueOrDefault(character),Legacy=host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character),Learned=Ledger()})==before,"interop ordinary reselection preserves all attack/Qi/45 durable history");
}
Action? pendingAcceptedObservation=null;
var jointReceipts=new List<object>();
StoredMobileTumoCast InteropCast(int display,int gs,uint weapon,int cost)
{
 Equip(weapon);Refresh();AwaitInteropTarget("before root "+gs);Until(()=>CurrentInteropTarget() is{} current&&client.CanCastBladeRootEndurance(current,display),"interop exact actual cast preflight "+display);
 int ordinal,mpStart,idleStart,gasStart,tickCount;string prefix;
 lock(Gate()){ordinal=AttackLedger().Casts.Count;prefix=Json(AttackLedger().Casts.ToArray());mpStart=InteropResources().Mp;idleStart=interopIdleCredits;gasStart=AttackLedger().Gas!.Value;tickCount=Ledger()!.Ticks.Count;}
 int begin=wire!.Observations.Count;
 var before45=InteropWindow();long actual187At=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();RecordInteropWindow("before actual187 root "+gs);
 Check(client.TryCastBladeRootEndurance(InteropTarget(),display),"interop actual187 "+display);
 if(pendingAcceptedObservation is not null){Until(()=>{lock(Gate())return AttackLedger().Casts.Count==ordinal+1;},"actual firstv5 accepted exists before primary",5);pendingAcceptedObservation();}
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
 foreach(var root in new[]{(Display:11793,Gs:107,Weapon:1005u,Cost:4),(Display:11803,Gs:2337,Weapon:1009u,Cost:1)})
 {
  InteropRetireEngagement();Equip(1010);npc=host.CaptureOrdinaryCreature(8,28732);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
  Until(()=>client.ChanyuanLearning.Value is{Status:"collecting",CollectedMs:>=3000 and<9000},"interop real partial1010 window before equipment "+root.Gs,10);
  Check(Ledger()!.Ticks.Count==firstTickCount,"interop no premature45 benefit in partial window "+root.Gs);
  Equip(root.Weapon);if(root.Weapon!=1010)Until(()=>client.ChanyuanLearning.Value is{Status:"weapon_required",CollectedMs:0},"interop real98 clears1010 partial window "+root.Gs,5);
  InteropCast(root.Display,root.Gs,root.Weapon,root.Cost);
  lock(Gate())Check(Json(host.Store.State.MobileAggregatedQiExtensions![character])==qi&&Json(host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character))==legacy&&Json(AttackLedger().Casts.Take(prefixCount).ToArray())==prefix&&Ledger()!.Ticks.Count==firstTickCount,"interop new root preserves real Qi owner/balance/receipt prefix and cannot bank45 "+root.Gs);
 }
 Equip(1005);Refresh();
 Until(()=>client.ChanyuanLearning.Value is{Status:"weapon_required",CollectedMs:0},"seed final1005 makes45 ineligible",5);
 Check(AttackLedger().Casts.Select(c=>c.SourceSkillId).SequenceEqual(new int?[]{2367,2374,2376,107,2337}),"seed exact five actual attack receipts");
 Check(AttackLedger().Casts.Sum(c=>c.MpBefore-c.MpAfter)==16&&Ledger()!.Ticks.Count==1&&host.Store.State.MobileMetricRecords[character].Wuxiang!.Casts.Count==1,"seed actual attackMP16 separate53MP100 and one40tick");
 Check(Json(new{AttackLedger().MingjingPolicyId,AttackLedger().MingjingPolicySha256,AttackLedger().MingjingPolicyFirstSequence})==firstMingjingMarker,"seed2367 first marker unchanged");
 StopAndFreeze(false);

}

// Explicit full stop; final43 may also construct an additional cold Host without Start.
void StopAndFreeze(bool finalCold)
{
 var retired=owners[character];string oldAttacks,old45,oldV4;
 lock(Gate()){oldAttacks=Json(AttackLedger());old45=Json(Ledger());oldV4=Json(host.Store.State.MobileAggregatedQiExtensions?.GetValueOrDefault(character));}
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"process actual CharacterLeave");
 Check(Actual45() is null&&!retired.Registry.IsLive(retired.Handle),"process runtime and45owner actually retired");
 client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();hostDisposed=true;
 foreach(var p in probes)p.Dispose();probesDisposed=true;
 interopHeartbeatOwner=0;interopBeforeHeartbeat=null;
 var files=StoppedFiles.Read(save);var stopped=JsonSerializer.Deserialize<OnlineState>(files["business-world.json"],BusinessStore.Json)??throw new InvalidDataException("stopped_state_missing");BusinessStore.Validate(stopped);
 Check(Json(stopped.MobileTumoCasts![character])==oldAttacks&&Json(stopped.MobileMetricRecords[character].Chanyuan)==old45&&Json(stopped.MobileAggregatedQiExtensions?.GetValueOrDefault(character))==oldV4,"process stopped attack45v4prefix unchanged");
 Check(stopped.MobileMetricRecords[character].Resources.Hp>0&&stopped.MobileMetricRecords[character].Resources.MaxMp-stopped.MobileMetricRecords[character].Resources.Mp>=(finalCold?0:40),"process stopped actual alive sufficient40headroom");
 if(finalCold)
 {
  owners.Clear();host=NewHost();hostDisposed=false;BusinessStore.Validate(host.Store.State);
  Check(Json(host.Store.State)==Json(stopped)&&StoppedFiles.Same(files,save,true),"final43 cold full semantic state businessbytes heldlease metadata");
  Check(Actual45() is null,"final43 cold no runtime no partial bank");
  host.DisposeAsync().AsTask().GetAwaiter().GetResult();hostDisposed=true;
  Check(StoppedFiles.Same(files,save,false),"final43 cold disposed all files bytes includinglock exact");
 }
 string? recovery=null;
#if UPGRADE43
 recovery=Json(stopped.MobileAggregatedQiRecovery?.GetValueOrDefault(character));
#endif
 finalWorldSha=StoppedFiles.Hash(files["business-world.json"]);completed=1;
 File.WriteAllText(Path.Combine(output,"stopped-gameplay.json"),Json(new{catalog=expectedCatalog,character,Chanyuan=stopped.MobileMetricRecords[character].Chanyuan,Attacks=stopped.MobileTumoCasts![character],QiV3=stopped.MobileAggregatedQi?.GetValueOrDefault(character),QiV4=stopped.MobileAggregatedQiExtensions?.GetValueOrDefault(character),QiV5Json=recovery,self53=stopped.MobileMetricRecords[character].Wuxiang,counters=stopped.MobileMetricRecords[character].RootEnemyCombat,resources=stopped.MobileMetricRecords[character].Resources,finalWorldSha,finalCold}));
}

#if UPGRADE43
void ExerciseRealUpgrade43()
{
 var files=preConstructFiles??throw new InvalidDataException("upgrade_clone_before_required");
 var old=JsonSerializer.Deserialize<OnlineState>(files["business-world.json"],BusinessStore.Json)??throw new InvalidDataException("upgrade_old_state_missing");BusinessStore.Validate(old);
 var oldMetric=old.MobileMetricRecords[character];var oldLearned=oldMetric.Chanyuan??throw new InvalidDataException("old45grant_required");var oldCasts=old.MobileTumoCasts![character];var oldV4=old.MobileAggregatedQiExtensions![character];
 Check(Json(host.Store.State)==Json(old)&&StoppedFiles.Same(files,save,true),"new43 constructor full old40 state businessbytes and exact heldlock metadata");
 Check(oldMetric.Chanyuan is{Ticks.Count:1}&&oldCasts.Casts.Select(c=>c.SourceSkillId).SequenceEqual(new int?[]{2367,2374,2376,107,2337})&&oldMetric.Wuxiang is{Casts.Count:1},"upgrade uses this fresh real five-root one53 one45 seed");
 Check(oldV4.Current==0&&oldV4.Revision==2&&old.MobileAggregatedQiRecovery is null&&oldCasts.Casts.All(c=>c.AggregatedQiRecovery is null),"old highest v4 real0rev2 with no v5 suffix");
 Check(host.Store.State.MobileAggregatedQiRecovery is null&&Actual45() is null,"new43 cold no v5 backfill or runtime window");
 string oldGrant=Json(oldLearned.Grant),oldTicks=Json(oldLearned.Ticks.ToArray()),oldAttackPrefix=Json(oldCasts.Casts.ToArray()),oldV4Json=Json(oldV4),oldV3Json=Json(old.MobileAggregatedQi?.GetValueOrDefault(character));
 string MarkerProjection(StoredMobileTumoCasts x)=>Json(new{x.MingjingPolicyId,x.MingjingPolicySha256,x.MingjingPolicyFirstSequence,x.GunsaoPolicyId,x.GunsaoPolicySha256,x.GunsaoPolicyFirstSequence,x.BawangPolicyId,x.BawangPolicySha256,x.BawangPolicyFirstSequence,x.BawangValuePolicyId,x.BawangValuePolicySha256,x.BawangValuePolicyFirstSequence});
 string oldMarkers=MarkerProjection(oldCasts);
 void OldPrefixes(string label)
 {
  object[] snapshot;
  lock(Gate())snapshot=[AttackLedger().Casts.Take(oldCasts.Casts.Count).ToArray(),Ledger()!.Grant,Ledger()!.Ticks.Take(oldLearned.Ticks.Count).ToArray(),host.Store.State.MobileAggregatedQiExtensions![character],host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character)!,AttackLedger()];
  Check(Json(snapshot[0])==oldAttackPrefix&&Json(snapshot[1])==oldGrant&&Json(snapshot[2])==oldTicks&&Json(snapshot[3])==oldV4Json&&Json(snapshot[4])==oldV3Json&&MarkerProjection((StoredMobileTumoCasts)snapshot[5])==oldMarkers,label);
 }
 int idleAtStart=interopIdleCredits;AttachInteropHeartbeat();host.StartAsync().GetAwaiter().GetResult();
 Check(host.Store.State.MobileMetricRecords[character].Resources==oldMetric.Resources&&Ledger()!.Ticks.Count==1&&host.Store.State.MobileAggregatedQiRecovery is null,"new43 StartAsync no offline MP no historical action or v5 backfill");
 wire=NewWire();Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"new43 real production Networking TCP");
 var auth=Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.PlayerRootCatalogVersion==43&&auth.BladeRootEnduranceAccepted&&MobileChanyuanLearningContract.Capability(auth.ChanyuanPolicyId,auth.ChanyuanVersion,auth.ChanyuanSha256),"new43 real same-account Login current43 plus exact45 cap");
 Check(Json(host.Store.State.Accounts)==Json(old.Accounts)&&host.Store.State.Characters.Count==old.Characters.Count,"actual Login not Register and credential records unchanged");
 Check(host.Store.State.MobileMetricRecords[character].Resources==oldMetric.Resources&&Ledger()!.Ticks.Count==1&&host.Store.State.MobileAggregatedQiRecovery is null,"new43 Login before selection no offline grant or v5");
 wire.SetTrackedHero(character);Enter(true);Refresh();AssertActualWorldMarker("new43 selected");
 var loginRuntime=Actual45()??throw new InvalidDataException("new43_actual45_runtime_missing");
 Check(client.ChanyuanLearning.Value is{Learned:true,Status:"weapon_required",CollectedMs:0}&&loginRuntime.BindingJson is null,"new43 actual1005 cannot collect45 after Login");
 Check(RootState() is{ActionCatalogVersion:43,Definitions.Length:25,AggregatedQi:{Activated:true,Current:0,Revision:2}}&&MobileAggregatedQiRecoveryWireContract.MatchesState(RootState(),MobileBladeRootEnduranceContract.RuntimeMode),"actual43 live world50 catalog25 v5view read-through realv4 balance0rev2");
 Check(host.Store.State.MobileAggregatedQiRecovery is null&&AttackLedger().Casts.All(c=>c.AggregatedQiRecovery is null),"Auth Select Refresh read-through must not create v5owner or stamps");
 Check(InteropResources().Mp==oldMetric.Resources.Mp+interopIdleCredits-idleAtStart&&Ledger()!.Ticks.Count==1,"only actual source-idle credit after cold Login no offline45");
 Check(!wire.Observations.Any(p=>p.Packet.Opcode is 187 or 188 or 193 or 194 or 195 or 197 or 176),"new43 Login selection no old active action replay");OldPrefixes("all old45 attack marker Qi prefixes exact before firstv5");
 var oldV3Pure=old.MobileAggregatedQi?.GetValueOrDefault(character) is{} v3?MobileAggregatedQiStorePolicy.ToPure(v3):null;
 var expectedAnchor=AggregatedQiRecoveryReducer.Anchor(oldV3Pure,MobileAggregatedQiExtensionStorePolicy.ToPure(oldV4));
 object? actualAccepted=null;
 // First actual committed sequence observation only. Never select a later
 // successful-looking pending sample or block/advance the source scheduler.
 long expectedFirstV5Sequence=oldCasts.Casts[^1].Sequence+1,firstV5ObservedAt=0,firstV5ObservedUnixMs=0;
 var expectedSelected45=Actual45()??throw new InvalidDataException("firstv5_selected_runtime_missing");
 string? firstV5CaptureFailure=null;
 StoredMobileTumoCast? firstV5Receipt=null;StoredAggregatedQiRecoveryOwner? firstV5Owner=null;
 ChanyuanCrossCandidate.Tests.ChanyuanCrossCandidateAssertions.WindowCapture? firstV5Selected=null;
 beforeInteropMetricObservation=id=>
 {
  if(id!=character||firstV5ObservedAt!=0)return;
  // This existing production callback runs under the exact Host gate. No
  // serialization, I/O, waits, clocks advanced, writes or validation in this body.
  if(!Monitor.IsEntered(Gate())){firstV5CaptureFailure="exact_host_gate_missing";firstV5ObservedAt=Stopwatch.GetTimestamp();return;}
  var casts=host.Store.State.MobileTumoCasts![character].Casts;
  if(casts.Count==0||casts[^1].Sequence<expectedFirstV5Sequence)return;
  firstV5ObservedAt=Stopwatch.GetTimestamp();firstV5ObservedUnixMs=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
  try
  {
   firstV5Receipt=casts[^1];
   firstV5Selected=ChanyuanCrossCandidate.Tests.ChanyuanCrossCandidateAssertions.CaptureWindowUnderHostGate(host,Gate(),character);
   if(host.Store.State.MobileAggregatedQiRecovery?.GetValueOrDefault(character) is not{} owner){firstV5CaptureFailure="published_v5owner_missing";return;}
   if(owner.Receipts.Length>2){firstV5CaptureFailure="published_v5owner_receipts_exceeds2";return;}
   firstV5Owner=owner with{Receipts=owner.Receipts.ToArray()};
  }
  catch(Exception capture){firstV5CaptureFailure="finite_capture_type:"+capture.GetType().Name;}
 };
 pendingAcceptedObservation=()=>
 {
  Until(()=>{lock(Gate())return firstV5ObservedAt!=0;},"first actual core heartbeat observes newv5 sequence",5);
  StoredMobileTumoCast? receipt;StoredAggregatedQiRecoveryOwner? recovery;
  ChanyuanCrossCandidate.Tests.ChanyuanCrossCandidateAssertions.WindowCapture? selected;
  string? captureFailure;long observedAt,observedUnix;
  lock(Gate()){receipt=firstV5Receipt;recovery=firstV5Owner;selected=firstV5Selected;captureFailure=firstV5CaptureFailure;observedAt=firstV5ObservedAt;observedUnix=firstV5ObservedUnixMs;beforeInteropMetricObservation=null;}
  // Materialization and every boolean/diagnostic occur outside the gate and
  // use the retained first sample, never the now-later live ledger.
  var actualSelected=ChanyuanCrossCandidate.Tests.ChanyuanCrossCandidateAssertions.MaterializeCapturedWindow(selected,BusinessStore.Json);
  bool sameSelected=actualSelected is not null&&actualSelected.Character==character&&actualSelected.PeerId==expectedSelected45.PeerId&&actualSelected.Identity==expectedSelected45.Identity&&ReferenceEquals(actualSelected.ScopeReference,expectedSelected45.ScopeReference)&&ReferenceEquals(actualSelected.RuntimeReference,expectedSelected45.RuntimeReference);
  bool isExpectedSequence=receipt?.Sequence==expectedFirstV5Sequence,isPending=receipt?.Status=="pending",hasNoRootImpact=receipt is not null&&receipt.RootImpact is null,hasStamp=receipt?.AggregatedQiRecovery is not null,isDefinition=receipt?.DefinitionId==MobileAggregatedQiRecoveryContract.MeihuaDefinitionId;
  File.WriteAllText(Path.Combine(output,"first-v5-first-observation.json"),Json(new{boundary="actual BeforeMobileMetricHeartbeatForTest, first seen committed sequence",observedAt,observedUnix,frequency=Stopwatch.Frequency,expectedFirstV5Sequence,captureFailure,sameSelected,isExpectedSequence,isPending,hasNoRootImpact,hasStamp,isDefinition,selected=actualSelected is null?null:new{actualSelected.Character,actualSelected.PeerId,actualSelected.Identity,actualSelected.Started,actualSelected.UnixBase,actualSelected.InterruptionEpoch,actualSelected.DisplayStatus},receipt,recovery}));
  Check(captureFailure is null&&sameSelected&&isExpectedSequence&&receipt is not null&&recovery is not null,"firstv5 finite sample belongs to actual selected owner runtime and sequence");
  Check(isPending&&hasNoRootImpact&&hasStamp&&isDefinition,"first realv5 accepted before primary has exact own stamp");
  var r=recovery!;var c=receipt!;
  Check(r.OpeningCurrent==oldV4.Current&&r.OpeningRevision==oldV4.Revision&&r.Current==oldV4.Current&&r.Revision==oldV4.Revision&&r.Receipts.Length==0&&Json(r.Upgrade.Prefix)==Json(expectedAnchor),"firstv5 accepted inherits complete actual highestv4 anchor not Initial1");
  actualAccepted=new{c.Sequence,c.OperationId,c.DefinitionId,c.ConfigurationDigest,c.AggregatedQiRecovery,recovery=r,observedAt,observedUnix};
 };
 var newMeihua=InteropCast(11063,2374,1005,1);pendingAcceptedObservation=null;
 var afterV5=host.Store.State.MobileAggregatedQiRecovery![character];
 Check(actualAccepted is not null&&afterV5.Current==1&&afterV5.Revision==3&&afterV5.Receipts.Length==1&&afterV5.Receipts[0].RequestedDelta==1&&afterV5.Receipts[0].AppliedDelta==1&&afterV5.Receipts[0].Reason==AggregatedQiRecoveryReason.MeihuaPrimaryCommittedGain&&newMeihua.AggregatedQiRecovery?.PrimaryGainSourceSkill==2377,"first legalv5 primary adds exactly one source2377 gain to old0rev2");
 OldPrefixes("firstv5 wholeCommit preserves all old45 2367 1072337 v4 history");
 File.WriteAllText(Path.Combine(output,"first-v5-opening.json"),Json(new{actualAccepted,afterPrimary=afterV5,newMeihua.RootImpact}));
 Check(InteropResources().Mp==oldMetric.Resources.Mp-1+interopIdleCredits-idleAtStart&&Ledger()!.Ticks.Count==1,"actualv5 MP1 and source idle separate no45 window on1005");
 // Retire actual NPC engagement by ordinary Leave/select, not healing or erasing counters.
 InteropRetireEngagement();var created=Actual45()??throw new InvalidDataException("upgrade_final_runtime_missing");
 Check(created.Identity!=loginRuntime.Identity&&created.BindingJson is null&&created.DisplayStatus=="weapon_required","new actual reselected runtime has no1005 window");
 Equip(1010);Refresh();Until(()=>Actual45()?.SampleJson.Length>0,"real1010 creates new source45 prefix",5);
 var prefix=Actual45()??throw new InvalidDataException("upgrade_actual45_prefix_missing");
 Check(prefix.Identity==created.Identity&&prefix.Started==created.Started&&prefix.UnixBase==created.UnixBase&&ReferenceEquals(prefix.RuntimeReference,created.RuntimeReference)&&ReferenceEquals(prefix.ScopeReference,created.ScopeReference)&&prefix.InterruptionEpoch>created.InterruptionEpoch,"actual98 new45 window bound to same selected runtime and newequipment epoch");
 string attacksBefore=Json(AttackLedger()),v5Before=Json(afterV5);int mpBefore=InteropResources().Mp,idleBefore=interopIdleCredits;
 Check(InteropResources().MaxMp-mpBefore>=40,"actual43 enough headroom for exact40 without edits");
 File.WriteAllText(Path.Combine(output,"actual45-created-prefix.json"),Json(new{created.Character,created.PeerId,created.Identity,created.Started,created.UnixBase,created.InterruptionEpoch,created.DisplayStatus,prefix.BindingJson,prefix.SampleJson,prefix.FirstMs,prefix.LastMs,newEquipmentEpoch=prefix.InterruptionEpoch}));
 Until(()=>Ledger()!.Ticks.Count==2,"new43 independent full10s after true process upgrade",20);
 var tick=Ledger()!.Ticks[^1];var current=Actual45()??throw new InvalidDataException("upgrade_tick_runtime_missing");
 Check(tick.Samples.Count<=MobileChanyuanContract.MaximumSamples,"finaltick explicit finite1024 bound before replay");
 ChanyuanCrossCandidate.Tests.ChanyuanCrossCandidateAssertions.RequireTickFromObservedPrefix(prefix,current,tick,2,BusinessStore.Json);
 Check(tick.MpAfter-tick.MpBefore==40,"new43 exact40 not oldpartial or offlinebank");Until(()=>client.Presentation.CurrentMp==InteropResources().Mp,"new43 actual HeroMP publication consumed");
 Check(InteropResources().Mp==mpBefore+40+interopIdleCredits-idleBefore,"new43 actual source-idle and40 separately conserved");
 Check(Json(AttackLedger())==attacksBefore&&Json(host.Store.State.MobileAggregatedQiRecovery![character])==v5Before,"new43 recovery wholeCommit keeps complete v5suffix and all attacks");
 OldPrefixes("all old prefixes preserved after new43 recovery");
 Check(idle.Values.SelectMany(x=>x).Any(x=>x.PC==0x5bca4f&&x.Slot==IdleAttributeSlot.Mp&&x.After==x.Before+1),"new43 actual original idle source1 observed");
 File.WriteAllText(Path.Combine(output,"actual45-final-tick.json"),Json(tick));
 StopAndFreeze(true);
}
#endif

long interopFirstCastAt=0,interopBefore53Epoch=-1;string? interopBefore53Runtime=null;
try
{
 if(processRole=="upgrade43")
 {
#if UPGRADE43
  ExerciseRealUpgrade43();
#else
  throw new InvalidOperationException("wrong_child_role");
#endif
 }
 else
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
 }
catch(Exception error)
{
 completed=0;Environment.ExitCode=1;
 Console.WriteLine("CHILD_FAILED "+error.GetType().Name);
 File.WriteAllText(Path.Combine(output,"failure.json"),Json(new{stage="child",safePhase,exceptionType=error.GetType().FullName,code="actual_process_scenario_stopped"}));
 try{if(!hostDisposed)CaptureInteropTarget("failure safe target boundary");FlushSafeInteropEvidence();}catch(Exception capture){File.WriteAllText(Path.Combine(output,"capture-failure.txt"),capture.GetType().FullName);}
}
finally
{
 try{FlushSafeInteropEvidence();client.Disconnect();if(!hostDisposed){host.DisposeAsync().AsTask().GetAwaiter().GetResult();hostDisposed=true;}if(!probesDisposed){foreach(var p in probes)p.Dispose();probesDisposed=true;}}
 catch(Exception cleanup){completed=0;Environment.ExitCode=1;File.WriteAllText(Path.Combine(output,"cleanup-failure.txt"),cleanup.GetType().FullName);}
}
safePhase="final_public_pipe_receipt";
UpgradeProcess.Tests.PipeTransfer.Report(outputHandle,processSecret,character,completed==1,completed==1?"":"actual_child_failed",checks,finalWorldSha);
processSecret.Username="";processSecret.Password="";username="";password="";

}
catch(Exception earlyError)
{
 Console.Error.WriteLine("CHILD_EARLY_FAILURE "+JsonSerializer.Serialize(new{safePhase,exceptionType=earlyError.GetType().FullName,code="child_startup_or_final_boundary_stopped"}));
 Environment.ExitCode=1;
}
