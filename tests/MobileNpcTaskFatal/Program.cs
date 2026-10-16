using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Client.Networking;
using Jianxia2.BusinessScripts;
using Recovered.GS.Configuration;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
if(args.Length!=4)throw new ArgumentException("source maps fresh-output realm");
string root=Path.GetFullPath(args[0]);
string data=Path.Combine(root,"server-business/ModernLua/data/player-events");
var realm=New_ServerRealmConfiguration.Load(args[3]);
if(!realm.FileLoaded)throw new InvalidOperationException("fixture_requires_actual_realm_configuration");
const uint scriptId=0x4d26ea8f;
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject<T>(Action action,string label)where T:Exception {try{action();throw new Exception("accepted "+label);}catch(T){Check(true,label);}}
var autoexec=new VerifiedAutoexecRootEntries(Path.Combine(data,"autoexec-root"));
var ypPlayer=new VerifiedYpPlayerEntries(Path.Combine(data,"yp-player"));
var login=new VerifiedPlayerLoginEntries(Path.Combine(data,"playerlogin-root"));
var logout=new VerifiedPlayerLogoutEntries(Path.Combine(data,"playerlogout-root"));
var kf=new VerifiedKuafuNvnEntries(Path.Combine(data,"kuafu-nvn"));
var offline=new VerifiedOfflineLiveEntries(Path.Combine(data,"offlinelive"));
var yp=new VerifiedYpServerStartEntries(Path.Combine(data,"yp-server-start"));
var qht=new VerifiedQhtConstructionEntries(Path.Combine(data,"qht"));
var death=new VerifiedPlayerDeathEntries(Path.Combine(data,"death-root"));
var common=new New_FixedConstructionSources(Path.Combine(data,"autoexec-prefix"),data,Path.Combine(data,"autoexec-tail"),Path.Combine(data,"globalfunctions/globalfunctions.lua"));
byte[] Read(string path)
{
 Console.WriteLine("READ "+path);
 if(ypPlayer.Contains(path))return ypPlayer.Read(path);
 if(login.Contains(path))return login.Read(path);
 if(logout.Contains(path))return logout.Read(path);
 if(kf.Contains(path))return kf.Read(path);
 if(offline.Contains(path))return offline.Read(path);
 if(yp.Contains(path))return yp.Read(path);
 if(qht.Contains(path))return qht.Read(path);
 try{return death.Read(path);}catch(NotSupportedException){}
 try{return VerifiedTongFeastDependencyEntries.Read(Path.Combine(data,"tong-feast-leaves"),path);}catch(NotSupportedException){}
 try{return VerifiedLogoutDependencyEntries.Read(Path.Combine(data,"logout-leaves"),path);}catch(NotSupportedException){}
 try{return VerifiedEquipShopEntries.Read(Path.Combine(data,"equip-shop"),path);}catch(NotSupportedException){}
 return common.Read(path);
}
using var globals=new New_FreshTaskGlobalValues();
using var ini=new New_VnChangeIniCache(Path.Combine(data,"ini"));
if(ini.Load(New_VnChangeIniCache.OnlineOriginalPath)!=1||ini.Load(New_VnChangeIniCache.OnlineOriginalPath)!=1||ini.InspectReferenceCount(New_VnChangeIniCache.OnlineOriginalPath)!=2)throw new Exception("online_ini_load_refcount");
if(ini.Unload(New_VnChangeIniCache.OnlineOriginalPath)!=1||ini.Unload(New_VnChangeIniCache.OnlineOriginalPath)!=1||ini.InspectReferenceCount(New_VnChangeIniCache.OnlineOriginalPath)!=0)throw new Exception("online_ini_unload_refcount");
Console.WriteLine("PASS exact online INI shared cache load/unload references");
using var tabs=new New_GTaskTabFileCache(Path.Combine(data,"gtask"),Path.Combine(data,"killer"));
using var context=new New_InitializationWithoutPlayerContext();
using var startupLibraries=new New_OriginalStartupFunctionLibraries();
var eventConfiguration=New_FixedEventConfiguration.LoadFixed(Path.Combine(data,"event-manager","online_activites.txt"));
New_FixedLuaModuleLoader Create()
{
 var vm=New_FixedLuaModuleLoader.CreateFixedByteCatalog(path=>{
  if(autoexec.Contains(path))return autoexec.Read(path);
  if(path.Any(b=>b>127||b==0))throw new NotSupportedException("external_root_non_ascii_unlisted");
  return Read(System.Text.Encoding.ASCII.GetString(path));
 },globals);
 try {
 vm.EnableVerifiedIni(ini);vm.EnableVerifiedTabFile(tabs);vm.EnableInitializationWithoutPlayer(context);vm.EnableVerifiedMkTime();vm.EnableVerifiedItemPacking();
 vm.EnableRealmConfiguration(realm);vm.EnableEventConfiguration(eventConfiguration);vm.EnableOriginalStartupFunctionLibraries(startupLibraries);
 return vm;
 }catch{vm.Dispose();throw;}
}

// Original eight target contracts in declaration order; prepared before adoption
// by the same already-loaded Isolate scope below.
(string Path,string[] Functions)[] contracts=
[
 (VerifiedAutoexecRootEntries.ModulePath,["handle_event"]),
 (VerifiedPlayerLoginEntries.ModulePath,["handle_event"]),
 (VerifiedPlayerLogoutEntries.ModulePath,["handle_event"]),
 (VerifiedOfflineLiveEntries.ModulePath,["handle_event"]),
 (VerifiedPlayerDeathEntries.ModulePath,["handle_event"]),
 (VerifiedYpServerStartEntries.ModulePath,["on_server_start"]),
 (VerifiedYpPlayerEntries.ModulePath,["on_player_login","on_player_logout"]),
 (VerifiedEquipShopEntries.ModulePath,["on_weekly_clear"])
];

string temporary=Path.GetFullPath(args[2]);Directory.CreateDirectory(temporary);
var clock=new TestClock();
New_IsolateExternalVmTargets Prepare(int count=8)
{
 var owner=new New_IsolateExternalVmTargets(Create);
 try{foreach(var contract in contracts.Take(count))owner.Prepare(contract.Path);return owner;}
 catch{owner.Dispose();throw;}
}


string save=Path.Combine(temporary,"host");
if(Directory.Exists(save))throw new IOException("fresh save required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
BusinessServer OpenHost()=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,AdventureNavigationPath:navigation,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true,EnableTaskValueNotifications:true,EnableNpcDialogueTest:true)),clock);
var host=OpenHost();
long clientMs=0;var clients=new List<MobileBootstrapClient>();
MobileBootstrapClient NewClient(bool enabled=true){var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>clientMs,enableTaskValueNotifications:enabled,enableNpcDialogue:true);clients.Add(c);return c;}
void Until(Func<bool> done,string label){long limit=Environment.TickCount64+8000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();if(done())return;if(Environment.TickCount64>limit)throw new TimeoutException(label+" "+string.Join(";",clients.Select(x=>x.Phase+":"+x.Failure))+" host="+host.MobileAdmissionDiagnostics+" metric="+host.MobileLastMetricHeartbeatResult);Thread.Yield();}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Fence(MobileBootstrapClient c){Until(()=>!c.NativeClock.Pending,"drain clock");long count=c.NativeClock.PongCount;clientMs+=1001;Until(()=>c.NativeClock.PongCount>count,"native3/4 FIFO fence");}

string username="talk"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
var npcGuid=ObjGuid.Create(24860,10);
string missionDirectory=Path.Combine(root,"server-business/ModernLua/data/npc-mission");
string npcScriptDirectory=Path.Combine(data,"npc-lifengshou");
void InitializeSubsystem()
{
 var printed=new List<byte[]>();
 var receipt=host.InitializeMobileNpcTalkSubsystemSwitch(npcScriptDirectory,globals,bytes=>printed.Add((byte[])bytes.Clone()));
 Check(receipt.Word==0xfff878ffu&&receipt.SetterCalls==29,"original subsystem init29 exact F00 word");
 Check(printed.Count>0&&printed.All(x=>x.Length>0),"original subsystem print bytes captured");
 Console.WriteLine("SUBSYSTEM_PRINT "+string.Join("|",printed.Select(Convert.ToHexString)));
}
void CheckTalkTargetAfterHeartbeat(uint character)
{
 var lease=host.CaptureMobilePlayerSender(character);
 var avatar=(Recovered_NpcFreshConstruction)lease.Registry.InspectPlayerBacking(lease.Runtime).NpcLifetime;
 Check((avatar.ReadKnownDword(0x1448)&0x20000u)!=0,"actual heartbeat retains original talk flag20000");
 Check(avatar.ReadKnownDword(0xf00)>0&&avatar.ReadKnownDword(0xefc)==24860u,"actual heartbeat retains target pool index and UID");
 var name=lease.Registry.ReadBoundedPlayerTalkTargetName(lease.Runtime);
 Check(name is not null&&name.AsSpan().SequenceEqual(Convert.FromHexString("C0EEB7E1CAD5")),"retained F00 resolves same real pool creation and original name");
}
void OpenAndExitOriginalMenu(MobileBootstrapClient client,uint character)
{
 Check(client.TryRequestNpcMain(out ulong opened),"actual facade241 original main request");
 Until(()=>client.NpcDialogue.CompletedSequence==opened&&!client.NpcDialogue.Pending,"original Say menu and41");
 var view=client.NpcDialogue;
 Check(view.Error==0&&view.EndOfResponse&&view.Options.Count==4,"actual original Say four-option success response");
 string[] labels=["学习桑耕技能","我要了解采集的相关信息","了解生活技能","离开"];
 Check(view.Options.Select(x=>x.Text).SequenceEqual(labels),"raw original option labels and order preserved");
 Check(view.Name=="李丰收"&&view.Text is not null&&view.Text.Contains("600/600",StringComparison.Ordinal),"real original formatted menu title and actual target name");
 var lease=host.CaptureMobilePlayerSender(character);ulong menu=checked(lease.PlayerAddress+0x875a8);
 uint Read(int offset)=>lease.Registry.ReadPlayer32(lease.Runtime,checked(menu+(uint)offset));
 Check(Read(4)==4&&Read(0x9620)==1,"same Player current count and source increment-first cursor");
 Check(Read(0x2588)==0&&Read(0x4b10)==scriptId&&Read(0x4b14)==4,"first actual script snapshot stored in saved slot1");
 byte[] callback=new byte[12];for(int i=0;i<callback.Length;i++)callback[i]=lease.Registry.ReadPlayer8(lease.Runtime,checked(menu+0x4b10+8+3*192+(uint)i));
 Check(callback.AsSpan().SequenceEqual("exit_dialog\0"u8),"original issued exit callback bytes in actual Player storage");
 Check(client.TryReplyNpc(3,out ulong selected),"actual facade240 original exit choice");
 Until(()=>client.NpcDialogue.CompletedSequence==selected&&!client.NpcDialogue.Pending,"real exit_dialog callback and41");
 Check(client.NpcDialogue.Error==0&&client.NpcDialogue.EndOfResponse&&client.NpcDialogue.Options.Count==0,"original exit callback completed with cleared mobile display");
 Check(Read(0x4b10)==0&&Read(4)==4,"source saved scriptID consumed while current menu count remains");
 Check(!client.TryReplyNpc(3,out _),"completed menu has no active mobile choice to replay");
}
void Ready(MobileBootstrapClient client)
{
 Until(()=>client.Phase==MobileBootstrapPhase.Loading,"actual44");
 Check(client.CompleteMapLoad(client.ScopeEpoch),"actual45");
 Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath!=null,"actual42/56");
 client.RepeatedPath!.SetNavigation(NavigationMesh.Load(navigation));Fence(client);
 Until(()=>client.OrdinaryScope?.Registry.FindController(npcGuid)!=null,"actual named target82");
}
void Walk(MobileBootstrapClient client,Vector3f destination)
{
 var path=client.RepeatedPath!;
 var current=path.Motion.Position;
 var nav=NavigationMesh.Load(navigation);
 var target=nav.Closest(new(destination.X,0,destination.Z));
 Check(Math.Sqrt(Math.Pow(target.X-destination.X,2)+Math.Pow(target.Z-destination.Z,2))<=2,"actual reachable navigation point within NPC interaction radius");
 var route=nav.FindPath(new(current.X,0,current.Z),target)??throw new Exception("actual NPC approach navigation route missing");
 Console.WriteLine($"APPROACH from={current} target={destination} projected={target} points={route.Count} canClick={path.CanClick} phase={client.Phase}");
 foreach(var point in route)
 {
  current=path.Motion.Position;
  if(Math.Abs(current.X-point.X)<.001&&Math.Abs(current.Z-point.Z)<.001)continue;
  Check(client.RequestRepeatedPath(new(point.X,0,point.Z)),"actual47 navigable approach segment");
  Until(()=>
  {
   client.AdvanceRepeated(.056);
   return !path.Motion.Moving&&client.MovementWritesCompleted;
  },"actual client path and49 tail");
  Fence(client);
 }
 Fence(client);
}
(IsolatePreExportScope Scope,IsolatePhase3Host Host,New_IsolateExternalVmTargets Targets) CreateScope(string suffix,bool advanceDay=true)
{
 Console.WriteLine("STAGE "+suffix+" before Prepare8");
 var targets=Prepare();
 Console.WriteLine("STAGE "+suffix+" after Prepare8");
 var phase=new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),Path.Combine(temporary,"isolate-"+suffix),_=>{},(_,_,_)=>{},()=>clock.GetUtcNow().ToUnixTimeSeconds(),TimeZoneInfo.Utc);
 try{Console.WriteLine("STAGE "+suffix+" before CreateOriginalInitialization");
 var scope=IsolatePreExportScope.CreateOriginalInitialization(data,()=>clock.GetUtcNow().ToUnixTimeSeconds(),phase,targets,_=>{});
  Console.WriteLine("STAGE "+suffix+" after CreateOriginalInitialization");
  try{if(advanceDay)
  {
   var calendar=scope.CreateOriginalCalendar(data,TimeZoneInfo.Utc,_=>1,_=>{});
   var midnight=new DateTimeOffset(clock.GetUtcNow().UtcDateTime.Date.AddDays(1),TimeSpan.Zero);
   clock.SetUtc(midnight.AddSeconds(-1));calendar.AdvanceOriginal(clock.GetUtcNow().ToUnixTimeSeconds());
   clock.SetUtc(midnight);calendar.AdvanceOriginal(clock.GetUtcNow().ToUnixTimeSeconds());
   Console.WriteLine("STAGE "+suffix+" after actual same-scope midnight");
  }}catch{scope.Dispose();throw;}

  try{Console.WriteLine("STAGE "+suffix+" before PrepareOriginalNpcTalk");scope.PrepareOriginalNpcTalk(data);Console.WriteLine("STAGE "+suffix+" after PrepareOriginalNpcTalk");return(scope,phase,targets);}catch{scope.Dispose();throw;}
 }
 catch{phase.Dispose();targets.Dispose();throw;}
}
// The exact positive-context ingress is implemented by the paired owner batch.
// This fixture invokes it with the actual selected character and live target;
// it never constructs a borrow token or mutates Player fields via reflection.
try
{
 host.StartAsync().GetAwaiter().GetResult();InitializeSubsystem();
 Console.WriteLine("STAGE before NPC script identity Load");
 using var script=VerifiedNpcScriptIdentity.Load(npcScriptDirectory,globals);
 Console.WriteLine("STAGE after NPC script identity Load");
 Check(script.ScriptId==0x4d26ea8f,"actual loaded fixed script identity");
 byte[] pathCopy=script.PathBytes.ToArray();pathCopy[0]=0;
 Check(script.PathBytes.Span[0]==92,"script path is owned immutable bytes");
 var fresh=NewClient();Check(fresh.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"fresh-initialization TCP");
 Check(Call<AuthResult>(fresh,Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,"fresh-initialization account");
 var freshRole=Call<AdventureCreateResult>(fresh,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="原初始甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(freshRole.Accepted&&freshRole.Saved,"fresh-initialization actual role");
 Check(Call<ActionResult>(fresh,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=freshRole.CharacterId}).Success,"fresh-initialization selection");Ready(fresh);
 var freshScope=CreateScope("fresh",advanceDay:false);
 using(freshScope.Targets)using(freshScope.Host)using(freshScope.Scope)
 {
  host.BindMobileTaskNotificationEventScope(freshScope.Scope);
  host.InstallMobileOriginalNpcDialogue(freshScope.Scope,script,missionDirectory);
  Walk(fresh,fresh.OrdinaryScope!.Registry.FindController(npcGuid)!.Snapshot().Body.Locatable.Position);
  var lease=host.CaptureMobilePlayerSender(freshRole.CharacterId);
  uint prior=lease.Registry.ReadPlayer32(lease.Runtime,checked(lease.PlayerAddress+0x875a8));
  OpenAndExitOriginalMenu(fresh,freshRole.CharacterId);
  Check(lease.Registry.ReadPlayer32(lease.Runtime,checked(lease.PlayerAddress+0x875a8))==prior,"fresh initial today0 path restores outer script ID");
  Fence(fresh);CheckTalkTargetAfterHeartbeat(freshRole.CharacterId);Check(!fresh.TryGetReceivedTaskValue(3123,out _),"fresh original today0 skips date branch without task notification");
  Check(freshScope.Scope.InspectOriginalInitialization().Finished,"fresh successful real callback preserves scope");
 }
 fresh.Dispose();clients.Remove(fresh);host.DisposeAsync().AsTask().GetAwaiter().GetResult();
 save=Path.Combine(temporary,"host-history");
 MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
 host=OpenHost();host.StartAsync().GetAwaiter().GetResult();InitializeSubsystem();
 var first=NewClient();Check(first.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"first TCP");
 var auth=Call<AuthResult>(first,Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.TaskValueNotificationsAccepted,"real negotiated task sink");
 var created=Call<AdventureCreateResult>(first,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="原对话甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"actual persistent character");uint role=created.CharacterId;
 Check(Call<ActionResult>(first,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=role}).Success,"first selection");Ready(first);
 var unknown=CreateScope("unknown");
 using(unknown.Targets)using(unknown.Host)using(unknown.Scope)
 {
  host.BindMobileTaskNotificationEventScope(unknown.Scope);
  host.InstallMobileOriginalNpcDialogue(unknown.Scope,script,missionDirectory);
  var target=first.OrdinaryScope!.Registry.FindController(npcGuid)!;
  Walk(first,target.Snapshot().Body.Locatable.Position);
  var firstLease=host.CaptureMobilePlayerSender(role);
  uint previousScript=firstLease.Registry.ReadPlayer32(firstLease.Runtime,checked(firstLease.PlayerAddress+0x875a8));
  Check(first.TryRequestNpcMain(out ulong refused),"actual241 unknown-history request");
  Until(()=>first.NpcDialogue.CompletedSequence==refused&&!first.NpcDialogue.Pending,"actual unknown-history error41");
  Check(first.NpcDialogue.Error==1&&first.NpcDialogue.Text is not null&&first.NpcDialogue.Text.Contains("mobile_last_login_history_unknown",StringComparison.Ordinal),"reached original history error returned without fabricated menu");
  Check(firstLease.Registry.ReadPlayer32(firstLease.Runtime,checked(firstLease.PlayerAddress+0x875a8))==previousScript,"ordinary nested failure restored actual P current script ID");
  Reject<ObjectDisposedException>(()=>unknown.Scope.InspectOriginalInitialization(),"mandatory reached history failure retires whole scope after unwind");
 }
 first.Dispose();clients.Remove(first);host.DisposeAsync().AsTask().GetAwaiter().GetResult();
 clock.SetUtc(new DateTimeOffset(clock.GetUtcNow().UtcDateTime.Date.AddHours(23).AddMinutes(58),TimeSpan.Zero));
 host=OpenHost();host.StartAsync().GetAwaiter().GetResult();InitializeSubsystem();
 var second=NewClient();Check(second.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"second TCP");
 Check(Call<AuthResult>(second,Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"new actual ticket establishes prior history");
 Check(Call<ActionResult>(second,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=role}).Success,"second real selection");Ready(second);
 var observer=NewClient();Check(observer.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"observer TCP");
 Check(Call<AuthResult>(observer,Op.AuthRegister,new AuthRequest{Username="view"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")}).Success,"observer actual account");
 var observerRole=Call<AdventureCreateResult>(observer,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="原对话乙",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(observerRole.Accepted&&observerRole.Saved,"observer actual persistent role");
 Check(Call<ActionResult>(observer,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=observerRole.CharacterId}).Success,"observer selection");Ready(observer);
 var current=host.CaptureMobilePlayerSender(role);
 Check(host.ReadMobileLastLoginTime(current)>0,"actual persisted prior admission read");
 var known=CreateScope("known");
 using(known.Targets)using(known.Host)using(known.Scope)
 {
  host.BindMobileTaskNotificationEventScope(known.Scope);
  host.InstallMobileOriginalNpcDialogue(known.Scope,script,missionDirectory);
  var target=second.OrdinaryScope!.Registry.FindController(npcGuid)!;
  Walk(second,target.Snapshot().Body.Locatable.Position);
  Check(!second.TryGetReceivedTaskValue(3123,out _),"new connection task cache begins unknown");
  Check(!observer.TryGetReceivedTaskValue(3123,out _),"observer task cache begins unknown");
  uint previousScript=current.Registry.ReadPlayer32(current.Runtime,checked(current.PlayerAddress+0x875a8));
  var peerHandles=clients.Select(c=>host.CaptureMobilePlayerSender(c==second?role:observerRole.CharacterId)).ToArray();
  var oldMotion=observer.RepeatedPath!;
  var start=oldMotion.Motion.Position;var nav=NavigationMesh.Load(navigation);
  var destination=nav.Closest(new(start.X+3,0,start.Z));
  Check(observer.RequestRepeatedPath(new(destination.X,0,destination.Z)),"observer real47 pending prediction before source fault");
  var oldOperation=oldMotion.ActiveOperation??throw new Exception("actual prediction operation missing");
  Check(oldMotion.Motion.Moving,"observer actual prediction active");
  Fence(observer);
  string snapshot=Path.Combine(save,"business-world.json"),backup=snapshot+".preserved";
  byte[] before=[];int replaced=0;string stack="";
  var oldValues=clients.Select(c=>c.ObservedOpcodes.Count(op=>op==2800||op==228||op==229||op==230)).ToArray();
  host.BeforeHandle=packet=>
  {
   if(packet.Opcode!=241)return;
   host.BeforeHandle=null;
   host.Store.BeforeReplace=()=>
   {
    host.Store.BeforeReplace=null;replaced++;stack=Environment.StackTrace;
    before=File.ReadAllBytes(snapshot);File.Move(snapshot,backup);Directory.CreateDirectory(snapshot);
   };
  };
  Check(second.TryRequestNpcMain(out ulong failedSequence),"actual241 enters original date bit-task write");
  Until(()=>host.UnpublishedRecoveryRequired,"real file replacement failure latches all-peer recovery");
  Check(replaced==1&&stack.Contains("CommitMobileTaskValue",StringComparison.Ordinal)&&stack.Contains("MobileBitTaskMemory.Write32",StringComparison.Ordinal),"fault reached real task3123 commit rather than a movement save");
  Check(host.Store.WholeTransitionUnpublished&&Directory.Exists(snapshot)&&File.ReadAllBytes(backup).AsSpan().SequenceEqual(before),"uncertain replacement latch preserves exact previous save");
  // No new move/stop/keepalive is requested after the failure. EOF must suffice.
  Until(()=>clients.All(c=>c.Phase==MobileBootstrapPhase.Disconnected),"both actual facades see EOF without extra requests");
  Until(()=>host.MobilePlayerLinkCount==0,"both actual connection leases retired");
  Check(peerHandles.All(h=>!h.Registry.IsLive(h.Runtime)),"all Player map handles revoked");
  Check(oldMotion.IsRetired&&oldMotion.ActiveOperation is null&&!oldMotion.Motion.Moving,"observer prediction retired by EOF");
  var retiredMotion=oldMotion.Motion;oldMotion.Advance(oldOperation,.125);
  Check(oldMotion.Motion==retiredMotion&&!oldMotion.TryComplete(oldOperation)&&oldMotion.DrainActions().Count==0,"retired prediction cannot emit or advance");
  Check(clients.Select((c,i)=>c.ObservedOpcodes.Count(op=>op==2800||op==228||op==229||op==230)==oldValues[i]).All(x=>x),"failed source task emits no notification or menu");
  Check(second.NpcDialogue.CompletedSequence!=failedSequence||second.NpcDialogue.Error!=0,"failed source operation never returns successful completion");
  Reject<ObjectDisposedException>(()=>known.Scope.InspectOriginalInitialization(),"native unwound and mandatory scope retired");
  Directory.Delete(snapshot);File.Move(backup,snapshot);
  host.BeforeHandle=null;host.Store.BeforeReplace=null;
  try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();throw new Exception("faulted shutdown accepted");}
  catch(AggregateException error)when(error.Message.StartsWith("business_shutdown_failures",StringComparison.Ordinal))
  {
   var failures=error.Flatten().InnerExceptions;
   Check(failures.Count==3&&failures.Count(e=>e is IOException&&e.StackTrace?.Contains("CommitMobileTaskValue",StringComparison.Ordinal)==true)==1&&
    failures.Count(e=>e is InvalidOperationException&&e.Message=="mobile_player_sender_stale_registration"&&e.StackTrace?.Contains("RestoreAfterOrdinaryReturn",StringComparison.Ordinal)==true)==1&&
    failures.Count(e=>e is InvalidOperationException&&e.Message=="ordinary_unpublished_snapshot_shutdown")==1,
    "shutdown preserves exact original IO, post-unwind restore refusal and sticky recovery diagnostics");
  }
  Check(File.ReadAllBytes(snapshot).AsSpan().SequenceEqual(before),"shutdown preserves restored prior durable bytes");
  foreach(var c in clients)c.Dispose();clients.Clear();
  host=OpenHost();host.StartAsync().GetAwaiter().GetResult();
  Check(!host.UnpublishedRecoveryRequired,"new cold Host loads old durable state without carrying latch");
  Check(host.Store.State.AdventurePlayers[role].Tasks.GetValueOrDefault(3123)==0,"cold reload retains pre-failure task value");
  var reload=NewClient();Check(reload.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"cold-reload actual TCP");
  Check(Call<AuthResult>(reload,Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"cold-reload actual login");
  Check(Call<ActionResult>(reload,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=role}).Success,"cold-reload actual selection");Ready(reload);
  var restored=host.CaptureMobilePlayerSender(role);
  int? restoredTask=null;
  host.BeforeHandle=packet=>
  {
   if(packet.Opcode!=3)return;
   host.BeforeHandle=null;
   restoredTask=restored.Registry.InspectPlayerCurrentTaskValue(restored.Runtime,3123);
  };
  Fence(reload);
  Check(restoredTask==0,"cold-selected actual task owner reads durable preimage under real Host gate");

 }
 Console.WriteLine($"FINALPASS {checks} actual NPC task replacement failure recovery checks");
}
finally
{
 host.BeforeHandle=null;host.Store.BeforeReplace=null;
 foreach(var client in clients)client.Dispose();
 try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 catch(InvalidOperationException error)when(host.UnpublishedRecoveryRequired&&error.Message=="ordinary_unpublished_snapshot_shutdown"){}
}
