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
const string table=@"\settings\gtask\gtask_main.txt";
const string fixture="""
assert(select('#',TabFile_Load())==0 and select('#',TabFile_Unload())==0)
assert(TabFile_GetRowCount()==0 and TabFile_GetColCount()==0)
assert(TabFile_GetData()=='' and TabFile_GetData('missing',{}, {}, 'ignored', 1)=='')
assert(TabFile_Load('missing')==0 and TabFile_Unload('missing')==0)
local p='\\settings\\gtask\\gtask_main.txt'
assert(TabFile_Load(p)==1)
assert(TabFile_GetRowCount(p)>0 and TabFile_GetColCount(p)>0)
assert(TabFile_GetData(p,1,'1')==TabFile_GetData(p,1,1))
assert(TabFile_GetData(p,0,0,'fallback')=='fallback')
assert(TabFile_Unload(p)==1 and TabFile_Unload(p)==0)
function fixture_ready() end
""";
using(var vm=Create(p=>p==@"\checks\tab.lua"?Encoding.ASCII.GetBytes(fixture):Read(p))){int id=vm.Load(@"\checks\tab.lua");vm.ValidateFunction(vm.CaptureFunction(id,"fixture_ready"));Check(tabs.InspectReferenceCount(table)==0,"actual TabFile wrapper arity/lookup/numeric-string/default/refcount");}
using var actual=Create(Read);
int root=actual.Load(VerifiedEquipShopEntries.ModulePath);
Check(root>0,"full original equip_shop Load");
Check(actual.ModuleCount>22,"full additional dependency graph");
Console.WriteLine($"Actual root={root}, modules={actual.ModuleCount}");
var fn=actual.CaptureFunction(root,"on_weekly_clear");actual.ValidateFunction(fn);
Check(fn.ModulePath==VerifiedEquipShopEntries.ModulePath&&fn.Function=="on_weekly_clear","actual source handler reference");
foreach (string name in new[]{"main","condition","prize","dialog","tsdl"})
    Check(tabs.InspectReferenceCount(@"\settings\gtask\gtask_"+name+".txt")>0,"original gtask_head real load: "+name);
int references=tabs.InspectReferenceCount(table);
actual.Dispose();
Check(tabs.InspectReferenceCount(table)==references,"VM disposal preserves shared cache ownership");
try{actual.ValidateFunction(fn);throw new Exception("retired reference accepted");}catch(ObjectDisposedException){Check(true,"retired VM reference rejects");}
Console.WriteLine($"PASS {checks} checks; graph modules observed during construction; no handler invocation");
