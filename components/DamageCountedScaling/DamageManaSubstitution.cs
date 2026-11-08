namespace Jianxia2.SourceComponents;
public sealed partial class DamageCountedScaling
{
    public bool ManaStarted { get; private set; }
    public bool ManaCompleted { get; private set; }
    public int? ManaDelta { get; private set; }
    // Only the positive/effect-ID branch from the immediately preceding RNG stage.
    public void ContinueAt5ca8d1(ICountedDamageTarget target)
    {
        if (!EquipmentCompleted || Faulted || ManaStarted || NextBoundary!=DamageAfterRandom.BeforePositiveEffectAt5ca8d1)
            throw new InvalidOperationException("Mana stage was not reached or already attempted.");
        ManaStarted=true;
        try
        {
            int b4=target.ReadAttribute(0xb4);
            int b3=target.ReadAttribute(0xb3);
            if(b3>0 && b4>0)
            {
                float factor=(float)((double)target.ReadAttribute(0x1e5)/-100.0+1.0);
                if(factor<0)factor=0;
                float product=(float)b4*factor;
                // x86 CVTTSS2SI: out-of-range/NaN gives the integer-indefinite value.
                int adjusted=float.IsNaN(product)||product>=2147483648.0f||product< -2147483648.0f
                    ? int.MinValue : (int)product;
                int mana=target.ReadAttribute(0xf);
                long numerator=unchecked((long)adjusted*Amount);
                long denominator=unchecked(10*b3);
                if(denominator==0 || (numerator==long.MinValue && denominator==-1))
                    throw new NotSupportedException("Original signed division fault domain.");
                int cap=Math.Min(unchecked((int)(numerator/denominator)),mana);
                int reduction=unchecked(cap*b3)/10;
                Amount=unchecked(Amount-(long)reduction);
                ManaDelta=unchecked(-cap);
                target.Write60abe0(0xf,ManaDelta.Value,1);
            }
            ManaCompleted=true; // stops at5caa7b, before held source-owner processing
        }
        catch {Faulted=true;throw;}
    }
}
