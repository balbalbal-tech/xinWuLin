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

long At(int day,int hour,int minute=0,int second=0)=>new DateTimeOffset(2026,10,day,hour,minute,second,TimeSpan.Zero).ToUnixTimeSeconds();
using(var incomplete=Ready())
 Reject<InvalidOperationException>(()=>incomplete.CreateDaytimeCalendar(data,TimeZoneInfo.Utc,_=>0,_=>{}),"requires actual completed owner");
using var scope=Ready();using var targets=Prepare();scope.CompleteOldSysModule(targets);
int logs=0,shown=0;bool reentryBlocked=false;
New_DefinitionsCalendarStage? stage=null;
stage=scope.CreateDaytimeCalendar(data,TimeZoneInfo.Utc,_=>{logs++;try{stage!.AdvanceDaytime(At(15,5));}catch(InvalidOperationException){reentryBlocked=true;}return 1;},_=>shown++);
Reject<InvalidOperationException>(()=>scope.CreateDaytimeCalendar(data,TimeZoneInfo.Utc,_=>0,_=>{}),"one process calendar per actual owner");
var initialStats=scope.Inspect().Statistics;
Reject<NotSupportedException>(()=>stage.AdvanceDaytime(At(14,0)),"first midnight rejected");
Check(stage.Inspect()==(0u,0u,0u)&&scope.Inspect().Statistics==initialStats&&logs==0,"first rejection leaves calendar date statistics logs untouched");
stage.AdvanceDaytime(At(15,4,59,58));
Check(stage.Inspect()==(45958u,0u,1u),"real source progression from saved full time");
var firstStats=scope.Inspect().Statistics;
Check(firstStats.Total==initialStats.Total+2&&firstStats.Filtered==initialStats.Filtered+1&&logs==0&&shown==0,"actual zero-watch tick plus nonmatching real time filter");
stage.AdvanceDaytime(At(15,4,59,58));
Check(stage.Inspect().TickChanges==1&&scope.Inspect().Statistics==firstStats,"same observed second no dispatch");
stage.AdvanceDaytime(At(15,4,59,59));stage.AdvanceDaytime(At(15,5));
Check(logs>0&&shown==1&&reentryBlocked,"actual five-hour same-center handler shows event and isolate; reentry refused");
for(int second=1;second<=57;second++)stage.AdvanceDaytime(At(15,5,0,second));
Check(stage.Inspect()==(50057u,0u,60u),"sixty observed second changes retained source count");
var sixty=scope.Inspect().Statistics;
Check(sixty.Total==initialStats.Total+63&&sixty.Filtered==initialStats.Filtered+61,"tick-minute actual zero-watch filtered statistics");
stage.AdvanceDaytime(At(15,5,1));
Check(shown==1,"real nonmatching next-minute filter does not force five-hour handler");
var before=stage.Inspect();var beforeStats=scope.Inspect().Statistics;int beforeLogs=logs;
Reject<NotSupportedException>(()=>stage.AdvanceDaytime(At(16,1)),"cross-day jump to one rejected");
Reject<NotSupportedException>(()=>stage.AdvanceDaytime(At(15,0)),"midnight rejected after accepted progress");
Reject<NotSupportedException>(()=>stage.AdvanceDaytime(At(15,4)),"backward observation rejected");
Reject<ArgumentOutOfRangeException>(()=>stage.AdvanceDaytime(long.MaxValue),"unrepresentable full time rejected");
Check(stage.Inspect()==before&&scope.Inspect().Statistics==beforeStats&&logs==beforeLogs,"all input refusals preserve source and persistent effects");
stage.AdvanceDaytime(At(15,5,1,1));
Check(stage.Inspect().TickChanges==62,"valid same-date continuation survives rejected input");
targets.Dispose();
Reject<ObjectDisposedException>(()=>stage.AdvanceDaytime(At(15,5,1,2)),"retired target owner invalidates advance before mutation");
Reject<ObjectDisposedException>(()=>stage.Inspect(),"retired target owner invalidates calendar inspection");
using(var zoned=Ready())
using(var zonedTargets=Prepare())
{
 zoned.CompleteOldSysModule(zonedTargets);
 var zone=TimeZoneInfo.CreateCustomTimeZone("fixture-plus-eight",TimeSpan.FromHours(8),"fixture-plus-eight","fixture-plus-eight");
 var calendar=zoned.CreateDaytimeCalendar(data,zone,_=>1,_=>{});
 Reject<ArgumentOutOfRangeException>(()=>calendar.AdvanceDaytime(DateTimeOffset.MaxValue.ToUnixTimeSeconds()),"timezone overflow rejects rather than clamps before first date binding");
 long utc=new DateTimeOffset(1999,12,31,16,0,0,TimeSpan.Zero).ToUnixTimeSeconds();
 Reject<NotSupportedException>(()=>calendar.AdvanceDaytime(utc),"explicit timezone midnight rejects before admission");
 calendar.AdvanceDaytime(utc+3600);
 Check(calendar.Inspect()==(10000u,0u,1u),"same full input timezone projects actual year boundary without resampling");
 Reject<NotSupportedException>(()=>calendar.AdvanceDaytime(utc+25*3600),"timezone-local date transition refused");
}
using(var faulted=Ready())
using(var faultedTargets=Prepare())
{
 faulted.CompleteOldSysModule(faultedTargets);
 var calendar=faulted.CreateDaytimeCalendar(data,TimeZoneInfo.Utc,_=>throw new IOException("controlled actual calendar log failure"),_=>{});
 Reject<InvalidOperationException>(()=>calendar.AdvanceDaytime(At(15,5)),"actual matched handler logger failure propagates");
 Reject<ObjectDisposedException>(()=>faulted.Inspect(),"runtime failure retires entire scope");
 Reject<ObjectDisposedException>(()=>faultedTargets.Inspect(),"runtime failure retires owned targets");
 Reject<ObjectDisposedException>(()=>calendar.Inspect(),"partially advanced private process state cannot escape or be reused");
}
using(var faultedStatistics=Ready())
using(var statisticsTargets=Prepare())
{
 faultedStatistics.CompleteOldSysModule(statisticsTargets);
 int normalLogCalls=0;
 var calendar=faultedStatistics.CreateDaytimeCalendar(data,TimeZoneInfo.Utc,_=>{normalLogCalls++;return 1;},_=>throw new IOException("controlled statistics sink failure"));
 Reject<InvalidOperationException>(()=>calendar.AdvanceDaytime(At(15,5)),"statistics sink failure cannot be hidden by successful target-error logger");
 Check(normalLogCalls>0,"ordinary logger remained usable during statistics failure");
 Reject<ObjectDisposedException>(()=>faultedStatistics.Inspect(),"statistics provider failure retires scope");
 Reject<ObjectDisposedException>(()=>statisticsTargets.Inspect(),"statistics provider failure retires actual targets");
}
Console.WriteLine($"PASS {checks} real completed-scope daytime calendar checks; no Host schedule or midnight dispatch");
