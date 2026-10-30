using System.Diagnostics;
using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Shared.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
using S=XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201;
using XinWuLin.All31SourceMonsters;
string config=Path.GetFullPath(args[0]),source=Path.GetFullPath(args[1]),clone=Path.GetFullPath(args[2]);if(Directory.Exists(clone))throw new Exception("fresh clone required");Directory.CreateDirectory(clone);
string Sha(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))).ToLowerInvariant();
var baseline=Directory.GetFiles(source,"*.json").ToDictionary(p=>Path.GetFileName(p)!,p=>Sha(p));foreach(var p in Directory.GetFiles(source,"*.json"))File.Copy(p,Path.Combine(clone,Path.GetFileName(p)));
var binding=NewGuide1206BindingInput.Compile(File.ReadAllBytes(Path.Combine(config,"ordinary-guide1206-source-deployment.v1.json")),File.ReadAllBytes(Path.Combine(config,"npc-readonly-source.v1.json.gz")),File.ReadAllBytes(Path.Combine(config,"talk-family-source-dialogue.v1.json")),File.ReadAllBytes(Path.Combine(config,"talk-kill-source-dialogue.v1.json")));
using var doc=JsonDocument.Parse(binding.DeploymentJson);var deployment=G.Deployment.Load(binding.DeploymentJson.ToArray(),binding.DeploymentIdentity,doc.RootElement.GetProperty("registrySha256").GetString()!);var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));
var dll=typeof(S.FreshCombatQuestStore).Assembly.Location;var rounds=new List<object>();
for(int round=1;round<=2;round++)
{
 var watch=Stopwatch.StartNew();using var store=S.FreshCombatQuestStore.OpenOrdinaryGeneric(clone,policy,registry,deployment,S.OrdinaryGenericFreshCreationPolicy.CreateNamed("QingHeEr",2));watch.Stop();var s=store.Read();
 if(s.StoreRevision!=297||s.TotalExperience!=920||s.PlayerLife?.Hp!=50||s.GenericRoot?.Transaction.After.GuideVisits.Length!=1)throw new Exception("baseline state mismatch");
 var row=new{round,elapsedSeconds=watch.Elapsed.TotalSeconds,s.StoreRevision,s.AggregateSha256,s.TotalExperience,hp=s.PlayerLife.Hp,visits=s.GenericRoot.Transaction.After.GuideVisits.Length};rounds.Add(row);Console.WriteLine(JsonSerializer.Serialize(row));
}
foreach(var p in Directory.GetFiles(source,"*.json"))if(baseline[Path.GetFileName(p)]!=Sha(p))throw new Exception("original safeJSON changed");foreach(var p in Directory.GetFiles(clone,"*.json"))if(baseline[Path.GetFileName(p)]!=Sha(p))throw new Exception("cloned safeJSON changed");
Console.WriteLine(JsonSerializer.Serialize(new{result="PASS",storeDllSha256=Sha(dll),safeJsonFiles=baseline.Count,rounds,scope="two separate Open calls; no persistent memo, no state mutation"}));
