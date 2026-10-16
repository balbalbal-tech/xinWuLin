using Jianxia2.BusinessScripts;
using Recovered.GS.Configuration;
string data=Path.GetFullPath(args[0]);
var realm=New_ServerRealmConfiguration.Load(args[1]);
if(!realm.FileLoaded)throw new InvalidOperationException("fixture_requires_actual_realm_configuration");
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
if(args.Length==3)
{
 int missing=0;
 foreach(string path in System.Text.Json.JsonSerializer.Deserialize<string[]>(File.ReadAllText(args[2]))!)
 {try{Read(path);}catch(Exception e){Console.WriteLine("SOURCE_READER_GAP "+path+" "+e.Message);missing++;}}
 Console.WriteLine("SOURCE_READER_GAPS "+missing);if(missing!=0)Environment.ExitCode=2;return;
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
 var vm=new New_FixedLuaModuleLoader(Read,globals);
 try {
 vm.EnableVerifiedIni(ini);vm.EnableVerifiedTabFile(tabs);vm.EnableInitializationWithoutPlayer(context);vm.EnableVerifiedMkTime();vm.EnableVerifiedItemPacking();
 vm.EnableRealmConfiguration(realm);vm.EnableEventConfiguration(eventConfiguration);vm.EnableOriginalStartupFunctionLibraries(startupLibraries);
 return vm;
 }catch{vm.Dispose();throw;}
}
foreach(var item in new[]{("1999-12-31T23:30:07Z",2,"01","200001"),("2015-07-12T12:34:07Z",0,"07","201507")})
{
 var zone=TimeZoneInfo.CreateCustomTimeZone("fixture"+item.Item2,TimeSpan.FromHours(item.Item2),"fixture","fixture");
 string code="assert(date(\"%m\")==\""+item.Item3+"\"); assert(date(\"%Y%m\")==\""+item.Item4+"\"); function verified() end";
 using var vm=new New_FixedLuaModuleLoader(_=>System.Text.Encoding.ASCII.GetBytes(code),globals,new FixedClock(DateTimeOffset.Parse(item.Item1)),zone);
 int mod=vm.Load(@"\fixture\month.lua");vm.ValidateFunction(vm.CaptureFunction(mod,"verified"));Console.WriteLine("PASS actual month/year-month "+item.Item4);
}
foreach(string code in new[]{"assert(select('#',GetSex())==1 and GetSex()==nil); assert(GetSex(0)==nil and GetSex(-1)==nil); function verified() end", "PlayerIndex=0; assert(GetSex()==nil); function verified() end"})
{
 using var vm=new New_FixedLuaModuleLoader(_=>System.Text.Encoding.ASCII.GetBytes(code),globals);
 vm.EnableInitializationWithoutPlayer(context);int mod=vm.Load(@"\fixture\sex.lua");vm.ValidateFunction(vm.CaptureFunction(mod,"verified"));
}
foreach(string code in new[]{"GetSex(1)","PlayerIndex=1; GetSex()"})
{
 using var vm=new New_FixedLuaModuleLoader(_=>System.Text.Encoding.ASCII.GetBytes(code),globals);
 vm.EnableInitializationWithoutPlayer(context);bool rejected=false;
 try{vm.Load(@"\fixture\sex_positive.lua");}catch(InvalidOperationException e){rejected=e.Message.Contains("requires_runtime_provider");}
 if(!rejected)throw new Exception("getsex_positive_not_rejected");
}
Console.WriteLine("PASS GetSex exact absent-Player nil arity and positive-Player rejection");
using(var vm=new New_FixedLuaModuleLoader(_=>System.Text.Encoding.ASCII.GetBytes("assert(select('#',IncludeLib('FILESYS'))==0);assert(select('#',IncludeLib('SETTING'))==0);assert(select('#',IncludeLib())==0);assert(select('#',IncludeLib(nil))==0);assert(io==nil and os==nil);function verified() end"),globals))
{
 vm.EnableOriginalStartupFunctionLibraries(startupLibraries);int m=vm.Load(@"\fixture\startup_libraries.lua");vm.ValidateFunction(vm.CaptureFunction(m,"verified"));
}
using(var vm=new New_FixedLuaModuleLoader(_=>System.Text.Encoding.ASCII.GetBytes("IncludeLib('UNKNOWN')"),globals))
{
 vm.EnableOriginalStartupFunctionLibraries(startupLibraries);bool rejected=false;try{vm.Load(@"\fixture\unsupported_library.lua");}catch(InvalidOperationException){rejected=true;}if(!rejected)throw new Exception("unknown_library_not_rejected");
}
Console.WriteLine("PASS original empty startup registry exact zero-result misses; unknown domain rejected");
using var targets=new New_IsolateExternalVmTargets(Create);
var receipt=targets.Prepare(VerifiedPlayerLoginEntries.ModulePath);
if(receipt.Module<=0||!receipt.Functions.SequenceEqual(new[]{"handle_event"}))throw new Exception("login_function_identity");
if(targets.Inspect().Single().Vm!=receipt.Vm)throw new Exception("login_vm_identity");
try{targets.Bind(Guid.NewGuid());throw new Exception("incomplete_set_bound");}catch(InvalidOperationException){}
Console.WriteLine("PASS complete original playerloginin target constructed and function retained; no registration or handler execution");

sealed class FixedClock(DateTimeOffset instant):TimeProvider { public override DateTimeOffset GetUtcNow()=>instant; }
