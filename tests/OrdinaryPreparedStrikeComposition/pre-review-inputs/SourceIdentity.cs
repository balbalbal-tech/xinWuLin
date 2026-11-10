using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
static class SourceIdentity
{
 internal static void Run(string flavor)
 {
  var asm=typeof(Probe).Assembly;string file=asm.Location;using var pe=new PEReader(File.OpenRead(file));var md=pe.GetMetadataReader();if(asm.ManifestModule.ModuleVersionId!=md.GetGuid(md.GetModuleDefinition().Mvid))throw new Exception("loaded_mvid");
  using var stream=File.OpenRead(Path.ChangeExtension(file,".pdb"));using var provider=MetadataReaderProvider.FromPortablePdbStream(stream);var meta=provider.GetMetadataReader();var hashes=meta.Documents.Select(h=>meta.GetDocument(h)).ToDictionary(d=>Path.GetFullPath(meta.GetString(d.Name)),d=>Convert.ToHexString(meta.GetBlobBytes(d.Hash)).ToLowerInvariant());
  var sources=JsonSerializer.Deserialize<string[]>(File.ReadAllText("tests/OrdinaryPreparedStrikeComposition/"+flavor+"-sources.json"))!;foreach(string source in sources)if(!hashes.TryGetValue(source,out var h)||h!=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(source))).ToLowerInvariant())throw new Exception("compiled_source:"+source);
  Console.WriteLine($"PASS {flavor} actual source PDB identities {sources.Length}; MVID={asm.ManifestModule.ModuleVersionId}; SHA256={Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))).ToLowerInvariant()}");
 }
}
