using System.Diagnostics;
using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Shared.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
using S=XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201;
using XinWuLin.All31SourceMonsters;
var config=args[0];var binding=NewGuide1206BindingInput.Compile(File.ReadAllBytes(Path.Combine(config,"ordinary-guide1206-source-deployment.v1.json")),File.ReadAllBytes(Path.Combine(config,"npc-readonly-source.v1.json.gz")),File.ReadAllBytes(Path.Combine(config,"talk-family-source-dialogue.v1.json")),File.ReadAllBytes(Path.Combine(config,"talk-kill-source-dialogue.v1.json")));
using var doc=JsonDocument.Parse(binding.DeploymentJson);var deployment=G.Deployment.Load(binding.DeploymentJson.ToArray(),binding.DeploymentIdentity,doc.RootElement.GetProperty("registrySha256").GetString()!);var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));
Console.WriteLine("DEPLOYMENT "+deployment.Sha256);
for(int index=1;index<args.Length;index++){
 var source=args[index];var clone=Path.Combine(Environment.CurrentDirectory,"clone-"+index);if(Directory.Exists(clone))throw new Exception("fresh clone required");Directory.CreateDirectory(clone);
 var before=Directory.GetFiles(source,"*.json").ToDictionary(p=>Path.GetFileName(p)!,p=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))));foreach(var p in Directory.GetFiles(source,"*.json"))File.Copy(p,Path.Combine(clone,Path.GetFileName(p)));
 var watch=Stopwatch.StartNew();using(var store=S.FreshCombatQuestStore.OpenOrdinaryGeneric(clone,policy,registry,deployment,S.OrdinaryGenericFreshCreationPolicy.CreateNamed("QingHeEr",2))){watch.Stop();var s=store.Read();Console.WriteLine(JsonSerializer.Serialize(new{source,elapsedSeconds=watch.Elapsed.TotalSeconds,s.StoreRevision,s.TotalExperience,hp=s.PlayerLife!.Hp,visits=s.GenericRoot!.Transaction.After.GuideVisits.Length}));var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Static;var type=typeof(S.FreshCombatQuestStore);var marker=type.GetField("marker",flags)!.GetValue(store)!;
 foreach(var name in new[]{"ValidatePlayerLifeHistory","ValidateLevelHistory","ValidateGenericHistory"}){object?[] inputs=name=="ValidatePlayerLifeHistory"?[clone,marker]:name=="ValidateLevelHistory"?[clone,marker,policy,registry,s,null,deployment,null]:[clone,marker,policy,registry,s,null,deployment];var timer=Stopwatch.StartNew();type.GetMethod(name,flags)!.Invoke(null,inputs);timer.Stop();Console.WriteLine(JsonSerializer.Serialize(new{validator=name,seconds=timer.Elapsed.TotalSeconds}));}}
 foreach(var p in Directory.GetFiles(source,"*.json"))if(before[Path.GetFileName(p)]!=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))))throw new Exception("source changed");foreach(var p in Directory.GetFiles(clone,"*.json"))if(before[Path.GetFileName(p)]!=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))))throw new Exception("clone safeJSON changed");Console.WriteLine("UNCHANGED "+before.Count);
}
