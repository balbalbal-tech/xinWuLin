using Jianxia2.BusinessScripts;
using Recovered.GS.Configuration;
string data=Path.GetFullPath(args[0]);
var realm=New_ServerRealmConfiguration.Load(args[1]);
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
long now=new DateTimeOffset(2026,10,15,0,30,0,TimeSpan.Zero).ToUnixTimeSeconds();
New_IsolateExternalVmTargets Prepare(int count=8)
{
 var owner=new New_IsolateExternalVmTargets(Create);
 try{foreach(var contract in contracts.Take(count))owner.Prepare(contract.Path);return owner;}
 catch{owner.Dispose();throw;}
}
string? failedRuntime=null;
IsolatePreExportScope Ready(bool failLog=false)
{
 var scope=IsolatePreExportScope.CreateForFirstThreeModuleCompletion(data,()=>now);
 try{
  scope.ImportVerifiedGDebug();
  string runtime=Path.Combine(temporary,Guid.NewGuid().ToString());
  if(failLog)
  {
   // Controlled missing-key runtime fixture: preserve the fixed input file.
   Directory.CreateDirectory(runtime);failedRuntime=runtime;
   File.WriteAllLines(Path.Combine(runtime,"isolate_online_time.txt"),File.ReadAllLines(Path.Combine(data,"isolate_online_time.txt")).Where(x=>!x.StartsWith(VerifiedOldSysRegistrationEntry.ModulePath+"\t",StringComparison.Ordinal)),System.Text.Encoding.ASCII);
  }
  var host=new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),runtime,_=>{},
   (_,text,_)=>{if(failLog&&text.StartsWith("[Isolate] {4:",StringComparison.Ordinal))throw new IOException("focused oldSys logger failure");},()=>now,TimeZoneInfo.Utc);
  scope.CompleteFirstThreeModules(host);return scope;
 }catch{scope.Dispose();throw;}
}
using var scope=Ready();
var before=scope.Inspect();var prefix=scope.InspectCompletion();
Guid actualScope=before.Receipts[0].Owner;
Check(prefix.Completed.Count==3&&prefix.Watches.Count==6,"actual first-three completion prefix");
using(var partial=Prepare(7))
{
 Reject<InvalidOperationException>(()=>scope.CompleteOldSysModule(partial),"incomplete target set rejected before adoption");
 Check(partial.Inspect().Count==7&&scope.InspectCompletion().Completed.Count==3,"pre-adoption rejection preserves both owners");
}
using var targets=Prepare();var targetReceipts=targets.Inspect();
scope.CompleteOldSysModule(targets);
var done=scope.InspectCompletion();var state=scope.Inspect();
Check(done.ModulesCompleted&&done.FirstThreeCompleted&&!done.Faulted&&state.ModulesCompleted,"actual same-scope fourth completion");
Check(scope.InspectImports().ModulesCompleted,"same-owner imports receipt reflects fourth completion");
Check(done.Completed.Count==4&&done.Completed.All(x=>x.Owner==actualScope),"all completion receipts retain actual loaded scope identity");
Check(done.Completed.Select(x=>x.Vm).SequenceEqual(before.Receipts.Select(x=>x.Vm)),"all original VM generations retained");
Console.WriteLine($"COUNTS virtual prefix={prefix.Counts.Values.Sum()} final={done.Counts.Values.Sum()}; actual init={before.Watches.Count} completion={done.Watches.Count}");
Check(before.Watches.Count==9&&done.Watches.Count==18&&done.Counts.Values.Sum()==prefix.Counts.Values.Sum()+12,"twelve real center inserts after first-three prefix");
Check(done.Watches.Take(6).SequenceEqual(prefix.Watches),"prior registration records preserved");
var added=done.Watches.Skip(6).ToArray();
Check(added.All(x=>x.Vm==before.Receipts[3].Vm),"all new registrations produced by actual oldSys VM");
(string Event,string Path,string Function,int[] Args)[] expected=
[
 ("event_player_login",VerifiedOldSysRegistrationEntry.ModulePath,"_batch_watch_list_handler_1",[1]),
 ("event_player_enter_map",VerifiedOldSysRegistrationEntry.ModulePath,"_batch_watch_list_handler_2",[8899,1]),
 ("event_player_leave_map",VerifiedOldSysRegistrationEntry.ModulePath,"_batch_watch_list_handler_2",[8899,2]),
 ("event_server_start",contracts[0].Path,"handle_event",[]),
 ("event_player_login",contracts[1].Path,"handle_event",[]),
 ("event_player_logout",contracts[2].Path,"handle_event",[]),
 ("event_player_start_offline_live",contracts[3].Path,"handle_event",[]),
 ("event_player_death",contracts[4].Path,"handle_event",[-1]),
 ("event_server_start",contracts[5].Path,"on_server_start",[]),
 ("event_player_login",contracts[6].Path,"on_player_login",[]),
 ("event_player_logout",contracts[6].Path,"on_player_logout",[]),
 ("event_weekly_clear",contracts[7].Path,"on_weekly_clear",[])
];
for(int i=0;i<expected.Length;i++)
{
 var e=expected[i];var a=added[i];
 Check(a.Event==e.Event&&a.Path==e.Path&&a.Function==e.Function&&a.Parameters.SequenceEqual(e.Args),$"source insertion {i}: exact event/path/function/integer args");
 if(i>=3){var reference=targets.Require(actualScope,e.Path,e.Function);Check(ReferenceEquals(reference,targets.Require(actualScope,e.Path,e.Function)),"stable actual retained external reference "+i);}
}
Check(targets.Inspect().Zip(targetReceipts).All(x=>x.First.Vm==x.Second.Vm&&x.First.Owner==x.Second.Owner),"target preparation generations unchanged by adoption");
Check(state.Statistics.Total==before.Statistics.Total&&state.Statistics.Filtered==before.Statistics.Filtered,"completion does not execute game handlers or Fire");
Reject<InvalidOperationException>(()=>targets.Require(Guid.NewGuid(),contracts[0].Path,"handle_event"),"wrong scope rejected");
Reject<InvalidOperationException>(()=>targets.Bind(actualScope),"adopted set cannot rebind");
Reject<InvalidOperationException>(()=>scope.CompleteOldSysModule(targets),"fourth completion cannot repeat");
using(var second=Ready())
{
 Reject<InvalidOperationException>(()=>second.CompleteOldSysModule(targets),"different actual scope cannot adopt bound targets");
 Check(second.InspectCompletion().Completed.Count==3,"wrong-scope attempt preserves receiving scope prefix");
}
targets.Dispose();
Reject<ObjectDisposedException>(()=>scope.Inspect(),"retired targets invalidate live scope inspection");
Reject<ObjectDisposedException>(()=>scope.InspectCompletion(),"retired targets invalidate completion inspection");
Reject<ObjectDisposedException>(()=>scope.InspectImports(),"retired targets invalidate imports inspection");
scope.Dispose();
using(var failed=Ready(true))
using(var failedTargets=Prepare())
{
 Reject<InvalidOperationException>(()=>failed.CompleteOldSysModule(failedTargets),"late original logger failure propagates after incremental registration");
 Check(failedRuntime!=null&&File.ReadAllLines(Path.Combine(failedRuntime,"isolate_online_time.txt")).Any(x=>x.StartsWith(VerifiedOldSysRegistrationEntry.ModulePath+"\t"+now+"\t",StringComparison.Ordinal)),"successful pre-log open-time save survives owner retirement");
 Reject<ObjectDisposedException>(()=>failed.Inspect(),"partial-registration failure retires entire scope");
 Reject<ObjectDisposedException>(()=>failed.InspectCompletion(),"failed scope cannot expose completed receipt");
 Reject<ObjectDisposedException>(()=>failedTargets.Inspect(),"failed scope retires adopted target VMs");
 Reject<ObjectDisposedException>(()=>failed.CompleteOldSysModule(failedTargets),"failed owner cannot retry continuation");
}
using(var closing=Ready())
{
 var owned=Prepare();closing.CompleteOldSysModule(owned);closing.Dispose();
 Reject<ObjectDisposedException>(()=>owned.Inspect(),"normal scope disposal retires adopted targets");
 owned.Dispose();
}
Console.WriteLine($"PASS {checks} actual same-center oldSys completion checks; no game handlers executed");
