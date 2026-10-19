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
if(args.Length!=3)throw new ArgumentException("source-root original-maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;uint character=0,targetUid=28732;
object? creationSummary=null,lastHealthSummary=null;
var creationExceptions=new System.Collections.Concurrent.ConcurrentQueue<string>();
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
int ActualMana()
{lock(Gate()){var owner=owners[character];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return owner.Registry.CaptureMetric(owner.Handle).Resources.Mp;}}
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
void Equip(bool expected)
{
 var equipment=client.EquipmentState!;long seq=client.BladeRootEnduranceState!.StateSequence;int start=wire!.Observations.Count;
 Check(client.RequestEquipment(equipment,equipment.Items.Single()),"actual"+(expected?98:100));
 Until(()=>!equipment.Busy&&client.BladeRootEnduranceState is{Weapon:{} w}&&w.Approved==expected&&client.BladeRootEnduranceState.StateSequence>seq,"actual equipment and pushed qualification");
 var packets=wire.Observations.Skip(start).Where(p=>!p.Upload).ToArray();
 Check(packets.Where(p=>p.Packet.Opcode is 106 or 99 or 101 or 417).Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{106,expected?(ushort)99:(ushort)101,417})&&packets.SkipWhile(p=>p.Packet.Opcode!=417).Skip(1).Any(p=>p.Packet.Opcode==2961),"swap then ack then417 then fresh2961");
}
try
{
 host.StartAsync().GetAwaiter().GetResult();
 using(var demo=new GameConnection())
 {
  Check(demo.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old no-damage demo TCP");
  demo.SendAsync(Op.AuthRegister,new AuthRequest{RequestId="old-demo",Username=username,Password=password,BladeActionDemo=true,MultiCornerPath=true}).GetAwaiter().GetResult();AuthResult? denied=null;
  long end=Environment.TickCount64+10000;while(denied is null&&Environment.TickCount64<end){while(demo.Incoming.TryDequeue(out var p))if(p.Opcode==Op.AuthResult)denied=p.Json<AuthResult>();Thread.Sleep(2);}
  Check(denied is{Success:false,Error:"mobile_blade_action_capability_mismatch"}&&host.Store.State.Accounts.Count==0,"demo capability never registers in combat profile");
 }
 wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"Endurance1440 real TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.BladeRootEnduranceAccepted&&!auth.BladeRootFieldAccepted&&!auth.BladeRootCombatAccepted&&!auth.BladeActionDemoAccepted&&!auth.TumoDemoAccepted&&auth.MultiCornerPathAccepted&&!auth.CombatPracticeAccepted&&auth.RuntimeMode==MobileBladeRootEnduranceContract.RuntimeMode,"independent bilateral root capability/runtime");
 // Bounded test-only observation of the existing create transaction. The
 // handler neither changes exception handling nor retries the request. Accept
 // only symbolic business codes, never account/name/credentials or full stacks.
 EventHandler<System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs> observeCreate=(_,e)=>
 {
  string code=e.Exception.Message;
  if((e.Exception is InvalidDataException or InvalidOperationException) &&
     code.Length is >0 and <=128 && code.All(c=>c is >= 'a' and <= 'z' or >= '0' and <= '9' or '_') &&
     new[]{"adventure_","mobile_","blade_","metric_","online_","weapon_","inventory_"}.Any(prefix=>code.StartsWith(prefix,StringComparison.Ordinal)))
   lock(creationExceptions){if(creationExceptions.Count<4)creationExceptions.Enqueue(e.Exception.GetType().Name+":"+code);}
 };
 AdventureCreateResult created;
 AppDomain.CurrentDomain.FirstChanceException+=observeCreate;
 try{created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="刀主根测试",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});}
 finally{AppDomain.CurrentDomain.FirstChanceException-=observeCreate;}
 creationSummary=new{created.Accepted,created.Saved,created.Code};
 Console.WriteLine("CREATE_REPLY "+JsonSerializer.Serialize(new{reply=creationSummary,observedBusinessExceptions=creationExceptions.ToArray()}));
 Check(created.Accepted&&created.Saved,"fresh source character and one blade wholecommit");character=created.CharacterId;Enter(true);
 Check(client.EnteredMap!.InstanceGuid.MapId==25&&client.BladeRootEnduranceState is{Status:"wrong_map",Weapon:{Known:true,Approved:false}}&&client.EquipmentState is{TumoDomain:true,Items.Count:1},"fresh25 real single blade in bag and no cast");
 Equip(true);string blade=JsonSerializer.Serialize(MobileTumoEquipmentPolicy.Find(host.Store.State,character)!.Item,BusinessStore.Json);
 Check(!host.Store.MobileGrowthEnabled&&host.Store.State.MobileEquipmentPreviews.Count==0&&host.Store.State.Gameplay.Actors[character].Skills.Count==0&&host.Store.State.MobileMetricRecords[character].PracticeSkill is null,"one blade ledger and no old growth or six-skill grant");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} selected&&client.BladeRootEnduranceState is{TargetKnown:true}&&client.IsBladeRootEnduranceTarget(selected),"known original single Enemy28732");
 CheckHealthPolicy();
 var initial=host.CaptureOrdinaryCreature(8,targetUid);
 Check(initial.Live&&!initial.IsDead&&initial.ResourceState.Hp==1440&&Target().Snapshot().Body.Values64[3]==1440&&Target().Snapshot().Body.Values64[4]==1440,"actual fresh82 carries full1440 HP and maximum");
 var npc=host.CaptureOrdinaryCreature(8,targetUid);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 Check(MetricPoint.Distance(Actual().State.Position,new(npc.Position.X,npc.Position.Z))<=1.2&&ActualIdle()&&client.CanCastBladeRootEndurance(Target(),1038),"actual stop/idle and NEW1.2m range");
 Check(client.BladeRootEnduranceState is{ActionCatalogVersion:12,SourceSkillId:0,DisplaySkillId:0,Level:0,ManaCost:0} actionCatalog&&MobileBladeRootEnduranceContract.IsCatalogShapeValid(actionCatalog.Definitions)&&actionCatalog.Definitions.Select(d=>d.DisplaySkillId).SequenceEqual(new[]{1038,11027,11036,11037,11040,11041,11038})&&actionCatalog.Definitions.Select(d=>d.ManaCost).SequenceEqual(new[]{1,1,2,5,3,6,14}),"exact seven-definition catalog12 with source MP1/1/2/5/3/6/14");
 Check(MobileDachengPassiveContract.IsGrantValid(client.BladeRootEnduranceState!.DachengPassive),"existing exact once-created passive grant retained");

 MobileTumoDemoState Current()=>client.BladeRootEnduranceState??throw new InvalidOperationException("missing_current_state");
 MobileBladeCooldownState Row(int display)
 {
  var state=Current();var definition=BladeRootEnduranceDefinitions.Find(display)!;
  Check(MobileBladeCooldownContract.IsSnapshotValid(state.Definitions,state.Cooldowns,state.CooldownClockValid,state.ServerTimeMs),"exact ordered seven-row server cooldown snapshot");
  return state.Cooldowns!.Single(r=>r.DefinitionId==definition.DefinitionId);
 }
 string LedgerJson()=>JsonSerializer.Serialize(Ledger(),BusinessStore.Json);
 string RngJson()=>JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats![character],BusinessStore.Json);
 void SendRaw(MobileSpellCastRequest request)
 {
  var packet=MobileWorldCodec.EncodeSpellCastRequest(request);
  client.Connection.SendPacketAsync(new(packet.Opcode,packet.Payload)).GetAwaiter().GetResult();
 }
 void RejectCooling(MobileSpellCastRequest prior,string label)
 {
  Check(!client.BladeRootEndurancePending,"raw rejection probe has no held root "+label);
  var serialField=typeof(MobileBootstrapClient).GetField("_tumoSerial",BindingFlags.Instance|BindingFlags.NonPublic)!;
  uint serial=checked((uint)serialField.GetValue(client)!+1);serialField.SetValue(client,serial);
  // Reserve only the test client's issued-SN high-water so its old-response
  // reader accepts the observed failed188. No held cast, server clock, resource
  // or RNG is created or changed by the fixture. A successful188 is a failure.
  string before=LedgerJson(),rng=RngJson();int actualBefore=ActualMana(),begin=wire!.Observations.Count;
  SendRaw(prior with{SpellSerial=serial});
  Until(()=>wire.Observations.Skip(begin).Any(p=>!p.Upload&&p.Packet.Opcode==188)&&
   wire.Observations.Skip(begin).Any(p=>!p.Upload&&p.Packet.Opcode==2961&&p.Packet.Json<MobileTumoDemoState>().Code==MobileBladeCooldownContract.CooldownError),"actual rejected187/188 and deadline2961 "+label);
  var packets=wire.Observations.Skip(begin).Where(p=>!p.Upload).ToArray();
  var response=MobileWorldCodec.DecodeSpellCastResponse(new(188,packets.Single(p=>p.Packet.Opcode==188).Packet.Payload));
  var refused=packets.Where(p=>p.Packet.Opcode==2961).Select(p=>p.Packet.Json<MobileTumoDemoState>()).Single(v=>v.Code==MobileBladeCooldownContract.CooldownError);
  var definition=BladeRootEnduranceDefinitions.Find(prior.SpellId)!;
  var row=refused.Cooldowns!.Single(r=>r.DefinitionId==definition.DefinitionId);
  Check(response.SpellSerial==serial&&response.Error==1&&response.InstanceId==0&&refused.CooldownClockValid==true&&
   row.ReadyAtMs>refused.ServerTimeMs,"server authoritative exact early rejection and positive remaining "+label);
  Check(LedgerJson()==before&&RngJson()==rng&&!packets.Any(p=>p.Packet.Opcode is 193 or 194 or 195 or 197 or 176),"rejection creates no accepted receipt, charge transaction, RNG or stage "+label);
  // Live MP may independently regenerate. An accepted debit must have a new
  // receipt and its publish; no equality with an older live sample is assumed.
  Check(ActualMana()>=actualBefore,"early refusal does not reduce actual MP "+label);
  Console.WriteLine("COOLDOWN_REJECT "+JsonSerializer.Serialize(new{label,serial,refused.ServerTimeMs,row.ReadyAtMs,remaining=row.ReadyAtMs-refused.ServerTimeMs,actualMpBefore=actualBefore,actualMpAfter=ActualMana(),castCount=Ledger().Casts.Count}));
  Refresh();
 }
 StoredMobileTumoCast Normal(int display)
 {
  var definition=BladeRootEnduranceDefinitions.Find(display)!;
  Check(ActualMana()>=definition.ManaCost,"bounded existing mana before "+display);
  Until(()=>client.CanCastBladeRootEndurance(Target(),display),"current selected skill ready");
  int count=Ledger().Casts.Count,begin=wire!.Observations.Count;
  Check(client.TryCastBladeRootEndurance(Target(),display),"actual187 "+display);
  Until(()=>Ledger().Casts.Count==count+1&&Ledger().Casts[^1].Status=="resolved"&&!client.BladeRootEndurancePending,"normal root completes with current cooldown snapshot");
  var receipt=Ledger().Casts[^1];
  Check(receipt.Cooldown==definition.Cooldown&&receipt.CooldownReadyAtMs==checked(receipt.AcceptedMs+definition.Cooldown!.DurationMs)&&
   receipt.MpBefore-receipt.MpAfter==definition.ManaCost,"accepted UTC policy/deadline and exact named MP "+display);
  var events=client.BladeRootEnduranceEvents.Where(e=>e.CastSerial==receipt.Serial).ToArray();
  int impacts=MobileBladeRootCombatContract.ExpectedImpactCount(definition);
  Check(events.Count(e=>e.Kind==MobileTumoDemoEventKind.Hurt)==impacts&&events.Last().Kind==MobileTumoDemoEventKind.Stop&&!events.Last().IsCanceled&&
   events.Where(e=>e.Kind==MobileTumoDemoEventKind.Hurt).Select(e=>e.ImpactOrdinal).SequenceEqual(Enumerable.Range(1,impacts)),"existing exact impact plan and normal197 "+display);
  var packets=wire.Observations.Skip(begin).Where(p=>!p.Upload).ToArray();
  var expected=new List<ushort>{188,193,194,195};expected.AddRange(Enumerable.Repeat((ushort)176,impacts));expected.Add(197);
  Check(packets.Where(p=>p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Packet.Opcode).SequenceEqual(expected),"owner FIFO one accepted transaction then existing impact plan "+display);
  var row=Row(display);Check(row.ReadyAtMs==receipt.CooldownReadyAtMs,"2961 reports accepted absolute deadline "+display);
  Console.WriteLine("COOLDOWN_ACCEPT "+JsonSerializer.Serialize(new{display,receipt.Sequence,receipt.Serial,receipt.AcceptedMs,receipt.EndedMs,receipt.Cooldown,receipt.CooldownReadyAtMs,receipt.MpBefore,receipt.MpAfter,first=receipt.RootImpact!.Trace.Outcome,second=receipt.FollowupImpact?.Trace.Outcome}));
  return receipt;
 }
 Check(Current().CooldownClockValid==true&&Current().Cooldowns!.All(r=>r.ReadyAtMs==0),"fresh seven absolute deadlines are zero");
 var first=Normal(11041);long firstReady=first.CooldownReadyAtMs!.Value;
 Check(Current().ServerTimeMs<firstReady&&!client.CanCastBladeRootEndurance(Target(),11041),"normal197 ends action while same skill remains cooling");
 var original=MobileWorldCodec.DecodeSpellCastRequest(new(187,wire!.Observations.Single(p=>p.Upload&&p.Packet.Opcode==187&&MobileWorldCodec.DecodeSpellCastRequest(new(187,p.Packet.Payload)).SpellSerial==first.Serial).Packet.Payload));
 // Exact operation retry is an idempotent state reply, never another188/stage.
 string beforeReplay=LedgerJson(),rngReplay=RngJson();int replayStart=wire.Observations.Count;long sequence=Current().StateSequence;
 SendRaw(original);Until(()=>Current().StateSequence>sequence,"same operation returns fresh state");
 Check(LedgerJson()==beforeReplay&&RngJson()==rngReplay&&!wire.Observations.Skip(replayStart).Any(p=>!p.Upload&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 197 or 176),"same187 replay before cooldown does not charge or replay stages");
 RejectCooling(original,"after197");
 var other=Normal(1038);
 Check(other.AcceptedMs<firstReady&&other.CooldownReadyAtMs==other.AcceptedMs+1500&&Row(11041).ReadyAtMs==firstReady,"different skill accepts while Wuchang deadline remains unchanged");
 // Local monotonic elapsed is only a wake hint. Every acceptance below requires
 // a new real server snapshot at or beyond the stored UTC deadline.
 while(Current().ServerTimeMs<firstReady)
 {
  long remaining=firstReady-Current().ServerTimeMs;long anchor=Stopwatch.GetTimestamp();
  Until(()=>Stopwatch.GetElapsedTime(anchor).TotalMilliseconds>=remaining,"wait finite stored cooldown deadline",12);Refresh();
 }
 Until(()=>client.CanCastBladeRootEndurance(Target(),11041),"expiry leaves same skill eligible");
 int countBeforeLeave=Ledger().Casts.Count;Check(client.TryCastBladeRootEndurance(Target(),11041),"same skill actual187 at server-confirmed expiry");
 Until(()=>Ledger().Casts.Count==countBeforeLeave+1&&client.BladeRootEnduranceEvents.Any(e=>e.Kind==MobileTumoDemoEventKind.Chant&&e.CastSerial==Ledger().Casts[^1].Serial),"accepted repeat before actual departure");
 var pending=Ledger().Casts[^1];
 Check(pending.AcceptedMs>=firstReady&&pending.CooldownReadyAtMs==pending.AcceptedMs+8000&&pending.MpBefore-pending.MpAfter==6,"repeat accepted only after prior absolute deadline");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual CharacterLeave cancels current root");
 var cancelled=Ledger().Casts[^1];
 Check(cancelled.Status=="cancelled"&&cancelled.Reason=="accepted_departure"&&cancelled.Cooldown==pending.Cooldown&&cancelled.CooldownReadyAtMs==pending.CooldownReadyAtMs&&
  cancelled.MpBefore==pending.MpBefore&&cancelled.MpAfter==pending.MpAfter&&cancelled.EndedMs<cancelled.CooldownReadyAtMs,"cancellation preserves accepted cooldown and one MP6 debit");
 Check(Ledger().Casts.Count==3&&Ledger().Casts.Sum(c=>c.MpBefore-c.MpAfter)==13,"bounded real three-root chain consumes exactly13 MP, no refill dependency");
 checks+=BladeCooldownReceiptChecks.Run(host.Store.State,character);
 string ledger=LedgerJson(),rng=RngJson();long deadline=cancelled.CooldownReadyAtMs!.Value;
 client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;host=NewHost();
 Check(LedgerJson()==ledger&&RngJson()==rng&&MobileTumoDemoPolicy.ReadyAt(host.Store.State,character,BladeRootEnduranceDefinitions.Wuchang)==deadline&&
  JsonSerializer.Serialize(MobileTumoEquipmentPolicy.Find(host.Store.State,character)!.Item,BusinessStore.Json)==blade,"cold exact receipts, RNG, blade and absolute deadline, no reset or refund");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"cold actual TCP");
 Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"cold auth");Enter(true);Refresh();
 var cold=Current();
 Check(cold.PendingCastSerial==0&&cold.RootImpact is null&&Row(11041).ReadyAtMs==deadline&&cold.CooldownClockValid==true&&
  cold.NextCastSequence==4&&!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 197 or 176),"cold confirmed deadline never restarts or replays prior cast");
 Console.WriteLine("COOLDOWN_COLD "+JsonSerializer.Serialize(new{cold.ServerTimeMs,deadline,remaining=Math.Max(0,deadline-cold.ServerTimeMs),accepted=cancelled.AcceptedMs,cancelled.EndedMs,castCount=Ledger().Casts.Count}));
 Console.WriteLine($"FINALPASS {checks} catalog12 NEW seven per-skill UTC cooldowns: three actual accepted roots/13MP, replay, early raw187 rejection, different skill, real expiry, cancellation and cold; clock rollback and exact boundaries are private clones");
}

catch
{
 // Only bounded public cast/state facts. Never serialize authentication,
 // connection credentials or the opaque state MovementSession token.
 var evidence=new List<object>();
 foreach(var item in (wire?.Observations.ToArray()??[]))
 {
  var p=item.Packet;
  if(p.Opcode==187&&item.Upload)evidence.Add(new{kind="sent187",request=MobileWorldCodec.DecodeSpellCastRequest(new(p.Opcode,p.Payload))});
  else if(p.Opcode==188&&!item.Upload)evidence.Add(new{kind="received188",reply=MobileWorldCodec.DecodeSpellCastResponse(new(p.Opcode,p.Payload))});
  else if(p.Opcode is 193 or 194 or 195 or 197&&!item.Upload)evidence.Add(new{kind="receivedStage",opcode=p.Opcode});
  else if(p.Opcode==2961&&!item.Upload)
  {
   var s=p.Json<MobileTumoDemoState>();
   if(s.Code.Length!=0||s.PendingCastSerial!=0)evidence.Add(new{kind="received2961",s.Code,s.Status,s.StateSequence,s.Revision,s.NextCastSequence,s.PendingCastSerial,s.PendingCastInstance});
  }
 }
 var current=client.BladeRootEnduranceState;
 var currentSummary=current is null?null:new{current.Status,current.Code,current.StateSequence,current.PendingCastSerial,current.NextCastSequence,weapon=current.Weapon is{} w?new{w.Known,w.Approved,w.BagSlot}:null};
 var bounded=new{lastHealth=lastHealthSummary,creation=creationSummary,creationExceptions=creationExceptions.ToArray(),currentState=currentSummary,actualMap=client.EnteredMap?.InstanceGuid.MapId,equipment=client.EquipmentState is{} eq?new{eq.TumoDomain,eq.Active,eq.Busy,itemCount=eq.Items.Count}:null,events=evidence.TakeLast(32).ToArray(),clientPending=client.BladeRootEndurancePending,clientEvents=client.BladeRootEnduranceEvents.Select(e=>new{e.Kind,e.CastSerial,e.CastInstance}).TakeLast(12).ToArray(),castCount=character==0?0:Ledger().Casts.Count};
 string json=JsonSerializer.Serialize(bounded,new JsonSerializerOptions{WriteIndented=true});
 if(Directory.Exists(output))File.WriteAllText(Path.Combine(output,"failure-public-diagnostic.json"),json);
 Console.WriteLine("PUBLIC_DIAGNOSTIC "+json);throw;
}
finally{client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{wire?.Dispose();}}

