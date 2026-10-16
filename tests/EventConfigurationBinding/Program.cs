using Jianxia2.BusinessScripts;
using Recovered.GS.Configuration;
using System.Text;
string resource=Path.GetFullPath(args[0]);int checks=0;
void Check(bool result,string label){if(!result)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject<T>(Action action,string label) where T:Exception
{try{action();throw new Exception("accepted "+label);}catch(T){Check(true,label);}}
var configuration=New_FixedEventConfiguration.LoadFixed(resource);
if(args.Length==2&&args[1]=="--expect-old-native")
{
 using var oldGlobals=new New_FreshTaskGlobalValues();
 using var oldLoader=new New_FixedLuaModuleLoader(_=>Encoding.ASCII.GetBytes("function unused() end"),oldGlobals);
 try{oldLoader.EnableEventConfiguration(configuration);throw new Exception("old native admitted");}
 catch(InvalidOperationException error) when(error.Message.StartsWith("module_loader_native_event_configuration_required",StringComparison.Ordinal))
 {Console.WriteLine("PASS old native actionable capability rejection");}
 return;
}

Check(configuration.Count==168,"count from exact original table");
Check(Enumerable.Range(1,configuration.Count).All(i=>configuration.GetOpen(i)==0),"all actual 168 source Open cells closed");
Check(configuration.GetOpen(0)==0&&configuration.GetOpen(-1)==0&&configuration.GetOpen(169)==0,"source invalid-index Lua zero");
string temp=Path.Combine(Path.GetTempPath(),"event-config-"+Guid.NewGuid().ToString("N"));
try
{
 byte[] raw=File.ReadAllBytes(resource);raw[raw.Length-1]^=1;File.WriteAllBytes(temp,raw);
 Reject<InvalidDataException>(()=>New_FixedEventConfiguration.LoadFixed(temp),"wrong source refused");
}
finally{if(File.Exists(temp))File.Delete(temp);}
using var globals=new New_FreshTaskGlobalValues();
byte[] code=Encoding.ASCII.GetBytes("""
assert(GetEventCount()==168 and GetEventCount(99)==168)
assert(select('#',GetEventOpen())==0)
for i=1,GetEventCount() do assert(GetEventOpen(i)==0) end
for _,i in ipairs({0,-1,169,1.9,'2.9',true,{},1e100,-1e100}) do assert(GetEventOpen(i)==0) end
assert(GetEventOpen(nil)==0 and GetEventOpen(0/0)==0)
assert(GetEventOpen(1,2)==0)
assert(GetEventStartDate==nil and GetEventEndDate==nil)
function actual_reference() end
""");
using(var loader=new New_FixedLuaModuleLoader(_=>code,globals))
{
 loader.EnableEventConfiguration(configuration);
 Reject<InvalidOperationException>(()=>loader.EnableEventConfiguration(configuration),"duplicate binding refused");
 int module=loader.Load(@"\fixture\event-configuration.lua");
 loader.ValidateFunction(loader.CaptureFunction(module,"actual_reference"));Check(true,"actual Lua count/open conversions and returns");
 Reject<InvalidOperationException>(()=>loader.EnableEventConfiguration(configuration),"late install refused");
}
using(var second=new New_FixedLuaModuleLoader(_=>code,globals))
{second.EnableEventConfiguration(configuration);second.Load(@"\fixture\shared-event-configuration.lua");Check(true,"immutable actual owner reused by a second VM");}
using(var absent=new New_FixedLuaModuleLoader(_=>Encoding.ASCII.GetBytes("GetEventCount()"),globals))
{Reject<InvalidOperationException>(()=>absent.Load(@"\fixture\missing-event-owner.lua"),"missing owner actual call refused");}
Console.WriteLine($"PASS {checks} event configuration checks; no event handlers executed");
