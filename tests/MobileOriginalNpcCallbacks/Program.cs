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
string[] baseCli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,
 "--mobile-bootstrap-projection",Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),
 "--business-data",save,"--maps",args[1],"--data-dir",Path.Combine(root,"server-business/ModernLua/data/npc-learning"),
 "--adventure-navigation",navigation,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true",
 "--mobile-npc-dialogue-test","true","--mobile-task-value-notifications","true"];
Check(MobileBootstrapLaunch.Parse(baseCli)?.EnableOriginalNpcDialogue==false,"original NPC launch defaults disabled");
string[] enabledCli=[..baseCli,"--mobile-original-npc-dialogue","true","--mobile-original-npc-realm",args[3]];
var startupOptions=MobileBootstrapLaunch.Parse(enabledCli)!;
Check(startupOptions.EnableOriginalNpcDialogue&&startupOptions.OriginalNpcRealmPath==Path.GetFullPath(args[3]),"actual CLI parses explicit original owner and exact realm");
Reject<ArgumentException>(()=>MobileBootstrapLaunch.Parse([..baseCli,"--mobile-original-npc-dialogue","true"]),"enabled original launch rejects missing realm dependency");
BusinessServer OpenHost(bool original=false)=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,AdventureNavigationPath:navigation,
 MobileBootstrap:original?startupOptions:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true,EnableTaskValueNotifications:true,EnableNpcDialogueTest:true)),clock);
var host=OpenHost(original:true);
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
void ExerciseOriginalReadOnlyChoices(MobileBootstrapClient client,uint character)
{
 var lease=host.CaptureMobilePlayerSender(character);
 ulong menu=checked(lease.PlayerAddress+0x875a8);
 uint Read(int offset)=>lease.Registry.ReadPlayer32(lease.Runtime,checked(menu+(uint)offset));
 void Open()
 {
  Check(client.TryRequestNpcMain(out ulong sequence),"actual241 reopens original main after zero-choice text");
  Until(()=>client.NpcDialogue.CompletedSequence==sequence&&!client.NpcDialogue.Pending,"reopened original main and41");
  Check(client.NpcDialogue.Error==0&&client.NpcDialogue.Options.Count==4,"same unlearned owner still offers four actual options");
 }
 void Select(int index,string text)
 {
  uint cursorBefore=Read(0x9620);
  byte[] callbacksBefore=new byte[4*192];
  for(int i=0;i<callbacksBefore.Length;i++)callbacksBefore[i]=lease.Registry.ReadPlayer8(lease.Runtime,checked(menu+8+(uint)i));
  Check(client.TryReplyNpc(index,out ulong sequence),"actual240 source named callback "+index);
  Until(()=>client.NpcDialogue.CompletedSequence==sequence&&!client.NpcDialogue.Pending,"source text callback and41");
  Check(client.NpcDialogue.Error==0&&client.NpcDialogue.EndOfResponse&&client.NpcDialogue.Options.Count==0,"original callback sends text without fabricated return choice");
  Check(client.NpcDialogue.Text is not null&&client.NpcDialogue.Text.Contains(text,StringComparison.Ordinal),"original source callback text preserved");
  Check(Read(4)==0,"source zero-choice callback writes current count zero");
  Check(Read(0x9620)==cursorBefore,"zero-choice Say or empty-callback Talk does not snapshot saved ring");
  byte[] callbacksAfter=new byte[callbacksBefore.Length];
  for(int i=0;i<callbacksAfter.Length;i++)callbacksAfter[i]=lease.Registry.ReadPlayer8(lease.Runtime,checked(menu+8+(uint)i));
  Check(callbacksAfter.AsSpan().SequenceEqual(callbacksBefore),"zero-choice source path preserves current callback bytes");
  Check(!client.TryReplyNpc(0,out _),"zero-choice display cannot replay old source option");
 }
 Open();Select(1,"世道艰辛");
 Open();Select(2,"学习对应的采集和制造技能");
 Open();Select(0,"请大侠20级之后再来吧！");
 Check((lease.Registry.ReadPlayer32(lease.Runtime,checked(lease.PlayerAddress+0x8720c))&0x80u)==0,"original empty-callback Talk clears Player flag80");
 Open();
 Check(client.TryReplyNpc(3,out ulong closed),"actual original exit after informational callbacks");
 Until(()=>client.NpcDialogue.CompletedSequence==closed&&!client.NpcDialogue.Pending,"final real exit and41");
 Check(client.NpcDialogue.Error==0&&client.NpcDialogue.Options.Count==0,"read-only callbacks preserve reusable real owner");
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
 host.StartAsync().GetAwaiter().GetResult();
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
 // Actual constructor startup owns and installs this first scope.
 {
  Walk(fresh,fresh.OrdinaryScope!.Registry.FindController(npcGuid)!.Snapshot().Body.Locatable.Position);
  var lease=host.CaptureMobilePlayerSender(freshRole.CharacterId);
  uint prior=lease.Registry.ReadPlayer32(lease.Runtime,checked(lease.PlayerAddress+0x875a8));
  OpenAndExitOriginalMenu(fresh,freshRole.CharacterId);
  ExerciseOriginalReadOnlyChoices(fresh,freshRole.CharacterId);
  Check(lease.Registry.ReadPlayer32(lease.Runtime,checked(lease.PlayerAddress+0x875a8))==prior,"fresh initial today0 path restores outer script ID");
  Fence(fresh);CheckTalkTargetAfterHeartbeat(freshRole.CharacterId);Check(!fresh.TryGetReceivedTaskValue(3123,out _),"fresh original today0 skips date branch without task notification");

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
  OpenAndExitOriginalMenu(second,role);
  Check(current.Registry.ReadPlayer32(current.Runtime,checked(current.PlayerAddress+0x875a8))==previousScript,"outer ordinary return restores original P script ID after permanent inner selection");
  var avatar=(Recovered_NpcFreshConstruction)current.Registry.InspectPlayerBacking(current.Runtime).NpcLifetime;
  var nameFacts=avatar.CopyCurrentRange(0x1058,80);
  Check(nameFacts.All(x=>x.IsKnown&&x.Value.HasValue),"actual paired-avatar script path storage known after SetPlayerScript");
  byte[] actualPath=nameFacts.Select(x=>x.Value!.Value).ToArray();
  Check(actualPath.AsSpan(0,script.PathBytes.Length).SequenceEqual(script.PathBytes.Span)&&actualPath.Skip(script.PathBytes.Length).All(x=>x==0),"source permanent strncpy80 path and zero padding retained");
  var hashFacts=avatar.CopyCurrentRange(0x10f8,4);
  Check(hashFacts.All(x=>x.IsKnown&&x.Value.HasValue)&&System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(hashFacts.Select(x=>x.Value!.Value).ToArray())==script.ScriptId,"source permanent NPC script hash retained after later failure");
  Until(()=>second.TryGetReceivedTaskValue(3123,out int value)&&value==2,"original date prefix bt_SetBitTask persisted and notified before mission/main");
  Fence(observer);CheckTalkTargetAfterHeartbeat(role);
  Check(!observer.TryGetReceivedTaskValue(3123,out _),"task send retains original calling Player recipient");
  Check(known.Scope.InspectOriginalInitialization().Finished,"known successful real callback preserves scope");
  var persisted=System.Text.Json.JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(save,"business-world.json")),BusinessStore.Json)!;
  BusinessStore.Validate(persisted);
  Check(persisted.AdventurePlayers[role].Tasks[3123]==2,"committed original task prefix remains after later mandatory failure");
  Check(second.NpcDialogue.Options.Count==0&&!observer.NpcDialogue.Active,"real exit clears caller menu without publishing to observer");
 }
 Console.WriteLine($"FINALPASS {checks} actual original NPC named informational callbacks checks");
}
finally{foreach(var client in clients)client.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
