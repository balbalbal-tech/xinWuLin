using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text.Json;
static class ProducerIdentity
{
 internal static void Run()
 {
  string pdb=Path.ChangeExtension(typeof(Probe).Assembly.Location,".pdb");using var stream=File.OpenRead(pdb);using var provider=MetadataReaderProvider.FromPortablePdbStream(stream);var meta=provider.GetMetadataReader();var hashes=meta.Documents.Select(h=>meta.GetDocument(h)).ToDictionary(d=>Path.GetFullPath(meta.GetString(d.Name)),d=>Convert.ToHexString(meta.GetBlobBytes(d.Hash)).ToLowerInvariant());
  var sources=JsonSerializer.Deserialize<string[]>(File.ReadAllText("tests/ConfiguredPreparedStrikeClient/producer-sources.json"))!;
  foreach(string f in sources)if(!hashes.TryGetValue(f,out var h)||h!=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(f))).ToLowerInvariant())throw new Exception("producer_source_identity:"+f);
  Console.WriteLine($"PASS actual producer source PDB identity {sources.Length} documents; separate old Shared boundary serialized only");
 }
}
