using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
internal sealed class NewTalkKillStartup
{
 internal const string ManualLevelNotice=NewConfiguredKillTaskTransport.ManualLevelNotice;
 internal NewKillTaskBindingInput Input{get;}
 internal G.Deployment Deployment{get;}
 internal NewTalkFamilyBinding TalkBinding{get;}
 internal NewKillTaskBinding KillBinding{get;}
 internal GenericTalkFamilyFreshPolicy Creation{get;}
 internal NewConfiguredNpcSourceCatalog NpcSource=>Input.NpcSource;
 private NewTalkKillStartup(NewKillTaskBindingInput input,G.Deployment full,GenericTalkFamilyFreshPolicy creation)
 {Input=input;Deployment=full;Creation=creation;TalkBinding=NewTalkFamilyBinding.CompileComposite(input,full);KillBinding=NewKillTaskBinding.CompileComposite(input,full);}
 internal static NewTalkKillStartup Load(string deploymentPath,string npcSourcePath,string talkPacketPath,string killPacketPath,string creationPath)
 {
  var input=NewKillTaskBindingInput.Compile(ReadOwned(deploymentPath,256*1024),ReadOwned(npcSourcePath,1024*1024),ReadOwned(talkPacketPath,512*1024),ReadOwned(killPacketPath,512*1024));
  byte[] bytes=input.DeploymentJson.ToArray();using var json=JsonDocument.Parse(bytes);var full=G.Deployment.Load(bytes,input.DeploymentIdentity,json.RootElement.GetProperty("registrySha256").GetString()!);G.KillRootRecoveryRules.RequireDeployment(full);
  var creation=GenericTalkFamilyFreshPolicy.ParseTrustedConfiguration(ReadOwned(creationPath,4096),full);if(!creation.SourceMaps.SequenceEqual(new uint[]{1}))throw new InvalidDataException("talk_kill_reviewed_source_map1_only");return new(input,full,creation);
 }
 private static byte[] ReadOwned(string path,int maximum)
 {
  if(!Path.IsPathFullyQualified(path))throw new InvalidDataException("talk_kill_source_absolute_path");string full=Path.GetFullPath(path);
  for(string? p=full;p is not null;p=Path.GetDirectoryName(p))if((File.Exists(p)||Directory.Exists(p))&&(File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("talk_kill_source_symlink_forbidden");
  using var f=new FileStream(full,FileMode.Open,FileAccess.Read,FileShare.Read);if(f.Length is <1||f.Length>maximum)throw new InvalidDataException("talk_kill_source_budget");byte[] owned=new byte[(int)f.Length];f.ReadExactly(owned);if(f.ReadByte()!=-1)throw new InvalidDataException("talk_kill_source_changed");return owned;
 }
}
