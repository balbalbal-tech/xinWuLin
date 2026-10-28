using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using GsAiStaticRecovery.Approach;
namespace GsAiStaticRecovery.CommandConsumer;

// Optional conversion adapter; no unknown consumer/game/native implementation.
// Same measured RN/masked/no-DAZ/no-FTZ domain as the exact reused Approach source.
public sealed class SseConsumerFloat32:IConsumerFloat32
{
    readonly ICurrentThreadMxcsr control;readonly SseApproachFloat32 prior;
    public SseConsumerFloat32(ICurrentThreadMxcsr control)
    {this.control=control??throw new ArgumentNullException(nameof(control));prior=new SseApproachFloat32(control);}
    public Fp32Bits Cvtsi2ss(int v)=>prior.Cvtsi2ss(v);
    public Fp32Bits Divss(Fp32Bits a,Fp32Bits b)=>prior.Divss(a,b);
    public int Cvttss2si(Fp32Bits v)=>prior.Cvttss2si(v);
    [MethodImpl(MethodImplOptions.NoInlining)]
    public Fp32Bits Mulss(Fp32Bits a,Fp32Bits b)
    {
        uint state=control.ReadCurrentThreadMxcsr();
        if(!SseApproachFloat32.IsSupportedControlState(state))throw new UnsupportedFpDomainException($"Unsupported MXCSR controls: {state&0xffffffc0u:x8}");
        var x=Vector128.CreateScalar(a.Bits).AsSingle();var y=Vector128.CreateScalar(b.Bits).AsSingle();
        return new(Sse.MultiplyScalar(x,y).AsUInt32().ToScalar());
    }
}
