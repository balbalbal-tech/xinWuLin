using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
static class Closure
{
 internal static void Run()
 {
  string root=Path.GetFullPath("."),target=Path.Combine(root,"tests/ConfiguredPreparedStrikeCurrentOwner");
  using var closure=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(target,"closure.json")));
  var pins=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(Path.Combine(target,"source-pins.json")))!;
  int total=0;
  foreach(var pair in new[]{("generic",typeof(XinWuLin.GenericNewQuest.Deployment).Assembly),("store",typeof(FreshCombatQuestStore).Assembly),("owner",typeof(NewConfiguredManualLevelWorldSave).Assembly)})
  {
   string pe=pair.Item2.Location,pdb=Path.ChangeExtension(pe,".pdb");
   using var peStream=File.OpenRead(pe);using var reader=new PEReader(peStream);var metadata=reader.GetMetadataReader();Guid mvid=metadata.GetGuid(metadata.GetModuleDefinition().Mvid);
   if(mvid!=pair.Item2.ManifestModule.ModuleVersionId)throw new Exception("loaded_PE_MVID_mismatch");
   using var pdbStream=File.OpenRead(pdb);using var provider=MetadataReaderProvider.FromPortablePdbStream(pdbStream);var docs=provider.GetMetadataReader();
   var hashes=docs.Documents.Select(h=>docs.GetDocument(h)).ToDictionary(d=>Path.GetFullPath(docs.GetString(d.Name)),d=>Convert.ToHexString(docs.GetBlobBytes(d.Hash)).ToLowerInvariant());
   foreach(var file in closure.RootElement.GetProperty(pair.Item1).EnumerateArray())
   {
    string relative=file.GetString()!,path=Path.Combine(root,relative),sha=pins[relative];
    if(!hashes.TryGetValue(path,out var compiled)||compiled!=sha)throw new Exception("compiled_source_PDB_mismatch:"+relative);
    total++;
   }
   Console.WriteLine(JsonSerializer.Serialize(new{assembly=pair.Item2.GetName().Name,path=pe,mvid,sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(pe))).ToLowerInvariant(),pdb=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(pdb))).ToLowerInvariant()}));
  }
  Console.WriteLine($"PASS actual PE/MVID/PDB full source closure {total} documents");
 }
}
