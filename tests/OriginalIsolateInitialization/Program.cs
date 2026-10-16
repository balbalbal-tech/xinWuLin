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

var console=new List<string>();var logs=new List<string>();int clockReads=0;
using var targets=Prepare();var originalTargets=targets.Inspect();
string runtime=Path.Combine(temporary,Guid.NewGuid().ToString());
var host=new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),runtime,_=>{},(_,text,_)=>logs.Add(text),()=>{clockReads++;return now;},TimeZoneInfo.Utc);
int readsBefore=clockReads;
using var scope=IsolatePreExportScope.CreateOriginalInitialization(data,()=>now,host,targets,console.Add);
var initial=scope.InspectOriginalInitialization();var completed=scope.InspectCompletion();var state=scope.Inspect();
Check(initial.TodayDate==20261015&&initial.Finished,"actual source date and final finished flag");
Check(initial.LoadAttempts==4&&initial.InitializationReturns==4,"four original load and init returns");
Check(initial.LoadDates.Count==4&&initial.LoadDates.All(x=>x==20261015),"four actual source row load dates");
Check(clockReads-readsBefore>=9,"fresh center registration and phase3 clock reads");
Check(initial.Modules.Select(x=>x.Id).SequenceEqual(new[]{1,2,3,4}),"original stable four module order");
Check(initial.Modules.Select(x=>x.Vm).SequenceEqual(state.Receipts.Select(x=>x.Vm)),"receipt identities are real retained module VMs");
Check(completed.ModulesCompleted&&completed.Completed.Count==4&&!completed.Faulted,"all four real completion passes returned");
Check(completed.Completed.All(x=>x.Owner==initial.Owner&&x.Step==3&&x.LocalDate=="20261015"),"same center actual phase3 dates");
Check(state.Watches.Count==9&&completed.Watches.Count==18,"original registration and complete18 watches");
Check(console.Count>0&&logs.Count>=4,"actual source console and phase3 log consumers");
foreach(var contract in contracts)
 foreach(string function in contract.Functions)
 {
  var reference=targets.Require(initial.Owner,contract.Path,function);
  Check(ReferenceEquals(reference,targets.Require(initial.Owner,contract.Path,function)),"retained actual external function identity");
 }
Check(targets.Inspect().Zip(originalTargets).All(x=>x.First.Owner==x.Second.Owner&&x.First.Vm==x.Second.Vm),"adoption preserves all eight target VM owners");
Reject<InvalidOperationException>(()=>targets.Require(Guid.NewGuid(),contracts[0].Path,"handle_event"),"foreign center cannot use actual target");
Reject<InvalidOperationException>(()=>targets.Bind(initial.Owner),"bound target owner cannot be rebound");
Reject<InvalidOperationException>(()=>scope.CompleteOldSysModule(targets),"finished source lifecycle cannot repeat partial completion");

// A genuine host callback fails after source open-time work and external adoption.
using(var doomedTargets=Prepare())
{
 string failedRuntime=Path.Combine(temporary,Guid.NewGuid().ToString());Directory.CreateDirectory(failedRuntime);
 File.WriteAllLines(Path.Combine(failedRuntime,"isolate_online_time.txt"),File.ReadAllLines(Path.Combine(data,"isolate_online_time.txt")).Where(x=>!x.StartsWith(VerifiedOldSysRegistrationEntry.ModulePath+"\t",StringComparison.Ordinal)),System.Text.Encoding.ASCII);
 var failedHost=new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),failedRuntime,_=>{},(_,text,_)=>{
  if(text.StartsWith("[Isolate] {4:",StringComparison.Ordinal))throw new IOException("fixture original fourth logger failure");
 },()=>now,TimeZoneInfo.Utc);
 Reject<InvalidOperationException>(()=>IsolatePreExportScope.CreateOriginalInitialization(data,()=>now,failedHost,doomedTargets,_=>{}),"late actual logger failure aborts original factory");
 Reject<ObjectDisposedException>(()=>doomedTargets.Inspect(),"failed factory retires all adopted targets");
 foreach(var contract in contracts)foreach(string function in contract.Functions)
  Reject<ObjectDisposedException>(()=>doomedTargets.Require(initial.Owner,contract.Path,function),"failed target reference cannot be borrowed");
 Reject<ObjectDisposedException>(()=>failedHost.DateYmd(),"failed factory retires owned phase host");
 Check(File.ReadAllLines(Path.Combine(failedRuntime,"isolate_online_time.txt")).Any(x=>x.StartsWith(VerifiedOldSysRegistrationEntry.ModulePath+"\t"+now+"\t",StringComparison.Ordinal)),"successful source save before logger error remains durable");
 failedHost.Dispose();doomedTargets.Dispose();
}
// Post-adoption dependency retirement inside the real source console callback.
using(var retiredTargets=Prepare())
{
 var retiredHost=new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),Path.Combine(temporary,Guid.NewGuid().ToString()),_=>{},(_,_,_)=>{},()=>now,TimeZoneInfo.Utc);
 Reject<InvalidOperationException>(()=>IsolatePreExportScope.CreateOriginalInitialization(data,()=>now,retiredHost,retiredTargets,_=>retiredTargets.Dispose()),"source callback target retirement cannot yield successful factory");
 Reject<ObjectDisposedException>(()=>retiredTargets.Inspect(),"callback retired targets stay closed");
 Reject<ObjectDisposedException>(()=>retiredHost.DateYmd(),"callback target loss closes adopted host");
}
// Every date is naturally sampled. Later calls intentionally observe later days;
// row load dates belong to the center while phase3 receipts own fresh observations.
using(var changingTargets=Prepare())
{
 int reads=0;long ChangingTime()=>now+86400L*reads++;
 var changingHost=new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),Path.Combine(temporary,Guid.NewGuid().ToString()),_=>{},(_,_,_)=>{},ChangingTime,TimeZoneInfo.Utc);
 using var changing=IsolatePreExportScope.CreateOriginalInitialization(data,()=>now,changingHost,changingTargets,_=>{});
 var day=changing.InspectOriginalInitialization();var stages=changing.InspectCompletion();
 Check(day.Finished&&day.LoadDates.All(x=>x==day.TodayDate),"source center retains its own sampled row date");
 Check(stages.Completed.Select(x=>x.LocalDate).Distinct().Count()==4,"four source phase3 calls observe fresh changing dates");
 Check(stages.Completed.All(x=>int.Parse(x.LocalDate)>day.TodayDate),"later dates are not replaced with center date");
}
// The same pinned source must consume one shared finite instruction budget.
using(var budgetTargets=Prepare())
{
 var budgetHost=new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),Path.Combine(temporary,Guid.NewGuid().ToString()),_=>{},(_,_,_)=>{},()=>now,TimeZoneInfo.Utc);
 Reject<InvalidOperationException>(()=>IsolatePreExportScope.CreateOriginalInitializationBounded(data,()=>now,budgetHost,budgetTargets,_=>{},100),"actual source exhausts shared low instruction budget");
 Reject<ObjectDisposedException>(()=>budgetTargets.Inspect(),"budget failure retires adopted targets");
 Reject<ObjectDisposedException>(()=>budgetHost.DateYmd(),"budget failure retires adopted host");
}
// A bound set cannot be taken from its actual live center by another factory.
using(var foreignHost=new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),Path.Combine(temporary,Guid.NewGuid().ToString()),_=>{},(_,_,_)=>{},()=>now,TimeZoneInfo.Utc))
{
 Reject<InvalidOperationException>(()=>IsolatePreExportScope.CreateOriginalInitialization(data,()=>now,foreignHost,targets,_=>{}),"second factory cannot steal bound target owner");
 Check(foreignHost.DateYmd()=="20261015","pre-adoption rejection leaves caller host live");
 Check(scope.InspectOriginalInitialization().Finished&&targets.Inspect().Count==8,"foreign adoption failure preserves original live owner");
}
scope.Dispose();
Reject<ObjectDisposedException>(()=>scope.InspectOriginalInitialization(),"disposed center cannot expose lifecycle receipt");
Reject<ObjectDisposedException>(()=>targets.Inspect(),"normal disposal retires targets");
Reject<ObjectDisposedException>(()=>host.DateYmd(),"normal disposal retires phase host");
Console.WriteLine($"FINALPASS {checks} original four-module initialization checks; no game handlers or midnight consumer claim");
