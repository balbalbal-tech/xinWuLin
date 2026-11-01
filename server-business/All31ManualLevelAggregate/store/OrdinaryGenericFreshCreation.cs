using G=XinWuLin.GenericNewQuest;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31SourceMonsters;
namespace XinWuLin.All31ManualLevel.Persistence;

// Trusted server-side fresh creation only; never a Join-time career mutation.
public sealed class OrdinaryGenericFreshCreationPolicy
{
 public int Career{get;}
 public string Name{get;}
 public bool Named{get;}
 public string? NamePolicyId=>Named?QuestModel.FreshNamedCharacterPolicyId:null;
 private OrdinaryGenericFreshCreationPolicy(int career,string name="新侠客",bool named=false){Career=career;Name=name;Named=named;}
 public static OrdinaryGenericFreshCreationPolicy Create(int career=1)
 {if(career is not(1 or 2))throw new InvalidDataException("ordinary_fresh_creation_career");return new(career);}
 public static OrdinaryGenericFreshCreationPolicy CreateNamed(string name,int career=1)
 {QuestModel.ValidateFreshCharacterName(name);if(career is not(1 or 2))throw new InvalidDataException("ordinary_fresh_creation_career");return new(career,name,true);}
}
public sealed partial class FreshCombatQuestStore
{
 public static FreshCombatQuestStore CreateOrdinaryGeneric(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,G.Deployment deployment,OrdinaryGenericFreshCreationPolicy creation,TimeProvider? clock=null)
 {ArgumentNullException.ThrowIfNull(creation);RequireGenericRootDeployment(deployment);return CreateInternal(directory,policy,position,registry,clock,false,deployment:deployment,ordinaryLife:true,ordinaryCreation:creation);}
 public static FreshCombatQuestStore OpenOrdinaryGeneric(string directory,PinnedPolicy policy,All31Registry registry,G.Deployment deployment,OrdinaryGenericFreshCreationPolicy creation,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)
 {ArgumentNullException.ThrowIfNull(creation);RequireGenericRootDeployment(deployment);return OpenInternal(directory,policy,registry,faults,clock,false,deployment:deployment,ordinaryLife:true,ordinaryCreation:creation);}
 private static string RequiredCreatedName(Marker marker)
 {
  if(marker.OrdinaryCreatedName is null&&marker.OrdinaryNamePolicyId is null)return "新侠客";
  if(marker.SchemaVersion!=SchemaFor(marker.Profile,true)||!IsOrdinaryLifeProfile(marker.Profile)||marker.OrdinaryCreatedCareer is not(1 or 2)||marker.OrdinaryNamePolicyId!=QuestModel.FreshNamedCharacterPolicyId||marker.OrdinaryCreatedName is null)throw new InvalidDataException("ordinary_named_creation_marker_binding");
  return QuestModel.ValidateFreshCharacterName(marker.OrdinaryCreatedName);
 }
 private static void ValidateOrdinaryCreation(bool ordinary,G.Deployment? deployment,OrdinaryGenericFreshCreationPolicy? creation)
 {if(creation is not null&&(!ordinary||deployment is null))throw Conflict("ordinary_creation_deployment_required");if(ordinary&&deployment is not null&&creation is null)throw Conflict("ordinary_generic_creation_required");}
}
