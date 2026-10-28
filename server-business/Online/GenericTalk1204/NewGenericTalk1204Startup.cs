using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Explicit fresh task mode only. Loading these snapshots grants no execution
// capability, opens no save, and cannot change an existing character's career.
internal sealed class NewGenericTalk1204Startup
{
 internal NewGenericTalk1204SourceBinding Binding{get;}
 internal NewConfiguredNpcSourceCatalog NpcSource=>Binding.NpcSource;
 private NewGenericTalk1204Startup(NewGenericTalk1204SourceBinding binding)=>Binding=binding;
 internal static NewGenericTalk1204Startup Load(string deploymentPath,string npcSourcePath,string dialoguePath)
 {
  // The NPC Catalog and execution binding are produced from the SAME owned
  // snapshot. Callers must use NpcSource, not reopen npcSourcePath afterwards.
  byte[] deployment=ReadOwned(deploymentPath,32768),npc=ReadOwned(npcSourcePath,1024*1024),dialogue=ReadOwned(dialoguePath,32768);
  return new(NewGenericTalk1204SourceBinding.Compile(deployment,npc,dialogue));
 }
 private static byte[] ReadOwned(string path,int maximum)
 {
  if(!Path.IsPathFullyQualified(path))throw new InvalidDataException("generic1204_source_absolute_path");
  string full=Path.GetFullPath(path);
  for(string? p=full;p is not null;p=Path.GetDirectoryName(p))
   if((File.Exists(p)||Directory.Exists(p))&&(File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)
    throw new InvalidDataException("generic1204_source_symlink_forbidden");
  using var input=new FileStream(full,FileMode.Open,FileAccess.Read,FileShare.Read);
  if(input.Length<1||input.Length>maximum)throw new InvalidDataException("generic1204_source_file_budget");
  byte[] owned=new byte[(int)input.Length];input.ReadExactly(owned);
  if(input.ReadByte()!=-1)throw new InvalidDataException("generic1204_source_file_changed");
  return owned;
 }
}
