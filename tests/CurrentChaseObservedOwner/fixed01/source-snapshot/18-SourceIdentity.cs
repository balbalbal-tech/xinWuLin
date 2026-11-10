using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;
static class SourceIdentity
{
 static int checks;static readonly string Root=Path.GetFullPath("tests/CurrentChaseObservedOwner/fixed01");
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
 internal static void Run()
 {
  var pins=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(Path.Combine(Root,"../input-pins.json")))!;foreach(var item in JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(Path.Combine(Root,"delta-pins.json")))!)pins[item.Key]=item.Value;
  string[] sources=JsonSerializer.Deserialize<string[]>(File.ReadAllText(Path.Combine(Root,"compiled-sources.json")))!;
  var own=VerifyAssembly(typeof(SourceIdentity).Assembly,Path.Combine(Root,"bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll"),sources,Path.Combine(Root,"obj/Release/net8.0"),"OwnerComboFixed01",pins);
  Check(typeof(Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredOrdinaryChaseRoute).Assembly==typeof(SourceIdentity).Assembly,"current Chase compiled locally, not legacy alias");
  string donor=Path.GetFullPath("tests/ObservedPreparedSharedIdentity"),sharedFile=Path.Combine(donor,"Build/bin/Release/net8.0/Jianxia2.Shared.dll");
  Check(HashFile(sharedFile)==pins[sharedFile]&&HashFile(Path.ChangeExtension(sharedFile,".pdb"))==pins[Path.ChangeExtension(sharedFile,".pdb")],"exact315 Shared PE/PDB pinned");
  using var closure=JsonDocument.Parse(File.ReadAllText(Path.Combine(donor,"closure.json")));var sharedPins=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(Path.Combine(donor,"input-pins.json")))!;var shared=AssemblyLoadContext.Default.LoadFromAssemblyPath(sharedFile);
  var identity=VerifyAssembly(shared,sharedFile,closure.RootElement.GetProperty("sources").EnumerateArray().Select(x=>x.GetString()!).ToArray(),Path.Combine(donor,"Build/obj/Release/net8.0"),"Jianxia2.Shared",sharedPins);
  Check(typeof(Jianxia2.Shared.ConfiguredWorld.NewObservedPreparedStrikeState).Assembly==shared&&typeof(Jianxia2.Shared.ConfiguredWorld.NewConfiguredAll31AttackResult).Assembly==shared,"v2 and ordinary result bound315Shared not inline shadow");
  foreach(string name in new[]{"All31Combat","All31ManualLevelAggregate"})
  {
   string file=Path.GetFullPath("tests/ObservedPreparedStrikeOwner/bin/Release/net8.0/"+name+".dll");var assembly=AssemblyLoadContext.Default.LoadFromAssemblyPath(file);
   Check(HashFile(file)==pins[file]&&HashFile(Path.ChangeExtension(file,".pdb"))==pins[Path.ChangeExtension(file,".pdb")],"frozen247 donor PE/PDB "+name);
   using var pe=new PEReader(File.OpenRead(file));var md=pe.GetMetadataReader();Check(assembly.ManifestModule.ModuleVersionId==md.GetGuid(md.GetModuleDefinition().Mvid),"frozen247 loaded MVID "+name);
  }
  File.WriteAllText(Path.Combine(Root,"host.identity.json"),JsonSerializer.Serialize(new{own,shared=identity,boundary="16production currentChase/observedOwner; legacy34helpers; fullHost not compiled;247historicalCoreStore"},new JsonSerializerOptions{WriteIndented=true}));
 }
}
