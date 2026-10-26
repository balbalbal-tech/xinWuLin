using System.Text.Json;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
int checks=0;void Check(bool v,string code){checks++;if(!v)throw new Exception(code);}
void Reject(Action action,string code){checks++;try{action();}catch(InvalidDataException){return;}throw new Exception("accepted_"+code);}
var path=Path.GetFullPath(args[0]);var c=NewConfiguredPopulationCatalog.Load(path);
Check(c.Coverage.Count==189,"map_count");Check(c.AllEntities.Count==30177,"entity_count");
Check(c.AllEntities.Count(x=>x.IsPortal)==295,"portal_count");Check(c.AllEntities.Count(x=>x.IsPortal&&x.SourceMapType==16)==20,"instance_portal_source_types");Check(c.AllEntities.Count(x=>x.IsPortal&&x.DestinationMapType==16)==20,"instance_portal_destination_types");Check(c.AllEntities.Where(x=>x.IsNpc).All(x=>x.SourceElite==1||x.SourceRace==3),"npc_role_preserved");Check(c.AllEntities.Where(x=>x.SourceElite==7).All(x=>x.IsMonster&&x.SourceRace==2),"hostile_seven_role");Check(c.AllEntities.Count(x=>x.IsPortal&&x.DestinationMapId is not null)==291,"resolved_portals");
Check(c.AllEntities.Count(x=>x.IsNpc)==1152,"npc_count");Check(c.AllEntities.Count(x=>x.IsMonster)==28730,"monster_count");
Check(c.GetMap(25).Count==68,"map25_count");Check(c.GetCoverage(25).OriginalNpcCount is null,"no_source_count_claim");
Check(c.GetMap(130).Count==0,"known_no_rows");Reject(()=>c.GetMap(999),"unknown_map");
foreach(var map in c.Coverage){using var scope=NewConfiguredPopulationSession.Create(c,map.ClientMapId,1);var s=scope.Snapshot();Check(s.Entities.Length==c.GetMap(map.ClientMapId).Count,"scope_count");Check(s.Entities.All(x=>x.Entity.ClientMapId==map.ClientMapId&&x.Alive&&x.Generation==1),"scope_ownership");}
var monster=c.AllEntities.First(x=>x.IsMonster&&x.Respawn);var clock=new TestClock();using var session=NewConfiguredPopulationSession.Create(c,monster.ClientMapId,10,clock);
Check(!session.TryMarkDead(9,monster.EntityId,1),"stale_epoch");Check(!session.TryMarkDead(10,monster.EntityId,2),"stale_generation");
Check(session.TryMarkDead(10,monster.EntityId,1),"first_death");Check(!session.TryMarkDead(10,monster.EntityId,1),"duplicate_death");
Check(!session.Snapshot().Entities.Single(x=>x.Entity.EntityId==monster.EntityId).Alive,"dead_snapshot");clock.Advance(29);Check(session.Tick(10)==0,"not_due");clock.Advance(1);Check(session.Tick(9)==0,"stale_respawn");Check(session.Tick(10)==1,"due_respawn");
var restored=session.Snapshot().Entities.Single(x=>x.Entity.EntityId==monster.EntityId);Check(restored.Alive&&restored.Generation==2,"generation_advanced");Check(session.Tick(10)==0,"single_respawn");Check(!session.TryMarkDead(10,monster.EntityId,1),"old_generation_no_kill");
Check(session.TryMarkDead(10,monster.EntityId,2),"second_death");session.Dispose();clock.Advance(100);Check(session.Count==0&&session.IsClosed&&session.Tick(10)==0,"unload_cancels_respawn");Check(!session.TryMarkDead(10,monster.EntityId,2),"disposed_no_death");
using var reentry=NewConfiguredPopulationSession.Create(c,monster.ClientMapId,11,clock);Check(reentry.Snapshot().MapEpoch==11&&reentry.Snapshot().Entities.All(x=>x.Generation==1),"reentry_fresh_owner");Check(!reentry.TryMarkDead(10,monster.EntityId,1),"old_owner_no_reentry_mutation");
var nonCombat=c.AllEntities.First(x=>x.IsNpc);using var nc=NewConfiguredPopulationSession.Create(c,nonCombat.ClientMapId,1,clock);Check(!nc.TryMarkDead(1,nonCombat.EntityId,1),"npc_no_death");
var portal=c.AllEntities.First(x=>x.IsPortal);using var pc=NewConfiguredPopulationSession.Create(c,portal.ClientMapId,1,clock);Check(!pc.TryMarkDead(1,portal.EntityId,1),"portal_no_death");
// Small canonical sample keeps rejection probes bounded and mutation effects isolated.
var sample=c.AllEntities.First(x=>x.IsMonster);var original=JsonNode.Parse(File.ReadAllBytes(path))!.AsObject();
if(original.ContainsKey("format")){using var packedStream=new MemoryStream(Convert.FromBase64String(original["data"]!.GetValue<string>()));using var gzip=new GZipStream(packedStream,CompressionMode.Decompress);using var output=new MemoryStream();gzip.CopyTo(output);original=JsonNode.Parse(output.ToArray())!.AsObject();}original["entities"]=JsonSerializer.SerializeToNode(new[]{sample},new JsonSerializerOptions(JsonSerializerDefaults.Web));original["coverage"]=JsonSerializer.SerializeToNode(new[]{new NewConfiguredPopulationCoverage(sample.ClientMapId,0,1,0,"RetainedClientRowsNotOriginalVerified",null,null,new[]{"NEW only"})},new JsonSerializerOptions(JsonSerializerDefaults.Web));
byte[] Bytes(JsonNode node)=>System.Text.Encoding.UTF8.GetBytes(node.ToJsonString());Check(NewConfiguredPopulationCatalog.Compile(Bytes(original)).AllEntities.Count==1,"sample_valid");
void Mutate(Action<JsonObject> mutate,string code){var j=original.DeepClone().AsObject();mutate(j);Reject(()=>NewConfiguredPopulationCatalog.Compile(Bytes(j)),code);}
Mutate(x=>x["inputSha256"]=new string('0',64),"wrong_input_pin");Mutate(x=>x["sourceSchemaRevision"]=new string('0',40),"wrong_schema_pin");Mutate(x=>x["entities"]![0]!["entityId"]=123,"wrong_namespace");Mutate(x=>x["entities"]![0]!["provenance"]="original","false_row_authority");
Mutate(x=>x["dataAuthority"]="OriginalGsVerified","false_authority");Mutate(x=>x["coverage"]![0]!["originalNpcCount"]=1,"invented_count");Mutate(x=>x["coverage"]![0]!["configuredMonsterCount"]=2,"count_mismatch");
Mutate(x=>x["entities"]![0]!["sourceId"]=0,"zero_source_id");Mutate(x=>x["entities"]![0]!["sourceRecordSha256"]="bad","bad_source_digest");Mutate(x=>x["entities"]![0]!["role"]="Portal","creature_portal");Mutate(x=>x["entities"]![0]!["modelSfx"]="bad\u0001","effect_control");
Mutate(x=>x["entities"]![0]!["x"]=double.MaxValue,"out_of_range");Mutate(x=>x["entities"]![0]!["arrivalX"]=1,"partial_arrival");Mutate(x=>x["unrecognized"]=true,"unknown_field");
var duplicate="{\"version\":1,"+original.ToJsonString()[1..];Reject(()=>NewConfiguredPopulationCatalog.Compile(System.Text.Encoding.UTF8.GetBytes(duplicate)),"duplicate_field");
JsonObject Pack(byte[] input){using var output=new MemoryStream();using(var gz=new GZipStream(output,CompressionLevel.SmallestSize,true))gz.Write(input);var zipped=output.ToArray();return new JsonObject{["format"]="NEW-configured-population-packed-v1",["version"]=1,["encoding"]="gzip-base64",["compressedBytes"]=zipped.Length,["decodedBytes"]=input.Length,["compressedSha256"]=Convert.ToHexString(SHA256.HashData(zipped)).ToLowerInvariant(),["decodedSha256"]=Convert.ToHexString(SHA256.HashData(input)).ToLowerInvariant(),["data"]=Convert.ToBase64String(zipped)};}
var packedSample=Pack(Bytes(original));Check(NewConfiguredPopulationCatalog.Compile(Bytes(packedSample)).AllEntities.Count==1,"packed_valid");
void BadPack(Action<JsonObject> change,string code){var p=packedSample.DeepClone().AsObject();change(p);Reject(()=>NewConfiguredPopulationCatalog.Compile(Bytes(p)),code);}
BadPack(x=>x["decodedBytes"]=1,"packed_expansion_budget");BadPack(x=>x["decodedBytes"]=int.MaxValue,"packed_declared_budget");BadPack(x=>x["compressedSha256"]=new string('0',64),"packed_compressed_pin");BadPack(x=>x["decodedSha256"]=new string('0',64),"packed_decoded_pin");BadPack(x=>x["data"]="!"+x["data"]!.GetValue<string>()[1..],"packed_base64");
Reject(()=>NewConfiguredPopulationCatalog.Compile(Bytes(Pack(Bytes(packedSample)))),"packed_nested");Reject(()=>NewConfiguredPopulationCatalog.Compile("[]"u8.ToArray()),"root_array");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,maps=c.Coverage.Count,entities=c.AllEntities.Count,npcs=c.AllEntities.Count(x=>x.IsNpc),monsters=c.AllEntities.Count(x=>x.IsMonster),portals=c.AllEntities.Count(x=>x.IsPortal),maximumPerMap=c.Coverage.Max(m=>c.GetMap(m.ClientMapId).Count),sourceAuthority=c.DataAuthority,identity=c.IdentitySha256,engineExecuted=false,listenersStarted=false}));
sealed class TestClock:TimeProvider{long ticks;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>ticks;public void Advance(int seconds)=>ticks+=seconds*1000;}
