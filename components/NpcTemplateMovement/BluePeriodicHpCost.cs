namespace Jianxia2.SourceComponents;
public static class BluePeriodicHpCost
{
    // Reached69ee7b: fifth argument1, earlier captured associated object null.
    // Thus percentage local is0 and no associated B3/B4 conversion is entered.
    public static int ProduceAndConsumeWithoutAssociatedObject(IDamageRawSource owner,int level,
        Func<int,int,IDamageRawSource,int> virtual20,int priorResult)
    {
        int cost=virtual20(0x23,level,owner);
        int firstMaximum=owner.ReadAttribute(1);
        int secondMaximum=owner.ReadAttribute(1);
        // Preserve both original reads even though the periodic percentage local is0.
        int percentagePart=firstMaximum>10000?unchecked((secondMaximum/100)*0):unchecked(secondMaximum*0)/100;
        cost=unchecked(cost+percentagePart);
        if(cost>0)cost=unchecked(cost+unchecked(owner.ReadAttribute(0x35)*cost)/100);
        return BluePeriodicResources.ConsumeAtCostGateWithoutConversion(owner,cost,false,0,priorResult);
    }
}
