using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
static class SourceIdentity
{
 internal static void Run(string unused)
 {
  using(var row=typeof(XinWuLin.All31Combat.WorldCombatCore).Assembly.GetManifestResourceStream("All31.Weapon1009.Row")??throw new Exception("missing exact weapon row")){if(Convert.ToHexString(SHA256.HashData(row)).ToLowerInvariant()!="ba3a42206e39e71b9a50a011695b880ff07ba00c934bc6d824f14916364bc624")throw new Exception("embedded weapon row SHA");}
  var groups=JsonSerializer.Deserialize<Dictionary<string,string[]>>(File.ReadAllText("tests/ObservedPreparedOwnerBoundaryPreparation/source-groups.json"))!;
  foreach(var pair in new[]{("owner",typeof(Probe).Assembly),("store",typeof(XinWuLin.All31ManualLevel.Persistence.FreshCombatQuestStore).Assembly),("core",typeof(XinWuLin.All31Combat.WorldCombatCore).Assembly)})
  {
   string file=pair.Item2.Location;if(!Path.GetFullPath(file).StartsWith(Path.GetFullPath(pair.Item1=="owner"?"tests/ObservedPreparedOwnerBoundaryPreparation/bin/":"tests/ObservedPreparedStrikeOwner/bin/")))throw new Exception("old assembly loaded");using var pe=new PEReader(File.OpenRead(file));var md=pe.GetMetadataReader();if(pair.Item2.ManifestModule.ModuleVersionId!=md.GetGuid(md.GetModuleDefinition().Mvid))throw new Exception("loaded MVID");
   using var stream=File.OpenRead(Path.ChangeExtension(file,".pdb"));using var provider=MetadataReaderProvider.FromPortablePdbStream(stream);var m=provider.GetMetadataReader();
   var debug=pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(debug);var pdbId=m.DebugMetadataHeader!.Id;
   if(cv.Guid!=new Guid(pdbId.AsSpan(0,16))||debug.Stamp!=System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(pdbId.AsSpan(16,4))||cv.Age!=1)throw new Exception("PE portable-PDB identity association");
   var checksum=pe.ReadPdbChecksumDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.PdbChecksum));var pdbBytes=File.ReadAllBytes(Path.ChangeExtension(file,".pdb"));pdbBytes.AsSpan(m.DebugMetadataHeader.IdStartOffset,20).Clear();if(checksum.AlgorithmName!="SHA256"||!checksum.Checksum.SequenceEqual(SHA256.HashData(pdbBytes)))throw new Exception("PE normalized PDB checksum");
   var hashes=m.Documents.Select(h=>m.GetDocument(h)).ToDictionary(d=>Path.GetFullPath(m.GetString(d.Name)),d=>Convert.ToHexString(m.GetBlobBytes(d.Hash)).ToLowerInvariant());var production=groups[pair.Item1];var expected=new HashSet<string>(production,StringComparer.Ordinal);string target=Path.GetFullPath(pair.Item1=="owner"?"tests/ObservedPreparedOwnerBoundaryPreparation":"tests/ObservedPreparedStrikeOwner");
   if(pair.Item1=="owner")foreach(string name in new[]{"Program.cs","Probe.cs","SourceIdentity.cs"})expected.Add(Path.Combine(target,name));
   string generatedRoot=Path.Combine(target,pair.Item1=="owner"?"obj/Release/net8.0":(pair.Item1=="store"?"Store":"Core")+"/obj/Release/net8.0");string project=pair.Item1=="owner"?"Owner":pair.Item1=="store"?"Store":"Core";
   var generated=new HashSet<string>(new[]{project+".GlobalUsings.g.cs",project+".AssemblyInfo.cs",".NETCoreApp,Version=v8.0.AssemblyAttributes.cs"}.Select(n=>Path.Combine(generatedRoot,n)),StringComparer.Ordinal);
   if(!new HashSet<string>(expected.Concat(generated),StringComparer.Ordinal).SetEquals(hashes.Keys))throw new Exception("PDB document classification missing or extra");
   foreach(string document in hashes.Keys)
   {
    if(!expected.Contains(document)&&!generated.Contains(document))throw new Exception("unclassified production/harness PDB document:"+document);
    if(!File.Exists(document)||hashes[document]!=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(document))).ToLowerInvariant())throw new Exception("PDB document bytes:"+document);
   }
   foreach(string source in production)if(!hashes.TryGetValue(source,out var h)||h!=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(source))).ToLowerInvariant())throw new Exception("source PDB "+source);Console.WriteLine($"PASS actual {pair.Item1} source identities {groups[pair.Item1].Length}; MVID={pair.Item2.ManifestModule.ModuleVersionId}; SHA={Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file)))}");
  }
 }
}
