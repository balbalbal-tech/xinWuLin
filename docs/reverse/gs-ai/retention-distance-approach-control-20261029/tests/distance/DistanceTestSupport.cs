using GsAiStaticRecovery.Distance;
sealed class RequiredDistanceFp:Exception { }
sealed class CaptureDistanceFp:IDistanceOriginalFp
{
 public int Calls;public int? Squared;
 public DistanceFloat32 Cvtsi2ss(int value){Calls++;Squared=value;throw new RequiredDistanceFp();}
 public DistanceFloat64 DuplicateAndCvtps2pd(DistanceFloat32 v)=>throw new RequiredDistanceFp();
 public DistanceFloat64 OriginalSqrtPlt44B538(DistanceFloat64 v)=>throw new RequiredDistanceFp();
 public int Cvttsd2si(DistanceFloat64 v)=>throw new RequiredDistanceFp();
}
