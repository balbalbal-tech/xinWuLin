using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.UI;
static class SourceIdentity
{
 internal static void Run()
 {
  var assembly=typeof(WorldMapCuratedNpc).Assembly;
  foreach(var type in new[]{typeof(WorldMapCuratedNpc),typeof(WorldMapCuratedSourceIndex),typeof(WorldMapCatalog),typeof(WorldMapEntitySearch)})if(type.Assembly!=assembly)throw new Exception("curated type fell back to foreign assembly");
  string assemblyPath=assembly.Location;
  if(!Path.GetFullPath(assemblyPath).StartsWith(Path.GetFullPath("bin/Release/net8.0/"),StringComparison.Ordinal))throw new Exception("foreign compiled output");
  using var pe=new PEReader(File.OpenRead(assemblyPath));var md=pe.GetMetadataReader();if(assembly.ManifestModule.ModuleVersionId!=md.GetGuid(md.GetModuleDefinition().Mvid))throw new Exception("MVID mismatch");
  string pdb=Path.ChangeExtension(assemblyPath,".pdb");using var stream=File.OpenRead(pdb);using var provider=MetadataReaderProvider.FromPortablePdbStream(stream);var m=provider.GetMetadataReader();
  var debug=pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(debug);var id=m.DebugMetadataHeader!.Id;
  if(cv.Guid!=new Guid(id.AsSpan(0,16))||debug.Stamp!=System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(id.AsSpan(16,4))||cv.Age!=1)throw new Exception("PE PDB association");
  var checksum=pe.ReadPdbChecksumDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.PdbChecksum));var bytes=File.ReadAllBytes(pdb);bytes.AsSpan(m.DebugMetadataHeader.IdStartOffset,20).Clear();if(checksum.AlgorithmName!="SHA256"||!checksum.Checksum.SequenceEqual(SHA256.HashData(bytes)))throw new Exception("normalized PDB checksum");
  var docs=m.Documents.Select(h=>m.GetDocument(h)).ToDictionary(d=>Path.GetFullPath(m.GetString(d.Name)),d=>Convert.ToHexString(m.GetBlobBytes(d.Hash)).ToLowerInvariant());
  var pins=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText("source-pins.json"))!;
  foreach(var p in pins)if(!docs.TryGetValue(p.Key,out var actual)||actual!=p.Value||actual!=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p.Key))).ToLowerInvariant())throw new Exception("source PDB mismatch:"+p.Key);
  File.WriteAllText("identity.json",JsonSerializer.Serialize(new{mvid=assembly.ManifestModule.ModuleVersionId,productionPins=pins.Count,documents=docs,boundary="PDB inclusion and actual assembly identity; not SetEquals generated-source classification"},new JsonSerializerOptions{WriteIndented=true}));
 }
}
