namespace GsAiStaticRecovery.Heading;

/// <summary>Required admitted backing and original-distance boundary. Implementors
/// must not silently supply zero/default memory or label approximate FP recovered.</summary>
public interface IHeadingNative
{
    ulong ReadPointer(ulong address);
    int ReadInt32(ulong address);
    int Distance506118(int sourceX,int sourceY,int targetX,int targetY);
}

public static class HeadingIntegerControl
{
    private const ulong SinGot=0x1e8a8b0;

    // Original 516D81 through inclusive RET 516EDA. Integer/control recovery only.
    public static int Direction516D81(IHeadingNative n,int sourceX,int sourceY,int targetX,int targetY)
    {
        System.ArgumentNullException.ThrowIfNull(n); // NEW managed dependency guard.
        if(sourceX==targetX && sourceY==targetY)return -1;
        int distance=n.Distance506118(sourceX,sourceY,targetX,targetY);
        if(distance==0)return -1;
        int numerator=unchecked((targetY-sourceY)<<10);
        // IDIV truncates toward zero. INT_MIN/-1 faults on native x86; the
        // managed divide likewise rejects overflow, without claiming signal ABI.
        int ratio=numerator/distance;
        int selected=-1;
        for(int i=0;i<=31;i++)
        {
            if(ReadSin(n,i)<ratio)break;
            selected=i;
        }
        // No invented clamp when selected remains -1. The original performs
        // this access; the required memory provider owns exact domain admission.
        if(ReadSin(n,selected)!=ratio)
        {
            int lowerDifference=unchecked(ReadSin(n,selected)-ratio);
            int upperDifference=unchecked(ratio-ReadSin(n,(long)selected+1));
            if(lowerDifference>upperDifference)selected=unchecked(selected+1);
        }
        if(unchecked(targetX-sourceX)>=0 && selected!=0)
            selected=unchecked(64-selected);
        return selected;
    }

    // Original 516EDB through inclusive RET 516F08; not a modulo operation.
    public static int Scale516EDB(int direction,int count)
        => count<=0 ? -1 : unchecked(count*direction)>>6;

    private static int ReadSin(IHeadingNative n,long index)
    {
        // Resolve both indirections on every original access; no cached table.
        ulong pointerObject=n.ReadPointer(SinGot);
        ulong table=n.ReadPointer(pointerObject);
        return n.ReadInt32(unchecked(table+(ulong)(index*4)));
    }
}
