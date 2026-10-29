using System.Text.Json;
using Jianxia2.Client.Business.ConfiguredWorld;
int checks=0;void Check(bool ok,string label){checks++;if(!ok)throw new InvalidDataException(label);}
var specs=new[]{(Proto:1667u,Model:1536u,Name:"monster_10189",Left:0u,Right:4410u,L:(string?)null,R:(string?)"wea_npc_10202_hammer"),
 (Proto:1691u,Model:4177u,Name:"monster_10051",Left:3083u,Right:3082u,L:(string?)"wea_monster_10051_box",R:(string?)"wea_monster_10051_knife"),
 (Proto:1180u,Model:4099u,Name:"monster_10025",Left:0u,Right:0u,L:(string?)null,R:(string?)null)};
foreach(var spec in specs)foreach(uint map in new uint[]{93,60000})foreach(uint source in new uint[]{1,25000000})
{
 var row=new NewConfiguredEntityPresentation(100000000+source,map,spec.Proto,spec.Model,"original","Npc",0,0,0,0,spec.Name,true,CombatEnabled:false,SourceId:source);
 var choice=NewConfiguredPresentationPolicy.Resolve(row);var binding=NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(row);
 Check(!choice.IsFallback&&choice.ModelPath=="res://assets/characters/"+spec.Name+".gltf","original_body_not_wulai");
 Check(binding?.Contract=="npc-body-idle"&&NewConfiguredPresentationPolicy.IsConfiguredNpcIdle(row),"passive_owner_route");
 Check(!NewConfiguredPresentationPolicy.IsConfiguredRetainedBody(row),"not_monster_owner");
 Check(binding!.LeftPropModelId==spec.Left&&binding.RightPropModelId==spec.Right,"original_prop_ids");
 Check(binding.LeftPropPath==(spec.L is null?null:"res://assets/characters/"+spec.L+".gltf"),"original_left_resource");
 Check(binding.RightPropPath==(spec.R is null?null:"res://assets/characters/"+spec.R+".gltf"),"original_right_resource");
 Check(binding.LeftPropPath is null||NewConfiguredPresentationPolicy.IsConfiguredNpcPropPath(binding.LeftPropPath),"left_typed_capability");
 Check(binding.RightPropPath is null||NewConfiguredPresentationPolicy.IsConfiguredNpcPropPath(binding.RightPropPath),"right_typed_capability");
 Check(NewConfiguredPresentationPolicy.Resolve(row with{SourceId=0}).IsFallback,"source_identity_required");
 Check(NewConfiguredPresentationPolicy.Resolve(row with{ModelId=uint.MaxValue}).IsFallback,"original_model_required");
}
Check(!NewConfiguredPresentationPolicy.IsConfiguredNpcPropPath("res://assets/characters/../wea_npc_10202_hammer.gltf"),"no_path_escape");
Check(!NewConfiguredPresentationPolicy.IsConfiguredNpcPropPath("res://assets/characters/wea_npc_10202_hammer.gltf?x"),"no_query_alias");
// Invoke the actual production parser on changed source metadata; no shadow parser.
foreach (bool remove in new[]{true,false})
{
 var assembly=typeof(NewConfiguredPresentationPolicy).Assembly;
 using var input=assembly.GetManifestResourceStream("Jianxia2.Client.OriginalCharacterManifest.json")!;
 var export=System.Text.Json.Nodes.JsonNode.Parse(input)!;
 var models=export["models"]!.AsArray();
 var prop=models.Single(x=>x!["id"]!.GetValue<string>()=="wea_npc_10202_hammer")!;
 if(remove)models.Remove(prop);else prop["kind"]="skinned_prefab";
 using var prototypes=assembly.GetManifestResourceStream("Jianxia2.Client.OriginalPrototypeVisuals.v1.json")!;
 using var resources=assembly.GetManifestResourceStream("Jianxia2.Client.OriginalResourceChain.v1.json.gz")!;
 using var changed=new MemoryStream(System.Text.Encoding.UTF8.GetBytes(export.ToJsonString()));
 var parser=typeof(NewConfiguredPresentationPolicy).GetMethod("ParseConfiguredSourceModels",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)!;
 var catalog=parser.Invoke(null,new object[]{prototypes,resources,changed})!;
 var pairs=(System.Collections.IDictionary)catalog.GetType().GetField("NpcPairs",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(catalog)!;
 Check(!pairs.Contains((1667u,1536u)),"missing_or_unsupported_prop_does_not_silently_admit_bare_npc");
 Check(pairs.Contains((1691u,4177u)),"unrelated_valid_props_still_admit");
 Check(pairs.Contains((1180u,4099u)),"zero_prop_npc_still_admit");
}
Check(checks==128,"predeclared129");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="passive_npc_source_props_policy_only_no_native_owner"}));
