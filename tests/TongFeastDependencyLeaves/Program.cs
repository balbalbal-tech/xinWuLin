using Recovered.GS.Configuration;
using Jianxia2.BusinessScripts;
int checks=0;
void Check(bool value,string name){if(!value)throw new Exception(name);Console.WriteLine("PASS "+name);checks++;}
string data=Path.GetFullPath(args[0]);
var common=new New_FixedConstructionSources(Path.Combine(data,"autoexec-prefix"),data,Path.Combine(data,"autoexec-tail"),Path.Combine(data,"globalfunctions/globalfunctions.lua"));
var reads=new List<string>();
byte[] Read(string path)
{
    reads.Add(path);
    try{return VerifiedTongFeastDependencyEntries.Read(Path.Combine(data,"tong-feast-leaves"),path);}
    catch(NotSupportedException){try{return VerifiedEquipShopEntries.Read(Path.Combine(data,"equip-shop"),path);}catch(NotSupportedException){return common.Read(path);}}
}
using var globals=new New_FreshTaskGlobalValues();
using var ini=new New_VnChangeIniCache(Path.Combine(data,"ini"));
using var tabs=new New_GTaskTabFileCache(Path.Combine(data,"gtask"));
using var context=new New_InitializationWithoutPlayerContext();
using var vm=new New_FixedLuaModuleLoader(Read,globals);
vm.EnableVerifiedIni(ini);vm.EnableVerifiedTabFile(tabs);vm.EnableInitializationWithoutPlayer(context);
int root=vm.Load(VerifiedTongFeastDependencyEntries.ModulePath);
foreach(string name in new[]{"tf_PlayerLogout","tf_IsOpen","tf_RemoveBuff","tf_PlayerLoginAddBuff"})
{vm.ValidateFunction(vm.CaptureFunction(root,name));Check(true,"original tf_head function captured "+name);}
string[] order={@"\script\lib\date.lua",@"\script\lib\bitlib.lua",@"\script\lib\sdb.lua",@"\script\online\tong_feast\tf_define.lua",@"\script\task_access_code_def.lua"};
Check(order.All(reads.Contains),"real original Include/Import closure consumed");
Check(reads.IndexOf(order[0])<reads.IndexOf(order[1])&&reads.IndexOf(order[1])<reads.IndexOf(order[2])&&reads.IndexOf(order[2])<reads.IndexOf(order[3]),"original date-bitlib-sdb-define execution order");
int bit=vm.Load(@"\script\lib\bitlib.lua");
foreach(string name in new[]{"getSubBit","setSubBit"}){vm.ValidateFunction(vm.CaptureFunction(bit,name));Check(true,"original bitlib function "+name);}
int date=vm.Load(@"\script\lib\date.lua");
vm.ValidateFunction(vm.CaptureFunction(date,"nDate2Date"));Check(true,"date tag/metatable top-level constructed");
Check(vm.Load(VerifiedTongFeastDependencyEntries.ModulePath)==root,"root cached identity");
try{VerifiedTongFeastDependencyEntries.Read(Path.Combine(data,"tong-feast-leaves"),@"\script\global\playerlogout.lua");throw new Exception("accepted incomplete root");}
catch(NotSupportedException){Check(true,"catalog does not replace complete logout root");}
vm.Dispose();
try{vm.CaptureFunction(root,"tf_PlayerLogout");throw new Exception("retired VM accepted");}
catch(ObjectDisposedException){Check(true,"retired VM rejects original function capture");}
Console.WriteLine($"PASS {checks} checks; real tf_head construction only; no logout/feast/relay business invocation");
