using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text.Json;
static class SourceIdentity
{
 private static bool checkedOnce;
 internal static void Verify()
 {
  if(checkedOnce)return;
  string root="/workspace/scratch/82170c2f696a/inventory-footer-refresh-lifecycle-validation-20261110";
  using var manifest=JsonDocument.Parse(File.ReadAllText(root+"/runtime-identity-path.json"));string file=manifest.RootElement.GetProperty("pe").GetString()!;
  var assembly=typeof(SourceIdentity).Assembly;
  using var pe=new System.Reflection.PortableExecutable.PEReader(File.OpenRead(file));var metadata=pe.GetMetadataReader();
  if(assembly.FullName!=System.Reflection.AssemblyName.GetAssemblyName(file).FullName||assembly.ManifestModule.ModuleVersionId!=metadata.GetGuid(metadata.GetModuleDefinition().Mvid))throw new Exception("native loaded PE identity mismatch");
  using var stream=File.OpenRead(Path.ChangeExtension(file,".pdb"));using var provider=MetadataReaderProvider.FromPortablePdbStream(stream);var meta=provider.GetMetadataReader();
  var debug=pe.ReadDebugDirectory().Single(e=>e.Type==System.Reflection.PortableExecutable.DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(debug);var id=meta.DebugMetadataHeader!.Id;
  if(cv.Guid!=new Guid(id.AsSpan(0,16))||debug.Stamp!=System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(id.AsSpan(16,4))||cv.Age!=1)throw new Exception("native complete PDB identity mismatch");
  var checksum=pe.ReadPdbChecksumDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==System.Reflection.PortableExecutable.DebugDirectoryEntryType.PdbChecksum));var bytes=File.ReadAllBytes(Path.ChangeExtension(file,".pdb"));bytes.AsSpan(meta.DebugMetadataHeader.IdStartOffset,20).Clear();
  if(checksum.AlgorithmName!="SHA256"||!checksum.Checksum.SequenceEqual(SHA256.HashData(bytes)))throw new Exception("native normalized PDB checksum mismatch");
  Godot.GD.Print("NATIVE_FIXED_PE "+assembly.FullName+" SHA256="+Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))).ToLowerInvariant()+"; matched loaded MVID, not loaded-memory hashing");
  var hashes=meta.Documents.Select(h=>meta.GetDocument(h)).ToDictionary(d=>Path.GetFullPath(meta.GetString(d.Name)),d=>Convert.ToHexString(meta.GetBlobBytes(d.Hash)).ToLowerInvariant());
  var sources=JsonSerializer.Deserialize<string[]>(File.ReadAllText(root+"/compiled-sources.json"))!;
  foreach(string sourceFile in sources)if(!hashes.TryGetValue(sourceFile,out var h)||h!=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(sourceFile))).ToLowerInvariant())throw new Exception("native source PDB mismatch:"+sourceFile);
  Godot.GD.Print($"PASS actual native source PDB identities {sources.Length}; footer refresh lifecycle required sources; generated docs separately enumerated");Godot.GD.Print("PDB_DOCUMENTS "+string.Join(";",hashes.Keys));checkedOnce=true;
 }
}
