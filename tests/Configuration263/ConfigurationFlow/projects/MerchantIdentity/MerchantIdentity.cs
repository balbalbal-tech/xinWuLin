using Godot;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
public partial class MerchantIdentity : Node
{
 private static string Sha(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
 private static object Identity(Assembly assembly)
 {
  string directory=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/");
  var expected=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllBytes(Path.Combine(directory,"FINAL_BINARIES.json")))!;
  string dll=Path.Combine(directory,assembly.GetName().Name+".dll"),pdb=Path.ChangeExtension(dll,".pdb");
  if(Sha(dll)!=expected[Path.GetFileName(dll)]||Sha(pdb)!=expected[Path.GetFileName(pdb)])throw new InvalidDataException("final263_file_hash");
  using var pe=new PEReader(File.OpenRead(dll));var md=pe.GetMetadataReader();
  if(md.GetGuid(md.GetModuleDefinition().Mvid)!=assembly.ManifestModule.ModuleVersionId)throw new InvalidDataException("actual_loaded_MVID");
  var entry=pe.ReadDebugDirectory().Single(x=>x.Type==DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(entry);
  using var provider=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(pdb));var id=new BlobContentId(provider.GetMetadataReader().DebugMetadataHeader!.Id);
  if(cv.Guid!=id.Guid||entry.Stamp!=id.Stamp)throw new InvalidDataException("final263_PDB_match");
  return new{Name=assembly.GetName().Name,Dll=dll,DllSha256=Sha(dll),PdbSha256=Sha(pdb),Mvid=assembly.ManifestModule.ModuleVersionId,PdbGuid=id.Guid,PdbStamp=id.Stamp};
 }
 public override void _Ready()
 {
  try
  {
   GD.Print("ACTUAL_MERCHANT_LOADED_IDENTITY "+JsonSerializer.Serialize(new[]{Identity(typeof(Jianxia2.Client.QA.TaskMerchantVisualProbe).Assembly),Identity(typeof(Jianxia2.Shared.MobileTaskFlowContract).Assembly)}));
   var bridge=typeof(Node).Assembly.GetType("Godot.Bridge.ScriptManagerBridge")!;
   bridge.GetMethod("LookupScriptsInAssembly",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic)!.Invoke(null,new object[]{typeof(Jianxia2.Client.QA.TaskMerchantVisualProbe).Assembly});
   AddChild(new Jianxia2.Client.QA.TaskMerchantVisualProbe());
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
}
