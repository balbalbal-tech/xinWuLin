using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.Shared;
string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
void Record(string step,object evidence)=>Console.WriteLine(JsonSerializer.Serialize(new {step,evidence}));
// Verify reviewed production source identity before invoking any Host consumer.
if(args.Length!=2||args[0]!="--source-root")throw new ArgumentException("usage: --source-root <repository-root>");
string sourceRoot=Path.GetFullPath(args[1]);
byte[] expectedBytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"expected.v1.json"));
if(Hash(expectedBytes)!="44bad5e96ae0aa43f5def28dc51d96354a4a16f8c959d2c20f2d322a17bfaefd")throw new InvalidDataException("preflight_manifest_pin");
using var expectedDocument=JsonDocument.Parse(expectedBytes);
var expected=expectedDocument.RootElement;
foreach(var pin in expected.GetProperty("reviewedSourceFiles").EnumerateArray()) {
 var bytes=File.ReadAllBytes(Path.Combine(sourceRoot,pin.GetProperty("path").GetString()!));
 if(Hash(bytes)!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_source_pin:"+pin.GetProperty("path").GetString());
}
var assemblies=new[]{typeof(MobileMapDefinition).Assembly,typeof(RuntimeSkillCostSource).Assembly};
foreach(var pin in expected.GetProperty("resources").EnumerateArray()) {
 string name=pin.GetProperty("name").GetString()!;
 var owners=assemblies.Where(a=>a.GetManifestResourceNames().Contains(name)).ToArray();
 if(owners.Length!=1)throw new InvalidDataException("preflight_resource_owner:"+name);
 using var stream=owners[0].GetManifestResourceStream(name)!;using var memory=new MemoryStream();stream.CopyTo(memory);
 if(memory.Length!=pin.GetProperty("bytes").GetInt64()||Hash(memory.ToArray())!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("preflight_resource_pin:"+name);
}
if(Hash(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,MobileSkillRuntimeConfiguration.RelativePath)))!=expected.GetProperty("runtimeConfigurationSha256").GetString())throw new InvalidDataException("preflight_runtime_configuration_pin");
foreach(var pin in expected.GetProperty("runtimeSources").EnumerateArray()) {
 byte[] bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"config/runtime-skill-sources",pin.GetProperty("LocalPath").GetString()!));
 if(bytes.Length!=pin.GetProperty("Bytes").GetInt32()||Hash(bytes)!=pin.GetProperty("Sha256").GetString())throw new InvalidDataException("preflight_runtime_source_pin");
}
Record("checkpointPins",new {sources=expected.GetProperty("reviewedSourceFiles").GetArrayLength(),resources=expected.GetProperty("resources").GetArrayLength(),runtimeSources=expected.GetProperty("runtimeSources").GetArrayLength()});
RuntimeSkillCostSource.ValidateStartup();
var config=MobileSkillRuntimeConfiguration.Current;
if(config.Rows.Count!=26)throw new InvalidDataException("expected_26_runtime_rows");
Record("ValidateStartup",new {status="pass",rows=config.Rows.Count,config.Identity,config.SourceProfile});
var pins=config.Rows.Select(r=>r.Source).Concat(new[]{config.Table,config.Helper,config.EffectiveGasTable}).DistinctBy(p=>p.LocalPath).ToArray();
Record("deployedRuntimeSources",pins.Select(p=>new {p.LocalPath,p.Bytes,p.Sha256,p.GitBlob}));
Record("maps",new[]{MobileMapDefinition.Resolve(25),MobileMapDefinition.Resolve(8),MobileMapDefinition.ResolveOfflineCandidate(9)}.Select(m=>new{m.MobileMapId,m.SourceGsMapId,m.ResourceMapId}));
Record("portalPolicy",new[]{MobileWalkPortal.ForMap(25),MobileWalkPortal.ForMap(8)}.Select(p=>new{p.SourceMapId,p.TargetMapId}));
var items=SourceItemConfiguration.Current;
Record("itemConfiguration",new{items.NumericDescriptorRows,tables=items.Document.GetProperty("tables").GetArrayLength(),sha256=SourceItemConfiguration.TrustedRawSha256});
foreach(string path in new[]{"settings/item/weapon.txt","settings/item/cloth.txt","settings/item/other.txt"}) {
 var table=items.Document.GetProperty("tables").EnumerateArray().Single(t=>t.GetProperty("sourcePath").GetString()==path);
 var bytes=CanonicalItemSourceBytes.ReadTable(items,path,table.GetProperty("sha256").GetString()!,2_000_000);
 Record("canonicalItemSource",new{path,bytes=bytes.Length,sha256=Hash(bytes)});
}
Record("weaponShippingCatalog",new {rows=GsWeaponSourceCatalog.Shipping.Rows.Count,columns=GsWeaponSourceCatalog.Shipping.Headers.Count});
Record("skillCatalog",new {rows=SourceSkillConfiguration.Current.Skills.Count,columns=SourceSkillConfiguration.Current.Columns.Count});
foreach(int id in new[]{35,1228}) {var row=SourceSkillConfiguration.Current.Require(id);Record("selectedSkillRow",new{row.SourceSkillId,row.SourceLine,row.RawRowSha256,row.MaxLevel});}
Record("learningParameters",new[]{new {id=35,parameters=ConfiguredLearningExperience.Luohan},new {id=1228,parameters=ConfiguredLearningExperience.Existing1228}});
foreach(var assembly in new[]{typeof(MobileMapDefinition).Assembly,typeof(RuntimeSkillCostSource).Assembly}) {
 foreach(var name in assembly.GetManifestResourceNames().Where(n=>n.StartsWith("MobileMapPolicy.")||n.StartsWith("MobilePortalPolicy.")||n.StartsWith("SourceItems.FullConfiguration")||n.StartsWith("SourceSkills.")||n=="MobileSkillRuntime.ExecutionTemplates")) {
 using var stream=assembly.GetManifestResourceStream(name)!; using var memory=new MemoryStream(); stream.CopyTo(memory);Record("deployedResource",new {name,bytes=memory.Length,sha256=Hash(memory.ToArray())});
 }
}
Record("complete",new{status="pass",scope="readonly configuration preflight; no gameplay/store/listener/RNG/Lua execution"});
