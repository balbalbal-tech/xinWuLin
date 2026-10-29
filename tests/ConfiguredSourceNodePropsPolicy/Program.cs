using System.Text.Json;
using System.Text.Json.Nodes;
using System.Reflection;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.ConfiguredWorld;
int checks=0;void Check(bool ok,string label){checks++;if(!ok)throw new InvalidDataException(label);}
var specs=new[]{(1947u,4298u,4313u,1f),(2036u,4298u,4313u,1f),(2235u,4298u,4313u,1f),(2260u,4298u,4313u,1f),
 (4000u,4298u,4313u,1f),(4001u,4298u,4313u,1f),(4002u,4298u,4313u,1f),(1948u,4299u,4314u,1f),(2503u,4299u,4314u,2f),(3833u,4299u,4314u,1f)};
foreach(var (proto,model,right,scale) in specs)
{
 string name=model==4298?"monster_10079":"monster_10080",prop=model==4298?"wea_monster_10079_sword":"wea_monster_10080_knife2";
 // Synthetic identity probes vary maps without pretending these are current spawned population.
 var row=new NewConfiguredEntityPresentation(100000001,proto%2==0?60000u:36u,proto,model,"source","Monster",0,0,0,0,name,true,CombatEnabled:false,SourceId:1);
 var choice=NewConfiguredPresentationPolicy.Resolve(row);var binding=NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(row);
 Check(!choice.IsFallback&&choice.ModelPath=="res://assets/characters/"+name+".gltf","original_body_route");
 Check(binding?.Contract=="body-source-props","source_props_structure");
 Check(binding!.SourceScale==scale,"per_prototype_original_scale");
 Check(binding.LeftPropModelId==0&&binding.RightPropModelId==right,"original_prop_ids");
 Check(binding.LeftPropPath is null&&binding.RightPropPath=="res://assets/characters/"+prop+".gltf","original_prop_paths");
 Check(binding.Roles.Keys.Order().SequenceEqual(new[]{"attack","death","hurt","idle","run"}),"all_original_roles");
 Check(binding.SourceRoleLoops is{} loops&&loops.Count==5&&loops.All(x=>x.Value==(x.Key is "idle" or "run")),"original_role_loops");
 Check(NewConfiguredPresentationPolicy.IsConfiguredNpcIdle(row with{Role="Npc"})&&!NewConfiguredPresentationPolicy.IsConfiguredRetainedBody(row with{Role="Npc"}),"npc_role_not_monster_owner");
 Check(NewConfiguredPresentationPolicy.Resolve(row with{SourceId=0}).IsFallback,"source_identity_required");
 Check(NewConfiguredPresentationPolicy.Resolve(row with{ModelId=uint.MaxValue}).IsFallback,"original_pair_required");
}
var partial=new NewConfiguredEntityPresentation(100000001,1,1079,4038,"source","Monster",0,0,0,0,"boss_10006",true,SourceId:1);
Check(NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(partial)?.Contract=="body-available-roles","previous_partial_body_kept");
var npc=new NewConfiguredEntityPresentation(100000001,93,1667,1536,"source","Npc",0,0,0,0,"monster_10189",true,SourceId:1);
Check(NewConfiguredPresentationPolicy.IsConfiguredNpcIdle(npc)&&NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(npc)!.RightPropModelId==4410,"previous_bone_prop_npc_kept");
var assembly=typeof(NewConfiguredPresentationPolicy).Assembly;
using(var input=assembly.GetManifestResourceStream("Jianxia2.Client.OriginalCharacterManifest.json")!)
{
 var export=JsonNode.Parse(input)!;var models=export["models"]!.AsArray();models.Remove(models.Single(x=>x!["id"]!.GetValue<string>()=="wea_monster_10079_sword"));
 using var prototypes=assembly.GetManifestResourceStream("Jianxia2.Client.OriginalPrototypeVisuals.v1.json")!;
 using var resources=assembly.GetManifestResourceStream("Jianxia2.Client.OriginalResourceChain.v1.json.gz")!;
 using var changed=new MemoryStream(System.Text.Encoding.UTF8.GetBytes(export.ToJsonString()));
 var parser=typeof(NewConfiguredPresentationPolicy).GetMethod("ParseConfiguredSourceModels",BindingFlags.Static|BindingFlags.NonPublic)!;
 var catalog=parser.Invoke(null,new object[]{prototypes,resources,changed})!;
 var pairs=(System.Collections.IDictionary)catalog.GetType().GetField("Pairs",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(catalog)!;
 Check(!pairs.Contains((1947u,4298u)),"required_prop_absent_no_bare_body_admission");
 Check(pairs.Contains((1948u,4299u)),"unrelated_source_props_kept");
}
checks+=SourceSocketChecks();
Check(checks==112,"predeclared113");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="original_source_props_policy_and_json_socket_only_no_native_owner"}));

static int SourceSocketChecks()
{
int count=0;
void SocketCheck(bool x,string name){if(!x)throw new InvalidDataException(name);count++;Console.WriteLine("NODE_SOCKET_CHECK "+name);}
object Parse(JsonNode root,params (string Hand,string Path)[] props)
{
 using var document=JsonDocument.Parse(root.ToJsonString());
 try{return typeof(MobileBootstrapAssets).GetMethod("ReadNpcPropSockets",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,new object[]{document.RootElement,props})!;}
 catch(TargetInvocationException e){throw e.InnerException!;}
}
MobileBootstrapAssets.OriginalNpcPropSocket[] Rows(JsonNode root,params string[] hands)=>((IReadOnlyList<MobileBootstrapAssets.OriginalNpcPropSocket>)Parse(root,hands.Select(h=>(h,"res://original-static-prop.gltf")).ToArray())).ToArray();
void Reject(JsonNode root,string name){bool rejected=false;try{Rows(root,"$youshou");}catch(InvalidDataException){rejected=true;}SocketCheck(rejected,name);}
JsonNode Load(string name)=>JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,name+".gltf")))!;
var a=Load("monster_10079");var b=Load("monster_10080");var c=Load("monster_10189");var d=Load("monster_10051");
var ar=Rows(a,"$youshou");SocketCheck(ar.Length==1&&!ar[0].Joint&&!ar[0].ParentJoint&&ar[0].ParentName=="Bip001","original_plain79");
var br=Rows(b,"$zuoshou","$youshou");SocketCheck(br.Length==2&&br.All(x=>!x.Joint&&!x.ParentJoint&&x.ParentName=="Bip001"),"original_plain80_two_hands");
var cr=Rows(c,"$youshou");SocketCheck(cr.Length==1&&cr[0].Joint&&cr[0].ParentJoint,"original_joint_parent");
var dr=Rows(d,"$zuoshou","$youshou");SocketCheck(dr.Length==2&&dr.All(x=>x.ParentJoint)&&!dr[0].Joint&&dr[1].Joint,"original_mixed_hands_bone_parent");
var duplicate=a.DeepClone();duplicate["nodes"]!.AsArray().Add(new JsonObject{["name"]="Bip001"});Reject(duplicate,"duplicate_parent_name_rejected");
var mixed=a.DeepClone();mixed["skins"]![0]!["joints"]!.AsArray().Add(3);Reject(mixed,"joint_hand_with_plain_parent_rejected");
var graph=a.DeepClone();graph["nodes"]![0]!["children"]!.AsArray().Add(3);Reject(graph,"multiple_parent_graph_rejected");
bool unknown=false;try{Rows(a,"$missing");}catch(InvalidDataException){unknown=true;}SocketCheck(unknown,"unknown_source_hand_rejected");
if(count!=8)throw new InvalidDataException("exact_eight");return count;

}
