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
if(args.Length!=5||args[3] is not ("2337" or "107")||args[4] is not ("accept-before" or "accept-after" or "impact-before" or "impact-after"))throw new ArgumentException("source-root original-maps fresh-output 2337|107 accept-before|accept-after|impact-before|impact-after");
int gs=int.Parse(args[3]),display=gs==2337?11803:11793,cost=gs==2337?1:4;uint weapon=gs==2337?1009u:1005u;bool afterReplace=args[4].EndsWith("after",StringComparison.Ordinal),impact=args[4].StartsWith("impact",StringComparison.Ordinal);
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;uint character=0,targetUid=28733;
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
MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootEndurance:true);
string activeSave=save;bool disposed=false;
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer NewHost()
{var value=new BusinessServer(new(business,activeSave,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));value.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);return value;}
var host=NewHost();BladeRootWireProbe? wire=null;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootEndurance:true);
long lastPump=Stopwatch.GetTimestamp();string username="blade"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
var sourceMpCredits=new Dictionary<uint,int>();var sourceMpSteps=new List<object>();uint pendingHeartbeat=0;NewMobileResourceState? pendingResource=null;
void FlushHeartbeat()
{
 if(pendingHeartbeat==0||pendingResource is null)return;
 uint id=pendingHeartbeat;var before=pendingResource;pendingHeartbeat=0;pendingResource=null;
 var result=host.MobileLastMetricHeartbeatResult??throw new Exception("missing actual source return");
 if(result.Heartbeat.Disposition!=FiniteHeartbeatDisposition.SourceReturned||result.Heartbeat.BoundaryPc!=0x5aaec4)throw new Exception("actual source heartbeat not returned");
 var after=result.Snapshot.Resources;int delta=after.Mp-before.Mp;
 if(delta<0)throw new Exception("unexpected idle mana debit");
 if(delta!=0){sourceMpCredits[id]=checked(sourceMpCredits.GetValueOrDefault(id)+delta);sourceMpSteps.Add(new{character=id,sourceBoundary="SourceReturned/0x5aaec4",before,after,delta});Console.WriteLine("ACTUAL_IDLE_MP "+Json(sourceMpSteps[^1]));}
}
void AttachHeartbeat(){pendingHeartbeat=0;pendingResource=null;host.BeforeMobileMetricHeartbeatForTest=id=>{FlushHeartbeat();var held=owners[id];pendingHeartbeat=id;pendingResource=held.Registry.CaptureMetric(held.Handle).Resources;};
host.AfterLifecycleTickBoundaryForTest=FlushHeartbeat;}
AttachHeartbeat();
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
 Until(()=>!client.BladeRootEndurancePending,"fresh equipment owner state");
 var equipment=client.EquipmentState!;long seq=client.BladeRootEnduranceState!.StateSequence;
 if(equipment.Items.SingleOrDefault(i=>i.Storage==0&&i.Slot==10)?.TypeId==type)return;
 Check(client.RequestEquipment(equipment,equipment.Items.Single(i=>i.TypeId==type)),"actual98 equip "+type);
 Until(()=>!equipment.Busy&&client.BladeRootEnduranceState is{Weapon:{Approved:true} w}&&w.Type==type&&client.BladeRootEnduranceState.StateSequence>seq,"actual equipment qualification "+type);
}
NewMobileResourceState Resources(){lock(Gate()){var o=owners[character];return o.Registry.CaptureMetric(o.Handle).Resources;}}
string Json(object value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
BladeRootWireProbe.Observation[] Since(int n)=>wire!.Observations.Skip(n).ToArray();
void NewCharacter()
{
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="新技"+Guid.NewGuid().ToString("N")[..6],AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"ordinary fresh character creation");character=created.CharacterId;
 Check(Ledger().PlayerSkillExtensionPolicyId is null&&Ledger().PlayerSkillExtensionSha256 is null&&Ledger().PlayerSkillBatch2PolicyId is null&&Ledger().PlayerWeaponSkillPolicyId is null&&Ledger().Gas==10&&ResourcesForStored().Mp==100,"fresh grants unchanged and no extension activation");
 Enter(true);Check(client.BladeRootEnduranceState!.ActionCatalogVersion==36&&client.BladeRootEnduranceState.Definitions!.Length==24&&client.BladeRootEnduranceState.Definitions!.Take(13).Select(d=>d.DefinitionId).SequenceEqual(BladeRootEnduranceDefinitions.Catalog18All.Select(d=>d.DefinitionId)),"wire catalog retains frozen13 prefix");
 Equip(1001);WalkTo(74.416f,78.4823f);Refresh();
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(24849,10)) is not null,"actual ordinary supplier known");
 Check(client.TryOpenRootWeaponSupply(24849),"real NPC24849 stopped2m menu");Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value?.CanGrant==true,"actual ordinary supply menu");
 Check(Ledger().PlayerWeaponSkillPolicyId is null&&client.EquipmentState!.Items.Count==3,"state/open no inventory or skill marker");
 Check(client.TryGrantRootWeapons(),"explicit ordinary pair grant");Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value?.HasExtension==true,"durable pair receipt");
 Until(()=>!client.BladeRootEndurancePending,"fresh postgrant original qualification");
 Check(client.EquipmentState!.Items.Count==5&&host.Store.State.MobileTumoWeapons![character].RootWeaponExtension is not null&&Ledger().PlayerWeaponSkillPolicyId is null,"actual inventory5 independent from skill activation");
 Equip(1009);Equip(1006);Equip(1001);var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} t&&client.IsBladeRootEnduranceTarget(t),"same known target");var npc=host.CaptureOrdinaryCreature(8,targetUid);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 StoredMobileMetricResources ResourcesForStored()=>host.Store.State.MobileMetricRecords[character].Resources;
}
void CaptureWire(string label)
{
 if(wire is null)return;Directory.CreateDirectory(output);
 File.WriteAllLines(Path.Combine(output,label+"-wire.jsonl"),wire.Observations.Where(p=>p.Packet.Opcode is 102 or 2700 or 2701 or 2702 or 2703 or 187 or 188 or 193 or 194 or 195 or 176 or 197 or 47 or 49 or 98 or 100 or 2961 or 417 or 2967 or 2968 or 2969)
  .Select(p=>JsonSerializer.Serialize(new{p.Upload,p.Timestamp,p.Packet.Opcode,payloadBase64=Convert.ToBase64String(p.Packet.Payload)})));
}
bool PlayerPacket(Jianxia2.Shared.Packet p)=>p.Opcode!=176||MobileWorldCodec.DecodeUnitHurt(new(176,p.Payload)).Attacker==client.HeroGuid;
StoredMobileTumoCast EstablishOtherRoot()
{
 int d=gs==2337?11793:11803,k=gs==2337?4:1;uint w=gs==2337?1005u:1009u;
 Equip(w);Refresh();Until(()=>client.CanCastBladeRootEndurance(Target(),d),"real other-root ready");
 int start=wire!.Observations.Count,n=Ledger().Casts.Count,mp=Resources().Mp,credits=sourceMpCredits.GetValueOrDefault(character);
 Check(client.TryCastBladeRootEndurance(Target(),d),"real other-root187 before fault root");
 Until(()=>Ledger().Casts.Count==n+1&&Ledger().Casts[^1].Status=="resolved"&&!client.BladeRootEndurancePending,"real other-root terminal");
 var c=Ledger().Casts[^1];Until(()=>Since(start).Any(p=>!p.Upload&&p.Packet.Opcode==197&&MobileWorldCodec.DecodeSpellStop(new(197,p.Packet.Payload)).SpellSerial==c.Serial),"real other-root197");
 Check(c.SourceSkillId==(gs==2337?107:2337)&&c.DisplaySkillId==d&&c.MpBefore-c.MpAfter==k&&Resources().Mp==mp-k+sourceMpCredits.GetValueOrDefault(character)-credits,"real exact other-root identity/debit plus source idle credit");
 Check(c.RootImpact is not null&&(gs==2337?c.BawangSnapshot is not null&&c.GunsaoSnapshot is null:c.GunsaoSnapshot is not null&&c.BawangSnapshot is null),"real other-root own committed witness, not hand-authored old history");
 return c;
}
OnlineState ReadState(byte[] bytes)=>JsonSerializer.Deserialize<OnlineState>(bytes,BusinessStore.Json)??throw new Exception("snapshot parse");
StoredMobileTumoCasts Owner(OnlineState state)=>state.MobileTumoCasts![character];
string OwnMarker(OnlineState state)=>gs==2337?Json(new{Owner(state).GunsaoPolicyId,Owner(state).GunsaoPolicySha256,Owner(state).GunsaoPolicyFirstSequence}):Json(new{Owner(state).BawangPolicyId,Owner(state).BawangPolicySha256,Owner(state).BawangPolicyFirstSequence,Owner(state).BawangValuePolicyId,Owner(state).BawangValuePolicySha256,Owner(state).BawangValuePolicyFirstSequence});
string OtherMarker(OnlineState state)=>gs==107?Json(new{Owner(state).GunsaoPolicyId,Owner(state).GunsaoPolicySha256,Owner(state).GunsaoPolicyFirstSequence}):Json(new{Owner(state).BawangPolicyId,Owner(state).BawangPolicySha256,Owner(state).BawangPolicyFirstSequence,Owner(state).BawangValuePolicyId,Owner(state).BawangValuePolicySha256,Owner(state).BawangValuePolicyFirstSequence});
void StopHost(bool unpublished)
{
 bool protectedShutdown=false;try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 catch(InvalidOperationException e)when(e.Message=="ordinary_unpublished_snapshot_shutdown"){protectedShutdown=true;}
 disposed=true;Check(protectedShutdown==unpublished,"shutdown exact unpublished protection, never overwrites durable proposed outcome");
}
try
{
 Check(MobileBladeRootCombatContract.ActionCatalogVersion==36,"matching frozen joint36 actual Host");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"fresh fault scenario TCP");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,"fresh synthetic account on NEW private Host");NewCharacter();
 var preceding=EstablishOtherRoot();Check(preceding.SourceSkillId!=gs&&preceding.RootImpact is not null,"other-root genuine committed prefix established before selected fault");Equip(weapon);Refresh();Until(()=>client.CanCastBladeRootEndurance(Target(),display),"exact fault root ready");
 int countBefore=Ledger().Casts.Count;string precedingBytes=Json(Ledger().Casts.ToArray()),otherMarker=OtherMarker(host.Store.State),ownBefore=OwnMarker(host.Store.State);
 string qiBefore=Json(new{Legacy=host.Store.State.MobileAggregatedQi?.GetValueOrDefault(character),V4=host.Store.State.MobileAggregatedQiExtensions?.GetValueOrDefault(character)});
 uint requestSerial=0;bool armed=false,fired=false;byte[]? proposalBytes=null,liveBeforeBytes=null,diskBeforeBytes=null;long hpAtSeam=0;int runtimeMpAtSeam=0,creditAtSeam=0;byte[]? matchingBeforeReplaceDisk=null,matchingBeforeReplaceProposal=null;int begin=wire.Observations.Count;
 string file=Path.Combine(save,"business-world.json");
 void AtReplace(bool post)
 {
  if(!armed||fired||!host.Store.HasPreparedWholeHold)return;
  byte[] bytes;
  if(post)bytes=File.ReadAllBytes(file);
  else
  {
   // Read the actual serialized proposal emitted by BusinessStore.Write. Never
   // write or substitute it. An unrelated source-heartbeat proposal cannot arm.
   string[] temporary=Directory.GetFiles(save,"business-world.json.*.tmp");
   if(temporary.Length!=1)throw new InvalidDataException("TEST_exact_one_actual_prepared_temp_required");
   bytes=File.ReadAllBytes(temporary[0]);
  }
  var proposed=ReadState(bytes);var casts=Owner(proposed).Casts;
  if(casts.Count!=countBefore+1||casts[^1].SourceSkillId!=gs||casts[^1].DisplaySkillId!=display||casts[^1].Serial!=requestSerial||casts[^1].Status!="pending"||(casts[^1].RootImpact is not null)!=impact)return;
  if(!post&&afterReplace){matchingBeforeReplaceDisk=File.ReadAllBytes(file);matchingBeforeReplaceProposal=bytes;return;}
  if(post&&!afterReplace)return;
  if(post&&(matchingBeforeReplaceDisk is null||matchingBeforeReplaceProposal is null||!matchingBeforeReplaceProposal.SequenceEqual(bytes)))throw new InvalidDataException("TEST_after_replace_must_match_exact_actual_prepared_before_bytes");
  var current=Ledger();
  if(impact?(current.Casts.Count!=countBefore+1||current.Casts[^1].Serial!=requestSerial||current.Casts[^1].RootImpact is not null):(current.Casts.Count!=countBefore))throw new InvalidDataException("TEST_exact_source_proposal_live_before_identity");
  liveBeforeBytes=JsonSerializer.SerializeToUtf8Bytes(host.Store.State,BusinessStore.Json);proposalBytes=bytes;diskBeforeBytes=post?matchingBeforeReplaceDisk:File.ReadAllBytes(file);
  hpAtSeam=host.CaptureOrdinaryCreature(8,targetUid).ResourceState.Hp;runtimeMpAtSeam=Resources().Mp;creditAtSeam=sourceMpCredits.GetValueOrDefault(character);
  fired=true;host.Store.BeforeReplace=null;host.Store.AfterWholeTransitionReplace=null;
  throw new InvalidOperationException("TEST_joint36_"+gs+"_"+args[4]);
 }
 host.BeforeHandle=p=>
 {
  if(p.Opcode!=187)return;var request=MobileWorldCodec.DecodeSpellCastRequest(new(187,p.Payload));if(request.SpellId!=display)return;
  if(armed)throw new InvalidDataException("TEST_duplicate_arming_request");requestSerial=request.SpellSerial;armed=true;
  host.Store.BeforeReplace=()=>AtReplace(false);if(afterReplace)host.Store.AfterWholeTransitionReplace=()=>AtReplace(true);
 };
 int requestMp,requestCredit;lock(Gate()){requestMp=Resources().Mp;requestCredit=sourceMpCredits.GetValueOrDefault(character);}
 Check(client.TryCastBladeRootEndurance(Target(),display),"actual selected root187 arms only its typed proposal");
 long deadline=Environment.TickCount64+12000;
 while(!fired||afterReplace||impact)
 {
  long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(lastPump,now).TotalSeconds;lastPump=now;client.Pump();client.AdvanceRepeated(dt);
  if(fired&&(!afterReplace&&!impact||client.Phase==MobileBootstrapPhase.Disconnected))break;
  if(Environment.TickCount64>deadline)throw new Exception("fault direct outcome timeout:"+client.Phase+":"+client.Failure);Thread.Sleep(2);
 }
 if(!afterReplace&&!impact)Until(()=>Since(begin).Any(p=>!p.Upload&&p.Packet.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Packet.Payload)).SpellSerial==requestSerial),"real preaccept refusal188");
 Check(fired&&proposalBytes is not null&&liveBeforeBytes is not null&&diskBeforeBytes is not null,"fault fired at exactly matching real proposal identity");
 var proposed=ReadState(proposalBytes!);var before=ReadState(liveBeforeBytes!);var accepted=Owner(proposed).Casts[^1];var trace=accepted.RootImpact?.Trace;
 Check(accepted.DefinitionId==(gs==2337?MobileGunsaoRootContract.DefinitionId:MobileBawangRootContract.DefinitionId)&&accepted.ManaCost==cost&&accepted.MpBefore-accepted.MpAfter==cost&&(gs==2337?accepted.GunsaoSnapshot is not null&&accepted.BawangSnapshot is null:accepted.BawangSnapshot is not null&&accepted.GunsaoSnapshot is null),"real proposal exact newroot typed snapshot and cost");
 Check(Json(Owner(proposed).Casts.Take(countBefore).ToArray())==precedingBytes&&OtherMarker(proposed)==otherMarker,"proposal preserves genuine otherroot entire accepted prefix and marker");
 Check(OwnMarker(proposed)!=ownBefore&&Json(new{Legacy=proposed.MobileAggregatedQi?.GetValueOrDefault(character),V4=proposed.MobileAggregatedQiExtensions?.GetValueOrDefault(character)})==qiBefore,"own marker staged only with own receipt, no Qi mutation");
 Check(runtimeMpAtSeam==requestMp-(impact?cost:0)+creditAtSeam-requestCredit,"runtime at exact seam equals real requested MP minus only prior committed debit plus actual source credits");
 if(impact)
 {
  Check(trace is not null&&trace.HpBefore==hpAtSeam&&trace.HpBefore-trace.HpAfter==trace.Damage,"actual proposed primary uses current live target HP and conserved trace");
  Check(Json(before.MobileBladeRootCombats![character])!=Json(proposed.MobileBladeRootCombats![character])&&before.MobileBladeRootCombats[character].ProbabilitySeed==trace!.SeedBefore&&proposed.MobileBladeRootCombats[character].ProbabilitySeed==trace.SeedAfter,"primary owns exact proposed probability RNG endpoints");
  Check(Owner(before).Casts[^1].RootImpact is null&&OwnMarker(before)==OwnMarker(proposed),"primary seam leaves accepted marker/cost prior to independent HP/RNG commit");
  var physical=trace!.PhysicalAttack??throw new Exception("actual selected physical source trace absent");
  Check(before.MobileBladeRootCombats![character].ExternalSeed==physical.ExternalSeedBefore&&proposed.MobileBladeRootCombats![character].ExternalSeed==physical.ExternalSeedAfter&&proposed.MobileBladeRootCombats[character].ExternalDrawCount-before.MobileBladeRootCombats[character].ExternalDrawCount==physical.ExternalDrawCount,"primary owns exact independent external RNG endpoints and count");
 }
 else Check(trace is null&&Json(before.MobileBladeRootCombats![character])==Json(proposed.MobileBladeRootCombats![character]),"acceptance does not produce damage or advance either RNG stream");
 var packets=Since(begin).Where(p=>!p.Upload&&PlayerPacket(p.Packet)).Select(p=>p.Packet).ToArray();
 Check(!packets.Any(p=>p.Opcode==176),"failed publication never emits own176");
 long actualLiveHpAfterFault=host.CaptureOrdinaryCreature(8,targetUid).ResourceState.Hp;Check(actualLiveHpAfterFault==hpAtSeam,"failed publication leaves actual target HP at captured prepublication value");
 Check(impact?packets.Count(p=>p.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Payload)).Error==0)==1:!packets.Any(p=>p.Opcode==188&&MobileWorldCodec.DecodeSpellCastResponse(new(188,p.Payload)).Error==0),"only a previously committed acceptance may emit successful188");
 if(!impact)Check(!packets.Any(p=>p.Opcode is 193 or 194 or 195 or 197),"unaccepted root never emits original stages");
 if(afterReplace)
 {
  Check(host.Store.WholeTransitionUnpublished&&Json(host.Store.State)==Json(before),"postreplace latches recovery with exact prepublication live state");
  Check(File.ReadAllBytes(file).SequenceEqual(proposalBytes!),"postreplace disk is actual proposed whole state, not stale live state");
 }
 else
 {
  Check(!host.Store.WholeTransitionUnpublished&&!host.Store.HasPreparedWholeHold,"definite prereplace failure clears hold without uncertain recovery latch");
  var disk=ReadState(File.ReadAllBytes(file));Check(Json(disk.MobileBladeRootCombats![character])==Json(before.MobileBladeRootCombats![character])&&OwnMarker(disk)==OwnMarker(before)&&OtherMarker(disk)==otherMarker,"prereplace disk does not acquire staged RNG or new marker");
  if(!impact)Check(Owner(disk).Casts.Count==countBefore&&OwnMarker(disk)==ownBefore,"prereplace acceptance adds no receipt or marker");
  else Check(Owner(disk).Casts.Count==countBefore+1&&Owner(disk).Casts[^1].RootImpact is null,"prereplace primary retains only actually accepted receipt, no invented damage");
 }
 host.BeforeHandle=null;host.Store.BeforeReplace=null;host.Store.AfterWholeTransitionReplace=null;
 CaptureWire("fault");client.Disconnect();StopHost(afterReplace);wire.Dispose();wire=null;
 byte[] durable=File.ReadAllBytes(file);var diskCold=ReadState(durable);string rngCold=Json(diskCold.MobileBladeRootCombats![character]);int mpCold=diskCold.MobileMetricRecords[character].Resources.Mp;string markerCold=OwnMarker(diskCold);
 host=NewHost();disposed=false;AttachHeartbeat();Check(Json(host.Store.State)==Json(diskCold),"cold constructor reads actual disk outcome without rewriting semantic state");
 int sourceCreditsBefore=sourceMpCredits.GetValueOrDefault(character);host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);
 Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"actual recovery TCP");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"actual recovery login without prior session reuse");Enter(true);Refresh();
 int expectedCount=countBefore+(!impact&&!afterReplace?0:1);Check(Ledger().Casts.Count==expectedCount,"cold contains exact durable receipt count only");
 if(expectedCount>countBefore)Until(()=>Ledger().Casts[^1].Status!="pending","cold retires real durable pending once");
 Check(Json(host.Store.State.MobileBladeRootCombats![character])==rngCold&&OwnMarker(host.Store.State)==markerCold&&OtherMarker(host.Store.State)==otherMarker&&Json(Ledger().Casts.Take(countBefore).ToArray())==precedingBytes,"cold never advances RNG or reinterprets either firstmarker/old prefix");
 Check(Resources().Mp==mpCold+sourceMpCredits.GetValueOrDefault(character)-sourceCreditsBefore,"cold no refund or second charge, separately observed idle credits only");
 long quiet=Environment.TickCount64+1500;Until(()=>Environment.TickCount64>=quiet,"cold beyond both root schedules");
 Check(!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197),"cold does not replay accepted/unpublished action or damage");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"normal final leave after recovery");CaptureWire("cold");
 File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,checks,sourceSkill=gs,boundary=args[4],scope="actual NEW Host TCP plus explicit persistence fault injection; real proposal inspected read-only; no source/RNG/HP or save substitution",proposalSha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(proposalBytes!)),liveBeforeSha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(liveBeforeBytes!)),diskBeforeReplaceSha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(diskBeforeBytes!)),hpAtSeam,runtimeMpAtSeam,actualPrimary=trace is null?null:new{trace.Outcome,trace.Damage,trace.HpBefore,trace.HpAfter,positive=trace.Damage>0},actualLiveHpAfterFault,actualSourceIdleMpSteps=sourceMpSteps,originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true}));
 Console.WriteLine("JOINT36_ROOT_FAULT_FINALPASS "+checks+" gs="+gs+" boundary="+args[4]);
}
catch(Exception ex){Directory.CreateDirectory(output);CaptureWire("failure");File.WriteAllText(Path.Combine(output,"failure.txt"),ex.ToString());throw;}
finally{AppDomain.CurrentDomain.FirstChanceException-=observedError;client.Disconnect();if(!disposed){try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}catch(InvalidOperationException e)when(e.Message=="ordinary_unpublished_snapshot_shutdown"){}}wire?.Dispose();}
