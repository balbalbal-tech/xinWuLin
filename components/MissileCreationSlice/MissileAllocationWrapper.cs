namespace Jianxia2.SourceComponents;
public interface IMissileAllocationCalls
{
    int ReadManager70();void WriteManager70(int value);
    int Allocate6954a6(int world,int x,int y,int associationKey);
}
public static class MissileAllocationWrapper
{
    public static int Run6b1606(IMissileAllocationCalls owner,int world,int x,int y,byte flag)
    {
        if(flag==0)return owner.Allocate6954a6(world,x,y,0);
        int key=owner.ReadManager70();int result=owner.Allocate6954a6(world,x,y,key);
        int next=owner.ReadManager70()==-1?1:unchecked(owner.ReadManager70()+1);
        owner.WriteManager70(next);return result;
    }
}
public sealed partial class MissileCreationSlice
{
    // NEW finite adapter: only original association key0 and this held world are supported.
    // Coordinate conversion is a required observation-producing dependency, not guessed here.
    public int Allocate6954a6KeyZero(int requestedWorld,int x,int y,int associationKey,
        Func<int,int,MissileCellFields> convertCoordinates)
    {
        RequireLive();
        if(requestedWorld!=world||associationKey!=0)throw new NotSupportedException("Finite same-world key0 allocation only.");
        if(indices.ReadNext()==0)return -1;
        var result=CreateFromCoordinateObservation(convertCoordinates(x,y));
        return result.Boundary switch
        {
            CreationBoundary.CreatedFiniteObject=>result.CandidateIndex,
            CreationBoundary.PoolEmpty or CreationBoundary.NativeRejectedRegion=>-1,
            _=>throw new NotSupportedException("Actual region observation is missing.")
        };
    }
    // Reached e23b26 only, AFTER the intervening6a4a92 initialization has run.
    public void ResetReachedE23b26(int index)
    {
        RequireLive();if(index<=0||index>=bodies.Length||Read(bodies[index],0x2c)!=index)
            throw new InvalidOperationException("Active held identity required.");
        Write(bodies[index],0x8c,0);
    }
}
