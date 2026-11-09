namespace Jianxia2.SourceComponents;
public static class BluePeriodicResources
{
    // Reached HP positive gate with conversion explicitly absent/bypassed. Costs are computed locals,
    // not raw skill Z values. Returns the updated local result, NOT callee completion.
    public static int ConsumeAtCostGateWithoutConversion(IDamageRawSource owner,int processedHpCost,
        bool capturedAssociatedObjectPresent,int processedManaCost,int priorResult)
    {
        int result=priorResult;
        if(processedHpCost>0)
        {
            if(owner.ReadAttribute(2)<processedHpCost)
            {owner.Write60abe0(2,1,0);result=0;}
            else owner.Write60abe0(2,unchecked(-processedHpCost),1);
        }
        if(capturedAssociatedObjectPresent&&processedManaCost>0)
        {
            if(owner.ReadAttribute(15)<processedManaCost)
            {owner.Write60abe0(15,0,0);result=0;}
            else owner.Write60abe0(15,unchecked(-processedManaCost),1);
        }
        return result; // reached69f338: further scalar costs and callee tail remain
    }
    // Actual reached69f1db does NOT repeat the earlier positive-cost gate.
    // Associated conversion can produce zero/negative HP cost; the native write still runs.
    public static int ConsumeReached69f1db(IDamageRawSource owner,int hpCost,
        bool capturedAssociatedObjectPresent,int manaCost,int priorResult)
    {
        int result=priorResult;
        if(owner.ReadAttribute(2)<hpCost){owner.Write60abe0(2,1,0);result=0;}
        else owner.Write60abe0(2,unchecked(-hpCost),1);
        if(capturedAssociatedObjectPresent&&manaCost>0)
        {
            if(owner.ReadAttribute(15)<manaCost){owner.Write60abe0(15,0,0);result=0;}
            else owner.Write60abe0(15,unchecked(-manaCost),1);
        }
        return result;
    }
}
