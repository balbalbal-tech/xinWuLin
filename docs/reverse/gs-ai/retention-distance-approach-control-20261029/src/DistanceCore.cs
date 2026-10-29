namespace GsAiStaticRecovery.Distance;

// Required boundaries: no default memory, pool, position or host FP implementation.
public interface IDistanceSourceMemory
{
 ulong ReadU64(ulong address);
 int ReadI32(ulong address);
}
public interface IDistancePool
{
 ulong Get4BB42E(ulong actualManager, int index);
}
public readonly record struct DistancePosition(int X,int Y);
public interface IDistancePosition
{
 DistancePosition Position5FFC8A(ulong actualActor);
}
public readonly record struct DistanceFloat32(uint Bits);
public readonly record struct DistanceFloat64(ulong Bits);
public interface IDistanceOriginalFp
{
 DistanceFloat32 Cvtsi2ss(int signedWrappedValue);
 // Original UNPCKLPS duplicates low bits then CVTPS2PD widens both lanes.
 // The returned lower lane is consumed. Actual FP/MXCSR behavior is required.
 DistanceFloat64 DuplicateAndCvtps2pd(DistanceFloat32 value);
 DistanceFloat64 OriginalSqrtPlt44B538(DistanceFloat64 value);
 int Cvttsd2si(DistanceFloat64 value);
}
public sealed class DistanceCore(IDistanceSourceMemory memory,IDistancePool pool,
 IDistancePosition position,IDistanceOriginalFp fp)
{
 public int Distance4CA0A4(int actorIndex,int targetIndex)
 {
  unchecked
  {
   // Each lookup independently rereads the original global and manager fields.
   ulong actor=pool.Get4BB42E(memory.ReadU64(memory.ReadU64(0x1E8E4C8)+0x12A9E8),actorIndex);
   ulong target=pool.Get4BB42E(memory.ReadU64(memory.ReadU64(0x1E8E4C8)+0x12A9E8),targetIndex);
   if(actor!=0 && target!=0 && memory.ReadI32(actor+0x74)!=memory.ReadI32(target+0x74))return -1;
   // Null is NOT normalized into a successful result: original proceeds to reads.
   // A real managed source adapter must retain missing-memory failure semantics.
   int dx,dy;
   if(memory.ReadI32(actor+0x7C)==memory.ReadI32(target+0x7C))
   {
    dx=(memory.ReadI32(actor+0x80)-memory.ReadI32(target+0x80))<<5;
    dx+=(memory.ReadI32(actor+0x8C)-memory.ReadI32(target+0x8C))>>10;
    dy=(memory.ReadI32(actor+0x84)-memory.ReadI32(target+0x84))<<5;
    dy+=(memory.ReadI32(actor+0x90)-memory.ReadI32(target+0x90))>>10;
   }
   else
   {
    DistancePosition a=position.Position5FFC8A(actor);
    DistancePosition b=position.Position5FFC8A(target);
    dx=b.X-a.X;dy=b.Y-a.Y;
   }
   int squared=dx*dx+dy*dy;
   return fp.Cvttsd2si(fp.OriginalSqrtPlt44B538(fp.DuplicateAndCvtps2pd(fp.Cvtsi2ss(squared))));
  }
 }
}
