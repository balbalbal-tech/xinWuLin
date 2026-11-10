using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
static class Proof
{
 public static void Verify()
 {
  string root=Path.GetDirectoryName(Environment.GetEnvironmentVariable("TRACKER_MANIFEST"))!;
  using var manifest=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"manifest.json")));
  var own=typeof(NativeCombo).Assembly;var shared=typeof(Jianxia2.Shared.ConfiguredWorld.NewConfiguredEntity).Assembly;
  foreach(var t in new[]{typeof(Jianxia2.Client.Business.NewDefaultKillClientView),typeof(Jianxia2.Client.Business.NewDefaultKillClientCoordinator),typeof(Jianxia2.Client.Business.NewKillTaskClientState),typeof(Jianxia2.Client.Business.NewKillTaskTargetNames),typeof(Jianxia2.Client.UI.NewSourceTaskFormView),typeof(Jianxia2.Client.Business.NewGuide1206ClientCoordinator),typeof(Jianxia2.Client.Business.NewGuide1206ClientView),typeof(Jianxia2.Client.Business.NewGuide1206ClientState),typeof(Jianxia2.Client.UI.NewGuide1206DialogueView)})if(t.Assembly!=own)throw new Exception("not_actual_client_source");
  foreach(var asm in new[]{own,shared})
  {
   string file=Path.Combine(root,".godot/mono/temp/bin/Debug",asm.GetName().Name+".dll");using var pe=new PEReader(File.OpenRead(file));var md=pe.GetMetadataReader();if(asm.ManifestModule.ModuleVersionId!=md.GetGuid(md.GetModuleDefinition().Mvid))throw new Exception("loaded_MVID");
   var pdbBytes=File.ReadAllBytes(Path.ChangeExtension(file,".pdb"));using var provider=MetadataReaderProvider.FromPortablePdbStream(new MemoryStream(pdbBytes));var pdb=provider.GetMetadataReader();var id=pdb.DebugMetadataHeader!.Id;var cvEntry=pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(cvEntry);if(cv.Guid!=new Guid(id.AsSpan(0,16))||cv.Age!=1||cvEntry.Stamp!=System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(id.AsSpan(16,4)))throw new Exception("PDB_identity");
   var normalized=pdbBytes.ToArray();normalized.AsSpan(pdb.DebugMetadataHeader.IdStartOffset,20).Clear();var sum=pe.ReadPdbChecksumDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.PdbChecksum));if(sum.AlgorithmName!="SHA256"||!sum.Checksum.SequenceEqual(SHA256.HashData(normalized)))throw new Exception("PDB_checksum");
   if(asm==own)
   {
    foreach(var pin in manifest.RootElement.GetProperty("sources").EnumerateObject()){var doc=pdb.Documents.Select(h=>pdb.GetDocument(h)).Single(d=>pdb.GetString(d.Name)==pin.Name);if(Convert.ToHexString(pdb.GetBlobBytes(doc.Hash)).ToLowerInvariant()!=pin.Value.GetString())throw new Exception("actual_source_"+pin.Name);}
   }
   else
   {
    using var receipt=JsonDocument.Parse(File.ReadAllText(manifest.RootElement.GetProperty("sharedReceipt").GetString()!));var record=receipt.RootElement.GetProperty("shared");
    if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))).ToLowerInvariant()!=record.GetProperty("peSha256").GetString()||Convert.ToHexString(SHA256.HashData(pdbBytes)).ToLowerInvariant()!=record.GetProperty("pdbSha256").GetString())throw new Exception("Shared_fixed_SHA");
    var docs=record.GetProperty("documents");if(pdb.Documents.Count!=docs.EnumerateObject().Count())throw new Exception("Shared_document_set");
    foreach(var pin in docs.EnumerateObject()){var doc=pdb.Documents.Select(h=>pdb.GetDocument(h)).Single(d=>pdb.GetString(d.Name)==pin.Name);string hash=Convert.ToHexString(pdb.GetBlobBytes(doc.Hash)).ToLowerInvariant();if(hash!=pin.Value.GetString()||Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(pin.Name))).ToLowerInvariant()!=hash)throw new Exception("Shared_source_"+pin.Name);}
   }
  }
  Console.WriteLine("ACTUAL_CLIENT_SOURCE_AND_FIXED_SHARED303_PE_PDB_VERIFIED; Godot engine not claimed source-equivalent");
 }
}
