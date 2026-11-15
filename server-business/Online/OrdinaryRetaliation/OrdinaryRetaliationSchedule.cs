namespace Jianxia2.BusinessHost.OrdinaryRetaliation;

// Pure, ephemeral scheduling policy. Never serialized; never authorizes an HP write.
// Caller must retire this value on any connection/owner/target-life loss.
internal readonly record struct RetaliationDeadline(long DueMonotonicMs);
internal enum RetaliationOpportunity { Suspended, Waiting, Deferred, RevalidateOne }
internal static class OrdinaryRetaliationSchedule
{
 internal static RetaliationDeadline StartFresh(long monotonicMs)
 {
  if(monotonicMs<0||monotonicMs>long.MaxValue-OrdinaryRetaliationStructure.IntervalMs)
   throw new InvalidDataException("ordinary_retaliation_monotonic_range");
  return new(monotonicMs+OrdinaryRetaliationStructure.IntervalMs);
 }
 internal static RetaliationOpportunity Inspect(RetaliationDeadline? deadline,long now,bool sameRuntimeLease,bool targetLifeCurrent,bool durableStateKnown,bool pendingActivity)
 {
  if(deadline is not{} d||!sameRuntimeLease||!targetLifeCurrent||!durableStateKnown||now<0)
   return RetaliationOpportunity.Suspended;
  if(now<d.DueMonotonicMs)return RetaliationOpportunity.Waiting;
  // Keep the ONE mature deadline during pending work; never restart or accumulate.
  return pendingActivity?RetaliationOpportunity.Deferred:RetaliationOpportunity.RevalidateOne;
 }
 // Only after an actual committed hit, not a send attempt or a prepared proposal.
 // Admission failure requires caller pause/retirement, never a tight retry loop.
 internal static RetaliationDeadline AfterCommittedHit(long monotonicMs)=>StartFresh(monotonicMs);
}
