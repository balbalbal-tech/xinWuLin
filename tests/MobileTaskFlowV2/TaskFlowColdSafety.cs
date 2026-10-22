using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;
internal static class TaskFlowColdSafety
{
 internal static int Run(BusinessServerOptions options,StarterStoryMobileV2Catalog catalog,string output,DateTimeOffset now,bool production)
 {
  int count=0;
  void Check(bool yes,string label){if(!yes)throw new Exception(label);count++;Console.WriteLine("PASS "+label);}
  Dictionary<string,string> Hashes(string path)=>Directory.GetFiles(path).Where(x=>!x.EndsWith(".lock")).ToDictionary(x=>x,x=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(x))));
  string Copy(string name,string source="rewarded-v2") {var p=Path.Combine(output,name);Directory.CreateDirectory(p);foreach(var f in Directory.GetFiles(Path.Combine(output,source)))File.Copy(f,Path.Combine(p,Path.GetFileName(f)));return p;}
  void Reject(string path,string label,Action<JsonNode>? change=null,bool v1=false)
  {
   string file=Path.Combine(path,"business-world.json");if(change is not null){var node=JsonNode.Parse(File.ReadAllText(file))!;change(node);File.WriteAllText(file,node.ToJsonString());}
   var hashes=Hashes(path);var selected=options with{SaveDirectory=path,MobileBootstrap=v1?options.MobileBootstrap! with{TaskFlowVersion=0}:options.MobileBootstrap};
   bool rejected=false;var clock=new TestClock();clock.SetUtc(now);
   try{var host=production||v1?new BusinessServer(selected,clock):new BusinessServer(selected,clock,catalog);host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
   catch(Exception e)when(e is InvalidDataException or JsonException){rejected=true;}
   Check(rejected,label);Check(hashes.All(x=>File.Exists(x.Key)&&x.Value==Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(x.Key))))&&Hashes(path).Count==hashes.Count,label+" preserves all original save bytes");
  }
  JsonNode Player(JsonNode n)=>n["AdventurePlayers"]!.AsObject().First().Value!;
  Reject(Copy("bad-exp"),"cold reject changed EXP",n=>Player(n)["Experience"]=999);
  Reject(Copy("bad-award"),"cold reject unsupported receipt37",n=>Player(n)["MobileTaskFlow"]!["Receipts"]![1]!["ExperienceAward"]=37);
  Reject(Copy("bad-world-identity"),"cold reject untrusted catalog world",n=>n["MobileTaskFlowWorld"]!["CatalogIdentity"]=new string('f',64));
  Reject(Copy("bad-player-identity"),"cold reject untrusted receipt catalog",n=>Player(n)["MobileTaskFlow"]!["CatalogIdentity"]=new string('f',64));
  Reject(Copy("v1-host-v2-save"),"new Host v1 cannot read v2 world",v1:true);
  string v1Path=Path.Combine(output,"v1-zero-role");MobileBootstrapLaunch.PrepareSaveDirectory(v1Path,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
  using(var old=new BusinessStore(v1Path)){}
  var v1Bytes=File.ReadAllBytes(Path.Combine(v1Path,"business-world.json"));
  Check(!System.Text.Encoding.UTF8.GetString(v1Bytes).Contains("MobileTaskFlow")&&JsonNode.Parse(v1Bytes)!["Version"]!.GetValue<int>()==1,"v1 serialization omits v2 fields and retains global version1");
  Reject(v1Path,"existing v1 zero-role world not auto-migrated");
  foreach(var pair in new[]{("basic",options.MobileBootstrap! with{EnableCombatBasicAttack=true,EnableCombatPractice=true}),("practice",options.MobileBootstrap! with{EnableCombatPractice=true})})
  {
   string p=Path.Combine(output,"unsupported-profile-"+pair.Item1);bool rejected=false;
   try{var h=new BusinessServer(options with{SaveDirectory=p,MobileBootstrap=pair.Item2});h.DisposeAsync().AsTask().GetAwaiter().GetResult();}
   catch(InvalidDataException e)when(e.Message=="mobile_task_v2_profile_combination_unsupported"){rejected=true;}
   Check(rejected&&!Directory.Exists(p),"task2+"+pair.Item1+" startup refused before creating directory");
  }
  return count;
 }
}
