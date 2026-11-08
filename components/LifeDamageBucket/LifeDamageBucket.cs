namespace Jianxia2.SourceComponents;
public readonly record struct LifeBucketStage(long CappedAmount,int Bucket,int Total,int Target1248);
// Isolated local/target-field owner. Not a complete receiver loop or live NPC binding.
public sealed class LifeDamageBucket
{
    private readonly FiniteHpAttributeWriter target;
    private bool writerAttempted;
    public int Bucket {get;private set;}
    public int Total {get;private set;}
    public int Target1248 {get;private set;}
    public LifeDamageBucket(FiniteHpAttributeWriter target,int observedBucket,int observedTotal,int observedTarget1248)
    {ArgumentNullException.ThrowIfNull(target);this.target=target;Bucket=observedBucket;Total=observedTotal;Target1248=observedTarget1248;}
    // Reached5cbaf5 with effect10/11 and ALREADY processed signed64 local rbp-270.
    // rawRecordValue is rbp-308, not asserted equal to the processed amount.
    public LifeBucketStage StageReachedLifeTail(int effectIndex,long processedAmount,int rawRecordValue)
    {
        if(writerAttempted)throw new InvalidOperationException("Writer boundary already attempted");
        if(effectIndex is not (10 or 11))throw new NotSupportedException("Finite life bucket only");
        // 5cbb4c compares first read; on cap 5cbb83 rereads. This isolated target is synchronous.
        long amount=processedAmount;if(target.Hp2<amount)amount=target.Hp2;
        Target1248=rawRecordValue;
        Bucket=unchecked((int)amount); // assignment, NOT accumulation
        Total=unchecked(Total+(int)amount);
        return new(amount,Bucket,Total,Target1248);
    }
    // Explicitly reached5cc9b5 AFTER record iteration and its intervening work.
    // NEW single-attempt guard, not a claim native code carries this token.
    public HpBucketWrite ApplyReachedHpWriter()
    {
        if(writerAttempted)throw new InvalidOperationException("Writer boundary cannot replay");
        writerAttempted=true;return target.ConsumeReachedHpBucket(Bucket);
        // Boundary is5cca0b on a write, not end of5c5d52; follow-up effects remain unexecuted.
    }
}
