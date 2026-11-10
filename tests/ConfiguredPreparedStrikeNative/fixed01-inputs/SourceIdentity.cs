using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text.Json;
static class SourceIdentity
{
 private static bool checkedOnce;
 internal static void Verify()
 {
  if(checkedOnce)return;
  string root="/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/tests/ConfiguredPreparedStrikeNative";
  using var stream=File.OpenRead(Path.ChangeExtension(typeof(SourceIdentity).Assembly.Location,".pdb"));using var provider=MetadataReaderProvider.FromPortablePdbStream(stream);var meta=provider.GetMetadataReader();var hashes=meta.Documents.Select(h=>meta.GetDocument(h)).ToDictionary(d=>Path.GetFullPath(meta.GetString(d.Name)),d=>Convert.ToHexString(meta.GetBlobBytes(d.Hash)).ToLowerInvariant());
  var sources=JsonSerializer.Deserialize<string[]>(File.ReadAllText(root+"/compiled-sources.json"))!;
  foreach(string file in sources)if(!hashes.TryGetValue(file,out var h)||h!=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))).ToLowerInvariant())throw new Exception("native source PDB mismatch:"+file);
  Godot.GD.Print($"PASS actual native source PDB identities {sources.Length}; whole frozen prepared partial included");checkedOnce=true;
 }
}
