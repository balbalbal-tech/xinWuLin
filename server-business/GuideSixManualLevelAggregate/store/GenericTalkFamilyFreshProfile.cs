using System.Collections.Immutable;
using System.Text.Json;
using G=XinWuLin.GuideSixQuest;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31SourceMonsters;
using XinWuLin.All31Combat;
namespace XinWuLin.GuideSixManualLevel.Persistence;

// NEW trusted-server creation configuration. No client career/stat mutation API.
// Career2/3 are this reviewed family slice's explicit creation choices; task IDs
// come from the owned deployment, not a second quest-specific factory or ledger.
public sealed class GenericTalkFamilyFreshPolicy
{
 public const string Family="NEW-configured-source-talk-family-fresh-v1";
 public int CreatedCareer{get;}
 public string DeploymentIdentity{get;}
 public string Identity{get;}
 public const string GuideFamily="NEW-configured-source-talk-kill-guide-six-fresh-v3";
 private bool GuideMode=>owned.QuestIds.Any(id=>owned.Get(id).Primitive=="Guide");
 public string SaveProfile=>(GuideMode?GuideFamily:Family)+":"+Identity;
 public ImmutableArray<uint> SourceMaps{get;}
 private readonly G.Deployment owned;
 private GenericTalkFamilyFreshPolicy(G.Deployment d,int career)
 {owned=d;CreatedCareer=career;DeploymentIdentity=d.Sha256;Identity=d.QuestIds.Any(id=>d.Get(id).Primitive=="Guide")?GuideIdentityFor(d.Sha256,career):IdentityFor(d.Sha256,career);SourceMaps=d.QuestIds.SelectMany(id=>d.Get(id).Publishers.Concat(d.Get(id).Verifiers)).Select(n=>n.MapId).Distinct().Order().ToImmutableArray();}
 public static GenericTalkFamilyFreshPolicy ParseTrustedConfiguration(ReadOnlyMemory<byte> input,G.Deployment deployment)
 {
  ArgumentNullException.ThrowIfNull(deployment);if(input.Length<1||input.Length>4096)throw new InvalidDataException("talk_family_creation_budget");
  byte[] b=(input.Span.StartsWith(new byte[]{239,187,191})?input[3..]:input).ToArray();using var d=JsonDocument.Parse(b,new JsonDocumentOptions{MaxDepth=4});var r=d.RootElement;
  if(r.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("talk_family_creation_object");var keys=new HashSet<string>(StringComparer.Ordinal);
  foreach(var p in r.EnumerateObject())if(!keys.Add(p.Name)||p.Name is not("version" or "family" or "enabled" or "createdCareer" or "deploymentIdentity"))throw new InvalidDataException("talk_family_creation_unknown_or_duplicate");
  if(keys.Count!=5||r.GetProperty("version").GetInt32()!=(deployment.QuestIds.Any(id=>deployment.Get(id).Primitive=="Guide")?3:1)||r.GetProperty("family").GetString()!=(deployment.QuestIds.Any(id=>deployment.Get(id).Primitive=="Guide")?GuideFamily:Family)||!r.GetProperty("enabled").GetBoolean()||r.GetProperty("deploymentIdentity").GetString()!=deployment.Sha256)throw new InvalidDataException("talk_family_creation_not_enabled_or_bound");
  int career=r.GetProperty("createdCareer").GetInt32();if(career is not(2 or 3))throw new InvalidDataException("talk_family_creation_reviewed_career_only");FreshCombatQuestStore.RequireGuideOrOldDeployment(deployment);
  if(deployment.QuestIds.Any(id=>id is 1201 or 1202 or 1203)||!deployment.QuestIds.Any(id=>{var q=deployment.Get(id);return q.MinLevel<=1&&(q.MaxLevel==0||q.MaxLevel>=1)&&(q.CareerMask==0||(q.CareerMask&(1<<career))!=0)&&q.Sect==0&&q.Gender==0&&q.Camp==0&&q.Prerequisites.IsEmpty;}))throw new InvalidDataException("talk_family_creation_no_eligible_fresh_definition");
  return new(deployment,career);
 }
 internal void RequireOwned(G.Deployment? deployment){if(deployment is null||!ReferenceEquals(deployment,owned)||deployment.Sha256!=DeploymentIdentity)throw new InvalidDataException("talk_family_creation_exact_deployment");}
 internal static string GuideIdentityFor(string deployment,int career)=>G.Policy.Hash(new{Version=3,Family=GuideFamily,Schema=9,CorePolicy=G.Policy.Version,DeploymentIdentity=deployment,CreatedCareer=career,Level=1,Sect=0,InitialExperience=0,Inventory="empty"});
 internal static string IdentityFor(string deployment,int career)=>G.Policy.Hash(new{Version=1,Family,DeploymentIdentity=deployment,CreatedCareer=career,Level=1,Sect=0,InitialExperience=0,Inventory="empty",Eligibility="NEW-mask-and-one-shift-career-not-original-GS"});
}
public sealed partial class FreshCombatQuestStore
{
 public static FreshCombatQuestStore CreateGenericTalkFamily(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,G.Deployment deployment,GenericTalkFamilyFreshPolicy creation,TimeProvider? clock=null)
 {ArgumentNullException.ThrowIfNull(creation);creation.RequireOwned(deployment);RequireGenericRootDeployment(deployment);return CreateInternal(directory,policy,position,registry,clock,false,deployment:deployment,family:creation);}
 public static FreshCombatQuestStore OpenGenericTalkFamily(string directory,PinnedPolicy policy,All31Registry registry,G.Deployment deployment,GenericTalkFamilyFreshPolicy creation,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)
 {ArgumentNullException.ThrowIfNull(creation);creation.RequireOwned(deployment);RequireGenericRootDeployment(deployment);return OpenInternal(directory,policy,registry,faults,clock,false,deployment:deployment,family:creation);}
 private static QuestState CreateTalkFamilySeed(PinnedPolicy p,int career)=>QuestModel.CreateIsolatedFixture(p,new("新侠客",1,career,0,0,ImmutableSortedDictionary.Create<string,int>(StringComparer.Ordinal)));
 private static void ValidateFamilyArguments(G.Deployment? d,GenericTalkFamilyFreshPolicy? family,bool field,PrototypeRuntimePolicy? p,bool career2Test,MapScopedRuntimePolicySet? maps)
 {if(HasGuide(d)&&family is null)throw new InvalidDataException("guide_explicit_fresh_policy_required");if(family is null)return;family.RequireOwned(d);if(field||p is not null||career2Test||maps is not null)throw new InvalidDataException("talk_family_creation_not_combined_with_other_profile");}
 private static int RequiredCreatedCareer(Marker m,G.Deployment? d)
 {
  if(m.GenericCreatedCareer is{} career)
  {if(d is null||career is not(2 or 3)||m.Profile!=(HasGuide(d)?GenericTalkFamilyFreshPolicy.GuideFamily+":"+GenericTalkFamilyFreshPolicy.GuideIdentityFor(d.Sha256,career):GenericTalkFamilyFreshPolicy.Family+":"+GenericTalkFamilyFreshPolicy.IdentityFor(d.Sha256,career)))throw new InvalidDataException("talk_family_marker_creation_binding");return career;}
  if(m.Profile.StartsWith(GenericTalkFamilyFreshPolicy.Family+":",StringComparison.Ordinal)||m.Profile.StartsWith(GenericTalkFamilyFreshPolicy.GuideFamily+":",StringComparison.Ordinal))throw new InvalidDataException("talk_family_marker_creation_missing");
  return m.Profile==GenericTalk1204Career2TestProfile?2:1;
 }
}
