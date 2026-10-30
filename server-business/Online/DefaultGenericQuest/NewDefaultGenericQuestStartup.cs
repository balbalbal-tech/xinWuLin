using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Normal-server source closure, not a separate mode/profile. Compile uses parsed
// canonical identities, so UTF-8 BOM/CRLF do not create preset-byte hash pins.
internal sealed class NewDefaultGenericQuestStartup
{
 internal NewTalkFamilyBinding Binding{get;}
 internal NewConfiguredNpcSourceCatalog NpcSource=>Binding.NpcSource;
 private NewDefaultGenericQuestStartup(NewTalkFamilyBinding binding){Binding=binding;}
 internal static NewDefaultGenericQuestStartup Load(string configurationDirectory,string npcSourcePath)
 {
  if(!Path.IsPathFullyQualified(configurationDirectory))throw new InvalidDataException("default_generic_absolute_configuration");
  return new(NewTalkFamilyBinding.Compile(Read(Path.Combine(configurationDirectory,"talk-family-source-deployment.v1.json"),256*1024),Read(npcSourcePath,1024*1024),Read(Path.Combine(configurationDirectory,"talk-family-source-dialogue.v1.json"),512*1024)));
 }
 private static byte[] Read(string path,int maximum)
 {
  if(!Path.IsPathFullyQualified(path))throw new InvalidDataException("default_generic_absolute_source");
  for(string? p=Path.GetFullPath(path);p is not null;p=Path.GetDirectoryName(p))if((File.Exists(p)||Directory.Exists(p))&&(File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("default_generic_source_symlink");
  using var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
  if(file.Length<1||file.Length>maximum)throw new InvalidDataException("default_generic_source_budget");
  byte[] data=new byte[(int)file.Length];file.ReadExactly(data);if(file.ReadByte()!=-1)throw new InvalidDataException("default_generic_source_changed");return data;
 }
}
