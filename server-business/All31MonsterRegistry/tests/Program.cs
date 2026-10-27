using XinWuLin.All31SourceMonsters;
using System.Text.Json;
using System.Text.Json.Nodes;
var path=Path.GetFullPath(args[0]);var bytes=File.ReadAllBytes(path);var r=All31Registry.Load(bytes);int count=0;
void Check(bool ok,string why){if(!ok)throw new Exception(why);count++;}
void Reject(Action a,string why){try{a();}catch(InvalidDataException){count++;return;}throw new Exception("accepted "+why);}
Check(r.Monsters.Count==6097&&r.Budgets.Count==31,"denominators");Check(All31Registry.LoadFile(path).Monsters.Count==6097,"file API");
foreach(var m in r.Budgets.Values){Check(r.ForMap(m.MapId).Length==m.MonsterCount,"map count");Check(r.ForMap(m.MapId).All(x=>x.MapId==m.MapId&&x.RuntimeMapId==1000000+m.MapId),"no crossmap");Check(r.SelectMaps(new[]{m.MapId})[m.MapId].Length==m.MonsterCount,"configured singleton");}
Check(r.Budgets[36].MaximumRuntimeTargets==930&&r.Budgets[36].HealthPagesAt32==30,"largest budget");Check(r.ForMap(168).IsEmpty&&r.ForMap(170).IsEmpty,"pointroads no invented monsters");Check(r.ForMap(1).Length==218&&r.ForMap(1).Count(x=>x.PrototypeId==1087)==210,"map1 not only210");Check(!r.Monsters.ContainsKey(200000201),"portal201 excluded");Check(!r.Monsters.ContainsKey(100013420),"publisher excluded");Check(!r.Monsters[100046351].SourceJoinCombat&&r.Monsters[100046351].SourceUndead,"source noncombat notsilently made killable");
Reject(()=>r.ForMap(167),"outside31");Reject(()=>r.SelectMaps(new uint[]{1,1}),"duplicate selected");Reject(()=>r.SelectMaps(Array.Empty<uint>()),"empty selected");Reject(()=>r.SelectMaps(new uint[]{999}),"unknown selected");Reject(()=>r.SelectMaps(Enumerable.Repeat(1u,1000000)),"bounded selection");Reject(()=>All31Registry.Load(Array.Empty<byte>()),"empty");Reject(()=>All31Registry.Load(new byte[All31Registry.MaximumFileBytes+1]),"filebudget");Reject(()=>All31Registry.Load(bytes[..^1]),"truncated");Reject(()=>All31Registry.Load(bytes.Concat(new byte[]{32}).ToArray()),"tail");
foreach(var field in new[]{"mapId","sourceMapType","runtimeMapId","entityId","spawnId","prototypeId","modelId","role","sourceTable","binarySpawnRowSha256","canonicalDecodedSpawnSha256","binaryPrototypeRowSha256","canonicalDecodedPrototypeSha256","sourceUndead","sourceJoinCombat","x"}) {
 var d=JsonNode.Parse(bytes)!;var x=d["monsters"]![0]!;
 if(field is "role" or "sourceTable")x[field]="Npc";else if(field.Contains("Sha256"))x[field]=new string('0',64);else if(field is "sourceUndead" or "sourceJoinCombat")x[field]=!x[field]!.GetValue<bool>();else x[field]=999;
 Reject(()=>All31Registry.Load(JsonSerializer.SerializeToUtf8Bytes(d)),field+" pin");
}
var swapped=JsonNode.Parse(bytes)!;var first=swapped["monsters"]![0]!;var a=first["binarySpawnRowSha256"]!.GetValue<string>();var b=first["canonicalDecodedSpawnSha256"]!.GetValue<string>();first["binarySpawnRowSha256"]=b;first["canonicalDecodedSpawnSha256"]=a;Reject(()=>All31Registry.Load(JsonSerializer.SerializeToUtf8Bytes(swapped)),"hashdomains swapped");
Console.WriteLine(JsonSerializer.Serialize(new{passed=count,failed=0,hostWired=false,combatPolicyBound=false}));
