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

// Actual owned CalendarStage consumer candidate; no SDK result yet.
int clockReads=0,consoleCalls=0,logCalls=0;bool failConsole=false,probeReentry=false,reentryRejected=false,disposeRejected=false;
New_DefinitionsCalendarStage? liveStage=null;
IsolatePreExportScope? liveScope=null;
using var targets=Prepare();
string runtime=Path.Combine(temporary,Guid.NewGuid().ToString());
var host=new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),runtime,_=>{},(_,_,_)=>logCalls++,()=>{clockReads++;return now;},TimeZoneInfo.Utc);
using var scope=IsolatePreExportScope.CreateOriginalInitialization(data,()=>now,host,targets,_=>{consoleCalls++;
 if(probeReentry&&!reentryRejected){try{liveStage!.AdvanceOriginal(now);}catch(InvalidOperationException){reentryRejected=true;}}
 if(probeReentry&&!disposeRejected){try{liveScope!.Dispose();}catch(InvalidOperationException){disposeRejected=true;}}
 if(failConsole)throw new IOException("fixture actual day console failure");});
liveScope=scope;
var stage=scope.CreateOriginalCalendar(data,TimeZoneInfo.Utc,_=>1,_=>{});liveStage=stage;
long At(int day,int hour,int minute=0,int second=0)=>new DateTimeOffset(2026,10,day,hour,minute,second,TimeSpan.Zero).ToUnixTimeSeconds();
var before=scope.InspectOriginalInitialization();var watches=scope.InspectCompletion().Watches;
var references=contracts.SelectMany(c=>c.Functions.Select(f=>(c.Path,Function:f,Reference:targets.Require(before.Owner,c.Path,f)))).ToArray();
var openTimes=before.Modules.Select(m=>host.GetOpenTime(m.Path)).ToArray();
string table=Path.Combine(runtime,"isolate_online_time.txt");byte[]? fileBefore=File.Exists(table)?File.ReadAllBytes(table):null;
int reads=clockReads,prints=consoleCalls,logs=logCalls;
stage.AdvanceOriginal(At(15,0));
Check(clockReads==reads&&consoleCalls==prints&&logCalls==logs,"same-date original early return has no date or log callbacks");
Check(scope.InspectOriginalInitialization().TodayDate==before.TodayDate,"same-date keeps source today");
var sameDay=scope.InspectOriginalDayLifecycle();
Check(sameDay.RetainedLoads==0&&sameDay.DailyCalls==0&&sameDay.OptionalLookups==0,"actual same-input source skips retained lifecycle callbacks");
var acceptedCalendar=stage.Inspect();var acceptedStats=scope.Inspect().Statistics;
Reject<NotSupportedException>(()=>stage.AdvanceOriginal(At(14,23,59,59)),"backward saved time rejected before mutation");
Reject<NotSupportedException>(()=>stage.AdvanceOriginal(At(16,1)),"skipped-midnight date change rejected before mutation");
Reject<ArgumentOutOfRangeException>(()=>stage.AdvanceOriginal(long.MaxValue),"unrepresentable saved time rejected before mutation");
Check(stage.Inspect()==acceptedCalendar&&scope.Inspect().Statistics==acceptedStats,"preflight rejections preserve live stage and source statistics");
stage.AdvanceOriginal(At(15,23,59,59));
now=At(17,0);probeReentry=true;
stage.AdvanceOriginal(At(16,0));
var after=scope.InspectOriginalInitialization();
Check(reentryRejected,"actual source console cannot recursively advance active calendar");
Check(disposeRejected&&scope.InspectOriginalInitialization().Finished,"actual source console cannot dispose active lifecycle owner");
probeReentry=false;
var day=scope.InspectOriginalDayLifecycle();
Check(day.TodayDate==20261017&&day.EventTodayDate==20261017,"actual source center and EventImpl fresh dates agree");
Check(day.RetainedLoads==4&&day.DailyCalls==4&&day.OptionalLookups==4,"four real retained registrations daily calls and absent optional lookups");
Check(day.LoadDates.SequenceEqual(before.LoadDates),"daily receipt reads unchanged actual row load dates");
Check(after.TodayDate==20261017&&stage.Inspect().Date==20261016u&&after.Finished,"new date uses fresh actual host date instead of incoming value");
Check(after.LoadAttempts==4&&after.InitializationReturns==0,"retained rows register duplicate attempts without reinitializing");
Check(after.LoadDates.SequenceEqual(before.LoadDates),"old source row load dates do not change");
Check(after.Owner==before.Owner&&after.Modules.Select(x=>x.Vm).SequenceEqual(before.Modules.Select(x=>x.Vm)),"same center and four retained VM identities");
Check(after.Modules.Select(x=>x.Path).SequenceEqual(before.Modules.Select(x=>x.Path))&&after.Modules.Count==4,"original script map prevents duplicate list rows");
Check(scope.InspectCompletion().Watches.Count==watches.Count,"no repeated step3 watch registrations");
foreach(var r in references)Check(ReferenceEquals(r.Reference,targets.Require(after.Owner,r.Path,r.Function)),"same original external function reference after date change");
Check(after.Modules.Select(m=>host.GetOpenTime(m.Path)).SequenceEqual(openTimes),"zero-begin-date source update preserves nonzero open times");
Check(fileBefore==null?!File.Exists(table):File.Exists(table)&&fileBefore.SequenceEqual(File.ReadAllBytes(table)),"unchanged open times do not rewrite persistence");
Check(clockReads>reads&&consoleCalls>prints,"actual date change consumes source clock and console");
reads=clockReads;prints=consoleCalls;logs=logCalls;
stage.AdvanceOriginal(At(16,0));
Check(clockReads==reads&&consoleCalls==prints&&logCalls==logs,"same observed second does not repeat calendar dispatch");
stage.AdvanceOriginal(At(16,23,59,59));
// calendar17 equals sourceToday17 from the drift case: actual source early return.
reads=clockReads;prints=consoleCalls;
stage.AdvanceOriginal(At(17,0));
Check(clockReads==reads&&consoleCalls==prints,"calendar catches up to stored source day through original no-read return");
stage.AdvanceOriginal(At(17,23,59,59));
now=At(19,0);failConsole=true;
Reject<InvalidOperationException>(()=>stage.AdvanceOriginal(At(18,0)),"actual final day console failure retires owner");
Reject<ObjectDisposedException>(()=>scope.InspectOriginalInitialization(),"failed day cannot expose valid source receipt");
Reject<ObjectDisposedException>(()=>targets.Inspect(),"failed day retires all adopted target VMs");
Reject<ObjectDisposedException>(()=>stage.Inspect(),"failed day retires calendar state inspection");
Reject<ObjectDisposedException>(()=>stage.AdvanceOriginal(At(18,0,0,1)),"failed day cannot resume calendar advance");
Reject<ObjectDisposedException>(()=>host.DateYmd(),"failed day retires owned host");
Check(fileBefore==null?!File.Exists(table):File.Exists(table)&&fileBefore.SequenceEqual(File.ReadAllBytes(table)),"failed day does not claim persistence rollback or fabricate writes");
// Actual source resets its flags before a fresh date collision is detected.
now=At(15,0);
using(var collisionTargets=Prepare())
{
 var collisionHost=new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),Path.Combine(temporary,Guid.NewGuid().ToString()),_=>{},(_,_,_)=>{},()=>now,TimeZoneInfo.Utc);
 using var collision=IsolatePreExportScope.CreateOriginalInitialization(data,()=>now,collisionHost,collisionTargets,_=>{});
 var calendar=collision.CreateOriginalCalendar(data,TimeZoneInfo.Utc,_=>1,_=>{});
 calendar.AdvanceOriginal(At(15,23,59,59));
 Reject<InvalidOperationException>(()=>calendar.AdvanceOriginal(At(16,0)),"fresh source date equal to original load date fails closed");
 Reject<ObjectDisposedException>(()=>collision.InspectOriginalInitialization(),"date collision cannot expose partially reset source owner");
 Reject<ObjectDisposedException>(()=>calendar.Inspect(),"date collision retires calendar process owner");
 Reject<ObjectDisposedException>(()=>collisionTargets.Inspect(),"date collision retires adopted external references");
}
// January1,2029 is Monday: one real crossing reaches all three original
// week/month/year zero-watch events after the returned new-day handler.
now=new DateTimeOffset(2028,12,31,23,59,59,TimeSpan.Zero).ToUnixTimeSeconds();
using(var boundaryTargets=Prepare())
{
 var boundaryHost=new IsolatePhase3Host(Path.Combine(data,"isolate_online_time.txt"),Path.Combine(temporary,Guid.NewGuid().ToString()),_=>{},(_,_,_)=>{},()=>now,TimeZoneInfo.Utc);
 using var boundary=IsolatePreExportScope.CreateOriginalInitialization(data,()=>now,boundaryHost,boundaryTargets,_=>{});
 var calendar=boundary.CreateOriginalCalendar(data,TimeZoneInfo.Utc,_=>1,_=>{});
 calendar.AdvanceOriginal(now);var prior=boundary.Inspect().Statistics;
 now++;calendar.AdvanceOriginal(now);var current=boundary.Inspect().Statistics;
 Check(calendar.Inspect().Date==20290101u&&boundary.InspectOriginalInitialization().TodayDate==20290101,"actual Monday month and year midnight reaches source new day");
 Check(current.Total==prior.Total+6&&current.Filtered==prior.Filtered+4,"native admission counts four zero-watch events; Lua time filter is separate");
 Check(boundary.InspectCompletion().Watches.Count==18,"calendar boundary does not duplicate original watches");
}
Console.WriteLine($"FINALPASS {checks} same-owner source day checks; no Host calendar activation claim");
