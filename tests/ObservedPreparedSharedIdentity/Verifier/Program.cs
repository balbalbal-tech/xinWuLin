using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;
static class Program
{
 static int checks;static readonly string Root=Path.GetFullPath("tests/ObservedPreparedSharedIdentity");
 static void Check(bool value,string label){if(!value)throw new InvalidDataException(label);Console.WriteLine($"PASS {++checks} {label}");}
 static string Hash(byte[] value)=>Convert.ToHexString(SHA256.HashData(value)).ToLowerInvariant();
 static string HashFile(string path)=>Hash(File.ReadAllBytes(path));
 static object VerifyAssembly(Assembly assembly,string expectedPath,string[] sources,string generatedRoot,string project,Dictionary<string,string> pins)
 {
  Check(Path.GetFullPath(assembly.Location)==Path.GetFullPath(expectedPath),project+" exact loaded output");
  using var pe=new PEReader(File.OpenRead(expectedPath));var md=pe.GetMetadataReader();Guid mvid=md.GetGuid(md.GetModuleDefinition().Mvid);Check(mvid==assembly.ManifestModule.ModuleVersionId,project+" loaded MVID matches PE");
  string pdb=Path.ChangeExtension(expectedPath,".pdb");using var stream=File.OpenRead(pdb);using var provider=MetadataReaderProvider.FromPortablePdbStream(stream);var reader=provider.GetMetadataReader();var id=reader.DebugMetadataHeader!.Id;
  var cvEntry=pe.ReadDebugDirectory().Single(x=>x.Type==DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(cvEntry);
  Check(cv.Guid==new Guid(id.AsSpan(0,16))&&cv.Age==1&&cvEntry.Stamp==System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(id.AsSpan(16,4)),project+" CodeView GUID Age Stamp match portable PDB");
  var checksum=pe.ReadPdbChecksumDebugDirectoryData(pe.ReadDebugDirectory().Single(x=>x.Type==DebugDirectoryEntryType.PdbChecksum));var bytes=File.ReadAllBytes(pdb);bytes.AsSpan(reader.DebugMetadataHeader.IdStartOffset,20).Clear();Check(checksum.AlgorithmName=="SHA256"&&checksum.Checksum.SequenceEqual(SHA256.HashData(bytes)),project+" normalized PDB checksum matches PE");
  var documents=reader.Documents.Select(x=>reader.GetDocument(x)).ToDictionary(x=>Path.GetFullPath(reader.GetString(x.Name)),x=>Convert.ToHexString(reader.GetBlobBytes(x.Hash)).ToLowerInvariant(),StringComparer.Ordinal);
  string[] generated=[project+".GlobalUsings.g.cs",project+".AssemblyInfo.cs",".NETCoreApp,Version=v8.0.AssemblyAttributes.cs"];var generatedPaths=generated.Select(x=>Path.Combine(generatedRoot,x)).ToArray();
  Check(new HashSet<string>(sources.Concat(generatedPaths),StringComparer.Ordinal).SetEquals(documents.Keys),project+" exact production/generated PDB document classification");
  foreach(string path in sources){Check(pins.TryGetValue(path,out var pinned)&&documents.TryGetValue(path,out var hash)&&hash==pinned&&HashFile(path)==pinned,project+" source identity "+Path.GetFileName(path));}
  foreach(string path in generatedPaths)Check(documents[path]==HashFile(path),project+" generated source identity "+Path.GetFileName(path));
  return new{assembly=assembly.GetName().Name,path=expectedPath,peSha256=HashFile(expectedPath),pdbSha256=HashFile(pdb),mvid,codeViewGuid=cv.Guid,codeViewAge=cv.Age,codeViewStamp=cvEntry.Stamp,documents};
 }
 static void Main()
 {
  var memory=GC.GetGCMemoryInfo();Console.WriteLine($"ACTUAL_VERIFIER_GC available={memory.TotalAvailableMemoryBytes}; DOTNET_GCHeapHardLimit={Environment.GetEnvironmentVariable("DOTNET_GCHeapHardLimit")}");
  Check(memory.TotalAvailableMemoryBytes>0&&memory.TotalAvailableMemoryBytes<=384L*1024*1024,"verifier runtime GC memory respects configured384MiB heap ceiling");
  using var closure=JsonDocument.Parse(File.ReadAllText(Path.Combine(Root,"closure.json")));var c=closure.RootElement;
  var pins=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(Path.Combine(Root,"input-pins.json")))!;
  var own=VerifyAssembly(typeof(Program).Assembly,Path.Combine(Root,"Verifier/bin/Release/net8.0/Verifier.dll"),[Path.Combine(Root,"Verifier/Program.cs")],Path.Combine(Root,"Verifier/obj/Release/net8.0"),"Verifier",pins);
  string file=Path.Combine(Root,"Build/bin/Release/net8.0/Jianxia2.Shared.dll");var shared=AssemblyLoadContext.Default.LoadFromAssemblyPath(file);string[] sources=c.GetProperty("sources").EnumerateArray().Select(x=>x.GetString()!).ToArray();Check(sources.Length==266,"candidate Shared source count266 with exact declared delta");
  var receipt=VerifyAssembly(shared,file,sources,Path.Combine(Root,"Build/obj/Release/net8.0"),"Jianxia2.Shared",pins);
  var resources=c.GetProperty("resources").EnumerateArray().ToArray();Check(resources.Length==11&&new HashSet<string>(resources.Select(x=>x.GetProperty("logical_name").GetString()!),StringComparer.Ordinal).SetEquals(shared.GetManifestResourceNames()),"all eleven exact logical resource names, no extra");
  var resourceProof=new Dictionary<string,string>();foreach(var resource in resources){string name=resource.GetProperty("logical_name").GetString()!,path=resource.GetProperty("path").GetString()!;using var resourceStream=shared.GetManifestResourceStream(name)??throw new InvalidDataException(name);string hash=Convert.ToHexString(SHA256.HashData(resourceStream)).ToLowerInvariant();Check(hash==pins[path]&&HashFile(path)==hash,"embedded resource bytes "+name);resourceProof[name]=hash;}
  foreach(var content in c.GetProperty("content").EnumerateArray()){string source=content.GetProperty("path").GetString()!,target=Path.Combine(Path.GetDirectoryName(file)!,content.GetProperty("link").GetString()!);Check(HashFile(target)==pins[source],"official linked content bytes");}
  const string ns="Jianxia2.Shared.ConfiguredWorld.";
  Check(shared.GetType(ns+"NewConfiguredAll31AttackResult")?.GetProperty("WindupFeedback") is not null,"current All31 WindupFeedback metadata present");
  foreach(string type in new[]{"NewConfiguredWorldJoinRequest","NewConfiguredWorldJoinResult"})foreach(string member in new[]{"WindupFeedbackMode","WindupPresentationMode"})Check(shared.GetType(ns+type)?.GetProperty(member) is not null,"current World metadata "+type+"."+member);
  Check(shared.GetType(ns+"NewConfiguredPreparedStrikeProtocol")?.GetField("Mode")?.GetRawConstantValue() as string=="NEW-configured-prepared-ordinary-strike-v1","formal v1 prepared contract included");
  Check(shared.GetType(ns+"NewConfiguredObservedPreparedStrikeProtocol")?.GetField("Mode")?.GetRawConstantValue() as string=="NEW-configured-observed-prepared-ordinary-strike-v2","candidate distinct v2 mode present");
  var codec=shared.GetType(ns+"NewConfiguredObservedPreparedStrikeRouteProtocol");
  Check(codec?.GetField("Request")?.GetRawConstantValue() is ushort request&&request==63073,"candidate v2 request63073");
  Check(codec?.GetField("Reply")?.GetRawConstantValue() is ushort reply&&reply==63074,"candidate v2 reply63074");
  foreach(string type in new[]{"NewConfiguredWorldJoinRequest","NewConfiguredWorldJoinResult"})
  {
   var member=shared.GetType(ns+type)?.GetProperty("ObservedPreparedStrikeMode");
   Check(member?.PropertyType==typeof(string),type+" v2 string field present");
   Check(member?.GetCustomAttribute<System.Text.Json.Serialization.JsonIgnoreAttribute>()?.Condition==System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,type+" v2 field explicit null omission metadata");
   var concrete=shared.GetType(ns+type)!;var value=JsonSerializer.Deserialize("{}",concrete)!;var options=new JsonSerializerOptions(JsonSerializerDefaults.Web);
   using(var absent=JsonDocument.Parse(JsonSerializer.Serialize(value,concrete,options)))Check(!absent.RootElement.TryGetProperty("observedPreparedStrikeMode",out _),type+" actual null field omitted from wire");
   member!.SetValue(value,"NEW-configured-observed-prepared-ordinary-strike-v2");
   using(var present=JsonDocument.Parse(JsonSerializer.Serialize(value,concrete,options)))Check(present.RootElement.GetProperty("observedPreparedStrikeMode").GetString()=="NEW-configured-observed-prepared-ordinary-strike-v2",type+" actual explicit v2 field roundtrip serialization");
  }
  File.WriteAllText(Path.Combine(Root,"identity-receipt.json"),JsonSerializer.Serialize(new{status="candidate Shared source/resource identity only; no Host/gameplay acceptance",checks,shared=receipt,verifier=own,resources=resourceProof},new JsonSerializerOptions{WriteIndented=true}));
  Console.WriteLine($"PASS {checks} candidate Shared PE/PDB/source/resource checks; no NPC data parsing, Host or gameplay");
 }
}
