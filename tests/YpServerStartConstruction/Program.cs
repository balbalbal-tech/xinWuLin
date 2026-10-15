using Jianxia2.BusinessScripts;
using Recovered.GS.Configuration;
using System.Text;
using var globals=new New_FreshTaskGlobalValues();
var clock=new FixedClock(new DateTimeOffset(2026,10,15,23,59,7,TimeSpan.Zero));
using(var basic=new New_FixedLuaModuleLoader(_=>Encoding.ASCII.GetBytes("assert(date('%y%m%d')=='261015'); local ok=pcall(date,'%S'); assert(not ok)"),globals,clock,TimeZoneInfo.Utc))basic.Load(@"\test\legacy.lua");
using(var extended=new New_FixedLuaModuleLoader(_=>Encoding.ASCII.GetBytes("assert(date('%S')=='07'); assert(date('%y%m%d')=='261016'); assert(not pcall(date,'%H')); assert(not pcall(date,'%S',1)); assert(not pcall(date)); assert(not pcall(date,'%S'..string.char(0)))"),globals,clock,TimeZoneInfo.CreateCustomTimeZone("test+1",TimeSpan.FromHours(1),"test+1","test+1")))
{
    extended.EnableVerifiedLocalSeconds();extended.Load(@"\test\seconds.lua");
    try{extended.EnableVerifiedLocalSeconds();throw new Exception("late install accepted");}catch(InvalidOperationException ex)when(ex.Message=="module_seconds_install_phase"){}
}
if(args.Length!=1)throw new ArgumentException("Supply published repository root");
string data=Path.Combine(Path.GetFullPath(args[0]),"server-business","ModernLua","data","player-events");
var prior=new New_FixedConstructionSources(Path.Combine(data,"autoexec-prefix"),data,Path.Combine(data,"autoexec-tail"),Path.Combine(data,"globalfunctions","globalfunctions.lua"));
var yp=new VerifiedYpServerStartEntries(Path.Combine(data,"yp-server-start"));
using var ini=new New_VnChangeIniCache(Path.Combine(data,"ini"));
using var loader=new New_FixedLuaModuleLoader(p=>yp.Contains(p)?yp.Read(p):p is @"\script\lib\sdb.lua" or @"\script\lib\tag.lua" or @"\script\class\class.lua"?VerifiedEquipShopEntries.Read(Path.Combine(data,"equip-shop"),p):prior.Read(p),globals);
loader.EnableVerifiedIni(ini);loader.EnableVerifiedLocalSeconds();
int module=loader.Load(VerifiedYpServerStartEntries.ModulePath);
var function=loader.CaptureFunction(module,"on_server_start");loader.ValidateFunction(function);
Console.WriteLine($"PASS date finite domain/old capability/owner install; complete original YP server_start modules={loader.ModuleCount}; actual function ref captured, no handler invocation");
sealed class FixedClock(DateTimeOffset now):TimeProvider{public override DateTimeOffset GetUtcNow()=>now;}
