namespace Jianxia2.SourceComponents;
public sealed record HpAttributeObservation(int Hp2,int AttributeA8,int Attribute188,int Attribute189,int Attribute117,int Attribute118,int Root1104);
public readonly record struct HpBucketWrite(bool Written,int Before,int After,int WriterMode);
// Isolated observed owner, not a live NPC identity or complete attribute implementation.
public sealed class FiniteHpAttributeWriter
{
    private readonly HpAttributeObservation observation;
    public int Hp2 {get;private set;}
    public FiniteHpAttributeWriter(HpAttributeObservation completeObservation)
    {ArgumentNullException.ThrowIfNull(completeObservation);observation=completeObservation;Hp2=observation.Hp2;}
    // Reached positive HP bucket at5cc9a6..5cca06. No modifier->bucket conversion is inferred.
    public HpBucketWrite ConsumeReachedHpBucket(int amount)
    {
        int before=Hp2;if(amount<=0)return new(false,before,before,1);
        int delta=-amount;int after=unchecked(before+delta);
        if(before<0&&delta<0&&after>=0)after=int.MinValue;
        // NEW preflight rejects every unimplemented branch BEFORE the original first store.
        // Original performs its store first; failed admission here is NOT native rejection.
        if((observation.AttributeA8>>6)==3||observation.Attribute188!=0||observation.Attribute189!=0||
           observation.Attribute117>0||observation.Attribute118>0||observation.Root1104!=0||after>0)
            throw new NotSupportedException("Protection, state, surviving-hit event or root1104 path remains unclosed");
        Hp2=after; // source may retain zero OR negative HP; no fabricated clamp/death callback
        return new(true,before,after,1);
    }
}
