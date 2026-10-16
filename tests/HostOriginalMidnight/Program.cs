using Jianxia2.BusinessScripts;
using Recovered.GS.Configuration;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
if(args.Length!=6)throw new ArgumentException("source maps fresh-output realm announcements task-table");
string root=Path.GetFullPath(args[0]);
string data=Path.Combine(root,"server-business/ModernLua/data/player-events");
var realm=New_ServerRealmConfiguration.Load(args[3]);
if(!realm.FileLoaded)throw new InvalidOperationException("fixture_requires_actual_realm_configuration");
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
if(Directory.Exists(save))throw new IOException("fresh host save directory required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
await using var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,AdventureNavigationPath:navigation,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true)),clock);
long clientMs=0;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>clientMs);
void Poll(){clock.Advance(56);clientMs+=56;host.PollMobileBootstrapOnce();client.Pump();}
void Until(Func<bool> done,string label){long limit=Environment.TickCount64+8000;while(true){Poll();if(done())return;if(Environment.TickCount64>limit)throw new TimeoutException(label);Thread.Yield();}}
T Call<T>(ushort op,Versioned request)where T:Versioned
{string id=client.SendControl(op,request);T? result=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)result=(T)r.Value;return result is not null;},"control"+op);return result!;}
host.StartAsync().GetAwaiter().GetResult();
Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"real TCP connection");
Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="m"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")}).Success,"real authenticated player");
var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="日切甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
Check(created.Accepted&&created.Saved,"real durable character");
Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"real selection");
Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"45");
Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null,"ready owner");
Check(client.SystemAnnouncements.Count==0&&host.InspectOriginalMidnightTestWindow() is null,"default host has no automatic scheduled announcement owner");
clock.SetUtc(new DateTimeOffset(2026,10,15,23,59,0,TimeSpan.Zero));
using var targets=Prepare();
var phaseHost=new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),Path.Combine(temporary,"isolate"),_=>{},(_,_,_)=>{},()=>clock.GetUtcNow().ToUnixTimeSeconds(),TimeZoneInfo.Utc);
using var scope=IsolatePreExportScope.CreateOriginalInitialization(data,()=>clock.GetUtcNow().ToUnixTimeSeconds(),phaseHost,targets,_=>{});
var before=scope.InspectOriginalInitialization();var refs=targets.Inspect();
host.InstallOriginalMidnightTestWindow(scope,data,args[4],args[5],TimeZoneInfo.Utc,_=>1,_=>{});
MobileOriginalMidnightProgress Progress()=>host.InspectOriginalMidnightTestWindow()??throw new Exception("missing installed owner");
long CoreFrame()
{
 // Read-only inspection of the actual accepted Core; never writes its frame.
 var core=typeof(BusinessServer).GetField("_mobileCore",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(host)!;
 return Convert.ToInt64(core.GetType().GetProperty("Frame")!.GetValue(core));
}
void CheckOrder(MobileOriginalMidnightProgress value)
{
 Check(value.LastOrdering.SequenceEqual(new[]{"task-enter","task-return","calendar-enter","calendar-return"}),"actual task call returns before actual calendar entry");
 Check(value.SampleCount==value.TaskInvocations&&value.SampleCount==value.CalendarInvocations,"every real sample drives both actual owners exactly once");
 Check((value.Frame&15)==0&&value.LastFull==host.MobileGlobalTime24FullSample&&host.ReadMobileGlobalTime24()==unchecked((uint)value.LastFull!.Value),"accepted modulo16 full sample and raw24 share one observation");
}
Until(()=>client.SystemAnnouncements.Count==1,"actual original23:59 announcement through Host sample chain");
Check(client.SystemAnnouncements[0].Contains("世界BOSS即将刷新",StringComparison.Ordinal),"original script text delivered over actual75");
var first=Progress();CheckOrder(first);
long observed=CoreFrame();var stable=Progress();bool sawNonQualifying=false;
for(int i=0;i<48&&Progress().SampleCount==stable.SampleCount;i++)
{
 Poll();long frame=CoreFrame();
 if(frame!=observed&&(frame&15)!=0){Check(Progress().SampleCount==stable.SampleCount,"accepted non16 frame does not invoke task/calendar chain");sawNonQualifying=true;}
 observed=frame;
}
var repeated=Progress();
Check(sawNonQualifying&&repeated.SampleCount==stable.SampleCount+1&&repeated.Frame==stable.Frame+16,"next qualifying actual Core frame advances one chain");
Check(repeated.LastFull==stable.LastFull,"same Unix second still drives subsequent actual sample chain");
Check(client.SystemAnnouncements.Count==1,"persistent scheduler does not replay same-minute announcement");CheckOrder(repeated);
long lastSecond=new DateTimeOffset(2026,10,15,23,59,59,TimeSpan.Zero).ToUnixTimeSeconds();
clock.SetUtc(DateTimeOffset.FromUnixTimeSeconds(lastSecond));
Until(()=>Progress().LastFull==lastSecond,"actual last-second source sample");CheckOrder(Progress());
clock.SetUtc(DateTimeOffset.FromUnixTimeSeconds(lastSecond+1));
Until(()=>Progress().LastFull==lastSecond+1,"actual midnight source sample");CheckOrder(Progress());
var day=scope.InspectOriginalDayLifecycle();var after=scope.InspectOriginalInitialization();
Check(after.TodayDate==20261016&&day.EventTodayDate==20261016&&after.Finished,"Host actual calendar reaches original source and EventImpl new date");
Check(day.RetainedLoads==4&&day.DailyCalls==4&&day.OptionalLookups==4,"Host reaches four actual retained daily callbacks");
Check(after.LoadDates.SequenceEqual(before.LoadDates)&&after.Modules.Select(x=>x.Vm).SequenceEqual(before.Modules.Select(x=>x.Vm)),"Host midnight preserves actual old row dates and module VMs");
Check(targets.Inspect().Zip(refs).All(x=>x.First.Vm==x.Second.Vm&&x.First.Owner==x.Second.Owner)&&scope.InspectCompletion().Watches.Count==18,"Host midnight preserves external owners and original watch set");
Check(client.SystemAnnouncements.Count==1&&client.Phase==MobileBootstrapPhase.InMap,"no00:00 task fabricated and actual peer remains ready");
var final=Progress();Check(!final.Faulted&&!final.Disposed,"finite actual Host chain remains live at00:00");
await host.DisposeAsync();
Check(Progress().Disposed,"Host shutdown retires installed time-chain owner");
Reject<ObjectDisposedException>(()=>scope.InspectOriginalInitialization(),"Host shutdown retires actual original scope");
Reject<ObjectDisposedException>(()=>targets.Inspect(),"Host shutdown retires actual external target VMs");
Reject<ObjectDisposedException>(()=>phaseHost.DateYmd(),"Host shutdown retires actual clock persistence host");
// Independent actual Host: crossing the explicit finite window is a fatal
// owner boundary, not permission to skip the00:01 BOSS row and keep serving.
string save2=Path.Combine(temporary,"host-window-failure");
MobileBootstrapLaunch.PrepareSaveDirectory(save2,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock2=new TestClock();
await using var failureHost=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save2,args[1],0,AdventureNavigationPath:navigation,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true)),clock2);
var peers=new List<MobileBootstrapClient>();long ms2=0;
void Poll2(){clock2.Advance(56);ms2+=56;failureHost.PollMobileBootstrapOnce();foreach(var peer in peers)peer.Pump();}
void Until2(Func<bool> done,string label){long limit=Environment.TickCount64+8000;while(true){Poll2();if(done())return;if(Environment.TickCount64>limit)throw new TimeoutException(label);Thread.Yield();}}
T Call2<T>(MobileBootstrapClient peer,ushort op,Versioned request)where T:Versioned
{string id=peer.SendControl(op,request);T? value=null;Until2(()=>{while(peer.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"second-host control");return value!;}
try
{
 failureHost.StartAsync().GetAwaiter().GetResult();
 foreach(string name in new[]{"窗界甲","窗界乙"})
 {
  var peer=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms2);peers.Add(peer);
  Check(peer.ConnectAsync("127.0.0.1",failureHost.Port).GetAwaiter().GetResult(),"failure-window real peer connects");
  Check(Call2<AuthResult>(peer,Op.AuthRegister,new AuthRequest{Username="f"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")}).Success,"failure-window actual authentication");
  var role=Call2<AdventureCreateResult>(peer,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
  Check(role.Accepted&&Call2<ActionResult>(peer,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=role.CharacterId}).Success,"failure-window actual player selection");
  Until2(()=>peer.Phase==MobileBootstrapPhase.Loading,"failure-window44");Check(peer.CompleteMapLoad(peer.ScopeEpoch),"failure-window45");Until2(()=>peer.Phase==MobileBootstrapPhase.InMap,"failure-window ready");
 }
 clock2.SetUtc(new DateTimeOffset(2026,10,15,23,59,0,TimeSpan.Zero));
 using var failedTargets=Prepare();
 var failedPhase=new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),Path.Combine(temporary,"isolate-failure"),_=>{},(_,_,_)=>{},()=>clock2.GetUtcNow().ToUnixTimeSeconds(),TimeZoneInfo.Utc);
 using var failedScope=IsolatePreExportScope.CreateOriginalInitialization(data,()=>clock2.GetUtcNow().ToUnixTimeSeconds(),failedPhase,failedTargets,_=>{});
 failureHost.InstallOriginalMidnightTestWindow(failedScope,data,args[4],args[5],TimeZoneInfo.Utc,_=>1,_=>{});
 Until2(()=>peers.All(x=>x.SystemAnnouncements.Count==1),"both actual peers receive installed chain announcement");
 var admitted=failureHost.InspectOriginalMidnightTestWindow()!;
 long rejected=new DateTimeOffset(2026,10,16,0,1,0,TimeSpan.Zero).ToUnixTimeSeconds();clock2.SetUtc(DateTimeOffset.FromUnixTimeSeconds(rejected));
 bool rejectedWindow=false;long until=Environment.TickCount64+8000;
 while(!rejectedWindow)
 {
  var priorMaps=failureHost.MobileAdmissionDiagnostics;
  try{Poll2();}catch(NotSupportedException){rejectedWindow=true;Check(failureHost.MobileAdmissionDiagnostics.SampleReads==priorMaps.SampleReads,"failed qualifying prefix does not enter later map sampling");}
  if(Environment.TickCount64>until)throw new TimeoutException("finite window refusal");
 }
 var failed=failureHost.InspectOriginalMidnightTestWindow()!;
 Check(failed.Faulted&&failed.Disposed&&failed.TaskInvocations==admitted.TaskInvocations&&failed.CalendarInvocations==admitted.CalendarInvocations,"window refusal retires composite without skipping task or calendar success");
 Check(failureHost.MobileGlobalTime24FullSample==rejected&&failureHost.ReadMobileGlobalTime24()==unchecked((uint)rejected),"real prefix raw24/full writes remain committed before window refusal");
 Reject<ObjectDisposedException>(()=>failedScope.InspectOriginalInitialization(),"window refusal retires actual scope");
 Reject<ObjectDisposedException>(()=>failedTargets.Inspect(),"window refusal retires actual external targets");
 Reject<ObjectDisposedException>(()=>failedPhase.DateYmd(),"window refusal retires phase host");
 long closeLimit=Environment.TickCount64+8000;
 while(peers.Any(x=>x.Connection.Connected))
 {foreach(var peer in peers)peer.Pump();if(Environment.TickCount64>closeLimit)throw new TimeoutException("both peers EOF");Thread.Yield();}
 Check(peers.All(x=>!x.Connection.Connected),"both real TCP peers are closed by failed time-chain owner");
}
finally{foreach(var peer in peers)peer.Dispose();}
Console.WriteLine($"FINALPASS {checks} actual Host accepted-frame task-calendar midnight checks; finite window ends before00:01");
