using System.Text.Json;
using Jianxia2.Client.Business.ConfiguredWorld;
int checks=0; void Check(bool ok) { checks++; if (!ok) throw new Exception("rabbit_check_"+checks); }
using var data=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"source-rows.json")));
int white=0,grey=0;
foreach(var x in data.RootElement.EnumerateArray()) {
 uint U(string n)=>x.GetProperty(n).GetUInt32();
 var resource=NewConfiguredPresentationPolicy.KnownResource(U("prototypeId"),U("modelId"));
 var row=new NewConfiguredEntityPresentation(U("entityId"),U("clientMapId"),U("prototypeId"),U("modelId"),x.GetProperty("name").GetString()!,"Monster",0,0,0,0,resource!,true,SourceId:U("sourceId"));
 Check(resource==(row.PrototypeId==1180?"monster_10025":"monster_10026"));
 Check(NewConfiguredPresentationPolicy.IsConfiguredRetainedRabbit(row));
 var choice=NewConfiguredPresentationPolicy.Resolve(row);
 Check(!choice.IsFallback && choice.ModelPath==NewConfiguredPresentationPolicy.RabbitModelPath(row.PrototypeId));
 Check(NewConfiguredPresentationPolicy.IsConfiguredRetainedBody(row));
 Check(NewConfiguredPresentationPolicy.Resolve(row with {ModelBindingVerified=false}).IsFallback);
 Check(NewConfiguredPresentationPolicy.Resolve(row with {ResourceName="monster_10019"}).IsFallback);
 Check(NewConfiguredPresentationPolicy.Resolve(row with {SourceId=0}).IsFallback);
 Check(NewConfiguredPresentationPolicy.Resolve(row with {EntityId=row.EntityId+1}).IsFallback);
 Check(!NewConfiguredPresentationPolicy.Resolve(row with {ClientMapId=93}).IsFallback); // Original body is not gated by old maps.
 Check(!NewConfiguredPresentationPolicy.Resolve(row with {Role="Npc"}).IsFallback); // Passive source body may keep all original clips.
 Check(NewConfiguredPresentationPolicy.Resolve(row with {ModelId=row.ModelId+1}).IsFallback);
 foreach(var role in new[]{"idle","run","attack","hurt","death"}) Check(NewConfiguredPresentationPolicy.RetainedRoleSource(choice.ModelPath,role)!=null);
 Check(NewConfiguredPresentationPolicy.RetainedRoleSource(choice.ModelPath,"cast")==null);
 if(row.PrototypeId==1180)white++; else grey++;
}
Check(white==207&&grey==215);
Check(NewConfiguredPresentationPolicy.KnownResource(1187,4101)=="monster_10027");
Check(NewConfiguredPresentationPolicy.KnownResource(1183,4058)=="monster_10019");
Check(NewConfiguredPresentationPolicy.IsConfiguredRabbitModelPath("res://assets/characters/monster_10025.gltf"));
Check(NewConfiguredPresentationPolicy.IsConfiguredRabbitModelPath("res://assets/characters/monster_10026.gltf"));
foreach(string? path in new string?[]{null,"","monster_10025.gltf","res://assets/characters/monster_10027.gltf","res://assets/characters/../monster_10025.gltf","res://assets/characters/monster_10025.gltf/../x","res://assets/characters/MONSTER_10025.gltf","res://assets/characters/monster_10025.gltf?x=1","https://example.test/monster_10025.gltf","res://assets/characters/%6donster_10025.gltf"})
 Check(!NewConfiguredPresentationPolicy.IsConfiguredRabbitModelPath(path));
Console.WriteLine(JsonSerializer.Serialize(new {status="PASS",sourceRows=white+grey,white,grey,checks,scope="original-rabbit-source-regression-no-map-admission"}));
