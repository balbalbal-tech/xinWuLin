using Jianxia2.Shared.ConfiguredWorld;
using System.Text.Json;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Normal-server source closure, not a separate mode/profile. Compile uses parsed
// canonical identities, so UTF-8 BOM/CRLF do not create preset-byte hash pins.
internal sealed class NewDefaultGenericQuestStartup
{
 internal NewTalkFamilyBinding Binding{get;}
 internal NewKillTaskBinding KillBinding{get;}
 internal string Identity{get;}
 internal NewGuide1206Binding? GuideBinding{get;}
 internal NewConfiguredNpcSourceCatalog NpcSource=>Binding.NpcSource;
 private NewDefaultGenericQuestStartup(NewKillTaskBindingInput input){using var doc=JsonDocument.Parse(input.DeploymentJson);var full=G.Deployment.Load(input.DeploymentJson.ToArray(),input.DeploymentIdentity,doc.RootElement.GetProperty("registrySha256").GetString()!);Binding=NewTalkFamilyBinding.CompileComposite(input,full);KillBinding=NewKillTaskBinding.CompileComposite(input,full);Identity=input.Identity;}
 private NewDefaultGenericQuestStartup(NewGuide1206BindingInput input)
 {
  var four=input.FourTaskPresentation;using var fd=JsonDocument.Parse(four.DeploymentJson);var original=G.Deployment.Load(four.DeploymentJson.ToArray(),four.DeploymentIdentity,fd.RootElement.GetProperty("registrySha256").GetString()!);
  using var gd=JsonDocument.Parse(input.DeploymentJson);var full=G.Deployment.Load(input.DeploymentJson.ToArray(),input.DeploymentIdentity,gd.RootElement.GetProperty("registrySha256").GetString()!);
  Binding=NewTalkFamilyBinding.CompileComposite(four,original).WithGuide1206(full);KillBinding=NewKillTaskBinding.CompileComposite(four,original).WithGuide1206(full);GuideBinding=new(input,full);Identity=input.Identity;
 }
 internal static NewDefaultGenericQuestStartup LoadGuides1206And1209(string configurationDirectory,string npcSourcePath)
 {
  if(!Path.IsPathFullyQualified(configurationDirectory))throw new InvalidDataException("default_guide1206_absolute_configuration");
  return new(NewGuide1206BindingInput.Compile(Read(Path.Combine(configurationDirectory,"ordinary-guide1206-1209-source-deployment.v2.json"),384*1024),Read(npcSourcePath,1024*1024),Read(Path.Combine(configurationDirectory,"talk-family-source-dialogue.v1.json"),512*1024),Read(Path.Combine(configurationDirectory,"talk-kill-source-dialogue.v1.json"),512*1024)));
 }
 internal static NewDefaultGenericQuestStartup Load(string configurationDirectory,string npcSourcePath)
 {
  if(!Path.IsPathFullyQualified(configurationDirectory))throw new InvalidDataException("default_generic_absolute_configuration");
  return new(NewKillTaskBindingInput.Compile(Read(Path.Combine(configurationDirectory,"talk-kill-source-deployment.v1.json"),256*1024),Read(npcSourcePath,1024*1024),Read(Path.Combine(configurationDirectory,"talk-family-source-dialogue.v1.json"),512*1024),Read(Path.Combine(configurationDirectory,"talk-kill-source-dialogue.v1.json"),512*1024)));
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
