using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Trusted explicit construction only; never deserialize this selector from a Join
// or reuse schema18 credentials. No CLI/default startup is registered by this type.
internal sealed class NewDefault1267WorldSelection
{
 internal NewGuide1267SourceBinding Reviewed{get;}
 internal string OrdinaryIdentity{get;}
 internal string Identity{get;}
 internal NewDefault1267WorldSelection(NewDefaultGenericQuestStartup normal,NewGuide1267SourceBinding reviewed)
 {
  ArgumentNullException.ThrowIfNull(normal);ArgumentNullException.ThrowIfNull(reviewed);
  if(normal.GuideBinding is null||!normal.GuideBinding.QuestIds.SequenceEqual(new uint[]{1206,1209})||!normal.Binding.Deployment.QuestIds.SequenceEqual(new uint[]{1204,1205,1206,1207,1208,1209})||normal.Binding.Deployment.Sha256!=FreshCombatQuestStore.Default1267OrdinaryDeployment||reviewed.Deployment.Sha256!=FreshCombatQuestStore.CombinedGuideDeploymentSha256)throw new InvalidDataException("default1267_world_exact_sources");
  Reviewed=reviewed;OrdinaryIdentity=normal.Identity;
  Identity=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new{Version=1,Schema=FreshCombatQuestStore.Default1267Schema,Profile=FreshCombatQuestStore.Default1267Profile,Manifest=FreshCombatQuestStore.Default1267Manifest,Mode=NewDefault1267Protocol.Mode,Normal=normal.Identity,OrdinaryDeployment=normal.Binding.Deployment.Sha256,Reviewed=reviewed.Identity,ReviewedDeployment=reviewed.Deployment.Sha256,Authorization="same-directory-gameplay-same-transport-once-no-token",Migration="none-fresh-only"}))).ToLowerInvariant();
 }
 internal void Require(NewDefaultGenericQuestStartup? normal)
 {if(normal is null||normal.Identity!=OrdinaryIdentity||normal.Binding.Deployment.Sha256!=FreshCombatQuestStore.Default1267OrdinaryDeployment)throw new InvalidDataException("default1267_world_selector_source");}
 internal bool Matches(NewConfiguredManualLevelWorldSave save)=>ReferenceEquals(save.Default1267Selection,this)&&save.Aggregate.IsDefault1267Profile&&save.DefaultGenericIdentity==OrdinaryIdentity;
}
