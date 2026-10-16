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
var handles=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
var epochs=new Dictionary<uint,uint>();uint epoch=0;
host.BeforeMobilePlayerPublishForTest=(r,h)=>{uint id=uint.Parse(h.Input.CharacterId);handles[id]=(r,h);epochs[id]=++epoch;};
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
void Travel(MobileBootstrapClient c,uint id)
{
 Check(c.CompleteMapLoad(c.ScopeEpoch),"source map45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"source ready");Fence(c);
 uint from=c.Presentation.Map!.InstanceGuid.MapId;var portal=MobileWalkPortal.ForMap(from);var nav=NavigationMesh.Load(from==8?west:navigation);
 var original=handles[id];var backing=original.Registry.InspectPlayerBacking(original.Handle);var pos=original.Registry.CaptureMetric(original.Handle).State.Position;
 var route=nav.FindPath(new((float)pos.X,0,(float)pos.Z),nav.Closest(new((float)portal.X,0,(float)portal.Z)))??throw new Exception("actual portal route missing");
 foreach(var point in route)
 {
  if(!original.Registry.IsLive(original.Handle))break;
  var current=original.Registry.CaptureMetric(original.Handle).State.Position;
  var request=MobileWorldCodec.EncodeWalkRequest(new(epochs[id],new((float)current.X,0,(float)current.Z),new(0,0,1),new(point.X,0,point.Z),0,0,Array.Empty<Vector3f>()));
  c.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(request.Opcode,request.Payload)).GetAwaiter().GetResult();Fence(c);
  long end=Environment.TickCount64+8000;
  while(original.Registry.IsLive(original.Handle))
  {
   clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var peer in clients)peer.Pump();
   if(!original.Registry.IsLive(original.Handle))break;
   var at=original.Registry.CaptureMetric(original.Handle).State.Position;
   if(Math.Sqrt((at.X-point.X)*(at.X-point.X)+(at.Z-point.Z)*(at.Z-point.Z))<.001)break;
   if(Environment.TickCount64>end)throw new TimeoutException("actual portal walk");Thread.Yield();
  }
 }
 Until(()=>c.Phase==MobileBootstrapPhase.Loading&&c.Presentation.Map!.InstanceGuid.MapId==portal.TargetMapId,"target44");
 var target=handles[id];var moved=target.Registry.InspectPlayerBacking(target.Handle);
 Check(!original.Registry.IsLive(original.Handle)&&moved.PlayerAddress==backing.PlayerAddress&&moved.PlayerPoolIndex==backing.PlayerPoolIndex,"actual map wrapper revoked while global Player slot retained");
 Check(host.ReadMobileTaskNotificationForTest(id)==-23&&c.TryGetReceivedTaskValue(2012,out int cached)&&cached==-23,"real bounded portal retains task storage and client last notification");
}
var held=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
try
{
 host.StartAsync().GetAwaiter().GetResult();
 var first=CreateRole("变量甲");var second=CreateRole("变量乙");var legacy=CreateRole("变量旧",false,false);
 // Real persisted initial2012 is zero. A changed write without its actual event
 // owner must fail after the store, without manufacturing dispatch success.
 int before=Notifications(first.Client);
 Reject<NotSupportedException>(()=>host.SetMobileTaskNotificationForTest(first.Role,77,1),"missing actual event scope fails changed store prefix");Fence(first.Client);
 Check(Notifications(first.Client)==before&&!first.Client.TryGetReceivedTaskValue(2012,out _),"failed callback sends no outer notification");
 Check(host.SetMobileTaskNotificationForTest(first.Role,77,1)==1,"same-value actual setter bypasses change event only");
 Until(()=>first.Client.TryGetReceivedTaskValue(2012,out int v)&&v==77,"same-value send proves previous committed requested store");
 Check(Notifications(first.Client)==before+1&&first.Client.Phase==MobileBootstrapPhase.Loading,"actual Loading Player receives exact original requested value");
 Fence(second.Client);Fence(legacy.Client);
 Check(!second.Client.TryGetReceivedTaskValue(2012,out _)&&Notifications(second.Client)==0&&Notifications(legacy.Client)==0,"sender targets only final selected Player link");
 before=Notifications(first.Client);
 Check(host.SetMobileTaskNotificationForTest(first.Role,77,1)==1,"repeated same-value setter retains send");Fence(first.Client);Check(Notifications(first.Client)==before+1,"equal values not coalesced on wire");
 before=Notifications(first.Client);Check(host.SetMobileTaskNotificationForTest(first.Role,-22,0)==1,"needSync0 actual store and empty mission traversal");Fence(first.Client);
 Check(Notifications(first.Client)==before&&first.Client.TryGetReceivedTaskValue(2012,out int previous)&&previous==77,"no-sync store does not masquerade as cache snapshot");
 using var targets=Prepare();
 using var phaseHost=new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),Path.Combine(temporary,"isolate"),_=>{},(_,_,_)=>{},()=>clock.GetUtcNow().ToUnixTimeSeconds(),TimeZoneInfo.Utc);
 using var scope=IsolatePreExportScope.CreateOriginalInitialization(data,()=>clock.GetUtcNow().ToUnixTimeSeconds(),phaseHost,targets,_=>{});
 host.BindMobileTaskNotificationEventScope(scope);
 Check(host.SetMobileTaskNotificationForTest(first.Role,-23,1)==1,"changed actual setter traverses real initialized center count-zero branch");
 Until(()=>first.Client.TryGetReceivedTaskValue(2012,out int v)&&v==-23,"real center return precedes actual TCP requested notification");
 Travel(first.Client,first.Role);
 // Queue a real source notification before the original socket write begins.
 host.BeforeOutboundWriteForTest=(op,ct)=>{if(op!=TaskValueNotificationCodec.Opcode)return Task.CompletedTask;held.TrySetResult();return release.Task.WaitAsync(ct);};
 Check(host.SetMobileTaskNotificationForTest(first.Role,-23,1)==1,"source equal notification queued before ownership replacement");Until(()=>held.Task.IsCompleted,"actual writer barrier");
 var replacement=NewClient();Check(replacement.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"new resume socket");
 var resumed=Call<AuthResult>(replacement,Op.AuthResume,new ResumeRequest{Token=first.Auth.Token});Check(resumed.Success&&resumed.TaskValueNotificationsAccepted&&replacement.TaskValueNotificationsAccepted,"Resume negotiates new peer capability");
 Check(Call<ActionResult>(replacement,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=first.Role}).Success,"replacement actual Player selection");Until(()=>replacement.Phase==MobileBootstrapPhase.Loading,"replacement44");
 release.TrySetResult();host.BeforeOutboundWriteForTest=null;
 Until(()=>first.Client.Phase==MobileBootstrapPhase.Failed,"old session retired");Fence(replacement);
 Check(first.Client.Failure=="mobile_session_replaced"&&!first.Client.TryGetReceivedTaskValue(2012,out _)&&!replacement.TryGetReceivedTaskValue(2012,out _)&&Notifications(replacement)==0,"old queued task notification cannot populate new lease");
 Check(host.SetMobileTaskNotificationForTest(first.Role,88,1)==1,"replacement actual source setter");Until(()=>replacement.TryGetReceivedTaskValue(2012,out int v)&&v==88,"replacement fresh notification");
 // The same ticket can be resumed by an opt-out client; it must not inherit
 // the old socket's capability. No task setter is called for the opt-out peer.
 var optedOut=NewClient(false);Check(optedOut.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"opt-out resume socket");
 var noCapability=Call<AuthResult>(optedOut,Op.AuthResume,new ResumeRequest{Token=first.Auth.Token});Check(noCapability.Success&&!noCapability.TaskValueNotificationsAccepted&&!optedOut.TaskValueNotificationsAccepted,"ticket does not carry old accepted capability");
 Fence(optedOut);Check(Notifications(optedOut)==0,"opt-out client receives no NEW task wire");
 Check(Call<ActionResult>(optedOut,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=first.Role}).Success,"opt-out actual selected Player");Until(()=>optedOut.Phase==MobileBootstrapPhase.Loading,"opt-out44");
 int stored=host.ReadMobileTaskNotificationForTest(first.Role);
 Reject<NotSupportedException>(()=>host.SetMobileTaskNotificationForTest(first.Role,101,1),"opt-out feature admission rejects before store");
 Check(host.ReadMobileTaskNotificationForTest(first.Role)==stored,"preflight refusal leaves actual task storage unchanged");
 Reject<NotSupportedException>(()=>host.SetMobileTaskNotificationForTest(first.Role,102,1,enforceFeatureAdmission:false),"reached source sender rejects unsupported capability");
 Fence(optedOut);Check(host.ReadMobileTaskNotificationForTest(first.Role)==102&&Notifications(optedOut)==0,"reached sender failure retains committed prefix and emits no wire");
 Check(Call<ActionResult>(optedOut,Op.Logout,new EmptyRequest()).Success,"real explicit logout");
 Console.WriteLine($"FINALPASS {checks} actual Host setter/real count-zero event center/TCP task compatibility checks; no login handler enabled");
}
finally{release.TrySetResult();host.BeforeOutboundWriteForTest=null;foreach(var c in clients)c.Dispose();}
