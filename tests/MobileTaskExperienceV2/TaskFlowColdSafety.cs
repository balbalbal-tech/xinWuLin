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
   var hashes=Hashes(path);var selected=options with{SaveDirectory=path,MobileBootstrap=v1?options.MobileBootstrap! with{TaskFlowVersion=0,TaskExperienceRulesVersion=1}:options.MobileBootstrap};
   bool rejected=false;var clock=new TestClock();clock.SetUtc(now);
   try{var host=production||v1?new BusinessServer(selected,clock):new BusinessServer(selected,clock,catalog);host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
   catch(Exception e)when(e is InvalidDataException or JsonException){rejected=true;}
   Check(rejected,label);Check(hashes.All(x=>File.Exists(x.Key)&&x.Value==Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(x.Key))))&&Hashes(path).Count==hashes.Count,label+" preserves all original save bytes");
  }
  string legacyPath=Copy("rules-default-or-wrong");var legacyHashes=Hashes(legacyPath);
  var legacyCatalog=new StarterStoryMobileV2Catalog(catalog.Story,catalog.SourceIdentity,catalog.Storage,catalog.ActiveSlots,1);
  foreach(int rule in new[]{1,0,3}){
   bool rejected=false;
   try{var candidate=new BusinessServer(options with{SaveDirectory=legacyPath,MobileBootstrap=options.MobileBootstrap! with{TaskExperienceRulesVersion=rule}},new TestClock(),rule==1?legacyCatalog:catalog);candidate.DisposeAsync().AsTask().GetAwaiter().GetResult();}
   catch(InvalidDataException){rejected=true;}
   Check(rejected&&legacyHashes.All(x=>x.Value==Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(x.Key)))),"missing/legacy/unknown experience rules rejected before save mutation "+rule);
  }
  if(!production){
   var definitions=catalog.Story.Definitions.ToDictionary(x=>x.Key,x=>x.Value);var definition=definitions[262];
   var actions=(StarterStoryActionRules)typeof(StarterStoryActionRules).GetConstructors(System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Single().Invoke(new object[]{definition.Actions!.Accept.ToArray(),definition.Actions.Finish.Select(a=>a.Kind==StarterStoryActionKind.Experience?a with{Amount=40}:a).ToArray()});
   definitions[262]=definition with{Actions=actions};
   var story=(StarterStoryCatalog)typeof(StarterStoryCatalog).GetConstructors(System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Single().Invoke(new object?[]{definitions,null,null,null});
   var wrongBudget=new StarterStoryMobileV2Catalog(story,catalog.SourceIdentity,catalog.Storage,catalog.ActiveSlots,2);
   string wrongPath=Copy("wrong-budget-and-forged-identities");string file=Path.Combine(wrongPath,"business-world.json");
   var node=JsonNode.Parse(File.ReadAllText(file))!;node["MobileTaskFlowWorld"]!["CatalogIdentity"]=wrongBudget.Identity;node["AdventurePlayers"]!.AsObject().First().Value!["MobileTaskFlow"]!["CatalogIdentity"]=wrongBudget.Identity;File.WriteAllText(file,node.ToJsonString());
   var before=Hashes(wrongPath);bool rejected=false;
   try{var candidate=new BusinessServer(options with{SaveDirectory=wrongPath},new TestClock(),wrongBudget);candidate.DisposeAsync().AsTask().GetAwaiter().GetResult();}catch(InvalidDataException){rejected=true;}
   Check(rejected&&before.All(x=>x.Value==Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(x.Key)))),"altered trusted reward budget plus forged identities cannot reinterpret37 receipt");
  }
  string frozenWorld=Environment.GetEnvironmentVariable("FROZEN261_TASK_WORLD")??throw new Exception("frozen261 task world required");
  string historical=Path.Combine(output,"actual-frozen261-history");Directory.CreateDirectory(historical);foreach(var f in Directory.GetFiles(frozenWorld).Where(x=>!x.EndsWith(".lock")))File.Copy(f,Path.Combine(historical,Path.GetFileName(f)));
  var historicalHashes=Hashes(historical);bool reinterpretationRejected=false;
  try{var candidate=new BusinessServer(options with{SaveDirectory=historical},new TestClock());candidate.DisposeAsync().AsTask().GetAwaiter().GetResult();}catch(InvalidDataException){reinterpretationRejected=true;}
  Check(reinterpretationRejected&&historicalHashes.All(x=>x.Value==Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(x.Key)))),"new rules cannot reinterpret actual frozen261 legacy world or write it");
  var legacyOptions=options with{SaveDirectory=historical,MobileBootstrap=options.MobileBootstrap! with{TaskExperienceRulesVersion=1}};
  var legacyHost=new BusinessServer(legacyOptions,new TestClock());
  Check(legacyHost.Store.State.AdventurePlayers.Values.Single().Experience==10,"new Host rule1 still reads actual frozen261 earned10 archive");legacyHost.DisposeAsync().AsTask().GetAwaiter().GetResult();
  JsonNode Player(JsonNode n)=>n["AdventurePlayers"]!.AsObject().First().Value!;
  Reject(Copy("bad-exp"),"cold reject changed EXP",n=>Player(n)["Experience"]=999);
  Reject(Copy("bad-award"),"cold reject forged first receipt37",n=>Player(n)["MobileTaskFlow"]!["Receipts"]![1]!["ExperienceAward"]=37);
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
