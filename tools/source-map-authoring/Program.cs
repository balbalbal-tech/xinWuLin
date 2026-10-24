using System.Security.Cryptography;
using System.IO.Compression;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.SourceMapDefinitions;
using Jianxia2.Shared.SourceWorld;

if(args.Length!=4||args[0] is not("export" or "verify"))throw new ArgumentException("export|verify DEFINITIONS_ROOT PRIVATE_BINDING_INDEX OUTPUT_CATALOG");
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true,PropertyNameCaseInsensitive=false,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=64};json.Converters.Add(new JsonStringEnumConverter());
byte[] Read(string path,int maximum){using var stream=new FileStream(Path.GetFullPath(path),FileMode.Open,FileAccess.Read,FileShare.Read);if(stream.Length<1||stream.Length>maximum)throw new InvalidDataException("authoring_input_budget");byte[] bytes=new byte[checked((int)stream.Length)];stream.ReadExactly(bytes);if(stream.ReadByte()!=-1)throw new InvalidDataException("authoring_input_changed");return bytes;}
string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
void Unique(JsonElement value){if(value.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in value.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("duplicate_json_property");Unique(p.Value);}}else if(value.ValueKind==JsonValueKind.Array)foreach(var e in value.EnumerateArray())Unique(e);}
var root=Path.GetFullPath(args[1]);var definitions=SourceMapDefinitionCompiler.Compile(new(Read(Path.Combine(root,"raw/maps__map_list.ini"),16000000),Read(Path.Combine(root,"raw/servercfg.ini"),16000000),Read(Path.Combine(root,"raw/maps__worldset_1.ini"),16000000),Read(Path.Combine(root,"effective-map-catalog.json"),16000000)));
byte[] indexBytes=Read(args[2],65536);using(var doc=JsonDocument.Parse(indexBytes))Unique(doc.RootElement);
var index=JsonSerializer.Deserialize<BindingIndex>(indexBytes,json)??throw new InvalidDataException("binding_index");if(index.Version!=1||index.Kind!="NEW-explicit-map-authoring-inputs-v1"||index.Bindings is null||index.Bindings.Length>16)throw new InvalidDataException("binding_index_scope");
var bindings=new Dictionary<int,object>();
foreach(var input in index.Bindings)
{
 if(input is null||!Path.IsPathFullyQualified(input.ConfigurationPath)||!Path.IsPathFullyQualified(input.NavigationPath))throw new InvalidDataException("explicit_binding_locator");
 byte[] config=Read(input.ConfigurationPath,SourceSingleMapDisplayProfile.MaximumConfigurationBytes),nav=Read(input.NavigationPath,SourceSingleMapDisplayProfile.MaximumNavigationBytes);
 if(Hash(config)!=input.ConfigurationSha256||Hash(nav)!=input.NavigationSha256)throw new InvalidDataException("explicit_binding_pin");
 var plan=SourceSingleMapDisplayProfile.Compile(config,input.ConfigurationSha256,nav);var definition=definitions.Find(plan.Definition.SourceGsMapId)??throw new InvalidDataException("unknown_source_map");
 if(plan.DefinitionPlanIdentitySha256!=definitions.IdentitySha256||plan.SourceDefinitionIdentitySha256!=definition.IdentitySha256||plan.SourceRevisionSha1!=definitions.SourceRevisionSha1)throw new InvalidDataException("binding_source_identity");
 using var document=JsonDocument.Parse(config);Unique(document.RootElement);
 if(!bindings.TryAdd(definition.SourceGsMapId,new{status="ExplicitNewSemanticAssociation",originalForeignKey="Unknown",clientMapId=plan.Definition.MobileMapId,clientResourceMapId=plan.Definition.ResourceMapId,configurationSha256=input.ConfigurationSha256,navigationSha256=input.NavigationSha256,domainPlanIdentity=plan.Identity,configuration=document.RootElement.Clone(),runtimeActivation=false,rendererReadiness="UnverifiedResourceClosure",originalNativeFootprint="Unknown"}))throw new InvalidDataException("duplicate_source_binding");
}
var maps=definitions.Maps.Select(map=>new{
 key=definitions.SourceRevisionSha1+":"+map.SourceGsMapId,sourceGsMapId=map.SourceGsMapId,sourceRevisionSha1=definitions.SourceRevisionSha1,
 sourceDefinitionIdentitySha256=map.IdentitySha256,sourceStemIdentitySha256=map.SourceStemIdentitySha256,sourceStem=map.SourceStem,
 selectedByServer1=map.WorldsetSelection.SelectedCandidate,configurationCoverage="SourceDefinitionConfigured",
 sourceEvidence=map,clientBinding=bindings.GetValueOrDefault(map.SourceGsMapId),
 readiness=bindings.ContainsKey(map.SourceGsMapId)?"BlockedUntilPopulationAndResourcesAndRuntimeAdmission":"BlockedUnknownClientAssociationProjectionNavigationEntry",
 runtimeActivation=false,originalNativeFootprint=(string?)null,
 npcAndMonsterPlacementPolicy="PreserveNativeSourceCoordinatesAndFullOriginIdentity",
 sourceModelMapping=(string?)null,unknownModelPolicy="NEW-explicit-unified-client-fallback-not-original-mapping",
 taskContactPolicy="RequireExactSourceOriginAndCurrentRuntimeContact-NoNameOnlyJoin"
}).ToArray();
var output=new{version=1,profile="NEW-all-source-map-authoring-catalog-v1",stage="configuration-only-no-runtime-activation",sourceRevisionSha1=definitions.SourceRevisionSha1,definitionPlanIdentitySha256=definitions.IdentitySha256,inputWitnesses=definitions.InputWitnesses,mapCount=maps.Length,selectedServer1Count=definitions.ServerSelectedCandidateCount,explicitNewClientBindings=bindings.Count,blockedUnknownClientBindings=maps.Length-bindings.Count,allOriginalRegionPayloadsVerified=false,allClientResourcesVerified=false,runtimeActivation=false,maps};
byte[] expected=JsonSerializer.SerializeToUtf8Bytes(output,json);if(expected.Length>16*1024*1024||maps.Length!=693||definitions.ServerSelectedCandidateCount!=318||maps.Select(m=>m.key).Distinct(StringComparer.Ordinal).Count()!=maps.Length)throw new InvalidDataException("pinned_catalog_integrity");
if(!args[3].EndsWith(".json.gz",StringComparison.Ordinal))throw new InvalidDataException("catalog_gzip_extension_required");
byte[] compressed;
using(var memory=new MemoryStream()){using(var gzip=new GZipStream(memory,CompressionLevel.SmallestSize,true))gzip.Write(expected);compressed=memory.ToArray();}
if(compressed.Length>2*1024*1024)throw new InvalidDataException("compressed_catalog_budget");
if(args[0]=="export")
{
 string destination=Path.GetFullPath(args[3]);Directory.CreateDirectory(Path.GetDirectoryName(destination)!);using var stream=new FileStream(destination,FileMode.CreateNew,FileAccess.Write,FileShare.None);stream.Write(compressed);stream.Flush(true);
}
else
{
 byte[] actual=Read(args[3],2*1024*1024);using var packed=new MemoryStream(actual,false);using var gzip=new GZipStream(packed,CompressionMode.Decompress);using var decoded=new MemoryStream();byte[] buffer=new byte[65536];int count;
 while((count=gzip.Read(buffer,0,(int)Math.Min(buffer.Length,16L*1024*1024+1-decoded.Length)))>0){decoded.Write(buffer,0,count);if(decoded.Length>16L*1024*1024)throw new InvalidDataException("decoded_catalog_budget");}
 byte[] raw=decoded.ToArray();using var document=JsonDocument.Parse(raw);Unique(document.RootElement);
 if(!raw.AsSpan().SequenceEqual(expected)||!actual.AsSpan().SequenceEqual(compressed))throw new InvalidDataException("catalog_schema_or_integrity_drift");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="configuration-integrity-passed",mode=args[0],maps=maps.Length,selected=definitions.ServerSelectedCandidateCount,explicitNewBindings=bindings.Count,blockedUnknownBindings=maps.Length-bindings.Count,sha256=Hash(compressed),bytes=compressed.Length,decodedSha256=Hash(expected),decodedBytes=expected.Length,functionalTestsRun=false,runtimeActivation=false}));
sealed record BindingIndex(int Version,string Kind,BindingInput[] Bindings);
sealed record BindingInput(string ConfigurationPath,string ConfigurationSha256,string NavigationPath,string NavigationSha256);
