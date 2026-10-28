using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

namespace GsAiStaticRecovery.Approach;

// OPTIONAL hardware value adapter. It is never selected implicitly by the core.
// Requires a real current-thread MXCSR reader. Domain: RN-even, all6 SSE exception
// masks set, DAZ/FTZ off; sticky status flags are ignored, not equivalence-claimed.
// This adapter does NOT install/modify MXCSR and never falls back to Math/double.
public sealed class SseApproachFloat32:IApproachFloat32
{
    private readonly ICurrentThreadMxcsr control;
    public SseApproachFloat32(ICurrentThreadMxcsr control)
    {
        this.control=control??throw new ArgumentNullException(nameof(control));
        if(!Sse.IsSupported)throw new PlatformNotSupportedException("Explicit SSE support required; no approximation fallback");
        CheckDomain();
    }
    public static bool IsSupportedControlState(uint state)=>(state&0xffffffc0u)==0x00001f80u;
    private void CheckDomain()
    {
        uint state=control.ReadCurrentThreadMxcsr();
        if(!IsSupportedControlState(state))
            throw new UnsupportedFpDomainException($"MXCSR control outside supported RN/masked/no-DAZ/no-FTZ domain: 0x{state&0xffffffc0u:x8}");
    }
    private static Vector128<float> V(Fp32Bits v)=>Vector128.CreateScalar(v.Bits).AsSingle();
    private static Fp32Bits B(Vector128<float> v)=>new(v.AsUInt32().ToScalar());
    [MethodImpl(MethodImplOptions.NoInlining)]
    public Fp32Bits Cvtsi2ss(int value)
    {CheckDomain();return B(Sse.ConvertScalarToVector128Single(Vector128<float>.Zero,value));}
    [MethodImpl(MethodImplOptions.NoInlining)]
    public bool UcomissAbove(Fp32Bits left,Fp32Bits right)
    {CheckDomain();return Sse.CompareScalarUnorderedGreaterThan(V(left),V(right));}
    [MethodImpl(MethodImplOptions.NoInlining)]
    public Fp32Bits Divss(Fp32Bits numerator,Fp32Bits denominator)
    {CheckDomain();return B(Sse.DivideScalar(V(numerator),V(denominator)));}
    [MethodImpl(MethodImplOptions.NoInlining)]
    public Fp32Bits Addss(Fp32Bits left,Fp32Bits right)
    {CheckDomain();return B(Sse.AddScalar(V(left),V(right)));}
    [MethodImpl(MethodImplOptions.NoInlining)]
    public int Cvttss2si(Fp32Bits value)
    {CheckDomain();return Sse.ConvertToInt32WithTruncation(V(value));}
}
