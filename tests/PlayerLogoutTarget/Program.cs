using Jianxia2.BusinessScripts;
using Recovered.GS.Configuration;
string data=Path.GetFullPath(args.Single());int checks=0;
void Check(bool v,string label){if(!v)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
var root=new VerifiedPlayerLogoutEntries(Path.Combine(data,"playerlogout-root"));
var kf=new VerifiedKuafuNvnEntries(Path.Combine(data,"kuafu-nvn"));
var offline=new VerifiedOfflineLiveEntries(Path.Combine(data,"offlinelive"));
var yp=new VerifiedYpServerStartEntries(Path.Combine(data,"yp-server-start"));
var common=new New_FixedConstructionSources(Path.Combine(data,"autoexec-prefix"),data,Path.Combine(data,"autoexec-tail"),Path.Combine(data,"globalfunctions/globalfunctions.lua"));
var reads=new List<string>();
byte[] Read(string path)
{
 Console.WriteLine("READ "+path);reads.Add(path);
 if(root.Contains(path))return root.Read(path);
 if(kf.Contains(path))return kf.Read(path);
 if(offline.Contains(path))return offline.Read(path);
 if(yp.Contains(path))return yp.Read(path);
 try{return VerifiedTongFeastDependencyEntries.Read(Path.Combine(data,"tong-feast-leaves"),path);}catch(NotSupportedException){}
 try{return VerifiedLogoutDependencyEntries.Read(Path.Combine(data,"logout-leaves"),path);}catch(NotSupportedException){}
 try{return VerifiedEquipShopEntries.Read(Path.Combine(data,"equip-shop"),path);}catch(NotSupportedException){}
 return common.Read(path);
}
using var globals=new New_FreshTaskGlobalValues();
using var ini=new New_VnChangeIniCache(Path.Combine(data,"ini"));
using var tabs=new New_GTaskTabFileCache(Path.Combine(data,"gtask"));
using var context=new New_InitializationWithoutPlayerContext();
New_FixedLuaModuleLoader Create()
{
 var vm=new New_FixedLuaModuleLoader(Read,globals);
 vm.EnableVerifiedIni(ini);vm.EnableVerifiedTabFile(tabs);vm.EnableInitializationWithoutPlayer(context);vm.EnableVerifiedMkTime();
 return vm;
}
using var targets=new New_IsolateExternalVmTargets(Create);
var receipt=targets.Prepare(VerifiedPlayerLogoutEntries.ModulePath);
Check(receipt.Module>0&&receipt.Functions.SequenceEqual(new[]{"handle_event"}),"complete original logout root captured by actual target owner");
Check(targets.Inspect().Single().Vm==receipt.Vm,"stable target VM/function identity");
Check(reads.Contains(@"\script\online\tong_feast\tf_head.lua")&&reads.Contains(@"\script\missions\nvn\3v3\finals.lua"),"actual tong and final dependency branches constructed");
Check(reads.Contains(@"\script\lib\bitlib.lua")&&reads.Contains(@"\script\missions\kuafu_battle\kf_head.lua"),"verified uploaded original dependencies consumed");
try{targets.Bind(Guid.NewGuid());throw new Exception("incomplete set bound");}catch(InvalidOperationException){checks++;}
targets.Dispose();try{targets.Inspect();throw new Exception("retired owner accepted");}catch(ObjectDisposedException){checks++;}
// Synthetic assertions exercise the actual date bridge; original logout bodies
// above are only constructed, never invoked for this test.
foreach(var item in new[]{("1999-12-31T23:30:47Z",0,"19991231","991231"),("1999-12-31T23:30:47Z",2,"20000101","000101"),("2099-12-31T23:30:47Z",2,"21000101","000101")})
{
 var zone=TimeZoneInfo.CreateCustomTimeZone("fixture"+item.Item2,TimeSpan.FromHours(item.Item2),"fixture","fixture");
 string probe="assert(date(\"%Y%m%d\")==\""+item.Item3+"\"); assert(date(\"%y%m%d\")==\""+item.Item4+"\"); assert(date(\"%S\")==\"47\"); function verified() end";
 using var dateVm=new New_FixedLuaModuleLoader(_=>System.Text.Encoding.ASCII.GetBytes(probe),globals,new FixedClock(DateTimeOffset.Parse(item.Item1,System.Globalization.CultureInfo.InvariantCulture)),zone);
 int module=dateVm.Load(@"\fixture\date.lua");dateVm.ValidateFunction(dateVm.CaptureFunction(module,"verified"));Check(true,"actual date formats "+item.Item3+" / "+item.Item4);
}
// Exercise the original top-level 2015 reward-date condition, including %w and
// the real shared GetGlbValue provider, without calling any logout handler.
using(var historicTargets=new New_IsolateExternalVmTargets(()=>
{
 var vm=new New_FixedLuaModuleLoader(Read,globals,new FixedClock(DateTimeOffset.Parse("2015-07-12T12:34:07Z")),TimeZoneInfo.Utc);
 vm.EnableVerifiedIni(ini);vm.EnableVerifiedTabFile(tabs);vm.EnableInitializationWithoutPlayer(context);vm.EnableVerifiedMkTime();
 return vm;
}))
{
 var historic=historicTargets.Prepare(VerifiedPlayerLogoutEntries.ModulePath);
 Check(historic.Functions.SequenceEqual(new[]{"handle_event"}),"actual 2015 active reward condition constructs complete root");
}
using(var weekVm=new New_FixedLuaModuleLoader(_=>System.Text.Encoding.ASCII.GetBytes("assert(date(\"%w\")==\"0\"); assert(date(\"%S\")==\"07\"); function verified() end"),globals,new FixedClock(DateTimeOffset.Parse("2015-07-12T12:34:07Z")),TimeZoneInfo.Utc))
{
 int m=weekVm.Load(@"\fixture\weekday.lua");weekVm.ValidateFunction(weekVm.CaptureFunction(m,"verified"));Check(true,"actual Sunday zero and padded second seven");
}
Console.WriteLine($"PASS {checks} actual complete logout target preparation checks; no registration or logout execution");

sealed class FixedClock(DateTimeOffset instant):TimeProvider { public override DateTimeOffset GetUtcNow()=>instant; }
