namespace Jianxia2.BusinessHost;

// NEW configured-supply v3 issues exactly one item; this is not an original GS rule.
// Both the offer and the proposal use this pure, overflow-safe capacity predicate.
internal static class ConfiguredMedicineSupplyCapacity
{
    internal static bool HasCapacity(int freeCells,long currentWeight,int maximumWeight,int itemWeight)=>
        freeCells>0&&currentWeight>=0&&maximumWeight>=currentWeight&&itemWeight>=0&&itemWeight<=maximumWeight-currentWeight;
}
