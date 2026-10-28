namespace GsAiStaticRecovery.Approach;

// Bit transport avoids implicit double/float casts or NaN payload rewriting.
public readonly record struct Fp32Bits(uint Bits);
public interface IApproachFloat32
{
    Fp32Bits Cvtsi2ss(int value);
    bool UcomissAbove(Fp32Bits left,Fp32Bits right);
    Fp32Bits Divss(Fp32Bits numerator,Fp32Bits denominator);
    Fp32Bits Addss(Fp32Bits left,Fp32Bits right);
    int Cvttss2si(Fp32Bits value);
}
public interface IApproachI32Output { void WriteI32(int value); }
public interface ICurrentThreadMxcsr
{
    // Required actual current-thread state read, NOT a hardcoded declaration.
    uint ReadCurrentThreadMxcsr();
}
public sealed class UnsupportedFpDomainException(string message):Exception(message);
