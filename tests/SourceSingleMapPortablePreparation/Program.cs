using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.SourceMapDefinitions;
if(args.Length!=7)throw new ArgumentException("definitions config nav maps old-envelope scratch output");
int checks=0;var refusals=new List<string>();void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){try{action();}catch(Exception e)when(e is InvalidDataException or IOException or ArgumentException or JsonException or NotSupportedException){refusals.Add(label);Check(true,label);return;}throw new InvalidDataException("accepted:"+label);}
string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
byte[] Read(string p,int max)=>SourceWorldStartup.ReadBounded(p,max);
var defs=SourceMapDefinitionCompiler.Compile(new(Read(Path.Combine(args[0],"raw/maps__map_list.ini"),16000000),Read(Path.Combine(args[0],"raw/servercfg.ini"),16000000),Read(Path.Combine(args[0],"raw/maps__worldset_1.ini"),16000000),Read(Path.Combine(args[0],"effective-map-catalog.json"),16000000)));
var config=Read(args[1],32768);var nav=Read(args[2],64*1024*1024);var maps=Read(args[3],27162910);
var domainA=SourceSingleMapStartup.Prepare(config,Sha(config),defs,nav,maps);var domainB=SourceSingleMapStartup.Prepare(config,Sha(config),defs,nav,maps);
var options=new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=false};
var originalBytes=Read(args[4],65536);var original=JsonSerializer.Deserialize<SourceWorldPreparationEnvelope>(originalBytes,options)!;
var old=SourceSingleMapPopulationPreparation.Prepare(domainA,defs,args[4],Sha(originalBytes));
string scratch=Path.Combine(Path.GetFullPath(args[5]),Guid.NewGuid().ToString("N"));Directory.CreateDirectory(scratch);
string a=Path.Combine(scratch,"root-a-"+Guid.NewGuid().ToString("N")),b=Path.Combine(scratch,"different-root-b-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(a);Directory.CreateDirectory(b);
var files=new List<SourceSingleMapPortableFile>();var content=new Dictionary<string,byte[]>();
string Add(string source,string logical){byte[] bytes=Read(source,16*1024*1024);files.Add(new(logical,bytes.Length,Sha(bytes)));content.Add(logical,bytes);return logical;}
var input=original.Inputs;var inputs=input with {LooseFiles=input.LooseFiles.Select((x,i)=>x with{Path=Add(x.Path,$"inputs/loose-{i}.bin")}).ToArray(),VisualCatalogPath=Add(input.VisualCatalogPath,"inputs/dynamic-catalog.json"),VisualEvidencePath=Add(input.VisualEvidencePath,"inputs/dynamic-evidence.json"),FixedPopulation=input.FixedPopulation! with{VisualCatalogPath=Add(input.FixedPopulation!.VisualCatalogPath,"inputs/fixed-catalog.json"),VisualEvidencePath=Add(input.FixedPopulation.VisualEvidencePath,"inputs/fixed-evidence.json")}};
var portable=new SourceSingleMapPortablePopulationEnvelope(1,SourceSingleMapPopulationPreparation.PortableKind,inputs,files.OrderBy(x=>x.Path,StringComparer.Ordinal).ToArray());
var canonical=JsonSerializer.SerializeToUtf8Bytes(portable,options);string pin=Sha(canonical);
void Materialize(string root){foreach(var (path,bytes) in content){string destination=Path.Combine(root,path);Directory.CreateDirectory(Path.GetDirectoryName(destination)!);File.WriteAllBytes(destination,bytes);}File.WriteAllBytes(Path.Combine(root,"population.json"),canonical);}
Materialize(a);Materialize(b);
SourceSingleMapPopulationPreparation Prepare(string root,SourceSingleMapPreparation domain)=>SourceSingleMapPopulationPreparation.PreparePortable(domain,defs,Path.Combine(root,"population.json"),pin,root);
var pa=Prepare(a,domainA);var pb=Prepare(b,domainB);
Check(!ReferenceEquals(domainA.Plan.Definition,domainB.Plan.Definition)&&domainA.Plan.Identity==domainB.Plan.Identity,"separate_strict_domain_objects_same_identity");
Directory.CreateDirectory(Path.Combine(scratch,"public-contracts"));File.WriteAllBytes(Path.Combine(scratch,"public-contracts/source-world.json"),WireJson.Encode(pa.Startup.PublicContract));File.WriteAllBytes(Path.Combine(scratch,"public-contracts/source-fixed.json"),SourceFixedWire.Encode(pa.Startup.FixedPublicContract));
Check(pa.Identity==pb.Identity,"relocation_entire_population_identity_equal");
Check(pa.Identity.PreparationSha256==pin&&pa.Identity.PreparationSha256!=old.Identity.PreparationSha256,"portable_identity_is_canonical_not_old_absolute_envelope_hash");
Check(pa.Startup.Identity==pb.Startup.Identity&&pa.Startup.Identity==old.Startup.Identity,"source_public_identity_unchanged_by_path_relocation");
Check(pa.Startup.Plan.IdentitySha256==pb.Startup.Plan.IdentitySha256&&pa.Startup.PlanV2!.IdentitySha256==pb.Startup.PlanV2!.IdentitySha256&&pa.Startup.FixedPopulation!.IdentitySha256==pb.Startup.FixedPopulation!.IdentitySha256,"all_dynamic_fixed_plan_identities_equal");
Check(pa.Bindings.IdentitySha256==pb.Bindings.IdentitySha256,"runtime_binding_identity_equal");
Check(WireJson.Encode(pa.Startup.PublicContract).SequenceEqual(WireJson.Encode(pb.Startup.PublicContract))&&WireJson.Encode(pa.Startup.FixedPublicContract).SequenceEqual(WireJson.Encode(pb.Startup.FixedPublicContract)),"dynamic_and_fixed_public_contract_bytes_equal");
Check(!Encoding.UTF8.GetString(WireJson.Encode(pa.Startup.PublicContract)).Contains(a,StringComparison.Ordinal)&&!Encoding.UTF8.GetString(canonical).Contains("/workspace/",StringComparison.Ordinal),"public_and_canonical_contract_no_cloud_absolute_paths");
Reject(()=>SourceSingleMapPopulationPreparation.PreparePortable(domainA,defs,Path.Combine(a,"population.json"),new string('0',64),a),"canonical_pin_mismatch");
void Mutate(string label,Action<JsonNode> mutate){string root=Path.Combine(scratch,label+"-"+Guid.NewGuid().ToString("N"));Materialize(root);var node=JsonNode.Parse(canonical)!;mutate(node);byte[] altered=JsonSerializer.SerializeToUtf8Bytes(node);File.WriteAllBytes(Path.Combine(root,"population.json"),altered);Reject(()=>SourceSingleMapPopulationPreparation.PreparePortable(domainA,defs,Path.Combine(root,"population.json"),Sha(altered),root),label);}
Mutate("traversal",n=>n["inputs"]!["visualCatalogPath"]="../outside.json");
Mutate("absolute_path",n=>n["inputs"]!["visualCatalogPath"]="/tmp/outside.json");
Mutate("windows_path",n=>n["inputs"]!["visualCatalogPath"]="C:\\outside.json");
Mutate("reserved_device",n=>n["inputs"]!["visualCatalogPath"]="inputs/CON.json");
Mutate("trailing_dot",n=>n["inputs"]!["visualCatalogPath"]="inputs/file.json.");
Mutate("encoded_path",n=>n["inputs"]!["visualCatalogPath"]="inputs/%2e%2e/outside.json");
Mutate("duplicate_logical_input",n=>n["inputs"]!["visualCatalogPath"]=n["inputs"]!["visualEvidencePath"]!.GetValue<string>());
Mutate("oversized_declared_input",n=>n["files"]![0]!["bytes"]=16*1024*1024+1);
Mutate("extra_unlisted_file",n=>n["files"]!.AsArray().Add(n["files"]![0]!.DeepClone()));
Mutate("unknown_field",n=>n["unknown"]=true);
Mutate("content_digest_drift",n=>n["files"]![0]!["sha256"]=new string('0',64));
string corrupt=Path.Combine(scratch,"corrupt");Materialize(corrupt);File.WriteAllBytes(Path.Combine(corrupt,files[0].Path),new byte[]{1});Reject(()=>Prepare(corrupt,domainA),"actual_content_size_or_hash_drift");
string duplicate=Path.Combine(scratch,"duplicate");Materialize(duplicate);var duplicated=Encoding.UTF8.GetBytes("{\"version\":1,"+Encoding.UTF8.GetString(canonical)[1..]);File.WriteAllBytes(Path.Combine(duplicate,"population.json"),duplicated);Reject(()=>SourceSingleMapPopulationPreparation.PreparePortable(domainA,defs,Path.Combine(duplicate,"population.json"),Sha(duplicated),duplicate),"duplicate_json_field");
if(OperatingSystem.IsLinux()){
 string link=Path.Combine(scratch,"link");Directory.CreateSymbolicLink(link,a);Reject(()=>SourceSingleMapPopulationPreparation.PreparePortable(domainA,defs,Path.Combine(a,"population.json"),pin,link),"root_symlink");
 string path=Path.Combine(b,files[0].Path);File.Move(path,path+".owned-copy");File.CreateSymbolicLink(path,path+".owned-copy");Reject(()=>Prepare(b,domainB),"input_symlink");
}
if(OperatingSystem.IsLinux())
{
 string fifo=Path.Combine(scratch,"blocked-fifo");Check(UnsafeFileProbe.MkFifo(fifo,384)==0,"test_fifo_created");
 Reject(()=>SourceSingleMapPopulationPreparation.ReadPortableRegularFile(fifo,1024),"fifo_refused_without_read_block");
 string owned=Path.Combine(scratch,"hardlink-original");File.WriteAllText(owned,"owned test bytes");string linked=Path.Combine(scratch,"hardlink-alias");Check(UnsafeFileProbe.Link(owned,linked)==0,"test_hardlink_created");
 Reject(()=>SourceSingleMapPopulationPreparation.ReadPortableRegularFile(linked,1024),"hardlink_alias_refused");
 Reject(()=>SourceSingleMapPopulationPreparation.ReadPortableRegularFile(scratch,1024),"directory_not_regular_file");
}
foreach(var file in files){string path=Path.Combine(a,file.Path);File.Move(path,path+".retained-check");}
var startup=SourceSingleMapStartup.Load(domainA,domainA.Plan.Identity,pa,pa.Identity);
Check(startup.Population!.Identity==pa.Identity,"Load_uses_retained_inputs_after_source_paths_disappear");
var result=new{status="passed",checks,refusals,map=domainA.Plan.Definition.MobileMapId,identity=pa.Identity,sourceIdentity=pa.Startup.Identity,canonicalPin=pin,portableInputBytes=files.Sum(x=>x.Bytes),listenerOpened=false,hostAllocated=false};
File.WriteAllText(args[6],JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine(JsonSerializer.Serialize(result));

static class UnsafeFileProbe
{
 [System.Runtime.InteropServices.DllImport("libc",EntryPoint="mkfifo")]internal static extern int MkFifo(string path,uint mode);
 [System.Runtime.InteropServices.DllImport("libc",EntryPoint="link")]internal static extern int Link(string source,string target);
}
