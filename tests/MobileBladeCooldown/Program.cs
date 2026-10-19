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
int checks=0,audits=0;uint targetUid=28732;int active=0;var characters=new uint[2];
uint Character()=>characters[active];


void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool denied=false;try{action();}catch(Exception e)when(e is ArgumentException or InvalidDataException){denied=true;}Check(denied,label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("CLI");
Check(options.EnableBladeRootEndurance&&!options.EnableBladeRootCombat&&options.EnableMultiCornerPath&&options.EnableBoundedPortalLifetimeTransfer&&!options.EnableCombatPractice&&!options.EnableSourceLoop,"existing Root Endurance profile and unchanged catalog");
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
var host=NewHost();var wires=new BladeRootWireProbe?[2];
var clients=Enumerable.Range(0,2).Select(_=>new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootEndurance:true)).ToArray();
MobileBootstrapClient Client()=>clients[active];BladeRootWireProbe Wire()=>wires[active]??throw new InvalidOperationException("wire");
long lastPump=Stopwatch.GetTimestamp();string[] usernames=Enumerable.Range(0,2).Select(_=>"rootmed"+Guid.NewGuid().ToString("N")[..12]).ToArray();string password=Guid.NewGuid().ToString("N");
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual()
{lock(Gate()){var owner=owners[Character()];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return(owner.Registry.CaptureMetric(owner.Handle).State,owner.Registry.InspectMetricQueue(owner.Handle),owner.Registry.IsMetricSpatialTransferReady(owner.Handle));}}
bool ActualIdle(){var a=Actual();return !a.State.Moving&&a.Queue.PendingCount==0&&a.Queue.RouteToken is null&&a.Ready;}
void Until(Func<bool> done,string label,int seconds=20)
{
 long until=Environment.TickCount64+seconds*1000;
 while(true)
 {
  long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(lastPump,now).TotalSeconds;lastPump=now;foreach(var c in clients)if(c.Phase is not(MobileBootstrapPhase.Disconnected or MobileBootstrapPhase.Failed)){c.Pump();c.AdvanceRepeated(dt);}
  if(clients.Any(c=>c.Phase==MobileBootstrapPhase.Failed)||Client().Phase==MobileBootstrapPhase.Disconnected||Environment.TickCount64>until)
   throw new Exception(label+":"+Client().Phase+":"+Client().Failure+":"+Client().BladeRootEnduranceError+":"+host.MobileAdmissionDiagnostics+":"+host.MobileBootstrapDiagnostics);
  if(done())return;Thread.Sleep(2);
 }
}
T Call<T>(ushort op,Versioned request)where T:Versioned
{string id=Client().SendControl(op,request);T? value=null;Until(()=>{while(Client().ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)value=(T)reply.Value;return value is not null;},"control"+op);return value!;}
void Enter(bool select)
{
 if(select)Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=Character()}).Success,"actual role selection");
 Until(()=>Client().Phase==MobileBootstrapPhase.Loading,"44");Check(Client().CompleteMapLoad(Client().ScopeEpoch),"actual45");
 Until(()=>Client().Phase==MobileBootstrapPhase.InMap&&Client().RepeatedPath is not null&&Client().EquipmentState is not null,"82/56");
 Client().RepeatedPath!.SetNavigation(NavigationMesh.Load(Client().EnteredMap!.InstanceGuid.MapId==8?west:east));
 Until(()=>Client().RepeatedPath is{CanClick:true}&&Client().MovementWritesCompleted&&Client().BladeRootEnduranceState is {Saved:true,Status:not ("loading" or "save_pending")},"57 accepted/current saved non-loading2961");
}
void Refresh(){long before=Client().BladeRootEnduranceState?.StateSequence??0;Check(Client().RequestBladeRootEnduranceState(),"read-only2960");Until(()=>Client().BladeRootEnduranceState?.StateSequence>before&&!Client().BladeRootEndurancePending,"new2961");}
void WalkTo(float x,float z,bool portal=false)
{
 var path=Client().RepeatedPath!;uint map=Client().EnteredMap!.InstanceGuid.MapId;string navFile=map==8?west:east;
 var nav=NavigationMesh.Load(navFile);var metricNav=MetricNavigation.Load(navFile,MobileMapDefinition.Resolve(map,true));var before=Actual();
 var route=nav.FindPath(new(path.Motion.Position.X,0,path.Motion.Position.Z),new(x,0,z))??throw new Exception("whole route unavailable");
 Check(ActualIdle()&&metricNav.TryAcceptPath(before.State.Position,new(x,z),route.Select(p=>new MetricPoint(p.X,p.Z)).ToArray(),out _,out _),"whole47 actual-origin navigation");
 ulong walkToken=checked(before.Queue.LastToken+1);var old=owners[Character()];bool portalReady=false;
 if(portal)host.BeforeBoundedPortalCommitForTest=()=>portalReady=old.Registry.IsMetricSpatialTransferReady(old.Handle)&&old.Registry.InspectMetricQueue(old.Handle).PendingCount==0;
 Check(Client().RequestRepeatedPath(new(x,0,z)),"one actual47 whole path");
 if(portal){Until(()=>Client().Phase==MobileBootstrapPhase.Loading,"portal43/44",65);host.BeforeBoundedPortalCommitForTest=null;Check(portalReady,"real portal idle/FIFO gate");return;}
 Until(()=>Client().MovementWritesCompleted&&Actual().Queue.LastToken>=walkToken,"47 accepted",65);
 Until(()=>!path.Motion.Moving&&Client().MovementWritesCompleted&&Actual().Queue.LastToken>walkToken&&ActualIdle(),"actual49 stop token and completed current",65);
 Console.WriteLine($"ROUTE map={map} points={route.Count} actual={Actual().State.Position} local={path.Motion.Position} remaining={MetricPoint.Distance(Actual().State.Position,new(x,z)):R}");
}
StoredMobileTumoCasts Ledger(){lock(Gate())return host.Store.State.MobileTumoCasts![Character()];}
void CheckHealthPolicy()
{
 var view=Client().BladeRootEnduranceState!;
 Check(view.Targets is null&&view.TargetUid==28732&&MobileBladeRootEnduranceContract.IsTargetHealthValid(view.TargetHealth),"negotiated single target policy and no field directory");
 var actual=host.CaptureOrdinaryCreature(8,targetUid);
 Check(actual.Configuration.SpawnId==28732&&actual.Configuration.PrototypeId==1183&&actual.Configuration.ModelId==4058&&actual.ResourceState.MaxHp==1440&&host.InspectMobileCombatRespawnWait(targetUid).DelayFrames==540,"actual same source identity and fixed1440/540 policy");
}
New_OrdinaryObject Target()=>Client().OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10))??throw new Exception("known Enemy absent");
void Equip(uint type,bool expected)
{
 var equipment=Client().EquipmentState!;long seq=Client().BladeRootEnduranceState!.StateSequence;int start=Wire().Observations.Count;
 var item=equipment.Items.Single(i=>i.TypeId==type);
 Check((item.Storage==0)!=expected,"actual source item location before explicit swap "+type);
 Check(Client().RequestEquipment(equipment,item),"actual"+(expected?98:100)+" type="+type);
 Until(()=>!equipment.Busy&&Client().BladeRootEnduranceState is{Weapon:{} w} state&&w.Approved==expected&&(!expected||w.Type==type)&&state.StateSequence>seq,"actual equipment and pushed definition qualification");
 var packets=Wire().Observations.Skip(start).Where(p=>!p.Upload).ToArray();
 Check(packets.Where(p=>p.Packet.Opcode is 106 or 99 or 101 or 417).Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{106,expected?(ushort)99:(ushort)101,417})&&packets.SkipWhile(p=>p.Packet.Opcode!=417).Skip(1).Any(p=>p.Packet.Opcode==2961),"swap then ack then417 then fresh2961");
}
string Json<T>(T value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
MobileTumoDemoState Current()=>Client().BladeRootEnduranceState??throw new InvalidOperationException("current state");
void MoveToTarget()
{
 Check(Client().EnteredMap!.InstanceGuid.MapId==8,"actual target map8");
 var npc=host.CaptureOrdinaryCreature(8,targetUid);
 if(MetricPoint.Distance(Actual().State.Position,new(npc.Position.X,npc.Position.Z))>0.8)WalkTo(npc.Position.X,npc.Position.Z);
 Until(()=>Client().OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} target&&Client().IsBladeRootEnduranceTarget(target),"current target82");Refresh();
}

void BothKnown()
{
 Until(()=>clients.All(c=>c.CanUseBladeRootMedicine&&c.CanUseBladeRootEnemyCombat)&&
  clients[0].RemotePlayerScope?.Registry.FindController(ObjGuid.Create(characters[1],11)) is not null&&
  clients[1].RemotePlayerScope?.Registry.FindController(ObjGuid.Create(characters[0],11)) is not null,"two actual Root medicine owners/current remote82");
}
void RefreshMedicine()
{
 long before=Client().RootMedicine.Value?.StateSequence??0;
 Check(Client().TryRequestRootMedicineState(),"explicit medicine state request2967");
 Until(()=>Client().RootMedicine.Value?.StateSequence>before&&!Client().RootMedicine.Pending,"matching2968 current inventory");
}
StoredMobileRootMedicine? Medicines(){lock(Gate())return MobileRootMedicinePolicy.Find(host.Store.State,Character());}
MobileRootMedicineRequest RawRequest(string action,MobileRootMedicineItem? item=null)
{
 var state=Client().RootMedicine.Value!;
 return new(){RequestId=Guid.NewGuid().ToString("N"),Action=action,CharacterId=state.CharacterId,Generation=state.Generation,
  MovementSession=state.MovementSession,MapId=state.MapId,ExpectedMedicineRevision=state.Revision,ExpectedPlayerRevision=state.PlayerRevision,Item=item};
}
MobileRootMedicineReply RawControl(MobileRootMedicineRequest request)
{
 int begin=Wire().Observations.Count;
 Client().Connection.SendPacketAsync(new(MobileRootMedicineContract.Request,WireJson.Encode(request))).GetAwaiter().GetResult();
 Until(()=>Wire().Observations.Skip(begin).Any(p=>!p.Upload&&p.Packet.Opcode==2969&&p.Packet.Json<MobileRootMedicineReply>().RequestId==request.RequestId),"actual dedicated2969");
 return Wire().Observations.Skip(begin).Last(p=>!p.Upload&&p.Packet.Opcode==2969&&p.Packet.Json<MobileRootMedicineReply>().RequestId==request.RequestId).Packet.Json<MobileRootMedicineReply>();
}
void AuditCommit()
{
 if(characters.Any(id=>id==0))return;
 var before=host.Store.State;var after=JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(save,"business-world.json")),BusinessStore.Json)!;
 uint id=characters[0],other=characters[1];var a=before.MobileMetricRecords[id];var b=after.MobileMetricRecords[id];
 if(MobileRootMedicinePolicy.Revision(before,id)==MobileRootMedicinePolicy.Revision(after,id))return;
 Check(Json(before.MobileTumoCasts![id])==Json(after.MobileTumoCasts![id])&&Json(before.MobileBladeRootCombats![id])==Json(after.MobileBladeRootCombats![id])&&
  Json(before.MobileTumoWeapons![id])==Json(after.MobileTumoWeapons![id])&&MobileTumoDemoPolicy.Gas(before,id)==MobileTumoDemoPolicy.Gas(after,id),"sameGate medicine preserves all cast cooldowns/Gas/equipment/RNG owners");
 Check(Json(a.RootEnemyCombat)==Json(b.RootEnemyCombat)&&a.Resources.Third==b.Resources.Third&&a.Resources.MaxThird==b.Resources.MaxThird&&
  after.AdventurePlayers[id].Hp==b.Resources.Hp&&b.Resources.MaxHp==105&&b.Resources.MaxMp==110,"sameGate resources exact105/110 and enemy ledger unchanged");
 Check(Json(before.MobileMetricRecords[other])==Json(after.MobileMetricRecords[other])&&Json(before.AdventurePlayers[other])==Json(after.AdventurePlayers[other])&&
  Json(before.MobileTumoCasts[other])==Json(after.MobileTumoCasts[other]),"sameGate observer private resources and inventory unchanged");
 Check(b.Revision==a.Revision+1&&after.AdventurePlayers[id].Revision==before.AdventurePlayers[id].Revision+1&&
  after.Gameplay.Actors[id].Revision==before.Gameplay.Actors[id].Revision+1,"one atomic player/actor/metric increment per supply or use");
 audits+=4;
}
StoredMobileTumoCast Trigger()
{
 Refresh();var definition=BladeRootEnduranceDefinitions.Fuhu;
 var previous=Ledger().Casts.LastOrDefault();
 while(previous?.CooldownReadyAtMs is{} due&&Current().ServerTimeMs<due)
 {long wait=due-Current().ServerTimeMs,wake=Stopwatch.GetTimestamp();Until(()=>Stopwatch.GetElapsedTime(wake).TotalMilliseconds>=wait,"actual skill cooldown wake",6);Refresh();}
 Until(()=>Client().CanCastBladeRootEndurance(Target(),definition.DisplaySkillId),"real1010 source46 ready");
 int count=Ledger().Casts.Count;Check(Client().TryCastBladeRootEndurance(Target(),definition.DisplaySkillId),"one actual46 obtains ordinary MP deficit");
 Until(()=>Ledger().Casts.Count==count+1&&Ledger().Casts[^1].Status=="resolved"&&!Client().BladeRootEndurancePending,"actual46 completed");
 var cast=Ledger().Casts[^1];Check(cast.RootImpact is not null&&cast.ManaCost==8&&cast.GasCost==0,"source46 exact8MP noGas natural hit or miss");
 Console.WriteLine("TRIGGER "+Json(cast));return cast;
}
MobileRootMedicineUseReceipt Consume(long instance)
{
 RefreshMedicine();var item=Client().RootMedicine.Value!.Items.Single(i=>i.SourceInstanceId==instance);int start=Wire().Observations.Count;
 int count=Medicines()!.Uses.Count;
 Check(Client().CanUseRootMedicine(item)&&Client().TryUseRootMedicine(item),"explicit one item use intent instance"+instance);
 Until(()=>!Client().RootMedicine.Pending&&Medicines()!.Uses.Count==count+1,"authorization original88 and committed final2969");
 var use=Medicines()!.Uses[^1];var packets=Wire().Observations.Skip(start).ToArray();
 Check(MobileRootMedicineContract.IsUseValid(use)&&use.ItemBefore==item&&use.ItemAfter==(item with{Count=item.Count-1}),"real medicine receipt subtracts one exact99-stack item");
 Check(packets.Count(p=>p.Upload&&p.Packet.Opcode==88)==1&&packets.Count(p=>p.Upload&&p.Packet.Opcode==2967)==1,"one request authorizes exactly one original88");
 var own=packets.Where(p=>!p.Upload&&(p.Packet.Opcode is 109 or 103 or 89 or 2969||p.Packet.Opcode==85&&new PacketReader(p.Packet.Payload).Guid()==ObjGuid.Create(Character(),11))).ToArray();
 int change=Array.FindIndex(own,p=>p.Packet.Opcode==109);Check(change>=1&&own[change-1].Packet.Opcode==2969&&own[change-1].Packet.Json<MobileRootMedicineReply>().Stage=="authorized"&&
  change+3<own.Length&&own[change+1].Packet.Opcode==85&&own[change+2].Packet.Opcode==89&&own[change+3].Packet.Opcode==2969,"actual authorized then109/85/89/final FIFO");
 var health=AttributeCodec.Decode(new(85,own[change+1].Packet.Payload),ObjectPropertyType.Hero);ushort slot=MobileRootMedicineContract.IsHp(instance)?(ushort)3:(ushort)5;
 Check(health.Values.Count==2&&health.Values.Single(v=>v.Index==slot).RawBits==(ulong)(slot==3?use.HpAfter:use.MpAfter)&&
  health.Values.Single(v=>v.Index==slot+1).RawBits==(ulong)(slot==3?105:110),"exact actual85 preserved independently of later idle regeneration");
 Check(Client().RootMedicine.Value!.Revision==use.RevisionAfter&&Client().RootMedicine.Value!.Items.Contains(use.ItemAfter!),"client only completes after matching quantity/resource/receipt");
 var request=packets.Single(p=>p.Upload&&p.Packet.Opcode==2967).Packet.Json<MobileRootMedicineRequest>();
 string durable=Json(Medicines());int replayBegin=Wire().Observations.Count;var replay=RawControl(request);
 Check(replay.Accepted&&replay.WasReplay&&replay.Stage=="completed"&&replay.Use==use&&Json(Medicines())==durable&&
  !Wire().Observations.Skip(replayBegin).Any(p=>!p.Upload&&p.Packet.Opcode is 109 or 103 or 89),"same RequestId persistent receipt replay never reauthorizes88 or consumes again");
 var raw=MobileWorldCodec.EncodeItemUse(new(1,item.Slot,1));Client().Connection.SendPacketAsync(new(raw.Opcode,raw.Payload)).GetAwaiter().GetResult();
 RefreshMedicine();Check(Json(Medicines())==durable,"duplicate original88 without current authorization does not consume");
 Console.WriteLine("MEDICINE_USE "+Json(use));return use;
}
try
{
 host.StartAsync().GetAwaiter().GetResult();
 for(active=0;active<2;active++)
 {
  wires[active]=new(host.Port);Check(Client().ConnectAsync("127.0.0.1",Wire().Port).GetAwaiter().GetResult(),"real TCP "+active);
  var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=usernames[active],Password=password});
  Check(auth.Success&&auth.BladeRootMedicineAccepted&&auth.BladeRootEnemyCombatAccepted,"independent Root medicine capability "+active);
  var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=active==0?"两药使用者":"药品旁观者",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
  Check(created.Accepted&&created.Saved,"actual character created "+active);characters[active]=created.CharacterId;Enter(true);
  if(active==0)Equip(1010,true);
  var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);MoveToTarget();
 }
 active=0;BothKnown();CheckHealthPolicy();RefreshMedicine();
 Check(Client().RootMedicine.Value is{Granted:false,Revision:0,Items.Length:0}&&Medicines() is null,"old nullable save has no automatic grant");
 int observerBegin=wires[1]!.Observations.Count;
 host.Store.AfterWholeTransitionReplace=AuditCommit;
 // One injected pre-replace failure proves the four-stack grant is atomic.
 host.Store.BeforeReplace=()=>{if(typeof(BusinessServer).GetField("_mobilePracticeTargetValidator",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host) is null)return;host.Store.BeforeReplace=null;throw new IOException("injected_before_replace");};
 Check(Client().TrySupplyRootMedicine(),"explicit first supply request with pre-replace failure");
 Until(()=>!Client().RootMedicine.Pending,"failed supply completion");host.Store.BeforeReplace=null;
 Check(Client().RootMedicine.Error=="root_medicine_save_failed"&&Medicines() is null&&Client().RootMedicine.Value!.Items.Length==0,"save failure leaves no grant/inventory half publication");
 RefreshMedicine();int grantBegin=Wire().Observations.Count;Check(Client().TrySupplyRootMedicine(),"explicit K once each100 supply");
 Until(()=>!Client().RootMedicine.Pending&&Client().RootMedicine.Value is{Granted:true},"four actual102 followed by durable grant");
 var grant=Medicines()!.Grant;Check(MobileRootMedicineContract.IsGrantValid(grant)&&grant.Items.Select(i=>i.Count).SequenceEqual(new uint[]{99,1,99,1})&&
  host.Store.State.AdventurePlayers[Character()].Inventory.NextInstanceId==8,"real four bounded stacks and permanent instance8 allocator");
 var grants=Wire().Observations.Skip(grantBegin).Where(p=>!p.Upload&&p.Packet.Opcode is 102 or 2969).ToArray();
 Check(grants.Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{102,102,102,102,2969}),"four source inventory creates before committed reply");
 string grantJson=Json(Medicines());var again=RawControl(RawRequest("supply"));
 Check(!again.Accepted&&again.Code==MobileRootMedicineContract.SupplyError&&Json(Medicines())==grantJson,"a different operation cannot claim a second hundred");
 var cause=Trigger();if(cause.RootImpact!.Trace.Damage==0)cause=Trigger();
 Check(cause.RootImpact!.Trace.Damage>0&&Ledger().Casts.Count<=2,"at most two natural46 attempts produce one engagement cause");
 Until(()=>{lock(Gate())return host.Store.State.MobileMetricRecords[Character()].RootEnemyCombat?.Counters.Any(c=>c.AppliedDamage>0)==true;},"bounded real NPC701 positive counter obtains HP deficit",42);
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"explicit Leave retires actual engagement before medicine");
 Until(()=>clients[1].RemotePlayerScope?.Registry.FindController(ObjGuid.Create(characters[0],11)) is null,"observer83 retires old owner");
 Enter(true);BothKnown();RefreshMedicine();
 Check(Client().Presentation.CurrentHp is>0 and<105&&Client().Presentation.CurrentMp is>=0 and<110,"only real skill and counter created living resource deficits");
 string castsBefore=Json(Ledger()),rngBefore=Json(host.Store.State.MobileBladeRootCombats![Character()]);
 int healedObserverBegin=wires[1]!.Observations.Count;var hpUse=Consume(4);
 string afterHp=Json(Medicines());var hpItem=Client().RootMedicine.Value!.Items.Single(i=>i.SourceInstanceId==4);var full=RawControl(RawRequest("use",hpItem));
 Check(hpUse.HpAfter==105&&!full.Accepted&&full.Code==MobileRootMedicineContract.FullError&&Json(Medicines())==afterHp,"actual restored fullHP105 refusal consumes nothing");
 var mpUse=Consume(6);
 Check(hpUse.HpAfter==Math.Min(105,hpUse.HpBefore+63)&&hpUse.MpAfter==hpUse.MpBefore&&mpUse.MpAfter==Math.Min(110,mpUse.MpBefore+66)&&mpUse.HpAfter==mpUse.HpBefore,"source60percent actual105/110 clamp and other resource unchanged");
 Check(Json(Ledger())==castsBefore&&Json(host.Store.State.MobileBladeRootCombats![Character()])==rngBefore&&Current().Gas is{Current:10,Revision:1},"medicine preserves true costs/cooldowns/RNG and Gas10");
 Check(Client().RootMedicine.Value!.Items.Select(i=>i.Count).SequenceEqual(new uint[]{98,1,98,1})&&Medicines()!.Uses.Count==2,"real total99 HP and99 MP remain after one each");
 Until(()=>wires[1]!.Observations.Skip(healedObserverBegin).Any(p=>!p.Upload&&p.Packet.Opcode==85&&new PacketReader(p.Packet.Payload).Guid()==ObjGuid.Create(characters[0],11)&&
  AttributeCodec.Decode(new(85,p.Packet.Payload),ObjectPropertyType.Player).Values.Any(v=>v.Index==3&&v.RawBits==100)),"existing sampler publishes restored remote HP ratio");
 Check(!wires[1]!.Observations.Skip(observerBegin).Any(p=>!p.Upload&&p.Packet.Opcode is 102 or 103 or 109 or 2968 or 2969),"medicine inventory and control remain owner-only");
 host.Store.AfterWholeTransitionReplace=null;
 OnlineState snapshot;lock(Gate())snapshot=JsonSerializer.Deserialize<OnlineState>(Json(host.Store.State),BusinessStore.Json)!;
 checks+=RootMedicineReceiptChecks.Run(snapshot,characters[0]);
 string retained=Json(snapshot.MobileMetricRecords[characters[0]].RootMedicine),inventory=Json(snapshot.AdventurePlayers[characters[0]].Inventory);
 Console.WriteLine("MEDICINE_LIVE "+Json(new{grant,hpUse,mpUse,audits,owner=characters[0],observer=characters[1],casts=Ledger().Casts.Count}));
 foreach(var client in clients)client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();for(int i=0;i<wires.Length;i++){wires[i]?.Dispose();wires[i]=null;}
 host=NewHost();host.StartAsync().GetAwaiter().GetResult();active=0;wires[0]=new(host.Port);
 Check(Client().ConnectAsync("127.0.0.1",Wire().Port).GetAwaiter().GetResult(),"actual same-save cold TCP");
 Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=usernames[0],Password=password}).BladeRootMedicineAccepted,"cold medicine capability renegotiated");
 Enter(true);RefreshMedicine();
 Check(Json(Medicines())==retained&&Json(host.Store.State.AdventurePlayers[Character()].Inventory)==inventory&&Client().RootMedicine.Value is{Granted:true,HpUsed:1,MpUsed:1},"actual cold preserves once-grant/two uses/four true counts without refill");
 Check(!Wire().Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 102 or 103 or 109 or 89 or 2969),"cold82/state never replay a supply or use");
 Console.WriteLine($"FINALPASS {checks} includes {audits} sameGate and eight private groups; explicit once each100, actual two source60 medicines, bounded real resource deficits, authorization/original88, replay/failure and actual cold");
}
catch
{Console.WriteLine("PUBLIC_DIAGNOSTIC "+Json(new{active,phases=clients.Select(c=>new{c.Phase,c.Failure,c.ScopeEpoch,map=c.EnteredMap?.InstanceGuid.MapId,state=c.BladeRootEnduranceState,medicine=c.RootMedicine}).ToArray(),medicineWireTail=wires.Select(w=>w?.Observations.Where(p=>p.Packet.Opcode is 85 or 89 or 103 or 109 or 2969).TakeLast(64).Select(p=>new{p.Upload,p.Packet.Opcode,p.Timestamp,PayloadHex=Convert.ToHexString(p.Packet.Payload)}).ToArray()).ToArray()}));throw;}
finally
{host.Store.BeforeReplace=null;host.Store.AfterWholeTransitionReplace=null;foreach(var c in clients)c.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{foreach(var w in wires)w?.Dispose();foreach(var c in clients)c.Dispose();}}
