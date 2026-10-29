using GsAiStaticRecovery;
namespace GsAiStaticRecovery.Approach;

// Exact control/operation-order projection of FDE 641FAA..6420BC.
// FP operations are REQUIRED explicit dependencies, never a default host float.
// Native outputs are X then Y DWORD stores; managed value marshaling is separate.
public sealed class ApproachPointCore(IApproachFloat32 fp)
{
 public int Approach641FAA(int actorX,int actorY,int targetX,int targetY,
     IApproachI32Output x,IApproachI32Output y,int observedStandOff)
 {
  unchecked
  {
   int dx=actorX-targetX,dy=actorY-targetY;
   int total=RecoveredAiScalarLeaves.AbsWrap(dx)+RecoveredAiScalarLeaves.AbsWrap(dy);
   Fp32Bits distance=fp.Cvtsi2ss(total);
   int standOff=observedStandOff!=0?observedStandOff:40;
   if(fp.UcomissAbove(fp.Cvtsi2ss(standOff),distance))
   {x.WriteI32(actorX);y.WriteI32(actorY);return 1;}
   // The source recomputes both ratios: do not combine/reassociate them.
   Fp32Bits xDelta=fp.Cvtsi2ss(actorX-targetX);
   Fp32Bits xStandOff=fp.Cvtsi2ss(standOff);
   Fp32Bits xRatio=fp.Divss(distance,xStandOff);
   Fp32Bits xQuotient=fp.Divss(xDelta,xRatio);
   Fp32Bits xTarget=fp.Cvtsi2ss(targetX);
   x.WriteI32(fp.Cvttss2si(fp.Addss(xTarget,xQuotient)));
   Fp32Bits yDelta=fp.Cvtsi2ss(actorY-targetY);
   Fp32Bits yStandOff=fp.Cvtsi2ss(standOff);
   Fp32Bits yRatio=fp.Divss(distance,yStandOff);
   Fp32Bits yQuotient=fp.Divss(yDelta,yRatio);
   Fp32Bits yTarget=fp.Cvtsi2ss(targetY);
   y.WriteI32(fp.Cvttss2si(fp.Addss(yTarget,yQuotient)));
   return 1;
  }
 }
}
