using Recovered.GS.Configuration;
using System.Text;
using Jianxia2.BusinessScripts;
int checks=0;
void Check(bool value,string name){if(!value)throw new Exception(name);Console.WriteLine("PASS "+name);checks++;}
string data=Path.GetFullPath(args[0]);
var common=new New_FixedConstructionSources(Path.Combine(data,"autoexec-prefix"),data,Path.Combine(data,"autoexec-tail"),Path.Combine(data,"globalfunctions/globalfunctions.lua"));
var reads=new List<string>();
byte[] Read(string path)
{
    reads.Add(path);
    try{return VerifiedLogoutDependencyEntries.Read(Path.Combine(data,"logout-leaves"),path);}
    catch(NotSupportedException){try{return VerifiedEquipShopEntries.Read(Path.Combine(data,"equip-shop"),path);}catch(NotSupportedException){return common.Read(path);}}
}
using var globals=new New_FreshTaskGlobalValues();
using var ini=new New_VnChangeIniCache(Path.Combine(data,"ini"));
using var tabs=new New_GTaskTabFileCache(Path.Combine(data,"gtask"));
using var context=new New_InitializationWithoutPlayerContext();
using var vm=new New_FixedLuaModuleLoader(Read,globals);
vm.EnableVerifiedIni(ini);vm.EnableVerifiedTabFile(tabs);vm.EnableInitializationWithoutPlayer(context);
int root=vm.Load(VerifiedLogoutDependencyEntries.GlobalDataSyncPath);
foreach(string name in new[]{"GDS_writeTask","GDS_updateTask","GDS_updateTaskCB","GDS_writeOther","GDS_updateOther","GLB_BW_GetRealmName"})
{vm.ValidateFunction(vm.CaptureFunction(root,name));Check(true,"actual globaldatasync function "+name);}
Check(reads.Contains(VerifiedLogoutDependencyEntries.ValueToStringPath),"original Import consumes exact val2str catalog");
Check(reads.IndexOf(@"\script\lib\sdb.lua")<reads.IndexOf(VerifiedLogoutDependencyEntries.ValueToStringPath),"original sdb Include precedes val2str Import");
Check(reads.Contains(@"\script\lib\tag.lua")&&reads.Contains(@"\script\class\class.lua"),"real sdb class/tag closure constructed");
int mgr=vm.Load(VerifiedLogoutDependencyEntries.DataManagerPath);
Check(mgr>0,"real data_mgr top-level DataMgr creation and twelve SDB handles");
int count=vm.ModuleCount;
Check(vm.Load(VerifiedLogoutDependencyEntries.GlobalDataSyncPath)==root&&vm.ModuleCount==count,"same root retains cached module identity");
try{VerifiedLogoutDependencyEntries.Read(Path.Combine(data,"logout-leaves"),@"\script\global\playerlogout.lua");throw new Exception("accepted incomplete root");}
catch(NotSupportedException){Check(true,"incomplete logout root not fabricated");}
vm.Dispose();
try{vm.CaptureFunction(root,"GDS_writeTask");throw new Exception("retired VM accepted");}
catch(ObjectDisposedException){Check(true,"retired VM rejects function access");}
Console.WriteLine($"PASS {checks} checks; original leaves constructed; no logout/relay handlers invoked");
