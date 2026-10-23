using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.SourcePresentationAuthoring;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.BusinessHost;
if(args.Length!=3||args.Any(x=>!Path.IsPathFullyQualified(x)))throw new ArgumentException("fixed request, dynamic request, fresh output root");
if(Directory.Exists(args[2])||File.Exists(args[2]))throw new IOException("test output exists");Directory.CreateDirectory(args[2]);
int checks=0;void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);checks++;}
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
int seq=0;
void Reject(string name,Action<JsonObject> mutate,bool badRequestPin=false)
{
 var request=JsonNode.Parse(File.ReadAllBytes(args[1]))!.AsObject();mutate(request);string input=Path.Combine(args[2],"request-"+(++seq)+".json"),output=Path.Combine(args[2],"reject-"+seq);
 byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(request);File.WriteAllBytes(input,bytes);
 try{SourcePresentationAuthor.Run(input,badRequestPin?new string('0',64):Hash(bytes),output);throw new Exception("accepted:"+name);}
 catch(Exception e)when(e is InvalidDataException or JsonException or ArgumentException or IOException){Check(!File.Exists(Path.Combine(output,"READY.json")),name+":no ready");}
}
foreach(var (input,name) in new[]{(args[0],"fixed"),(args[1],"dynamic")})
{
 string output=Path.Combine(args[2],name);var bytes=File.ReadAllBytes(input);SourcePresentationAuthor.Run(input,Hash(bytes),output);
 Check(File.Exists(Path.Combine(output,"READY.json")),name+" ready");
 var client=JsonNode.Parse(File.ReadAllBytes(Path.Combine(output,"client-arguments.json")))!;
 Check(client["scene"]!.GetValue<string>()=="res://Business/Business.tscn"&&client["godotArgumentSeparator"]!.GetValue<string>()=="--",name+" scene");
 var argv=client["userArguments"]!.AsArray().Select(x=>x!.GetValue<string>()).ToArray();var parsed=MobileSourceWorldLaunchOptions.ParseConfigurations(argv,true);
 Check(parsed.Dynamic is not null,name+" production client parser");Check(parsed.Fixed is not null,name+" fixed contract explicit");
 Check(parsed.Dynamic!.Identity.SourceInventorySha256==parsed.Fixed!.Identity.SourceInventorySha256,name+" inventory");
 Check(name=="fixed"?parsed.Dynamic.Templates.Count==0:parsed.Dynamic.Templates.Count==5,name+" source template count");
 var host=JsonNode.Parse(File.ReadAllBytes(Path.Combine(output,"host-arguments.json")))!["arguments"]!.AsArray().Select(x=>x!.GetValue<string>()).ToArray();
 Check(MobileBootstrapLaunch.Parse(host)!.SourceWorld!.Identity==parsed.Dynamic.Identity,name+" host client identity");
 var req=JsonNode.Parse(bytes)!;
 var oldEvidence=JsonNode.Parse(File.ReadAllBytes(req["descriptorEvidencePath"]!.GetValue<string>()))!["sourceTemplates"]!.AsArray();
 var producedEvidence=JsonNode.Parse(File.ReadAllBytes(Path.Combine(output,"inputs",name=="fixed"?"fixed-evidence.json":"dynamic-evidence.json")))!["sourceTemplates"]!.AsArray();
 Check(oldEvidence.Count==producedEvidence.Count,name+" independent reviewed source evidence count");
 foreach(var row in producedEvidence){var matches=oldEvidence.Where(x=>x!["sourceTemplateLookupHash"]!.GetValue<uint>()==row!["sourceTemplateLookupHash"]!.GetValue<uint>()).ToArray();Check(matches.Length==1&&JsonNode.DeepEquals(matches[0],row),name+" independently reviewed exact source row");}
 Check(!Directory.Exists(req["saveDirectory"]!.GetValue<string>()),name+" no save created");
 var result=JsonNode.Parse(File.ReadAllBytes(Path.Combine(output,"preflight-result.json")))!;
 Check(result["fixedRecords"]!.GetValue<int>()==(name=="fixed"?38:10),name+" original fixed count");
 Check(result["fixedPreallocationReady"]!.GetValue<int>()==(name=="fixed"?38:0),name+" original kind guard");
 Check(result["sourceAttempts"]!.GetValue<int>()==(name=="fixed"?0:351),name+" source attempts");
 var manifest=JsonNode.Parse(File.ReadAllBytes(Path.Combine(output,"output-manifest.json")))!;
 foreach(var f in manifest["files"]!.AsArray()){var actual=File.ReadAllBytes(Path.Combine(output,f!["path"]!.GetValue<string>()));Check(actual.Length==f["bytes"]!.GetValue<long>()&&Hash(actual)==f["sha256"]!.GetValue<string>(),name+" output hash");}
 Check(JsonNode.Parse(File.ReadAllBytes(Path.Combine(output,"READY.json")))!["outputManifestSha256"]!.GetValue<string>()==Hash(File.ReadAllBytes(Path.Combine(output,"output-manifest.json"))),name+" ready manifest");
 byte[] old=File.ReadAllBytes(Path.Combine(output,"READY.json"));try{SourcePresentationAuthor.Run(input,Hash(bytes),output);throw new Exception("overwrite accepted");}catch(InvalidDataException){Check(old.SequenceEqual(File.ReadAllBytes(Path.Combine(output,"READY.json"))),name+" no overwrite");}
}
Reject("external request pin",_=>{},true);
Reject("missing field",r=>r.Remove("port"));Reject("unknown field",r=>r["execute"]=true);
Reject("mode",r=>r["mode"]="game");Reject("map",r=>r["sourceGsMapId"]=100);Reject("descriptor map",r=>r["mobileMapId"]=25);
Reject("wrong envelope pin",r=>r["envelopeSha256"]=new string('0',64));Reject("wrong resource evidence pin",r=>r["descriptorEvidenceSha256"]=new string('0',64));
Reject("relative path",r=>r["mapsPath"]="maps_s.pak");Reject("dotdot path",r=>r["mapsPath"]=Path.Combine(args[2],"..","maps_s.pak"));
Reject("wrong port",r=>r["port"]=0);Reject("unknown descriptor",r=>r["descriptorId"]="unknown");
string symlink=Path.Combine(args[2],"source-link");File.CreateSymbolicLink(symlink,JsonNode.Parse(File.ReadAllBytes(args[1]))!["mapsPath"]!.GetValue<string>());Reject("symlink",r=>r["mapsPath"]=symlink);
string existingSave=Path.Combine(args[2],"existing-save");Directory.CreateDirectory(existingSave);File.WriteAllText(Path.Combine(existingSave,"sentinel"),"keep");Reject("existing save",r=>r["saveDirectory"]=existingSave);Check(File.ReadAllText(Path.Combine(existingSave,"sentinel"))=="keep","save untouched");
// These mutations are deliberately re-pinned test inputs, not production authorization.
void EnvelopeReject(string name,Action<JsonObject> change){Reject(name,r=>{var e=JsonNode.Parse(File.ReadAllBytes(r["envelopePath"]!.GetValue<string>()))!.AsObject();change(e["inputs"]!.AsObject());var b=JsonSerializer.SerializeToUtf8Bytes(e);var p=Path.Combine(args[2],"envelope-"+Guid.NewGuid().ToString("N")+".json");File.WriteAllBytes(p,b);r["envelopePath"]=p;r["envelopeSha256"]=Hash(b);});}
EnvelopeReject("source inventory",e=>e["sourceInventorySha256"]=new string('0',64));EnvelopeReject("source revision",e=>e["sourceRevisionSha1"]=new string('0',40));
EnvelopeReject("unsupported overlays",e=>e["mapSourceOverlays"]=new JsonArray());EnvelopeReject("unsupported reader",e=>e["readerCompatibilityMode"]="unknown");
EnvelopeReject("unknown envelope field",e=>e["unsafe"]=true);
Reject("nonempty mapping",r=>{var c=JsonNode.Parse(File.ReadAllBytes(r["descriptorCatalogPath"]!.GetValue<string>()))!;c["mappings"]!.AsArray().Add(new JsonObject());var b=JsonSerializer.SerializeToUtf8Bytes(c);string p=Path.Combine(args[2],"mapped.json");File.WriteAllBytes(p,b);r["descriptorCatalogPath"]=p;r["descriptorCatalogSha256"]=Hash(b);});
foreach(string pin in new[]{"envelopeSha256","dynamicCatalogSha256","descriptorCatalogSha256","descriptorEvidenceSha256","hostProjectionSha256","adventureNavigationSha256"}){Reject("missing "+pin,r=>r.Remove(pin));Reject("null "+pin,r=>r[pin]=null);Reject("malformed "+pin,r=>r[pin]="not-a-hash");}
Reject("null fixed pin",r=>r["fixedCatalogSha256"]=null);
try{SourcePresentationAuthor.Run(args[1],null!,Path.Combine(args[2],"null-request-pin"));throw new Exception("null external pin accepted");}catch(InvalidDataException){checks++;}
Reject("null path",r=>r["mapsPath"]=null);
EnvelopeReject("unknown profile",e=>e["profile"]="unknown");
EnvelopeReject("duplicate source virtual path",e=>e["looseFiles"]![1]!["virtualPath"]=e["looseFiles"]![0]!["virtualPath"]!.DeepClone());
EnvelopeReject("wrong source file pin",e=>e["looseFiles"]![1]!["sha256"]=new string('0',64));
EnvelopeReject("wrong binding pin",e=>e["runtimeMapBinding"]!["configurationSha256"]=new string('0',64));
EnvelopeReject("unsupported join policy",e=>e["joinExclusions"]=new JsonObject());
Reject("late projection hash valid but wrong schema",r=>{var b=System.Text.Encoding.UTF8.GetBytes("{}");var p=Path.Combine(args[2],"bad-projection.json");File.WriteAllBytes(p,b);r["hostProjectionPath"]=p;r["hostProjectionSha256"]=Hash(b);});
// Test-owned resource copy only. Original shared fixture bytes are never changed.
string assets=Path.Combine(args[2],"bad-assets");var goodRoot=JsonNode.Parse(File.ReadAllBytes(args[1]))!["assetRoot"]!.GetValue<string>();
foreach(string relative in new[]{"assets/characters/manifest.json","assets/characters/npc_10070.gltf","assets/characters/npc_10070.bin","assets/characters/textures/158eccdb9efa506b.png"}){string to=Path.Combine(assets,relative);Directory.CreateDirectory(Path.GetDirectoryName(to)!);File.Copy(Path.Combine(goodRoot,relative),to);}
string buffer=Path.Combine(assets,"assets/characters/npc_10070.bin");var corrupt=File.ReadAllBytes(buffer);corrupt[0]^=1;File.WriteAllBytes(buffer,corrupt);Reject("corrupt asset",r=>r["assetRoot"]=assets);
var original=File.ReadAllText(args[1]);var dup=original.Replace("\"version\": 1","\"version\": 1, \"version\": 1",StringComparison.Ordinal);Check(dup!=original,"duplicate fixture");var dupPath=Path.Combine(args[2],"duplicate.json");File.WriteAllText(dupPath,dup);try{SourcePresentationAuthor.Run(dupPath,Hash(File.ReadAllBytes(dupPath)),Path.Combine(args[2],"duplicate-output"));throw new Exception("duplicate accepted");}catch(InvalidDataException){checks++;}
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,realGs100FixedRecords=38,realGs105ConfiguredAttempts=351,gameRun=false,listenerOpened=false,godotUiExecuted=false}));
