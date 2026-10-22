using Packet = Jianxia2.Shared.Packet;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.MobileWorldProtocol;
using System.Collections;
using System.Net.Sockets;
using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
using Jianxia2.Client.Networking.MobileBootstrap;
// Historical catalog45/world53 evidence runner, deliberately not a current test entry.
if(Environment.GetEnvironmentVariable("EQUIPMENT262_HISTORICAL_EVIDENCE")!="1"||MobileBladeRootCombatContract.ActionCatalogVersion!=45)
 throw new InvalidOperationException("historical_equipment262_catalog45_evidence_only_not_current_acceptance");
if(args.Length is<4 or>5)throw new ArgumentException("lane-root maps synthetic-fixture-directory fresh-output");
string root=Path.GetFullPath(args[0]),fixture=Path.GetFullPath(args[2]),output=Path.GetFullPath(args[3]);
if(Directory.Exists(output))throw new IOException("fresh-output-required");Directory.CreateDirectory(output);
int checks=0;void Check(bool b,string label){if(!b)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
byte[] original=File.ReadAllBytes(Path.Combine(fixture,"business-world.json"));var s=JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)!;

// NEW current-catalog synthetic initial state, not a production-save migration.
s.MobileTumoWorld=s.MobileTumoWorld! with{Version=53,Sha256=MobileBladeRootCombatPolicy.V2EnduranceHash};
foreach(uint k in s.MobileTumoCasts!.Keys.ToArray())s.MobileTumoCasts[k]=s.MobileTumoCasts[k] with{Version=53};
foreach(uint k in s.MobileBladeRootCombats!.Keys.ToArray())s.MobileBladeRootCombats[k]=s.MobileBladeRootCombats[k] with{Version=53};
BusinessStore.Validate(s);
uint id=s.MobileTumoWeapons!.First(x=>x.Value.Version==3).Key;string username=s.Characters[id].Account,password=Guid.NewGuid().ToString("N");var credentials=PasswordCredentials.Create(password);s.Accounts[username].Salt=credentials.Salt;s.Accounts[username].PasswordHash=credentials.Hash;
string key="gs-0-3-10005-base-blade-v1";long now=MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(s,id)+1;
var enabledSources=ConfiguredWeaponSourceRegistry.Shipping.EnabledSources;if(enabledSources.Count>1)throw new InvalidDataException("test_requires_zero_or_one_enabled_source");
string sourceSha=enabledSources.SingleOrDefault()??MobileWeaponSourceTemplates.SourceSha256;bool newSource=sourceSha!=MobileWeaponSourceTemplates.SourceSha256;
var permit=newSource?ConfiguredWeaponGrantApproval.AuthorizeSource(id,s.AdventurePlayers[id].CharacterGeneration,key,sourceSha,new HashSet<uint>{id},new HashSet<string>{key},new HashSet<string>{sourceSha},1):ConfiguredWeaponGrantApproval.Authorize(id,s.AdventurePlayers[id].CharacterGeneration,key,new HashSet<uint>{id},new HashSet<string>{key},1);
var receipt=ConfiguredWeaponPolicy.StageGrant(s,permit,ConfiguredWeaponCatalog.Hash("tcp-explicit-server-grant"),ConfiguredWeaponCatalog.Hash("tcp-explicit-request"),now);
Check(receipt.Instance.SourceSha256==sourceSha&&receipt.SourceBinding?.SourceSha256==(newSource?sourceSha:null),"trusted source config reaches actual granted instance");
MobileTumoEquipmentPolicy.StageSwap(s,id,(uint)receipt.InitialBagSlot,uint.MaxValue,true);BusinessStore.Validate(s);
string save=Path.Combine(output,"configured-equipment-combat-private");Directory.CreateDirectory(save);File.WriteAllBytes(Path.Combine(save,"business-world.json"),JsonSerializer.SerializeToUtf8Bytes(s,BusinessStore.Json));File.Copy(Path.Combine(fixture,"mobile-bootstrap-save.json"),Path.Combine(save,"mobile-bootstrap-save.json"));
var clock=new TestClock();clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(now+10000));string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
var options=MobileBootstrapLaunch.Parse(["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"])!;
string admission=Path.Combine(save,"NEW-admission.json");File.WriteAllText(admission,JsonSerializer.Serialize(new ConfiguredCombatAdmissionDocument(1,true,save,[username],[id],[key],[sourceSha])));
var host=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options,ConfiguredWeaponCombatAdmissionPath:admission),clock);
AuthRequest Login(string? sha,string? user=null)=>new(){RequestId=Guid.NewGuid().ToString("N"),Username=user??username,Password=password,BladeRootEndurance=true,PlayerRootCatalogVersion=MobileBladeRootCombatContract.ActionCatalogVersion,MultiCornerPath=true,ConfiguredEquipmentSha256=sha,ConfiguredCombatSha256=sha is null?null:ConfiguredWeaponCombatContract.Sha256};
bool hostDisposed=false;
try
{
 host.StartAsync().GetAwaiter().GetResult();
 using(var good=new RawSession(host)){var a=good.Call(Op.AuthLogin,Login(ConfiguredEquipmentManifest.Sha256),Op.AuthResult).Json<AuthResult>();Check(a.Success&&a.ConfiguredEquipmentSha256==ConfiguredEquipmentManifest.Sha256&&a.ConfiguredCombatSha256==ConfiguredWeaponCombatContract.Sha256,"actual TCP equipment capability accepted");
 const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;var tickets=(IDictionary)typeof(BusinessServer).GetField("_tickets",flags)!.GetValue(host)!;var ticketType=tickets.GetType().GetGenericArguments()[1];tickets.Add("NEW-equipment-expired",Activator.CreateInstance(ticketType,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic,null,[username,0L],null)!);
 string Tickets()=>string.Join(";",tickets.Keys.Cast<string>().Select(k=>k+":"+ticketType.GetField("Expires",flags)!.GetValue(tickets[k])+":"+ticketType.GetField("Revoked",flags)!.GetValue(tickets[k])).Order());
 void RejectAuth(ushort op,Versioned request,string label,string error="configured_equipment_capability_mismatch"){string accounts=JsonSerializer.Serialize(host.Store.State.Accounts,BusinessStore.Json),prior=Tickets();byte[] disk=File.ReadAllBytes(Path.Combine(save,"business-world.json"));using var peer=new RawSession(host);var r=peer.Call(op,request,Op.AuthResult).Json<AuthResult>();Check(!r.Success&&r.Error==error&&r.ConfiguredCombatSha256 is null&&r.ConfiguredEquipmentSha256 is null,label+" rejected");Check(accounts==JsonSerializer.Serialize(host.Store.State.Accounts,BusinessStore.Json)&&prior==Tickets()&&disk.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json"))),label+" accounts tickets disk unchanged");}
 RejectAuth(Op.AuthRegister,Login(new string('0',64),"eq261reject"),"bad hash register");RejectAuth(Op.AuthLogin,Login(new string('0',64)),"bad hash login");RejectAuth(Op.AuthResume,new ResumeRequest{RequestId=Guid.NewGuid().ToString("N"),Token=a.Token!,BladeRootEndurance=true,PlayerRootCatalogVersion=MobileBladeRootCombatContract.ActionCatalogVersion,MultiCornerPath=true,ConfiguredEquipmentSha256=new string('0',64)},"bad hash resume");RejectAuth(Op.AuthRegister,Login(ConfiguredEquipmentManifest.Sha256,"NEW-combat-register") with{ConfiguredCombatSha256=new string('0',64)},"combat bad hash register","configured_combat_capability_mismatch");
 RejectAuth(Op.AuthLogin,Login(ConfiguredEquipmentManifest.Sha256) with{ConfiguredCombatSha256=new string('0',64)},"combat bad hash login","configured_combat_capability_mismatch");
 RejectAuth(Op.AuthResume,new ResumeRequest{RequestId=Guid.NewGuid().ToString("N"),Token=a.Token!,BladeRootEndurance=true,PlayerRootCatalogVersion=MobileBladeRootCombatContract.ActionCatalogVersion,MultiCornerPath=true,ConfiguredEquipmentSha256=ConfiguredEquipmentManifest.Sha256,ConfiguredCombatSha256=new string('0',64)},"combat bad hash resume","configured_combat_capability_mismatch");
 Check(tickets.Contains("NEW-equipment-expired"),"preflight precedes expired ticket cleanup");tickets.Remove("NEW-equipment-expired");
 }
 using(var legacy=new RawSession(host)){var a=legacy.Call(Op.AuthLogin,Login(null),Op.AuthResult).Json<AuthResult>();Check(a.Success&&a.ConfiguredEquipmentSha256 is null,"unnegotiated observer login has no equipment capability");byte[] disk=File.ReadAllBytes(Path.Combine(save,"business-world.json"));string before=JsonSerializer.Serialize(host.Store.State,BusinessStore.Json);var r=legacy.Call(Op.CharacterSelect,new CharacterSelectRequest{RequestId=Guid.NewGuid().ToString("N"),CharacterId=id},Op.Result).Json<ActionResult>();Check(!r.Success&&r.Error=="configured_equipment_observer_capability_required","unnegotiated observer cannot select configured owner");Check(before==JsonSerializer.Serialize(host.Store.State,BusinessStore.Json)&&disk.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json"))),"unnegotiated observer rejection no live or disk mutation");}
 if(args.Length==5&&args[4]=="--auth-only"){Console.WriteLine($"FINALPASS EquipmentTcpAuth {checks}; client creation pending");return;}
 long ms=0;using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableMultiCornerPath:true,enableBladeRootEndurance:true,monotonicMilliseconds:()=>ms){EnableConfiguredWeaponCombat=true};
 void Until(Func<bool> done,string label){long deadline=Environment.TickCount64+25000;while(true){clock.Advance(5);ms+=5;host.PollMobileBootstrapOnce();client.Pump();client.AdvanceRepeated(0.005);if(done())return;if(client.Phase==MobileBootstrapPhase.Failed||Environment.TickCount64>deadline)throw new Exception(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure);Thread.Sleep(1);}}
 T Call<T>(ushort op,Versioned value)where T:Versioned{string rid=client.SendControl(op,value);T? result=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==rid)result=(T)r.Value;return result is not null;},"control");return result!;}
 using var wire=new BladeRootWireProbe(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"client TCP connected");Until(()=>client.Phase==MobileBootstrapPhase.Connected,"connect");var auth=Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password});Check(auth.Success,"actual client auth");var selected=Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id});Check(selected.Success&&selected.ConfiguredEquipment?.Items.Single().Type==900005,"actual selection returns validated ledger view");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"map load request");Check(client.CompleteMapLoad(client.ScopeEpoch),"map load acknowledged by test harness");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.EquipmentState is not null,"actual inventory creation");Check(client.EquipmentState?.Items.Single(x=>x.Storage==0).TypeId==900005,"actual TCP client equipped NEW item");Check(client.EquipmentState!.Items.Single(x=>x.Storage==0).Name.Contains("NEW"),"actual display label explicit NEW");

 Check(selected.ConfiguredEquipment!.Version==(newSource?3:2)&&selected.ConfiguredEquipment.Items.Single().SourceBinding==receipt.SourceBinding,"real select source binding matches trusted grant");
 SourceOfferChecks.Run(client,auth,selected.ConfiguredEquipment,Check);
 client.RepeatedPath!.SetNavigation(NavigationMesh.Load(west));
 Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted&&client.BladeRootEnduranceState is{Saved:true,Status:not("loading" or "save_pending"),TargetKnown:true},"ready root world");
 New_OrdinaryObject Target()=>client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(28732,10))!;
 if(!client.CanCastBladeRootBasicAttack(Target()))
 {var point=host.CaptureOrdinaryCreature(8,28732).Position;Check(client.RequestRepeatedPath(new(point.X,0,point.Z)),"actual47 approach");Until(()=>client.MovementWritesCompleted&&!client.RepeatedPath!.Motion.Moving,"approach ended");}
 Until(()=>client.CanCastBladeRootBasicAttack(Target()),"configured actual client GS3 enabled:"+client.BladeRootBasicAttackUnavailableReason(Target()));
 byte[] beforeFailedWrite=File.ReadAllBytes(Path.Combine(save,"business-world.json"));string beforeFailedLive=JsonSerializer.Serialize(host.Store.State,BusinessStore.Json);int failedWrites=0,ownerBeforeFailedWrite=host.Store.State.MobileTumoWeapons![id].Version;
 host.Store.BeforeReplace=()=>{failedWrites++;throw new InvalidOperationException("NEW-injected-pre-replace");};
 int priorPackets=wire.Observations.Count;Check(client.TryCastBladeRootBasicAttack(Target()),"write-failure cast submitted");
 long faultDeadline=Environment.TickCount64+15000;
 while(failedWrites==0||!wire.Observations.Skip(priorPackets).Any(o=>!o.Upload&&o.Packet.Opcode==188))
 {host.PollMobileBootstrapOnce();client.Pump();if(Environment.TickCount64>faultDeadline)throw new Exception("write failure response missing");Thread.Sleep(1);}
 host.Store.BeforeReplace=null;
 Check(host.Store.State.MobileTumoWeapons![id].Version==ownerBeforeFailedWrite&&beforeFailedLive==JsonSerializer.Serialize(host.Store.State,BusinessStore.Json)&&beforeFailedWrite.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json"))),"pre-replace failure keeps current owner and all resources/disk unchanged");
 Until(()=>client.CanCastBladeRootBasicAttack(Target()),"failed cast cleared for safe retry");
 int count=host.Store.State.MobileTumoCasts![id].Casts.Count,observations=wire.Observations.Count;
 Check(client.TryCastBladeRootBasicAttack(Target()),"actual client187 GS3 submitted");
 Until(()=>host.Store.State.MobileTumoCasts![id].Casts.Count==count+1,"actual server acceptance");
 var persisted=JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(save,"business-world.json")),BusinessStore.Json)!;
 Check(persisted.MobileTumoWeapons![id]==host.Store.State.MobileTumoWeapons![id]||JsonSerializer.Serialize(persisted.MobileTumoWeapons[id],BusinessStore.Json)==JsonSerializer.Serialize(host.Store.State.MobileTumoWeapons[id],BusinessStore.Json),"committed owner marker identical on disk and live");
 MobileTumoEquipmentPolicy.View(host.Store.State,id);Check(true,"same-session equipment view readable after owner publish");
 var cast=host.Store.State.MobileTumoCasts![id].Casts.Last();Check(cast.ConfiguredAttack?.Source.SourceInstanceId==10&&cast.PhysicalAttack is null&&host.Store.State.MobileTumoWeapons![id].Version==5,"TCP admission proves new snapshot and owner5");
 Until(()=>host.Store.State.MobileTumoCasts![id].Casts.Last().Status!="pending","actual cast ended");
 cast=host.Store.State.MobileTumoCasts![id].Casts.Last();
 Check(cast.Status=="resolved"&&cast.RootImpact?.Trace.PhysicalAttack?.Snapshot.SourceInstanceId==10,"real GS3 collision commits new instance damage:"+cast.Reason+":"+host.MobileAdmissionDiagnostics.LastFailure);
 var downstream=wire.Observations.Skip(observations).Where(o=>!o.Upload).Select(o=>o.Packet).ToArray();
 Check(downstream.Any(p=>p.Opcode==176)&&downstream.Any(p=>p.Opcode==188)&&downstream.Any(p=>p.Opcode==197),"real hurt accept stop packets");
 Check(cast.RootImpact!.Trace.Contract==ConfiguredWeaponCombatContract.Sha256,"actual committed trace names capability not legacy fallback");
 Check(host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp==cast.RootImpact.Trace.HpAfter,"actual live creature HP equals new damage receipt");
 var replayPacket=wire.Observations.Skip(observations).Last(o=>o.Upload&&o.Packet.Opcode==187).Packet;
 string replayOwner=JsonSerializer.Serialize(host.Store.State.MobileTumoWeapons![id],BusinessStore.Json),replayLedger=JsonSerializer.Serialize(host.Store.State.MobileTumoCasts![id],BusinessStore.Json),replayRng=JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats![id],BusinessStore.Json),replayItem=JsonSerializer.Serialize(client.EquipmentState!.Items.Single(x=>x.Storage==0));
 long hpBeforeReplay=host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp;int packetsBeforeReplay=wire.Observations.Count;
 wire.ReplayAsync(replayPacket).GetAwaiter().GetResult();long replayDeadline=Environment.TickCount64+15000;
 while(!wire.Observations.Skip(packetsBeforeReplay).Any(o=>!o.Upload&&o.Packet.Opcode==MobileTumoDemoOp.State))
 {host.PollMobileBootstrapOnce();client.Pump();if(Environment.TickCount64>replayDeadline)throw new Exception("replay state reply missing");Thread.Sleep(1);}
 Check(replayOwner==JsonSerializer.Serialize(host.Store.State.MobileTumoWeapons[id],BusinessStore.Json)&&replayLedger==JsonSerializer.Serialize(host.Store.State.MobileTumoCasts[id],BusinessStore.Json)&&replayRng==JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats[id],BusinessStore.Json)&&hpBeforeReplay==host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp,"actual187 replay neither migrates owner nor consumes damage/RNG/receipt");
 Check(client.EquipmentState!.Items.Single(x=>x.Storage==0).TypeId==900005&&replayItem==JsonSerializer.Serialize(client.EquipmentState.Items.Single(x=>x.Storage==0)),"replay cannot overwrite current NEW client item");
 Console.WriteLine("SAFE_COMBAT "+JsonSerializer.Serialize(new{cast.SourceSkillId,cast.ConfiguredAttack!.Source.SourceInstanceId,cast.ConfiguredAttack.SourceSha256,cast.ConfiguredAttack.RowSha256,cast.ConfiguredAttack.DefinitionSha256,cast.ConfiguredAttack.Source.PhysicalPacked,CapabilitySha256=ConfiguredWeaponCombatContract.Sha256,cast.RootImpact.Trace.Damage,cast.RootImpact.Trace.HpAfter,cast.RootImpact.Trace.Outcome}));
 // A second real request is accepted at a frozen clock, then disconnected before native impact.
 Until(()=>client.CanCastBladeRootBasicAttack(Target()),"second cast ready for real disconnect cancellation");
 int beforeCancelCount=host.Store.State.MobileTumoCasts![id].Casts.Count;
 string beforeCancelRng=JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats![id],BusinessStore.Json);
 long beforeCancelHp=host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp;
 Check(client.TryCastBladeRootBasicAttack(Target()),"second actual187 submitted for cancellation");
 long cancelDeadline=Environment.TickCount64+15000;
 while(host.Store.State.MobileTumoCasts![id].Casts.Count==beforeCancelCount)
 {host.PollMobileBootstrapOnce();client.Pump();if(Environment.TickCount64>cancelDeadline)throw new Exception("second acceptance missing");Thread.Sleep(1);}
 Check(host.Store.State.MobileTumoCasts![id].Casts.Last().Status=="pending","real second cast accepted before impact");
 client.Disconnect();SourceOfferChecks.Cleared(client,Check);cancelDeadline=Environment.TickCount64+15000;
 while(host.Store.State.MobileTumoCasts![id].Casts.Last().Status=="pending")
 {host.PollMobileBootstrapOnce();if(Environment.TickCount64>cancelDeadline)throw new Exception("disconnect cancellation missing");Thread.Sleep(1);}
 Check(host.Store.State.MobileTumoCasts![id].Casts.Last().Status=="cancelled"&&host.Store.State.MobileTumoCasts[id].Casts.Last().RootImpact is null&&beforeCancelRng==JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats![id],BusinessStore.Json)&&beforeCancelHp==host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp,"actual disconnect cancels without damage or RNG");
 Check(host.Store.State.MobileTumoWeapons![id].Version==5,"cancellation permanently retains owner5 current transaction marker");
 string coldOwner=JsonSerializer.Serialize(host.Store.State.MobileTumoWeapons[id],BusinessStore.Json),coldLedger=JsonSerializer.Serialize(host.Store.State.MobileTumoCasts[id],BusinessStore.Json),coldRng=JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats[id],BusinessStore.Json);
 host.DisposeAsync().AsTask().GetAwaiter().GetResult();hostDisposed=true;
 byte[] beforeCold=File.ReadAllBytes(Path.Combine(save,"business-world.json"));
 var coldHost=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options,ConfiguredWeaponCombatAdmissionPath:admission),clock);
 try
 {
  Check(beforeCold.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json"))),"actual cold Host opens without rewriting save");coldHost.StartAsync().GetAwaiter().GetResult();
  long coldMs=0;using var coldClient=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableMultiCornerPath:true,enableBladeRootEndurance:true,monotonicMilliseconds:()=>coldMs){EnableConfiguredWeaponCombat=true};
  void ColdUntil(Func<bool> done,string label){long deadline=Environment.TickCount64+25000;while(true){clock.Advance(5);coldMs+=5;coldHost.PollMobileBootstrapOnce();coldClient.Pump();if(done())return;if(coldClient.Phase==MobileBootstrapPhase.Failed||Environment.TickCount64>deadline)throw new Exception(label+":"+coldClient.Phase+":"+coldClient.Failure+":"+coldHost.MobileAdmissionDiagnostics.LastFailure);Thread.Sleep(1);}}
  T ColdCall<T>(ushort op,Versioned value)where T:Versioned{string rid=coldClient.SendControl(op,value);T? result=null;ColdUntil(()=>{while(coldClient.ControlReplies.TryDequeue(out var r))if(r.RequestId==rid)result=(T)r.Value;return result is not null;},"cold control");return result!;}
  Check(coldClient.ConnectAsync("127.0.0.1",coldHost.Port).GetAwaiter().GetResult(),"actual cold client connected");ColdUntil(()=>coldClient.Phase==MobileBootstrapPhase.Connected,"cold connect");
  var coldAuth=ColdCall<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password});Check(coldAuth.Success,"actual cold TCP authentication accepted");
  var coldSelect=ColdCall<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id});
  Check(coldSelect.Success&&coldSelect.ConfiguredEquipment?.Items.Single().Instance==10,"actual cold TCP selection preserves configured ledger member:"+coldSelect.Error);
  ColdUntil(()=>coldClient.Phase==MobileBootstrapPhase.Loading,"cold loading");Check(coldClient.CompleteMapLoad(coldClient.ScopeEpoch),"cold map acknowledgement");ColdUntil(()=>coldClient.Phase==MobileBootstrapPhase.InMap&&coldClient.EquipmentState is not null,"cold inventory wire");
  Check(coldClient.EquipmentState!.Items.Single(x=>x.Storage==0).TypeId==900005&&coldSelect.ConfiguredEquipment!.Items.Single().DefinitionSha256==selected.ConfiguredEquipment!.Items.Single().DefinitionSha256,"actual cold client inventory retains source definition and NEW equipped display");
  Check(coldOwner==JsonSerializer.Serialize(coldHost.Store.State.MobileTumoWeapons![id],BusinessStore.Json)&&coldLedger==JsonSerializer.Serialize(coldHost.Store.State.MobileTumoCasts![id],BusinessStore.Json)&&coldRng==JsonSerializer.Serialize(coldHost.Store.State.MobileBladeRootCombats![id],BusinessStore.Json),"cold login retains owner cast receipts and RNG without replaying attack");
 }
 finally{coldHost.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 Check(original.SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"business-world.json"))),"original synthetic fixture unchanged");
 Console.WriteLine($"FINALPASS ConfiguredCombatTcp {checks}; actual GS3 on new item; no graphical gameplay claim");
}
finally{if(!hostDisposed)host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
internal sealed class RawSession:IDisposable
{
 readonly BusinessServer host;readonly TcpClient tcp=new();readonly CancellationTokenSource timeout=new(TimeSpan.FromSeconds(20));
 internal RawSession(BusinessServer h){host=h;tcp.Connect("127.0.0.1",h.Port);}
 internal Packet Call(ushort op,Versioned value,ushort expected){var stream=tcp.GetStream();FrameCodec.WriteAsync(stream,op,JsonSerializer.SerializeToUtf8Bytes(value,value.GetType(),new JsonSerializerOptions(JsonSerializerDefaults.Web)),timeout.Token).GetAwaiter().GetResult();while(true){var pending=FrameCodec.ReadAsync(stream,timeout.Token);while(!pending.IsCompleted){host.PollMobileBootstrapOnce();Thread.Sleep(1);}var packet=pending.GetAwaiter().GetResult()??throw new IOException("closed");if(packet.Opcode==expected)return packet;}}
 public void Dispose(){tcp.Dispose();timeout.Dispose();}
}
