using System.Text;
using Jianxia2.BusinessScripts;
using Recovered.GS.Configuration;
int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
using var globals=new New_FreshTaskGlobalValues();
using var context=new New_InitializationWithoutPlayerContext();
void Execute(string code,bool player=true,New_VnChangeIniCache? ini=null)
{
 using var vm=new New_FixedLuaModuleLoader(_=>Encoding.ASCII.GetBytes(code+"\nfunction verified() end"),globals);
 if(player)vm.EnableInitializationWithoutPlayer(context);if(ini!=null)vm.EnableVerifiedIni(ini);
 int m=vm.Load(@"\fixture\construction.lua");vm.ValidateFunction(vm.CaptureFunction(m,"verified"));
}
Execute("assert(select('#',GetSex())==1 and GetSex()==nil);assert(GetSex(0)==nil and GetSex(-1)==nil);PlayerIndex=0;assert(GetSex()==nil)");Check(true,"GetSex absent/current-zero/explicit-nonpositive returns one nil");
foreach(string code in new[]{"GetSex(1)","PlayerIndex=1;GetSex()"}){bool rejected=false;try{Execute(code);}catch(InvalidOperationException e){rejected=e.Message.Contains("requires_runtime_provider");}Check(rejected,"GetSex positive requires real Player provider");}
bool absent=false;try{Execute("GetSex()",false);}catch(InvalidOperationException){absent=true;}Check(absent,"no construction owner leaves API unavailable");
using(var closed=new New_InitializationWithoutPlayerContext())using(var vm=new New_FixedLuaModuleLoader(_=>Encoding.ASCII.GetBytes("GetSex()"),globals)){vm.EnableInitializationWithoutPlayer(closed);closed.Dispose();bool rejected=false;try{vm.Load(@"\fixture\closed.lua");}catch(Exception e)when(e is InvalidOperationException or ObjectDisposedException){rejected=true;}Check(rejected,"closed construction owner rejects GetSex");}
foreach(var item in new[]{("1999-12-31T23:30:07Z",2,"01","200001"),("2015-07-12T12:34:07Z",0,"07","201507")}){
 var zone=TimeZoneInfo.CreateCustomTimeZone("fixture"+item.Item2,TimeSpan.FromHours(item.Item2),"fixture","fixture");
 string code="assert(date('%m')=='"+item.Item3+"' and date('%Y%m')=='"+item.Item4+"');function verified() end";
 using var vm=new New_FixedLuaModuleLoader(_=>Encoding.ASCII.GetBytes(code),globals,new Clock(DateTimeOffset.Parse(item.Item1)),zone);int m=vm.Load(@"\fixture\date.lua");vm.ValidateFunction(vm.CaptureFunction(m,"verified"));Check(true,"actual clock and timezone month/year-month "+item.Item4);
}
using(var ini=new New_VnChangeIniCache(args[0])){
 string path=New_VnChangeIniCache.OnlineOriginalPath;
 Check(ini.Load(path)==1&&ini.Load(path)==1&&ini.InspectReferenceCount(path)==2,"original online INI references");
 Check(Encoding.ASCII.GetString(ini.GetData(path,Encoding.ASCII.GetBytes("72"),Encoding.ASCII.GetBytes("nItemChgNum")))=="3","original online INI actual section value");
 Check(ini.Unload(path)==1&&ini.Unload(path)==1&&ini.InspectReferenceCount(path)==0,"online INI unload shared references");
 Execute("local p=[["+path+"]];assert(IniFile_Load(p)==1);assert(IniFile_GetData(p,'72','nItemChgNum')=='3');assert(IniFile_Unload(p)==1)",ini:ini);
 Check(true,"actual Lua INI bridge reads original online table");
 Check(ini.Load(@"\unverified.ini")==0,"unknown INI remains rejected");
}
foreach(int size in new[]{467133,524288}){string code="function verified() end\n--";byte[] bytes=Encoding.ASCII.GetBytes(code+new string('x',size-code.Length));using var vm=new New_FixedLuaModuleLoader(_=>bytes,globals);int m=vm.Load(@"\fixture\capacity.lua");vm.ValidateFunction(vm.CaptureFunction(m,"verified"));Check(true,"finite source capacity "+size);}
bool oversized=false;try{using var vm=new New_FixedLuaModuleLoader(_=>new byte[524289],globals);vm.Load(@"\fixture\oversized.lua");}catch(Exception e)when(e is InvalidOperationException or NotSupportedException){oversized=true;}Check(oversized,"source beyond 524288 rejected");
Console.WriteLine("PASS "+checks+" construction leaf checks; no login/logout handler executed");
sealed class Clock(DateTimeOffset now):TimeProvider{public override DateTimeOffset GetUtcNow()=>now;}
