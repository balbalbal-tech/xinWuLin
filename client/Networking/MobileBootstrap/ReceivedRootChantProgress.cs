namespace Jianxia2.Client.Networking.MobileBootstrap;

// Presentation timing only. The caller publishes only after accepting actual193.
internal sealed class ReceivedRootChantProgress
{
 private object? root; private uint duration; private long started,last; private bool invalid;
 internal void Clear(){root=null;duration=0;invalid=false;started=last=0;}
 internal void Accepted(object heldRoot,uint durationMs,long now)
 {Clear();if(durationMs==0)return;root=heldRoot;duration=durationMs;started=last=now;}
 internal long Remaining(object heldRoot,long now)
 {
  if(!ReferenceEquals(root,heldRoot)||invalid||duration==0)return 0;
  if(now<last){invalid=true;return 0;}last=now;
  // Decimal subtraction safely handles the full signed clock range.
  decimal elapsed=(decimal)now-started;
  return elapsed>=duration?0:duration-(long)elapsed;
 }
}
public readonly record struct MobileRootChantSnapshot(bool Active,int DisplaySkillId,uint CastSerial,ulong CastInstance,uint DurationMs,long RemainingMs);
