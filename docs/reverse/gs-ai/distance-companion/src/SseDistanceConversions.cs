using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using GsAiStaticRecovery.Approach;
namespace GsAiStaticRecovery.Distance;

// OPTIONAL conversion-only adapter. Deliberately does NOT implement IDistanceSqrt.
// Same restricted measured-current-thread domain as frozen Approach: RN-even,
// masked SSE exceptions, DAZ/FTZ off. No FP state/status/payload/trap equivalence.
public sealed class SseDistanceConversions:IDistanceConversions
{
    readonly ICurrentThreadMxcsr control;readonly SseApproachFloat32 single;
    public SseDistanceConversions(ICurrentThreadMxcsr control)
    {
        this.control=control??throw new ArgumentNullException(nameof(control));
        if(!Sse2.IsSupported)throw new PlatformNotSupportedException("SSE2 required; no approximation fallback");
        single=new SseApproachFloat32(control);
    }
    void CheckDomain()
    {
        uint state=control.ReadCurrentThreadMxcsr();
        if(!SseApproachFloat32.IsSupportedControlState(state))
            throw new UnsupportedFpDomainException($"Unsupported MXCSR controls: {state&0xffffffc0u:x8}");
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public Fp32Bits Cvtsi2ss(int value)=>single.Cvtsi2ss(value); // exact frozen source
    [MethodImpl(MethodImplOptions.NoInlining)]
    public Fp64Bits DuplicateLowAndCvtps2pd(Fp32Bits value)
    {
        CheckDomain();var v=Vector128.CreateScalar(value.Bits).AsSingle();
        var duplicated=Sse.UnpackLow(v,v);
        return new(Sse2.ConvertToVector128Double(duplicated).AsUInt64().ToScalar());
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public int Cvttsd2si(Fp64Bits value)
    {
        CheckDomain();return Sse2.ConvertToInt32WithTruncation(Vector128.CreateScalar(value.Bits).AsDouble());
    }
}
