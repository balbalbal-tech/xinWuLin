using System.Text.Json;
using System.Reflection;
using Jianxia2.Client.Business.ConfiguredWorld;
int checks=0;void Check(bool ok,string name){checks++;if(!ok)throw new InvalidDataException(name+":"+checks);}
using var source=typeof(NewConfiguredPresentationPolicy).Assembly.GetManifestResourceStream("Jianxia2.Client.OriginalPrototypeVisuals.v1.json")!;
using var protos=JsonDocument.Parse(source);
using var gz=typeof(NewConfiguredPresentationPolicy).Assembly.GetManifestResourceStream("Jianxia2.Client.OriginalResourceChain.v1.json.gz")!;
using var unzip=new System.IO.Compression.GZipStream(gz,System.IO.Compression.CompressionMode.Decompress);
using var resourceDoc=JsonDocument.Parse(unzip);
var resources=resourceDoc.RootElement.GetProperty("resources").EnumerateArray().ToDictionary(x=>x.GetProperty("Id").GetUInt32(),x=>x.GetProperty("strFile").GetString());
var all=protos.RootElement.GetProperty("prototypes").EnumerateArray().ToArray();
Check(all.Length==3376&&resources.Count==1679,"complete_original_tables");
foreach(var p in all){uint id=p.GetProperty("charTypeId").GetUInt32(),model=p.GetProperty("modelId").GetUInt32();string? wanted=model!=0&&resources.TryGetValue(model,out var name)&&!string.IsNullOrEmpty(name)?name:null;Check(NewConfiguredPresentationPolicy.KnownResource(id,model)==wanted,"full_original_pair_not_manual_list");}
using var expected=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"expected-bindings.json")));
var specs=expected.RootElement.EnumerateArray().ToArray();
NewConfiguredEntityPresentation Row(JsonElement s,uint map=1,uint spawn=1)=>new(100_000_000u+spawn,map,s.GetProperty("prototypeId").GetUInt32(),s.GetProperty("modelId").GetUInt32(),"source",""+s.GetProperty("role").GetString(),0,0,0,0,s.GetProperty("resource").GetString()!,true,SourceId:spawn);
Check(specs.Length==2233&&specs.Select(s=>s.GetProperty("modelId").GetUInt32()).Distinct().Count()==285,"structural_capability_counts_not_loaded_models");
foreach(var s in specs)
 foreach(var map in new uint[]{1,60000})foreach(var spawn in new uint[]{1,25000000})
 {
  var row=Row(s,map,spawn);var b=NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(row);var choice=NewConfiguredPresentationPolicy.Resolve(row);
  Check(b is not null&&!choice.IsFallback&&choice.ModelPath=="res://assets/characters/"+row.ResourceName+".gltf","same_original_visual_on_any_current_map_source");
  Check(b!.SourceScale==s.GetProperty("scale").GetSingle(),"per_prototype_float_scale");
  Check(b.LeftPropModelId==s.GetProperty("left").GetUInt32()&&b.RightPropModelId==s.GetProperty("right").GetUInt32(),"per_prototype_original_props");
  Check(b.SourceSkinCount==s.GetProperty("skins").GetInt32(),"actual_original_skin_count_not_fixed_one");
 }
foreach(var s in specs.DistinctBy(s=>s.GetProperty("modelId").GetUInt32()))
{
 var row=Row(s);
 foreach(var bad in new[]{row with{ModelId=uint.MaxValue},row with{ResourceName="not_the_original_resource"},row with{ModelBindingVerified=false},row with{SourceId=0},row with{EntityId=row.EntityId+1},row with{Generation=0},row with{ClientMapId=0}})
  Check(NewConfiguredPresentationPolicy.Resolve(bad).IsFallback,"real_identity_or_visual_contract_mismatch");
}
var noBody=new NewConfiguredEntityPresentation(100_000_001,60000,900,0,"source","Npc",0,0,0,0,"",true,SourceId:1);
Check(NewConfiguredPresentationPolicy.OriginalVisualStatus(900,0)=="original_model_zero_no_body","actual_original_zero_classification");
Check(NewConfiguredPresentationPolicy.IsOriginalNonRenderable(noBody),"original_zero_no_wulai");
Check(!NewConfiguredPresentationPolicy.Resolve(noBody).IsFallback&&NewConfiguredPresentationPolicy.Resolve(noBody).ModelPath=="","original_fresh_no_body_choice");
Check(NewConfiguredPresentationPolicy.Resolve(noBody with{SourceId=0}).IsFallback,"no_body_still_requires_current_identity");
Check(NewConfiguredPresentationPolicy.Resolve(noBody with{PrototypeId=uint.MaxValue}).IsFallback,"unknown_zero_not_invented_no_body");
Check(!NewConfiguredPresentationPolicy.IsConfiguredNpcIdle(noBody),"no_body_not_passive_owned_mesh");
Check(!NewConfiguredPresentationPolicy.IsConfiguredRetainedBody(noBody),"no_body_not_combat_body");
Check(!NewConfiguredPresentationPolicy.IsOriginalNonRenderable(noBody with{ModelId=1}),"wrong_original_pair_not_no_body");
Check(checks==41109,"predeclared_check_count");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,originalPrototypes=3376,originalResources=1679,structuralModels=285,prototypeBindings=2233,scope="actual_visual_policy_no_map_or_spawn_admission_not_engine_loading"}));
