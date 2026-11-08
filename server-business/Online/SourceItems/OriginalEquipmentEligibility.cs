namespace Jianxia2.BusinessHost.SourceItems;

public sealed record OriginalEquipmentEligibilityResult(OriginalEquipmentRow Definition,int? NativePosition,string? Rejection)
{
    public bool Allowed=>Rejection is null;
}
// Independent candidate admission check, not authentication or an ownership grant.
public static class OriginalEquipmentEligibility
{
    public static OriginalEquipmentEligibilityResult Evaluate(OriginalEquipmentFamily family,ReadOnlySpan<byte> table,
        int line,int detail,int particular,OriginalEquipmentPositions positions,int actorLevel)
    {
        ArgumentNullException.ThrowIfNull(positions);
        var row=OriginalEquipmentSource.Read(family,table,line,detail,particular);
        int? slot=positions.Find(row.Detail);
        string? rejection=actorLevel<1?"actor_level_invalid":slot is null?"position_unsupported":
            row.RequiredGender.Length!=0?"gender_rule_unsupported":
            row.RequiredBody.Length!=0?"body_rule_unsupported":
            row.RequiredFaction.Length!=0?"faction_rule_unsupported":
            row.RequiredSchool.Length!=0?"school_rule_unsupported":
            actorLevel<row.RequiredLevel?"level_required":null;
        return new(row,slot,rejection);
    }
    // Source-to-instance binding must already be attested by a future authoritative
    // owner adapter. This method is only the isolated candidate plan boundary.
    public static EquipmentLocationPlan EquipCandidate(EquipmentPlanState state,string owner,long revision,
        string id,int generation,int sourceCell,string? expectedTarget,OriginalEquipmentFamily family,
        ReadOnlySpan<byte> table,int line,int detail,int particular,OriginalEquipmentPositions positions,int actorLevel)
    {
        var result=Evaluate(family,table,line,detail,particular,positions,actorLevel);
        if(!result.Allowed)throw new InvalidDataException("equipment_eligibility_"+result.Rejection);
        if(!state.Instances.TryGetValue(id,out var item)||item.NativePosition!=result.NativePosition)
            throw new InvalidDataException("equipment_eligibility_position_binding");
        return EquipmentLocationPlanner.Equip(state,owner,revision,id,generation,sourceCell,expectedTarget);
    }
}
