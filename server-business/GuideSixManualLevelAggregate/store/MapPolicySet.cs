using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using G=XinWuLin.GuideSixQuest;
namespace XinWuLin.GuideSixManualLevel.Persistence;

public sealed partial class FreshCombatQuestStore
{
 private readonly MapScopedRuntimePolicySet? mapPolicies;
 public MapScopedRuntimePolicySet? RuntimeMapPolicies=>mapPolicies;
 // Resolve only inside the trusted store; no fallback from a configured set to arbitrary maps.
 private static PrototypeRuntimePolicy? SelectMapPolicy(uint mapId,PrototypeRuntimePolicy? single,MapScopedRuntimePolicySet? maps)=>maps is null?single:maps.RequireMap(mapId);
 private PrototypeRuntimePolicy? PolicyForMap(uint mapId)=>SelectMapPolicy(mapId,prototypePolicy,mapPolicies);
 private static void ValidateMapPolicyArguments(All31Registry registry,PrototypeRuntimePolicy? single,G.Deployment? deployment,MapScopedRuntimePolicySet? maps)
 {
  if(maps is not null&&(!maps.OwnsRegistry(registry)||single is not null||deployment is not null))throw new InvalidDataException("map_policy_set_owned_exclusive");
 }
 private static void RequireFieldMap(int mapId,bool field,PrototypeRuntimePolicy? single,MapScopedRuntimePolicySet? maps)
 {
  if(maps is not null){if(mapId<0)throw new InvalidDataException("map_policy_set_unconfigured");_=maps.RequireMap((uint)mapId);return;}
  if(field&&mapId!=(single?.MapId??3u))throw new InvalidDataException(single?.IsMapScopedV4==true?"field_profile_owned_map_only":"field_profile_map3_only");
 }
 private static string MapSetCombatPolicySha256(MapScopedRuntimePolicySet maps)=>NewCombatPolicy.Hash(new{Base=CombatPolicySha256,maps.IdentitySha256,Members=maps.Maps.Values.OrderBy(p=>p.MapId).Select(p=>new{p.MapId,p.PolicyId}),PrototypeRuntimePolicy.MaximumLeash,RuntimeReset="source-spawn-idle-on-new-session-v1"});
 public static FreshCombatQuestStore CreateRuntimeMapFields(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,MapScopedRuntimePolicySet maps,TimeProvider? clock=null)
 {ArgumentNullException.ThrowIfNull(maps);return CreateInternal(directory,policy,position,registry,clock,true,mapPolicies:maps);}
 public static FreshCombatQuestStore OpenRuntimeMapFields(string directory,PinnedPolicy policy,All31Registry registry,MapScopedRuntimePolicySet maps,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)
 {ArgumentNullException.ThrowIfNull(maps);return OpenInternal(directory,policy,registry,faults,clock,true,mapPolicies:maps);}
}
