using GsAiStaticRecovery.Position;
using GsAiStaticRecovery.RecursivePredicate;
namespace GsAiStaticRecovery.Distance;

// 4CA0A4..4CA26C. Ordinary valid storage/private-local domain only; no native ABI
// aliases, fault equivalence, storage defaults or original runtime binding.
public sealed class DistanceCore
{
    readonly IDistanceRoots roots;readonly PositionCore position;
    readonly IDistanceConversions fp;readonly IDistanceSqrt sqrt;
    public DistanceCore(IDistanceRoots roots,IPositionRoots positionRoots,
        IDistanceConversions fp,IDistanceSqrt sqrt)
    {
        this.roots=roots??throw new ArgumentNullException(nameof(roots));
        position=new PositionCore(positionRoots);
        this.fp=fp??throw new ArgumentNullException(nameof(fp));
        this.sqrt=sqrt??throw new ArgumentNullException(nameof(sqrt));
    }
    public int Distance4CA0A4(int firstIndex,int secondIndex)
    {
        IPredicateActorImage? a=RecursivePredicateCore.PoolLookup4BB42E(roots.ReadActorPool(),firstIndex);
        IPredicateActorImage? b=RecursivePredicateCore.PoolLookup4BB42E(roots.ReadActorPool(),secondIndex);
        if(a!=null&&b!=null)
        {
            int aw=a.ReadI32(0x74);int bw=b.ReadI32(0x74);
            if(aw!=bw)return -1; // only this condition is a native -1 result
        }
        // Null lookup is NOT a safe sentinel branch: native still dereferences+7C.
        int ar=a!.ReadI32(0x7c);int br=b!.ReadI32(0x7c);int dx,dy;
        if(ar==br)
        {
            int acx=a.ReadI32(0x80);int bcx=b.ReadI32(0x80);
            int afx=a.ReadI32(0x8c);int bfx=b.ReadI32(0x8c);
            dx=RecoveredAiScalarLeaves.SameRegionAxisDelta(acx,bcx,afx,bfx);
            int acy=a.ReadI32(0x84);int bcy=b.ReadI32(0x84);
            int afy=a.ReadI32(0x90);int bfy=b.ReadI32(0x90);
            dy=RecoveredAiScalarLeaves.SameRegionAxisDelta(acy,bcy,afy,bfy);
        }
        else
        {
            // Reuse exact already-recovered wrappers, not a fabricated position API.
            Position32 pa=position.PositionValue5FFC8A(new PositionActor(a));
            Position32 pb=position.PositionValue5FFC8A(new PositionActor(b));
            // Native re-reads its private local slots for each multiplicand. They
            // cannot be externally aliased in this ordinary projection's domain.
            dx=unchecked(pb.X-pa.X);dy=unchecked(pb.Y-pa.Y);
        }
        int bits=RecoveredAiScalarLeaves.SquaredDistanceBits(dx,dy);
        var single=fp.Cvtsi2ss(bits);
        Fp64Bits argument=fp.DuplicateLowAndCvtps2pd(single);
        Fp64Bits result=sqrt.Sqrt44B538(argument);
        return fp.Cvttsd2si(result);
    }
    // Pure interface/offset forwarding only. No live memory/data/coordinate adapter.
    sealed class PositionActor(IPredicateActorImage image):IPositionActorImage
    {public int ReadI32(int offset)=>image.ReadI32(offset);}
}
