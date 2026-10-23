using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

/// <summary>Explicit two-part source plan. Neither part grants fixed wire admission.</summary>
public sealed class SourceWorldPlanV2
{
    public SourceWorldPlan DynamicPart { get; }
    public SourceFixedPopulationPlan FixedPart { get; }
    public SourceWorldBudgetRequirements CombinedBudget { get; }
    public string IdentitySha256 { get; }
    public bool FixedWireEnabled=>false;
    internal SourceWorldPlanV2(SourceWorldPlan dynamicPart,SourceFixedPopulationPlan fixedPart,int originalFixedCount)
    {
        ArgumentNullException.ThrowIfNull(dynamicPart);ArgumentNullException.ThrowIfNull(fixedPart);
        if(!dynamicPart.IsDynamicPartV2||dynamicPart.FixedRecords.Count!=0||dynamicPart.Budget.FixedRecordCapacity!=0||
            fixedPart.SourceInventorySha256!=dynamicPart.SourceInventoryIdentitySha256||
            originalFixedCount!=fixedPart.SourceRecordCount||originalFixedCount is <0 or >SourceWorldPlan.MaximumFixedRecords)
            throw new InvalidDataException("source_world_v2_part_identity");
        var b=dynamicPart.Budget;
        var allocation=NewMobilePopulationBudget.CreateExplicit(b.DynamicAttemptCapacity,checked(originalFixedCount+b.RetainedOrdinaryCapacity),b.PlayerCapacity,b.ApprovedAdmissionBytes);
        CombinedBudget=new(b.DynamicAttemptCapacity,originalFixedCount,b.RetainedOrdinaryCapacity,b.PlayerCapacity,
            allocation.OrdinaryNpcCapacity,allocation.AvatarNpcCapacity,allocation.NpcSlotArrayLength,allocation.RequiredAdmissionBytes,allocation.MemoryBudgetBytes);
        DynamicPart=dynamicPart;FixedPart=fixedPart;
        IdentitySha256=SourceWorldPlanningIdentity.Digest(w=>{w.Write("source-world-plan-v2");w.Write(dynamicPart.IdentitySha256);w.Write(fixedPart.IdentitySha256);
            w.Write(CombinedBudget.DynamicAttemptCapacity);w.Write(CombinedBudget.FixedRecordCapacity);w.Write(CombinedBudget.RetainedOrdinaryCapacity);
            w.Write(CombinedBudget.PlayerCapacity);w.Write(CombinedBudget.RequiredAdmissionBytes);w.Write(CombinedBudget.ApprovedAdmissionBytes);});
    }
}
