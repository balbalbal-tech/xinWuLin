using System.Text.Json.Nodes;
using Jianxia2.Shared;
int checks=0;
void Check(bool value,string label){checks++;if(!value)throw new Exception(label);}
using var source=typeof(MobileConfiguredSpawnCatalog).Assembly.GetManifestResourceStream("Jianxia2.ConfiguredOrdinarySpawns")!;
using var buffer=new MemoryStream();source.CopyTo(buffer);var bytes=buffer.ToArray();
var canonical=MobileConfiguredSpawnCatalog.ValidateConfiguration(bytes);
Check(canonical.Count==25&&canonical.Count(x=>x.Role==MobileConfiguredSpawnRole.CombatMonster)==24,"unchanged_fixture_population");
Check(MobileConfiguredSpawnCatalog.Monsters.Count==24,"deployed_catalog_unchanged");
void Reject(Action<JsonObject> change,string expected)
{
 var row=JsonNode.Parse(bytes)!.AsObject();change(row);
 try{MobileConfiguredSpawnCatalog.ValidateConfiguration(System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(row));}
 catch(InvalidDataException e){Check(e.Message==expected,"exact_reason_"+expected);return;}
 throw new Exception("unexpected_acceptance");
}
// Metadata and nonuniform coordinates now reach the unchanged deployment digest
// gate. They are not admitted as trusted spawns by these tests.
Reject(x=>{x.Remove("minimumSpacing");x.Remove("maximumNearestNeighbor");},"configured_spawn_digest");
Reject(x=>{x["minimumSpacing"]=null;x["maximumNearestNeighbor"]=null;},"configured_spawn_digest");
Reject(x=>{x["minimumSpacing"]=0;x["maximumNearestNeighbor"]=500;},"configured_spawn_digest");
Reject(x=>{x["minimumSpacing"]=-3;x["maximumNearestNeighbor"]=-9;},"configured_spawn_digest");
Reject(x=>{var a=x["spawns"]![0]!;var b=x["spawns"]![1]!;a["x"]=b["x"]!.GetValue<float>()+0.1f;a["z"]=b["z"]!.GetValue<float>();},"configured_spawn_digest");
Reject(x=>{x["spawns"]![0]!["x"]=999f;x["spawns"]![0]!["z"]=999f;},"configured_spawn_digest");
Reject(x=>x["spawns"]![0]!["prototypeId"]=1,"configured_monster_binding");
Reject(x=>x["spawns"]![1]!["runtimeUid"]=x["spawns"]![0]!["runtimeUid"]!.DeepClone(),"configured_spawn_identity");
Reject(x=>{var a=x["spawns"]![0]!;var b=x["spawns"]![1]!;b["sourceRegion"]=a["sourceRegion"]!.DeepClone();b["cellX"]=a["cellX"]!.DeepClone();b["cellY"]=a["cellY"]!.DeepClone();},"configured_monster_binding");
Reject(x=>x["population"]=23,"configured_spawn_header");
Reject(x=>x["projectionPolicy"]="unknown","configured_spawn_header");
Reject(x=>x["spawns"]![0]!["nativeX"]=-1,"configured_monster_binding");
Check(MobileConfiguredSpawnCatalog.Monsters.Select(x=>x.RuntimeUid).SequenceEqual(canonical.Where(x=>x.Role==MobileConfiguredSpawnRole.CombatMonster).Select(x=>x.RuntimeUid)),"deployed_ids_unchanged");
Console.WriteLine($"PASS {checks} legacy spacing removal checks; modified layouts remain untrusted; source population not exercised");
