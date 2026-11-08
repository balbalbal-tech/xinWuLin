using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using G = XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.SourceItems;

// Trusted, explicitly selected schema18 composition only. Not a gameplay factory,
// account authentication, or an equipment capability. No Store or lease escapes.
internal sealed class CombinedRebindReadSessionFactory
{
 readonly PinnedPolicy policy; readonly All31Registry registry;
 readonly G.Deployment normal, reviewed;
 internal static string IdentitySha256 => G.Policy.Hash(new {
  Version=1, Mode="NEW-combined-rebind-read-session-v1", Schema=18,
  Profile=FreshCombatQuestStore.CombinedGuideRebindProfile,
  Manifest=FreshCombatQuestStore.CombinedGuideRebindManifestSha256,
  Creation=OrdinaryGenericFreshCreationPolicy.CareersV2PolicyId,
  Capabilities="read-descriptor-only;equipment-disabled;no-owner-lease;no-task-execution" });
 internal CombinedRebindReadSessionFactory(PinnedPolicy policy, All31Registry registry,
  G.Deployment normal, G.Deployment reviewed)
 {
  G.ReviewedGuideDeployment.Require(normal); G.ReviewedGuide1267Admission.Require(reviewed);
  this.policy=policy;this.registry=registry;this.normal=normal;this.reviewed=reviewed;
 }
 internal CombinedRebindReadSession Create(string directory, QuestWorldPosition position, OrdinaryGenericFreshCreationPolicy creation)
 {
  Require(directory,creation);
  if(Directory.Exists(directory)||File.Exists(directory))throw new InvalidDataException("rebind_read_fresh_only");
  return Wrap(FreshCombatQuestStore.CreateCombinedGuideRebinding(directory,policy,position,registry,normal,reviewed,creation));
 }
 internal CombinedRebindReadSession Open(string directory, OrdinaryGenericFreshCreationPolicy creation)
 {
  Require(directory,creation);
  if(!Directory.Exists(directory))throw new InvalidDataException("rebind_read_existing_only");
  return Wrap(FreshCombatQuestStore.OpenCombinedGuideRebinding(directory,policy,registry,normal,reviewed,creation));
 }
 static void Require(string directory,OrdinaryGenericFreshCreationPolicy creation)
 {
  if(!Path.IsPathFullyQualified(directory))throw new InvalidDataException("rebind_read_absolute_directory");
  if(!creation.Named||creation.CreationPolicyId!=OrdinaryGenericFreshCreationPolicy.CareersV2PolicyId||creation.Career is not(1 or 2 or 3))throw new InvalidDataException("rebind_read_named_careers_v2");
 }
 static CombinedRebindReadSession Wrap(FreshCombatQuestStore store)
 {try{return new(store);}catch{store.Dispose();throw;}}
}

internal sealed record CombinedRebindReadDescriptor(string SessionIdentity,string CharacterId,string Name,int Career,
 long StoreRevision,string RootSha256,long TotalExperience,bool EquipmentEnabled);
internal sealed class CombinedRebindReadSession : IDisposable
{
 readonly object gate=new();readonly FreshCombatQuestStore store;bool closed;
 internal CombinedRebindReadSession(FreshCombatQuestStore store)
 {
  if(!store.IsCombinedGuideRebindProfile||store.StorageSchemaVersion!=18)throw new InvalidDataException("rebind_read_profile");
  this.store=store;
 }
 internal CombinedRebindReadDescriptor Read()
 {
  lock(gate){ObjectDisposedException.ThrowIf(closed,this);var root=store.Read();
   return new(CombinedRebindReadSessionFactory.IdentitySha256,root.CharacterId,root.Name,root.Quest.Genesis.CareerEnum,
    root.StoreRevision,root.AggregateSha256,root.TotalExperience,false);}
 }
 public void Dispose(){lock(gate){if(closed)return;store.Dispose();closed=true;}}
}
