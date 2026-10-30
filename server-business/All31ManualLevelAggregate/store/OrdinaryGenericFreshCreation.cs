using G=XinWuLin.GenericNewQuest;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31SourceMonsters;
namespace XinWuLin.All31ManualLevel.Persistence;

// Trusted server-side fresh creation only; never a Join-time career mutation.
public sealed class OrdinaryGenericFreshCreationPolicy
{
 public int Career{get;}
 private OrdinaryGenericFreshCreationPolicy(int career){Career=career;}
 public static OrdinaryGenericFreshCreationPolicy Create(int career=1)
 {if(career is not(1 or 2))throw new InvalidDataException("ordinary_fresh_creation_career");return new(career);}
}
public sealed partial class FreshCombatQuestStore
{
 public static FreshCombatQuestStore CreateOrdinaryGeneric(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,G.Deployment deployment,OrdinaryGenericFreshCreationPolicy creation,TimeProvider? clock=null)
 {ArgumentNullException.ThrowIfNull(creation);RequireGenericRootDeployment(deployment);return CreateInternal(directory,policy,position,registry,clock,false,deployment:deployment,ordinaryLife:true,ordinaryCreation:creation);}
 public static FreshCombatQuestStore OpenOrdinaryGeneric(string directory,PinnedPolicy policy,All31Registry registry,G.Deployment deployment,OrdinaryGenericFreshCreationPolicy creation,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)
 {ArgumentNullException.ThrowIfNull(creation);RequireGenericRootDeployment(deployment);return OpenInternal(directory,policy,registry,faults,clock,false,deployment:deployment,ordinaryLife:true,ordinaryCreation:creation);}
 private static void ValidateOrdinaryCreation(bool ordinary,G.Deployment? deployment,OrdinaryGenericFreshCreationPolicy? creation)
 {if(creation is not null&&(!ordinary||deployment is null))throw Conflict("ordinary_creation_deployment_required");if(ordinary&&deployment is not null&&creation is null)throw Conflict("ordinary_generic_creation_required");}
}
