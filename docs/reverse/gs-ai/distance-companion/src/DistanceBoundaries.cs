using GsAiStaticRecovery.Approach;
using GsAiStaticRecovery.RecursivePredicate;
namespace GsAiStaticRecovery.Distance;

public readonly record struct Fp64Bits(ulong Bits);
public interface IDistanceRoots
{
    // Fresh GOT1E8E4C8 global-variable root, then QWORD root+12A9E8.
    // Called separately at4CA0BE and4CA0DD, even if the two indices agree.
    IPredicatePoolImage? ReadActorPool();
}
public interface IDistanceConversions
{
    Fp32Bits Cvtsi2ss(int signedWrappedSquareSum);
    // UNPCKLPS xmm0,xmm0 then CVTPS2PD; expose the low double passed to sqrt.
    Fp64Bits DuplicateLowAndCvtps2pd(Fp32Bits value);
    int Cvttsd2si(Fp64Bits value);
}
public interface IDistanceSqrt
{
    // PLT44B538 -> GOT1E8E940 sqrt@GLIBC_2.2.5. Mandatory, no Math fallback.
    // Original implementation/runtime FP, errno, exceptional effects remain unknown.
    Fp64Bits Sqrt44B538(Fp64Bits argument);
}
