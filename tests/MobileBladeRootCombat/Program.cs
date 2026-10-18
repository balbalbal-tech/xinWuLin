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
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("source-root original-maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;uint character=0;
object? creationSummary=null,lastHealthSummary=null,closingSummary=null;
var creationExceptions=new System.Collections.Concurrent.ConcurrentQueue<string>();
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool denied=false;try{action();}catch(Exception e)when(e is ArgumentException or InvalidDataException){denied=true;}Check(denied,label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-combat","true"];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("CLI");
Check(options.EnableBladeRootCombat&&options.EnableMultiCornerPath&&options.EnableBoundedPortalLifetimeTransfer&&!options.EnableCombatPractice&&!options.EnableSourceLoop,"isolated default-off capability with exact existing transport parents");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-combat-practice","true"]),"old six-skill profile cannot mix");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-blade-action-demo","true"]),"no-damage demo and root combat remain exclusive");
var projection=options.Projection;MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootCombat:true);
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer NewHost()
{var value=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));value.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);return value;}
var host=NewHost();BladeRootWireProbe? wire=null;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootCombat:true);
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
   throw new Exception(label+":"+client.Phase+":"+client.Failure+":"+client.BladeRootCombatError+":"+host.MobileAdmissionDiagnostics+":"+host.MobileBootstrapDiagnostics);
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
 Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted&&client.BladeRootCombatState is {Saved:true,Status:not ("loading" or "save_pending")},"57 accepted/current saved non-loading2961");
}
void Refresh(){long before=client.BladeRootCombatState?.StateSequence??0;Check(client.RequestBladeRootCombatState(),"read-only2960");Until(()=>client.BladeRootCombatState?.StateSequence>before&&!client.BladeRootCombatPending,"new2961");}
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
New_OrdinaryObject Target()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28732,10))??throw new Exception("known Enemy absent");
void Equip(bool expected)
{
 var equipment=client.EquipmentState!;long seq=client.BladeRootCombatState!.StateSequence;int start=wire!.Observations.Count;
 Check(client.RequestEquipment(equipment,equipment.Items.Single()),"actual"+(expected?98:100));
 Until(()=>!equipment.Busy&&client.BladeRootCombatState is{Weapon:{} w}&&w.Approved==expected&&client.BladeRootCombatState.StateSequence>seq,"actual equipment and pushed qualification");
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
 wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"root combat real TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.BladeRootCombatAccepted&&!auth.BladeActionDemoAccepted&&!auth.TumoDemoAccepted&&auth.MultiCornerPathAccepted&&!auth.CombatPracticeAccepted&&auth.RuntimeMode==MobileBladeRootCombatContract.RuntimeMode,"independent bilateral root capability/runtime");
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
 Check(client.EnteredMap!.InstanceGuid.MapId==25&&client.BladeRootCombatState is{Status:"wrong_map",Weapon:{Known:true,Approved:false}}&&client.EquipmentState is{TumoDomain:true,Items.Count:1},"fresh25 real single blade in bag and no cast");
 Equip(true);string blade=JsonSerializer.Serialize(MobileTumoEquipmentPolicy.Find(host.Store.State,character)!.Item,BusinessStore.Json);
 Check(!host.Store.MobileGrowthEnabled&&host.Store.State.MobileEquipmentPreviews.Count==0&&host.Store.State.Gameplay.Actors[character].Skills.Count==0&&host.Store.State.MobileMetricRecords[character].PracticeSkill is null,"one blade ledger and no old growth or six-skill grant");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>client.BladeRootCombatState is{TargetKnown:true}&&client.IsBladeRootCombatTarget(Target()),"known original Enemy28732");
 var npc=host.CaptureOrdinaryCreature(8,28732);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 Check(MetricPoint.Distance(Actual().State.Position,new(npc.Position.X,npc.Position.Z))<=1.2&&ActualIdle()&&client.CanCastBladeRootCombat(Target(),1038),"actual stop/idle and NEW1.2m range");
 Check(client.BladeRootCombatState is{ActionCatalogVersion:3,SourceSkillId:0,DisplaySkillId:0,Level:0,ManaCost:0} catalog&&MobileBladeRootCombatContract.IsCatalogShapeValid(catalog.Definitions),"exact two-definition root-only catalog3");
 int respawns=0,normalCount=0;
 StoredMobileTumoCast Normal(int display)
 {
  var definition=BladeRootCombatDefinitions.Find(display)!;Until(()=>client.CanCastBladeRootCombat(Target(),display),"current selected root ready");
  object hitCreation=host.CaptureOrdinaryCreature(8,28732).CreationIdentity;
  int begin=wire.Observations.Count;int ordinal=Ledger().Casts.Count+1;Check(client.TryCastBladeRootCombat(Target(),display),"actual187 "+display);
  Until(()=>Ledger().Casts.Count==ordinal&&Ledger().Casts[^1].Status=="resolved"&&!client.BladeRootCombatPending,"committed impact then normal197/fresh2961");
  var receipt=Ledger().Casts[^1];var impact=receipt.RootImpact??throw new Exception("missing actual impact");var trace=impact.Trace;
  var events=client.BladeRootCombatEvents.Where(e=>e.CastSerial==receipt.Serial).ToArray();
  Check(receipt.SourceSkillId==definition.SourceSkillId&&receipt.DisplaySkillId==display&&receipt.SkillLevel==1&&receipt.ManaCost==1&&receipt.DefinitionId==definition.DefinitionId&&receipt.ConfigurationDigest==definition.ConfigurationDigest&&receipt.MpAfter==receipt.MpBefore-1&&receipt.TargetSessionEpoch==impact.TargetSessionEpoch&&receipt.TargetCreation==impact.TargetCreation,"durable exact definition/MP1/epoch/creation "+display);
  Check(events.Select(e=>e.Kind).SequenceEqual(new[]{MobileTumoDemoEventKind.Chant,MobileTumoDemoEventKind.Channel,MobileTumoDemoEventKind.Cast,MobileTumoDemoEventKind.Hurt,MobileTumoDemoEventKind.Stop})&&events.All(e=>e.SkillId==display&&e.DefinitionId==definition.DefinitionId)&&!events[^1].IsCanceled,"actual stage and one impact event sequence "+display);
  var hurtEvent=events.Single(e=>e.Kind==MobileTumoDemoEventKind.Hurt);
  Check(hurtEvent.ImpactOrdinal==1&&hurtEvent.AttackResult==(trace.Outcome=="hit"?2:1)&&hurtEvent.Damage==trace.Damage&&hurtEvent.FinalHp==trace.HpAfter,"client consumes exact real176 including possible miss "+display);
  var packets=wire.Observations.Skip(begin).Where(p=>!p.Upload).ToArray();
  Check(packets.Where(p=>p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{188,193,194,195,176,197}),"original owner FIFO stages/hurt/stop "+display);
  var witnesses=packets.Where(p=>p.Packet.Opcode==2961&&p.Packet.Json<MobileTumoDemoState>().RootImpact is not null).ToArray();
  var witness=witnesses.Single().Packet.Json<MobileTumoDemoState>().RootImpact!;
  int wi=Array.FindIndex(packets,p=>ReferenceEquals(p,witnesses[0]));int ci=Array.FindIndex(packets,p=>p.Packet.Opcode==195),hi=Array.FindIndex(packets,p=>p.Packet.Opcode==176),si=Array.FindIndex(packets,p=>p.Packet.Opcode==197);
  Check(wi>ci&&hi>wi&&si>hi&&witness.CastSerial==receipt.Serial&&witness.CastInstance==(((ulong)character<<32)|checked((uint)receipt.Sequence))&&witness.TargetCreationGeneration==receipt.TargetCreation&&witness.Damage==trace.Damage&&witness.HpAfter==trace.HpAfter,"one-shot committed witness between195 and176 "+display);
  var mana85=packets.Where(p=>p.Packet.Opcode==85&&new PacketReader(p.Packet.Payload).Guid()==client.HeroGuid)
   .Select(p=>AttributeCodec.Decode(new(p.Packet.Opcode,p.Packet.Payload),ObjectPropertyType.Hero))
   .SelectMany(u=>u.Values.Where(v=>v.Index==5).Select(v=>v.AsSigned64())).ToArray();
  var afterImpact=host.CaptureOrdinaryCreature(8,28732);bool sameCreation=ReferenceEquals(afterImpact.CreationIdentity,hitCreation);
  lastHealthSummary=new{display,committedHp=trace.HpAfter,actualHp=afterImpact.ResourceState.Hp,afterImpact.IsDead,sameCreation,expectedMp=receipt.MpAfter,observedHeroMp85=mana85.TakeLast(4).ToArray()};
  Console.WriteLine("POST_IMPACT_HEALTH "+JsonSerializer.Serialize(lastHealthSummary));
  Check(mana85.Contains(receipt.MpAfter),"actual committed MP85 before owner stages "+display);
  // The original command8 continuation at0x5b85c8 writes HP1 while retaining
  // dead. A later197 observation must not demand the earlier impact HP0 forever.
  // Require this exact old creation and either its pre-death HP or that exact
  // source dead/HP1 shape;171 and540/83/new82 are checked independently below.
  Check(sameCreation&&(!afterImpact.IsDead&&afterImpact.ResourceState.Hp==trace.HpAfter||
   trace.HpAfter==0&&afterImpact.IsDead&&afterImpact.ResourceState.Hp==1),"same creation impact health or source dead HP1 "+display);
  Console.WriteLine($"ROOT display={display} outcome={trace.Outcome} damage={trace.Damage} hp={trace.HpBefore}->{trace.HpAfter} sourceFrame={impact.Frame} NEWtimingMs={receipt.EndedMs-receipt.AcceptedMs}");normalCount++;return receipt;
 }
 void EnsureAlive(StoredMobileTumoCast receipt)
 {
  var impact=receipt.RootImpact!;if(impact.Trace.HpAfter>0)return;
  var old=Target();var oldHurt=client.BladeRootCombatEvents.Last(e=>e.Kind==MobileTumoDemoEventKind.Hurt);var oldCreation=old.CreationIdentity;object serverCreation=host.CaptureOrdinaryCreature(8,28732).CreationIdentity;int first=wire.Observations.Count;
  Until(()=>host.CaptureOrdinaryCreature(8,28732).IsDead&&old.Snapshot().Body.Unit.IsDead,"actual source171 after lethal176");
  var dead=host.InspectMobileCombatRespawnWait();Check(dead.DelayFrames==540&&dead.Runtime.IsDead,"source-configured respawn delay540");
  long observedDeadFrame=dead.Runtime.LastFrame;
  Until(()=>!ReferenceEquals(host.CaptureOrdinaryCreature(8,28732).CreationIdentity,serverCreation)&&client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28732,10)) is{} fresh&&!ReferenceEquals(fresh.CreationIdentity,oldCreation)&&client.BladeRootCombatState is{TargetKnown:true,Available:true},"actual source deadline then83/new82/current state",40);
  var freshServer=host.CaptureOrdinaryCreature(8,28732);var lifecycle=wire.Observations.Skip(first).Where(p=>!p.Upload&&p.Packet.Opcode is 82 or 83).Where(p=>new PacketReader(p.Packet.Payload).Guid()==ObjGuid.Create(28732,10)).Select(p=>p.Packet.Opcode).ToArray();
  Check(lifecycle.SequenceEqual(new ushort[]{83,82})&&freshServer.ResourceState.Hp==144&&!freshServer.IsDead&&Target().Snapshot().Body.Values64[3]==144,"new creation restores144 by actual83/82");
  Check(!client.CurrentBladeRootCombatEvent(oldHurt)&&client.BladeRootCombatState!.TargetCreationGeneration!=receipt.TargetCreation,"old committed hit receipt cannot authorize replacement");
  Console.WriteLine($"RESPAWN sourceDelay={dead.DelayFrames} observedDeadFrame={observedDeadFrame} freshFrame={host.InspectMobileCombatRespawnWait().Runtime.LastFrame}; original source gate plus NEW replacement");respawns++;
 }
 var tumo=Normal(1038);
 var sent=wire.Observations.Last(p=>p.Upload&&p.Packet.Opcode==187).Packet;int responses=wire.Observations.Count(p=>!p.Upload&&p.Packet.Opcode==188),hurts=wire.Observations.Count(p=>!p.Upload&&p.Packet.Opcode==176);long sequence=client.BladeRootCombatState!.StateSequence;
 client.Connection.SendPacketAsync(sent).GetAwaiter().GetResult();Until(()=>client.BladeRootCombatState!.StateSequence>sequence,"same-request duplicate current state");
 Check(Ledger().Casts.Count==1&&wire.Observations.Count(p=>!p.Upload&&p.Packet.Opcode==188)==responses&&wire.Observations.Count(p=>!p.Upload&&p.Packet.Opcode==176)==hurts&&client.BladeRootCombatState.RootImpact is null,"duplicate cannot recharge/replay/witness");
 var different=MobileWorldCodec.DecodeSpellCastRequest(new(sent.Opcode,sent.Payload)) with{SpellId=11027};var differentPacket=MobileWorldCodec.EncodeSpellCastRequest(different);int conflict=wire.Observations.Count;
 client.Connection.SendPacketAsync(new(differentPacket.Opcode,differentPacket.Payload)).GetAwaiter().GetResult();
 Until(()=>wire.Observations.Skip(conflict).Any(p=>!p.Upload&&p.Packet.Opcode==2961&&p.Packet.Json<MobileTumoDemoState>().Code=="mobile_tumo_cast_replay_conflict"),"same SN other definition conflict");
 Check(Ledger().Casts.Count==1&&wire.Observations.Skip(conflict).All(p=>p.Upload||p.Packet.Opcode is not(188 or 193 or 194 or 195 or 197 or 176)),"conflict cannot mutate debit/impact/stages");
 EnsureAlive(tumo);var last=Normal(11027);EnsureAlive(last);
 // Bound only the already-approved natural miss branch. Do not change private
 // seed, original NPC spawn, health or source clock to manufacture a kill.
 for(int retry=0;respawns==0&&retry<2;retry++){last=Normal(retry==0?1038:11027);EnsureAlive(last);}
 Check(respawns>0,"at least one natural actual lethal/540 reconstruction within finite attempts");
 checks+=BladeRootCombatReceiptChecks.Run(host.Store.State,character);
 int beforeLeave=Ledger().Casts.Count;Check(client.TryCastBladeRootCombat(Target(),11027),"accepted departure root187");
 Until(()=>Ledger().Casts.Count==beforeLeave+1&&client.BladeRootCombatEvents.Any(e=>e.Kind==MobileTumoDemoEventKind.Channel&&e.CastSerial==Ledger().Casts[^1].Serial),"real188/193194 before leave");
 var accepted=Ledger().Casts[^1];Check(accepted.Status=="pending","departure captures durable accepted root");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual CharacterLeave uses durable root retirement");
 var retired=Ledger().Casts[^1];Check(retired.Status=="cancelled"&&retired.Reason=="accepted_departure"&&retired.MpAfter==accepted.MpAfter&&retired.MpBefore==accepted.MpBefore,"exact departure preserves accepted MP and history");
 // A deterministic gate-held closing-before-Visit check, not a claim to
 // enumerate all socket scheduler races. No production hook or clock mutation.
 Enter(true);Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28732,10)) is{} selectedTarget&&client.CanCastBladeRootCombat(selectedTarget,1038),"reselected actual owner and sampled known target ready");
 int closingCount=Ledger().Casts.Count;Check(client.TryCastBladeRootCombat(Target(),1038),"closing-branch actual187");
 Until(()=>Ledger().Casts.Count==closingCount+1&&client.BladeRootCombatEvents.Any(e=>e.Kind==MobileTumoDemoEventKind.Channel&&e.CastSerial==Ledger().Casts[^1].Serial),"closing branch actual188/193194");
 lock(Gate())
 {
  var beforeClosing=Ledger().Casts[^1];Check(beforeClosing.Status=="pending","gate-held closing has actual pending root");
  var peers=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_peers",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
  var peer=peers.Values.Cast<object>().Single(v=>(uint?)v.GetType().GetField("Character",BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public)!.GetValue(v)==character);
  peer.GetType().GetMethod("Close",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(peer,new object?[]{null});
  bool closing=(bool)peer.GetType().GetProperty("IsClosing",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(peer)!;
  bool authority=(bool)typeof(BusinessServer).GetMethod("MobileAuthority",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(host,new[]{peer})!;
  closingSummary=new{closing,authority,prepared=(bool?)null};
  Check(closing&&authority,"Close signals transport while current ticket authority remains valid");
  bool prepared=(bool)typeof(BusinessServer).GetMethod("PrepareMobileCoreStep",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(host,null)!;
  var closed=Ledger().Casts[^1];
  bool scopeRetired=peer.GetType().GetField("MobileWorld",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(peer) is null;
  bool recovery=(bool)typeof(BusinessServer).GetField("_unpublishedRecoveryRequired",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
  closingSummary=new{closing,authority,prepared,recovery,scopeRetired,closed.Status,closed.Reason,mpPreserved=closed.MpAfter==beforeClosing.MpAfter,impactPreserved=closed.RootImpact==beforeClosing.RootImpact};
  Console.WriteLine("CLOSING_OBSERVATION "+JsonSerializer.Serialize(closingSummary));
  Check(prepared&&!recovery&&closed.Status=="cancelled"&&closed.Reason=="accepted_departure"&&closed.MpAfter==beforeClosing.MpAfter&&closed.RootImpact==beforeClosing.RootImpact&&scopeRetired,"actual pre-Visit closing branch commits before scope retirement");
  string once=JsonSerializer.Serialize(closed,BusinessStore.Json);
  _=typeof(BusinessServer).GetMethod("Unselect",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(host,new[]{peer});
  Check(JsonSerializer.Serialize(Ledger().Casts[^1],BusinessStore.Json)==once,"subsequent Unselect does not repeat cancellation");
 }
 // Existing Practice110 transaction is unchanged. Its new branch call-order is
 // a source-vector check here; the earlier93/112 TCP is not rerun or broadened.
 string bootstrap=File.ReadAllText(Path.Combine(root,"server-business/Online/BusinessServer.MobileBootstrap.cs"));
 int prepare=bootstrap.IndexOf("private bool PrepareMobileCoreStep()",StringComparison.Ordinal),advance=bootstrap.IndexOf("private CoreBreatheResult AdvanceMobileCoreStep()",StringComparison.Ordinal);
 string branch=bootstrap[prepare..advance];int practiceCall=branch.IndexOf("CommitMobilePracticeDeparture(peer)",StringComparison.Ordinal),rootCall=branch.IndexOf("CommitMobileBladeRootDeparture(peer)",StringComparison.Ordinal),retireCall=branch.IndexOf("RetireMobileSelection(peer)",StringComparison.Ordinal);
 Check(practiceCall>=0&&rootCall>practiceCall&&retireCall>rootCall,"both exact durable retirement calls precede early scope removal in locked production source");
 string ledger=JsonSerializer.Serialize(Ledger(),BusinessStore.Json),rng=JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats![character],BusinessStore.Json);
 client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;host=NewHost();
 Check(JsonSerializer.Serialize(MobileTumoEquipmentPolicy.Find(host.Store.State,character)!.Item,BusinessStore.Json)==blade&&JsonSerializer.Serialize(Ledger(),BusinessStore.Json)==ledger&&JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats![character],BusinessStore.Json)==rng,"cold exact blade/impact/retirement/RNG history");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"cold actual TCP");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"cold auth");Enter(true);Refresh();
 Check(client.EnteredMap!.InstanceGuid.MapId==8&&client.BladeRootCombatState is{PendingCastSerial:0,RootImpact:null,Weapon:{Approved:true}}&&client.BladeRootCombatState.NextCastSequence==Ledger().Casts.Count+1&&!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 197 or 176)&&host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp==144,"cold82/state never reapplies historical NPC damage");
 Console.WriteLine($"FINALPASS {checks} root-only combat TCP normals={normalCount} respawns={respawns}; real MP1/176/171/540/83/82 and departure/cold; no child chain or original GS timing claim");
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
 var current=client.BladeRootCombatState;
 var currentSummary=current is null?null:new{current.Status,current.Code,current.StateSequence,current.PendingCastSerial,current.NextCastSequence,weapon=current.Weapon is{} w?new{w.Known,w.Approved,w.BagSlot}:null};
 var bounded=new{closing=closingSummary,lastHealth=lastHealthSummary,creation=creationSummary,creationExceptions=creationExceptions.ToArray(),currentState=currentSummary,actualMap=client.EnteredMap?.InstanceGuid.MapId,equipment=client.EquipmentState is{} eq?new{eq.TumoDomain,eq.Active,eq.Busy,itemCount=eq.Items.Count}:null,events=evidence.TakeLast(32).ToArray(),clientPending=client.BladeRootCombatPending,clientEvents=client.BladeRootCombatEvents.Select(e=>new{e.Kind,e.CastSerial,e.CastInstance}).TakeLast(12).ToArray(),castCount=character==0?0:Ledger().Casts.Count};
 string json=JsonSerializer.Serialize(bounded,new JsonSerializerOptions{WriteIndented=true});
 if(Directory.Exists(output))File.WriteAllText(Path.Combine(output,"failure-public-diagnostic.json"),json);
 Console.WriteLine("PUBLIC_DIAGNOSTIC "+json);throw;
}
finally{client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{wire?.Dispose();}}

