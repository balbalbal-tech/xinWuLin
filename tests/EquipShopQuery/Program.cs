using System.Text;
using Jianxia2.BusinessScripts;
using Recovered.GS.Configuration;
int checks=0;
void Check(bool pass,string label){if(!pass)throw new Exception(label);Console.WriteLine("PASS "+label);checks++;}
string data=Path.GetFullPath(args[0]),own=Path.Combine(data,"equip-shop");
var sources=new New_FixedConstructionSources(Path.Combine(data,"autoexec-prefix"),data,Path.Combine(data,"autoexec-tail"),Path.Combine(data,"globalfunctions/globalfunctions.lua"));
using var globals=new New_FreshTaskGlobalValues();
using var ini=new New_VnChangeIniCache(Path.Combine(data,"ini"));
using var tabs=new New_GTaskTabFileCache(Path.Combine(data,"gtask"));
using var context=new New_InitializationWithoutPlayerContext();
byte[] Read(string path){try{return VerifiedEquipShopEntries.Read(own,path);}catch(NotSupportedException){return sources.Read(path);}}
New_FixedLuaModuleLoader Create(Func<string,byte[]> reader){var vm=new New_FixedLuaModuleLoader(reader,globals);vm.EnableVerifiedIni(ini);vm.EnableVerifiedTabFile(tabs);vm.EnableInitializationWithoutPlayer(context);return vm;}
using var actual=Create(Read);
int root=actual.Load(VerifiedEquipShopEntries.ModulePath);
Check(root>0,"full original equip_shop Load");
Check(actual.ModuleCount>22,"full additional dependency graph");
Console.WriteLine($"Actual root={root}, modules={actual.ModuleCount}");
var fn=actual.CaptureFunction(root,"get_equip_pos");
Check(actual.ReadEquipPosition(fn,null)==null,"source absent argument returns nil");
foreach(int detail in new[]{0,7,15})Check(actual.ReadEquipPosition(fn,detail)==2,"source weapon interval "+detail);
foreach(var pair in new[]{(100,1),(103,0),(108,6),(112,9),(152,17),(155,20)})
    Check(actual.ReadEquipPosition(fn,pair.Item1)==pair.Item2,"actual original table "+pair.Item1);
foreach(int detail in new[]{-1,16,104,113,int.MaxValue})Check(actual.ReadEquipPosition(fn,detail)==null,"source missing key stays nil "+detail);
var weekly=actual.CaptureFunction(root,"on_weekly_clear");
try{actual.ReadEquipPosition(weekly,0);throw new Exception("wrong function accepted");}catch(InvalidOperationException){Check(true,"weekly handler cannot enter pure query");}
using(var other=Create(Read))
{
    other.Load(VerifiedEquipShopEntries.ModulePath);
    try{other.ReadEquipPosition(fn,0);throw new Exception("foreign reference accepted");}catch(InvalidOperationException){Check(true,"foreign owner reference rejects");}
}
actual.Dispose();
try{actual.ReadEquipPosition(fn,0);throw new Exception("retired query accepted");}catch(ObjectDisposedException){Check(true,"retired owner rejects");}
Console.WriteLine($"PASS {checks} actual equip-shop pure query checks; no weekly task reset");
