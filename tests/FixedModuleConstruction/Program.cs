using Jianxia2.BusinessScripts;
using System.Text;
using Recovered.GS.Configuration;
var fixtures = new Dictionary<string,string>(StringComparer.Ordinal)
{
 [@"\test\dep.lua"]="value=17; shared={n=2}; function read() return value end; function write() value=91 end",
 [@"\test\root.lua"]="Import('\\\\test\\\\dep.lua'); assert(value==17); value=33; assert(read()==33); write(); assert(value==91); assert(shared.n==2); shared.n=4; Include('\\\\test\\\\loop.lua'); assert(loops==1)",
 [@"\test\loop.lua"]="loops=(loops or 0)+1; Include('\\\\test\\\\loop.lua')",
 [@"\test\other.lua"]="Import('\\\\test\\\\dep.lua'); assert(value==17); assert(shared.n==4)",
 [@"\test\cache.lua"]="Import('\\\\test\\\\dep.lua'); old=value; Import('\\\\test\\\\update.lua'); assert(value==old)",
 [@"\test\update.lua"]="value=99"
};
using var globals=new New_FreshTaskGlobalValues();
using(var f=new New_FixedLuaModuleLoader(p=>Encoding.ASCII.GetBytes(fixtures[p]),globals))
{f.Load(@"\test\root.lua");f.Load(@"\test\other.lua");f.Load(@"\test\cache.lua");Console.WriteLine("PASS dynamic caller/shadow/shared table/import-cache/recursive Include");}
using(var first=new New_FixedLuaModuleLoader(_=>Encoding.ASCII.GetBytes("assert(GetGlbValue(1023)==0); SetGlbValue(1023,104); SetGlbValue(0,77); assert(GetGlbValue(0)==0); assert(GetGlbValue()==0); assert(select('#',SetGlbValue(5001,9))==0)"),globals))first.Load(@"\test\global-write.lua");
using(var second=new New_FixedLuaModuleLoader(_=>Encoding.ASCII.GetBytes("assert(GetGlbValue(1023)==104); SetGlbValue(1023,0); SetGlbValue(5000,17.9); assert(GetGlbValue(5000)==17)"),globals))second.Load(@"\test\global-read.lua");
Console.WriteLine("PASS fresh shared global owner / cross-VM mutation / bounds / truncation");
var sources=new New_FixedConstructionSources(args[0],args[1],args[2],args[3]);
using var ini=new New_VnChangeIniCache(args[4]);
using var real=new New_FixedLuaModuleLoader(sources.Read,globals);
real.EnableVerifiedIni(ini);
int id=real.Load(VerifiedGlobalFunctionsEntry.ModulePath);
Console.WriteLine($"PASS complete globalfunctions construction; root={id}, modules={real.ModuleCount}; real shared global/INI providers; no handler calls");
