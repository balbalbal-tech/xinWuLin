namespace Jianxia2.SourceComponents;
public sealed partial class DamageCountedScaling
{
    public bool DifferenceStarted { get; private set; }
    public bool DifferenceCompleted { get; private set; }
    public int? EffectId { get; private set; }
    public int? DifferenceSum { get; private set; }
    // Contiguous continuation from the counted-scaling endpoint, with the same amount.
    public void ContinueAt5ca2e9(int effectId, Func<int,int> sourceAttribute,
        Func<int,int> targetAttribute, Func<int> targetKind, Func<int> sourceKind)
    {
        if (!Completed || Faulted || DifferenceStarted)
            throw new InvalidOperationException("Difference stage requires completed counted scaling once.");
        DifferenceStarted = true;
        EffectId = effectId;
        try
        {
            if (effectId is 10 or 12 or 13)
            {
                int[] differences = new int[5];
                for (int i=0;i<5;i++)
                    differences[i] = unchecked(sourceAttribute(0x191+2*i)-targetAttribute(0x192+2*i));
                int sum=0;
                foreach(int difference in differences) sum=unchecked(sum+Math.Max(0,difference));
                DifferenceSum=sum;
                int multiplier=targetKind()==5 && sourceKind()==5 ? 300 : 2000;
                int denominator=unchecked(sum+100);
                // NEW fail-closed equivalent of the source's invalid integer-division domain.
                if(denominator==0) throw new NotSupportedException("Original idiv denominator is zero.");
                int quotient=unchecked(sum*multiplier)/denominator;
                Amount=unchecked(Amount*(long)unchecked(quotient+1000))/1000;
            }
            DifferenceCompleted=true; // exact 5ca5fe, BEFORE equipment adjustment and RNG
        }
        catch { Faulted=true;throw; }
    }
}
