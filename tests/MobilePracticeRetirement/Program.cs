using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
if(args.Length!=7||args[6] is not("baseline" or "fixed"))throw new ArgumentException("source maps fresh-output growth-root experience-root starter-root baseline|fixed");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);bool fixedMode=args[6]=="fixed";
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
int checks=0;long ms=0;uint aId=0,bId=0;bool aDisconnected=false;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
MobileBootstrapClient Client()=>new(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatFuhu:true,enableCombatFuhuTiming:true);
using var a=Client();using var b=Client();
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableMultiCornerPath:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,
 EnableCombatFuhu:true,EnableCombatFuhuTiming:true)),clock);
host.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);
object Field(string name)=>typeof(BusinessServer).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(host)!;
object Gate()=>Field("_gate");
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual(uint id)
{lock(Gate()){var o=owners[id];if(!o.Registry.IsLive(o.Handle))throw new Exception("actual handle retired");return(o.Registry.CaptureMetric(o.Handle).State,o.Registry.InspectMetricQueue(o.Handle),o.Registry.IsMetricSpatialTransferReady(o.Handle));}}
bool Idle(uint id){var x=Actual(id);return !x.State.Moving&&x.Queue.PendingCount==0&&x.Queue.RouteToken is null&&x.Ready;}
StoredMobilePracticeSkill Skill(uint id){lock(Gate())return host.Store.State.MobileMetricRecords[id].PracticeSkill??throw new Exception("actual practice missing");}
MobileOrdinaryMapEntry Entry(){lock(Gate())return((MobileOrdinaryMapEntries)Field("_mobileOrdinaryMaps")).Find(8,28732)!;}
void Until(Func<bool> done,string label,bool frozen=false,int seconds=25)
{
 long until=Environment.TickCount64+seconds*1000;
 while(true)
 {
  if(!frozen){clock.Advance(56);ms+=56;}host.PollMobileBootstrapOnce();a.Pump();b.Pump();
  if(!frozen){a.AdvanceRepeated(.056);b.AdvanceRepeated(.056);}
  if(a.Phase==MobileBootstrapPhase.Failed||b.Phase==MobileBootstrapPhase.Failed||(!aDisconnected&&aId!=0&&a.Phase==MobileBootstrapPhase.Disconnected)||bId!=0&&b.Phase==MobileBootstrapPhase.Disconnected||Environment.TickCount64>until)
   throw new Exception(label+":A="+a.Phase+":"+a.Failure+":"+a.CombatPractice.Error+":B="+b.Phase+":"+b.Failure+":"+b.CombatPractice.Error+":host="+host.MobileAdmissionDiagnostics+":Aroot="+(aId==0?"none":Skill(aId).Casts.LastOrDefault()?.Status)+":Broot="+(bId==0?"none":Skill(bId).Casts.LastOrDefault()?.Status));
  if(done())return;Thread.Sleep(1);
 }
}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request,bool frozen=false)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op,frozen);return value!;}
void Enter(MobileBootstrapClient c)
{Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"actual45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"82/56");c.RepeatedPath!.SetNavigation(NavigationMesh.Load(c.EnteredMap!.InstanceGuid.MapId==8?west:east));Until(()=>c.RepeatedPath.CanClick&&c.MovementWritesCompleted,"actual57 ready");}
void Walk(MobileBootstrapClient c,uint id,float x,float z,bool portal=false)
{
 var path=c.RepeatedPath!;uint map=c.EnteredMap!.InstanceGuid.MapId;string file=map==8?west:east;
 var nav=NavigationMesh.Load(file);var metricNav=MetricNavigation.Load(file,MobileMapDefinition.Resolve(map,true));var before=Actual(id);
 var route=nav.FindPath(new(path.Motion.Position.X,0,path.Motion.Position.Z),new(x,0,z))??throw new Exception("navigation path absent");
 Check(Idle(id)&&metricNav.TryAcceptPath(before.State.Position,new(x,z),route.Select(p=>new MetricPoint(p.X,p.Z)).ToArray(),out _,out _),"whole47 validated from actual origin");
 ulong walkToken=checked(before.Queue.LastToken+1);var old=owners[id];bool portalReady=false;
 if(portal)host.BeforeBoundedPortalCommitForTest=()=>portalReady=old.Registry.IsMetricSpatialTransferReady(old.Handle)&&old.Registry.InspectMetricQueue(old.Handle).PendingCount==0;
 Check(c.RequestRepeatedPath(new(x,0,z)),"actual original47 whole route");
 if(portal){Until(()=>c.Phase==MobileBootstrapPhase.Loading,"portal43/44",seconds:60);host.BeforeBoundedPortalCommitForTest=null;Check(portalReady,"actual portal idle/FIFO gate");return;}
 Until(()=>c.MovementWritesCompleted&&Actual(id).Queue.LastToken>=walkToken,"47 queued",seconds:60);
 Until(()=>!path.Motion.Moving&&c.MovementWritesCompleted&&Actual(id).Queue.LastToken>walkToken&&Idle(id),"original49 actual stop token/idle/empty FIFO",seconds:60);
 Console.WriteLine($"ROUTE actor={id} map={map} points={route.Count} actual={Actual(id).State.Position} local={path.Motion.Position} remaining={MetricPoint.Distance(Actual(id).State.Position,new(x,z)):R}");
}
void Story(MobileBootstrapClient c,Func<bool> request)
{Check(request(),"actual261 request");Until(()=>c.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,"261 result");Check(c.Starter261.Reply is{Accepted:true,Saved:true},"261 saved");}
void Practice(MobileBootstrapClient c,Func<bool> request)
{Check(request(),"actual practice request");Until(()=>c.CombatPractice.State is MobileCombatPracticeLoadState.Ready or MobileCombatPracticeLoadState.Error,"practice result");Check(c.CombatPractice.State==MobileCombatPracticeLoadState.Ready&&c.CombatPractice.Lesson is{Saved:true},"practice saved");}
string aUser="retirea"+Guid.NewGuid().ToString("N")[..10],aPassword=Guid.NewGuid().ToString("N");
uint Create(MobileBootstrapClient c,int port,string name,string user,string password)
{
 Check(c.ConnectAsync("127.0.0.1",port).GetAwaiter().GetResult(),"actual TCP");
 Check(Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username=user,Password=password}).Success,"actual auth");
 var created=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"fresh actual role");uint id=created.CharacterId;
 Check(Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"actual select");Enter(c);
 Walk(c,id,74.4160003662f,79.4822998047f);
 var elder=host.CaptureOrdinaryCreature(25,24849);Check(MetricPoint.Distance(Actual(id).State.Position,new(elder.Position.X,elder.Position.Z))<=2,"actual elder contact2m");
 Story(c,c.TryRequestStarter261State);Story(c,c.TryOpenStarter261);Story(c,c.TryAcceptStarter261);Story(c,c.TryFinishStarter261);Story(c,c.TryCloseStarter261);
 Check(c.TryRequestManualLevelUp(),"actual622");Until(()=>c.Presentation.CurrentLevel==2,"actual level2");
 Until(()=>host.Store.State.AdventurePlayers[id].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"actual growth timer",seconds:30);
 Practice(c,c.TryRequestCombatPracticeState);Practice(c,c.TryOpenCombatPractice);Practice(c,c.TryLearnCombatPractice);
 Practice(c,()=>c.TryOpenCombatPractice(46));Practice(c,()=>c.TryLearnCombatPractice(46));
 var portal=MobileWalkPortal.ForMap(25);Walk(c,id,(float)portal.X,(float)portal.Z,true);Enter(c);Check(c.EnteredMap!.InstanceGuid.MapId==8,"actual map8");
 Walk(c,id,35.2f,53.2f);Practice(c,c.TryRequestCombatPracticeState);return id;
}
New_OrdinaryObject Target(MobileBootstrapClient c)=>c.OrdinaryScope!.Registry.FindController(ObjGuid.Create(28732,10))??throw new Exception("known28732 absent");
MobilePracticeRootReceipt Accept(MobileBootstrapClient c,uint id,int skill)
{
 clock.Advance(2100);ms+=2100;Until(()=>c.CanCastCombatPractice(Target(c),skill)&&Idle(id),"current cast ready");int count=Skill(id).Casts.Count,events=c.CombatPracticeEvents.Count;
 Check(c.TryCastCombatPractice(Target(c),skill),"actual187");
 // This profile negotiates timing only for46. Its35 compatibility producer
 // sends188 then195; both consumers require the accepted SN/instance first.
 var expected=skill switch{46=>MobileCombatPracticeEventKind.Chant,35=>MobileCombatPracticeEventKind.Cast,_=>throw new InvalidOperationException("fixture skill outside current profile")};
 uint display=skill==46?11046u:11069u;
 Until(()=>Skill(id).Casts.Count==count+1&&c.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==expected&&e.SkillId==display&&e.CastSerial!=0&&e.CastInstance==(((ulong)id<<32)|checked((uint)Skill(id).Casts[^1].Sequence))),$"real188 accepted and{(skill==46?193:195)} exact instance",frozen:true);
 var receipt=Skill(id).Casts[^1];Check(receipt.Status=="pending"&&receipt.Impacts.Count==0,"accepted root frozen before first impact");return receipt;
}
void SameHistory(MobilePracticeRootReceipt before,MobilePracticeRootReceipt after,string status)
{Check(after.Status==status&&JsonSerializer.Serialize(before with{Status=status},BusinessStore.Json)==JsonSerializer.Serialize(after,BusinessStore.Json),"only pending status changes; full debit/impact/RNG/root history retained");}
AttributeCaptureProxy? relay=null;
try
{
 host.StartAsync().GetAwaiter().GetResult();aId=Create(a,host.Port,"退役甲",aUser,aPassword);
 relay=new AttributeCaptureProxy(host.Port);bId=Create(b,relay.Port,"留场乙","retireb"+Guid.NewGuid().ToString("N")[..10],Guid.NewGuid().ToString("N"));
 Until(()=>a.RemotePlayerScope?.Registry.FindController(ObjGuid.Create(bId,11)) is not null&&b.RemotePlayerScope?.Registry.FindController(ObjGuid.Create(aId,11)) is not null,"actual two known peers82");
 var npc=Entry();var creation=npc.CreationIdentity;var oldObject=Target(b);var oldClientCreation=oldObject.CreationIdentity;
 var accepted=Accept(a,aId,46);Check(accepted.Mana is{Cost:8},"actual committed MP8 root");
 var beforeMetric=host.Store.State.MobileMetricRecords[aId];int aEventCount=a.CombatPracticeEvents.Count;
 Check(Call<ActionResult>(a,Op.CharacterLeave,new EmptyRequest(),true).Success,"actual CharacterLeave after188");
 Until(()=>b.RemotePlayerScope!.Registry.FindController(ObjGuid.Create(aId,11)) is null,"actual departing player83",frozen:true);
 SameHistory(accepted,Skill(aId).Casts[^1],fixedMode?"cancelled":"pending");
 Check(host.Store.State.MobileMetricRecords[aId].Resources.Mp==beforeMetric.Resources.Mp&&Skill(aId).Gas==accepted.GasAfter,"leave never refunds actual MP/Gas");
 Check(((System.Collections.IDictionary)Field("_mobilePracticeCasts")).Count==0,"departed live context gone");
 // Only B's ordinary source results may change this NPC. No HP, seed, spawn,
 // position or save mutation is used to make the scenario pass.
 int attempts=0;
 while(!host.CaptureOrdinaryCreature(8,28732).IsDead&&Skill(bId).Gas>0)
 {
  Check(attempts++<10,"bounded natural B cast budget");var r=Accept(b,bId,35);
  Until(()=>Skill(bId).Casts[^1].Sequence==r.Sequence&&Skill(bId).Casts[^1].Status!="pending","B actual source settlement");
  var result=Skill(bId).Casts[^1];Check(result.Impacts.Count>0,"B real176 receipt, natural miss allowed");
  Console.WriteLine($"B_RESULT seq={result.Sequence} status={result.Status} damage={string.Join(',',result.Impacts.Select(i=>i.Damage))} hp={result.Impacts[^1].HpAfter}");
  if(result.Impacts[^1].HpAfter==0)Until(()=>host.CaptureOrdinaryCreature(8,28732).IsDead&&oldObject.Snapshot().Body.Unit.IsDead,"source171 after actual lethal176");
 }
 Check(host.CaptureOrdinaryCreature(8,28732).IsDead,"B naturally killed same creation within existing budget");
 Check(ReferenceEquals(Entry().CreationIdentity,creation),"same actual NPC creation before source deadline");
 long observedDeathFrame=host.MobileBootstrapDiagnostics.Accepted;
 var dead=host.InspectMobileCombatRespawnWait();Check(dead.DelayFrames==540&&dead.Runtime.IsDead,"actual source +18c0=540");
 if(!fixedMode)
 {
  Until(()=>npc.Creature.CapturePracticeRespawnDue() is not null,"actual source action6 strict540 due",seconds:30);
  var due=npc.Creature.CapturePracticeRespawnDue()!;long reached=host.MobileBootstrapDiagnostics.Accepted;
  Until(()=>host.MobileBootstrapDiagnostics.Accepted>=reached+12,"additional actual accepted opportunities");
  Check(npc.Creature.ReadPracticeRespawnDelay()==540&&due.Frame>due.Deadline&&npc.Creature.InspectRuntime().LastResult?.BoundaryPc==0x5bf215,"actual recovered source boundary, not guessed wall delay");
  Check(ReferenceEquals(Entry().CreationIdentity,creation)&&host.CaptureOrdinaryCreature(8,28732).IsDead&&Skill(aId).Casts[^1].Status=="pending","BASELINE orphan durable pending blocks source-due same creation");
  Check(((System.Collections.IDictionary)Field("_mobilePracticeCasts")).Count==0,"no live cast context explains baseline block");
  File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{Mode="baseline",Checks=checks,DueFrame=due.Frame,Deadline=due.Deadline,Delay=npc.Creature.ReadPracticeRespawnDelay(),ObservedDeathFrame=observedDeathFrame,OwnerStatus=Skill(aId).Casts[^1].Status,AcceptedManaCost=accepted.Mana!.Cost,Attempts=attempts},new JsonSerializerOptions{WriteIndented=true}));
 }
 else
 {
  Until(()=>!ReferenceEquals(Entry().CreationIdentity,creation)&&b.OrdinaryScope!.Registry.FindController(ObjGuid.Create(28732,10)) is{} fresh&&!ReferenceEquals(fresh.CreationIdentity,oldClientCreation),"source deadline reconstructs83/82 after durable cancel",seconds:30);
  var fresh=Target(b);Check(!b.OrdinaryScope!.Current(oldObject)&&b.OrdinaryScope.Current(fresh)&&fresh.Snapshot().Body.Values64[3]==144,"new creation HP144; old held object retired");
  var lifecycle=relay.Attributes.ToArray().Where(p=>p.Opcode==83?MobileWorldCodec.DecodeRemoveObject(new(p.Opcode,p.Payload)).Uid==28732:MobileWorldCodec.DecodeCreateObject(new(p.Opcode,p.Payload),b.HeroGuid).Guid.Uid==28732).Select(p=>p.Opcode).ToArray();
  Check(lifecycle.SequenceEqual(new ushort[]{82,83,82}),"actual NPC wire initial82 death-lifetime83 new82");
  // Two short departures exercise the same Unselect entry, without another kill
  // or respawn matrix. Existing accepted debit/history is still retained.
  Check(Call<ActionResult>(a,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=aId}).Success,"reselect same actor");Enter(a);Practice(a,a.TryRequestCombatPracticeState);
  var logoutRoot=Accept(a,aId,46);var logoutMetric=host.Store.State.MobileMetricRecords[aId];
  Check(Call<ActionResult>(a,Op.Logout,new EmptyRequest(),true).Success,"actual Logout accepted root");SameHistory(logoutRoot,Skill(aId).Casts[^1],"cancelled");
  Check(host.Store.State.MobileMetricRecords[aId].Resources.Mp==logoutMetric.Resources.Mp,"Logout preserves committed MP8");
  Check(Call<AuthResult>(a,Op.AuthLogin,new AuthRequest{Username=aUser,Password=aPassword}).Success,"same account real login afterLogout");
  Check(Call<ActionResult>(a,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=aId}).Success,"same actor new selection");Enter(a);Practice(a,a.TryRequestCombatPracticeState);
  var socketRoot=Accept(a,aId,35);clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(socketRoot.AcceptedMs+400));
  Until(()=>Skill(aId).Casts[^1].Impacts.Count==1,"one actual committed impact before socket close",frozen:true);
  var partial=Skill(aId).Casts[^1];Check(partial.Status=="pending","partial source root remains pending before second opportunity");
  var socketMetric=host.Store.State.MobileMetricRecords[aId];aDisconnected=true;a.Disconnect();
  Until(()=>Skill(aId).Casts[^1].Status=="cancelled"&&b.RemotePlayerScope!.Registry.FindController(ObjGuid.Create(aId,11)) is null,"actual socket-finally Unselect durable cancel and83",frozen:true);
  SameHistory(partial,Skill(aId).Casts[^1],"cancelled");Check(Skill(aId).Gas==socketMetric.PracticeSkill!.Gas&&host.Store.State.MobileMetricRecords[aId].Resources.Mp==socketMetric.Resources.Mp,"socket close keeps committed Gas/MP and first impact");
  var retired=JsonSerializer.Serialize(Skill(aId),BusinessStore.Json);long aRev=host.Store.State.MobileMetricRecords[aId].Revision;
  clock.Advance(2100);ms+=2100;long frame=host.MobileBootstrapDiagnostics.Accepted;Until(()=>host.MobileBootstrapDiagnostics.Accepted>frame+2,"post-retirement accepted opportunities");
  Check(JsonSerializer.Serialize(Skill(aId),BusinessStore.Json)==retired&&host.Store.State.MobileMetricRecords[aId].Revision==aRev,"departure is idempotent; no late second impact or repeated cancel write");
  File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{Mode="fixed",Checks=checks,ObservedDeathFrame=observedDeathFrame,Delay=540,OwnerStatus=Skill(aId).Casts[^1].Status,Attempts=attempts,CharacterLeave=true,Logout=true,SocketFinally=true,PreservedImpacts=partial.Impacts.Count},new JsonSerializerOptions{WriteIndented=true}));
 }
 Console.WriteLine($"FINALPASS {checks} {args[6]} actual durable-retirement/death/reconstruction checks");
}
finally{a.Disconnect();b.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{relay?.Dispose();}}
