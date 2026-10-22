using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// Exact immutable world binding for the four new recovery parents. Shape-only
// helpers remain structural and cannot establish configuration authority.
public static class MobileAggregatedQiRecoveryWireContract
{
    public static bool KnownMode(string? mode)=>mode is MobileBladeRootCombatContract.RuntimeMode or MobileBladeRootFieldContract.RuntimeMode or MobileBladeRootEnduranceContract.RuntimeMode;
    public static string? StatePolicy(string? mode)=>mode switch
    {
        MobileBladeRootCombatContract.RuntimeMode=>MobileBladeRootCombatContract.PolicyId,
        MobileBladeRootFieldContract.RuntimeMode=>MobileBladeRootFieldContract.PolicyId,
        MobileBladeRootEnduranceContract.RuntimeMode=>MobileBladeRootEnduranceContract.PolicyId,
        _=>null
    };
    public static MobileBladeActionDefinition? Expected(string? mode,string? id)
    {
        if(!KnownMode(mode))return null;
        var d=MobileAggregatedQiRecoveryContract.Find(id);if(d is null)return null;
        // Field shares standard damage only under the explicit field mode. The
        // Host provider separately requires its exact world49 marker/hash.
        if(mode is MobileBladeRootCombatContract.RuntimeMode or MobileBladeRootFieldContract.RuntimeMode)return MobileSkillCostDomains.IsConfigured(id)?MobileSkillCostDomains.Upgrade(d):d;
        var h=MobileBladeRootEnduranceContract.TargetHealth;
        string recipe=FormattableString.Invariant($"blade-root-endurance-config-v1|base-definition={d.ConfigurationDigest}|health-policy={h.Id}|version={h.Version}|base-hp={h.BaseHp}|multiplier={h.Multiplier}|maximum-hp={h.MaxHp}|target=28732|map=8");
        var result=d with{ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe)))};
        return MobileSkillCostDomains.IsConfigured(id)?MobileSkillCostDomains.Upgrade(result):result;
    }
    public static bool MatchesDefinition(MobileBladeActionDefinition? d,string? mode)=>d is not null&&Expected(mode,d.DefinitionId) is{} expected&&d==expected;
    public static bool MatchesCatalog(IReadOnlyList<MobileBladeActionDefinition>? definitions,string? mode)
    {
        if(!KnownMode(mode)||definitions is null||definitions.Any(d=>d is null))return false;
        var four=definitions.Where(d=>MobileAggregatedQiRecoveryContract.IsResourceDefinition(d.DefinitionId)).ToArray();
        return four.Length==4&&four.Select(d=>d.DefinitionId).Distinct(StringComparer.Ordinal).Count()==4&&four.All(d=>MatchesDefinition(d,mode));
    }
    private static bool TargetAllowed(string? mode,uint uid)=>mode switch
    {
        MobileBladeRootCombatContract.RuntimeMode=>uid==28732,
        MobileBladeRootFieldContract.RuntimeMode=>MobileBladeRootFieldContract.IsTarget(uid),
        MobileBladeRootEnduranceContract.RuntimeMode=>MobileBladeEnduranceCampContract.IsTarget(uid),
        _=>false
    };
    public static bool MatchesState(MobileTumoDemoState? state,string? mode)=>state is not null&&KnownMode(mode)&&
        state.PolicyId==StatePolicy(mode)&&MobileSkillCostDomains.MatchesCatalogVersion(state.ActionCatalogVersion,state.Definitions)&&state.MapId is 25 or 8&&
        MatchesCatalog(state.Definitions,mode)&&MobileSkillCostDomains.MatchesWorldCatalog(state.Definitions,mode)&&MobileAggregatedQiRecoveryContract.IsViewValid(state.AggregatedQi)&&
        (mode==MobileBladeRootEnduranceContract.RuntimeMode?state.TargetHealth==MobileBladeRootEnduranceContract.TargetHealth:state.TargetHealth is null)&&
        (!state.TargetKnown||state.MapId==8&&TargetAllowed(mode,state.TargetUid))&&
        (mode!=MobileBladeRootFieldContract.RuntimeMode||state.Targets is not null&&MobileBladeRootFieldContract.IsTargetsShapeValid(state.Targets));
    public static bool MatchesObserver(MobileBladeObserverStart? start)=>start is not null&&KnownMode(start.RuntimeMode)&&
        start.MapId==8&&TargetAllowed(start.RuntimeMode,start.TargetUid)&&
        (start.RuntimeMode==MobileBladeRootEnduranceContract.RuntimeMode?start.TargetHealth==MobileBladeRootEnduranceContract.TargetHealth&&start.MaximumHp==1440:start.TargetHealth is null&&start.MaximumHp==144)&&
        MatchesDefinition(start.Definition,start.RuntimeMode);
}
