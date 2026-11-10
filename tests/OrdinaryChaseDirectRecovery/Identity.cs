using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
static class Identity
{
 internal static void Verify(string root,string phase)
 {
  var pins=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(Path.Combine(root,"input-pins.json")))!;
  var receipts=new List<object>();string repo=Path.GetFullPath(".");
  string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
  void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);Console.WriteLine("PASS identity "+label);}
  Dictionary<string,string> Inspect(Assembly asm,string file)
  {
   Check(Path.GetFullPath(asm.Location)==Path.GetFullPath(file),"exact loaded "+asm.GetName().Name);
   using var pe=new PEReader(File.OpenRead(file));var metadata=pe.GetMetadataReader();Check(metadata.GetGuid(metadata.GetModuleDefinition().Mvid)==asm.ManifestModule.ModuleVersionId,"MVID "+asm.GetName().Name);
   string pdb=Path.ChangeExtension(file,".pdb");using var stream=File.OpenRead(pdb);using var provider=MetadataReaderProvider.FromPortablePdbStream(stream);var reader=provider.GetMetadataReader();var id=reader.DebugMetadataHeader!.Id;
   var entry=pe.ReadDebugDirectory().Single(x=>x.Type==DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(entry);
   Check(cv.Guid==new Guid(id.AsSpan(0,16))&&cv.Age==1&&entry.Stamp==System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(id.AsSpan(16,4)),"CodeView identity");
   var sum=pe.ReadPdbChecksumDebugDirectoryData(pe.ReadDebugDirectory().Single(x=>x.Type==DebugDirectoryEntryType.PdbChecksum));var b=File.ReadAllBytes(pdb);b.AsSpan(reader.DebugMetadataHeader.IdStartOffset,20).Clear();Check(sum.AlgorithmName=="SHA256"&&sum.Checksum.SequenceEqual(SHA256.HashData(b)),"normalized PDB checksum");
   var docs=reader.Documents.Select(x=>reader.GetDocument(x)).ToDictionary(x=>Path.GetFullPath(reader.GetString(x.Name)),x=>Convert.ToHexString(reader.GetBlobBytes(x.Hash)).ToLowerInvariant(),StringComparer.Ordinal);
   receipts.Add(new{file,peSha256=Hash(File.ReadAllBytes(file)),pdbSha256=Hash(File.ReadAllBytes(pdb)),mvid=asm.ManifestModule.ModuleVersionId,documents=docs});return docs;
  }
  var own=Inspect(typeof(Identity).Assembly,Path.Combine(root,phase,"bin/Release/net8.0/Chase"+phase+".dll"));
  string route=phase=="Baseline"?Path.Combine(repo,"server-business/Online/New_ConfiguredOrdinaryChaseRoute.cs"):Path.Combine(root,"Candidates/New_ConfiguredOrdinaryChaseRoute.cs");
  string[] source=[Path.Combine(repo,"server-business/Online/New_ConfiguredOrdinaryChasePolicy.cs"),route,Path.Combine(root,"Program.cs"),Path.Combine(root,"Probe.cs"),Path.Combine(root,"Identity.cs")];
  string gen=Path.Combine(root,phase,"obj/Release/net8.0");string[] generated=[Path.Combine(gen,phase+".GlobalUsings.g.cs"),Path.Combine(gen,phase+".AssemblyInfo.cs"),Path.Combine(gen,".NETCoreApp,Version=v8.0.AssemblyAttributes.cs")];
  Check(own.Keys.ToHashSet().SetEquals(source.Concat(generated)),"exact5 source+3 generated closure");
  foreach(string p in source)Check(own[p]==pins[p]&&Hash(File.ReadAllBytes(p))==pins[p],"actual compiled source "+Path.GetFileName(p));
  foreach(string p in generated)Check(own[p]==Hash(File.ReadAllBytes(p)),"generated source "+Path.GetFileName(p));
  string original=Path.Combine(repo,"tests/CurrentSharedIdentity/Build/bin/Release/net8.0/Jianxia2.Shared.dll"),copied=Path.Combine(root,"donor/Jianxia2.Shared.dll");
  Check(Hash(File.ReadAllBytes(copied))==pins[original]&&Hash(File.ReadAllBytes(Path.ChangeExtension(copied,".pdb")))==pins[Path.ChangeExtension(original,".pdb")],"exact303 one-copy PE/PDB");
  var shared=Inspect(typeof(NavigationMesh).Assembly,copied);Check(shared.Count==267,"303 current Shared264+3 document identity");
  foreach(string n in new[]{"NavigationMesh.cs","Protocol.cs"}){string p=Path.Combine(repo,"shared",n);Check(shared[p]==pins[p]&&Hash(File.ReadAllBytes(p))==pins[p],"actual current navigation/type source "+n);}
  string nav=Path.Combine(repo,"client/assets/maps/10001_wulingmeng/navigation.json.gz");Check(Hash(File.ReadAllBytes(Path.Combine(root,"donor/map1-navigation.json.gz")))==pins[nav],"exact configured map1 navigation input");
  File.WriteAllText(Path.Combine(root,phase.ToLowerInvariant()+"-identity.json"),JsonSerializer.Serialize(receipts));
 }
}
