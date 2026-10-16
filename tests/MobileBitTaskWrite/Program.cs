using Jianxia2.Server.GS.WalkStep;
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
await using var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,AdventureNavigationPath:navigation,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true,EnableTaskValueNotifications:true)),clock);
long clientMs=0;var clients=new List<MobileBootstrapClient>();
MobileBootstrapClient NewClient(bool enabled=true){var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>clientMs,enableTaskValueNotifications:enabled);clients.Add(c);return c;}
void Until(Func<bool> done,string label){long limit=Environment.TickCount64+8000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();if(done())return;if(Environment.TickCount64>limit)throw new TimeoutException(label+" "+string.Join(";",clients.Select(x=>x.Phase+":"+x.Failure)));Thread.Yield();}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Fence(MobileBootstrapClient c){Until(()=>!c.NativeClock.Pending,"drain clock");long count=c.NativeClock.PongCount;clientMs+=1001;Until(()=>c.NativeClock.PongCount>count,"native3/4 FIFO fence");}
int Notifications(MobileBootstrapClient c)=>c.ObservedOpcodes.Count(x=>x==TaskValueNotificationCodec.Opcode);
(MobileBootstrapClient Client,AuthResult Auth,uint Role) CreateRole(string name,bool enabled=true,bool selected=true)
{
 var c=NewClient(enabled);Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"real TCP connect "+name);
 var auth=Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username="t"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")});
 Check(auth.Success&&auth.TaskValueNotificationsAccepted==enabled&&c.TaskValueNotificationsAccepted==enabled,"actual negotiated registration "+name);
 var role=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(role.Accepted&&role.Saved,"durable actual character "+name);
 if(selected){Check(Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=role.CharacterId}).Success,"actual selection "+name);Until(()=>c.Phase==MobileBootstrapPhase.Loading,"Loading44");}
 return(c,auth,role.CharacterId);
}
try
{
 host.StartAsync().GetAwaiter().GetResult();
 var first=CreateRole("位任务甲");var second=CreateRole("位任务乙",false);
 Check(first.Client.CompleteMapLoad(first.Client.ScopeEpoch),"actual first Ready45");
 Check(second.Client.CompleteMapLoad(second.Client.ScopeEpoch),"actual second Ready45");
 Until(()=>first.Client.Phase==MobileBootstrapPhase.InMap&&second.Client.Phase==MobileBootstrapPhase.InMap,"both ready");
 var lease=host.CaptureMobilePlayerSender(first.Role);var legacyLease=host.CaptureMobilePlayerSender(second.Role);
 using var targets=Prepare();
 using var phaseHost=new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),Path.Combine(temporary,"isolate"),_=>{},(_,_,_)=>{},()=>clock.GetUtcNow().ToUnixTimeSeconds(),TimeZoneInfo.Utc);
 using var scope=IsolatePreExportScope.CreateOriginalInitialization(data,()=>clock.GetUtcNow().ToUnixTimeSeconds(),phaseHost,targets,_=>{});
 host.BindMobileTaskNotificationEventScope(scope);
 Check(host.ReadMobileIsolateBitTask(lease,scope,2)==0,"original GetTask sees actual fresh-constructor zero policy");
 host.WriteMobileIsolateBitTask(lease,scope,2,1);
 Until(()=>first.Client.TryGetReceivedTaskValue(3123,out int value)&&value==2,"actual original bt_SetBitTask value2 reaches real task notification");
 Check(host.ReadMobileIsolateBitTask(lease,scope,2)==1,"same original Lua reader and Player backing see committed write");
 var persisted=System.Text.Json.JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(save,"business-world.json")),BusinessStore.Json)!;
 BusinessStore.Validate(persisted);
 Check(persisted.AdventurePlayers[first.Role].Tasks[3123]==2,"actual saved task3123 passes complete persistent schema");
 persisted.AdventurePlayers[first.Role].Tasks[3124]=0;
 Reject<System.IO.InvalidDataException>(()=>BusinessStore.Validate(persisted),"adjacent unadmitted task remains rejected by full dictionary validation");
 persisted.AdventurePlayers[first.Role].Tasks.Remove(3124);
 persisted.AdventurePlayers[first.Role].Tasks[3123]=(long)int.MaxValue+1;
 Reject<System.IO.InvalidDataException>(()=>BusinessStore.Validate(persisted),"bit task still restricted to signed32 persistent values");
 persisted.AdventurePlayers[first.Role].Tasks[3123]=2;
 persisted.AdventurePlayers[first.Role].TaskInitializationVersion=0;
 Reject<System.IO.InvalidDataException>(()=>BusinessStore.Validate(persisted),"legacy task initialization remains unsupported");
 Fence(second.Client);Check(Notifications(second.Client)==0,"other actual online Player receives no task notification");
 int count=Notifications(first.Client);host.WriteMobileIsolateBitTask(lease,scope,2,1);Fence(first.Client);
 Check(Notifications(first.Client)==count+1,"same original bit assignment still sends source needSync1");
 host.WriteMobileIsolateBitTask(lease,scope,2,0);
 Until(()=>first.Client.TryGetReceivedTaskValue(3123,out int value)&&value==0,"actual original bit clear notifies requested zero");
 Check(host.ReadMobileIsolateBitTask(lease,scope,2)==0,"same VM original reader remains usable after writes");
 Reject<NotSupportedException>(()=>host.WriteMobileIsolateBitTask(lease,scope,3,1),"unsupported bit rejected before actual write");
 Reject<NotSupportedException>(()=>host.WriteMobileIsolateBitTask(legacyLease,scope,2,1),"unnegotiated peer rejected before original Lua write");
 Check(host.ReadMobileIsolateBitTask(legacyLease,scope,2)==0,"unnegotiated original task store unchanged");
 Check(Call<ActionResult>(first.Client,Op.Logout,new EmptyRequest()).Success,"actual logout retires Player");
 Reject<InvalidOperationException>(()=>host.WriteMobileIsolateBitTask(lease,scope,2,1),"retired real Player lease cannot invoke original Lua write");
 Check(!first.Client.TryGetReceivedTaskValue(3123,out _),"retired client loses received-value cache");
 Console.WriteLine($"FINALPASS {checks} actual original same-VM bt_SetBitTask/Host setter/TCP checks");
}
finally{foreach(var c in clients)c.Dispose();}
