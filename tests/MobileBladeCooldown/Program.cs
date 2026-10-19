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
if(args.Length!=4)throw new ArgumentException("source-root original-maps fresh-output legacy145-save");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;uint character=0,targetUid=28732;


void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool denied=false;try{action();}catch(Exception e)when(e is ArgumentException or InvalidDataException){denied=true;}Check(denied,label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("CLI");
Check(options.EnableBladeRootEndurance&&!options.EnableBladeRootCombat&&options.EnableMultiCornerPath&&options.EnableBoundedPortalLifetimeTransfer&&!options.EnableCombatPractice&&!options.EnableSourceLoop,"isolated default-off capability with exact existing transport parents");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-combat-practice","true"]),"old six-skill profile cannot mix");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-blade-action-demo","true"]),"no-damage demo remains exclusive");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-blade-root-combat","true"]),"single target RootCombat remains exclusive");
var oldCli=cli.Select(v=>v=="--mobile-blade-root-endurance"?"--mobile-blade-root-combat":v).ToArray();
var oldOptions=MobileBootstrapLaunch.Parse(oldCli)!;Check(oldOptions.EnableBladeRootCombat&&!oldOptions.EnableBladeRootEndurance,"old menu23 retains single-target capability");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-blade-root-field","true"]),"Field29 profile remains exclusive");
Check(MobileBladeRootEnduranceContract.IsTargetHealthValid(MobileBladeRootEnduranceContract.TargetHealth)&&MobileBladeRootEnduranceContract.TargetHealth.MaxHp==1440,"exact NEW144x10 health policy");
Check(BladeRootEnduranceDefinitions.Tumo.ConfigurationDigest!=BladeRootCombatDefinitions.Tumo.ConfigurationDigest&&BladeRootEnduranceDefinitions.Wubu.ConfigurationDigest!=BladeRootCombatDefinitions.Wubu.ConfigurationDigest,"health1440 receives distinct definition digests");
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
void CheckHealthPolicy()
{
 var view=client.BladeRootEnduranceState!;
 Check(view.Targets is null&&view.TargetUid==28732&&MobileBladeRootEnduranceContract.IsTargetHealthValid(view.TargetHealth),"negotiated single target policy and no field directory");
 var actual=host.CaptureOrdinaryCreature(8,targetUid);
 Check(actual.Configuration.SpawnId==28732&&actual.Configuration.PrototypeId==1183&&actual.Configuration.ModelId==4058&&actual.ResourceState.MaxHp==1440&&host.InspectMobileCombatRespawnWait(targetUid).DelayFrames==540,"actual same source identity and fixed1440/540 policy");
}
New_OrdinaryObject Target()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10))??throw new Exception("known Enemy absent");
void Equip(uint type,bool expected)
{
 var equipment=client.EquipmentState!;long seq=client.BladeRootEnduranceState!.StateSequence;int start=wire!.Observations.Count;
 var item=equipment.Items.Single(i=>i.TypeId==type);
 Check((item.Storage==0)!=expected,"actual source item location before explicit swap "+type);
 Check(client.RequestEquipment(equipment,item),"actual"+(expected?98:100)+" type="+type);
 Until(()=>!equipment.Busy&&client.BladeRootEnduranceState is{Weapon:{} w}&&w.Approved==expected&&(!expected||w.Type==type)&&client.BladeRootEnduranceState.StateSequence>seq,"actual equipment and pushed definition qualification");
 var packets=wire.Observations.Skip(start).Where(p=>!p.Upload).ToArray();
 Check(packets.Where(p=>p.Packet.Opcode is 106 or 99 or 101 or 417).Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{106,expected?(ushort)99:(ushort)101,417})&&packets.SkipWhile(p=>p.Packet.Opcode!=417).Skip(1).Any(p=>p.Packet.Opcode==2961),"swap then ack then417 then fresh2961");
}
void SelectEquipment(uint type)
{
 var current=client.EquipmentState!.Items.SingleOrDefault(i=>i.Storage==0);
 if(current is not null){if(current.TypeId==type)return;Equip(current.TypeId,false);}
 Equip(type,true);
}

string Json<T>(T value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
MobileTumoDemoState Current()=>client.BladeRootEnduranceState??throw new InvalidOperationException("missing_current_state");
string LedgerJson()=>Json(Ledger());
string RngJson()=>Json(host.Store.State.MobileBladeRootCombats![character]);
MobileBladeGasSupplyRequest SupplyRequest()=>new()
{
 RequestId=Guid.NewGuid().ToString("N"),CharacterId=character,Generation=Current().Generation,
 MovementSession=Current().MovementSession,MapId=Current().MapId,PositionRevision=Current().PositionRevision,
 ExpectedOwnerRevision=Current().Revision,ExpectedGasRevision=Current().Gas!.Revision,ExpectedGasCurrent=Current().Gas!.Current
};
MobileBladeGasSupplyReply RawSupply(MobileBladeGasSupplyRequest request)
{
 int begin=wire!.Observations.Count;
 client.Connection.SendAsync(MobileBladeGasSupplyContract.Request,request).GetAwaiter().GetResult();
 Until(()=>wire.Observations.Skip(begin).Any(p=>!p.Upload&&p.Packet.Opcode==MobileBladeGasSupplyContract.Reply&&p.Packet.Json<MobileBladeGasSupplyReply>().RequestId==request.RequestId),"actual2963");
 // Pump the FIFO2961 as well; unmatched reply cannot create a refill authorization.
 Until(()=>wire.Observations.Skip(begin).Any(p=>!p.Upload&&p.Packet.Opcode==2961),"actual post-reply2961");client.Pump();
 return wire.Observations.Skip(begin).Single(p=>!p.Upload&&p.Packet.Opcode==MobileBladeGasSupplyContract.Reply).Packet.Json<MobileBladeGasSupplyReply>();
}
void Denied(MobileBladeGasSupplyRequest request,string code)
{
 string ledger=LedgerJson(),rng=RngJson();int begin=wire!.Observations.Count;
 var reply=RawSupply(request);
 Check(!reply.Accepted&&reply.Receipt is null&&reply.Code==code&&LedgerJson()==ledger&&RngJson()==rng,
  "actual gas refusal without receipt, debit or random advance: "+code);
 Check(!wire.Observations.Skip(begin).Any(p=>!p.Upload&&p.Packet.Opcode is 176 or 193 or 194 or 195 or 197),"refusal emits no combat packets; unrelated live85 is permitted");
}
void Cold()
{
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"idle actual Leave for cold load");
 string ledger=LedgerJson(),rng=RngJson();
 client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire!.Dispose();wire=null;
 host=NewHost();Check(LedgerJson()==ledger&&RngJson()==rng,"cold exact gas ledger and dual RNG, no replay");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);
 Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"cold actual TCP");
 Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"cold auth");Enter(true);Refresh();
 Check(!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 176 or 193 or 194 or 195 or 197),"cold sends no combat replay");
}
StoredMobileTumoCast Normal(bool pendingRefusal)
{
 Until(()=>client.CanCastBladeRootEndurance(Target(),11072),"source38 actual cooldown/range/equipment ready");
 int count=Ledger().Casts.Count,begin=wire!.Observations.Count;
 Check(client.TryCastBladeRootEndurance(Target(),11072),"actual38 accepted Gas2 request");
 Until(()=>Ledger().Casts.Count==count+1&&Current().PendingCastSerial!=0,"actual38 pending");
 if(pendingRefusal)
 {
  // The refusal may race a legitimate impact. Verify its gas/receipt invariants,
  // rather than falsely requiring the entire progressing cast ledger unchanged.
  var gas=MobileTumoDemoPolicy.Gas(host.Store.State,character);var rejected=RawSupply(SupplyRequest());
  Check(!rejected.Accepted&&rejected.Code==MobileBladeGasSupplyContract.PendingError&&Ledger().GasSupplies is null&&
   MobileTumoDemoPolicy.Gas(host.Store.State,character)==gas,"actual pending cast refuses supply and preserves accepted Gas debit");
 }
 Until(()=>Ledger().Casts[^1].Status=="resolved"&&!client.BladeRootEndurancePending,"actual normal197");
 var cast=Ledger().Casts[^1];var packets=wire.Observations.Skip(begin).Where(p=>!p.Upload).ToArray();
 Check(cast.SourceSkillId==38&&cast.GasCost==2&&cast.GasBefore!.Current-cast.GasAfter!.Current==2&&cast.MpBefore==cast.MpAfter&&cast.RootImpact is not null,
  "one source38 normal root consumes Gas2 and no MP");
 Check(packets.Count(p=>p.Packet.Opcode==176)==1&&packets.Count(p=>p.Packet.Opcode==197)==1,"one actual176 and normal197");
 Console.WriteLine("ROOT_ACCEPT "+Json(new{cast.Sequence,cast.AcceptedMs,cast.EndedMs,cast.GasBefore,cast.GasAfter,cast.CooldownReadyAtMs,cast.RootImpact}));return cast;
}
try
{
 // A real sealed145 cold artifact is read-only, not rewritten or credited.
 var historicalBytes=File.ReadAllBytes(args[3]);
 var historical=JsonSerializer.Deserialize<OnlineState>(historicalBytes,BusinessStore.Json)!;
 string historicalBefore=Json(historical);MobileTumoDemoPolicy.Open(historical,true,true,true,false,true);MobileTumoDemoPolicy.Validate(historical);
 Check(Json(historical)==historicalBefore&&historical.MobileTumoCasts!.Values.All(o=>o.Version==50&&o.GasSupplies is null&&o.GasPolicyId is null),
  "actual sealed145 v50 save opens without migration, new fresh identity or automatic gas credit");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);
 Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"existing Endurance TCP");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,"actual registration");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="补气测试",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"existing character creation unchanged");character=created.CharacterId;Enter(true);
 Check(Current().ActionCatalogVersion==18&&Ledger().Version==50&&Current().Gas is{Current:10,Revision:1}&&Ledger().GasSupplies is null&&Ledger().GasPolicyId is null,
  "catalog18 v50 exact legacy initial gas and missing new owner fields");
 Check(client.HasBladeTestGasSupply&&!client.CanRefillBladeTestGas,"explicit capability visible, full gas disables refill");
 Denied(SupplyRequest(),MobileBladeGasSupplyContract.FullError);
 SelectEquipment(1005);var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} target&&client.IsBladeRootEnduranceTarget(target),"current enemy");
 CheckHealthPolicy();var npc=host.CaptureOrdinaryCreature(8,targetUid);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 var first=Normal(true);string oldFirst=Json(first);long originalDeadline=first.CooldownReadyAtMs!.Value;
 Check(first.GasAfter is{Current:8,Revision:2}&&first.GasAfter.PolicyId==MobileLuohanRootContract.GasPolicyId&&Ledger().GasSupplies is null&&Ledger().GasPolicyId is null,"spent legacy Gas8 with no supply fields");
 // Stop and reopen the actual spent save before its first explicit supply.
 Cold();
 Check(Current().Gas==first.GasAfter&&Ledger().GasSupplies is null&&Ledger().GasPolicyId is null&&Json(Ledger().Casts[0])==oldFirst,
  "actual spent old-format cold save remains Gas8 and old frozen cast is exact");
 Check(client.CanRefillBladeTestGas,"spent existing save enables explicit K request without recreation");
 Denied(SupplyRequest() with{ExpectedGasRevision=1},MobileBladeGasSupplyContract.StaleError);
 // One deterministic pre-replace IO failure proves same-connection refusal and
 // private-proposal rollback; only the existing bounded persistence hook is used.
 string beforeFailure=LedgerJson();host.Store.BeforeReplace=()=>{if(typeof(BusinessServer).GetField("_mobilePracticeTargetValidator",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host) is null)return;host.Store.BeforeReplace=null;throw new IOException("injected_before_replace");};
 try{Denied(SupplyRequest(),"blade_root_gas_supply_save_failed");}finally{host.Store.BeforeReplace=null;}
 Check(LedgerJson()==beforeFailure,"failed durable replace gives no half refill");
 string oldCasts=Json(Ledger().Casts),rngBefore=RngJson();var cooldownBefore=Current().Cooldowns!.ToArray();
 int supplyStart=wire!.Observations.Count;
 bool commitAudited=false,otherDomainsUnchanged=false;
 host.Store.AfterWholeTransitionReplace=()=>
 {
  if(typeof(BusinessServer).GetField("_mobilePracticeTargetValidator",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host) is null)return;
  var next=JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(save,"business-world.json")),BusinessStore.Json)!;
  string Other(OnlineState s)=>Json(new{s.MobileMetricRecords,s.AdventurePlayers,s.Gameplay,s.MobileBladeRootCombats,s.MobileTumoWeapons,s.MobileDachengPassives,s.MobileTumoWorld});
  otherDomainsUnchanged=Other(host.Store.State)==Other(next)&&Json(host.Store.State.MobileTumoCasts![character].Casts)==Json(next.MobileTumoCasts![character].Casts);
  commitAudited=true;host.Store.AfterWholeTransitionReplace=null;
 };
 Check(client.TryRefillBladeTestGas()&&client.BladeTestGasRefillPending&&!client.TryRefillBladeTestGas(),"explicit request once, duplicate click blocked while pending");
 Until(()=>!client.BladeTestGasRefillPending&&Current().Gas is{Current:10,Revision:3},"accepted2963 then authorized2961");
 Check(commitAudited&&otherDomainsUnchanged,"actual durable-before-publish audit preserves HP/MP/actor/metric/CD/RNG/equipment/casts in the same Host gate");
 var reply=wire.Observations.Skip(supplyStart).Single(p=>!p.Upload&&p.Packet.Opcode==2963).Packet.Json<MobileBladeGasSupplyReply>();
 var supplied=Ledger().GasSupplies!.Single();
 Check(reply is{Accepted:true,Saved:true,WasReplay:false}&&reply.Receipt==supplied&&MobileBladeGasSupplyContract.IsReceiptValid(supplied)&&
  Current().Gas==supplied.GasAfter&&supplied.GasBefore==first.GasAfter&&Ledger().Revision==supplied.OwnerRevisionAfter,
  "real stable supply receipt authorizes exact legacy-to-refill policy and revision transition");
 Check(Json(Ledger().Casts)==oldCasts&&RngJson()==rngBefore&&Current().Cooldowns!.SequenceEqual(cooldownBefore)&&
  first.CooldownReadyAtMs==originalDeadline,
  "refill preserves all prior casts, MP, RNG and thirteen cooldown deadlines");
 var supplyPackets=wire.Observations.Skip(supplyStart).Where(p=>!p.Upload).ToArray();
 Check(Array.FindIndex(supplyPackets,p=>p.Packet.Opcode==2963)<Array.FindIndex(supplyPackets,p=>p.Packet.Opcode==2961)&&
  !supplyPackets.Any(p=>p.Packet.Opcode is 176 or 193 or 194 or 195 or 197),"accepted reply precedes2961 and emits no combat replay");
 var originalRequest=wire.Observations.Skip(supplyStart).Single(p=>p.Upload&&p.Packet.Opcode==2962).Packet.Json<MobileBladeGasSupplyRequest>();
 string fullLedger=LedgerJson();var replay=RawSupply(originalRequest);
 Check(replay is{Accepted:true,Saved:true,WasReplay:true}&&replay.Receipt==supplied&&LedgerJson()==fullLedger,"same operation replays one durable receipt without second refill");
 Denied(SupplyRequest(),MobileBladeGasSupplyContract.FullError);
 Console.WriteLine("GAS_SUPPLY "+Json(new{supplied.Sequence,supplied.AfterCastSequence,supplied.OwnerRevisionBefore,supplied.OwnerRevisionAfter,supplied.GasBefore,supplied.GasAdded,supplied.GasAfter,deadline=originalDeadline,serverTime=Current().ServerTimeMs}));
 // Cold entry and enemy82 are asynchronous. Read the actual map/position,
 // navigate only if needed, then wait for this scope's confirmed creation.
 Check(client.EnteredMap!.InstanceGuid.MapId==8,"cold refill remains in the actual map8 scope");
 var currentNpc=host.CaptureOrdinaryCreature(8,targetUid);
 Console.WriteLine($"COLD_TARGET map={client.EnteredMap!.InstanceGuid.MapId} actual={Actual().State.Position} target={currentNpc.Position}");
 if(MetricPoint.Distance(Actual().State.Position,new(currentNpc.Position.X,currentNpc.Position.Z))>0.8)
  WalkTo(currentNpc.Position.X,currentNpc.Position.Z);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} currentTarget&&client.IsBladeRootEnduranceTarget(currentTarget),"cold current enemy82 confirmation");
 Refresh();
 while(Current().ServerTimeMs<originalDeadline){long wait=originalDeadline-Current().ServerTimeMs;long anchor=Stopwatch.GetTimestamp();Until(()=>Stopwatch.GetElapsedTime(anchor).TotalMilliseconds>=wait,"unchanged cooldown wake",5);Refresh();}
 var second=Normal(false);Check(second.GasBefore==supplied.GasAfter&&second.GasAfter is{Current:8,Revision:4}&&second.GasAfter.PolicyId==MobileBladeGasSupplyContract.GasPolicyId,
  "post-refill actual38 consumes Gas2 from the new policy");
 checks+=GasSupplyReceiptChecks.Run(host.Store.State,character);
 Cold();Check(Current().Gas==second.GasAfter&&Ledger().GasSupplies!.Count==1&&Ledger().Casts.Count==2&&Json(Ledger().Casts[0])==oldFirst,
  "cold keeps one supply and two frozen casts, Gas8 is never automatically restored");
 Console.WriteLine("GAS_COLD "+Json(new{Current().Gas,Current().ActionCatalogVersion,Ledger().Version,casts=Ledger().Casts.Count,supplies=Ledger().GasSupplies!.Count}));
 Console.WriteLine($"FINALPASS {checks} catalog18/world50 compatible explicit K gas supply, two real38 roots and one supply; Gas10->8->10->8, pending/full/stale/save-failure/replay, old spent cold and final cold; private8 clone groups separate");
}
finally{client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{wire?.Dispose();}}
