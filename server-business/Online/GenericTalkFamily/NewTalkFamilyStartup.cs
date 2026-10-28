using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// One explicit family configuration; Career2/3 are data, not task-specific modes.
// No source bytes are reopened after the owned binding has been admitted.
internal sealed class NewTalkFamilyStartup
{
 internal const string CreationOption="--configured-world-generic-talk-creation";
 internal const string ManualLevelNotice=NewConfiguredTalkFamily.ManualLevelNotice;
 internal const string Notice="NEW Talk family: source-bound tasks; configured fresh Career2/3 use disclosed NEW bit-mask eligibility, not recovered GS career semantics. Complete own condition-page ACK then explicit same-root reward; no automatic acceptance or completion.";
 internal NewTalkFamilyBinding Binding{get;}
 internal GenericTalkFamilyFreshPolicy Creation{get;}
 internal NewConfiguredNpcSourceCatalog NpcSource=>Binding.NpcSource;
 private NewTalkFamilyStartup(NewTalkFamilyBinding binding,GenericTalkFamilyFreshPolicy creation){Binding=binding;Creation=creation;}
 internal static NewTalkFamilyStartup Load(string deploymentPath,string npcSourcePath,string dialoguePath,string creationPath)
 {
  byte[] deployment=ReadOwned(deploymentPath,256*1024),npc=ReadOwned(npcSourcePath,1024*1024),dialogue=ReadOwned(dialoguePath,512*1024),creation=ReadOwned(creationPath,4096);
  var binding=NewTalkFamilyBinding.Compile(deployment,npc,dialogue);var policy=GenericTalkFamilyFreshPolicy.ParseTrustedConfiguration(creation,binding.Deployment);
  // First integrated family is native map1, without field/HP/travel; additional
  // maps require their own authority/admission review, not just a source row.
  if(!policy.SourceMaps.SequenceEqual(new uint[]{1}))throw new InvalidDataException("talk_family_reviewed_source_map1_only");
  return new(binding,policy);
 }
 private static byte[] ReadOwned(string path,int maximum)
 {
  if(!Path.IsPathFullyQualified(path))throw new InvalidDataException("talk_family_source_absolute_path");string full=Path.GetFullPath(path);
  for(string? p=full;p is not null;p=Path.GetDirectoryName(p))if((File.Exists(p)||Directory.Exists(p))&&(File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("talk_family_source_symlink_forbidden");
  using var f=new FileStream(full,FileMode.Open,FileAccess.Read,FileShare.Read);if(f.Length is <1||f.Length>maximum)throw new InvalidDataException("talk_family_source_budget");byte[] owned=new byte[(int)f.Length];f.ReadExactly(owned);if(f.ReadByte()!=-1)throw new InvalidDataException("talk_family_source_changed");return owned;
 }
}
