namespace Jianxia2.BusinessHost.ConfiguredWorld;

internal sealed partial class NewMapScopedFieldAiController
{
 internal sealed record WindupPresentationObservation(WindupIntent Intent,NewFieldAiPose Pose,int ElapsedMilliseconds,int RemainingMilliseconds);
 // A failed observation is not an empty successful snapshot. Callers must not publish cancellation on failure.
 internal bool TryObserveWindupPresentation(out WindupPresentationObservation[] observations)
 {
  observations=[];
  lock(gate)
  {
   if(!interruptOnHit||busy||beginningWindup||windupLife is null||!Clock(out long now)||!TryOwner(true,out _)||!Synchronize())return false;
   long life=ReadProactiveLife();if(retired||life<1)return false;
   var result=new List<WindupPresentationObservation>();
   foreach(var intent in windups.Values.OrderBy(x=>x.Start.EntityId))
   {
    if(now>=intent.Due||intent.PlayerLife!=life||!slots.TryGetValue(intent.Start.EntityId,out var slot)||slot.Target.Hp<=0||slot.Target.Generation!=intent.Start.Generation||!ReferenceEquals(slot.Target.Identity,intent.Start.SourceIdentity))continue;
    if(intent.Start.ConsumedAtMilliseconds is not long began||now<began||intent.Due-began is <1 or >10000||intent.IntentId<1)return false;
    result.Add(new(intent,Pose(slot),checked((int)(now-began)),checked((int)(intent.Due-now))));
   }
   observations=result.ToArray();return true;
  }
 }
}
