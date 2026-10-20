using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
if(args.Length!=4)throw new ArgumentException("source-root maps actual-save fresh-tamper-output");
string root=Path.GetFullPath(args[0]),source=Path.GetFullPath(args[2]),output=Path.GetFullPath(args[3]);
if(Directory.Exists(output))throw new IOException("fresh tamper output required");Directory.CreateDirectory(output);
byte[] original=File.ReadAllBytes(Path.Combine(source,"business-world.json")),marker=File.ReadAllBytes(Path.Combine(source,"mobile-bootstrap-save.json"));
var old=JsonNode.Parse(original)!;bool endurance=old["MobileTumoWorld"]!["Version"]!.GetValue<int>()==50;
JsonObject Owner(JsonNode doc)=>doc["MobileTumoCasts"]!.AsObject().Select(k=>k.Value!.AsObject()).First(o=>o["Casts"]!.AsArray().Any(c=>c!["WuyingThree"]?["Impacts"]?.AsArray().Count==3));
JsonObject Cast(JsonNode doc)=>Owner(doc)["Casts"]!.AsArray().First(c=>c!["WuyingThree"]?["Impacts"]?.AsArray().Count==3)!.AsObject();
JsonArray Hits(JsonNode doc)=>Cast(doc)["WuyingThree"]!["Impacts"]!.AsArray();
if(Owner(old)["GasSupplies"] is not JsonArray supplies||supplies.Count<1)throw new Exception("real post-K baseline required");
var cases=new (string Name,string Prefix,Action<JsonNode>? Mutate)[]{
 ("unchanged","",null),
 ("batch2-policy","player_root_batch2_receipt_policy",n=>Owner(n)["PlayerSkillBatch2PolicyId"]="forged"),
 ("batch2-hash","player_root_batch2_receipt_policy",n=>Owner(n)["PlayerSkillBatch2Sha256"]=new string('0',64)),
 ("batch2-first-sequence","player_root_batch2_receipt_policy",n=>Owner(n)["PlayerSkillBatch2FirstSequence"]=Owner(n)["PlayerSkillBatch2FirstSequence"]!.GetValue<long>()+1),
 ("journal-ordinal","wuying_three_",n=>Hits(n)[0]!["Ordinal"]=2),
 ("journal-source","wuying_three_",n=>Hits(n)[1]!["SourceSkillId"]=42),
 ("journal-skipped-prefix","blade_gas_supply_history",n=>Hits(n).RemoveAt(0)),
 ("journal-early-second","wuying_three_",n=>Hits(n)[1]!["ElapsedFromFirstMs"]=299),
 ("journal-early-third","wuying_three_",n=>Hits(n)[2]!["ElapsedFromFirstMs"]=599),
 ("journal-old-root-slot","wuying_three_",n=>Cast(n)["RootImpact"]=Hits(n)[0]!["Impact"]!.DeepClone()),
 ("journal-trace-damage","wuying_three_",n=>Hits(n)[1]!["Impact"]!["Trace"]!["Damage"]=Hits(n)[1]!["Impact"]!["Trace"]!["Damage"]!.GetValue<int>()+1)
};
var results=new List<object>();
foreach(var c in cases)
{
 string folder=Path.Combine(output,c.Name);Directory.CreateDirectory(folder);
 foreach(string file in Directory.GetFiles(source,"*.json"))File.Copy(file,Path.Combine(folder,Path.GetFileName(file)));
 string filePath=Path.Combine(folder,"business-world.json");
 if(c.Mutate is not null){var doc=JsonNode.Parse(original)!;c.Mutate(doc);File.WriteAllText(filePath,doc.ToJsonString(new(){WriteIndented=true}));}
 byte[] before=File.ReadAllBytes(filePath),beforeMarker=File.ReadAllBytes(Path.Combine(folder,"mobile-bootstrap-save.json"));
 string projection=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
 string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projection,"--business-data",business,"--maps",args[1],"--data-dir",folder,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true",endurance?"--mobile-blade-root-endurance":"--mobile-blade-root-combat","true"];
 var options=MobileBootstrapLaunch.Parse(cli)!;string code="";bool accepted=false;
 try{var host=new BusinessServer(new(business,folder,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));accepted=true;host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 catch(InvalidDataException e){code=e.Message;}
 bool unchanged=before.SequenceEqual(File.ReadAllBytes(filePath))&&beforeMarker.SequenceEqual(File.ReadAllBytes(Path.Combine(folder,"mobile-bootstrap-save.json")));
 bool passed=unchanged&&(c.Mutate is null?accepted:!accepted&&code.StartsWith(c.Prefix,StringComparison.Ordinal));
 results.Add(new{test=c.Name,passed,accepted,code,unchanged,sha256=Convert.ToHexString(SHA256.HashData(before))});
 Console.WriteLine($"{(passed?"PASS":"FAIL")} actual Host cold {c.Name} accepted={accepted} code={code} unchanged={unchanged}");
 if(!passed)throw new Exception("cold_tamper_failed:"+c.Name+":"+code);
}
if(!original.SequenceEqual(File.ReadAllBytes(Path.Combine(source,"business-world.json")))||!marker.SequenceEqual(File.ReadAllBytes(Path.Combine(source,"mobile-bootstrap-save.json"))))throw new Exception("original_save_changed");
File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,count=cases.Length,originalUnchanged=true,scope="real BusinessServer constructors on copied actual post-K TCP state; no tamper enters positive TCP flow",results},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine("WUYING_ACTUAL_COLD_TAMPER_PASS "+cases.Length);
