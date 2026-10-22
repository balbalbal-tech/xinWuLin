using System.Collections;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared.SourceVisuals;

var directory=Path.Combine(AppContext.BaseDirectory,"config");
var original=File.ReadAllBytes(Path.Combine(directory,"source-monster-visual-adapter-v1.json"));
var evidence=File.ReadAllBytes(Path.Combine(directory,"source-monster-visual-evidence-v1.json"));
var checks=new List<string>();
void Check(bool ok,string label){if(!ok)throw new Exception("FAIL "+label);checks.Add(label);}
void Reject(Action action,string label,string? reason=null)
{
    try { action(); throw new Exception("ACCEPTED INVALID: "+label); }
    catch(InvalidDataException ex){Check(reason is null||ex.Message=="source_visual_"+reason,label);}
}
byte[] Changed(Action<JsonObject> edit)
{
    var doc=JsonNode.Parse(original)!.AsObject();edit(doc);return Encoding.UTF8.GetBytes(doc.ToJsonString());
}
void RejectEdit(Action<JsonObject> edit,string label,string? reason=null)=>Reject(()=>SourceVisualCatalog.Load(Changed(edit),evidence),label,reason);
JsonObject Row(JsonObject doc,int index=0)=>doc["mappings"]![index]!.AsObject();
JsonObject Source(JsonObject doc,int index=0)=>Row(doc,index)["source"]!.AsObject();
JsonObject Client(JsonObject doc,int index=0)=>Row(doc,index)["client"]!.AsObject();

var catalog=SourceVisualCatalog.Load(original,evidence);
Check(catalog.Bindings.Count==5,"five external mappings loaded");
Check(catalog.AdapterPolicy=="NEW"&&catalog.HistoricalForeignKeyStatus=="UNKNOWN"&&!catalog.OrdinaryWorldActivation,"policy is NEW, historical unknown, ordinary disabled");
var expected=new Dictionary<string,(uint,uint,string)>{["小白兔"]=(1180,4099,"monster_10025"),["小灰兔"]=(1181,4100,"monster_10026"),["小黑兔"]=(1187,4101,"monster_10027"),["无赖"]=(1183,4058,"monster_10019"),["小野猪"]=(1236,4062,"monster_10023")};
foreach(var b in catalog.Bindings)
{
    var e=expected[b.Source.Identity.SourceTemplateKey];
    Check((b.Client.PrototypeId,b.Client.ModelId,b.Client.ResourceName)==e,"verified client chain "+b.Source.Identity.SourceTemplateKey);
    Check(b.Source.Identity.SourceGsMapId==105&&b.Client.MobileMapId==8,"source/client map spaces separate "+b.Source.Identity.SourceTemplateKey);
    Check(b.Client.OriginalResources.Count==9&&b.Client.Animations.Count==5,"complete resources "+b.Source.Identity.SourceTemplateKey);
    Check(b.Source.Identity.TemplateRowSha256!=b.Source.RawRowIncludingNewlineSha256,"row content and newline hash distinct "+b.Source.Identity.SourceTemplateKey);
    Check(ReferenceEquals(b,catalog.ResolveRequired(b.Source.Identity)),"stable canonical lookup "+b.Source.Identity.SourceTemplateKey);
    Check(!b.OrdinaryWorldActivation&&b.HistoricalForeignKeyStatus=="UNKNOWN","binding is display only "+b.Source.Identity.SourceTemplateKey);
}
var white=catalog.Bindings.Single(x=>x.Source.Identity.SourceTemplateKey=="小白兔");
Check(white.Client.ClientName=="野兔","display name is not source template key");
var unknowns=new[]{
 white.Source.Identity with{SourceGsMapId=8},white.Source.Identity with{SourceTemplateKey="野兔"},
 white.Source.Identity with{SourceTemplateKey="小白兔 "},white.Source.Identity with{SourceTemplateKey="无赖"},
 white.Source.Identity with{SourceTemplateLookupHash=1180},white.Source.Identity with{SourceRevisionSha1=new string('0',40)},
 white.Source.Identity with{TemplateTableSha256=new string('0',64)},white.Source.Identity with{TemplateRowSha256=white.Source.RawRowIncludingNewlineSha256}};
foreach(var (identity,index) in unknowns.Select((x,i)=>(x,i)))
{Check(!catalog.TryResolve(identity,out var no)&&no is null,"no fallback for identity variant "+index);Reject(()=>catalog.ResolveRequired(identity),"required lookup fails closed "+index,"source_identity_not_mapped");}

// Only one mapping's client object changes. Source arrays and original evidence bytes stay exact.
var beforeSource=JsonNode.Parse(original)!["mappings"]![0]!["source"]!.ToJsonString();
var remapped=Changed(doc=>Row(doc)["client"]=Client(doc,1).DeepClone());
var remappedCatalog=SourceVisualCatalog.Load(remapped,evidence);
var remappedWhite=remappedCatalog.ResolveRequired(white.Source.Identity);
Check(remappedWhite.Client.PrototypeId==1181&&remappedWhite.Client.ModelId==4100,"one JSON mapping edit changes actual parser output");
Check(remappedWhite.Source==white.Source,"mapping edit does not rewrite native source descriptor");
Check(JsonNode.Parse(remapped)!["mappings"]![0]!["source"]!.ToJsonString()==beforeSource,"mapping edit leaves source JSON unchanged");
Check(catalog.ResolveRequired(white.Source.Identity).Client.ModelId==4099,"existing catalog immutable after loading changed configuration");
Check(remappedCatalog.ConfigurationSha256!=catalog.ConfigurationSha256,"configuration edit produces distinct config identity");
Check(remappedCatalog.Bindings.Skip(1).Select(x=>x.Client.DescriptorId).SequenceEqual(catalog.Bindings.Skip(1).Select(x=>x.Client.DescriptorId)),"all other configured outputs unchanged");
// Duplicate target descriptors are explicit NEW choices, not duplicate source keys or automatic fallbacks.
Check(remappedCatalog.Bindings.Count(x=>x.Client.DescriptorId=="mobile-map8-prototype1181")==2,"explicit many-source-to-one-display allowed");
var reversed=Changed(doc=>{var a=doc["mappings"]!.AsArray();var saved=a.Reverse().Select(x=>x!.DeepClone()).ToArray();a.Clear();foreach(var x in saved)a.Add(x);});
Check(SourceVisualCatalog.Load(reversed,evidence).ResolveRequired(white.Source.Identity).Client.ModelId==4099,"lookup independent of JSON row order");

foreach(var key in new[]{"sourceRepository","sourceRevisionSha1","templateTablePath","templateTableSha256","templateTableGitBlob","clientRepository","clientRevisionSha1","clientWorlddbSha256","assetRepository","assetRevisionSha1","assetManifestGitBlob"})
    RejectEdit(doc=>{var value=doc["pins"]![key]!.GetValue<string>();doc["pins"]![key]=value.StartsWith("balbalbal")?"other/repo":key.EndsWith("Path")?"settings/other.txt":new string('0',value.Length);},"wrong pin rejected: "+key);
RejectEdit(d=>d["adapterPolicy"]="ORIGINAL","historical equivalence not silently claimed","adapter_policy");
RejectEdit(d=>d["historicalForeignKeyStatus"]="PROVEN","unknown status cannot become proven","adapter_policy");
RejectEdit(d=>d["ordinaryWorldActivation"]=true,"ordinary activation rejected","adapter_policy");
RejectEdit(d=>d["matchingPolicy"]="same-name","name auto match rejected","adapter_policy");
RejectEdit(d=>d["missingMappingPolicy"]="fallback-to-1183","fallback policy rejected","adapter_policy");
RejectEdit(d=>d["evidenceSha256"]=new string('0',64),"wrong evidence pin rejected","adapter_policy");
RejectEdit(d=>d["schemaVersion"]=2,"unknown schema rejected","adapter_policy");
RejectEdit(d=>d["schemaVersion"]="1","numeric string rejected");
RejectEdit(d=>d["adapterId"]="ORIGINAL-v1","adapter id identifies new policy","adapter_id");
RejectEdit(d=>d.Remove("ordinaryWorldActivation"),"missing false field cannot default","missing_json_member");
RejectEdit(d=>d["serverHp"]=42,"server attribute extension rejected","unknown_json_member");
RejectEdit(d=>d["mappings"]!.AsArray().RemoveAt(0),"missing mapping rejected","mapping_coverage");
RejectEdit(d=>{var a=d["mappings"]!.AsArray();a[4]=a[0]!.DeepClone();},"duplicate source mapping rejected","duplicate_source_mapping");
RejectEdit(d=>d["mappings"]!.AsArray().Add(Row(d).DeepClone()),"extra mapping rejected","mapping_coverage");
RejectEdit(d=>d["mappings"]=new JsonArray(),"empty mappings rejected","array_budget");
RejectEdit(d=>Source(d)["sourceTemplateKey"]="野兔","same-name substitution rejected","source_template_evidence");
RejectEdit(d=>Source(d)["sourceTemplateLookupHash"]=1180,"client id not native hash","source_template_evidence");
RejectEdit(d=>Source(d)["sourceGsMapId"]=8,"mobile map not source map","source_template_evidence");
RejectEdit(d=>Source(d)["templatePhysicalLine"]=328,"source line checked","source_template_evidence");
RejectEdit(d=>Source(d)["npcResType"]="无赖","source resource key checked","source_template_evidence");
RejectEdit(d=>Source(d)["templateRowSha256"]=white.Source.RawRowIncludingNewlineSha256,"line-ending convention explicit","source_template_evidence");
RejectEdit(d=>Source(d)["sourceRevisionSha1"]=new string('0',40),"row source revision pin checked","source_pin");
RejectEdit(d=>Source(d)["sourceTemplateLookupHash"]=4294967296L,"unsigned native hash overflow rejected");
RejectEdit(d=>Source(d)["sourceTemplateLookupHash"]=-1,"negative native hash rejected");
RejectEdit(d=>Source(d)["nativeX"]=1000,"visual config cannot carry source coordinate","unknown_json_member");
RejectEdit(d=>Client(d)["descriptorId"]="mobile-map8-prototype9999","unknown client descriptor rejected","client_descriptor_not_verified");
RejectEdit(d=>Client(d)["modelId"]=4058,"wrong model cannot become fallback","client_binding_mismatch");
RejectEdit(d=>Client(d)["prototypeId"]=1183,"wrong prototype rejected","client_binding_mismatch");
RejectEdit(d=>Client(d)["mobileMapId"]=105,"GS map not client map","client_binding_mismatch");
RejectEdit(d=>Client(d)["resourceName"]="monster_10019","wrong model resource rejected","client_binding_mismatch");
RejectEdit(d=>Client(d).Remove("resourceName"),"incomplete target declaration rejected","missing_json_member");
RejectEdit(d=>Client(d)["resourceName"]=null,"null resource rejected");
RejectEdit(d=>Client(d)["resourceName"]="","empty resource rejected","string_value");
RejectEdit(d=>Client(d)["ModelId"]=4099,"case alias rejected","unknown_json_member");
RejectEdit(d=>Row(d)["client"]=null,"null target rejected","object_required");
RejectEdit(d=>Row(d)["source"]=null,"null source rejected","object_required");

var text=Encoding.UTF8.GetString(original);
Reject(()=>SourceVisualCatalog.Load(Encoding.UTF8.GetBytes(text.Replace("\"schemaVersion\": 1","\"schemaVersion\": 1, \"schemaVersion\": 1")),evidence),"duplicate root property rejected","duplicate_json_member");
Reject(()=>SourceVisualCatalog.Load(Encoding.UTF8.GetBytes(text.Replace("\"modelId\": 4099","\"modelId\": 4099, \"modelId\": 4058")),evidence),"duplicate nested property rejected","duplicate_json_member");
Reject(()=>SourceVisualCatalog.Load(Encoding.UTF8.GetBytes(text+" {}"),evidence),"trailing JSON rejected");
Reject(()=>SourceVisualCatalog.Load(Encoding.UTF8.GetBytes("// comment\n"+text),evidence),"JSON comments rejected");
Reject(()=>SourceVisualCatalog.Load(Encoding.UTF8.GetBytes(text.TrimEnd().TrimEnd('}')+",}"),evidence),"trailing comma rejected");
Reject(()=>SourceVisualCatalog.Load(Encoding.UTF8.GetBytes("{"),evidence),"malformed JSON rejected");
Reject(()=>SourceVisualCatalog.Load(new byte[SourceVisualCatalog.MaximumJsonBytes+1],evidence),"configuration budget enforced","json_budget");
Reject(()=>SourceVisualCatalog.Load(original,new byte[SourceVisualCatalog.MaximumJsonBytes+1]),"evidence budget enforced","json_budget");
Reject(()=>SourceVisualCatalog.Load(System.Array.Empty<byte>(),evidence),"empty input rejected","json_budget");

var tampered=JsonNode.Parse(evidence)!;
tampered["clientDescriptors"]![0]!["originalResources"]!.AsArray().RemoveAt(0);
Reject(()=>SourceVisualCatalog.Load(original,Encoding.UTF8.GetBytes(tampered.ToJsonString())),"incomplete original resource evidence rejected","evidence_digest");
tampered=JsonNode.Parse(evidence)!;tampered["clientDescriptors"]![0]!["sceneGitBlob"]=new string('0',40);
Reject(()=>SourceVisualCatalog.Load(original,Encoding.UTF8.GetBytes(tampered.ToJsonString())),"wrong resource blob evidence rejected","evidence_digest");
var callerBytes=(byte[])original.Clone();var snapshot=SourceVisualCatalog.Load(callerBytes,evidence);System.Array.Fill(callerBytes,(byte)0);
Check(snapshot.ResolveRequired(white.Source.Identity).Client.ModelId==4099,"caller buffer mutation cannot change validated snapshot");
try{((IList)catalog.Bindings)[0]=null;throw new Exception("mutable bindings");}catch(NotSupportedException){Check(true,"binding collection immutable");}
try{((IList)white.Client.Animations)[0]="bad";throw new Exception("mutable animations");}catch(NotSupportedException){Check(true,"animation collection immutable");}
try{((IList)white.Client.OriginalResources)[0]=null;throw new Exception("mutable resources");}catch(NotSupportedException){Check(true,"resource collection immutable");}
var concurrent=await Task.WhenAll(Enumerable.Range(0,16).Select(_=>Task.Run(()=>SourceVisualCatalog.Load(original,evidence).ResolveRequired(white.Source.Identity).Client.ModelId)));
Check(concurrent.All(x=>x==4099),"parallel loads produce deterministic descriptors");

var output=new{status="PASS",checks=checks.Count,configurationSha256=catalog.ConfigurationSha256,evidenceSha256=SourceVisualCatalog.VerifiedEvidenceSha256,
 configurationEditProof=new{sourceKey=white.Source.Identity.SourceTemplateKey,beforeModel=white.Client.ModelId,afterModel=remappedWhite.Client.ModelId,sourceUnchanged=remappedWhite.Source==white.Source},
 ordinaryWorldActivated=false,rendered=false,fullRepositoryBuild=false,details=checks};
Console.WriteLine(JsonSerializer.Serialize(output,new JsonSerializerOptions{WriteIndented=true}));
