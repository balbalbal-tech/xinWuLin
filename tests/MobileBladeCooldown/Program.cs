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
long lastPump=Stopwatch.GetTimestamp();string[] usernames=Enumerable.Range(0,2).Select(_=>"staffbasic"+Guid.NewGuid().ToString("N")[..12]).ToArray();string password=Guid.NewGuid().ToString("N");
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
 Until(()=>clients.All(c=>c.CanUseBladeRootBasicAttack&&c.CanUseBladeRootStaffBasicAttack&&c.CanUseBladeObserver)&&
  clients[0].RemotePlayerScope?.Registry.FindController(ObjGuid.Create(characters[1],11)) is not null&&
  clients[1].RemotePlayerScope?.Registry.FindController(ObjGuid.Create(characters[0],11)) is not null,"both actual remote82/basic capability");
}
void SendRaw(MobileSpellCastRequest request)
{var packet=MobileWorldCodec.EncodeSpellCastRequest(request);Client().Connection.SendPacketAsync(new(packet.Opcode,packet.Payload)).GetAwaiter().GetResult();}
void RejectUnsupportedWeapon()
{
 Check(!Client().BladeRootEndurancePending&&Current().StaffBasicAttack is{WeaponEquipped:false}&&Current().BladeBasicAttack is{WeaponEquipped:true},"held true1001 authorizes GS3 but does not grant GS6");
 var field=typeof(MobileBootstrapClient).GetField("_tumoSerial",BindingFlags.Instance|BindingFlags.NonPublic)!;
 uint serial=checked((uint)field.GetValue(Client())!+1);field.SetValue(Client(),serial);
 var position=Client().RepeatedPath!.Motion.Position;var target=host.CaptureOrdinaryCreature(8,targetUid).Position;
 var request=new MobileSpellCastRequest(11277,serial,ObjGuid.Create(targetUid,10),target,(uint)typeof(MobileBootstrapClient).GetField("_combatSpeedEpoch",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(Client())!,position,new(0,0,1));
 string before=Json(Ledger()),rng=Json(host.Store.State.MobileBladeRootCombats![Character()]);int begin=Wire().Observations.Count;
 SendRaw(request);
 Until(()=>Wire().Observations.Skip(begin).Any(p=>!p.Upload&&p.Packet.Opcode==188),"actual rejected GS6-display11277 on true1001 request187/188");
 var reply=MobileWorldCodec.DecodeSpellCastResponse(new(188,Wire().Observations.Skip(begin).Single(p=>!p.Upload&&p.Packet.Opcode==188).Packet.Payload));
 Check(reply.SpellSerial==serial&&reply.Error==1&&reply.InstanceId==0,"actual wrong-weapon11277 request error1/instance0");
 Check(Json(Ledger())==before&&Json(host.Store.State.MobileBladeRootCombats![Character()])==rng,"wrong-weapon11277 rejection no receipt or RNG");
}
void WaitReady()
{
 Refresh();
 while(Current().StaffBasicAttack is{} basic&&Current().ServerTimeMs<basic.ReadyAtMs)
 {long remaining=basic.ReadyAtMs-Current().ServerTimeMs;long wake=Stopwatch.GetTimestamp();Until(()=>Stopwatch.GetElapsedTime(wake).TotalMilliseconds>=remaining,"authoritative frequency wake",5);Refresh();}
 Until(()=>Client().CanCastBladeRootBasicAttack(Target()),"real1010 same-scope staff innate ready");
}
void AuditCommit()
{
 if(characters.Any(id=>id==0))return;
 var before=host.Store.State;var after=JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(save,"business-world.json")),BusinessStore.Json)!;
 uint id=characters[0],observer=characters[1];var a=before.MobileTumoCasts![id];var b=after.MobileTumoCasts![id];
 if(a.Revision==b.Revision)return;
 Check(before.MobileMetricRecords[id].Resources==after.MobileMetricRecords[id].Resources&&MobileTumoDemoPolicy.Gas(before,id)==MobileTumoDemoPolicy.Gas(after,id),"sameGate innate transition costs zero actual MP/Gas/HP");
 Check(Json(before.MobileTumoWeapons![id])==Json(after.MobileTumoWeapons![id])&&Json(before.AdventurePlayers[id].Inventory)==Json(after.AdventurePlayers[id].Inventory),"sameGate true1010 inventory unchanged");
 Check(Json(before.MobileTumoCasts[observer])==Json(after.MobileTumoCasts[observer])&&Json(before.MobileBladeRootCombats![observer])==Json(after.MobileBladeRootCombats![observer])&&Json(before.MobileMetricRecords[observer])==Json(after.MobileMetricRecords[observer]),"sameGate observer private domains unchanged");
 Check(b.Casts.Count>=a.Casts.Count&&b.Casts.Count<=a.Casts.Count+1&&b.Casts.All(c=>c.SourceSkillId==6&&c.ManaCost==0&&c.GasCost==0),"sameGate only exact innate accepted or source lifecycle transition");audits+=4;
}
try
{
 host.StartAsync().GetAwaiter().GetResult();
 for(active=0;active<2;active++)
 {
  wires[active]=new(host.Port);Check(Client().ConnectAsync("127.0.0.1",Wire().Port).GetAwaiter().GetResult(),"real TCP "+active);
  var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=usernames[active],Password=password});
  Check(auth.Success&&auth.BladeRootBasicAttackAccepted&&auth.BladeRootStaffBasicAttackAccepted&&auth.BladeRootObserverAccepted&&auth.BladeRootEnduranceAccepted,"independent innate capability negotiated "+active);
  var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=active==0?"普攻施法者":"普攻观察者",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
  Check(created.Accepted&&created.Saved,"actual new character "+active);characters[active]=created.CharacterId;Enter(true);
  Check(Current().ActionCatalogVersion==18&&Current().Definitions.Length==13&&Current().BasicAttack?.Definition==OrdinaryRootDefinitions.Endurance&&Current().BladeBasicAttack?.Definition==OrdinaryRootDefinitions.BladeEndurance&&Current().GloveBasicAttack?.Definition==OrdinaryRootDefinitions.GloveEndurance&&Current().StaffBasicAttack?.Definition==OrdinaryRootDefinitions.StaffEndurance&&Ledger().Version==50,"catalog18/thirteen skills, unchanged GS1/GS2/GS3 and independent GS6 descriptor");
  if(active==0)Equip(1001,true);
  var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);MoveToTarget();
 }
 active=0;BothKnown();CheckHealthPolicy();RejectUnsupportedWeapon();Equip(1010,true);Refresh();
 Check(Current().StaffBasicAttack is{WeaponEquipped:true}&&Current().BladeBasicAttack is{WeaponEquipped:false}&&Current().GloveBasicAttack is{WeaponEquipped:false}&&Current().BasicAttack is{EmptyWeapon:false}&&Client().EquipmentState!.Items.Single(i=>i.Storage==0).TypeId==1010,"actual98/106/99/417 confirmed real1010 and independent GS1/GS2/GS3 qualification");
 var remote=clients[1].RemotePlayerScope!.Registry.FindController(ObjGuid.Create(characters[0],11))!;
 Until(()=>remote.Snapshot().Body is PlayerCreateBody b&&b.Player.VisibleEquipment.Any(i=>i.Slot==10&&i.Item.TypeId==1010),"observer real417 also confirms1010");
 string observerLedger=Json(host.Store.State.MobileTumoCasts![characters[1]]),observerRng=Json(host.Store.State.MobileBladeRootCombats![characters[1]]);
 host.Store.AfterWholeTransitionReplace=AuditCommit;WaitReady();int ownBegin=Wire().Observations.Count,otherBegin=wires[1]!.Observations.Count;
 Check(Client().TryCastBladeRootBasicAttack(Target()),"one dedicated innate187");
 Until(()=>Ledger().Casts.Count==1&&Ledger().Casts[0].Status=="resolved"&&!Client().BladeRootEndurancePending,"source missile retired and normal197");
 var normal=Ledger().Casts[0];var missile=normal.OrdinaryMissile!;var impact=normal.RootImpact??throw new Exception("stationary selected-target source1 rectangle collision absent");
 Check(missile.ActivatedFrame>=missile.DispatchFrame+5&&impact.OrdinaryCollision!.CoreFrame>missile.ActivatedFrame&&impact.OrdinaryCollision.CoreFrame<missile.DispatchFrame+11&&missile.RetiredFrame>impact.OrdinaryCollision.CoreFrame,"actual Core delay5/no same activation collision/next-frame retirement/life11");
 Check(StaffBasicAttackMissileSource.ContainsSelectedCollision(missile.Origin,impact.OrdinaryCollision!.TargetPoint),"actual current selected target inside original source1 five-by-five geometry");
 Check(normal.EndedMs>=normal.AcceptedMs+1000&&normal.MpBefore==normal.MpAfter&&normal.GasBefore==normal.GasAfter&&normal.PhysicalAttack is{Detail:8,SourceInstanceId:3}&&normal.SourceSkillId==6,"normal exact action occupancy1000 and zero resource cost");
 Until(()=>clients[1].BladeObserverEvents.Any(e=>e.Kind==MobileTumoDemoEventKind.Stop&&e.Start.CastSerial==normal.Serial),"observer consumes source-retired normal197");
 var own=Wire().Observations.Skip(ownBegin).Where(p=>!p.Upload).ToArray();var other=wires[1]!.Observations.Skip(otherBegin).Where(p=>!p.Upload).ToArray();
 Check(own.Where(p=>p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{188,193,194,176,195,197}),"actual native176 precedes195 under original source1 clock");
 Check(other.Where(p=>p.Packet.Opcode is 2964 or 193 or 194 or 195 or 2965 or 176 or 197).Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{2964,193,194,2965,176,195,197}),"observer source1 early witness then identical native176");
 var start=other.Single(p=>p.Packet.Opcode==2964).Packet.Json<MobileBladeObserverStart>();var proof=other.Single(p=>p.Packet.Opcode==2965).Packet.Json<MobileBladeObserverImpact>();
 Check(MobileBladeObserverContract.IsStartValid(start)&&MobileBladeObserverContract.IsImpactValid(proof,start)&&start.PolicyId==MobileBladeObserverContract.StaffBasicAttackPolicyId&&start.Definition==OrdinaryRootDefinitions.StaffEndurance,"exact public v7 both-creation/source6 definition");
 Check(own.Single(p=>p.Packet.Opcode==176).Packet.Payload.SequenceEqual(other.Single(p=>p.Packet.Opcode==176).Packet.Payload),"both live native176 bytes identical");
 Check(!other.Any(p=>p.Packet.Opcode==188)&&other.Where(p=>p.Packet.Opcode==2961).All(p=>p.Packet.Json<MobileTumoDemoState>() is{RootImpact:null,NextCastSequence:1,PendingCastSerial:0}),"observer no private188 or owner state witness");
 var original=MobileWorldCodec.DecodeSpellCastRequest(new(187,Wire().Observations.Skip(ownBegin).Single(p=>p.Upload&&p.Packet.Opcode==187).Packet.Payload));
 string accepted=Json(Ledger()),rngBefore=Json(host.Store.State.MobileBladeRootCombats![Character()]);int replayBegin=Wire().Observations.Count;long stateBefore=Current().StateSequence;
 SendRaw(original);Until(()=>Current().StateSequence>stateBefore,"same-scope duplicate request response");
 Check(Json(Ledger())==accepted&&Json(host.Store.State.MobileBladeRootCombats![Character()])==rngBefore&&!Wire().Observations.Skip(replayBegin).Any(p=>!p.Upload&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197),"duplicate committed request no charge/random/stage replay");
 WaitReady();int cancelBegin=Wire().Observations.Count;Check(Client().TryCastBladeRootBasicAttack(Target()),"second bounded innate accepted intent");
 Until(()=>Ledger().Casts.Count==2&&Current().PendingCastSerial>0,"second actual accepted before source activation");
 Check(Ledger().Casts[1].OrdinaryMissile!.ActivatedFrame is null,"departure initiated before source delay5");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"owner explicit Leave cancels held ordinary missile");
 Check(Ledger().Casts[1] is{Status:"cancelled",RootImpact:null}&&Ledger().Casts[1].OrdinaryMissile!.ActivatedFrame is null,"cancelled before activate no collision or random draws");
 Until(()=>clients[1].RemotePlayerScope?.Registry.FindController(ObjGuid.Create(characters[0],11)) is null,"actual observer departure83 retires caster");
 Check(!Wire().Observations.Skip(cancelBegin).Any(p=>!p.Upload&&p.Packet.Opcode is 195 or 176 or 197)&&Ledger().Casts[1].Reason=="accepted_departure","actual Leave uses durable cancellation and scope departure without replayed cast/hurt/stop");
 host.Store.AfterWholeTransitionReplace=null;
 Check(Json(host.Store.State.MobileTumoCasts![characters[1]])==observerLedger&&Json(host.Store.State.MobileBladeRootCombats![characters[1]])==observerRng,"observer ledger/Gas/RNG unchanged across live two-owner chain");
 OnlineState snapshot;lock(Gate())snapshot=JsonSerializer.Deserialize<OnlineState>(Json(host.Store.State),BusinessStore.Json)!;
 checks+=StaffOrdinaryRootReceiptChecks.Run(snapshot,characters[0]);
 string retained=Json(snapshot.MobileTumoCasts![characters[0]]),retainedRng=Json(snapshot.MobileBladeRootCombats![characters[0]]);
 Console.WriteLine("ORDINARY_LIVE "+Json(new{normal, cancelled=Ledger().Casts[1],audits,owner=characters[0],observer=characters[1]}));
 foreach(var client in clients)client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();for(int i=0;i<wires.Length;i++){wires[i]?.Dispose();wires[i]=null;}
 host=NewHost();host.StartAsync().GetAwaiter().GetResult();active=0;wires[0]=new(host.Port);
 Check(Client().ConnectAsync("127.0.0.1",Wire().Port).GetAwaiter().GetResult(),"actual same-save cold TCP");
 var login=Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=usernames[0],Password=password});Check(login.Success&&login.BladeRootBasicAttackAccepted&&login.BladeRootStaffBasicAttackAccepted,"cold capability explicitly renegotiated");Enter(true);Refresh();
 Check(Json(Ledger())==retained&&Json(host.Store.State.MobileBladeRootCombats![Character()])==retainedRng,"actual cold retains both receipts/frequency/two RNG without replay");
 Check(Current().StaffBasicAttack is{WeaponEquipped:true}&&Current().BladeBasicAttack is{WeaponEquipped:false}&&Current().GloveBasicAttack is{WeaponEquipped:false}&&Current().BasicAttack is{EmptyWeapon:false}&&Current().Gas is{Current:10,Revision:1}&&Current().Definitions.Length==13&&!Client().BladeRootEndurancePending,"cold confirmed real1010 innate with original thirteen catalog and Gas10");
 Check(!Wire().Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197),"cold does not replay old missile/stages/damage");
 Console.WriteLine($"FINALPASS {checks} includes {audits} same-gate checks and eight immutable private groups; two accepted innate GS6 roots/zero MP/Gas, original missile1 Core clock, real1010 equipment, two-client public early176, replay/cancel and actual cold");
}
catch
{Console.WriteLine("PUBLIC_DIAGNOSTIC "+Json(new{active,phases=clients.Select(c=>new{c.Phase,c.Failure,c.ScopeEpoch,map=c.EnteredMap?.InstanceGuid.MapId,state=c.BladeRootEnduranceState}).ToArray()}));throw;}
finally
{host.Store.AfterWholeTransitionReplace=null;foreach(var c in clients)c.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{foreach(var w in wires)w?.Dispose();foreach(var c in clients)c.Dispose();}}
