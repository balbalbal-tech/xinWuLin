using Jianxia2.BusinessScripts;
using Recovered.GS.Configuration;
using System.Text;
int checks=0;
void Check(bool v,string name){if(!v)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
using var globals=new New_FreshTaskGlobalValues();
string dir=Path.Combine(Path.GetTempPath(),"realm-bridge-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);
try
{
 string cfg=Path.Combine(dir,"servercfg.ini");File.WriteAllText(cfg,"[Server]\nRealmType=-17\nIsMatchRealm=true\n");
 var owner=New_ServerRealmConfiguration.Load(cfg);Check(owner.FileLoaded,"actual config owner loaded");
 const string probe="local r,m=GetRealmType(); assert(select('#',GetRealmType())==2); assert(r==-17 and m==1); function verified() end";
 using(var vm=new New_FixedLuaModuleLoader(_=>Encoding.ASCII.GetBytes(probe),globals))
 {
  if(args.Contains("old-native"))
  {
   try{vm.EnableRealmConfiguration(owner);throw new Exception("old native accepted");}
   catch(InvalidOperationException e) when(e.Message.StartsWith("module_loader_native_realm_required",StringComparison.Ordinal)){Check(true,"old native rejected with actionable reason");}
   return;
  }
  vm.EnableRealmConfiguration(owner);
  try{vm.EnableRealmConfiguration(owner);throw new Exception("duplicate install accepted");}catch(InvalidOperationException){Check(true,"duplicate provider install rejected");}
  int module=vm.Load(@"\fixture\realm.lua");vm.ValidateFunction(vm.CaptureFunction(module,"verified"));Check(true,"signed first and Boolean second values with exact return count");
 }
 using(var vm=new New_FixedLuaModuleLoader(_=>Encoding.ASCII.GetBytes("function verified() end"),globals))
 {vm.Load(@"\fixture\loaded.lua");try{vm.EnableRealmConfiguration(owner);throw new Exception("late install accepted");}catch(InvalidOperationException){Check(true,"late provider install rejected");}}
 using(var vm=new New_FixedLuaModuleLoader(_=>Encoding.ASCII.GetBytes(probe),globals))
 {try{vm.Load(@"\fixture\missing.lua");throw new Exception("missing provider accepted");}catch(InvalidOperationException){Check(true,"missing owner does not synthesize realm");}}
 foreach(int value in new[]{int.MinValue,int.MaxValue})
 {
  File.WriteAllText(cfg,"[Server]\nRealmType="+value.ToString(System.Globalization.CultureInfo.InvariantCulture)+"\nIsMatchRealm=false\n");
  var boundary=New_ServerRealmConfiguration.Load(cfg);
  string code="local r,m=GetRealmType(); assert(r=="+value.ToString(System.Globalization.CultureInfo.InvariantCulture)+" and m==0); function verified() end";
  using var vm=new New_FixedLuaModuleLoader(_=>Encoding.ASCII.GetBytes(code),globals);vm.EnableRealmConfiguration(boundary);
  int mod=vm.Load(@"\fixture\boundary.lua");vm.ValidateFunction(vm.CaptureFunction(mod,"verified"));Check(true,"signed I32 boundary "+value);
 }
 Check(owner.GetRealmType()==(-17,1),"shared owner retains its actual startup snapshot");
 Console.WriteLine($"PASS {checks} actual realm bridge checks");
}
finally{Directory.Delete(dir,true);}
