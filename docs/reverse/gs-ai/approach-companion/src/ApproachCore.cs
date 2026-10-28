namespace GsAiStaticRecovery.Approach;

// 641FAA..6420BC: self-written control-flow/FP operation projection, not GS execution.
// Raw by-value scalar arguments and valid output locations; arbitrary native callee
// stack aliases/traps/asynchronous parameter changes are outside this projection.
public sealed class ApproachCore
{
    private readonly IApproachFloat32 fp;
    public ApproachCore(IApproachFloat32 fp)=>this.fp=fp??throw new ArgumentNullException(nameof(fp));
    public int Approach641FAA(int actorX,int actorY,int targetX,int targetY,
        int standOff,IApproachI32Output x,IApproachI32Output y)
    {
        int manhattan=unchecked(RecoveredAiScalarLeaves.AbsWrap(unchecked(actorX-targetX))+
            RecoveredAiScalarLeaves.AbsWrap(unchecked(actorY-targetY)));
        Fp32Bits distance=fp.Cvtsi2ss(manhattan); // 641FED, captured float32
        int selected=standOff!=0?standOff:40; // only zero selects40; negative stays negative
        Fp32Bits comparisonLimit=fp.Cvtsi2ss(selected); // 64200B
        if(fp.UcomissAbove(comparisonLimit,distance)) // UCOMISS + SETA, strict
        {
            x.WriteI32(actorX);y.WriteI32(actorY);return 1;
        }
        Fp32Bits dx=fp.Cvtsi2ss(unchecked(actorX-targetX)); // 64203E
        Fp32Bits xLimit=fp.Cvtsi2ss(selected); // 642042, not cached comparison conversion
        Fp32Bits xRatio=fp.Divss(distance,xLimit); // 64204F
        Fp32Bits xStep=fp.Divss(dx,xRatio); // 642059; not (dx*limit)/distance
        Fp32Bits xTarget=fp.Cvtsi2ss(targetX); // 642060
        Fp32Bits xValue=fp.Addss(xTarget,xStep); // 642065
        int xInteger=fp.Cvttss2si(xValue); // 642069, truncating conversion
        x.WriteI32(xInteger); // 642071: BEFORE Y arithmetic

        Fp32Bits dy=fp.Cvtsi2ss(unchecked(actorY-targetY)); // 64207F
        Fp32Bits yLimit=fp.Cvtsi2ss(selected); // 642083, third limit conversion
        Fp32Bits yRatio=fp.Divss(distance,yLimit); // 642090, recomputed division
        Fp32Bits yStep=fp.Divss(dy,yRatio); // 64209A
        Fp32Bits yTarget=fp.Cvtsi2ss(targetY); // 6420A1
        Fp32Bits yValue=fp.Addss(yTarget,yStep); // 6420A6
        int yInteger=fp.Cvttss2si(yValue); // 6420AA
        y.WriteI32(yInteger); // 6420B2
        return 1; // 6420B4: geometry return, not navigation/skill acceptance
    }
}
