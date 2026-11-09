using System.Collections.Immutable;
using System.Text.Json.Serialization;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31SourceMonsters;
using G=XinWuLin.GenericNewQuest;
namespace XinWuLin.All31ManualLevel.Persistence;

// Explicit new fresh-only identity policy. Existing Adventure identities are
// source-policy references, not imported players, credentials or receipts.
public sealed class GsFreshCreationPolicy
{
 public const string PolicyId="NEW-gs-explicit-sex-fresh-creation-v1";
 public const string MaleIdentitySha256="f1b166b0586a3c910ac5fc8caaecc9ec1a0e27a651681c00eb0d0979e8d20e2f";
 public const string FemaleIdentitySha256="c663ee7a303c17a38e8de884a9daacfeb363bebfb03036ea0898e4684c9a090d";
 public OrdinaryGenericFreshCreationPolicy Ordinary{get;}
 public string Gender{get;}
 public int SourceSex=>Gender=="male"?1:2;
 public uint AppearanceId{get;}
 public string SourceIdentityPolicy=>Gender=="male"?"new-quanzhou-player-onboarding-v1":"new-quanzhou-female-onboarding-v2";
 public int SourceIdentityVersion=>Gender=="male"?1:2;
 public string SourceIdentitySha256=>Gender=="male"?MaleIdentitySha256:FemaleIdentitySha256;
 private GsFreshCreationPolicy(OrdinaryGenericFreshCreationPolicy ordinary,string gender,uint appearance){Ordinary=ordinary;Gender=gender;AppearanceId=appearance;}
 public static GsFreshCreationPolicy Create(string name,int career,string gender,uint appearance,string identityPolicy,int identityVersion)
 {
  if(!(gender=="male"&&appearance==1011&&identityPolicy=="new-quanzhou-player-onboarding-v1"&&identityVersion==1||gender=="female"&&appearance==10212&&identityPolicy=="new-quanzhou-female-onboarding-v2"&&identityVersion==2))throw new InvalidDataException("gs_fresh_explicit_sex_identity");
  return new(OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2(name,career),gender,appearance);
 }
 internal GsFreshIdentity Bind(string character)=>new(character,1,PolicyId,Gender,SourceSex,AppearanceId,SourceIdentityPolicy,SourceIdentityVersion,SourceIdentitySha256);
}
public sealed record GsFreshIdentity([property:JsonRequired]string CharacterId,[property:JsonRequired]int Generation,[property:JsonRequired]string CreationPolicy,[property:JsonRequired]string Gender,[property:JsonRequired]int SourceSex,[property:JsonRequired]uint AppearanceId,[property:JsonRequired]string SourceIdentityPolicy,[property:JsonRequired]int SourceIdentityVersion,[property:JsonRequired]string SourceIdentitySha256);
public sealed record GsFreshPartition([property:JsonRequired]string Namespace,[property:JsonRequired]int Version,[property:JsonRequired]long Revision,[property:JsonRequired]long EarnedExperience,[property:JsonRequired]bool ExecutionEnabled,[property:JsonRequired]string LayoutSourceSha256,[property:JsonRequired]GsFreshIdentity Identity,[property:JsonRequired]ImmutableSortedDictionary<string,int> Variables)
{
 public const string LayoutSha256="5a6eca0e91455ccaa047e3aea7362813789d733047ce1d39199bdb455f528026";
 internal static GsFreshPartition Fresh(GsFreshIdentity identity)=>new("GsStarterFresh",1,0,0,false,LayoutSha256,identity,Enumerable.Range(2968,80).Concat(new[]{3359,3378}).ToImmutableSortedDictionary(x=>x.ToString(System.Globalization.CultureInfo.InvariantCulture),_=>0,StringComparer.Ordinal));
}
public sealed partial class FreshCombatQuestStore
{
 public const string GsFreshBootstrapProfile="NEW-all31-gs-explicit-sex-empty-fresh-v1";
 public static string GsFreshBootstrapManifestSha256=>G.Policy.Hash(new{Version=1,Profile=GsFreshBootstrapProfile,Schema=17,Base=CombinedGuideEquipmentManifestSha256,Creation=GsFreshCreationPolicy.PolicyId,GsFreshCreationPolicy.MaleIdentitySha256,GsFreshCreationPolicy.FemaleIdentitySha256,Namespace="GsStarterFresh",PartitionVersion=1,Layout=GsFreshPartition.LayoutSha256,Variables="2968-3047,3359,3378=0",Generation=1,RootCharacterId="existing-guid-n-32hex",Access="create-read-cold-open-only-no-owner-capability",Migration="none",TaskAdmission="disabled",Rewards="none",CombatEffects="none"});
 public bool IsGsFreshBootstrapProfile=>marker.Profile==GsFreshBootstrapProfile;
 public static FreshCombatQuestStore CreateGsFreshBootstrap(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,G.Deployment normal,G.Deployment reviewed,GsFreshCreationPolicy creation,TimeProvider? clock=null)
 {ArgumentNullException.ThrowIfNull(creation);RequireCombined(reviewed,creation.Ordinary);G.ReviewedGuideDeployment.Require(normal);return CreateInternal(directory,policy,position,registry,clock,false,deployment:normal,ordinaryLife:true,ordinaryCreation:creation.Ordinary,multiPartEquipment:true,combinedGuide:true,gsCreation:creation);}
 public static FreshCombatQuestStore OpenGsFreshBootstrap(string directory,PinnedPolicy policy,All31Registry registry,G.Deployment normal,G.Deployment reviewed,GsFreshCreationPolicy creation,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)
 {ArgumentNullException.ThrowIfNull(creation);RequireCombined(reviewed,creation.Ordinary);G.ReviewedGuideDeployment.Require(normal);return OpenInternal(directory,policy,registry,faults,clock,false,deployment:normal,ordinaryLife:true,ordinaryCreation:creation.Ordinary,multiPartEquipment:true,combinedGuide:true,gsCreation:creation);}
 static void ValidateGsMarker(Marker m,GsFreshCreationPolicy? creation)
 {
  if(creation is null){if(m.GsFreshManifestSha256 is not null||m.GsFreshIdentity is not null)throw Conflict("gs_fresh_foreign_marker");return;}
  if(m.Profile!=GsFreshBootstrapProfile||m.SchemaVersion!=17||!Id(m.CharacterId)||m.GsFreshManifestSha256!=GsFreshBootstrapManifestSha256||m.GsFreshIdentity!=creation.Bind(m.CharacterId))throw Conflict("gs_fresh_marker_identity");
 }
 static void ValidateGsBootstrap(Aggregate a,Marker m)
 {
  if(a.Profile!=GsFreshBootstrapProfile){if(a.GsStarter is not null)throw Conflict("gs_fresh_foreign_partition");return;}
  var i=m.GsFreshIdentity;
  if(i is null||a.GsStarter is null||!Id(i.CharacterId)||i.CharacterId!=a.CharacterId||i.Generation!=1||i.CreationPolicy!=GsFreshCreationPolicy.PolicyId||a.SchemaVersion!=17||a.StoreRevision!=0||a.ConnectionGeneration!=0||a.GenericRoot is not null||!a.Inventory.IsEmpty||!a.MapHashes.IsEmpty||a.OrdinaryPoses is not null||a.Equipment is not null||!Bytes(a.LevelProgress).AsSpan().SequenceEqual(Bytes(LevelProgress.Fresh))||!Bytes(a.PlayerLife).AsSpan().SequenceEqual(Bytes(OrdinaryPlayerLife.Fresh)))throw Conflict("gs_fresh_empty_root_required");
  if(!Bytes(a.GsStarter).AsSpan().SequenceEqual(Bytes(GsFreshPartition.Fresh(i)))||!Bytes(a.MultiEquipment).AsSpan().SequenceEqual(Bytes(MultiPartEquipmentPartition.Fresh))||!Bytes(a.ReviewedGuides1267).AsSpan().SequenceEqual(Bytes(ReviewedGuides1267Partition.Fresh))||!Bytes(a.KillQuest).AsSpan().SequenceEqual(Bytes(KillQuestProgress.Fresh))||!Bytes(a.GuideQuest).AsSpan().SequenceEqual(Bytes(GuideQuestProgress.Fresh)))throw Conflict("gs_fresh_progress_import_forbidden");
 }
}
