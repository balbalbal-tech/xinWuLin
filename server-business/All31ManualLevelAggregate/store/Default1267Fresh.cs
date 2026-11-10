using System.Collections.Immutable;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace XinWuLin.All31ManualLevel.Persistence;
public sealed partial class FreshCombatQuestStore
{
 public const int Default1267Schema=22;
 public const string Default1267Profile="NEW-default-world-training-guide1267-fresh-v1";
 public const string Default1267OrdinaryDeployment="0ce006bc64bf908133928789113726c9e70028bfc3419c468a52826c52fac4df";
 public const string Default1267RewardPolicy="NEW-guide1267-deterministic650-once-v1-not-original-chance";
 public static string Default1267Manifest=>G.Policy.Hash(new{Version=1,Schema=Default1267Schema,Profile=Default1267Profile,Creation=OrdinaryGenericFreshCreationPolicy.CareersV2PolicyId,OrdinaryDeployment=Default1267OrdinaryDeployment,ReviewedDeployment=CombinedGuideDeploymentSha256,ReviewedPolicy=G.ReviewedGuide1267Admission.Version,RewardPolicy=Default1267RewardPolicy,Reward=650,MutableQuest=1267,MaximumBusinessTransactions=4,TrainingPolicy=TrainingDamageCombatPolicySha256,Owner="actual-default-world-lease-mapjournal-cas",Migration="none",Restore="cold-verified-read-only-no-owner-rebind-in-this-slice"});
 public bool IsDefault1267Profile=>marker.Profile==Default1267Profile;
 static void RequireDefault1267(G.Deployment normal,G.Deployment reviewed,OrdinaryGenericFreshCreationPolicy creation)
 {
  RequireCombined(reviewed,creation);G.ReviewedGuideDeployment.Require(normal);
  if(normal.Sha256!=Default1267OrdinaryDeployment||!normal.QuestIds.SequenceEqual(new uint[]{1204,1205,1206,1207,1208,1209}))throw Conflict("default1267_exact_ordinary_source");
 }
 public static FreshCombatQuestStore CreateDefault1267Fresh(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,G.Deployment normal,G.Deployment reviewed,OrdinaryGenericFreshCreationPolicy creation,TimeProvider? clock=null)
 {
  RequireDefault1267(normal,reviewed,creation);if(Directory.Exists(directory)||File.Exists(directory))throw Conflict("default1267_new_directory_only");
  return CreateInternal(directory,policy,position,registry,clock,false,deployment:normal,ordinaryLife:true,ordinaryCreation:creation,trainingEquipment:true,trainingDamage:true,default1267:true);
 }
 public static FreshCombatQuestStore OpenDefault1267Fresh(string directory,PinnedPolicy policy,All31Registry registry,G.Deployment normal,G.Deployment reviewed,OrdinaryGenericFreshCreationPolicy creation,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)
 {RequireDefault1267(normal,reviewed,creation);return OpenInternal(directory,policy,registry,faults,clock,false,deployment:normal,ordinaryLife:true,ordinaryCreation:creation,trainingEquipment:true,trainingDamage:true,default1267:true);}
 static void ValidateDefault1267Marker(Marker m,bool expected)
 {
  if(!expected){if(m.Default1267ManifestSha256 is not null||m.Profile==Default1267Profile)throw Conflict("default1267_foreign_marker");return;}
  if(m.Profile!=Default1267Profile||m.SchemaVersion!=Default1267Schema||m.Default1267ManifestSha256!=Default1267Manifest||m.GenericDeploymentSha256!=Default1267OrdinaryDeployment||m.CombinedManifestSha256 is not null||m.GsFreshManifestSha256 is not null||m.GsFreshIdentity is not null)throw Conflict("default1267_manifest_identity");
 }
 static void ValidateDefault1267Partition(Aggregate a)
 {
  var p=a.ReviewedGuides1267;
  if(a.SchemaVersion!=Default1267Schema||a.MultiEquipment is not null||a.GsStarter is not null||a.Equipment is null||!CombinedPartitionShape(p)||p!.Revision>4||p.Transactions.Any(x=>x.Transaction.After.Quests.Any(q=>q.QuestId!=1267)||x.Transaction.After.Rewards.Any(r=>r.QuestId!=1267)||x.Transaction.After.TotalEarned is not(0 or 650)))throw Conflict("default1267_partition_scope");
 }
 // No credential-shaped public API. Every mutation uses the actual AggregateLease
 // and existing MapJournal owner checks in RequireCombinedSession/CombinedGuideSession.
 // Fresh same-owner core only. Cold Open verifies history; it does not rebind owner.
}
