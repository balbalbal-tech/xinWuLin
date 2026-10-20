using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
if(args.Length!=4)throw new ArgumentException("source-root maps actual-old23-save fresh-output");
string root=Path.GetFullPath(args[0]),source=Path.GetFullPath(args[2]),output=Path.GetFullPath(args[3]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var originals=Directory.GetFiles(source,"*.json").ToDictionary(p=>Path.GetFileName(p)!,p=>File.ReadAllBytes(p));
byte[] raw=originals["business-world.json"];
var original=JsonNode.Parse(raw)!;
var state=JsonSerializer.Deserialize<OnlineState>(raw,BusinessStore.Json)!;
JsonNode Canonical(OnlineState s)=>JsonSerializer.SerializeToNode(s,BusinessStore.Json)!;
var before=Canonical(state);int checks=0;
void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);Console.WriteLine("PASS "+name);checks++;}
var casts=original["MobileTumoCasts"]!.AsObject().SelectMany(k=>k.Value!["Casts"]!.AsArray()).Where(c=>c is not null).ToArray();
Check(casts.Count(c=>c!["SourceSkillId"]!.GetValue<int>()==2374&&c["MeihuaSnapshot"] is not null)>=2,"actual prior23 two Meihua snapshots");
Check(casts.Any(c=>c!["SourceSkillId"]!.GetValue<int>()==2458&&c["AggregatedQi"] is not null),"actual prior23 Yangyan v2 Qi stamp");
Check(casts.Any(c=>c!["SourceSkillId"]!.GetValue<int>()==1056&&c["LieyangTwo"] is not null),"actual prior23 Lieyang receipt");
Check(original["MobileAggregatedQi"] is JsonObject q&&q.Count>0,"actual prior23 independent Qi owner");
Check(state.MobileMetricRecords.Count>0&&state.MobileMetricRecords.Values.All(m=>m.Wuxiang is null),"prior23 has no self53 ledger");
Directory.CreateDirectory(output);string folder=Path.Combine(output,"private-copy");Directory.CreateDirectory(folder);
foreach(var x in originals)File.WriteAllBytes(Path.Combine(folder,x.Key!),x.Value);
string projection=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projection,"--business-data",business,"--maps",args[1],"--data-dir",folder,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"];
var options=MobileBootstrapLaunch.Parse(cli)!;
for(int iteration=1;iteration<=2;iteration++)
{
 var host=new BusinessServer(new(business,folder,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));
 try
 {
  var current=Canonical(host.Store.State);
  Check(JsonNode.DeepEquals(before,current),$"cold{iteration} whole typed state semantic equality");
  Check(JsonNode.DeepEquals(before["MobileTumoCasts"],current["MobileTumoCasts"]),$"cold{iteration} all attack receipts and MeihuaSnapshot unchanged");
  Check(JsonNode.DeepEquals(before["MobileAggregatedQi"],current["MobileAggregatedQi"]),$"cold{iteration} independent Qi owner unchanged");
  Check(host.Store.State.MobileMetricRecords.Values.All(m=>m.Wuxiang is null),$"cold{iteration} no automatic self53 cast pool cost or benefit");
 }
 finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 foreach(var x in originals)Check(File.ReadAllBytes(Path.Combine(folder,x.Key!)).SequenceEqual(x.Value),$"cold{iteration} private {x.Key} bytes unchanged");
}
foreach(var x in originals)Check(File.ReadAllBytes(Path.Combine(source,x.Key!)).SequenceEqual(x.Value),$"source {x.Key} bytes untouched");
File.WriteAllText(Path.Combine(output,"summary.json"),JsonSerializer.Serialize(new{passed=true,checks,originalUnchanged=true,wholeTypedStateUnchanged=true,wuxiangNull=true,sourceFiles=originals.Select(x=>new{name=x.Key,sha256=Convert.ToHexString(SHA256.HashData(x.Value)).ToLowerInvariant()}),scope="two real new BusinessServer cold opens on private JSON-only copies of actual prior23 four-root TCP history; no login or mutation"},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine("WUXIANG_PRIOR23_COLD_FINALPASS "+checks);
