namespace Jianxia2.SourceComponents;
public static class BlueAssociatedPeriodicCost
{
    // Reached69f059, fourth argument0 and fifth byte exactly1. Costs are computed locals,
    // captured association is only a presence gate; every attribute belongs to original caster.
    // Periodic tail69f338..69ffeb has zero extra costs and skips inventory, returning this result.
    public static int ConvertConsumeAndFinishReached69f059(IDamageRawSource caster,int hpCost,
        bool capturedAssociatedObjectPresent,int manaCost,int priorResult)
    {
        if(hpCost<=0)
            return BluePeriodicResources.ConsumeAtCostGateWithoutConversion(caster,hpCost,
                capturedAssociatedObjectPresent,manaCost,priorResult);
        if(capturedAssociatedObjectPresent)
        {
            int currentMana=caster.ReadAttribute(0x0f);
            if(currentMana>manaCost)
            {
                int b4=caster.ReadAttribute(0xb4);
                int b3=caster.ReadAttribute(0xb3);
                if(b3>0&&b4>0)
                {
                    float multiplier=(float)(caster.ReadAttribute(0x1e5)/-100.0+1.0);
                    if(multiplier<0)multiplier=0;
                    float scaled=(float)b4*multiplier;
                    int scaledB4=float.IsNaN(scaled)||scaled>=2147483648.0||scaled< -2147483648.0
                        ?int.MinValue:(int)scaled; // native CVTTSS2SI indefinite on invalid conversion
                    int denominator=unchecked(b3*10);
                    // Positive b3 makes denominator nonzero and even: neither native idiv fault is reachable.
                    int transfer=unchecked(hpCost*scaledB4)/denominator;
                    int available=unchecked(currentMana-manaCost);
                    if(transfer>available)transfer=available;
                    manaCost=unchecked(manaCost+transfer);
                    hpCost=unchecked(hpCost-unchecked(transfer*b3)/10);
                }
            }
        }
        // Do not re-check hpCost positivity after conversion. Writes may be zero or increase HP.
        return BluePeriodicResources.ConsumeReached69f1db(caster,hpCost,
            capturedAssociatedObjectPresent,manaCost,priorResult);
    }
}
