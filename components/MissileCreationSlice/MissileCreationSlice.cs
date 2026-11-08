using System.Buffers.Binary;
namespace Jianxia2.SourceComponents;
public enum CreationBoundary { PoolEmpty, CoordinateObservationMissing, RegionObservationMissing, NativeRejectedRegion, CreatedFiniteObject }
public readonly record struct CreationCheckpoint(uint SourcePc,int ActiveCount,int MembershipCount);
public readonly record struct CreationResult(CreationBoundary Boundary,int CandidateIndex);

/// <summary>NEW single-world, alias-key0 creation composition from owned snapshots.
/// Coordinate conversion/region readiness are observations, not inferred authority.</summary>
public sealed partial class MissileCreationSlice
{
    private readonly MissileIndexOrder indices;
    private readonly MissileRegionMembership membership;
    private readonly Dictionary<int,bool> readiness=[];
    private readonly Dictionary<int,RegionActivityCounter> dynamicReadiness=[];
    private readonly byte[][] bodies;
    private readonly int world;
    private bool faulted;
    private readonly List<CreationCheckpoint> checkpoints=[];
    // NEW finite entry for the successful fresh index initialization slice of69540a.
    // Images are still observed free bodies; this does not implement native construction.
    public static MissileCreationSlice FromFreshIndexInitialization(int worldId,byte[][] observedFreeBodies)
    {
        var initialized=MissileIndexOrder.CreateFresh(observedFreeBodies.Length);
        var owner=new MissileCreationSlice(worldId,initialized.CopyOrder(),observedFreeBodies);
        for(int i=owner.bodies.Length-1;i>0;i--)Write(owner.bodies[i],0x110,i);
        return owner;
    }
    // NEW safety restriction: do not reset a pool containing live objects.
    public void ResetQuiescentIndexCount()
    {
        RequireLive();if(indices.ActiveCount!=0)throw new InvalidOperationException("Release every held object before reset");
        indices.ResetCountOnly();
    }
    public CreationCheckpoint[] CopyCheckpoints()=>checkpoints.ToArray();
    public MissileCreationSlice(int worldId,int[] observedPermutation,byte[][] observedFreeBodies)
    {
        if(worldId<0)throw new ArgumentOutOfRangeException(nameof(worldId));
        if(observedFreeBodies.Length!=observedPermutation.Length)throw new ArgumentException("Same pool shape required");
        indices=new(observedPermutation,0);membership=new(observedPermutation.Length);world=worldId;
        bodies=new byte[observedFreeBodies.Length][];
        for(int i=0;i<bodies.Length;i++)
        {
            byte[] original=observedFreeBodies[i];
            if(original is null||original.Length!=0x120)throw new ArgumentException("Exact source-shape images required");
            bodies[i]=(byte[])original.Clone();
            if(i==0)continue;
            if(Read(bodies[i],0x2c)!=-1||Read(bodies[i],0x114)!=0)throw new ArgumentException("Known free, detached snapshots required");
            membership.AddDetachedSlot(i);
        }
    }
    // Explicit NEW observation binding, NOT region activation or publication.
    public void BindRegionObservation(int region,bool observed1f80Nonzero)
    {
        RequireLive();if(region<0||readiness.ContainsKey(region))throw new ArgumentException("Unique nonnegative region required");
        membership.AddRegion(region,observed1f80Nonzero);readiness.Add(region,observed1f80Nonzero);
    }
    // NEW shared finite field owner; each create re-reads its current value.
    public void BindRegionActivity(int region,RegionActivityCounter activity)
    {
        RequireLive();ArgumentNullException.ThrowIfNull(activity);
        BindRegionObservation(region,activity.AllowsMissileCreation);
        dynamicReadiness.Add(region,activity);
    }
    public CreationResult CreateFromCoordinateObservation(MissileCellFields? observedOutputs)
    {
        RequireLive();checkpoints.Clear();int index=indices.ReadNext();
        if(index==0)return new(CreationBoundary.PoolEmpty,0);
        if(observedOutputs is not{} p)return new(CreationBoundary.CoordinateObservationMissing,index);
        faulted=true; // NEW fail-stop if an unexpected exception interrupts held mutations.
        byte[] body=bodies[index];
        Write(body,0x90,p.Region90);Write(body,0x94,p.Cell94);Write(body,0x98,p.Cell98);
        Write(body,0x9c,p.Fraction9c);Write(body,0xa0,p.FractionA0);
        checkpoints.Add(new(0x6955f2,indices.ActiveCount,0));
        CreationBoundary boundary;
        if(p.Region90<0)boundary=CreationBoundary.NativeRejectedRegion;
        else if(!readiness.TryGetValue(p.Region90,out bool ready))boundary=CreationBoundary.RegionObservationMissing;
        else if(!(dynamicReadiness.TryGetValue(p.Region90,out var activity)?activity.AllowsMissileCreation:ready))boundary=CreationBoundary.NativeRejectedRegion;
        else
        {
            Write(body,0x2c,index);Write(body,0x3c,world);
            checkpoints.Add(new(0x695701,indices.ActiveCount,0));
            membership.AttachForSetup(index,p.Region90); // actual owned node append/count
            Write(body,0x114,membership.Inspect(index).MembershipCount);
            checkpoints.Add(new(0x695710,indices.ActiveCount,1));
            if(indices.Commit(index)!=IndexMutation.Changed)throw new InvalidOperationException("Expected free index commit");
            checkpoints.Add(new(0x695721,indices.ActiveCount,1));
            boundary=CreationBoundary.CreatedFiniteObject;
        }
        faulted=false;return new(boundary,index);
    }
    public int ActiveCount=>indices.ActiveCount;
    public int PeekFree(){RequireLive();return indices.ReadNext();}
    public byte[] CopyBody(int index){RequireLive();return (byte[])bodies[index].Clone();}
    public int[] Members(int region){RequireLive();return membership.Members(region);}
    private void RequireLive(){if(faulted)throw new InvalidOperationException("Interrupted creation owner cannot resume");}
    private static int Read(byte[] b,int at)=>BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(at,4));
    private static void Write(byte[] b,int at,int value)=>BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(at,4),value);
}
