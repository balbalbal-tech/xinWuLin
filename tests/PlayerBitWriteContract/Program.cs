using Jianxia2.BusinessScripts;
using Recovered.GS.Configuration;
if(args.Length is not (4 or 5))throw new ArgumentException("source unused fresh-output realm [old-abi]");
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


int instance=0;
(IsolatePreExportScope Scope,IsolatePhase3Host Host) Open()
{
 var targets=Prepare();var phaseHost=new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),Path.Combine(temporary,"scope-"+ ++instance),_=>{},(_,_,_)=>{},()=>clock.GetUtcNow().ToUnixTimeSeconds(),TimeZoneInfo.Utc);
 try{return(IsolatePreExportScope.CreateOriginalInitialization(data,()=>clock.GetUtcNow().ToUnixTimeSeconds(),phaseHost,targets,_=>{}),phaseHost);}
 catch{targets.Dispose();phaseHost.Dispose();throw;}
}
if(args.Length==5)
{
 var owner=Open();using var phaseLifetime=owner.Host;using var scope=owner.Scope;int callbacks=0;
 try{scope.WriteCurrentPlayerBit(1,2,1,new object(),(k,p)=>{callbacks++;return 0;},(k,v,a,p)=>callbacks++);throw new Exception("old ABI accepted");}
 catch(InvalidOperationException ex){Check(ex.Message=="isolate_bit_write_native_abi_missing","old native produces explicit ABI diagnostic");}
 Check(callbacks==0&&scope.InspectOriginalInitialization().Finished,"old ABI rejected before borrowed authority and leaves untouched owner live");
 Console.WriteLine($"FINALPASS {checks} old DLL admission checks");return;
}
{
 var owner=Open();using var phaseLifetime=owner.Host;using var scope=owner.Scope;object lease=new();int callbacks=0;
 Reject<NotSupportedException>(()=>scope.WriteCurrentPlayerBit(1,3,1,lease,(k,p)=>{callbacks++;return 0;},(k,v,a,p)=>callbacks++),"foreign bit rejected before callbacks");
 Reject<NotSupportedException>(()=>scope.WriteCurrentPlayerBit(0,2,1,lease,(k,p)=>{callbacks++;return 0;},(k,v,a,p)=>callbacks++),"invalid Player rejected before callbacks");
 Check(callbacks==0&&scope.InspectOriginalInitialization().Finished,"entry domain refusal keeps original owner live");
 owner.Host.Dispose();
 Reject<ObjectDisposedException>(()=>scope.WriteCurrentPlayerBit(1,2,1,lease,(k,p)=>{callbacks++;return 0;},(k,v,a,p)=>callbacks++),"disposed actual phase host blocks even same-value path");
 Check(callbacks==0,"phase lifetime refusal precedes source callback");
}
{
 var owner=Open();using var phaseLifetime=owner.Host;using var scope=owner.Scope;object lease=new();bool reached=false,disposeRefused=false;
 Reject<InvalidOperationException>(()=>scope.WriteCurrentPlayerBit(1,2,1,lease,(k,p)=>
 {
  reached=k==3123&&p==1;
  try{scope.Dispose();}catch(InvalidOperationException){disposeRefused=true;}
  throw new IOException("focused provider refusal before write");
 },(k,v,a,p)=>throw new Exception("unexpected writer")),"real GetTask provider failure unwinds original function");
 Check(reached&&disposeRefused,"active original Lua borrow forbids Dispose");
 Reject<ObjectDisposedException>(()=>scope.InspectOriginalInitialization(),"read callback failure retires scope only after native unwind");
}
{
 var owner=Open();using var phaseLifetime=owner.Host;using var scope=owner.Scope;object lease=new();bool reached=false,publicRefused=false,foreignRefused=false;
 Reject<InvalidOperationException>(()=>scope.WriteCurrentPlayerBit(1,2,1,lease,(k,p)=>9,(k,v,a,p)=>
 {
  reached=k==3123&&v==11&&a==11&&p==1; // original SafeSetBit retains bits1 and4
  try{scope.DispatchTaskValueChangeFiltered(k,9,v);}catch(InvalidOperationException){publicRefused=true;}
  try{scope.DispatchTaskValueChangeFromBitWrite(new object(),k,9,v);}catch(InvalidOperationException){foreignRefused=true;}
  throw new IOException("focused provider refusal before storage");
 }),"real SetTask callback failure after original bit calculation");
 Check(reached&&publicRefused&&foreignRefused,"original access11 and preserved bits; idle/foreign nested calls stay denied");
 Reject<ObjectDisposedException>(()=>scope.InspectOriginalInitialization(),"SetTask callback failure retires scope after unwind");
}
{
 var owner=Open();using var phaseLifetime=owner.Host;using var scope=owner.Scope;object lease=new();
 Reject<InvalidOperationException>(()=>scope.WriteCurrentPlayerBit(1,2,1,lease,(k,p)=>0,(k,v,a,p)=>{}),"changed original helper cannot claim success from missing event callback");
 Reject<ObjectDisposedException>(()=>scope.InspectOriginalInitialization(),"missing real event proof permanently retires scope");
}
Console.WriteLine($"FINALPASS {checks} original function lifecycle/argument contract checks; no synthetic callback claims task-store success");
