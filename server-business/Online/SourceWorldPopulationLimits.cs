using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

// Nullable DTO fields deliberately distinguish an omitted required field from an explicit zero ceiling.
public sealed record SourceWorldPopulationLimitsConfiguration(int? MaximumDynamicAttempts,int? MaximumFixedRecords,
    int? MaximumAnchors,long? PoolAdmissionBudgetBytes);

internal sealed class SourceWorldPopulationLimits
{
    internal SourceWorldPlannerOptions Options {get;}
    internal string? NonDefaultIdentitySha256 {get;}
    private SourceWorldPopulationLimits(int dynamicCount,int fixedCount,int anchors,long memory,bool singleMap=false)
    {
        if(dynamicCount is <0 or >SourceWorldPlan.MaximumAttempts||fixedCount is <0 or >SourceWorldPlan.MaximumFixedRecords||
            anchors is <0 or >SourceWorldPlan.MaximumAnchors||memory is <1 or >NewMobilePopulationBudget.MaximumMemoryBudgetBytes)
            throw new InvalidDataException("source_population_limits_range");
        // Validate the declared ceilings, not just today's lower recovered counts.
        // Uses the real pool's checked slot/byte arithmetic before any arrays or native roots.
        _=NewMobilePopulationBudget.CreateExplicit(dynamicCount,checked(fixedCount+(singleMap?0:SourceWorldStartup.RetainedFixtureCount)),singleMap?1:2,memory);
        Options=new(dynamicCount,fixedCount,anchors,singleMap?0:SourceWorldStartup.RetainedFixtureCount,singleMap?1:2,memory);
        if(singleMap||dynamicCount!=400||fixedCount!=20||anchors!=200||memory!=512L*1024*1024)
            NonDefaultIdentitySha256=SourceWorldPlanningIdentity.Digest(w=>{
                w.Write(singleMap?"NEW-single-map-population-limits-v1":"NEW-source-population-limits-v1");w.Write(dynamicCount);w.Write(fixedCount);w.Write(anchors);w.Write(memory);});
    }
    internal static SourceWorldPopulationLimits Resolve(SourceWorldPopulationLimitsConfiguration? config,bool singleMap=false)
    {
        if(config is null){if(singleMap)throw new InvalidDataException("single_map_explicit_limits_required");return new(400,20,200,512L*1024*1024);}
        if(config.MaximumDynamicAttempts is not {} dynamicCount||config.MaximumFixedRecords is not {} fixedCount||
            config.MaximumAnchors is not {} anchors||config.PoolAdmissionBudgetBytes is not {} memory)
            throw new InvalidDataException("source_population_limits_required_fields");
        return new(dynamicCount,fixedCount,anchors,memory,singleMap);
    }
}
