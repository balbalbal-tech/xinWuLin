using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Pure, one-slot, monotonic, session-local. No persistence dependency or client clock.
internal sealed class NewConfiguredOrdinaryWarningGate
{
 internal const int VisibleMilliseconds=500,AckDeadlineMilliseconds=2000,HardExpiryMilliseconds=3000,RetryMilliseconds=500;
 internal NewOrdinaryWarningIdentity? Active {get;private set;}
 internal bool Faulted {get;private set;}
 internal long RetryAt {get;private set;}
 long issued,oldNextAt,last;long? ack;bool observed;
 bool Clock(long now)
 {
  if(Faulted)return false;
  if(now<0||now>long.MaxValue-HardExpiryMilliseconds||observed&&now<last){Faulted=true;return false;}
  observed=true;last=now;return true;
 }
 internal bool TryIssue(NewOrdinaryWarningIdentity id,long now,long nextAt)
 {
  if(!Clock(now)||Active is not null||now<RetryAt)return false;
  NewConfiguredOrdinaryWarningProtocol.Validate(id);Active=id;issued=now;oldNextAt=nextAt;ack=null;return true;
 }
 internal NewOrdinaryWarningIdentity? Advance(long now)
 {
  if(!Clock(now))return Cancel(now);
  if(Active is not null&&(now>=issued+HardExpiryMilliseconds||ack is null&&now>=issued+AckDeadlineMilliseconds))return Cancel(now);
  return null;
 }
 internal bool Acknowledge(NewOrdinaryWarningIdentity id,long now)
 {
  // Wrong/replayed owners and duplicates never touch the clock or extend a deadline.
  if(Active!=id||ack is not null||Faulted)return false;
  if(!Clock(now)||now>=issued+AckDeadlineMilliseconds||now>=issued+HardExpiryMilliseconds)return false;
  ack=now;return true;
 }
 internal bool Ready(NewOrdinaryWarningIdentity id,long now)=>!Faulted&&Active==id&&ack is{} at&&now>=last&&now>=oldNextAt&&now>=at+VisibleMilliseconds&&now<issued+HardExpiryMilliseconds;
 internal NewOrdinaryWarningIdentity? Cancel(long now)
 {
  var result=Active;Active=null;ack=null;
  if(result is not null)RetryAt=now<0||now>long.MaxValue-RetryMilliseconds?long.MaxValue:Math.Max(last,now)+RetryMilliseconds;
  return result;
 }
 internal NewOrdinaryWarningIdentity? Cancel(NewOrdinaryWarningIdentity id,long now)=>Active==id?Cancel(now):null;
 internal NewOrdinaryWarningIdentity? Consume(NewOrdinaryWarningIdentity id,long now)
 {
  if(!Ready(id,now))throw new InvalidOperationException("ordinary_warning_not_ready");
  return Cancel(now); // Only caller's already successful Damage CAS may consume.
 }
}
