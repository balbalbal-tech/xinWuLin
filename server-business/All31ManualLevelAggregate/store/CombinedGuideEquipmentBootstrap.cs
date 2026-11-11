using XinWuLin.All31Combat;
using System.Collections.Immutable;
using System.Text.Json.Serialization;
using G=XinWuLin.GenericNewQuest;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31SourceMonsters;
namespace XinWuLin.All31ManualLevel.Persistence;
public sealed record ReviewedGuides1267Partition([property:JsonRequired]string Namespace,[property:JsonRequired]int Version,[property:JsonRequired]long Revision,[property:JsonRequired]string DeploymentSha256,[property:JsonRequired]ImmutableArray<ReviewedGuideRootEntry> Transactions)
{
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public ImmutableArray<ReviewedGuideOwnerBinding>? OwnerBindings{get;init;}
 [JsonIgnore] public long TotalEarned=>Transactions.IsDefaultOrEmpty?0:Transactions[^1].Transaction.After.TotalEarned;
 public static ReviewedGuides1267Partition Fresh=>new("ReviewedGuides1267",1,0,FreshCombatQuestStore.CombinedGuideDeploymentSha256,ImmutableArray<ReviewedGuideRootEntry>.Empty);
}
public sealed partial class FreshCombatQuestStore
{
 public const string CombinedGuideEquipmentProfile="NEW-all31-multipart-reviewed-guides-bootstrap-fresh-v1";
 public const string CombinedGuideDeploymentSha256="ee2e4a96a0fa0174b2afa232849cee602252f98e08c0118bdccd482283398ff5";
 public static string CombinedGuideEquipmentManifestSha256=>G.Policy.Hash(new{Version=1,Profile=CombinedGuideEquipmentProfile,Schema=16,Creation=OrdinaryGenericFreshCreationPolicy.CareersV2PolicyId,Careers=new[]{1,2,3},EquipmentNamespace="MultiEquipment",EquipmentVersions=new[]{1,2,3},EquipmentSource=NewOwnedTrainingWeaponPolicy.Sha256,EquipmentClaim=MultiPartClaimPolicySha256,EquipmentMove=MultiPartMovePolicySha256,Effects="none",QuestNamespace="ReviewedGuides1267",QuestVersion=1,QuestDeployment=CombinedGuideDeploymentSha256,QuestPolicy=G.ReviewedGuide1267Admission.Version,RootContract="separate-namespaces-single-root-cas-v1"});
 public bool IsCombinedGuideEquipmentProfile=>marker.Profile==CombinedGuideEquipmentProfile;
 static void RequireCombined(G.Deployment reviewed,OrdinaryGenericFreshCreationPolicy creation)
 {G.ReviewedGuide1267Admission.Require(reviewed);if(reviewed.Sha256!=CombinedGuideDeploymentSha256||!creation.Named||creation.CreationPolicyId!=OrdinaryGenericFreshCreationPolicy.CareersV2PolicyId||creation.Career is not(1 or 2 or 3))throw Conflict("combined_source_and_creation");}
 public static FreshCombatQuestStore CreateCombinedGuideEquipment(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,G.Deployment normal,G.Deployment reviewed,OrdinaryGenericFreshCreationPolicy creation,TimeProvider? clock=null)
 {RequireCombined(reviewed,creation);G.ReviewedGuideDeployment.Require(normal);return CreateInternal(directory,policy,position,registry,clock,false,deployment:normal,ordinaryLife:true,ordinaryCreation:creation,multiPartEquipment:true,combinedGuide:true);}
 public static FreshCombatQuestStore OpenCombinedGuideEquipment(string directory,PinnedPolicy policy,All31Registry registry,G.Deployment normal,G.Deployment reviewed,OrdinaryGenericFreshCreationPolicy creation,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)
 {RequireCombined(reviewed,creation);G.ReviewedGuideDeployment.Require(normal);return OpenInternal(directory,policy,registry,faults,clock,false,deployment:normal,ordinaryLife:true,ordinaryCreation:creation,multiPartEquipment:true,combinedGuide:true);}
 static bool CombinedPartitionShape(ReviewedGuides1267Partition? p)
 {if(p is null||p.Namespace!="ReviewedGuides1267"||(p.Version!=1||p.OwnerBindings is not null)||p.DeploymentSha256!=CombinedGuideDeploymentSha256||p.Transactions.IsDefault||p.Transactions.Length>10||p.Revision!=p.Transactions.Length)return false;long previous=0;foreach(var e in p.Transactions){if(e is null||e.RootRevision<=previous||!Hash(e.BeforeRootSha256)||e.Transaction is null||e.Transaction.After is null||e.Transaction.After.Rewards.IsDefault||e.Transaction.After.TotalEarned is not(0 or 650 or 1300 or 1950)||e.Transaction.AfterSha256!=G.Policy.Hash(e.Transaction.After)||e.Transaction.TransactionSha256!=G.Policy.Hash(e.Transaction with{TransactionSha256=""}))return false;previous=e.RootRevision;}return true;}
 static void ValidateCombinedBootstrap(Aggregate a)
 {
  if(a.Profile==OrdinaryGroundProfile){ValidateOrdinaryGroundReviewedPartition(a);return;}
  if(a.Profile==Default1267Profile){ValidateDefault1267Partition(a);return;}
  if(a.Profile==CombinedGuideRebindProfile){ValidateRebindingPartition(a);return;}
  if(a.Profile==GsFreshBootstrapProfile){if(!Bytes(a.ReviewedGuides1267).AsSpan().SequenceEqual(Bytes(ReviewedGuides1267Partition.Fresh)))throw Conflict("gs_fresh_reviewed_must_be_empty");return;}
  if(a.Profile!=CombinedGuideEquipmentProfile){if(a.ReviewedGuides1267 is not null)throw Conflict("combined_foreign_profile");return;}
  if(a.SchemaVersion!=16||!CombinedPartitionShape(a.ReviewedGuides1267)||a.Equipment is not null)throw Conflict("combined_bootstrap_empty_partitions");
 }
}
