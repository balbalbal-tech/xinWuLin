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

// Execute the narrow source branch against the fully initialized original owner.
using var targets=Prepare();
var phaseHost=new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),Path.Combine(temporary,Guid.NewGuid().ToString()),_=>{},(_,_,_)=>{},()=>now,TimeZoneInfo.Utc);
using var scope=IsolatePreExportScope.CreateOriginalInitialization(data,()=>now,phaseHost,targets,_=>{});
var initial=scope.InspectOriginalInitialization();var actual=scope.Inspect();
Check(initial.Finished&&initial.Modules.Count==4&&scope.InspectCompletion().Watches.Count==18,"actual complete original-init owner");
Check(actual.Counts["event_player_taskvalue_change"]==0,"complete live registry has zero actual task-change watches");
var receipt=scope.DispatchTaskValueChangeFiltered(2012,4,9);
Check(receipt.Owner==initial.Owner&&receipt.EventId==17&&receipt.WatchCount==0,"actual name resolves fixed event 17 and current zero watch count");
Check(receipt.Key==2012&&receipt.OldValue==4&&receipt.RequestedValue==9,"setter arguments retained in receipt");
Check(receipt.StatisticsBefore==actual.Statistics&&receipt.StatisticsAfter.Total==actual.Statistics.Total+1&&receipt.StatisticsAfter.Filtered==actual.Statistics.Filtered+1,"one native zero-watch dispatch records exactly one filtered event");
var after=scope.Inspect();
Check(after.Statistics==receipt.StatisticsAfter,"actual center statistics match receipt after dispatch");
Check(after.Receipts.SequenceEqual(actual.Receipts)&&after.Watches.SequenceEqual(actual.Watches)&&after.Counts.OrderBy(x=>x.Key).SequenceEqual(actual.Counts.OrderBy(x=>x.Key)),"same VMs registrations and Lua fire ledger remain valid");
Check(scope.InspectCompletion().Watches.Count==18&&scope.InspectOriginalInitialization().Finished,"complete source owner remains usable");
Reject<NotSupportedException>(()=>scope.DispatchTaskValueChangeZeroWatch("sdd","event_player_taskvalue_change",2012,4,9),"wrong source format rejected");
Check(scope.Inspect().Counts["event_server_new_day"]>0,"wrong-name sample is an actually registered original event");
Reject<NotSupportedException>(()=>scope.DispatchTaskValueChangeZeroWatch("sddd","event_server_new_day",2012,4,9),"different real event cannot enter task-only consumer");
Check(scope.Inspect().Statistics==after.Statistics,"rejected contracts do not record statistics");
var extremes=scope.DispatchTaskValueChangeFiltered(int.MinValue,int.MaxValue,int.MinValue);
Check(extremes.Key==int.MinValue&&extremes.OldValue==int.MaxValue&&extremes.RequestedValue==int.MinValue,"event layer preserves signed arguments without inventing setter validation");
Check(extremes.StatisticsAfter.Total==extremes.StatisticsBefore.Total+1&&extremes.StatisticsAfter.Filtered==extremes.StatisticsBefore.Filtered+1,"second actual call records exactly once");
using(var incomplete=IsolatePreExportScope.CreateForFirstThreeModuleCompletion(data,()=>now))
 Reject<InvalidOperationException>(()=>incomplete.DispatchTaskValueChangeFiltered(2012,4,9),"partially completed owner rejected before task dispatch");
targets.Dispose();
Reject<ObjectDisposedException>(()=>scope.DispatchTaskValueChangeFiltered(2012,4,9),"retired actual external targets invalidate task consumer");
scope.Dispose();
Reject<ObjectDisposedException>(()=>scope.DispatchTaskValueChangeFiltered(2012,4,9),"retired center owner rejects task dispatch");
Console.WriteLine($"FINALPASS {checks}");
