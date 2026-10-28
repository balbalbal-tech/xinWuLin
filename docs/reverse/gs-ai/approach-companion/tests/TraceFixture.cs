using GsAiStaticRecovery.Approach;

sealed class PureReferenceFp:IApproachFloat32
{
    public Fp32Bits Cvtsi2ss(int value)=>ReferenceFp32.FromInt(value);
    public bool UcomissAbove(Fp32Bits a,Fp32Bits b)=>ReferenceFp32.Above(a,b);
    public Fp32Bits Divss(Fp32Bits a,Fp32Bits b)=>ReferenceFp32.Divide(a,b);
    public Fp32Bits Addss(Fp32Bits a,Fp32Bits b)=>ReferenceFp32.Add(a,b);
    public int Cvttss2si(Fp32Bits value)=>ReferenceFp32.Truncate(value);
}
// Test logging transports result bits. NaNs are normalized ONLY in comparison
// text, because payload/sign/status equivalence is not an asserted test domain.
sealed class RecordingFp(IApproachFloat32 inner,List<string> trace):IApproachFloat32
{
    static string F(Fp32Bits x)=>ReferenceFp32.F(x);
    public Fp32Bits Cvtsi2ss(int value)
    {var r=inner.Cvtsi2ss(value);trace.Add($"CVTSI2SS:{value}={F(r)}");return r;}
    public bool UcomissAbove(Fp32Bits a,Fp32Bits b)
    {bool r=inner.UcomissAbove(a,b);trace.Add($"UCOMISS_SETA:{F(a)}:{F(b)}={r}");return r;}
    public Fp32Bits Divss(Fp32Bits a,Fp32Bits b)
    {var r=inner.Divss(a,b);trace.Add($"DIVSS:{F(a)}:{F(b)}={F(r)}");return r;}
    public Fp32Bits Addss(Fp32Bits a,Fp32Bits b)
    {var r=inner.Addss(a,b);trace.Add($"ADDSS:{F(a)}:{F(b)}={F(r)}");return r;}
    public int Cvttss2si(Fp32Bits value)
    {int r=inner.Cvttss2si(value);trace.Add($"CVTTSS2SI:{F(value)}={r}");return r;}
}
sealed class Output(string name,List<string> trace):IApproachI32Output
{
    public int? Value;
    public void WriteI32(int value){trace.Add($"WRITE_{name}:{value}");Value=value;}
}
readonly record struct Input(string Name,int AX,int AY,int BX,int BY,int Range,int? GoldenX=null,int? GoldenY=null);
sealed record Plan(int X,int Y,List<string> Trace);
static class ReferencePlan
{
    // Separate test control-flow description using the rational value oracle;
    // never calls the recovery core or original code. Not a formal equivalence proof.
    public static Plan Make(Input v)
    {
        List<string> t=new();var f=new RecordingFp(new PureReferenceFp(),t);
        int dx=unchecked(v.AX-v.BX),dy=unchecked(v.AY-v.BY);
        int absX=dx<0?unchecked(-dx):dx,absY=dy<0?unchecked(-dy):dy;
        var distance=f.Cvtsi2ss(unchecked(absX+absY));int r=v.Range==0?40:v.Range;
        if(f.UcomissAbove(f.Cvtsi2ss(r),distance))
        {t.Add("WRITE_X:"+v.AX);t.Add("WRITE_Y:"+v.AY);return new(v.AX,v.AY,t);}
        int Axis(int delta,int target,string name)
        {
            var d=f.Cvtsi2ss(delta);var range=f.Cvtsi2ss(r);var ratio=f.Divss(distance,range);
            var step=f.Divss(d,ratio);var target32=f.Cvtsi2ss(target);int answer=f.Cvttss2si(f.Addss(target32,step));
            t.Add($"WRITE_{name}:{answer}");return answer;
        }
        int x=Axis(dx,v.BX,"X"),y=Axis(dy,v.BY,"Y");return new(x,y,t);
    }
}
