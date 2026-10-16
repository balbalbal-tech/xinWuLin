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

// Original eight target contracts in their source declaration order. The actual
// twelve watch insertions are a separate same-center continuation, not run here.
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
using var targets=new New_IsolateExternalVmTargets(Create);
var receipts=new List<IsolateExternalVmReceipt>();
foreach(var contract in contracts)
{
 var receipt=targets.Prepare(contract.Path);receipts.Add(receipt);
 Check(receipt.Module>0&&receipt.Path==contract.Path&&receipt.Functions.SequenceEqual(contract.Functions),"real prepared target "+contract.Path);
 if(receipts.Count==7)Reject<InvalidOperationException>(()=>targets.Bind(Guid.NewGuid()),"seven targets cannot bind");
}
var snapshot=targets.Inspect();
Check(snapshot.Count==8&&snapshot.Sum(x=>x.Functions.Count)==9,"eight actual roots / nine retained Lua functions");
Check(snapshot.Select(x=>x.Owner).Distinct().Count()==1&&snapshot.Select(x=>x.Vm).Distinct().Count()==8,"same target-set owner / eight distinct real VMs");
Check(snapshot.Select(x=>x.Path).SequenceEqual(contracts.Select(x=>x.Path)),"contract-order inspection preserved");
Check(snapshot.Zip(receipts).All(x=>x.First.Owner==x.Second.Owner&&x.First.Vm==x.Second.Vm&&x.First.Module==x.Second.Module),"stable live preparation receipts");
// Internal gate fixture only: this GUID is not a production IsolatePreExportScope.
Guid fixtureScope=Guid.NewGuid();targets.Bind(fixtureScope);
foreach(var contract in contracts)
 foreach(string function in contract.Functions)
 {
  var reference=targets.Require(fixtureScope,contract.Path,function);
  Check(reference.ModulePath==contract.Path&&reference.Function==function,"bound live function "+contract.Path+" / "+function);
 }
Reject<InvalidOperationException>(()=>targets.Require(Guid.NewGuid(),contracts[0].Path,"handle_event"),"wrong scope refused");
Reject<InvalidOperationException>(()=>targets.Bind(fixtureScope),"second binding refused");
Reject<InvalidOperationException>(()=>targets.Prepare(contracts[0].Path),"prepare after binding refused");
targets.Dispose();
Reject<ObjectDisposedException>(()=>targets.Inspect(),"retired set inspection refused");
Reject<ObjectDisposedException>(()=>targets.Require(fixtureScope,contracts[0].Path,"handle_event"),"retired set routes refused");
Console.WriteLine($"PASS {checks} actual eight-root target-set checks; internal binding only; no same-center registration or handler calls");
