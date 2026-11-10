using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
static class Proof
{
 public static void Verify()
 {
  var own=typeof(Jianxia2.Client.Business.NewKillTaskTargetNames).Assembly;
  if(typeof(Jianxia2.Shared.ConfiguredWorld.NewConfiguredEntity).Assembly!=own)throw new Exception("not_actual_contract");
  string file=own.Location;using var pe=new PEReader(File.OpenRead(file));var md=pe.GetMetadataReader();if(own.ManifestModule.ModuleVersionId!=md.GetGuid(md.GetModuleDefinition().Mvid))throw new Exception("loaded_MVID");
  var pdbBytes=File.ReadAllBytes(Path.ChangeExtension(file,".pdb"));using var provider=MetadataReaderProvider.FromPortablePdbStream(new MemoryStream(pdbBytes));var pdb=provider.GetMetadataReader();var id=pdb.DebugMetadataHeader!.Id;var cvEntry=pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(cvEntry);if(cv.Guid!=new Guid(id.AsSpan(0,16))||cv.Age!=1||cvEntry.Stamp!=System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(id.AsSpan(16,4)))throw new Exception("PDB_identity");
  var normalized=pdbBytes.ToArray();normalized.AsSpan(pdb.DebugMetadataHeader.IdStartOffset,20).Clear();var sum=pe.ReadPdbChecksumDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.PdbChecksum));if(sum.AlgorithmName!="SHA256"||!sum.Checksum.SequenceEqual(SHA256.HashData(normalized)))throw new Exception("PDB_checksum");
  using var m=JsonDocument.Parse(File.ReadAllText(Environment.GetEnvironmentVariable("TRACKER_MANIFEST")!));foreach(var pin in m.RootElement.GetProperty("sources").EnumerateObject()){var doc=pdb.Documents.Select(h=>pdb.GetDocument(h)).Single(d=>pdb.GetString(d.Name)==pin.Name);if(Convert.ToHexString(pdb.GetBlobBytes(doc.Hash)).ToLowerInvariant()!=pin.Value.GetString())throw new Exception("actual_source_"+pin.Name);}
  Console.WriteLine("ACTUAL_NAME_HELPER_AND_POPULATION_CONTRACT_PDB_VERIFIED; no coordinator/Main/UI");
 }
}
